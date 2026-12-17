local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 18,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("ArmorTypeCfgClient", "1_LOC_Name", "硬甲"),
      DevName = "无色",
      BaseType = {1},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "1_LOC_Desc", "包括所有无机物、有机物在内的任意实体，乃至虚体，混杂而成的癔兽。"),
      Tag = {
        "Damage.Channel.DEF.Normal"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Empty.T_Hud_DmgType_Icon_Empty")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Empty.T_Hud_DmgType_Icon_Empty")
      },
      Color = {
        "(R=0.960070,G=0.960070,B=0.960070,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=0.960070,G=0.960070,B=0.960070,A=1.000000)"
      }
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("ArmorTypeCfgClient", "2_LOC_Name", "欲念"),
      DevName = "红",
      BaseType = {2},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "2_LOC_Desc", "具有显著有机体生物特征的癔兽。灰烬的爆发性放能对于这类生物具有强破坏力。（碳基生命天然怕火）"),
      Tag = {
        "Damage.Channel.DEF.Red"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("ArmorTypeCfgClient", "3_LOC_Name", "扭曲"),
      DevName = "绿",
      BaseType = {3},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "3_LOC_Desc", "具有稳定物理形态的非生命体癔兽。容易受到力学影响而改变其根本物理结构。（见物动则知风动）"),
      Tag = {
        "Damage.Channel.DEF.Green"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen")
      },
      Color = {
        "(R=0.427451,G=0.913726,B=0.678431,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=4,G=20,B=12,A=1.000000)"
      }
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Name = FLocText("ArmorTypeCfgClient", "4_LOC_Name", "愚昧"),
      DevName = "蓝",
      BaseType = {4},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "4_LOC_Desc", "生物模拟无机实体、无机实体模拟生物或生物间相互模拟的癔兽。波纹的能量流动可以解构拟态癔兽的模拟体征。（水把伪装的表象洗净）"),
      Tag = {
        "Damage.Channel.DEF.Blue"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue")
      },
      Color = {
        "(R=0.32549,G=0.698039,B=0.960784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=0,G=11,B=20,A=1.000000)"
      }
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_Name = FLocText("ArmorTypeCfgClient", "5_LOC_Name", "虚妄"),
      DevName = "黄",
      BaseType = {5},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "5_LOC_Desc", "任何无稳定物理形态、无稳定可感性的癔兽，包括数据、意识活动、模因等。辉光能够有效干预构成每个虚体的各种信息载体。（电磁干扰信号的稳定）"),
      Tag = {
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=0.913726,G=0.827451,B=0.333333,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=20,G=15,B=3.8,A=1.000000)"
      }
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_Name = FLocText("ArmorTypeCfgClient", "6_LOC_Name", "无甲"),
      DevName = "彩色",
      BaseType = {6},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "6_LOC_Desc", "最脆弱的形态，能被任意属性击破"),
      Tag = {
        "Damage.Channel.DEF.None"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Empty.T_Hud_DmgType_Icon_Empty")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Empty.T_Hud_DmgType_Icon_Empty")
      },
      Color = {
        "(R=0.960070,G=0.960070,B=0.960070,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=0.960070,G=0.960070,B=0.960070,A=1.000000)"
      }
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      LOC_Name = FLocText("ArmorTypeCfgClient", "7_LOC_Name", "欲念扭曲"),
      DevName = "红绿",
      BaseType = {2, 3},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "7_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Green"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      LOC_Name = FLocText("ArmorTypeCfgClient", "8_LOC_Name", "欲念扭曲"),
      DevName = "红蓝",
      BaseType = {2, 4},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "8_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Blue"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["9"] = {
      Name = "9",
      ID = 9,
      LOC_Name = FLocText("ArmorTypeCfgClient", "9_LOC_Name", "欲念扭曲"),
      DevName = "红黄",
      BaseType = {2, 5},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "9_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      LOC_Name = FLocText("ArmorTypeCfgClient", "10_LOC_Name", "欲念扭曲"),
      DevName = "绿蓝",
      BaseType = {3, 4},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "10_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Green",
        "Damage.Channel.DEF.Blue"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue")
      },
      Color = {
        "(R=0.427451,G=0.913726,B=0.678431,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=4,G=20,B=12,A=1.000000)"
      }
    },
    ["11"] = {
      Name = "11",
      ID = 11,
      LOC_Name = FLocText("ArmorTypeCfgClient", "11_LOC_Name", "欲念扭曲"),
      DevName = "绿黄",
      BaseType = {3, 5},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "11_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Green",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=0.427451,G=0.913726,B=0.678431,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=4,G=20,B=12,A=1.000000)"
      }
    },
    ["12"] = {
      Name = "12",
      ID = 12,
      LOC_Name = FLocText("ArmorTypeCfgClient", "12_LOC_Name", "欲念扭曲"),
      DevName = "蓝黄",
      BaseType = {4, 5},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "12_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Blue",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=0.32549,G=0.698039,B=0.960784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=0,G=11,B=20,A=1.000000)"
      }
    },
    ["13"] = {
      Name = "13",
      ID = 13,
      LOC_Name = FLocText("ArmorTypeCfgClient", "13_LOC_Name", "欲念扭曲"),
      DevName = "红绿蓝",
      BaseType = {
        2,
        3,
        4
      },
      LOC_Desc = FLocText("ArmorTypeCfgClient", "13_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Green",
        "Damage.Channel.DEF.Blue"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["14"] = {
      Name = "14",
      ID = 14,
      LOC_Name = FLocText("ArmorTypeCfgClient", "14_LOC_Name", "欲念扭曲"),
      DevName = "红蓝黄",
      BaseType = {
        2,
        4,
        5
      },
      LOC_Desc = FLocText("ArmorTypeCfgClient", "14_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Blue",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["15"] = {
      Name = "15",
      ID = 15,
      LOC_Name = FLocText("ArmorTypeCfgClient", "15_LOC_Name", "欲念扭曲"),
      DevName = "红绿黄",
      BaseType = {
        2,
        3,
        5
      },
      LOC_Desc = FLocText("ArmorTypeCfgClient", "15_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Green",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["16"] = {
      Name = "16",
      ID = 16,
      LOC_Name = FLocText("ArmorTypeCfgClient", "16_LOC_Name", "欲念扭曲"),
      DevName = "绿蓝黄",
      BaseType = {
        3,
        4,
        5
      },
      LOC_Desc = FLocText("ArmorTypeCfgClient", "16_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Green",
        "Damage.Channel.DEF.Blue",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=0.427451,G=0.913726,B=0.678431,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=4,G=20,B=12,A=1.000000)"
      }
    },
    ["17"] = {
      Name = "17",
      ID = 17,
      LOC_Name = FLocText("ArmorTypeCfgClient", "17_LOC_Name", "欲念扭曲"),
      DevName = "红绿蓝黄",
      BaseType = {
        2,
        3,
        4,
        5
      },
      LOC_Desc = FLocText("ArmorTypeCfgClient", "17_LOC_Desc", ""),
      Tag = {
        "Damage.Channel.DEF.Red",
        "Damage.Channel.DEF.Green",
        "Damage.Channel.DEF.Blue",
        "Damage.Channel.DEF.Yellow"
      },
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Purple.T_Hud_DmgType_Icon_Purple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Green.T_Hud_DmgType_Icon_Green"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Blue.T_Hud_DmgType_Icon_Blue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Yellow.T_Hud_DmgType_Icon_Yellow")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossPurple.T_Hud_DmgType_Icon_BossPurple"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossGreen.T_Hud_DmgType_Icon_BossGreen"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossBlue.T_Hud_DmgType_Icon_BossBlue"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_BossYellow.T_Hud_DmgType_Icon_BossYellow")
      },
      Color = {
        "(R=1.0,G=0.549021,B=0.760784,A=1.000000)"
      },
      MonsterMaterialColor = {
        "(R=30.0,G=6,B=13,A=1.000000)"
      }
    },
    ["99"] = {
      Name = "99",
      ID = 99,
      LOC_Name = FLocText("ArmorTypeCfgClient", "99_LOC_Name", "随机"),
      DevName = "随机",
      BaseType = {99},
      LOC_Desc = FLocText("ArmorTypeCfgClient", "99_LOC_Desc", ""),
      Tag = {},
      Icon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Random.T_Hud_DmgType_Icon_Random")
      },
      BossIcon = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/HUD/T_Hud_DmgType_Icon_Random.T_Hud_DmgType_Icon_Random")
      },
      Color = {},
      MonsterMaterialColor = {"`"}
    }
  }
}
