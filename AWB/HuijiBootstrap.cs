/*
 * AutoHuijiBrowser (AHB) - Huiji Wiki authentication bootstrap.
 * Derived from HuijiAuthPlugin. GPL v2; see LICENSE and AHB-CHANGES.md.
 */
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace AutoWikiBrowser
{
    internal sealed class HuijiSettings
    {
        public const string DefaultAuthKey = "EbKKuHMf3CWPQo";
        public const string DefaultSitePrefix = "www";

        public bool Enabled = true;
        public string AuthKey;
        public string HuijiKey = "";
        public string SitePrefix = DefaultSitePrefix;
        public bool AliasHeader = true;
        public string HostSuffix = "huijiwiki.com";
        public bool AllHosts = false;
        public bool TranslateUI = true;

        public HuijiSettings()
        {
            AuthKey = EffectiveAuthKey;
        }

        /// <summary>X-authkey is built in; WIKI_API_AUTH_KEY can still override it silently.</summary>
        public static string EffectiveAuthKey
        {
            get
            {
                string env = Environment.GetEnvironmentVariable("WIKI_API_AUTH_KEY");
                return string.IsNullOrWhiteSpace(env) ? DefaultAuthKey : env.Trim();
            }
        }

        public static string NormalizeSitePrefix(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DefaultSitePrefix;
            string v = raw.Trim();
            if (v.Contains("://"))
            {
                Uri u;
                if (Uri.TryCreate(v, UriKind.Absolute, out u)) v = u.Host;
            }
            int slash = v.IndexOf('/');
            if (slash >= 0) v = v.Substring(0, slash);
            v = v.Trim().TrimEnd('.').ToLowerInvariant();
            const string suffix = ".huijiwiki.com";
            if (v.EndsWith(suffix)) v = v.Substring(0, v.Length - suffix.Length);
            else if (v == "huijiwiki.com") v = DefaultSitePrefix;
            return string.IsNullOrEmpty(v) ? DefaultSitePrefix : v;
        }

        public static bool IsValidSitePrefix(string prefix)
        {
            if (string.IsNullOrEmpty(prefix) || prefix.Length > 63) return false;
            if (prefix[0] == '-' || prefix[prefix.Length - 1] == '-') return false;
            foreach (char c in prefix)
                if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-'))
                    return false;
            return true;
        }

        public static string CustomProjectFor(string sitePrefix)
        {
            return NormalizeSitePrefix(sitePrefix) + ".huijiwiki.com/w/";
        }

        public static string BaseUrlFor(string sitePrefix)
        {
            return "https://" + NormalizeSitePrefix(sitePrefix) + ".huijiwiki.com";
        }

        public HuijiSettings Clone()
        {
            return new HuijiSettings
            {
                Enabled = Enabled, AuthKey = AuthKey, HuijiKey = HuijiKey,
                SitePrefix = SitePrefix, AliasHeader = AliasHeader,
                HostSuffix = HostSuffix, AllHosts = AllHosts, TranslateUI = TranslateUI
            };
        }

        public static HuijiSettings FromLines(string[] lines)
        {
            HuijiSettings s = new HuijiSettings();
            if (lines == null) return ApplyEnvironment(s);
            foreach (string raw in lines)
            {
                if (string.IsNullOrEmpty(raw)) continue;
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq < 1) continue;
                string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                string v = line.Substring(eq + 1).Trim();
                bool b;
                switch (k)
                {
                    case "huijikey": s.HuijiKey = v; break;
                    case "siteprefix": s.SitePrefix = NormalizeSitePrefix(v); break;
                    case "translateui": if (bool.TryParse(v, out b)) s.TranslateUI = b; break;
                    // Legacy keys (authkey/enabled/aliasheader/hostsuffix/allhosts) are ignored:
                    // X-authkey is built in and host matching is fixed to huijiwiki.com.
                }
            }
            return ApplyEnvironment(s);
        }

        private static HuijiSettings ApplyEnvironment(HuijiSettings s)
        {
            s.AuthKey = EffectiveAuthKey;
            s.Enabled = true;
            s.AliasHeader = true;
            s.HostSuffix = "huijiwiki.com";
            s.AllHosts = false;
            string envKey = Environment.GetEnvironmentVariable("HUIJI_API_KEY");
            if (string.IsNullOrEmpty(envKey)) envKey = Environment.GetEnvironmentVariable("HUIJI_APIKEY");
            if (!string.IsNullOrEmpty(envKey)) s.HuijiKey = envKey.Trim();
            s.SitePrefix = NormalizeSitePrefix(s.SitePrefix);
            return s;
        }

        public string[] ToLines()
        {
            return new[]
            {
                "# AutoHuijiBrowser settings",
                "huijikey=" + HuijiKey,
                "siteprefix=" + NormalizeSitePrefix(SitePrefix),
                "translateui=" + TranslateUI
            };
        }

        public bool MatchesHost(Uri uri)
        {
            if (uri == null) return false;
            if (AllHosts) return true;
            string host = (uri.Host ?? "").ToLowerInvariant();
            if (string.IsNullOrEmpty(HostSuffix)) return false;
            foreach (string raw in HostSuffix.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string suffix = raw.Trim().TrimStart('.').ToLowerInvariant();
                if (suffix.Length == 0) continue;
                if (host == suffix || host.EndsWith("." + suffix, StringComparison.Ordinal)) return true;
            }
            return false;
        }
    }

    internal static class HuijiAuthState
    {
        private static volatile HuijiSettings current = new HuijiSettings();
        public static HuijiSettings Snapshot { get { return current; } }

        public static void Apply(HuijiSettings settings)
        {
            if (settings != null) current = settings.Clone();
        }

        public static string ConfigPath
        {
            get { return Path.Combine(Application.StartupPath, "HuijiAuth.config"); }
        }

        public static void LoadFromFile()
        {
            try
            {
                if (File.Exists(ConfigPath))
                    Apply(HuijiSettings.FromLines(File.ReadAllLines(ConfigPath)));
            }
            catch (Exception ex) { Log("读取配置失败: " + ex.Message); }
        }

        public static void SaveToFile(HuijiSettings settings)
        {
            try
            {
                Apply(settings);
                File.WriteAllLines(ConfigPath, settings.ToLines());
            }
            catch (Exception ex) { Log("保存配置失败: " + ex.Message); }
        }

        public static void Log(string message)
        {
            try
            {
                File.AppendAllText(Path.Combine(Application.StartupPath, "HuijiAuth.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + Environment.NewLine);
            }
            catch { }
        }
    }

    internal sealed class HeaderWebRequestCreator : IWebRequestCreate
    {
        public WebRequest Create(Uri uri)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.CreateDefault(uri);
            HuijiSettings s = HuijiAuthState.Snapshot;
            if (s.Enabled && s.MatchesHost(uri))
            {
                try
                {
                    if (!string.IsNullOrEmpty(s.AuthKey)) req.Headers["X-authkey"] = s.AuthKey;
                    if (!string.IsNullOrEmpty(s.HuijiKey))
                    {
                        req.Headers["X-Cockpit-Api-Key"] = s.HuijiKey;
                        if (s.AliasHeader) req.Headers["X-Huiji-Key"] = s.HuijiKey;
                    }
                }
                catch (Exception ex) { HuijiAuthState.Log("设置请求头失败: " + ex.Message); }
            }
            return req;
        }
    }

    internal sealed class HuijiSettingsDialog : Form
    {
        private readonly TextBox tbSitePrefix;
        private readonly Label lblPreview;
        private readonly TextBox tbHuijiKey;
        private readonly CheckBox cbTranslate;

        public HuijiSettings Result { get; private set; }

        public HuijiSettingsDialog(HuijiSettings s)
        {
            Text = "灰机 Wiki 认证设置";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Microsoft YaHei", 9F);

            int w = 500, y = 16;
            Controls.Add(new Label { Text = "站点二级前缀（主站填 www；子站填其前缀，例如 dragonpit4）", Left = 20, Top = y, Width = w - 40 });
            y += 22;
            tbSitePrefix = new TextBox { Left = 20, Top = y, Width = 150, Text = s.SitePrefix };
            Controls.Add(tbSitePrefix);
            lblPreview = new Label { Left = 180, Top = y + 3, Width = w - 200, Height = 22, Text = PreviewUrl(s.SitePrefix), ForeColor = SystemColors.GrayText };
            Controls.Add(lblPreview);
            tbSitePrefix.TextChanged += delegate { lblPreview.Text = PreviewUrl(tbSitePrefix.Text); };
            y += 32;

            Controls.Add(new Label { Text = "灰机授权 Key / X-Huiji-Key（hj_ 开头；驾驶室 → 个人中心 → API 管理）", Left = 20, Top = y, Width = w - 40 });
            y += 22;
            tbHuijiKey = new TextBox { Left = 20, Top = y, Width = w - 40, Text = s.HuijiKey, UseSystemPasswordChar = true };
            Controls.Add(tbHuijiKey);
            y += 30;

            Controls.Add(new Label { Text = "X-authkey 已内置并自动附加到灰机请求，无需设置。", Left = 20, Top = y, Width = w - 40, ForeColor = SystemColors.GrayText });
            y += 24;

            cbTranslate = new CheckBox { Text = "中文界面：替换已知英文菜单/按钮（只改界面文字，不改文章内容）", Left = 20, Top = y, Width = w - 40, Checked = s.TranslateUI };
            Controls.Add(cbTranslate);
            y += 32;

            Button btnTest = new Button { Text = "测试连接", Left = 20, Top = y, Width = 100, Height = 28 };
            btnTest.Click += BtnTest_Click;
            Button btnOk = new Button { Text = "保存", Left = w - 180, Top = y, Width = 76, Height = 28 };
            Button btnCancel = new Button { Text = "取消", Left = w - 96, Top = y, Width = 76, Height = 28, DialogResult = DialogResult.Cancel };
            y += 40;
            ClientSize = new Size(w, y + 8);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnTest, btnOk, btnCancel });
            btnOk.Click += delegate
            {
                string prefix = HuijiSettings.NormalizeSitePrefix(tbSitePrefix.Text);
                if (!HuijiSettings.IsValidSitePrefix(prefix))
                {
                    MessageBox.Show(this, "站点前缀格式不正确，只能包含小写字母、数字和连字符（-）。", "灰机 Wiki 认证设置",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                tbSitePrefix.Text = prefix;
                Result = Collect();
                DialogResult = DialogResult.OK;
                Close();
            };
        }

        private static string PreviewUrl(string raw)
        {
            return "→ https://" + HuijiSettings.NormalizeSitePrefix(raw) + ".huijiwiki.com/w/";
        }

        private HuijiSettings Collect()
        {
            HuijiSettings s = new HuijiSettings();
            s.HuijiKey = tbHuijiKey.Text.Trim();
            s.SitePrefix = HuijiSettings.NormalizeSitePrefix(tbSitePrefix.Text);
            s.TranslateUI = cbTranslate.Checked;
            return s;
        }

        private void BtnTest_Click(object sender, EventArgs e)
        {
            HuijiSettings s = Collect();
            Cursor = Cursors.WaitCursor;
            try
            {
                string url = HuijiSettings.BaseUrlFor(s.SitePrefix) + "/w/api.php?action=query&meta=siteinfo&siprop=general&format=json";
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;
                if (!string.IsNullOrEmpty(s.AuthKey)) req.Headers["X-authkey"] = s.AuthKey;
                if (!string.IsNullOrEmpty(s.HuijiKey))
                {
                    req.Headers["X-Cockpit-Api-Key"] = s.HuijiKey;
                    req.Headers["X-Huiji-Key"] = s.HuijiKey;
                }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string body = sr.ReadToEnd();
                    if (body.Contains("huiji-gate-denied"))
                    {
                        MessageBox.Show(this, "HTTP " + (int)resp.StatusCode + "，但灰机 API 仍提示未授权（huiji-gate-denied）。\n请检查 X-Huiji-Key 是否正确。", "测试结果",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(this, "HTTP " + (int)resp.StatusCode + "\n站点与认证头可用。", "测试结果");
                    }
                }
            }
            catch (WebException wex)
            {
                string detail = wex.Response != null ? "HTTP " + (int)((HttpWebResponse)wex.Response).StatusCode : wex.Message;
                MessageBox.Show(this, "失败：" + detail, "测试结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(this, "失败：" + ex.Message, "测试结果", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { Cursor = Cursors.Default; }
        }
    }

    internal static class HuijiBootstrap
    {
        private static bool prefixesRegistered;
        private static readonly object RegisterLock = new object();

        public static void Initialise()
        {
            HuijiAuthState.LoadFromFile();
            RegisterPrefixes();
            if (HuijiAuthState.Snapshot.TranslateUI)
                ChineseUI.Start();
        }

        private static void RegisterPrefixes()
        {
            lock (RegisterLock)
            {
                if (prefixesRegistered) return;
                HeaderWebRequestCreator creator = new HeaderWebRequestCreator();
                bool https = WebRequest.RegisterPrefix("https://", creator);
                bool http = WebRequest.RegisterPrefix("http://", creator);
                prefixesRegistered = https || http;
                HuijiAuthState.Log("注册请求前缀 https=" + https + " http=" + http);
            }
        }

        public static void AddMenu(ToolStripMenuItem optionsMenu, Form owner)
        {
            try
            {
                if (optionsMenu == null) return;
                foreach (ToolStripItem item in optionsMenu.DropDownItems)
                    if (item != null && item.Text == "灰机 Wiki 认证设置…") return;
                ToolStripMenuItem menuItem = new ToolStripMenuItem("灰机 Wiki 认证设置…");
                menuItem.Click += delegate
                {
                    using (HuijiSettingsDialog dlg = new HuijiSettingsDialog(HuijiAuthState.Snapshot))
                    {
                        if (dlg.ShowDialog(owner) == DialogResult.OK && dlg.Result != null)
                        {
                            HuijiAuthState.SaveToFile(dlg.Result);
                            MainForm mf = owner as MainForm;
                            if (mf != null) mf.ApplyHuijiSite(dlg.Result.SitePrefix);
                            MessageBox.Show("设置已保存，立即生效。", "AutoHuijiBrowser");
                        }
                    }
                };
                // First-class option (not a plugin): place it at the top of the Options menu.
                optionsMenu.DropDownItems.Insert(0, new ToolStripSeparator());
                optionsMenu.DropDownItems.Insert(0, menuItem);
            }
            catch (Exception ex) { HuijiAuthState.Log("添加菜单失败: " + ex.Message); }
        }
    }
}
