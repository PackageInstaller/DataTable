local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 15,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_MAXHP",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "1_LOC_AttrDesc", ""),
      ShowType = 1,
      CategoryType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_HP.T_Dynamic_AttributeIcon_HP")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_ATK",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "2_LOC_AttrDesc", ""),
      ShowType = 1,
      CategoryType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_ATK.T_Dynamic_AttributeIcon_ATK")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_DEF",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "3_LOC_AttrDesc", ""),
      ShowType = 1,
      CategoryType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_DEF.T_Dynamic_AttributeIcon_DEF")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_CRIT_VALUE",
      IsDetailShow = true,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "4_LOC_AttrDesc", "暴击精通能转化为暴击率。\n转化的效能受角色等级影响。"),
      ShowType = 1,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Proficient.T_Dynamic_AttributeIcon_Proficient")
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      SourceType = 2,
      SourceTypeParam = "GetCritFinalRatioFormat",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "5_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Rate.T_Dynamic_AttributeIcon_Rate")
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_CRIT_DAMAGE_RATE",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "6_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Critical.T_Dynamic_AttributeIcon_Critical")
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_EFFECT_HIT",
      IsDetailShow = true,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "7_LOC_AttrDesc", "效果命中能提高我方对敌方目标造成负面效果的概率。"),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Hit.T_Dynamic_AttributeIcon_Hit")
    },
    ["11"] = {
      Name = "11",
      ID = 11,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_ENERGY_RECOVER",
      IsDetailShow = true,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "11_LOC_AttrDesc", "能量回复力能够提高获取Cost的效率。\n能量回复力数值越高，Cost恢复得越快。"),
      ShowType = 1,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Energy.T_Dynamic_AttributeIcon_Energy")
    },
    ["12"] = {
      Name = "12",
      ID = 12,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_CURE_INTENSITY",
      IsDetailShow = true,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "12_LOC_AttrDesc", "治疗强度能提供治疗技能效果加成。\n治疗强度数值越高，治疗效果越强。"),
      ShowType = 1,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Treatment.T_Dynamic_AttributeIcon_Treatment")
    },
    ["14"] = {
      Name = "14",
      ID = 14,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_SHIELD_ENHANCE",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "14_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Blockvalue.T_Dynamic_AttributeIcon_Blockvalue")
    },
    ["28"] = {
      Name = "28",
      ID = 28,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_SHIELD_HEALING_RATIO",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "28_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Treatment.T_Dynamic_AttributeIcon_Treatment")
    },
    ["36"] = {
      Name = "36",
      ID = 36,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_DMG_RATIO_2",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "36_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Enthusiastic.T_Dynamic_AttributeIcon_Enthusiastic")
    },
    ["37"] = {
      Name = "37",
      ID = 37,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_DMG_RATIO_3",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "37_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Tranquility.T_Dynamic_AttributeIcon_Tranquility")
    },
    ["38"] = {
      Name = "38",
      ID = 38,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_DMG_RATIO_4",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "38_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Belief.T_Dynamic_AttributeIcon_Belief")
    },
    ["53"] = {
      Name = "53",
      ID = 53,
      SourceType = 1,
      SourceTypeParam = "ATTR_TYPE_DMG_RATIO_5",
      IsDetailShow = false,
      LOC_AttrDesc = FLocText("AttributeDetailCfgClient", "53_LOC_AttrDesc", ""),
      ShowType = 2,
      CategoryType = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/T_Dynamic_AttributeIcon_Rational.T_Dynamic_AttributeIcon_Rational")
    }
  }
}
