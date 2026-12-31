# 梧湾高中 · Wuwan High School

**Unity 6 + URP · 0.5.1 · 历史归档 / Archived**

这是一个第一人称中国高中生活模拟游戏。选择走读或住校，在虚构的梧湾高中度过开学第一个月，参加课堂活动、结交同学、完成诊断考并查看九月月报。本版本已停止维护。

Experience the first month at a fictional Chinese high school. Commute or live on campus, meet classmates, take a diagnostic exam and see how September went. This repository preserves version 0.5.1 and is no longer maintained.

![教室 / Classroom](Docs/classroom.png)

| 清晨 / Morning | 夜晚 / Night |
| --- | --- |
| ![清晨](Docs/morning.png) | ![夜景](Docs/night.png) |

## 构建与验证 / Build and verify

Windows x64 · Unity 6000.0.62f1 · URP 17.0.4 · Node.js 18+

安装 Windows Build Support，在项目根目录运行以下命令。先将 $editor 设为 Unity.exe 的完整路径。首次导入需要访问 Unity 包注册表，重新导入课桌源模型可能还需要 Blender。命令会先检查 RTX 3050 独显，再指定 D3D11 设备。输出为 Build/Unity/高中模拟器.exe。

Install Windows Build Support. Set $editor to the full path of Unity.exe before running these commands from the repository root. Initial import needs the Unity package registry and may use Blender to import the desk. The adapter check selects the RTX 3050 before starting the editor. The build is written to Build/Unity/.

~~~powershell
node Assets/verify-assets.mjs Assets
. ./ArtAudit/Gpu.ps1
if ($null -eq $gpuIndex -or $gpuIndex -lt 0) { throw 'No matching GPU' }
& $editor -batchmode -quit -force-d3d11 -force-device-index $gpuIndex -projectPath "$PWD" -buildTarget Win64 -executeMethod HighSchoolSimulator.Editor.SchoolBuild.Build -logFile "$PWD/build.log" | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'Check build.log' }
~~~

打开编辑器后可在 School 菜单选择 Open September 或 Build Windows x64。运行游戏时同样指定独显。存档位于 Application.persistentDataPath/Saves。

The School menu opens the September scene and builds for Windows x64. Use the dedicated GPU to play. Saves live under Application.persistentDataPath/Saves.

~~~powershell
& './Build/Unity/高中模拟器.exe' -force-d3d11 -force-device-index $gpuIndex
~~~

## 操作 / Controls

| 按键 / Key | 操作 / Action |
| --- | --- |
| WASD · 鼠标 / Mouse | 移动并环顾 / Walk and look |
| Shift · Space | 跑步、跳跃 / Run and jump |
| E · F | 互动、快进 / Interact and advance time |
| Tab · M | 查看地图 / Map |
| T · C · J | 日程、同学录、日记 / Schedule, classmates and journal |
| F5 · F9 | 保存、读档 / Save and load |
| Esc | 暂停 / Pause |

## 许可 / Licensing

原创代码采用 [MIT](LICENSE) 许可。素材、字体和第三方组件见 [许可说明](ThirdPartyNotices.txt) 与 [素材登记表](Assets/specs/specs.json)。

Project code uses the [MIT license](LICENSE). See [third-party notices](ThirdPartyNotices.txt) and the [asset registry](Assets/specs/specs.json) for content and dependency terms.
