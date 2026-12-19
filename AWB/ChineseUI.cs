/*
 * ChineseUI - runtime Chinese translation for AWB 6510.
 * Only exact matches of known English UI labels are replaced.
 * Article text, page titles and other user data are never touched.
 */
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AutoWikiBrowser
{
    internal static class ChineseUI
    {
        private static readonly Dictionary<string, string> Map = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "Word wrap", "自动换行" },
            { "&Undo", "&撤销" },
            { "Cu&t", "剪&切" },
            { "&Copy", "&复制" },
            { "&Paste", "&粘贴" },
            { "Past&e more", "粘贴&更多" },
            { "&Configure...", "&配置…" },
            { "Select &all", "全&选" },
            { "Save text to file", "保存文本到文件" },
            { "&Go to line", "转到&行" },
            { "Enter line number", "输入行号" },
            { "Insert...", "插入…" },
            { "Guess birth/death cats", "猜测生卒年分类" },
            { "Category", "分类" },
            { "Insert tag", "插入模板" },
            { "Human name DEFAULTSORT", "人名默认排序" },
            { "Human name disambig tag", "人名消歧义模板" },
            { "Wikify", "维基化" },
            { "Cleanup", "清理" },
            { "Speedy delete", "快速删除" },
            { "Disambiguation", "消歧义" },
            { "Uncategorised", "未分类" },
            { "Stub", "小作品" },
            { "Convert list to", "转换列表为" },
            { "* List", "* 列表" },
            { "# List", "# 列表" },
            { "Unicodify selected", "所选内容 Unicode 化" },
            { "Bypass all redirects", "跳过所有重定向" },
            { "Fix all excess &whitespace", "修复所有多余&空白" },
            { "&Re-parse", "&重新解析" },
            { "Comment selected", "注释所选内容" },
            { "&Open page in browser", "在浏览器中&打开页面" },
            { "Open tal&k page in browser", "在浏览器中打开讨论&页" },
            { "Open page &history in browser", "在浏览器中打开页面&历史" },
            { "Open text selection in browser", "在浏览器中打开所选文本" },
            { "Replace text with &last edit", "用上次编辑&替换文本" },
            { "Un&do all changes", "&撤销所有更改" },
            { "&File", "&文件" },
            { "R&eset to original default settings", "恢复为原始&默认设置" },
            { "&Open settings...", "&打开设置…" },
            { "&Recent settings", "&最近设置" },
            { "&Save settings", "&保存设置" },
            { "Save settings &as...", "另存设置&为…" },
            { "Save settings as &default", "保存设置为&默认" },
            { "Log &in/&Profiles...", "登&录/&配置文件…" },
            { "Log out", "退出登录" },
            { "Re&fresh status/typos", "刷&新状态/拼写错误" },
            { "E&xit", "退&出" },
            { "&View", "&视图" },
            { "Show &toolbar", "显示&工具栏" },
            { "Show control &panel", "显示控制&面板" },
            { "&Enlarge edit box", "&放大编辑框" },
            { "Show edit box tool&bar", "显示编辑框工具&栏" },
            { "Display &false positives button", "显示&误报按钮" },
            { "&List", "&列表" },
            { "&Keep alphabetized", "&保持字母顺序" },
            { "Remove &duplicates", "删除&重复项" },
            { "Remove non-&main space", "删除非&主空间" },
            { "Con&vert to talk pages", "转换为&讨论页" },
            { "Convert &from talk pages", "从讨论页&转换" },
            { "Fi&lter...", "筛&选…" },
            { "&Save list...", "&保存列表…" },
            { "Clear current list", "清空当前列表" },
            { "&Plugins", "&插件" },
            { "&Load...", "&加载…" },
            { "&Manager...", "&管理器…" },
            { "&Options", "&选项" },
            { "&Preferences...", "&首选项…" },
            { "Default Edit &Summaries...", "默认编辑&摘要…" },
            { "A&uto save settings file every 10 pages", "每 10 页&自动保存设置文件" },
            { "Use pre-parse m&ode", "使用预解析&模式" },
            { "Follow r&edirects", "跟随&重定向" },
            { "Apply &changes automatically", "自动应用&更改" },
            { "Auto &focus end of the edit box", "自动&聚焦编辑框末尾" },
            { "Do &not use section edit summaries", "不&使用段落编辑摘要" },
            { "Restrict {{&DEFAULTSORT}} change/addition", "限制 {{&DEFAULTSORT}} 更改/添加" },
            { "Restrict orphan tag addition to linkless pages", "限制向无链接页面添加孤儿模板" },
            { "Do not apply &WP:MOS fixes", "不应用 &WP:MOS 修复" },
            { "Highlight s&yntax in edit box", "在编辑框中高亮&语法" },
            { "Highlight Find matches", "高亮查找匹配项" },
            { "Highlight errors", "高亮错误" },
            { "Mark all as &minor", "全部标记为&小编辑" },
            { "Sort &interwiki links", "排序&跨维基链接" },
            { "Replace &reference tags", "替换&参考文献标签" },
            { "&Tools", "&工具" },
            { "Make &module", "制作&模块" },
            { "&External processing", "&外部处理" },
            { "C# Eval", "C# 求值" },
            { "Regex &tester", "正则&测试器" },
            { "&Database scanner", "&数据库扫描器" },
            { "List &comparer", "列表&比较器" },
            { "List &splitter", "列表&拆分器" },
            { "Reset saved/skipped counts", "重置已保存/已跳过计数" },
            { "Submit stats", "提交统计" },
            { "Profile &typos", "分析&拼写错误" },
            { "Invalidate cache", "使缓存失效" },
            { "&Help", "&帮助" },
            { "Usage &statistics", "使用&统计" },
            { "Check for &updates", "检查&更新" },
            { "&About", "&关于" },
            { "User:", "用户:" },
            { "Wikipedia", "维基百科" },
            { "New: 0", "新增: 0" },
            { "Skipped: 0", "已跳过: 0" },
            { "Edits: 0", "编辑: 0" },
            { "Edits/min: 0", "编辑/分钟: 0" },
            { "Pages/min: 0", "页面/分钟: 0" },
            { "Timer: 0", "计时器: 0" },
            { "Sk&ip", "跳&过" },
            { "&Diff", "&差异" },
            { "&Save", "&保存" },
            { "Preview", "预览" },
            { "Start", "开始" },
            { "Stop", "停止" },
            { "&Find", "&查找" },
            { "False", "否" },
            { "Enabled", "已启用" },
            { "Append", "追加" },
            { "Prepend", "前置" },
            { "Apply general fixes", "应用常规修复" },
            { "Auto tag", "自动标记" },
            { "Unicodify whole page", "整页 Unicode 化" },
            { "Find and replace", "查找和替换" },
            { "Resave (\"nudge\")  if stuck", "卡住时重新保存（“轻推”）" },
            { "Lock", "锁定" },
            { "Minor edit", "小编辑" },
            { "Auto shutdown", "自动关机" },
            { "Protect", "保护" },
            { "&Move", "&移动" },
            { "Delete", "删除" },
            { "Template substitution", "模板替换" },
            { "&Watch", "&监视" },
            { "Load links", "加载链接" },
            { "Delink selection", "取消所选链接" },
            { "Advanced settings", "高级设置" },
            { "Normal settings", "普通设置" },
            { "No changes are made", "未做任何更改" },
            { "Edit blocked by spam filter", "编辑被垃圾信息过滤器阻止" },
            { "Page is in &use", "页面&正在使用中" },
            { "Only whitespace", "仅空白字符" },
            { "Only genfixes", "仅常规修复" },
            { "Only minor genfixes", "仅小幅度常规修复" },
            { "Only casing", "仅大小写" },
            { "Page is redirect", "页面是重定向" },
            { "No alerts", "无警报" },
            { "Page contains no links", "页面不含链接" },
            { "Exists", "存在" },
            { "Doesn't exist", "不存在" },
            { "Don't care", "不关心" },
            { "Skip page if first nudge doesn't help", "首次轻推无效则跳过页面" },
            { "Reset counter", "重置计数器" },
            { "Total nudges: 0", "轻推总数: 0" },
            { "Suppress \"using AWB\" in edit summary", "在编辑摘要中隐藏“using AWB”" },
            { "&Auto save", "&自动保存" },
            { "&Delay", "&延迟" },
            { "Max edits", "最大编辑数" },
            { "Case sensitive", "区分大小写" },
            { "Regex", "正则" },
            { "Skip if no cat changed", "类别未更改则跳过" },
            { "Remove sortkey", "移除排序键" },
            { "only minor replacement made", "仅做了小幅替换" },
            { "no replacement", "无替换" },
            { "Alerts", "警报" },
            { "Multiple wiki-links:", "多个维基链接:" },
            { "Page statistics", "页面统计" },
            { "Words:", "字数:" },
            { "Interwiki links:", "跨维基链接:" },
            { "Dates O/I/A:", "日期 O/I/A:" },
            { "Categories:", "分类:" },
            { "Images:", "图像:" },
            { "Links:", "链接:" },
            { "Skip if no typo fixed", "未修正拼写错误则跳过" },
            { "Skip if no file changed", "文件未更改则跳过" },
            { "Only cosmetic changes", "仅外观更改" },
            { "Regex typo fixing", "正则拼写修正" },
            { "Skip page when no disambiguations made", "未做消歧义则跳过页面" },
            { "Sort meta data after", "之后排序元数据" },
            { "Open history in browser", "在浏览器中打开历史" },
            { "Refresh history", "刷新历史" },
            { "Diff", "差异" },
            { "Save", "保存" },
            { "Pages: ", "页面: " },
            { "AutoWikiBrowser", "AutoWikiBrowser" },
            { "&Show", "&显示" },
            { "&Hide", "&隐藏" },
            { "Options", "选项" },
            { "Skip if", "跳过条件" },
            { "Automatic changes", "自动更改" },
            { "Auto changes skip options", "自动更改跳过选项" },
            { "More...", "更多…" },
            { "&Files", "&文件" },
            { "&With File:", "使用&文件:" },
            { "Append/Prepend &text", "追加/前置&文本" },
            { "newlines", "换行符" },
            { "&Use", "&使用" },
            { "&Categories", "&分类" },
            { "Disambig", "消歧义" },
            { "&Variants", "&变体" },
            { "characters for context", "上下文字符数" },
            { "Use ±", "使用 ±" },
            { "Link to disambiguate", "要消歧义的链接" },
            { "Enable disambi&guation", "启用消&歧义" },
            { "Skip", "跳过" },
            { "Text", "文本" },
            { "General skip options", "常规跳过选项" },
            { "Page", "页面" },
            { "Default Summary", "默认摘要" },
            { "clean up", "清理" },
            { "Find", "查找" },
            { "Bots", "机器人" },
            { "Shutdown", "关机" },
            { "Standby", "待机" },
            { "Hibernate", "休眠" },
            { "Restart", "重启" },
            { "Nudge timer", "轻推计时器" },
            { "Auto save", "自动保存" },
            { "seconds between edits", "编辑间隔秒数" },
            { "Sorry, these options\nare available only\nfor approved bots.", "抱歉，这些选项\n仅供已批准的机器人使用。" },
            { "Make list", "制作列表" },
            { "Edit box", "编辑框" },
            { "History", "历史" },
            { "What links here", "链入页面" },
            { "Logs", "日志" },
            { "Page Logs", "页面日志" },
            { "Typos", "拼写错误" },
            { "On this page", "本页" },
            { "Overall statistics", "总体统计" },
            { "Total:", "总计:" },
            { "No change:", "无更改:" },
            { "Typos/save:", "拼写错误/保存:" },
        };

        private static bool started;

        public static void Start()
        {
            if (started) return;
            started = true;
            Application.Idle += OnIdle;
            TranslateOpenForms();
        }

        private static void OnIdle(object sender, EventArgs e)
        {
            TranslateOpenForms();
        }

        private static void TranslateOpenForms()
        {
            try
            {
                foreach (Form f in Application.OpenForms)
                    TranslateControl(f);
            }
            catch { }
        }

        private static void TranslateControl(Control c)
        {
            if (c == null) return;

            // Never translate editable content or user data.
            bool editable = c is TextBoxBase || c is ComboBox || c is ListBox || c is ListView || c is DataGridView;
            if (!editable)
                TryTranslateText(c);

            ToolStrip ts = c as ToolStrip;
            if (ts != null)
            {
                foreach (ToolStripItem item in ts.Items)
                    TranslateItem(item);
            }

            ContextMenuStrip cms = c.ContextMenuStrip;
            if (cms != null)
            {
                foreach (ToolStripItem item in cms.Items)
                    TranslateItem(item);
            }

            TabControl tc = c as TabControl;
            if (tc != null)
            {
                foreach (TabPage page in tc.TabPages)
                    TryTranslateText(page);
            }

            foreach (Control child in c.Controls)
                TranslateControl(child);
        }

        private static void TranslateItem(ToolStripItem item)
        {
            if (item == null) return;
            string t;
            if (Map.TryGetValue(item.Text, out t))
                item.Text = t;

            ToolStripMenuItem mi = item as ToolStripMenuItem;
            if (mi != null && mi.DropDownItems.Count > 0)
            {
                foreach (ToolStripItem sub in mi.DropDownItems)
                    TranslateItem(sub);
            }
        }

        private static void TryTranslateText(Control c)
        {
            if (c == null) return;
            string t;
            if (Map.TryGetValue(c.Text, out t))
                c.Text = t;
        }
    }
}
