# UiParticlelab

在这个 Unity 工程里开发 UI Particle，把改动推送到 GitHub，再让使用方通过 Unity Package Manager 更新到已验证的提交。

1. 使用 Unity Hub 打开仓库根目录，编辑器版本为 `6000.5.7f1`。
2. 进入 [演示场景](Assets/Samples/UI%20Particle/4.15.1/Demo/UIParticle_Demo.unity)，点击 Play，测试粒子和 UI 的前后关系。
3. 到 [Packages/com.coffee.ui-particle](Packages/com.coffee.ui-particle) 修改源码。该目录就是工程实际使用的插件。

## 其他工程的 Git 安装地址

```text
https://github.com/SunUnityTools/UiParticlelab.git?path=/Packages/com.coffee.ui-particle#main
```

仓库已公开。电脑需安装 Git，无需登录 GitHub 即可导入。更新方式与排查步骤见 [中文维护指南](DEVELOPMENT.md)。

源自 [mob-sakai/ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI) 的 4.15.1 版本。保留了 [原插件说明](Packages/com.coffee.ui-particle/README.md) 和 [MIT 许可证](Packages/com.coffee.ui-particle/LICENSE.md)。
