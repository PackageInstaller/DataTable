local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      Career = 1,
      LOC_CareerName = FLocText("CharacterCareerCfgClient", "1_LOC_CareerName", "援护"),
      BasicThreat = 150,
      AbilityID = 4444001,
      CharacterQuality = 4,
      CharacterStage = 2,
      LOC_CareerOccupation = FLocText("CharacterCareerCfgClient", "1_LOC_CareerOccupation", "为己方队友提供保护，提升^C_10^%全队防御力来保障输出环境"),
      AttributeID = "3",
      NumberValue = 0.2,
      LOC_RogueDesc = FLocText("CharacterCareerCfgClient", "1_LOC_RogueDesc", "呼叫熟识的援护型RIDER，选择一人加入任务。"),
      LOC_RogueIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_Rogue_CharaPosition_2.T_Dynamic_Rogue_CharaPosition_2"),
      LOC_Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_068.T_Buff_Icon_068"),
      LOC_UnlockTip = FLocText("CharacterCareerCfgClient", "1_LOC_UnlockTip", "提升星级以解锁职业特性")
    },
    ["2"] = {
      Name = "2",
      Career = 2,
      LOC_CareerName = FLocText("CharacterCareerCfgClient", "2_LOC_CareerName", "主攻"),
      BasicThreat = 100,
      AbilityID = 4444002,
      CharacterQuality = 4,
      CharacterStage = 2,
      LOC_CareerOccupation = FLocText("CharacterCareerCfgClient", "2_LOC_CareerOccupation", "队伍中的主要输出角色，能提升自身造成的^C_30^%的最终伤害"),
      AttributeID = "1",
      NumberValue = 0.1,
      LOC_RogueDesc = FLocText("CharacterCareerCfgClient", "2_LOC_RogueDesc", "呼叫熟识的主攻型RIDER，选择一人加入任务。"),
      LOC_RogueIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_Rogue_CharaPosition_1.T_Dynamic_Rogue_CharaPosition_1"),
      LOC_Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_070.T_Buff_Icon_070"),
      LOC_UnlockTip = FLocText("CharacterCareerCfgClient", "2_LOC_UnlockTip", "提升星级以解锁职业特性")
    },
    ["3"] = {
      Name = "3",
      Career = 3,
      LOC_CareerName = FLocText("CharacterCareerCfgClient", "3_LOC_CareerName", "协击"),
      BasicThreat = 100,
      AbilityID = 4444003,
      CharacterQuality = 4,
      CharacterStage = 2,
      LOC_CareerOccupation = FLocText("CharacterCareerCfgClient", "3_LOC_CareerOccupation", "提升^C_50^%的能量恢复以协助队友的攻击，提高队伍的整体水平"),
      AttributeID = "55",
      NumberValue = 0.2,
      LOC_RogueDesc = FLocText("CharacterCareerCfgClient", "3_LOC_RogueDesc", "呼叫熟识的协击型RIDER，选择一人加入任务。"),
      LOC_RogueIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_Rogue_CharaPosition_3.T_Dynamic_Rogue_CharaPosition_3"),
      LOC_Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_069.T_Buff_Icon_069"),
      LOC_UnlockTip = FLocText("CharacterCareerCfgClient", "3_LOC_UnlockTip", "提升星级以解锁职业特性")
    }
  }
}
