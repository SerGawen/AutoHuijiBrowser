/*
 * AutoHuijiBrowser (AHB) - Huiji Wiki authentication bootstrap.
 * Derived from HuijiAuthPlugin. GPL v2; see LICENSE and AHB-CHANGES.md.
 */
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace AutoWikiBrowser
{
    internal sealed class HuijiSettings
    {
        public bool Enabled = true;
        public string AuthKey = "EbKKuHMf3CWPQo";
        public string HuijiKey = "";
        public bool AliasHeader = true;
        public string HostSuffix = "huijiwiki.com";
        public bool AllHosts = false;
        public bool TranslateUI = true;

        public HuijiSettings Clone()
        {
            return new HuijiSettings
            {
                Enabled = Enabled, AuthKey = AuthKey, HuijiKey = HuijiKey,
                AliasHeader = AliasHeader, HostSuffix = HostSuffix,
                AllHosts = AllHosts, TranslateUI = TranslateUI
            };
        }

        public static HuijiSettings FromLines(string[] lines)
        {
            HuijiSettings s = new HuijiSettings();
            if (lines == null) return s;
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
                    case "enabled": if (bool.TryParse(v, out b)) s.Enabled = b; break;
                    case "authkey": s.AuthKey = v; break;
                    case "huijikey": s.HuijiKey = v; break;
                    case "aliasheader": if (bool.TryParse(v, out b)) s.AliasHeader = b; break;
                    case "hostsuffix": s.HostSuffix = v; break;
                    case "allhosts": if (bool.TryParse(v, out b)) s.AllHosts = b; break;
                    case "translateui": if (bool.TryParse(v, out b)) s.TranslateUI = b; break;
                }
            }
            string envAuth = Environment.GetEnvironmentVariable("WIKI_API_AUTH_KEY");
            if (!string.IsNullOrEmpty(envAuth)) s.AuthKey = envAuth.Trim();
            string envKey = Environment.GetEnvironmentVariable("HUIJI_API_KEY");
            if (string.IsNullOrEmpty(envKey)) envKey = Environment.GetEnvironmentVariable("HUIJI_APIKEY");
            if (!string.IsNullOrEmpty(envKey)) s.HuijiKey = envKey.Trim();
            return s;
        }

        public string[] ToLines()
        {
            return new[]
            {
                "# AutoHuijiBrowser settings",
                "enabled=" + Enabled,
                "authkey=" + AuthKey,
                "huijikey=" + HuijiKey,
                "aliasheader=" + AliasHeader,
                "hostsuffix=" + HostSuffix,
                "allhosts=" + AllHosts,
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
        private readonly CheckBox cbEnabled;
        private readonly TextBox tbAuthKey;
        private readonly TextBox tbHuijiKey;
        private readonly CheckBox cbAlias;
        private readonly TextBox tbHosts;
        private readonly CheckBox cbAllHosts;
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

            int w = 480, y = 16;
            cbEnabled = new CheckBox { Text = "启用（为灰机 Wiki 请求自动附加认证头）", Left = 20, Top = y, Width = w - 40, Checked = s.Enabled };
            y += 34;
            Controls.Add(new Label { Text = "X-authkey（过 CDN 用；内置默认值，可覆盖）", Left = 20, Top = y, Width = w - 40 });
            y += 20;
            tbAuthKey = new TextBox { Left = 20, Top = y, Width = w - 40, Text = s.AuthKey };
            y += 32;
            Controls.Add(new Label { Text = "灰机授权 Key / X-Huiji-Key（同时作为 X-Cockpit-Api-Key 发送，hj_ 开头；驾驶室 → 个人中心 → API 管理）", Left = 20, Top = y, Width = w - 40, Height = 36 });
            y += 38;
            tbHuijiKey = new TextBox { Left = 20, Top = y, Width = w - 40, Text = s.HuijiKey, UseSystemPasswordChar = true };
            y += 32;
            cbAlias = new CheckBox { Text = "同时写入 X-Huiji-Key 头（兼容旧接口，建议保留）", Left = 20, Top = y, Width = w - 40, Checked = s.AliasHeader };
            y += 30;
            Controls.Add(new Label { Text = "注入域名后缀（多个用 ; 分隔）", Left = 20, Top = y, Width = w - 40 });
            y += 20;
            tbHosts = new TextBox { Left = 20, Top = y, Width = w - 40, Text = s.HostSuffix };
            y += 32;
            cbAllHosts = new CheckBox { Text = "高级：对所有主机注入（不推荐）", Left = 20, Top = y, Width = w - 40, Checked = s.AllHosts };
            y += 30;
            cbTranslate = new CheckBox { Text = "中文界面：替换已知英文菜单/按钮（只改界面文字，不改文章内容）", Left = 20, Top = y, Width = w - 40, Checked = s.TranslateUI };
            y += 34;

            Button btnTest = new Button { Text = "测试连接", Left = 20, Top = y, Width = 100, Height = 28 };
            btnTest.Click += BtnTest_Click;
            Button btnOk = new Button { Text = "保存", Left = w - 180, Top = y, Width = 76, Height = 28, DialogResult = DialogResult.OK };
            Button btnCancel = new Button { Text = "取消", Left = w - 96, Top = y, Width = 76, Height = 28, DialogResult = DialogResult.Cancel };
            y += 40;
            ClientSize = new Size(w, y + 8);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { cbEnabled, tbAuthKey, tbHuijiKey, cbAlias, tbHosts, cbAllHosts, cbTranslate, btnTest, btnOk, btnCancel });
            btnOk.Click += delegate { Result = Collect(); Close(); };
        }

        private HuijiSettings Collect()
        {
            return new HuijiSettings
            {
                Enabled = cbEnabled.Checked,
                AuthKey = tbAuthKey.Text.Trim(),
                HuijiKey = tbHuijiKey.Text.Trim(),
                AliasHeader = cbAlias.Checked,
                HostSuffix = tbHosts.Text.Trim(),
                AllHosts = cbAllHosts.Checked,
                TranslateUI = cbTranslate.Checked
            };
        }

        private void BtnTest_Click(object sender, EventArgs e)
        {
            HuijiSettings s = Collect();
            Cursor = Cursors.WaitCursor;
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://www.huijiwiki.com/api.php?action=query&meta=siteinfo&format=json");
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;
                if (!string.IsNullOrEmpty(s.AuthKey)) req.Headers["X-authkey"] = s.AuthKey;
                if (!string.IsNullOrEmpty(s.HuijiKey))
                {
                    req.Headers["X-Cockpit-Api-Key"] = s.HuijiKey;
                    if (s.AliasHeader) req.Headers["X-Huiji-Key"] = s.HuijiKey;
                }
                using (WebResponse resp = req.GetResponse())
                    MessageBox.Show("HTTP " + (int)((HttpWebResponse)resp).StatusCode + "\n认证头已发送。", "测试结果");
            }
            catch (WebException wex)
            {
                string detail = wex.Response != null ? "HTTP " + (int)((HttpWebResponse)wex.Response).StatusCode : wex.Message;
                MessageBox.Show("失败：" + detail, "测试结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("失败：" + ex.Message, "测试结果", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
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
