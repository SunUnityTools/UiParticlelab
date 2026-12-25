# UI Particle 开发与更新

## 日常开发

在 Unity Hub 中打开本仓库的根目录 `UiParticlelab`。测试工程使用 Unity `6000.5.7f1`、URP 2D 和 uGUI。Unity 将 `Packages/com.coffee.ui-particle` 识别为嵌入包，修改后切回 Unity 即可编译。工程使用的插件和 Git 提交的插件是同一份文件。

| 维护内容 | 入口 |
| --- | --- |
| 子粒子收集与渲染列表 | [Runtime/UIParticle.cs](Packages/com.coffee.ui-particle/Runtime/UIParticle.cs) |
| Inspector 和 Refresh 按钮 | [Editor/UIParticleEditor.cs](Packages/com.coffee.ui-particle/Editor/UIParticleEditor.cs) |
| 排序辅助方法 | [Runtime/Utilities/ParticleSystemExtensions.cs](Packages/com.coffee.ui-particle/Runtime/Utilities/ParticleSystemExtensions.cs) |
| 粒子网格与材质 | [Runtime/UIParticleRenderer.cs](Packages/com.coffee.ui-particle/Runtime/UIParticleRenderer.cs) |
| 插件原始示例 | [Samples~/Demo](Packages/com.coffee.ui-particle/Samples~/Demo) |
| 可直接运行的示例副本 | [UIParticle_Demo.unity](Assets/Samples/UI%20Particle/4.15.1/Demo/UIParticle_Demo.unity) |

示例使用 StandaloneInputModule，开发工程的 Active Input Handling 设为 Both。测试副本的 Move 和 Unity-chan 图集源图采用无压缩导入，原插件中的资源保持原样。重新导入示例可能覆盖副本中的调整。

## 排序回归检查

1. 打开演示场景，进入 Play 模式。切换 Sibling Index 的 Back、Middle、Front，观察 Effects 节点是否依次移动到同级索引 0、1、2。
2. 在 Screen Space Camera 与 Overlay 之间切换，检查粒子、遮罩和控件是否正常显示。
3. 验证子粒子的内部排序时，单独检查编辑 Rendering Order、重新启用组件、点击 Refresh 和重新进入场景的表现。第一步只覆盖整组粒子和其他 UI 的前后关系。
4. 退出 Play 模式，确认控制台没有新增错误。修改发布内容时保留资源与脚本对应的 .meta 和 GUID。

## 在其他工程中更新插件

1. 在本仓库检查 `git status` 和差异，提交已验证的改动并推送到 `origin/main`。只有 `Packages/com.coffee.ui-particle` 下的内容会作为插件提供给使用方。
2. 在目标工程中打开 Window → Package Manager，选择 Install package from git URL，再次输入下方同一地址，主动重新解析 main。
3. 确认目标工程的 `Packages/packages-lock.json` 中 `com.coffee.ui-particle` 的 hash 与目标 Git 提交一致。验证插件后，按项目现有流程提交依赖文件。即使包的版本号没有变，Git 提交也可能已经不同。

```text
https://github.com/SunUnityTools/UiParticlelab.git?path=/Packages/com.coffee.ui-particle#main
```

Git 依赖会锁定到具体提交，推送到 GitHub 后，其他项目不会在每次打开时自动更新。需要固定到特定版本时，可把地址中的 `#main` 换为已验证的提交哈希或标签。团队成员和构建机可直接通过 HTTPS 拉取公开仓库，推送改动仍需写入权限。

## 同步原作者的修改

基线为 [4.15.1 · d3d52f0](https://github.com/mob-sakai/ParticleEffectForUGUI/commit/d3d52f0ba9eff5e170cbea967154709965d1d61e)。上游另有名称相似的 `v4.15.1` 标签，指向不同的提交。

本机已配置 `origin` 为 SunUnityTools 组织的公开仓库，`upstream` 为原作者的只读来源。换电脑重新克隆后，可以用以下命令补充上游。

```sh
git remote add upstream https://github.com/mob-sakai/ParticleEffectForUGUI.git
git remote set-url --push upstream DISABLED
```

同步前确保工作区干净。在独立分支上把上游的根目录映射到插件子目录。若有冲突，检查每个冲突文件，特别是 .meta 和序列化字段。

```sh
git switch main
git pull --ff-only origin main
git fetch upstream main
git log --oneline HEAD..upstream/main
git switch -c sync/upstream-review
git merge -Xsubtree=Packages/com.coffee.ui-particle upstream/main
```

核对改动范围，复测后把审核通过的改动合并回自己的 main。
