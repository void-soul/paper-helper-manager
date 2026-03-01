using System.Xml;
using System.Diagnostics; // Added for Process class
using System.IO; // Added for IOException
using System.Threading.Tasks;
using System;
using System.Linq;

namespace WpsPluginManager
{

public class WpsManager
{
    private readonly string _userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private readonly string _publishPath;
    private readonly string _cachePath;
    private readonly string _dcsdkPath;
    private readonly string _wpssdkPath;
    private readonly string _wpsjssdkPath;


        public WpsManager()
    {
        var roamingPath = Path.Combine(_userProfile, "AppData", "Roaming", "kingsoft");
        _publishPath = Path.Combine(roamingPath, "wps", "jsaddons", "publish.xml");
        _cachePath = Path.Combine(roamingPath, "wps", "dcsdk", "cache.db");
        _dcsdkPath = Path.Combine(roamingPath, "wps", "dcsdk", "dcsdk_dpv3.data");
        _wpssdkPath = Path.Combine(roamingPath, "wps");
        _wpsjssdkPath = Path.Combine(roamingPath, "wps", "jsaddons");
    }

    public enum PluginStatus
    {
        NotInstalled,
        WaitingToEnable,
        Disabled,
        Enabled
    }

    public (bool isWpsInstalled, PluginStatus pluginStatus) CheckPluginStatus()
    {
        var isWpsInstalled = Directory.Exists(_wpssdkPath);

        // Check if WPS is installed
        if (!isWpsInstalled)
        {
            return (false, PluginStatus.NotInstalled);
        }

        // Check file publish.xml as the user specifically requested for installation proof
        if (!File.Exists(_publishPath))
        {
            return (false, PluginStatus.NotInstalled);
        }

        try
        {
            var doc = new XmlDocument();
            doc.Load(_publishPath);
            var pluginNodes = doc.SelectNodes($"//jspluginonline[@name='{PluginConfig.PluginName}']");

            if (pluginNodes == null || pluginNodes.Count == 0)
            {
                return (true, PluginStatus.NotInstalled);
            }

            // Check if the plugin has the correct type and enable attributes
            bool validPluginFound = false;
            foreach (XmlNode node in pluginNodes)
            {
                if (node.Attributes?["type"]?.Value == "wps" &&
                   (node.Attributes?["enable"]?.Value == "enable_dev" || node.Attributes?["enable"]?.Value == "enable"))
                {
                    validPluginFound = true;
                    break;
                }
            }

            if (validPluginFound)
            {
                return (true, PluginStatus.Enabled);
            }
            else
            {
                return (true, PluginStatus.NotInstalled);
            }
        }
        catch (System.Xml.XmlException)
        {
            // If XML is corrupted, treat as not installed
            return (true, PluginStatus.NotInstalled);
        }
        catch (Exception)
        {
            // Any other error, treat as not installed
            return (true, PluginStatus.NotInstalled);
        }
    }

    public void InstallPlugin()
    {
        // Require publish.xml to be present for installation
        if (!File.Exists(_publishPath))
        {
            throw new InvalidOperationException("未检测到WPS安装(缺少最重要的 publish.xml 文件)，请确保已正确安装WPS客户端并运行过一次。");
        }

        // Handle publish.xml
        var publishDoc = new XmlDocument();
        try
        {
            publishDoc.Load(_publishPath);

        // Remove any existing plugin entries with the same name
        var existingPluginNodes = publishDoc.SelectNodes($"//jspluginonline[@name='{PluginConfig.PluginName}']");
            if (existingPluginNodes != null)
            {
                foreach (XmlNode node in existingPluginNodes)
                {
                    node.ParentNode?.RemoveChild(node);
                }
            }

        // Create new plugin node
        var pluginNode = publishDoc.CreateElement("jspluginonline");
        pluginNode.SetAttribute("name", PluginConfig.PluginName);
        pluginNode.SetAttribute("type", "wps");
        pluginNode.SetAttribute("install", PluginConfig.PluginName);
        
        pluginNode.SetAttribute("url", PluginConfig.PluginUrl);
        if (PluginConfig.IsDebug)
        {
            pluginNode.SetAttribute("enable", "enable_dev");
            pluginNode.SetAttribute("debug", "");
        }
        else 
        {
            pluginNode.SetAttribute("enable", "enable");
        }
        pluginNode.SetAttribute("version", "1");
            publishDoc.DocumentElement?.AppendChild(pluginNode);
            
            // Save with UTF-8 encoding
            var settings = new XmlWriterSettings
            {
                Encoding = System.Text.Encoding.UTF8,
                Indent = true,
                IndentChars = "  "
            };
            using (var writer = XmlWriter.Create(_publishPath, settings))
            {
                publishDoc.Save(writer);
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException($"没有权限访问配置文件 {_publishPath}，请以管理员身份运行程序", ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"读写配置文件时发生错误：{ex.Message}，请确保WPS未在运行", ex);
        }
        catch (System.Xml.XmlException ex)
        {
            throw new InvalidOperationException($"配置文件格式错误：{ex.Message}", ex);
        }


        // Automatically clear cache after installation
        try
        {
            ClearCache();
        }
        catch (Exception ex)
        {
            // Cache clearing failure shouldn't prevent installation
            System.Diagnostics.Debug.WriteLine($"清理缓存时发生错误：{ex.Message}");
        }
    }

    public async Task UninstallPluginAsync()
    {
        UninstallPlugin();
        await Task.Delay(100); // Small delay to simulate async operation
    }

    public static string GetPluginUrl() => PluginConfig.PluginUrl;



    public void ClearCache()
    {
        // 尝试清理缓存文件，如果不成功（例如文件被占用）则跳过，不强制关闭进程

        // Delete _cachePath and _dcsdkPath
        try
        {
            if (File.Exists(_cachePath))
            {
                File.Delete(_cachePath);
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException($"没有权限删除缓存文件 {_cachePath}，请以管理员身份运行程序", ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"删除缓存文件时发生错误：{ex.Message}，请确保WPS已完全关闭", ex);
        }

        try
        {
            if (File.Exists(_dcsdkPath))
            {
                File.Delete(_dcsdkPath);
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException($"没有权限删除SDK文件 {_dcsdkPath}，请以管理员身份运行程序", ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"删除SDK文件时发生错误：{ex.Message}，请确保WPS已完全关闭", ex);
        }
    }
    public void UninstallPlugin()
    {
        // Uninstall from publish.xml
        if (File.Exists(_publishPath))
        {
            try
            {
                var publishDoc = new XmlDocument();
                publishDoc.Load(_publishPath);

                // Find and remove the specific plugin node
                var pluginNodes = publishDoc.SelectNodes($"//jspluginonline[@name='{PluginConfig.PluginName}']");
                if (pluginNodes != null)
                {
                    bool changed = false;
                    foreach (XmlNode node in pluginNodes)
                    {
                        node.ParentNode?.RemoveChild(node);
                        changed = true;
                    }

                    if (changed)
                    {
                        // Save the modified XML with UTF-8 encoding
                        var settings = new XmlWriterSettings
                        {
                            Encoding = System.Text.Encoding.UTF8,
                            Indent = true,
                            IndentChars = "  "
                        };
                        using (var writer = XmlWriter.Create(_publishPath, settings))
                        {
                            publishDoc.Save(writer);
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException($"没有权限访问配置文件 {_publishPath}，请以管理员身份运行程序", ex);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"读写配置文件时发生错误：{ex.Message}，请确保WPS未在运行", ex);
            }
            catch (System.Xml.XmlException ex)
            {
                throw new InvalidOperationException($"配置文件格式错误：{ex.Message}", ex);
            }
        }

        // Clear cache after uninstalling
        try
        {
            ClearCache();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"清理缓存时发生错误：{ex.Message}");
        }
    }
}

}
