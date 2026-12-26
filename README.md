# TC-SC-Switch｜微軟注音繁簡切換

[![Download](https://img.shields.io/badge/Download-Windows%20EXE-0078D4?style=for-the-badge&logo=github)](https://github.com/Shen1789/TC-SC-Switch/releases/latest/download/ZhuyinToggle.exe)

用熟悉的注音鍵盤輸入繁體或簡體中文。每執行一次 `ZhuyinToggle.exe` 就會切換一次，螢幕右下角會短暫顯示目前的輸出模式。

> **簡體模式輸入提醒**
>
> 微軟注音在繁體和簡體模式下，部分字詞的注音或聲調可能不同。
>例如，輸入「一个」時，
>如果「个」用輕聲(ㄍㄜ˙)打不出來，
>可以試試四聲（ㄍㄜˋ）。
>
> 如果「略」（ㄌㄩㄝˋ）或「虐」（ㄋㄩㄝˋ）沒有出現在候選字中，可以先切回繁體輸入，再切回簡體。這兩個字的繁簡寫法相同。
>
>請自行學習或了解發音方式和繁簡同體的問題唷!!~

![繁體、簡體與錯誤通知預覽](preview.png)

## 開始使用

1. 從 [Releases](https://github.com/Shen1789/TC-SC-Switch/releases) 下載 `ZhuyinToggle.exe`，放在固定位置。若尚未發布執行檔，可依下方步驟自行編譯。
2. 在 Windows 選用微軟注音，切到中文模式。先按 Enter 確認正在輸入的詞。
3. 執行程式，再用注音輸入「電腦」。切到簡體時會輸出「电脑」，再次執行就能切回繁體。

要一鍵切換，可在滑鼠或鍵盤軟體中將按鍵設為「啟動應用程式」，選取 `ZhuyinToggle.exe`。一般切換不需要參數。

## 指令列參數

| 指令 | 功能 |
| --- | --- |
| `ZhuyinToggle.exe` | 切換繁簡 |
| `ZhuyinToggle.exe --traditional` | 切到繁體 |
| `ZhuyinToggle.exe --simplified` | 切到簡體 |
| `ZhuyinToggle.exe --status` | 顯示目前設定，保留原模式 |

## 運作方式

已在 Windows 11 的微軟注音測試。程式會修改目前使用者在 `HKEY_CURRENT_USER\Software\Microsoft\IME\15.0\IMETC` 下的 `Enable Simplified Chinese Output` 設定，切換後的模式會保留。已輸入的文字不會改變。

為了讓輸入框套用新設定，程式會短暫切換焦點並嘗試回到原視窗。若仍沿用原模式，請切換到其他視窗後再切回。詳見[使用說明](使用說明.txt)。

## 自行編譯

在有 .NET Framework 4.x C# 編譯器的 Windows 電腦上下載並解壓縮原始碼，執行 `build.cmd`。編譯成功後，同一個資料夾會出現 `ZhuyinToggle.exe`。
