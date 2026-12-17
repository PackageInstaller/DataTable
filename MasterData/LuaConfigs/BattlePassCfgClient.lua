local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 2,
  rows = {
    ["100001"] = {
      Name = "100001",
      ID = 100001,
      LOC_Name = FLocText("BattlePassCfgClient", "100001_LOC_Name", "世界课题-结题手稿"),
      Type = 1,
      DailyExpLimit = 1000,
      WeeklyExpLimit = 12000,
      ExpItemId = 7701020,
      Order = 1,
      PeriodID = 100001,
      QuestGroups = {
        71201,
        71202,
        71203
      },
      SingleLevelPrice = 100,
      MaxLevel = 40,
      CarouselRewards = {
        {Id = 2, Count = 680},
        {Id = 1011, Count = 5},
        {Id = 10814, Count = 10},
        {Id = 1091001, Count = 60}
      },
      ProminentPlusReward = {Id = 2, Count = 680},
      ProminentProReward = {Id = 1240008, Count = 1},
      PaidBPLevel = 10,
      PaidItems = {
        {Id = 1240008, Count = 1},
        {Id = 1012, Count = 5},
        {Id = 3001091, Count = 1}
      },
      ShowSkinImage1 = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BattlePass/Skin/T_Dynamic_BattlePassSkin_Nana.T_Dynamic_BattlePassSkin_Nana"),
      ShowSkinImage2 = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BattlePass/Skin/T_Dynamic_BattlePassSkin_UC.T_Dynamic_BattlePassSkin_UC"),
      ShowSkinImage3 = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BattlePass/Skin/T_Dynamic_BattlePassSkin_Adodol.T_Dynamic_BattlePassSkin_Adodol"),
      LOC_RuleInfo = FLocText("BattlePassCfgClient", "100001_LOC_RuleInfo", "「世界课题」\n每期世界课题开启时，默认解锁「调查报告」中的奖励。\n领航员还可以通过购买解锁「结题手稿」与「特约手稿」，获取更多奖励。\n\n「世界课题任务说明」\n领航员可通过完成世界课题任务获取经验，提高等级，获取奖励。\n世界课题的任务包括每日任务、每周任务、本期任务，每周最多可获得12000经验值，其中本期任务的经验不会计算入本周经验上限中。\n当本期世界课题等级达到上限时，将不能通过世界课题任务获得经验值。\n每日任务将在每天服务器时间04：00刷新，每周任务将在每周一服务器时间04：00刷新。\n\n「注意事项」\n当一期世界课题周期结束时，若存在可领取但未领取的世界课题等级奖励，此奖励将通过邮件发放。"),
      FreeBPIcon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/IP/T_ItemIcon_BP_103.T_ItemIcon_BP_103"),
      PayBPIcon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/IP/T_ItemIcon_BP_104.T_ItemIcon_BP_104")
    },
    ["100002"] = {
      Name = "100002",
      ID = 100002,
      LOC_Name = FLocText("BattlePassCfgClient", "100002_LOC_Name", "世界课题-结题手稿"),
      Type = 1,
      DailyExpLimit = 1000,
      WeeklyExpLimit = 12000,
      ExpItemId = 7701020,
      Order = 1,
      PeriodID = 100002,
      QuestGroups = {
        71201,
        71202,
        71204
      },
      SingleLevelPrice = 100,
      MaxLevel = 40,
      CarouselRewards = {
        {Id = 2, Count = 680},
        {Id = 1011, Count = 5},
        {Id = 10814, Count = 10},
        {Id = 1091001, Count = 60}
      },
      ProminentPlusReward = {Id = 2, Count = 680},
      ProminentProReward = {Id = 1240007, Count = 1},
      PaidBPLevel = 10,
      PaidItems = {
        {Id = 1240007, Count = 1},
        {Id = 1012, Count = 5},
        {Id = 3001121, Count = 1}
      },
      ShowSkinImage1 = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BattlePass/Skin/T_Dynamic_BattlePassSkin_Nana.T_Dynamic_BattlePassSkin_Nana"),
      ShowSkinImage2 = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BattlePass/Skin/T_Dynamic_BattlePassSkin_UC.T_Dynamic_BattlePassSkin_UC"),
      ShowSkinImage3 = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/BattlePass/Skin/T_Dynamic_BattlePassSkin_Adodol.T_Dynamic_BattlePassSkin_Adodol"),
      LOC_RuleInfo = FLocText("BattlePassCfgClient", "100002_LOC_RuleInfo", "「世界课题」\n每期世界课题开启时，默认解锁「调查报告」中的奖励。\n领航员还可以通过购买解锁「结题手稿」与「特约手稿」，获取更多奖励。\n\n「世界课题任务说明」\n领航员可通过完成世界课题任务获取经验，提高等级，获取奖励。\n世界课题的任务包括每日任务、每周任务、本期任务，每周最多可获得12000经验值，其中本期任务的经验不会计算入本周经验上限中。\n当本期世界课题等级达到上限时，将不能通过世界课题任务获得经验值。\n每日任务将在每天服务器时间04：00刷新，每周任务将在每周一服务器时间04：00刷新。\n\n「注意事项」\n当一期世界课题周期结束时，若存在可领取但未领取的世界课题等级奖励，此奖励将通过邮件发放。"),
      FreeBPIcon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/IP/T_ItemIcon_BP_103.T_ItemIcon_BP_103"),
      PayBPIcon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/IP/T_ItemIcon_BP_104.T_ItemIcon_BP_104")
    }
  }
}
