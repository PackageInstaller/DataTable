local FLocText = UE.FLocText
return {
  count = 31,
  rows = {
    ["1000"] = {
      Name = "1000",
      ID = 1000,
      LOC_Title = FLocText("MailCfgClient", "1000_LOC_Title", "问卷奖励发放"),
      LOC_Sender = FLocText("MailCfgClient", "1000_LOC_Sender", "特米纳尔城市管理系统"),
      LOC_Text = FLocText("MailCfgClient", "1000_LOC_Text", "感谢领航员填写体验问卷，请查收对应奖励~"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {
        {
          ID = 2,
          Count = 100,
          Weight = 0
        }
      }
    },
    ["1001"] = {
      Name = "1001",
      ID = 1001,
      LOC_Title = FLocText("MailCfgClient", "1001_LOC_Title", "任务奖励…"),
      LOC_Sender = FLocText("MailCfgClient", "1001_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "1001_LOC_Text", "领航员忘记领取昨天的日常任务奖励了喵！多亏有可靠的本喵在，才帮领航员把这些好东西都保存下来了。总之，这次别忘记了喵！"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["1002"] = {
      Name = "1002",
      ID = 1002,
      LOC_Title = FLocText("MailCfgClient", "1002_LOC_Title", "道具过期了喵！"),
      LOC_Sender = FLocText("MailCfgClient", "1002_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "1002_LOC_Text", "领航员，背包中的{ItemCountInfo}，已经到期限时间了，善解人意的本喵已经为领航员转化成有用的东西了~"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["1003"] = {
      Name = "1003",
      ID = 1003,
      LOC_Title = FLocText("MailCfgClient", "1003_LOC_Title", "特米納爾緊急公告"),
      LOC_Sender = FLocText("MailCfgClient", "1003_LOC_Sender", "特米納爾城市管理中心"),
      LOC_Text = FLocText("MailCfgClient", "1003_LOC_Text", "親愛的領航員：\n由於突發的癔獸災害影響，靈泊巴士需要進行臨時停泊修整。\n\n由於維護期間無法登入遊戲，給您帶來的不便我們深表歉意，附件是發放給您的補償，請盡快領取。\n\n感謝您的支持！"),
      Weight = 10,
      ExpireDay = 7,
      Flag = false,
      ItemReward = {
        {
          ID = 1011,
          Count = 10,
          Weight = 0
        }
      }
    },
    ["1004"] = {
      Name = "1004",
      ID = 1004,
      LOC_Title = FLocText("MailCfgClient", "1004_LOC_Title", "登录奖励补发"),
      LOC_Sender = FLocText("MailCfgClient", "1004_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "1004_LOC_Text", "昨天的登录奖励还没有领取喵！来都来了，记得把有用的东西都捎上！"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["1005"] = {
      Name = "1005",
      ID = 1005,
      LOC_Title = FLocText("MailCfgClient", "1005_LOC_Title", "资源下载奖励喵"),
      LOC_Sender = FLocText("MailCfgClient", "1005_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "1005_LOC_Text", "这是下载全部重要资源应得的奖励。\n多亏本喵眼疾手快，已经替领航员拿下了喵！\n\n快收下吧，领航员。"),
      Weight = 10,
      ExpireDay = 7,
      Flag = false,
      ItemReward = {
        {
          ID = 2,
          Count = 50,
          Weight = 0
        }
      }
    },
    ["1006"] = {
      Name = "1006",
      ID = 1006,
      LOC_Title = FLocText("MailCfgClient", "1006_LOC_Title", "累计充值奖励，请查收"),
      LOC_Sender = FLocText("MailCfgClient", "1006_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "1006_LOC_Text", "\n承蒙领航员的喜爱~\n附件是本次测试累计充值的奖励，请及时领取并填写。\n\n有了您的同行，卡蕾多骑士终将驶向明日！"),
      Weight = 1,
      ExpireDay = 14,
      Flag = true,
      ItemReward = {
        {
          ID = 7020,
          Count = 1,
          Weight = 0
        }
      }
    },
    ["1007"] = {
      Name = "1007",
      ID = 1007,
      LOC_Title = FLocText("MailCfgClient", "1007_LOC_Title", "带领RIDER们，驶向明天喵"),
      LOC_Sender = FLocText("MailCfgClient", "1007_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "1007_LOC_Text", "就在刚刚，体征检测器显示领航员的意识已经恢复了，太好了喵。\n本喵已经向你开放了巴士的各类设施使用权限，领航执照也为你注册好了喵，部分系统可能需要你认证一下，领航员这么聪明，遇到了一定能学会的喵。\n既然领航员已经醒了，那本喵也有些事情不得不告诉你喵，本喵想了好久，只有你才能为本喵主持公道喵。\n——这25年里，普罗米把巴士上最舒服的那张床让了出来，还严防死守不让本喵进你的房间，真是太可恶了喵！\n不好，普罗米好像抬头向本喵看了一眼！不多说了，本喵去维护巴士外壳的隐形迷彩了，之后咱们重返特米纳尔可不能被普通市民当成UFO喵。\n对了，在你昏迷期间本喵和普罗米收集了不少泪滴，都一并随件发送过来了喵。多亏了本喵的超绝驾驶技术，几次三番把下车采集泪滴的普罗米从突发性意识海涨潮中捞了回来。可惜当时的行车记录已经过期了，要不然领航员就能欣赏到比有史以来任何动作大片都要精彩的伟大车技了喵。\n无论如何，领航员，带领RIDER们驶向明天吧！"),
      Weight = 1,
      ExpireDay = 365,
      Flag = false,
      ItemReward = {
        {
          ID = 2,
          Count = 1600,
          Weight = 0
        }
      }
    },
    ["1008"] = {
      Name = "1008",
      ID = 1008,
      LOC_Title = FLocText("MailCfgClient", "1008_LOC_Title", "预购活动奖励"),
      LOC_Sender = FLocText("MailCfgClient", "1008_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "1008_LOC_Text", "领航员，信号捕捉装置好像收到回复了喵~快看看Rider给你写了什么吧！"),
      Weight = 2,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2001"] = {
      Name = "2001",
      ID = 2001,
      LOC_Title = FLocText("MailCfgClient", "2001_LOC_Title", "第【{BossRushID}】期灭虫通关奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2001_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2001_LOC_Text", "亲爱的领航员，\n\n你的{Attachment}忘记领取。\n\n系统已为你自动保存。请注意查收。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2002"] = {
      Name = "2002",
      ID = 2002,
      LOC_Title = FLocText("MailCfgClient", "2002_LOC_Title", "第【{BossRushID}】期灭虫排行奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2002_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2002_LOC_Text", "亲爱的领航员，\n\n你的{Attachment}忘记领取。\n\n系统已为你自动保存。请注意查收。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2003"] = {
      Name = "2003",
      ID = 2003,
      LOC_Title = FLocText("MailCfgClient", "2003_LOC_Title", "第【{BossRushID}】期灭虫计划结算"),
      LOC_Sender = FLocText("MailCfgClient", "2003_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2003_LOC_Text", "亲爱的领航员，\n\n您在本期灭虫计划的结算分数是{score}，讨伐总榜排名为{Rank}名；区域榜排名为{AreaRank}名。\n\n附件是本期讨伐排名的结算奖励，还请及时领取。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2004"] = {
      Name = "2004",
      ID = 2004,
      LOC_Title = FLocText("MailCfgClient", "2004_LOC_Title", "成就排行榜名次奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2004_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2004_LOC_Text", "亲爱的领航员，\n\n您在本次成就排行榜中，结算分数是{score}，排名为第{Rank}名！\n\n附件是本期成就排行榜的名次奖励，还请及时领取。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2005"] = {
      Name = "2005",
      ID = 2005,
      LOC_Title = FLocText("MailCfgClient", "2005_LOC_Title", "约会排行榜结算奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2005_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2005_LOC_Text", "亲爱的领航员，\n\n您在本次约会积分排行榜中，结算分数是{score}，排名为第{Rank}名！\n\n附件是本期排行的名次奖励，还请及时领取。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2006"] = {
      Name = "2006",
      ID = 2006,
      LOC_Title = FLocText("MailCfgClient", "2006_LOC_Title", "巡游活动排行榜结算奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2006_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2006_LOC_Text", "亲爱的领航员，\n\n您在本次巡游活动排行榜中，结算分数是{score}，排名为{AreaRank}名！\n\n附件是本期排行的名次奖励，还请及时领取。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2007"] = {
      Name = "2007",
      ID = 2007,
      LOC_Title = FLocText("MailCfgClient", "2007_LOC_Title", "巡游活动未领取奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2007_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2007_LOC_Text", "亲爱的领航员，\n\n您在本次巡游活动中，有尚未领取的奖励，本喵特改为邮件发送给你！\n\n附件是奖励，还请及时领取。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2008"] = {
      Name = "2008",
      ID = 2008,
      LOC_Title = FLocText("MailCfgClient", "2008_LOC_Title", "显影行动难度挑战奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2008_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2008_LOC_Text", "亲爱的领航员，\n\n您的难度挑战奖励忘记领取。\n\n系统已为你自动保存。请注意查收。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2009"] = {
      Name = "2009",
      ID = 2009,
      LOC_Title = FLocText("MailCfgClient", "2009_LOC_Title", "显影行动每日奖励"),
      LOC_Sender = FLocText("MailCfgClient", "2009_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "2009_LOC_Text", "亲爱的领航员，\n\n您的每日奖励忘记领取。\n\n系统已为你自动保存。请注意查收。"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["2101"] = {
      Name = "2101",
      ID = 2101,
      LOC_Title = FLocText("MailCfgClient", "2101_LOC_Title", "所持道具已达上限，改为邮件发送"),
      LOC_Sender = FLocText("MailCfgClient", "2101_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "2101_LOC_Text", "领航员有道具已经达到上限，本喵特改为邮件发送给你，记得及时处理呦~"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["3001"] = {
      Name = "3001",
      ID = 3001,
      LOC_Title = FLocText("MailCfgClient", "3001_LOC_Title", "娜娜 ❤ 怦然心动"),
      LOC_Sender = FLocText("MailCfgClient", "3001_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "3001_LOC_Text", "感谢领航员一路以来的支持~这里为您准备了羁绊特供补给！\n领取附件道具后，可直接将〖娜娜〗的亲密阶段提升至4阶~\n尽快领取，感受属于你和〖娜娜〗的心动体验吧~"),
      Weight = 20,
      ExpireDay = 7,
      Flag = true,
      ItemReward = {
        {
          ID = 11715101,
          Count = 1,
          Weight = 0
        }
      }
    },
    ["3002"] = {
      Name = "3002",
      ID = 3002,
      LOC_Title = FLocText("MailCfgClient", "3002_LOC_Title", "白伶 ❤ 怦然心动"),
      LOC_Sender = FLocText("MailCfgClient", "3002_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "3002_LOC_Text", "感谢领航员一路以来的支持~这里为您准备了羁绊特供补给！\n领取附件道具后，可直接将〖白伶〗的亲密阶段提升至4阶~\n尽快领取，感受属于你和〖白伶〗的心动体验吧~"),
      Weight = 20,
      ExpireDay = 7,
      Flag = true,
      ItemReward = {
        {
          ID = 11715117,
          Count = 1,
          Weight = 0
        }
      }
    },
    ["3003"] = {
      Name = "3003",
      ID = 3003,
      LOC_Title = FLocText("MailCfgClient", "3003_LOC_Title", "紫式部 ❤ 怦然心动"),
      LOC_Sender = FLocText("MailCfgClient", "3003_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "3003_LOC_Text", "感谢领航员一路以来的支持~这里为您准备了羁绊特供补给！\n领取附件道具后，可直接将〖紫式部〗的亲密阶段提升至4阶~\n尽快领取，感受属于你和〖紫式部〗的心动体验吧~"),
      Weight = 20,
      ExpireDay = 7,
      Flag = true,
      ItemReward = {
        {
          ID = 11715108,
          Count = 1,
          Weight = 0
        }
      }
    },
    ["3004"] = {
      Name = "3004",
      ID = 3004,
      LOC_Title = FLocText("MailCfgClient", "3004_LOC_Title", "亚纪子 ❤ 怦然心动"),
      LOC_Sender = FLocText("MailCfgClient", "3004_LOC_Sender", "系统"),
      LOC_Text = FLocText("MailCfgClient", "3004_LOC_Text", "感谢领航员一路以来的支持~这里为您准备了羁绊特供补给！\n领取附件道具后，可直接将〖亚纪子〗的亲密阶段提升至4阶~\n尽快领取，感受属于你和〖亚纪子〗的心动体验吧~"),
      Weight = 20,
      ExpireDay = 7,
      Flag = true,
      ItemReward = {
        {
          ID = 11715106,
          Count = 1,
          Weight = 0
        }
      }
    },
    ["3005"] = {
      Name = "3005",
      ID = 3005,
      LOC_Title = FLocText("MailCfgClient", "3005_LOC_Title", "昨日的纸笺"),
      LOC_Sender = FLocText("MailCfgClient", "3005_LOC_Sender", "昨日的少女"),
      LOC_Text = FLocText("MailCfgClient", "3005_LOC_Text", "<SkillDesc_AOE>醒来后，普罗米和凯尔喵交给了你一张塔罗牌和一张纸笺。</>\n<SkillDesc_AOE>离别之际，魔术师少女只来得及写下寥寥数语。</>\n\n领航员，今后尚有漫长的旅途，请你勇敢地向前吧！"),
      Weight = 10,
      ExpireDay = 30,
      Flag = true,
      ItemReward = {
        {
          ID = 5010107,
          Count = 1,
          Weight = 0
        }
      }
    },
    ["4001"] = {
      Name = "4001",
      ID = 4001,
      LOC_Title = FLocText("MailCfgClient", "4001_LOC_Title", "「一隅万花」奖励补发邮件"),
      LOC_Sender = FLocText("MailCfgClient", "4001_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "4001_LOC_Text", "领航员，上一期的「一隅万花」已经结束了，但你还有一些奖励没有领取喵！本喵怎么可能让领航员错过这些好东西呢，统统都帮你收好了，快来看看吧喵！"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["4002"] = {
      Name = "4002",
      ID = 4002,
      LOC_Title = FLocText("MailCfgClient", "4002_LOC_Title", "「世界课题」奖励补发邮件"),
      LOC_Sender = FLocText("MailCfgClient", "4002_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "4002_LOC_Text", "领航员，本喵发现你在上一期的「世界课题」里有一些奖励忘记领取了喵！这些珍贵的材料本喵都帮你好好保存着呢，下次记得及时领取，不要浪费努力成果喵！"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    },
    ["4003"] = {
      Name = "4003",
      ID = 4003,
      LOC_Title = FLocText("MailCfgClient", "4003_LOC_Title", "「一隅万花」经验补发邮件"),
      LOC_Sender = FLocText("MailCfgClient", "4003_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "4003_LOC_Text", "领航员完成了「一隅万花」的任务却忘记领取经验了喵！还好本喵眼尖，已经帮领航员把「一隅万花」的{Exp}点经验都领取好了。下次做完记得顺手领走喵～"),
      Weight = 10,
      ExpireDay = 7,
      Flag = false,
      ItemReward = {}
    },
    ["4004"] = {
      Name = "4004",
      ID = 4004,
      LOC_Title = FLocText("MailCfgClient", "4004_LOC_Title", "「世界课题」经验补发邮件"),
      LOC_Sender = FLocText("MailCfgClient", "4004_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "4004_LOC_Text", "领航员完成了「世界课题」的任务却忘记领取经验了喵！还好本喵眼尖，已经帮领航员把「世界课题」的{Exp}点经验都领取好了。下次做完记得顺手领走喵～"),
      Weight = 10,
      ExpireDay = 7,
      Flag = false,
      ItemReward = {}
    },
    ["4005"] = {
      Name = "4005",
      ID = 4005,
      LOC_Title = FLocText("MailCfgClient", "4005_LOC_Title", "「世界课题」即将关闭"),
      LOC_Sender = FLocText("MailCfgClient", "4005_LOC_Sender", "凯尔"),
      LOC_Text = FLocText("MailCfgClient", "4005_LOC_Text", "亲爱的领航员，本期「世界课题」即将结束，请及时注意奖励的领取情况。未领取的奖励将在活动结束后通过邮件发放。"),
      Weight = 10,
      ExpireDay = 7,
      Flag = false,
      ItemReward = {}
    },
    ["4010"] = {
      Name = "4010",
      ID = 4010,
      LOC_Title = FLocText("MailCfgClient", "4010_LOC_Title", "「至尊黑卡」到期提醒"),
      LOC_Sender = FLocText("MailCfgClient", "4010_LOC_Sender", "杨"),
      LOC_Text = FLocText("MailCfgClient", "4010_LOC_Text", "领航员，提醒一下——你在小店的至尊黑卡将在{ExpireDate}到期。像你这样的重要顾客，想续上的话来店里找我便是。希望我们的合作能长长久久~"),
      Weight = 10,
      ExpireDay = 7,
      Flag = false,
      ItemReward = {}
    },
    ["4011"] = {
      Name = "4011",
      ID = 4011,
      LOC_Title = FLocText("MailCfgClient", "4011_LOC_Title", "「至尊黑卡」到期提醒"),
      LOC_Sender = FLocText("MailCfgClient", "4011_LOC_Sender", "杨"),
      LOC_Text = FLocText("MailCfgClient", "4011_LOC_Text", "领航员，你在小店的至尊黑卡已经到期了。但别担心，老主顾的交情可不会过期。这段时间承蒙照顾，小店会一直期待你的再次光顾。一切顺利~"),
      Weight = 10,
      ExpireDay = 30,
      Flag = false,
      ItemReward = {}
    }
  }
}
