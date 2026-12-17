return {
  count = 35,
  is_array = true,
  rows = {
    {
      Name = "1",
      ID = 1,
      Type = "道具",
      Order = "add_item",
      OrderName = "添加单个道具",
      ParameterList = {"道具ID", "数量"}
    },
    {
      Name = "2",
      ID = 2,
      Type = "道具",
      Order = "add_money",
      OrderName = "添加货币",
      ParameterList = {"货币ID", "数量"}
    },
    {
      Name = "3",
      ID = 3,
      Type = "道具",
      Order = "",
      OrderName = "消耗道具",
      ParameterList = {
        "道具ID",
        "消耗数量"
      }
    },
    {
      Name = "4",
      ID = 4,
      Type = "道具",
      Order = "",
      OrderName = "消耗货币",
      ParameterList = {
        "货币ID",
        "消耗数量"
      }
    },
    {
      Name = "5",
      ID = 5,
      Type = "道具",
      Order = "",
      OrderName = "清空背包",
      ParameterList = {
        "【背包类型】\n0-全部背包\n1-背包1\n2-背包2"
      }
    },
    {
      Name = "6",
      ID = 6,
      Type = "道具",
      Order = "",
      OrderName = "批量添加道具",
      ParameterList = {
        "道具大类",
        "道具子类",
        "增加数量"
      }
    },
    {
      Name = "7",
      ID = 7,
      Type = "任务",
      Order = "",
      OrderName = "重置任务",
      ParameterList = {"任务ID", "账号ID"}
    },
    {
      Name = "8",
      ID = 8,
      Type = "任务",
      Order = "",
      OrderName = "完成指定任务",
      ParameterList = {"任务ID", "账号ID"}
    },
    {
      Name = "9",
      ID = 9,
      Type = "任务",
      Order = "",
      OrderName = "开放任务",
      ParameterList = {"任务ID", "账号ID"}
    },
    {
      Name = "10",
      ID = 10,
      Type = "邮件",
      Order = "send_mail",
      OrderName = "发送邮件",
      ParameterList = {
        "邮件ID",
        "邮件封数",
        "类型（1-普通 2-全局）",
        "附件(0/1)"
      }
    },
    {
      Name = "11",
      ID = 11,
      Type = "关卡结算",
      Order = "",
      OrderName = "一键通关指定关卡",
      ParameterList = {"关卡ID"}
    },
    {
      Name = "12",
      ID = 12,
      Type = "体力",
      Order = "",
      OrderName = "加体力",
      ParameterList = {}
    },
    {
      Name = "13",
      ID = 13,
      Type = "体力",
      Order = "",
      OrderName = "减体力",
      ParameterList = {}
    },
    {
      Name = "14",
      ID = 14,
      Type = "玩家等级",
      Order = "add_exp",
      OrderName = "增加玩家经验",
      ParameterList = {"经验值"}
    },
    {
      Name = "15",
      ID = 15,
      Type = "角色养成",
      Order = "get_all_characters",
      OrderName = "解锁全部角色",
      ParameterList = {}
    },
    {
      Name = "16",
      ID = 16,
      Type = "角色养成",
      Order = "change_character_level",
      OrderName = "调整角色等级",
      ParameterList = {"角色ID", "等级"}
    },
    {
      Name = "17",
      ID = 17,
      Type = "角色养成",
      Order = "",
      OrderName = "重置角色技能等级",
      ParameterList = {
        "角色ID",
        "技能编号（技能1、技能2、技能3）",
        "技能等级"
      }
    },
    {
      Name = "18",
      ID = 18,
      Type = "角色养成",
      Order = "change_character_level",
      OrderName = "调整角色等级（角色名）",
      ParameterList = {"角色名", "等级"}
    },
    {
      Name = "31",
      ID = 31,
      Type = "巡查",
      Order = "rogue_set_next_node_eventid",
      OrderName = "巡查事件",
      ParameterList = {"事件ID"}
    },
    {
      Name = "32",
      ID = 32,
      Type = "巡查",
      Order = "rogue_add_all_char_to_formation",
      OrderName = "巡查全角色",
      ParameterList = {}
    },
    {
      Name = "33",
      ID = 33,
      Type = "巡查",
      Order = "rogue_add_item",
      OrderName = "巡查添加祝福/奇物",
      ParameterList = {
        "祝福/奇物ID"
      }
    },
    {
      Name = "34",
      ID = 34,
      Type = "巡查",
      Order = "rogue_del_item",
      OrderName = "巡查删除祝福/奇物",
      ParameterList = {
        "祝福/奇物ID"
      }
    },
    {
      Name = "35",
      ID = 35,
      Type = "巡查",
      Order = "rogue_clear_item",
      OrderName = "巡查清空祝福/奇物",
      ParameterList = {
        "清空类型（所有0、祝福1、奇物2）"
      }
    },
    {
      Name = "36",
      ID = 36,
      Type = "巡查",
      Order = "rogue_add_currency",
      OrderName = "巡查添加金币",
      ParameterList = {
        "金币数量"
      }
    },
    {
      Name = "37",
      ID = 37,
      Type = "巡查",
      Order = "rogue_sub_currency",
      OrderName = "巡查删除金币",
      ParameterList = {
        "金币数量"
      }
    },
    {
      Name = "38",
      ID = 38,
      Type = "巡查",
      Order = "rogue_clear_currency",
      OrderName = "巡查清空金币",
      ParameterList = {}
    },
    {
      Name = "39",
      ID = 39,
      Type = "巡查",
      Order = "rogue_settle_always_thru",
      OrderName = "巡查结算无条件通关",
      ParameterList = {}
    },
    {
      Name = "40",
      ID = 40,
      Type = "巡查",
      Order = "rogue_unlock_talent",
      OrderName = "巡查解锁天赋",
      ParameterList = {
        "天赋ID(0所有天赋)"
      }
    },
    {
      Name = "41",
      ID = 41,
      Type = "巡查",
      Order = "rogue_lock_talent",
      OrderName = "巡查删除天赋",
      ParameterList = {
        "天赋ID(0所有天赋)"
      }
    },
    {
      Name = "42",
      ID = 42,
      Type = "巡查",
      Order = "rogue_mbti_stress",
      OrderName = "MBTI压力测试",
      ParameterList = {
        "队伍中队员所在槽位(从1开始)",
        "事件选项(从1开始)",
        "次数(默认1000次)"
      }
    },
    {
      Name = "43",
      ID = 43,
      Type = "巡查",
      Order = "rogue_clear_gameplay",
      OrderName = "清除局内(一个地点)数据",
      ParameterList = {}
    },
    {
      Name = "44",
      ID = 44,
      Type = "巡查",
      Order = "rogue_clear_archive",
      OrderName = "清除局外(天赋/图鉴等)数据",
      ParameterList = {}
    },
    {
      Name = "45",
      ID = 45,
      Type = "小肉鸽",
      Order = "minirogue_reset",
      OrderName = "小肉鸽重置数据",
      ParameterList = {}
    },
    {
      Name = "46",
      ID = 46,
      Type = "小肉鸽",
      Order = "active_one_talent",
      OrderName = "激活角色天赋",
      ParameterList = {"角色ID", "天赋ID"}
    },
    {
      Name = "47",
      ID = 47,
      Type = "巡查",
      Order = "rogue_set_verify",
      OrderName = "巡查设置鉴定结果",
      ParameterList = {
        "鉴定结果0-3(-1清除GM设置)"
      }
    }
  }
}
