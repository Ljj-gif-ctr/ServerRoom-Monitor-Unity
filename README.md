# 🖥️ 3D 机房监控系统 (Unity)

一个基于 Unity 引擎开发的工业级机房监控系统模拟。实现了实时数据监控、阈值报警、3D可视化反馈和完整的历史日志功能。

![演示截图](截图/效果图1.png) <!-- 稍后上传截图 -->

## ✨ 功能特性

- **实时监控**：模拟三个独立机柜的 CPU 使用率
- **智能报警**：超过自定义阈值时，3D 模型变红并闪烁警示
- **历史记录**：完整的报警开始/恢复时间线记录
- **交互设置**：每个机柜可独立设置报警阈值
- **专业UI**：包含顶部全局报警栏和右侧历史面板

## 🎮 快速体验

1. 下载最新发布版：[下载链接](https://github.com/Ljj-gif-ctr/ServerRoom-Monitor-Unity/releases)
2. 解压压缩包
3. 运行 `Demo.exe`
4. 拖动滑块设置阈值，观察监控效果

## 🛠️ 技术实现

### 核心技术栈
- **引擎**: Unity 2022.3 LTS
- **语言**: C#
- **UI框架**: Unity UI + TextMeshPro
- **开发工具**: Visual Studio 2022

### 核心架构
mermaid
graph TD
A[数据模拟] --> B[阈值检测]
B --> C{是否超阈值?}
C -->|是| D[触发报警]
C -->|否| E[状态正常]
D --> F[3D模型变色]
D --> G[记录历史日志]
D --> H[更新报警面板]
### 关键代码片段
csharp
// 报警状态机逻辑
if (isOverThreshold && !cabinetAlarmStates[i])
{
// 触发报警
cabinetAlarmStates[i] = true;
StartCoroutine(FlashCabinetCoroutine(cab.cabinetModel, i));
alarmHistory.AddAlarmLog(i, cpuValue, "报警开始");
}
## 📁 项目结构
Assets/
├── Scripts/
│ ├── MachineRoomMonitor.cs # 主监控逻辑
│ └── AlarmHistoryManager.cs # 历史记录管理
├── Scenes/
│ └── MainScene.unity # 主场景
└── Prefabs/ # UI预制体
## 📸 效果展示

| 监控面板 | 报警状态 |
|---------|---------|
| ![正常状态](截图/正常状态.png) | ![报警状态](截图/报警状态.png) |

## 🚀 如何运行项目

1. 克隆本仓库到本地：
bash
git clone https://github.com/Ljj-gif-ctr/ServerRoom-Monitor-Unity.git
2. 用 Unity 2022.3+ 打开项目

3. 打开 `Scenes/MainScene.unity`

4. 点击 Play 运行

## 📄 开源协议

本项目采用 MIT 协议 - 查看 [LICENSE](LICENSE) 文件了解详情

## 📮 联系作者

- **GitHub**: [Ljj-gif-ctr](https://github.com/Ljj-gif-ctr)
- **项目地址**: https://github.com/Ljj-gif-ctr/ServerRoom-Monitor-Unity
