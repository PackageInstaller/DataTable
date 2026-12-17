local FGameAssetID = UE.FGameAssetID
local FGameAssetClass = UE.FGameAssetClass
return {
  count = 5,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LevelGroup = "40011",
      order = "1",
      ShopID = "DT_BossrushShop1",
      OpenTime = {seconds = 1797537600},
      EndTime = {seconds = 1798387200},
      NextId = 2,
      WelcomeIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_03.T_BossRush_Monster_03")
      },
      BossBP = {
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_Boss_PraefectusDisplay_Mid.BP_Boss_PraefectusDisplay_Mid_C")
      },
      MailID = 2001,
      RankID = 300018
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LevelGroup = "40021|40022",
      order = "1,2",
      ShopID = "DT_BossrushShop1",
      OpenTime = {seconds = 1798401600},
      EndTime = {seconds = 1798992000},
      NextId = 3,
      WelcomeIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_01.T_BossRush_Monster_01"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_02.T_BossRush_Monster_02")
      },
      BossBP = {
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_Miniboss_Gnd_Display_Left.BP_Miniboss_Gnd_Display_Left_C"),
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_BossMaze_Display_Right.BP_BossMaze_Display_Right_C")
      },
      MailID = 2001,
      RankID = 300019
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LevelGroup = "40032|40031",
      order = "1,2",
      ShopID = "DT_BossrushShop1",
      OpenTime = {seconds = 1799006400},
      EndTime = {seconds = 1799596800},
      NextId = 4,
      WelcomeIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_01.T_BossRush_Monster_01"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_05.T_BossRush_Monster_05")
      },
      BossBP = {
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_Miniboss_Gnd_Display_Left.BP_Miniboss_Gnd_Display_Left_C"),
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_BossMolia_Display_Right.BP_BossMolia_Display_Right_C")
      },
      MailID = 2001,
      RankID = 300020
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LevelGroup = "40041|40042",
      order = "1,2",
      ShopID = "DT_BossrushShop1",
      OpenTime = {seconds = 1799611200},
      EndTime = {seconds = 1800201600},
      NextId = 5,
      WelcomeIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_03.T_BossRush_Monster_03"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_02.T_BossRush_Monster_02")
      },
      BossBP = {
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_Boss_PraefectusDisplay_Left.BP_Boss_PraefectusDisplay_Left_C"),
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_BossMaze_Display_Right.BP_BossMaze_Display_Right_C")
      },
      MailID = 2001,
      RankID = 300021
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LevelGroup = "40051|40052",
      order = "1,2",
      ShopID = "DT_BossrushShop1",
      OpenTime = {seconds = 1800216000},
      EndTime = {seconds = 1800806400},
      NextId = 0,
      WelcomeIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_01.T_BossRush_Monster_01"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BossRush/Monster_Start/T_BossRush_Monster_05.T_BossRush_Monster_05")
      },
      BossBP = {
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_Miniboss_Gnd_Display_Left.BP_Miniboss_Gnd_Display_Left_C"),
        FGameAssetClass("/Game/SMG/Core/Characters/DisplayBoss/BP_BossMolia_Display_Right.BP_BossMolia_Display_Right_C")
      },
      MailID = 2001,
      RankID = 300022
    }
  }
}
