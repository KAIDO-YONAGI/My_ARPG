# SceneFlow Developer Log

## 维护规则

按项目约定记录带日期的任务事实、验证证据与维护计数，现行结论同步到对应 Guide。了解现状优先读取 Guide；需要任务历史时，只定位并读取最近一天或两天的相关条目，禁止整份日志载入上下文。只有任务需要追溯历史时才按日期、标题或关键词定向读取更早条目。读取范围不改变存储保留，删除具体历史条目须经用户明确确认。纯文档维护不增加业务计数。

Record completed task evidence, affected files/resources, validation, conclusions, and
maintenance count changes here.

## 2026-12-01 玩家出生位置改由事件下发

- `SceneChanger` 删除 `player` 字段与 `SetPlayerPostion`，加载完成时经新增 `PlayerSpawnEventSO` 广播出生位置；`OnSingletonInitialized` 随玩家落位逻辑一起删除，`initialPosition` 保留为广播位置的零值兜底。依据：`Assets/Scripts/Pipeline/Scene/SceneChanger.cs`。
- `PlayerLocator` 从纯坐标查询改为订阅出生位置广播并写入玩家根节点，承担原 `SceneChanger` 的落位逻辑。依据：`Assets/Scripts/Gameplay/Player/PlayerLocator.cs`。
- 资产与场景接线：新增 `Assets/GameSO/Events/PlayerSpawnEvent.asset` 与 `Pipeline.SO.Events.PlayerSpawnEventSO`，常驻场景的 `SceneChanger` 与 `PlayerLocator` 均引用该资产，`SceneChanger` 的 `player` 引用移除。
- 文档：`SceneFlow_Guide.md` §2.6、`Composition_Guide.md` §2.2/§2.3.1、`Layering_Guide.md` §2.3、`Assets_Guide.md` §2.1、`EventChannels_Guide.md` §2.1–§2.4 按当前实现更新。SceneFlow 维护计数 0/5 → 1/5。
- 验证：Roslyn `csc` 编译 `SceneChanger.cs`、`PlayerLocator.cs`、`PlayerSpawnEventSO.cs` 三个文件 0 error。

## 2026-12-01 场景切换流程收敛

- `SceneChanger` 移除加载进行中标记 `isLoading` 与必填引用断言：`OnLoadRequestEvent` 不再拒绝加载窗口内的请求，`OnSingletonInitialized` 只设置玩家初始位置，空场景组直接返回。依据：`Assets/Scripts/Pipeline/Scene/SceneChanger.cs`。
- 带过渡的请求在请求段播放淡入，`UnloadCurrentScenes` 先等待 `fadeDuration` 再逐个异步卸载，卸载与加载都在黑屏内完成；删除按卸载耗时补足过渡时长的实现。依据：`OnLoadRequestEvent`、`UnloadCurrentScenes`。
- 删除加载前的 `Application.CanStreamedLevelBeLoaded` 预检与加载后的有效性判定：加载段直接调 `SceneManager.LoadSceneAsync`，等待完成后按 `sceneName` 登记场景组。依据：`LoadScenesRoutine`。
- 文档：`SceneFlow_Guide.md` §1、§2.1、§2.3、§3.2 与 `SceneFlow/Router.md` 的能力边界按当前实现更新；`Composition_Guide.md` §2.3.3 去掉 `SceneChanger.isLoading` 条目并与 `Architecture/Router.md`、`Composition/Router.md` 的线索表同步；`Build/ProjectConfig_Guide.md` §3.2 的预检描述改为直接加载。维护计数 4/5 → 5/5，达到阈值后复核 `SceneFlow_Guide.md` 与实现一致，重置为 0/5。

## 2026-11-25 首次加载不再空等过渡时长

`SceneChanger.UnloadCurrentScenes` 增加 `targetFade` 参数：卸载段结束后只在本次请求带过渡时用 `WaitForSecondsRealtime` 补足 `fadeDuration`，无过渡的请求直接进入 `LoadScenesRoutine`。首次加载由 `SceneChanger.Start` 以 `isToFade = false` 发起，菜单场景加载前不再空等约 1 秒。证据：`SceneChanger` 的 `ChangeScenesRoutine`、`UnloadCurrentScenes`，常驻场景 `SceneChanger` 的 `fadeDuration` 取值；编辑器重编译后从 `Library/ScriptAssemblies/Assembly-CSharp.dll` 反射得到 `UnloadCurrentScenes(Boolean targetFade)`。同步按当前工作区更新 `SceneFlow_Guide.md`：§2.3 改写卸载等待条件与加载段描述，§2.6 删去代码中已不存在的 `objectsToUnableWhileMenuOrReset`。维护计数 3/5 → 4/5。

## 2026-11-02 音频常驻层与启动链路

`InitialScene` 的 `persistentScenes` 改为引用新增 `PersistentScene.asset`，先登记并加载常驻层，再由常驻层 `SceneChanger.Start` 打开菜单。音频管理器位于常驻层 GlobalManagers，接收现有场景完成事件播放加载音效。证据为两个场景文件、常驻场景 SO 与 `AudioPlayerManager`；未进入 Play 模式或运行测试。维护计数 2/5 → 3/5。

## 2026-10-05 建立 SceneFlow 权威文档

**写入的文件**

- `SceneFlow_Guide.md`，ID `SCENE-FLOW-GUIDE`，状态 Active
- `Router.md`，ID `BUS-SCENEFLOW`，维护计数 `0/5`
- 本文件

**依据的证据**

以下证据全部实际读过。

- 代码：`SceneChanger`、`PersistentSceneRegistry`、`Teleport`、`SceneDataForSave`、`CameraPixelSnap`、`InitialLoad`、`GameSceneSO`、`SceneLoadEventSO`、`ButtonSceneToggler`、`RetryButton`、`PlayerDamageController`、`SaveSystem`、`SaveDataManager`、`YSingleton`、`UIManager`
- 资产：5 个 GameSceneSO 资产与各自 meta、InitialScene、PersistentScene、Start 预制体、TitleButton 预制体、Teleport 预制体、AddressableAssetSettings、Scenes 组、`manifest.json`、EditorBuildSettings、ProjectSettings
- 全量检索：对全部产品脚本检索 `Addressables`、`AssetReference` 与 `AsyncOperationHandle`，命中 2 处注释、0 处调用；脚本 GUID 与场景、预制体引用逐条比对
- 历史：`git show e7c9ef8` 与 `git log e7c9ef8..HEAD` 查 InitialScene 的改动

**已核验的结论**

- `RequestSceneLoad` 是唯一入口，先广播后执行；现有 4 个调用方与 1 处启动自调用全部经该入口。
- `isLoading` 覆盖广播后到 `OnLoadCompleted` 的整窗，窗口内请求被 Warning 拒绝。
- 加载顺序、`CanStreamedLevelBeLoaded` 前置校验只报错不中断、`firstLoaded`、`currentScene`、`currentScenes[0]` 的取值规则。
- `PersistentSceneRegistry` 为纯静态 HashSet，按 `sceneName` 注册，在 `SubsystemRegistration` 复位。
- 存档键取 `GameSceneSO.SaveKey`，写入侧在 `SaveDataManager`，读回侧在 `SaveSystem` 与 `SceneDataForSave.gameScenes`。
- 构建场景列表 6 条及顺序；Addressables 在代码层零引用，数据层配置保持启用。
- 常驻场景列表当前指向 MenuScene。

**结论**

SceneFlow 域权威文档与 Router 已建立，维护计数保持 `0/5`。
