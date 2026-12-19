# AutoHuijiBrowser (AHB)

基于 [AutoWikiBrowser 6.5.1](https://sourceforge.net/projects/autowikibrowser/) 的 **灰机 Wiki 专用分支**，用于在灰机 Wiki（`www.huijiwiki.com`）上批量维护页面。项目遵循 **GNU GPL v2** 许可证（见 [LICENSE](LICENSE)），修改内容见 [AHB-CHANGES.md](AHB-CHANGES.md)。

## 功能特性

- **灰机 Wiki 专用**：首选项移除维基百科等平台/语言选择，固定为 `Custom + https://`；站点二级前缀沿用 AWB 原有的前缀输入框（`首选项 → 站点`），后缀显示 `.huijiwiki.com`。主站填 `www`，子站填其前缀（如 `dragonpit4`），对应 `https://<prefix>.huijiwiki.com/w/`。
- **自动附加过 CDN 认证头**：`X-authkey` 已内置在程序里，自动附加到所有 `*.huijiwiki.com` 请求，界面不需要也不提供填写项，不会发送到其他域名。
- **只需配置 X-Huiji-Key**：在「选项 → 灰机 Wiki 认证设置…」中只需填 `hj_` 开头的灰机授权 Key；Key 同时以 `X-Cockpit-Api-Key` 和 `X-Huiji-Key` 发送，内置「测试连接」。
- **内置中文界面**：运行时精确替换约 230 条已知英文界面标签，不修改编辑框中的文章内容，可在设置中关闭。
- **离线可启动**：启动不访问 `en.wikipedia.org`；未登录或未填 Key 时不会弹出阻塞式连接错误，而是记录日志并使用离线默认命名空间继续运行。
- **不依赖 MSBuild 的构建脚本**：使用 Roslyn `csc.exe` 与 `ResGen.exe` 直接编译，适合没有完整 Visual Studio IDE 的环境。

## 运行环境

- Windows 10 / 11
- .NET Framework 4.8.1（源码编译需要对应的引用程序集，通常随 Visual Studio Build Tools 安装）
- 源代码构建需要：Python 3、Roslyn `csc.exe`、`ResGen.exe`

## 快速开始

1. 下载或自行构建发行目录（含 `AutoHuijiBrowser.exe`、`WikiFunctions.dll`、`Newtonsoft.Json.dll`、`AutoHuijiBrowser.exe.config`）。
2. 将 `Default.huiji.xml` 复制为默认配置（首次运行建议执行，确保直接指向灰机 Wiki）：
   ```bat
   mkdir "%LOCALAPPDATA%\AutoHuijiBrowser"
   copy Default.huiji.xml "%LOCALAPPDATA%\AutoHuijiBrowser\Default.xml"
   ```
3. 运行 `AutoHuijiBrowser.exe`。
4. 打开 **选项 → 首选项 → 站点**，在站点前输入框填写二级前缀（默认 `www`，右侧固定后缀 `.huijiwiki.com`），点击确定。
5. 打开 **选项 → 灰机 Wiki 认证设置…**，填写 `hj_` 开头的 **灰机授权 Key / X-Huiji-Key**，点击「测试连接」，保存。
6. 正常登录使用。

> 未登录且未填 Key 时，灰机 API 可能返回 `huiji-gate-denied`（接口不对匿名程序化访问开放），这是预期行为；登录或填写有效 Key 后即可正常加载站点信息。

## 配置文件

- **默认偏好配置**：`%LOCALAPPDATA%\AutoHuijiBrowser\Default.xml`（模板见仓库内 `Default.huiji.xml`；实际站点以认证设置中的二级前缀为准）
- **灰机认证配置**：程序目录下的 `HuijiAuth.config`（纯文本 `key=value`，目前仅保存 `huijikey`、`siteprefix`、`translateui`，请勿提交到 Git）
- **环境变量覆盖**：
  - `WIKI_API_AUTH_KEY` → 静默覆盖内置 `X-authkey`（一般不需要设置）
  - `HUIJI_API_KEY` / `HUIJI_APIKEY` → 覆盖灰机授权 Key
- **运行日志**：程序目录 `HuijiAuth.log`（认证与请求头注册）、`AHB-error.log`（站点加载异常等）

## 从源码构建

```bat
python build.py
python package.py
```

构建产物输出到 `dist\`，包含 `AutoHuijiBrowser.exe`、`WikiFunctions.dll`、`Newtonsoft.Json.dll`、配置文件模板、README、LICENSE 等。

说明：

- `build.py` 会自动探测 Visual Studio 2022 Build Tools / VS 的 `csc.exe` 和 Windows SDK 的 `ResGen.exe`；也可通过环境变量 `AHB_CSC`、`AHB_RESGEN` 手动指定。
- 依赖库 `lib\Newtonsoft.Json.dll` 随仓库提供（Newtonsoft.Json 13.0.3，MIT 许可，见 `lib\LICENSE-Newtonsoft.Json.txt`）。
- `WikiFunctions\SvnInfo.cs` 与 `stubs\Microsoft.mshtml.dll` 在构建时自动生成，已加入 `.gitignore`。
- 可选：`python smoke_test.py` 启动 `dist\AutoHuijiBrowser.exe` 并检查进程是否稳定存活。

## 目录结构

```text
AWB/                 主程序源码（WinForms，.NET Framework）
WikiFunctions/       解析、API、会话、设置等通用库源码
Plugins/             上游示例插件源码
stubs/               编译期 mshtml 占位接口
lib/                 第三方依赖（Newtonsoft.Json）
build.py             编译脚本（Roslyn csc + ResGen）
package.py           打包脚本（生成 dist/）
smoke_test.py        启动冒烟测试
Default.huiji.xml    指向灰机 Wiki 的默认偏好配置模板
AWB_UI_中英对照表.tsv  中文界面词条对照表
LICENSE              GNU GPL v2 全文
NOTICE               版权与第三方组件声明
AHB-CHANGES.md       相对上游 AutoWikiBrowser 的修改说明
```

## 常见问题

**启动时提示无法连接站点？**
确认已填写灰机授权 Key 并重启；若仍失败，查看程序目录下 `AHB-error.log` 中的异常详情。未认证时程序会继续以离线模式启动，不影响填写配置。

**界面还是英文？**
在「选项 → 灰机 Wiki 认证设置…」中勾选「中文界面」，保存并重启。

**为什么没有维基百科等平台选项？**
本分支只面向灰机 Wiki，平台配置已在首选项和启动逻辑中裁剪。

**修改界面词条翻译？**
编辑 `AWB_UI_中英对照表.tsv` 或 `AWB/ChineseUI.cs` 中的词条后重新构建。

## 许可证与致谢

- 本项目是 AutoWikiBrowser 6.5.1 的分支，按 **GNU General Public License v2** 发布；原始版权归 AutoWikiBrowser 及其贡献者所有，详见 [LICENSE](LICENSE) 与 [NOTICE](NOTICE)。
- 本分支源代码：<https://github.com/SerGawen/AutoHuijiBrowser>
- 上游项目：<https://sourceforge.net/projects/autowikibrowser/>
- 第三方组件：Newtonsoft.Json 13.0.3（MIT License，见 `lib/LICENSE-Newtonsoft.Json.txt`）
- 本分支的修改与新增功能见 [AHB-CHANGES.md](AHB-CHANGES.md)。
