local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 6,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("DamageTypeCfgClient", "1_LOC_Name", "普通"),
      LOC_Desc = FLocText("DamageTypeCfgClient", "1_LOC_Desc", "普通伤害，没有特殊针对效果。"),
      Tag = "Damage.Channel.ATK.Normal",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Icon_DmgType_White_UI.T_Icon_DmgType_White_UI"),
      NoColorIcon = FGameAssetID(""),
      Color = "(R=0.960070,G=0.960070,B=0.960070,A=1.000000)",
      HitFx = FGameAssetID(""),
      LOC_Illustrate = FLocText("DamageTypeCfgClient", "1_LOC_Illustrate", "普通"),
      CardUIBg = FGameAssetID(""),
      SkillUpBG = FGameAssetID("")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("DamageTypeCfgClient", "2_LOC_Name", "热情"),
      LOC_Desc = FLocText("DamageTypeCfgClient", "2_LOC_Desc", "意识海中，火不会单独存在，火元素一旦进入意识海，就会与物质结合变成余烬"),
      Tag = "Damage.Channel.ATK.Red",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Icon_DmgType_Red_UI.T_Icon_DmgType_Red_UI"),
      NoColorIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Chara_Icon_Item01.T_Chara_Icon_Item01"),
      Color = "(R=0.89627,G=0.082283,B=0.184475,A=1.000000)",
      HitFx = FGameAssetID("/Game/SMG/Art/Effect/Character/Enemy/Common/Channel/NS_AI_Channel_Red_001.NS_AI_Channel_Red_001"),
      LOC_Illustrate = FLocText("DamageTypeCfgClient", "2_LOC_Illustrate", "卡蕾多类型：热情"),
      CardUIBg = FGameAssetID(""),
      SkillUpBG = FGameAssetID("")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("DamageTypeCfgClient", "3_LOC_Name", "宁静"),
      LOC_Desc = FLocText("DamageTypeCfgClient", "3_LOC_Desc", "视界即黑洞的边缘，是意识海中引力与气流的关系"),
      Tag = "Damage.Channel.ATK.Green",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Icon_DmgType_Green_UI.T_Icon_DmgType_Green_UI"),
      NoColorIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Chara_Icon_Item03.T_Chara_Icon_Item03"),
      Color = "(R=0.337164,G=0.723055,B=0.052861,A=1.000000)",
      HitFx = FGameAssetID("/Game/SMG/Art/Effect/Character/Enemy/Common/Channel/NS_AI_Channel_Green_001.NS_AI_Channel_Green_001"),
      LOC_Illustrate = FLocText("DamageTypeCfgClient", "3_LOC_Illustrate", "卡蕾多类型：宁静"),
      CardUIBg = FGameAssetID(""),
      SkillUpBG = FGameAssetID("")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Name = FLocText("DamageTypeCfgClient", "4_LOC_Name", "理智"),
      LOC_Desc = FLocText("DamageTypeCfgClient", "4_LOC_Desc", "波纹是水在意识海中的形态"),
      Tag = "Damage.Channel.ATK.Blue",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Icon_DmgType_Blue_UI.T_Icon_DmgType_Blue_UI"),
      NoColorIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Chara_Icon_Item04.T_Chara_Icon_Item04"),
      Color = "(R=0.082283,G=0.304987,B=0.89627,A=1.000000)",
      HitFx = FGameAssetID("/Game/SMG/Art/Effect/Character/Enemy/Common/Channel/NS_AI_Channel_Blue_001.NS_AI_Channel_Blue_001"),
      LOC_Illustrate = FLocText("DamageTypeCfgClient", "4_LOC_Illustrate", "卡蕾多类型：理智"),
      CardUIBg = FGameAssetID(""),
      SkillUpBG = FGameAssetID("")
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_Name = FLocText("DamageTypeCfgClient", "5_LOC_Name", "信念"),
      LOC_Desc = FLocText("DamageTypeCfgClient", "5_LOC_Desc", "粒子在意识海中，只会处于气体放电二阶段，即辉光阶段，不会进入到三阶段"),
      Tag = "Damage.Channel.ATK.Yellow",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Icon_DmgType_Yellow_UI.T_Icon_DmgType_Yellow_UI"),
      NoColorIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Chara_Icon_Item02.T_Chara_Icon_Item02"),
      Color = "(R=0.89627,G=0.701102,B=0.082283,A=1.000000)",
      HitFx = FGameAssetID("/Game/SMG/Art/Effect/Character/Enemy/Common/Channel/NS_AI_Channel_Yellow_001.NS_AI_Channel_Yellow_001"),
      LOC_Illustrate = FLocText("DamageTypeCfgClient", "5_LOC_Illustrate", "卡蕾多类型：信念"),
      CardUIBg = FGameAssetID(""),
      SkillUpBG = FGameAssetID("")
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_Name = FLocText("DamageTypeCfgClient", "6_LOC_Name", "无属性"),
      LOC_Desc = FLocText("DamageTypeCfgClient", "6_LOC_Desc", ""),
      Tag = "Damage.Channel.ATK.None",
      Icon = FGameAssetID(""),
      NoColorIcon = FGameAssetID(""),
      Color = "(R=0.960070,G=0.960070,B=0.960070,A=1.000000)",
      HitFx = FGameAssetID(""),
      LOC_Illustrate = FLocText("DamageTypeCfgClient", "6_LOC_Illustrate", "无属性"),
      CardUIBg = FGameAssetID(""),
      SkillUpBG = FGameAssetID("")
    }
  }
}
