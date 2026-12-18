![](images/icon.png)

# Gearset Helper（繁體中文伺服器版 / Dalamud API 13）

《最終幻想XIV》繁體中文伺服器用的 [KhloeLeclair/GearsetHelperPlugin](https://github.com/KhloeLeclair/GearsetHelperPlugin)（作者 Khloe Leclair）分支，給 [cycleapple/XIVTCLauncher](https://github.com/cycleapple/XIVTCLauncher) 搭配 [yanmucorp/Dalamud](https://github.com/yanmucorp/Dalamud) **API 13 / .NET 9** 使用，介面為繁體中文。

它會在角色與查看視窗旁顯示能力值、食物、鑲嵌與降等同步的估算，並可把裝備匯出到 Etro、Ariyala、XivGear 或 Teamcraft 清單。

**不要裝到官方 Dalamud API 14／15**（國際服 XIVLauncher）。這個組建只給繁體中文伺服器。

## 下載

- 發行頁：https://github.com/pollyhaei-ai/GearsetHelperPlugin/releases/tag/api13-tw-2.6.0.2
- 壓縮檔：[GearsetHelperPlugin-api13-tw-2.6.0.2.zip](https://github.com/pollyhaei-ai/GearsetHelperPlugin/releases/download/api13-tw-2.6.0.2/GearsetHelperPlugin-api13-tw-2.6.0.2.zip)

版本 `2.6.0.2`（`Dalamud.NET.Sdk` 13.1.0）。壓縮檔裡是一個 `GearsetHelperPlugin` 資料夾，含 `GearsetHelperPlugin.dll`、`GearsetHelperPlugin.json`（`DalamudApiLevel` 13）與 `i18n/`。

## 安裝

1. 在 XIVTCLauncher 啟用 Dalamud，進過一次遊戲讓資料夾出現，然後**關閉遊戲**。
2. 下載上面的 zip，解壓到你登入時使用的 dev plugins 資料夾。`dll` 和 `json` 要在同一層，不要再多包一層：

```text
%AppData%\FFXIVSimpleLauncher\Dalamud\Config\devPlugins\GearsetHelperPlugin\
```

帳號如果用自己的插件設定檔，改放：

```text
%AppData%\FFXIVSimpleLauncher\Profiles\<設定檔 ID>\Dalamud\devPlugins\GearsetHelperPlugin\
```

3. 進遊戲後用 `/xldev` 啟用 Gearset Helper。同一個視窗可以重新載入。

## 語言

Dalamud 的介面語言選 **繁體中文** 時，會載入 `i18n/tw.json`。即使 Dalamud 回報的語言代碼是 `zh`、`zh-TW` 或 `zh-HK`，這個組建也會自動對應到繁體中文，不會變回英文。遊戲裡的物品與能力名稱來自用戶端資料，本來就是繁體中文伺服器的用語；這個翻譯只涵蓋插件自己的介面。

## 使用說明

- **品級同步**：等級 100 時，預設品級同步會自動跟隨目前裝備中最高的品級，不會把現有裝備降等計算。想模擬同步到較低品級時，在視窗裡手動填入品級即可（上限 999）。
- **戰鬥公式**：使用「黃金的遺產」時期的社群公式（等級 100 基礎值與係數），估算結果僅供參考。
- **匯出**：可匯出到 Etro（需登入或 API 金鑰）、Ariyala、XivGear（複製 JSON 貼上）或 Teamcraft 清單。生產／採集職業不能匯出到 XivGear。

## 來源

基於 [KhloeLeclair/GearsetHelperPlugin](https://github.com/KhloeLeclair/GearsetHelperPlugin)，作者 Khloe Leclair。授權是本倉庫的 [MIT](LICENSE)。Copyright (c) 2022 Khloe Leclair。

## 自行編譯

`Dalamud.NET.Sdk` 13.1.0 對本機的 `Dalamud.dll` 編譯。把 `DALAMUD_HOME` 指到 yanmucorp Dalamud 裡含有 `Dalamud.dll` 的目錄（[發行檔](https://github.com/yanmucorp/Dalamud/releases) 的 `latest.7z`，或 XIVTCLauncher 的 `Injector`）。沒有設定時，SDK 會去官方啟動器的 `%AppData%\XIVLauncher\addon\Hooks\dev\`。

1. 安裝 .NET 9 SDK。`global.json` 指定 `9.0.100`，並在 9.0 功能帶內向前相容。
2. 在這個目錄執行 `dotnet build -c Release -p:EnableWindowsTargeting=true`。

專案目標是 `net9.0-windows7.0`。建置會把 `GearsetHelperPlugin/i18n` 複製到輸出目錄，執行時從組件旁邊的 `i18n` 讀取。

## 截圖

以下是上游介面，這個分支的插件文字在繁體中文設定下會換成 `tw.json`。

![](images/image1.png)
![](images/image2.png)
![](images/image3.png)

## English

Fork of [KhloeLeclair/GearsetHelperPlugin](https://github.com/KhloeLeclair/GearsetHelperPlugin) by Khloe Leclair (MIT), for the Traditional Chinese server: yanmucorp Dalamud API 13 / .NET 9 and XIVTCLauncher, with a Traditional Chinese UI. Do not install this on official Dalamud API 14 or 15.

Download [GearsetHelperPlugin-api13-tw-2.6.0.2.zip](https://github.com/pollyhaei-ai/GearsetHelperPlugin/releases/download/api13-tw-2.6.0.2/GearsetHelperPlugin-api13-tw-2.6.0.2.zip) and extract `GearsetHelperPlugin\` into `%AppData%\FFXIVSimpleLauncher\Dalamud\Config\devPlugins\` (or `Profiles\<id>\Dalamud\devPlugins\` when the account uses its own profile). Enable it in `/xldev`.

The Traditional Chinese UI loads from `i18n/tw.json`; language codes `zh`, `zh-TW` and `zh-HK` are mapped onto it automatically. Item names come from the game client. At level 100 the default item-level sync follows the highest equipped item level instead of a fixed cap; type a lower value to simulate syncing down.
