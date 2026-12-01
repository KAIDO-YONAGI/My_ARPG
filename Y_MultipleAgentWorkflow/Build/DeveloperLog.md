# Build Developer Log

## 维护规则

按项目约定记录带日期的任务事实、验证证据与维护计数，现行结论同步到对应 Guide。了解现状优先读取 Guide；需要任务历史时，只定位并读取最近一天或两天的相关条目，禁止整份日志载入上下文。只有任务需要追溯历史时才按日期、标题或关键词定向读取更早条目。读取范围不改变存储保留，删除具体历史条目须经用户明确确认。纯文档维护不增加业务计数。

Record completed task evidence, affected files/resources, validation, conclusions, and
maintenance count changes here.

## 2026-11-29 unity-mcp 改为项目内嵌包

- 写入的文件：`Packages/manifest.json` 删除 `com.coplaydev.unity-mcp` 的 `file:` 依赖行，当前依赖 46 条；`Packages/packages-lock.json` 删除对应锁定条目，当前锁定 65 条；`Packages/com.coplaydev.unity-mcp/` 为内嵌包，来自 `D:\Unity\Materials\com.coplaydev.unity-mcp-10.0.0`，699 个文件、3.32 MB；`ProjectConfig_Guide.md` §2.2 改记内嵌形态并删除失效的仓库外依赖约束，§3 编号顺延；`Router.md` 维护计数 `4/5 → 5/5`，复核本域 Guide 后归零 `0/5`。
- 依据的证据：内嵌目录与源目录各 699 个文件、3.32 MB，逐个文件 MD5 相同；两份清单经 `ConvertFrom-Json` 解析通过；`BackpackSystem_ForTest` 的同名内嵌包在 git 跟踪 691 个文件，包清单无该条目，锁定清单 `source` 为 `embedded`。
- 复核：`AndroidBuild_Guide.md` 与依赖形态无冲突，未改。编辑器未在本任务内启动；工程当前存在 `Library/CorruptedLibraryDetection`，重新打开时先重建 Library 再核验包解析。
- 外置目录 `D:\Unity\Materials\com.coplaydev.unity-mcp-10.0.0` 保留在磁盘，本工程不再引用。

## 2026-11-07 版本读取与技能命令回归验证

- 项目 EditMode 测试为 7 个文件、79 项：数值 24、焦点栈 15、寻路 6、对象池 5、掉落池 1、UI 回归 20、版本读取 8。按当前工作区清单维护测试基线。
- 在已打开的 Unity 2022.3.62f3 实例内通过临时 Editor 入口调用 `TestRunnerApi`，普通 NUnit 用例同步执行，结果由 `SaveResultToFile` 导出。XML 根节点 `result=Passed`、`total=80`、`passed=80`、`failed=0`、`skipped=0`，其中另有 Addressables 包的 `TestStub.RequiredTest` 1 项。结果为 `Logs/ui-version-editmode.xml`，临时入口验证后移除。
- 新覆盖包括独立读取者、绘制期间更新、同版本更换数据源、界面重开、一次初始化、技能命令拒绝与状态键缓存。版本读写分配测试在预热后执行 10000 次，分配为 0；该断言范围不包含 UI 文本绘制。
- 项目验证指南登记现有 Editor 内执行方式，并以 `ProjectVersion.txt` 和实际 Editor 安装同步版本。维护计数 `3/5 → 4/5`。

## 2026-11-01 快照刷新回归覆盖增加

`UICacheRegressionTests` 增加快照过期确认与集合只读性验证，金币只刷新金币文本的回归测试按无参刷新方法调用；EditMode 用例总数更新为 62。Unity Editor 编译成功；测试未执行，因为该工程的 Editor 仍打开。Build 维护计数更新为 `2/5 -> 3/5`。

## 2026-10-05 单元测试目录约定

**写入的文件**

- `TestBaseline_Guide.md`（`BUILD-TESTBASELINE-GUIDE`，Active）：§3.1 增加「新增单元测试统一放在 `Assets\Tests\Editor\`，命名空间用 `Gameplay.Tests`」，§1 线索表加入 `新增单元测试` / `测试放哪`，指向 §3.1。

**依据的证据路径**

- `Assets\Tests\Editor\` 下的 5 个测试文件；执行侧入口 `..\Workflow\Project_Validation_Guide.md` §3 C12。

**已核验**

- 测试目录下 5 个文件，命名空间均为 `Gameplay.Tests`，与 §2.1 一致。
- 删除旧包后 `Builds\Android\` 只剩 `My_ARPG-release.apk`。

## 2026-10-05 建立 Build 域权威文档

**写入的文件**

- `AndroidBuild_Guide.md`（`BUILD-ANDROID-GUIDE`，Active）
- `ProjectConfig_Guide.md`（`BUILD-PROJECTCONFIG-GUIDE`，Active）
- `TestBaseline_Guide.md`（`BUILD-TESTBASELINE-GUIDE`，Active）
- `Router.md`（由英文占位模板改写为项目中文 Router 格式）

**依据的证据路径**

- 构建：`..\..\Tools\UnityAndroid\Configure-UnityAndroidProxy.ps1`
- 配置：`..\..\ProjectSettings\ProjectVersion.txt`、`..\..\Packages\manifest.json`、`..\..\ProjectSettings\EditorBuildSettings.asset`、`..\..\ProjectSettings\ProjectSettings.asset`、`..\..\ProjectSettings\EditorSettings.asset`、`AddressableAssetsData` 目录
- 测试：`Tests/Editor` 目录下的 5 个测试文件、`AStarOpenHeap`、`CanvasFocusStack`、`MyEnums`、`Directory.Build.targets`

**本轮实际核验（均为只读，未运行 Unity、未修改工程文件）**

- 产物位置与体量：`Builds/` 下仅 `Android/`，`My_ARPG-release.apk` 为 28,509,358 字节，最后写入 2026-08-09 18:06:23。
- StreamingAssets：目录下仅含 `GameGuide.txt` 及其元文件，1372 字节，非 ASCII 改名修复已落地。
- 代理现状：`Configure-UnityAndroidProxy.ps1 -Action Status -SkipNetworkCheck` 输出 `State = Patched`、`SdkManagersFound = 1`、`GradleManaged = False`、`UserProxyHost/Port = 127.0.0.1 / 7890`；被补丁文件为 Editor 内置 cmdline-tools 6.0 的 `sdkmanager.bat`，其中含 UNITY_ANDROID_PROXY 标记块与注入 `%UNITY_ANDROID_SDKMANAGER_PROXY_ARGS%` 后的调用行，同目录存在 `.unity-android-proxy.original` 备份；用户级 `gradle.properties` 含六行 `systemProp.*` 代理属性，不含脚本标记。
- Editor 与工具链：`D:\Unity\Editor\2022.3.62f3c1\Editor\Unity.exe` 存在；内置 build-tools 有 `33.0.2`、`34.0.0`，各含 `apksigner.bat`。
- 场景：6 个构建场景文件在磁盘上全部存在。
- 测试计数：逐文件清点 `[Test]` = 24 + 15 + 6 + 5 + 2 = **52**，`[TestCase]`/`[UnityTest]`/`[TestFixture]`/`[Category]` 均为 0。
- 全仓检索 `-buildTarget` / `-executeMethod` / `BuildPipeline.` / `BuildPlayerOptions` 均无命中；唯一命中为 `-runTests -testPlatform EditMode`。

**维护计数**：`0/5` → 本轮为首次建立，未触发维护周期变更。
