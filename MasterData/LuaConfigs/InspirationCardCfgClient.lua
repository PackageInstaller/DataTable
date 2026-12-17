local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 8,
  rows = {
    ["11"] = {
      Name = "11",
      ID = 11,
      Type = 4,
      Color = 4,
      NormalSkillIDList = {1},
      UltraSkillIDList = {11},
      SuitID = 1,
      Weight = 10000,
      FriendIDs = {
        12,
        21,
        22
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "11_LOC_Name", "热忱灌注"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_08.T_Dynamic_Activity_CityWalk_Icon_Inspiration_08")
    },
    ["12"] = {
      Name = "12",
      ID = 12,
      Type = 2,
      Color = 2,
      NormalSkillIDList = {1},
      UltraSkillIDList = {12},
      SuitID = 1,
      Weight = 10000,
      FriendIDs = {
        11,
        21,
        22
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "12_LOC_Name", "分则能成"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_03.T_Dynamic_Activity_CityWalk_Icon_Inspiration_03")
    },
    ["21"] = {
      Name = "21",
      ID = 21,
      Type = 3,
      Color = 3,
      NormalSkillIDList = {1},
      UltraSkillIDList = {21},
      SuitID = 2,
      Weight = 10000,
      FriendIDs = {
        11,
        12,
        22
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "21_LOC_Name", "心境跃迁"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_Serene.T_Dynamic_Activity_CityWalk_Icon_Inspiration_Serene")
    },
    ["22"] = {
      Name = "22",
      ID = 22,
      Type = 1,
      Color = 1,
      NormalSkillIDList = {1},
      UltraSkillIDList = {22},
      SuitID = 2,
      Weight = 10000,
      FriendIDs = {
        11,
        12,
        21
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "22_LOC_Name", "以火为引"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_Joy.T_Dynamic_Activity_CityWalk_Icon_Inspiration_Joy")
    },
    ["31"] = {
      Name = "31",
      ID = 31,
      Type = 2,
      Color = 2,
      NormalSkillIDList = {1},
      UltraSkillIDList = {31},
      SuitID = 3,
      Weight = 10000,
      FriendIDs = {
        32,
        41,
        42
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "31_LOC_Name", "二次心动"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_05.T_Dynamic_Activity_CityWalk_Icon_Inspiration_05")
    },
    ["32"] = {
      Name = "32",
      ID = 32,
      Type = 1,
      Color = 1,
      NormalSkillIDList = {1},
      UltraSkillIDList = {32},
      SuitID = 3,
      Weight = 10000,
      FriendIDs = {
        31,
        41,
        42
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "32_LOC_Name", "无限雀跃"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_15.T_Dynamic_Activity_CityWalk_Icon_Inspiration_15")
    },
    ["41"] = {
      Name = "41",
      ID = 41,
      Type = 3,
      Color = 3,
      NormalSkillIDList = {1},
      UltraSkillIDList = {41},
      SuitID = 4,
      Weight = 10000,
      FriendIDs = {
        31,
        32,
        42
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "41_LOC_Name", "怦然涌动"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_16.T_Dynamic_Activity_CityWalk_Icon_Inspiration_16")
    },
    ["42"] = {
      Name = "42",
      ID = 42,
      Type = 4,
      Color = 4,
      NormalSkillIDList = {1},
      UltraSkillIDList = {42},
      SuitID = 4,
      Weight = 10000,
      FriendIDs = {
        31,
        32,
        41
      },
      AddWeight = 0,
      LOC_Name = FLocText("InspirationCardCfgClient", "42_LOC_Name", "情绪共鸣"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_06.T_Dynamic_Activity_CityWalk_Icon_Inspiration_06")
    }
  }
}
