local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 8,
  rows = {
    ["1"] = {
      Name = "1",
      BlessType = 1,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "1_LOC_Name", "暴击型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "1_LOC_Desc", "技能暴击时，有几率会对目标和范围内的敌人造成【爆炸】伤害。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_1.T_Dynamic_RogueMain_EngramType_1"),
      KindBless = 201
    },
    ["2"] = {
      Name = "2",
      BlessType = 2,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "2_LOC_Name", "总攻型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "2_LOC_Desc", "总攻开启后，每隔三秒，队长对随机一名敌人进行【空中打击】。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_2.T_Dynamic_RogueMain_EngramType_2"),
      KindBless = 301
    },
    ["3"] = {
      Name = "3",
      BlessType = 3,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "3_LOC_Name", "异常型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "3_LOC_Desc", "每次对敌人使用技能时，有几率使随机目标获得【灼烧】效果，每秒造成伤害。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_3.T_Dynamic_RogueMain_EngramType_3"),
      KindBless = 401
    },
    ["4"] = {
      Name = "4",
      BlessType = 4,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "4_LOC_Name", "弱点型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "4_LOC_Desc", "使用攻击绝技会额外获得2层【精准】buff。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_6.T_Dynamic_RogueMain_EngramType_6"),
      KindBless = 501
    },
    ["5"] = {
      Name = "5",
      BlessType = 5,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "5_LOC_Name", "治疗型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "5_LOC_Desc", "溢出的治疗量会转化为【元气】存储在受治疗角色身上，当角色使用技能攻击时，会消耗【元气】，对敌方全体造成元气值50%的伤害。【元气】存储上限不超过角色最大生命的200%。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_7.T_Dynamic_RogueMain_EngramType_7"),
      KindBless = 601
    },
    ["6"] = {
      Name = "6",
      BlessType = 6,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "6_LOC_Name", "护盾型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "6_LOC_Desc", "拥有护盾的角色会进入【以逸待劳】状态，受到攻击时根据护盾值反击敌人。敌人一次出手只会被反击一次。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_5.T_Dynamic_RogueMain_EngramType_5"),
      KindBless = 701
    },
    ["19"] = {
      Name = "19",
      BlessType = 19,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "19_LOC_Name", "双重印记"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "19_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_4.T_Dynamic_RogueMain_EngramType_4"),
      KindBless = 0
    },
    ["20"] = {
      Name = "20",
      BlessType = 20,
      LOC_Name = FLocText("RogueMiniBlessPoolCfgClient", "20_LOC_Name", "特殊型"),
      LOC_Desc = FLocText("RogueMiniBlessPoolCfgClient", "20_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/330/T_Dynamic_RogueMain_EngramType_8.T_Dynamic_RogueMain_EngramType_8"),
      KindBless = 0
    }
  }
}
