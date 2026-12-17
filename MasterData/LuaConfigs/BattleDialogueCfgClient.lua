return {
  count = 77,
  rows = {
    ["1010101"] = {
      Name = "1010101",
      ID = 1010101,
      Desc = "娜娜游戏开始",
      Participant = {101},
      Owner = 101,
      Conflict = 0,
      ConditionRule = {
        "1010101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011001",
      IsDeathAudio = false
    },
    ["1010102"] = {
      Name = "1010102",
      ID = 1010102,
      Desc = "娜娜wave结束",
      Participant = {101},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1010101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011007",
      IsDeathAudio = false
    },
    ["1010103"] = {
      Name = "1010103",
      ID = 1010103,
      Desc = "娜娜进入主控",
      Participant = {101},
      Owner = 101,
      Conflict = 0,
      ConditionRule = {
        "1010102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011002",
      IsDeathAudio = false
    },
    ["1010104"] = {
      Name = "1010104",
      ID = 1010104,
      Desc = "娜娜进入瞄准",
      Participant = {101},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1010103:1:10;1010101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011003",
      IsDeathAudio = false
    },
    ["1010105"] = {
      Name = "1010105",
      ID = 1010105,
      Desc = "娜娜进入普通换弹（暂时取消）",
      Participant = {101},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1010104:1:10;1010101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011004",
      IsDeathAudio = false
    },
    ["1010106"] = {
      Name = "1010106",
      ID = 1010106,
      Desc = "娜娜进入击杀换弹（没做）（暂时取消）",
      Participant = {101},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1010105:1:10;1010101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011005",
      IsDeathAudio = false
    },
    ["1010107"] = {
      Name = "1010107",
      ID = 1010107,
      Desc = "娜娜低血量",
      Participant = {101},
      Owner = 101,
      Conflict = 1,
      ConditionRule = {
        "1010106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011008",
      IsDeathAudio = false
    },
    ["1010108"] = {
      Name = "1010108",
      ID = 1010108,
      Desc = "娜娜低血量恢复",
      Participant = {101},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1010107:1:10;1010101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011009",
      IsDeathAudio = false
    },
    ["1010109"] = {
      Name = "1010109",
      ID = 1010109,
      Desc = "娜娜死亡",
      Participant = {101},
      Owner = 101,
      Conflict = 1,
      ConditionRule = {
        "1010108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011010",
      IsDeathAudio = true
    },
    ["1010110"] = {
      Name = "1010110",
      ID = 1010110,
      Desc = "娜娜特殊攻击",
      Participant = {101},
      Owner = 101,
      Conflict = 0,
      ConditionRule = {
        "1010109:1:10;1010101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011004",
      IsDeathAudio = false
    },
    ["1010111"] = {
      Name = "1010111",
      ID = 1010111,
      Desc = "娜娜濒死",
      Participant = {101},
      Owner = 101,
      Conflict = 1,
      ConditionRule = {
        "1010110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Nana_InGame_Combat_Injury",
      IsDeathAudio = false
    },
    ["1020101"] = {
      Name = "1020101",
      ID = 1020101,
      Desc = "游希游戏开始",
      Participant = {102},
      Owner = 102,
      Conflict = 0,
      ConditionRule = {
        "1020101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015001",
      IsDeathAudio = false
    },
    ["1020102"] = {
      Name = "1020102",
      ID = 1020102,
      Desc = "游希wave结束",
      Participant = {102},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1020101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015007",
      IsDeathAudio = false
    },
    ["1020103"] = {
      Name = "1020103",
      ID = 1020103,
      Desc = "游希进入主控",
      Participant = {102},
      Owner = 102,
      Conflict = 0,
      ConditionRule = {
        "1020102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015002",
      IsDeathAudio = false
    },
    ["1020104"] = {
      Name = "1020104",
      ID = 1020104,
      Desc = "游希进入瞄准",
      Participant = {102},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1020103:1:10;1020101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015003",
      IsDeathAudio = false
    },
    ["1020105"] = {
      Name = "1020105",
      ID = 1020105,
      Desc = "游希进入普通换弹",
      Participant = {102},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1020104:1:10;1020101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015004",
      IsDeathAudio = false
    },
    ["1020106"] = {
      Name = "1020106",
      ID = 1020106,
      Desc = "游希进入击杀换弹（没做）",
      Participant = {102},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1020105:1:10;1020101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015005",
      IsDeathAudio = false
    },
    ["1020107"] = {
      Name = "1020107",
      ID = 1020107,
      Desc = "游希低血量",
      Participant = {102},
      Owner = 102,
      Conflict = 1,
      ConditionRule = {
        "1020106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015008",
      IsDeathAudio = false
    },
    ["1020108"] = {
      Name = "1020108",
      ID = 1020108,
      Desc = "游希低血量恢复",
      Participant = {102},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1020107:1:10;1020101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015009",
      IsDeathAudio = false
    },
    ["1020109"] = {
      Name = "1020109",
      ID = 1020109,
      Desc = "游希死亡",
      Participant = {102},
      Owner = 102,
      Conflict = 1,
      ConditionRule = {
        "1020108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015010",
      IsDeathAudio = true
    },
    ["1020110"] = {
      Name = "1020110",
      ID = 1020110,
      Desc = "游希特殊攻击",
      Participant = {102},
      Owner = 102,
      Conflict = 0,
      ConditionRule = {
        "1020109:1:10;1020101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5015006",
      IsDeathAudio = false
    },
    ["1020111"] = {
      Name = "1020111",
      ID = 1020111,
      Desc = "游希濒死",
      Participant = {102},
      Owner = 102,
      Conflict = 1,
      ConditionRule = {
        "1020110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_UC_InGame_Combat_Injury",
      IsDeathAudio = false
    },
    ["1040101"] = {
      Name = "1040101",
      ID = 1040101,
      Desc = "艾冻冻游戏开始",
      Participant = {104},
      Owner = 104,
      Conflict = 0,
      ConditionRule = {
        "1040101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013001",
      IsDeathAudio = false
    },
    ["1040102"] = {
      Name = "1040102",
      ID = 1040102,
      Desc = "艾冻冻wave结束",
      Participant = {104},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1040101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013007",
      IsDeathAudio = false
    },
    ["1040103"] = {
      Name = "1040103",
      ID = 1040103,
      Desc = "艾冻冻进入主控",
      Participant = {104},
      Owner = 104,
      Conflict = 0,
      ConditionRule = {
        "1040102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5010001",
      IsDeathAudio = false
    },
    ["1040104"] = {
      Name = "1040104",
      ID = 1040104,
      Desc = "艾冻冻进入瞄准",
      Participant = {104},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1040103:1:10;1040101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013003",
      IsDeathAudio = false
    },
    ["1040105"] = {
      Name = "1040105",
      ID = 1040105,
      Desc = "艾冻冻进入普通换弹",
      Participant = {104},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1040104:1:10;1040101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013004",
      IsDeathAudio = false
    },
    ["1040106"] = {
      Name = "1040106",
      ID = 1040106,
      Desc = "艾冻冻进入击杀换弹（没做）",
      Participant = {104},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1040105:1:10;1040101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013005",
      IsDeathAudio = false
    },
    ["1040107"] = {
      Name = "1040107",
      ID = 1040107,
      Desc = "艾冻冻低血量",
      Participant = {104},
      Owner = 104,
      Conflict = 1,
      ConditionRule = {
        "1040106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013008",
      IsDeathAudio = false
    },
    ["1040108"] = {
      Name = "1040108",
      ID = 1040108,
      Desc = "艾冻冻低血量恢复",
      Participant = {104},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1040107:1:10;1040101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013009",
      IsDeathAudio = false
    },
    ["1040109"] = {
      Name = "1040109",
      ID = 1040109,
      Desc = "艾冻冻死亡",
      Participant = {104},
      Owner = 104,
      Conflict = 1,
      ConditionRule = {
        "1040108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013010",
      IsDeathAudio = true
    },
    ["1040110"] = {
      Name = "1040110",
      ID = 1040110,
      Desc = "艾冻冻特殊攻击",
      Participant = {104},
      Owner = 104,
      Conflict = 0,
      ConditionRule = {
        "1040109:1:10;1040101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5013006",
      IsDeathAudio = false
    },
    ["1040111"] = {
      Name = "1040111",
      ID = 1040111,
      Desc = "艾冻冻濒死",
      Participant = {104},
      Owner = 104,
      Conflict = 1,
      ConditionRule = {
        "1040110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_ADD_InGame_Combat_Injury",
      IsDeathAudio = false
    },
    ["1150101"] = {
      Name = "1150101",
      ID = 1150101,
      Desc = "世罗游戏开始",
      Participant = {115},
      Owner = 115,
      Conflict = 0,
      ConditionRule = {
        "1150101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014001",
      IsDeathAudio = false
    },
    ["1150102"] = {
      Name = "1150102",
      ID = 1150102,
      Desc = "世罗wave结束",
      Participant = {115},
      Owner = 115,
      Conflict = 0,
      ConditionRule = {
        "1150101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014007",
      IsDeathAudio = false
    },
    ["1150103"] = {
      Name = "1150103",
      ID = 1150103,
      Desc = "世罗进入主控",
      Participant = {115},
      Owner = 115,
      Conflict = 0,
      ConditionRule = {
        "1150102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014002",
      IsDeathAudio = false
    },
    ["1150104"] = {
      Name = "1150104",
      ID = 1150104,
      Desc = "世罗进入瞄准",
      Participant = {115},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1150103:1:10;1150101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014003",
      IsDeathAudio = false
    },
    ["1150105"] = {
      Name = "1150105",
      ID = 1150105,
      Desc = "世罗进入普通换弹",
      Participant = {115},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1150104:1:10;1150101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014004",
      IsDeathAudio = false
    },
    ["1150106"] = {
      Name = "1150106",
      ID = 1150106,
      Desc = "世罗进入击杀换弹（没做）",
      Participant = {115},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1150105:1:10;1150101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014005",
      IsDeathAudio = false
    },
    ["1150107"] = {
      Name = "1150107",
      ID = 1150107,
      Desc = "世罗低血量",
      Participant = {115},
      Owner = 115,
      Conflict = 1,
      ConditionRule = {
        "1150106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014008",
      IsDeathAudio = false
    },
    ["1150108"] = {
      Name = "1150108",
      ID = 1150108,
      Desc = "世罗低血量恢复",
      Participant = {115},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1150107:1:10;1150101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014009",
      IsDeathAudio = false
    },
    ["1150109"] = {
      Name = "1150109",
      ID = 1150109,
      Desc = "世罗死亡",
      Participant = {115},
      Owner = 115,
      Conflict = 1,
      ConditionRule = {
        "1150108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014010",
      IsDeathAudio = true
    },
    ["1150110"] = {
      Name = "1150110",
      ID = 1150110,
      Desc = "世罗特殊攻击",
      Participant = {115},
      Owner = 115,
      Conflict = 0,
      ConditionRule = {
        "1150109:1:10;1150101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5014006",
      IsDeathAudio = false
    },
    ["1150111"] = {
      Name = "1150111",
      ID = 1150111,
      Desc = "世罗濒死",
      Participant = {115},
      Owner = 115,
      Conflict = 1,
      ConditionRule = {
        "1150110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Siro_InGame_Combat_Injury",
      IsDeathAudio = false
    },
    ["1030101"] = {
      Name = "1030101",
      ID = 1030101,
      Desc = "佐拉游戏开始",
      Participant = {103},
      Owner = 103,
      Conflict = 0,
      ConditionRule = {
        "1030101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012001",
      IsDeathAudio = false
    },
    ["1030102"] = {
      Name = "1030102",
      ID = 1030102,
      Desc = "佐拉wave结束",
      Participant = {103},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1030101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012007",
      IsDeathAudio = false
    },
    ["1030103"] = {
      Name = "1030103",
      ID = 1030103,
      Desc = "佐拉进入主控",
      Participant = {103},
      Owner = 103,
      Conflict = 0,
      ConditionRule = {
        "1030102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012002",
      IsDeathAudio = false
    },
    ["1030104"] = {
      Name = "1030104",
      ID = 1030104,
      Desc = "佐拉进入瞄准",
      Participant = {103},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1030103:1:10;1030101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012003",
      IsDeathAudio = false
    },
    ["1030105"] = {
      Name = "1030105",
      ID = 1030105,
      Desc = "佐拉进入普通换弹（暂时取消）",
      Participant = {103},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1030104:1:10;1030101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012004",
      IsDeathAudio = false
    },
    ["1030106"] = {
      Name = "1030106",
      ID = 1030106,
      Desc = "佐拉进入击杀换弹（没做）（暂时取消）",
      Participant = {103},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1030105:1:10;1030101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012005",
      IsDeathAudio = false
    },
    ["1030107"] = {
      Name = "1030107",
      ID = 1030107,
      Desc = "佐拉低血量",
      Participant = {103},
      Owner = 103,
      Conflict = 1,
      ConditionRule = {
        "1030106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012008",
      IsDeathAudio = false
    },
    ["1030108"] = {
      Name = "1030108",
      ID = 1030108,
      Desc = "佐拉低血量恢复",
      Participant = {103},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1030107:1:10;1030101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012009",
      IsDeathAudio = false
    },
    ["1030109"] = {
      Name = "1030109",
      ID = 1030109,
      Desc = "佐拉死亡",
      Participant = {103},
      Owner = 103,
      Conflict = 1,
      ConditionRule = {
        "1030108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012010",
      IsDeathAudio = true
    },
    ["1030110"] = {
      Name = "1030110",
      ID = 1030110,
      Desc = "佐拉特殊攻击",
      Participant = {103},
      Owner = 103,
      Conflict = 0,
      ConditionRule = {
        "1030109:1:10;1030101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5012004",
      IsDeathAudio = false
    },
    ["1030111"] = {
      Name = "1030111",
      ID = 1030111,
      Desc = "佐拉濒死",
      Participant = {103},
      Owner = 103,
      Conflict = 1,
      ConditionRule = {
        "1030110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Zola_InGame_Combat_Injury",
      IsDeathAudio = false
    },
    ["1060101"] = {
      Name = "1060101",
      ID = 1060101,
      Desc = "亚纪子游戏开始",
      Participant = {106},
      Owner = 106,
      Conflict = 0,
      ConditionRule = {
        "1060101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Akiko_InGame_Combat_Fight",
      IsDeathAudio = false
    },
    ["1060102"] = {
      Name = "1060102",
      ID = 1060102,
      Desc = "亚纪子wave结束",
      Participant = {106},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1060101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011007",
      IsDeathAudio = false
    },
    ["1060103"] = {
      Name = "1060103",
      ID = 1060103,
      Desc = "亚纪子进入主控",
      Participant = {106},
      Owner = 106,
      Conflict = 0,
      ConditionRule = {
        "1060102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Akiko_InGame_Combat_Toggle",
      IsDeathAudio = false
    },
    ["1060104"] = {
      Name = "1060104",
      ID = 1060104,
      Desc = "亚纪子进入瞄准",
      Participant = {106},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1060103:1:10;1060101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011003",
      IsDeathAudio = false
    },
    ["1060105"] = {
      Name = "1060105",
      ID = 1060105,
      Desc = "亚纪子进入普通换弹（暂时取消）",
      Participant = {106},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1060104:1:10;1060101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011004",
      IsDeathAudio = false
    },
    ["1060106"] = {
      Name = "1060106",
      ID = 1060106,
      Desc = "亚纪子进入击杀换弹（没做）（暂时取消）",
      Participant = {106},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1060105:1:10;1060101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011005",
      IsDeathAudio = false
    },
    ["1060107"] = {
      Name = "1060107",
      ID = 1060107,
      Desc = "亚纪子低血量",
      Participant = {106},
      Owner = 106,
      Conflict = 1,
      ConditionRule = {
        "1060106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Akiko_InGame_Combat_Hurt",
      IsDeathAudio = false
    },
    ["1060108"] = {
      Name = "1060108",
      ID = 1060108,
      Desc = "亚纪子低血量恢复",
      Participant = {106},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1060107:1:10;1060101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011009",
      IsDeathAudio = false
    },
    ["1060109"] = {
      Name = "1060109",
      ID = 1060109,
      Desc = "亚纪子死亡",
      Participant = {106},
      Owner = 106,
      Conflict = 1,
      ConditionRule = {
        "1060108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Akiko_InGame_Combat_Death",
      IsDeathAudio = true
    },
    ["1060110"] = {
      Name = "1060110",
      ID = 1060110,
      Desc = "亚纪子特殊攻击",
      Participant = {106},
      Owner = 106,
      Conflict = 0,
      ConditionRule = {
        "1060109:1:10;1060101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Akiko_InGame_Combat_Skill1",
      IsDeathAudio = false
    },
    ["1060111"] = {
      Name = "1060111",
      ID = 1060111,
      Desc = "亚纪子濒死",
      Participant = {106},
      Owner = 106,
      Conflict = 1,
      ConditionRule = {
        "1060110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Akiko_InGame_Combat_Injury",
      IsDeathAudio = false
    },
    ["1070101"] = {
      Name = "1070101",
      ID = 1070101,
      Desc = "叶月游戏开始",
      Participant = {107},
      Owner = 107,
      Conflict = 0,
      ConditionRule = {
        "1070101:0:-100;101:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Hazuki_InGame_Combat_Fight",
      IsDeathAudio = false
    },
    ["1070102"] = {
      Name = "1070102",
      ID = 1070102,
      Desc = "叶月wave结束",
      Participant = {107},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1070101:0:-100;102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011007",
      IsDeathAudio = false
    },
    ["1070103"] = {
      Name = "1070103",
      ID = 1070103,
      Desc = "叶月进入主控",
      Participant = {107},
      Owner = 107,
      Conflict = 0,
      ConditionRule = {
        "1070102:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Hazuki_InGame_Combat_Toggle",
      IsDeathAudio = false
    },
    ["1070104"] = {
      Name = "1070104",
      ID = 1070104,
      Desc = "叶月进入瞄准",
      Participant = {107},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1070103:1:10;1070101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011003",
      IsDeathAudio = false
    },
    ["1070105"] = {
      Name = "1070105",
      ID = 1070105,
      Desc = "叶月进入普通换弹（暂时取消）",
      Participant = {107},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1070104:1:10;1070101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011004",
      IsDeathAudio = false
    },
    ["1070106"] = {
      Name = "1070106",
      ID = 1070106,
      Desc = "叶月进入击杀换弹（没做）（暂时取消）",
      Participant = {107},
      Owner = 999,
      Conflict = 0,
      ConditionRule = {
        "1070105:1:10;1070101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011005",
      IsDeathAudio = false
    },
    ["1070107"] = {
      Name = "1070107",
      ID = 1070107,
      Desc = "叶月低血量",
      Participant = {107},
      Owner = 107,
      Conflict = 1,
      ConditionRule = {
        "1070106:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Hazuki_InGame_Combat_Hurt",
      IsDeathAudio = false
    },
    ["1070108"] = {
      Name = "1070108",
      ID = 1070108,
      Desc = "叶月低血量恢复",
      Participant = {107},
      Owner = 999,
      Conflict = 1,
      ConditionRule = {
        "1070107:1:10;1070101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "5011009",
      IsDeathAudio = false
    },
    ["1070109"] = {
      Name = "1070109",
      ID = 1070109,
      Desc = "叶月死亡",
      Participant = {107},
      Owner = 107,
      Conflict = 1,
      ConditionRule = {
        "1070108:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Hazuki_InGame_Combat_Death",
      IsDeathAudio = true
    },
    ["1070110"] = {
      Name = "1070110",
      ID = 1070110,
      Desc = "叶月特殊攻击",
      Participant = {107},
      Owner = 107,
      Conflict = 0,
      ConditionRule = {
        "1070109:1:10;1070101:0:-100;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Hazuki_InGame_Combat_Skill1",
      IsDeathAudio = false
    },
    ["1070111"] = {
      Name = "1070111",
      ID = 1070111,
      Desc = "叶月濒死",
      Participant = {107},
      Owner = 107,
      Conflict = 1,
      ConditionRule = {
        "1070110:1:10;"
      },
      Weight = 100,
      Callup = {},
      Audio = "Play_VO_Character_Hazuki_InGame_Combat_Injury",
      IsDeathAudio = false
    }
  }
}
