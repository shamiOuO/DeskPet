# MustelidaePet 打包說明

## 一鍵打包（建議）
在專案根目錄執行：

```powershell
.\package.ps1
```

輸出：
- 發佈資料夾：`dist\win-x64\`
- 可發送壓縮包：`dist\MustelidaePet-v0.1.0-win-x64.zip`

## 參數

```powershell
.\package.ps1 -Runtime win-x64
```

```powershell
.\package.ps1 -Runtime win-x64 -Version 0.2.0
```

## Visual Studio 發佈（可選）
已提供發佈設定檔：
- `MustelidaePet/Properties/PublishProfiles/FolderProfile.pubxml`

使用此 profile 發佈時，輸出會到：
- `MustelidaePet/publish/win-x64/`

## 備註
- 目前設定為 `SelfContained + SingleFile`，目標機器通常不需先安裝 .NET。
- 若目標是 32 位元 Windows，可改成 `-Runtime win-x86`。
- 若未指定 `-Version`，會優先讀取 `MustelidaePet.csproj` 的 `<Version>`。
