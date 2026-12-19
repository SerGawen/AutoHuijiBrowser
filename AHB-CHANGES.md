# AutoHuijiBrowser (AHB) - 修改说明

本项目是 AutoWikiBrowser 6.5.1 的分支，遵循 GNU GPL v2（见 LICENSE）。
上游项目：https://sourceforge.net/projects/autowikibrowser/

## 相对上游的修改

1. 品牌改为 AutoHuijiBrowser (AHB)：程序集名、可执行文件名、窗口标题、关于框及用户可见的 AWB 字样改为 AHB / AutoHuijiBrowser；原版权声明与 GPL 许可证保留。
2. 站点固定为灰机 Wiki：首选项中移除维基百科等平台/语言选择，强制 Custom + https:// + www.huijiwiki.com/w/；新建偏好默认值同样指向灰机 Wiki。
3. 内置灰机认证：API 请求自动附加 X-authkey（过 CDN）与可配置的 X-Cockpit-Api-Key / X-Huiji-Key；菜单「选项 → 灰机 Wiki 认证设置…」可配置，配置存 HuijiAuth.config，支持环境变量覆盖。
4. 内置中文界面：运行时只精确替换约 230 条已知英文界面标签，不改动文章内容；可在认证设置中关闭。
5. 预生成指向灰机 Wiki 的默认设置（Default.huiji.xml），避免启动时访问被 DNS 污染的维基百科。
6. 离线可启动：移除启动时从 en.wikipedia.org 拉取 interwiki 列表的网络请求，改为内置列表；启动加载灰机站点信息失败时不再弹出阻塞式「Error connecting to wiki」对话框，而是记录到 AHB-error.log 并使用离线默认命名空间继续运行，保持 Huiji 站点配置不回落为维基百科。未登录/未填 Key 时 API 返回 huiji-gate-denied 属正常现象，填写认证信息并重启即可加载站点信息。
7. 修复资源清单名：Properties.Resources 的 ResourceManager 基名与嵌入资源名保持一致，解决 SplashImage 的 MissingManifestResourceException。
8. 构建脚本可移植化：build.py 不再依赖本机固定目录，依赖库放入 lib/，自动探测 Roslyn csc 与 ResGen，并提供 package.py 生成 dist/。
9. 修复灰机登录校验：自定义站点不再请求/解析 en.wikipedia.org 的 CheckPage/VersionJSON 全局版本页；CheckPageJSON 与 Project:AutoHuijiBrowser/Config 缺失或无效时安全回退默认配置，登录后不再出现「User check problem / Check page failed to load」。

## 源代码

完整源码及构建脚本即本仓库。使用 build.py 可通过 Roslyn csc + ResGen 重新构建，不依赖 MSBuild；使用 package.py 生成发行目录 dist/。
10. 构建改为 WinExe 子系统（/target:winexe），启动 AutoHuijiBrowser.exe 不再附带命令行黑框窗口。
11. 修复登录后仍无法加载站点：不再把灰机匿名访问的 huiji-gate-denied 错误响应缓存进 ObjectCache（有效期 5 天）；读取到错误缓存会自动丢弃并重新请求，登录后的站点信息可正常加载。
12. 认证设置从「插件」菜单迁移到核心「选项」菜单首位（选项 → 灰机 Wiki 认证设置…），不再挂在插件入口下；输入框标签明确标注 X-Huiji-Key / X-Cockpit-Api-Key。
13. 认证界面精简：X-authkey 改为内置并隐式自动携带，不再在界面显示或写入配置文件；认证设置只保留站点二级前缀、X-Huiji-Key（灰机授权 Key）和中文界面开关。
14. 新增灰机二级站点支持：认证设置中可填写/选择站点前缀（www 主站或子站前缀），预览并实际切换到 https://<prefix>.huijiwiki.com/w/，启动与保存后均立即生效。
15. 弹窗界面补齐汉化：新增约 140 条翻译，覆盖账号档案（Edit Profile / Profiles）、登录、首选项、插件管理、外部程序、错误处理等对话框；使用 WinForms Timer 在模态弹窗循环中也能及时翻译，并翻译档案列表列头。
16. 站点前缀回归原版 AWB 的 Fandom/Wikia 设计：在「首选项 → 站点」复用原有的前输入框 + 后缀标签（.huijiwiki.com），不再在认证弹窗里另造一套；认证弹窗仅保留 X-Huiji-Key 与中文界面开关。修复站点页遗留的 lblPostfix 占位文字显示。
17. 重做退出确认弹窗：标题/提示/按钮/复选框全部直接中文化，重新排布标签与按钮，修复原版 lblTimeAndEdits 与 lblDidYouSave 重叠的问题，并显示本次会话运行时长与编辑次数。
18. 更换默认启动图：按原尺寸 479×301 重新制作蓝色主题启动图，标题改为 AutoHuijiBrowser，副标题改为 The semi-automated Huiji Wiki editor，保留 GPL 声明与地球图标。
