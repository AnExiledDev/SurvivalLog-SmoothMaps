Name: Smooth Maps
Summary: Stops the explore map and the contact map from lagging when a mod keeps time running on them, like Time Control can. The game then draws the whole world at full rate behind the map. Smooth Maps keeps a still picture there, so the map gets more of your graphics card, which helps most on laptops. Nothing goes into your save. Remove it any time.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

Survival Log stops time when you open a map, and shows a still picture of the world behind it. A mod that keeps time running on the map brings the whole world back, drawn at full rate behind a map that covers it. [url=https://www.nexusmods.com/survivallog/mods/47]Time Control[/url] does this when its PauseInOtherMenus setting is off. The map then only gets what's left of your graphics card, so it can stutter while the rest of the game runs fine. Smooth Maps keeps the still picture there while time runs, as the game does behind the bag, the stove and most other screens.

If time stops when you open a map, the game already does this and you don't need this mod.

[size=5]Main features[/size]
[list]
[*][b]Smooth maps[/b]: while the explore map or the contact map is open, the world behind it stays a still picture, even when time is running.[/*]
[*][b]Back to normal when it closes[/b]: the world moves again as soon as the map closes.[/*]
[*][b]Map timings in the log[/b]: each time a map closes, the log gets one line with how smooth it was.[/*]
[/list]
Smooth Maps adds nothing to your save and does not edit game files. You can remove it at any time.

On Mod Manager's Mods screen, the settings show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.2.24806. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 or newer. Smooth Maps does not load without it. The Toolkit is what makes a setting you change on the Mod Manager's Mods screen apply right away, without a restart.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url].[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\SmoothMaps.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]SmoothMaps.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
To turn Smooth Maps off without removing it, set [font=Courier New]FreezeWorldBehindMaps[/font] to [font=Courier New]false[/font] in [font=Courier New]BepInEx\config\com.dev.survivallog.smoothmaps.cfg[/font] while the game is closed, or on the Mod Manager's Mods screen. A change takes effect at once.

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-SmoothMaps]github.com/AnExiledDev/SurvivalLog-SmoothMaps[/url]

[line]
[size=5]简体中文[/size]

打开地图时，Survival Log 会暂停时间，地图背后的世界只显示一张静止画面。如果有模组让时间在地图界面继续走，整个世界就会在地图背后全速绘制，尽管你根本看不到。[url=https://www.nexusmods.com/survivallog/mods/47]Time Control[/url] 的 PauseInOtherMenus 设置关闭时就是这样。地图只能用显卡剩下的那点余力，所以游戏其他部分都很流畅，地图却会卡顿。Smooth Maps 会在时间继续走的时候保留这张静止画面，和游戏在背包、灶台等大多数界面背后的做法一样。

如果你打开地图时时间会暂停，游戏本身已经这样做了，不需要这个模组。

[size=5]主要功能[/size]
[list]
[*][b]地图流畅[/b]：打开探索地图或联络地图时，即使时间在走，背后的世界也保持为静止画面。[/*]
[*][b]关闭即恢复[/b]：地图一关闭，世界就恢复正常。[/*]
[*][b]日志记录地图帧数[/b]：每次关闭地图，日志里会写一行，记录这次打开地图时有多流畅。[/*]
[/list]
Smooth Maps 不会往存档里添加任何内容，也不会修改游戏文件，随时可以移除。

在 Mod Manager 的「模组」界面，设置支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.2.24806。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 或更新版本。没有它本模组不会加载。有了 Exiled's Toolkit，在 Mod Manager 的「模组」界面修改的设置会立即生效，无需重启。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url]。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\SmoothMaps.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]SmoothMaps.dll[/font]。

[size=5]配置[/size]
想关掉 Smooth Maps 又不想移除的话，在游戏关闭时把 [font=Courier New]BepInEx\config\com.dev.survivallog.smoothmaps.cfg[/font] 里的 [font=Courier New]FreezeWorldBehindMaps[/font] 改为 [font=Courier New]false[/font]，或在 Mod Manager 的「模组」界面修改。改动立即生效。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-SmoothMaps]github.com/AnExiledDev/SurvivalLog-SmoothMaps[/url]
