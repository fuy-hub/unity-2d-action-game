# Unity 2D 動作遊戲（C# 程式碼）

高職自主學習的作品，用 Unity 和 C# 製作的 2D 橫向動作遊戲。

這裡只放 C# 程式碼。遊戲用到網路上找的圖片和音效，授權未逐一確認，所以沒有放上來，下載後無法直接執行。

## 功能

| 功能 | 程式 |
|---|---|
| 移動、二段跳、衝刺和冷卻時間 | `PlayerController.cs` |
| 攻擊判定 | `PlayerAttack.cs` |
| 玩家血量、受傷閃爍、死亡後復活 | `PlayerHealth.cs`、`HealthBar.cs` |
| 敵人共用的血量、受傷和掉落金幣 | `Enemy.cs` |
| 蝙蝠：在範圍內隨機移動 | `EnemyBat.cs` |
| 史萊姆：玩家靠近時追蹤 | `Slime.cs` |
| 衝刺殘影 | `ShadowPool.cs`、`ShadowController.cs` |
| 移動陷阱 | `RedTrap.cs`、`RedTrapUp.cs` |
| 金幣、鏡頭跟隨、特效 | `GoldController.cs`、`CameraController.cs`、`BloodEffect.cs`、`FloatPiontBase.cs` |
| 開始選單、暫停選單 | `StartMenu.cs`、`StopMeun.cs` |

## 用到的觀念

- **繼承：** `Enemy` 是抽象類別，蝙蝠和史萊姆繼承它，只寫各自的移動方式。
- **協程：** 用來控制衝刺時間、攻擊判定和受傷後的間隔。
- **物件池：** 殘影重複使用，不必一直產生和刪除物件。

## 開發環境

Unity 2022.3、C#

## 參考來源

學習過程參考 Bilibili 和 YouTube 的教學影片、Unity 官方文件與 GitHub 上的開源程式碼，並用 GPT 協助理解程式和除錯。
