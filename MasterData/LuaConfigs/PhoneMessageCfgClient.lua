local FLocText = UE.FLocText
return {
  count = 54,
  rows = {
    ["101000001"] = {
      Name = "101000001",
      ID = "101000001",
      MessageID = 101000,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000001_LOC_String", "即将进入交融时刻，"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000002"] = {
      Name = "101000002",
      ID = "101000002",
      MessageID = 101000,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000002_LOC_String", "战争已经开始。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000003"] = {
      Name = "101000003",
      ID = "101000003",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000003_LOC_String", "十米，也可能比十米还高……"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000004"] = {
      Name = "101000004",
      ID = "101000004",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000004_LOC_String", "总之已经到致死量。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000005"] = {
      Name = "101000005",
      ID = "101000005",
      MessageID = 101000,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000005_LOC_String", "我是助手。"),
      MessageChoice = {
        {
          Optionid = 1,
          LOC_ChoiceString = "我是助手。",
          JumpTo = "101000006"
        },
        {
          Optionid = 2,
          LOC_ChoiceString = "我是助手。",
          JumpTo = "101000006"
        },
        {
          Optionid = 3,
          LOC_ChoiceString = "我是助手。",
          JumpTo = "101000006"
        }
      },
      JumpTo = 101000006
    },
    ["101000006"] = {
      Name = "101000006",
      ID = "101000006",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000006_LOC_String", "我是刚进去的那位女士的助手。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000007"] = {
      Name = "101000007",
      ID = "101000007",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000007_LOC_String", "呵呵，没想到吧！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000008"] = {
      Name = "101000008",
      ID = "101000008",
      MessageID = 101000,
      SpeakerName = "流氓B",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000008_LOC_String", "你——是紫式部老师的助手？一副小白脸的样子，居然也是调查灵异现象的专家？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000009"] = {
      Name = "101000009",
      ID = "101000009",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000009_LOC_String", "不可以以貌取人啊，重要的是内在，尤其是头脑，和不屈的意志！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000010"] = {
      Name = "101000010",
      ID = "101000010",
      MessageID = 101000,
      SpeakerName = "流氓B",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000010_LOC_String", "厉害啊！我读书少，最敬佩——"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000011"] = {
      Name = "101000011",
      ID = "101000011",
      MessageID = 101000,
      SpeakerName = "流氓A",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000011_LOC_String", "你个智障！反倒把我们的老底抖清爽了？快去确认他的身份！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000012"] = {
      Name = "101000012",
      ID = "101000012",
      MessageID = 101000,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000012_LOC_String", "（先跑再说！）"),
      MessageChoice = {},
      JumpTo = 101000013
    },
    ["101000013"] = {
      Name = "101000013",
      ID = "101000013",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000013_LOC_String", "拜拜了家人们！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000014"] = {
      Name = "101000014",
      ID = "101000014",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000014_LOC_String", "溜了溜了！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000015"] = {
      Name = "101000015",
      ID = "101000015",
      MessageID = 101000,
      SpeakerName = "流氓A",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000015_LOC_String", "喂——你果然有问题。还是干脆做掉算了？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000016"] = {
      Name = "101000016",
      ID = "101000016",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000016_LOC_String", "……"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000017"] = {
      Name = "101000017",
      ID = "101000017",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000017_LOC_String", "（守卫减少到一人了，现在说不定能跑掉……但紫式部……）"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000018"] = {
      Name = "101000018",
      ID = "101000018",
      MessageID = 101000,
      SpeakerName = "",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000018_LOC_String", "专家就是我"),
      MessageChoice = {},
      JumpTo = 101000019
    },
    ["101000019"] = {
      Name = "101000019",
      ID = "101000019",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000019_LOC_String", "我是你们「社长」请来，调查工地灵异现象的专家。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000020"] = {
      Name = "101000020",
      ID = "101000020",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000020_LOC_String", "（但是，不处理癔兽，事件迟早曝光。他们极有可能请民间专家协助调查。）"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000021"] = {
      Name = "101000021",
      ID = "101000021",
      MessageID = 101000,
      SpeakerName = "流氓A",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000021_LOC_String", "难道你是紫式部老师的人？稍等，我去确认一下。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000022"] = {
      Name = "101000022",
      ID = "101000022",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000022_LOC_String", "（灵异事件影响开发商炒地皮，他们极有可能请民间专家协助调查。）"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000023"] = {
      Name = "101000023",
      ID = "101000023",
      MessageID = 101000,
      SpeakerName = "紫式部",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000023_LOC_String", "他是我的助手，<playername/>。「社长」没告诉你吗？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000024"] = {
      Name = "101000024",
      ID = "101000024",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000024_LOC_String", "——？！紫式部……？！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000025"] = {
      Name = "101000025",
      ID = "101000025",
      MessageID = 101000,
      SpeakerName = "流氓A",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000025_LOC_String", "啊，原来是<playername/>大哥！是我冒犯了！里面请，里面请！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101000026"] = {
      Name = "101000026",
      ID = "101000026",
      MessageID = 101000,
      SpeakerName = "我",
      Type = 3,
      LOC_String = FLocText("PhoneMessageCfgClient", "101000026_LOC_String", "……你想做什么？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001001"] = {
      Name = "101001001",
      ID = "101001001",
      MessageID = 101001,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001001_LOC_String", "我…………"),
      MessageChoice = {},
      JumpTo = 101001002
    },
    ["101001002"] = {
      Name = "101001002",
      ID = "101001002",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001002_LOC_String", "呃，那个什么……"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001003"] = {
      Name = "101001003",
      ID = "101001003",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001003_LOC_String", "你在吗？我……"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001004"] = {
      Name = "101001004",
      ID = "101001004",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001004_LOC_String", "领航员，我在哦。怎么了？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001005"] = {
      Name = "101001005",
      ID = "101001005",
      MessageID = 101001,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001005_LOC_String", "在吗？有急事！"),
      MessageChoice = {},
      JumpTo = 101001006
    },
    ["101001006"] = {
      Name = "101001006",
      ID = "101001006",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001006_LOC_String", "在吗？突然有急事！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001007"] = {
      Name = "101001007",
      ID = "101001007",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001007_LOC_String", "急急急！十万火急！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001008"] = {
      Name = "101001008",
      ID = "101001008",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001008_LOC_String", "发生什么事了？怎么慌慌张张的呀。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001009"] = {
      Name = "101001009",
      ID = "101001009",
      MessageID = 101001,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001009_LOC_String", "呼叫娜娜"),
      MessageChoice = {},
      JumpTo = 101001010
    },
    ["101001010"] = {
      Name = "101001010",
      ID = "101001010",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001010_LOC_String", "娜娜娜娜我是<playername/>，收到请回复！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001011"] = {
      Name = "101001011",
      ID = "101001011",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001011_LOC_String", "<playername/>，娜娜收到~"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001012"] = {
      Name = "101001012",
      ID = "101001012",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001012_LOC_String", "这是在玩什么新游戏吗？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001013"] = {
      Name = "101001013",
      ID = "101001013",
      MessageID = 101001,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001013_LOC_String", "正在测试新手机"),
      MessageChoice = {},
      JumpTo = 101001014
    },
    ["101001014"] = {
      Name = "101001014",
      ID = "101001014",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001014_LOC_String", "嘿嘿，没什么啦，其实就是正在测试新手机的功能而已。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001015"] = {
      Name = "101001015",
      ID = "101001015",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001015_LOC_String", "娜娜是不是以为我要说什么大事，紧张了？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001016"] = {
      Name = "101001016",
      ID = "101001016",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001016_LOC_String", "原来如此~"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001017"] = {
      Name = "101001017",
      ID = "101001017",
      MessageID = 101001,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001017_LOC_String", "想吓吓你"),
      MessageChoice = {},
      JumpTo = 101001018
    },
    ["101001018"] = {
      Name = "101001018",
      ID = "101001018",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001018_LOC_String", "娜娜怎么这么淡定？本来想看看你着急的样子呢。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001019"] = {
      Name = "101001019",
      ID = "101001019",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001019_LOC_String", "失望了。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001020"] = {
      Name = "101001020",
      ID = "101001020",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001020_LOC_String", "呵呵~那我下次会着急一些的。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001021"] = {
      Name = "101001021",
      ID = "101001021",
      MessageID = 101001,
      SpeakerName = "",
      Type = 0,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001021_LOC_String", "娜娜真好"),
      MessageChoice = {},
      JumpTo = 101001022
    },
    ["101001022"] = {
      Name = "101001022",
      ID = "101001022",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001022_LOC_String", "我就知道娜娜肯定在，娜娜真好！"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001023"] = {
      Name = "101001023",
      ID = "101001023",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001023_LOC_String", "我给好多人发了消息，只有娜娜回复我了，呜呜QAQ"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001024"] = {
      Name = "101001024",
      ID = "101001024",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001024_LOC_String", "哎呀，是这样吗？那我是不是也不回复比较好呢……？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001025"] = {
      Name = "101001025",
      ID = "101001025",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001025_LOC_String", "可是我不想错过你的消息呀。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001026"] = {
      Name = "101001026",
      ID = "101001026",
      MessageID = 101001,
      SpeakerName = "娜娜",
      Type = 2,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001026_LOC_String", "下次只给我发消息，好不好？"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001027"] = {
      Name = "101001027",
      ID = "101001027",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001027_LOC_String", "嘿嘿，没什么事了。"),
      MessageChoice = {},
      JumpTo = 0
    },
    ["101001028"] = {
      Name = "101001028",
      ID = "101001028",
      MessageID = 101001,
      SpeakerName = "我",
      Type = 1,
      LOC_String = FLocText("PhoneMessageCfgClient", "101001028_LOC_String", "虽然没什么事了，但是想给娜娜发一条超级长的消息看看效果，不知道娜娜是什么反应呢，好期待呀！虽然没什么事了，但是想给娜娜发一条超级长的消息看看效果，不知道娜娜是什么反应呢，好期待呀！虽然没什么事了，但是想给娜娜发一条超级长的消息看看效果，不知道娜娜是什么反应呢，好期待呀！"),
      MessageChoice = {},
      JumpTo = 0
    }
  }
}
