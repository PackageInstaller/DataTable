local FLocText = UE.FLocText
return {
  count = 42,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      SkillId = 60101,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "101_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "101_LOC_OptionText", "和艾冻冻惬意享用一餐"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "101_LOC_OptionEffectText", "获得{{Icon:StaminaTemp}}{{Icon:StaminaTemp}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "101_LOC_OptionContinueText", "你们点了两份招牌拉面，在木质吧台前坐下。\n\n明明是一样的口味，你的面前却不时出现艾冻冻的筷子：“嗯，领航员碗里的果然更香！”\n\n热汤下肚，整个人都暖了起来，连日的疲惫一扫而空。")
    },
    ["102"] = {
      Name = "102",
      ID = 102,
      SkillId = 60102,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "102_LOC_OptionLockText", "当前精力上限不足"),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "102_LOC_OptionText", "挑战超大碗！"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "102_LOC_OptionEffectText", "精力上限降低{{ServerParams[1]}}点，获得{{ServerParams[2]}}{{Icon:Gold}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "102_LOC_OptionContinueText", "面对堆成小山的笋尖和叉烧，你掀起袖子，陷入苦战……\n\n汤碗见底的瞬间，店主宣布你们挑战胜利。艾冻冻跳了起来，欢呼着搂住你的脖子。\n\n成功取得免单，外加双人美食代金券——好撑啊！")
    },
    ["211"] = {
      Name = "211",
      ID = 211,
      SkillId = 60211,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "211_LOC_OptionLockText", "约会经费不够了"),
      IsLoop = true,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "211_LOC_OptionText", "买下这件，接着逛"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "211_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{ServerParams[2]}}点后备精力。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "211_LOC_OptionContinueText", "新买小物刚收进袋子，米思媞的笑意还没收住，便又停在了下一扇橱窗前。你正想提醒她方才说的“最后一家”，她已经指着里面回过头来：“这个是不是也很适合？”")
    },
    ["221"] = {
      Name = "221",
      ID = 221,
      SkillId = 60221,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "221_LOC_OptionLockText", "约会经费不够了"),
      IsLoop = true,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "221_LOC_OptionText", "买下这件，接着逛"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "221_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，购买【{{ServerParams2:GainItemName]}}】。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "221_LOC_OptionContinueText", "新买小物刚收进袋子，米思媞的笑意还没收住，便又停在了下一扇橱窗前。你正想提醒她方才说的“最后一家”，她已经指着里面回过头来：“这个是不是也很适合？”")
    },
    ["231"] = {
      Name = "231",
      ID = 231,
      SkillId = 60231,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "231_LOC_OptionLockText", "约会经费不够了"),
      IsLoop = true,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "231_LOC_OptionText", "买下这件，接着逛"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "231_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，购买【{{ServerParams2:RelicName]}}】。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "231_LOC_OptionContinueText", "新买小物刚收进袋子，米思媞的笑意还没收住，便又停在了下一扇橱窗前。你正想提醒她方才说的“最后一家”，她已经指着里面回过头来：“这个是不是也很适合？”")
    },
    ["241"] = {
      Name = "241",
      ID = 241,
      SkillId = 60241,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "241_LOC_OptionLockText", "约会经费不够了"),
      IsLoop = true,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "241_LOC_OptionText", "买下这件，接着逛"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "241_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，使{{Icon:DialLv}}提升{{ServerParams[2]}}级。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "241_LOC_OptionContinueText", "新买小物刚收进袋子，米思媞的笑意还没收住，便又停在了下一扇橱窗前。你正想提醒她方才说的“最后一家”，她已经指着里面回过头来：“这个是不是也很适合？”")
    },
    ["212"] = {
      Name = "212",
      ID = 212,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "212_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "212_LOC_OptionText", "随便看看就好"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "212_LOC_OptionEffectText", "离开。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "212_LOC_OptionContinueText", "“今天先逛到这里吧。”你牵住米思媞，把她从下一扇橱窗前带开。\n\n她仍有些舍不得地回头看了一眼，走出几步后却又笑起来：“那就留给下次。”\n\n商场的促销广播渐渐落在身后，你们提着今天的收获，一起走向出口。")
    },
    ["222"] = {
      Name = "222",
      ID = 222,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "222_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "222_LOC_OptionText", "今天就逛到这里"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "222_LOC_OptionEffectText", "离开。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "222_LOC_OptionContinueText", "剩下的留到下次吧。\n\n米思媞看着你手中的购物袋，笑着靠了过来。\n\n“不错不错。有领航员把关，这生活质量，想不提高都难吧？”")
    },
    ["301"] = {
      Name = "301",
      ID = 301,
      SkillId = 60301,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "301_LOC_OptionLockText", "需要拥有心札"),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "301_LOC_OptionText", "交出一件随身物"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "301_LOC_OptionEffectText", "失去【{{ServerParams1:LoseItemName]}}】，获得 {{ServerParams[2]}} 件随机纪念品。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "301_LOC_OptionContinueText", "娜娜接过你的【{{ServerParams1:LoseItemName]}}】，将它投入漆黑的魔术帽中。\n\n她优雅地挥舞起手中的魔术棒，随后将帽子递到你面前：“打开看看吧~”\n\n你伸手探入，惊讶地发现原来的物品已经消失。\n\n取而代之的，是两件意想不到的礼物。")
    },
    ["302"] = {
      Name = "302",
      ID = 302,
      SkillId = 60302,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "302_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "302_LOC_OptionText", "全押上，翻牌！"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "302_LOC_OptionEffectText", "失去所有{{Icon:Gold}}，随机获得所失去的{{ServerParams[1]|pct}}~{{ServerParams[2]|pct}}{{Icon:Gold}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "302_LOC_OptionContinueText", "娜娜看着你递来的钱包，惊讶地摇了摇头：“真是冒险啊……不过，也只有我的领航员会这样吧？”\n\n一块黑布缓缓盖了上来。纤细的手指覆于其上，轻轻一点——\n\n她牵起你的手，捏住黑布一角：“就让我们共同见证，这一刻的奇迹吧？”")
    },
    ["401"] = {
      Name = "401",
      ID = 401,
      SkillId = 60401,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "401_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "401_LOC_OptionText", "驻足欣赏烟花"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "401_LOC_OptionEffectText", "回复{{ServerParams[1]}}点已损失{{Icon:Heart}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "401_LOC_OptionContinueText", "你们在草坪找到了一处视野开阔的位置，并肩坐了下来。\n\n艾冻冻伸出手，在你耳边数起了升空的焰火：“1、2、3……刚刚那发，是不是比爆爆还要大一点！”\n\n人潮散去。此刻，静静待在一起就是最好的治愈。")
    },
    ["402"] = {
      Name = "402",
      ID = 402,
      SkillId = 60402,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "402_LOC_OptionLockText", "表盘等级未达到{{ServerParams[1]}}级"),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "402_LOC_OptionText", "去摩天轮排队"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "402_LOC_OptionEffectText", "{{Icon:DialLv}}降低{{ServerParams[2]}}级，获得一件随机心札和纪念品。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "402_LOC_OptionContinueText", "你拉着艾冻冻一路小跑冲向摩天轮，踩着倒计时赶上了最后一班。\n\n随着车厢升上夜空，整座城市的霓虹灯潮在你们眼前闪动。\n\n“嘿嘿~按照故事的走向，这时候女主角应该——”艾冻冻忽然灵机一动，抬起下巴向你靠近……\n\n离开时，你们获得了工作人员赠送的限定纪念品。")
    },
    ["501"] = {
      Name = "501",
      ID = 501,
      SkillId = 60501,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "501_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "501_LOC_OptionText", "合上书本，走进夜色"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "501_LOC_OptionEffectText", "下一次【邂逅】行程中，得分率 +{{ServerParams[1]|pct}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "501_LOC_OptionContinueText", "亚纪子合上书，和你推门走回热闹的街上。\n\n特色摊位布满了道路两侧。亚纪子看着不曾见过的商品，频频露出惊奇的表情。\n\n正当你们打算折回，路口传来一阵奇妙的乐声。\n\n亚纪子忽然向前跨了一步，停在你的面前：“要去看看吗？夜晚还长，至于那些故事……咳，回去再看也不迟。”")
    },
    ["502"] = {
      Name = "502",
      ID = 502,
      SkillId = 60502,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "502_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "502_LOC_OptionText", "靠在一起，再读几章"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "502_LOC_OptionEffectText", "获得{{ServerParams[1]}}~{{ServerParams[2]}}{{Icon:Gold}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "502_LOC_OptionContinueText", "你接过书本，让亚纪子靠在肩上，接着往下读……\n\n外面喧哗声不停，你们却渐渐沉入故事里，并没有受到过多干扰。\n\n“前辈……该翻页了。”察觉到你的目光后，亚纪子红着脸出声提醒。\n\n结账时你们才知道赶上了店里的返利活动。获得不少现金折扣券。")
    },
    ["601"] = {
      Name = "601",
      ID = 601,
      SkillId = 60601,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "601_LOC_OptionLockText", "可持有心札已达上限"),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "601_LOC_OptionText", "系上祈愿牌"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "601_LOC_OptionEffectText", "获得一件心札。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "601_LOC_OptionContinueText", "你们取下两枚空木牌，郑重写下各自的心愿……\n\n“喂！记得背过身去，不、不准偷看！”游希把木牌护在胸前，脸上可疑地红了一块。\n\n你们把木牌挂上了同一根枝条。微风中，它们很快缠在了一块儿。")
    },
    ["602"] = {
      Name = "602",
      ID = 602,
      SkillId = 60602,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "602_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "602_LOC_OptionText", "在樱花树下合影"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "602_LOC_OptionEffectText", "{{ServerParams1:SlotColorIcon}}心札栏位永久提高{{ServerParams[2]}}级。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "602_LOC_OptionContinueText", "游希拽着你来到樱花树下。\n\n糟糕——摁住快门的瞬间，一阵大风迎面吹来，你的头发全乱了。\n\n“哈，都快被风吹跑了还笑得这么开心，果然是个笨蛋！”游希走在前面，声音里有着掩饰不住的愉悦。\n\n花瓣纷飞不停，你的心情也越来越轻快。")
    },
    ["701"] = {
      Name = "701",
      ID = 701,
      SkillId = 60701,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "701_LOC_OptionLockText", "后备精力不足"),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "701_LOC_OptionText", "并肩夜泳，再探浅湾"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "701_LOC_OptionEffectText", "失去所有{{Icon:StaminaTemp}}，每失去一点{{Icon:StaminaTemp}}，使随机心札强化一次。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "701_LOC_OptionContinueText", "沿着熟悉的近岸泳区，你们对视一眼，随后扎了下去。\n\n夜里的海湾果然很特别。你在清凉的水中泡了一会儿，再上岸时，心里感到说不出的畅快。\n\n这时，普罗米“噗”地冒出水面，在月光下朝你挥了挥手：\n\n“领航员，看我采的海带——唔，只是水草吗。肩膀好酸……”")
    },
    ["702"] = {
      Name = "702",
      ID = 702,
      SkillId = 60702,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "702_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "702_LOC_OptionText", "围着篝火，分享晚餐"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "702_LOC_OptionEffectText", "{{Icon:DialLv}}随机提升{{ServerParams[1]}}~{{ServerParams[2]}}级。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "702_LOC_OptionContinueText", "你将白天捉到的小鱼小虾放上烤架。\n\n香气很快散了出来。普罗米蹲在篝火边，认真地分着食物：“领航员一串，我一串……”\n\n分到最后，她飞快地把多出来的半串塞进你的嘴里：“这半串是烤鱼费。”\n\n火光渐低，烘干的外套盖在你们身上。普罗米往你怀里蹭了蹭，很快打起了盹。")
    },
    ["801"] = {
      Name = "801",
      ID = 801,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "801_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "801_LOC_OptionText", "再歇片刻"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "801_LOC_OptionEffectText", "直接结束当前卡蕾多的心愿，获得{{ServerParams[1]}}{{Icon:Gold}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "801_LOC_OptionContinueText", "你看着普罗米近在咫尺的睡颜，困意渐渐袭来……\n\n晨光悄然爬上窗棂，你们默契地将未完成的后半程计划抛之脑后。\n\n收拾桌面时，几张被遗忘的纸币从桌角滑落——\n\n“下一站，早餐店。”")
    },
    ["802"] = {
      Name = "802",
      ID = 802,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "802_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "802_LOC_OptionText", "出发去下一站"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "802_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，下一次【邂逅】行程的目标开始时，直接获得{{ServerParams[1]}}的目标得分。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "802_LOC_OptionContinueText", "你坐在普罗米的后座，城市的灯影纷纷从你们身上掠过，直至烧烤的香气扑鼻而来——\n\n急刹的声音灌入耳中，天旋地转之后，普罗米回身冲你点点头：“吃饱饭，才有力气继续战斗。”\n\n……在继续这场夜游之前，先与她一起饱餐一顿吧！")
    },
    ["901"] = {
      Name = "901",
      ID = 901,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "901_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "901_LOC_OptionText", "去蓝釉陶坊"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "901_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "901_LOC_OptionContinueText", "陶轮转动，你和亚纪子小心扶住升高的泥坯。\n\n“前辈设计的杯子，算不上实用，但造型还蛮独特的呢。”亚纪子将做好的杯坯放上木架。\n\n店员递来两枚陶瓷挂坠作为赠礼，说上釉和烧制都要些时间，请你们过几天再来取。")
    },
    ["911"] = {
      Name = "911",
      ID = 911,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "911_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "911_LOC_OptionText", "去蓝釉陶坊"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "911_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "911_LOC_OptionContinueText", "店员一眼认出了你们，从里间捧出两个包好的陶杯。烧出来的釉色比那天更温润，杯底还留着两人一起压下的印记。")
    },
    ["921"] = {
      Name = "921",
      ID = 921,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "921_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "921_LOC_OptionText", "去蓝釉陶坊"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "921_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "921_LOC_OptionContinueText", "陶轮转动，你和亚纪子小心扶住升高的泥坯。\n\n“前辈设计的杯子，算不上实用，但造型还蛮独特的呢。”亚纪子将做好的杯坯放上木架。\n\n店员递来两枚陶瓷挂坠作为赠礼，说上釉和烧制都要些时间，请你们过几天再来取。")
    },
    ["902"] = {
      Name = "902",
      ID = 902,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "902_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "902_LOC_OptionText", "去草莓甜品店"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "902_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "902_LOC_OptionContinueText", "隔着玻璃柜，你们挑好口味，又选定了装盒的缎带和卡片。\n\n店员一一记下，转身从柜台里取出几块刚出炉的小点：“礼盒要明天才能到货。先尝尝这个吧。”")
    },
    ["912"] = {
      Name = "912",
      ID = 912,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "912_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "912_LOC_OptionText", "去草莓甜品店"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "912_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "912_LOC_OptionContinueText", "店员取出一只系着缎带的礼盒——卡片、口味，连摆放顺序都和那天商量的一样。\n\n亚纪子掀开盒盖，先找到自己最期待的一颗，推到你的面前：\"还好前辈记得。尝尝看吧？\"")
    },
    ["922"] = {
      Name = "922",
      ID = 922,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "922_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "922_LOC_OptionText", "去草莓甜品店"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "922_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "922_LOC_OptionContinueText", "隔着玻璃柜，你们挑好口味，又选定了装盒的缎带和卡片。\n\n店员一一记下，转身从柜台里取出几块刚出炉的小点：“礼盒要明天才能到货。先尝尝这个吧。”")
    },
    ["903"] = {
      Name = "903",
      ID = 903,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "903_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "903_LOC_OptionText", "去老相机照相馆"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "903_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "903_LOC_OptionContinueText", "老板接过手机，让你们从一路拍下的照片里挑出最喜欢的几张。\n\n冲洗、排版和装订都需要时间，成册以后才能来取。\n\n作为订单凭证，他先印了两张照片贴纸；亚纪子挑走其中一张，认真贴在了随身的小本子上。")
    },
    ["913"] = {
      Name = "913",
      ID = 913,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "913_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "913_LOC_OptionText", "去老相机照相馆"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "913_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "913_LOC_OptionContinueText", "老板从柜台下取出一本装订好的纪念册。封面是你们一起选的颜色，翻开第一页，正是那天争论了许久才留下的照片。")
    },
    ["923"] = {
      Name = "923",
      ID = 923,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "923_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "923_LOC_OptionText", "去老相机照相馆"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "923_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，获得{{Icon:DialLv}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "923_LOC_OptionContinueText", "老板接过手机，让你们从一路拍下的照片里挑出最喜欢的几张。\n\n冲洗、排版和装订都需要时间，成册以后才能来取。\n\n作为订单凭证，他先印了两张照片贴纸；亚纪子挑走其中一张，认真贴在了随身的小本子上。")
    },
    ["1001"] = {
      Name = "1001",
      ID = 1001,
      SkillId = 61001,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1001_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1001_LOC_OptionText", "保住自己的城堡"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1001_LOC_OptionEffectText", "{{Icon:DialLv}}临时提升{{ServerParams[1]}}级，每达成一次目标后，{{Icon:DialLv}}降低{{ServerParams[2]}}，至多触发{{ServerParams[3]}}次。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1001_LOC_OptionContinueText", "浪花袭来的瞬间，你与米思媞几乎同时扑上前，为自己的城堡筑起临时堤坝。\n\n溅起的水花打湿了彼此的袖口。潮水退去，两座城堡都还立着——\n\n她抹了把脸上的海水，笑着看向你：\"哈，看来我们扯平了？\"")
    },
    ["1002"] = {
      Name = "1002",
      ID = 1002,
      SkillId = 61002,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1002_LOC_OptionLockText", "当前生命力不足"),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1002_LOC_OptionText", "保住米思媞的城堡"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1002_LOC_OptionEffectText", "失去{{ServerParams[1]}}点{{Icon:Heart}}，{{Icon:DialLv}}提升{{ServerParams[2]}}级。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1002_LOC_OptionContinueText", "情急之下，你扑向米思媞的城堡，用身体挡住大半水花……\n\n等你回过头，自己的那座已经被浪推平了。\n\n\"哈哈……真是热心肠啊。\"米思媞一把拉过你的手，“堆了那么久，说丢就丢呀。”\n\n“来，和我一起重建吧？两个人的城堡，再大的浪也冲不散。”")
    },
    ["1101"] = {
      Name = "1101",
      ID = 1101,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1101_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1101_LOC_OptionText", "试试手气"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1101_LOC_OptionEffectText", "花费{{ServerParams[1]}}{{Icon:Gold}}，试试手气。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1101_LOC_OptionContinueText", "硬币划过卡面，银色涂层一点点剥开，你们同时屏住了呼吸……\n\n“中了！真的中了！”艾冻冻揉了揉眼睛，惊喜地喊道。\n\n店员取下奖品，手指向剩下的刮刮卡，询问你们是否继续。")
    },
    ["1112"] = {
      Name = "1112",
      ID = 1112,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1112_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1112_LOC_OptionText", "试吃新品"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1112_LOC_OptionEffectText", "{{Icon:DialLv}}提升{{ServerParams[1]}}级。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1112_LOC_OptionContinueText", "店员递来一碟时令新品。你把它推到艾冻冻面前。\n\n勺子快到嘴边时，艾冻冻忽然看了看你，又将勺子转了过来：“根据我的美食经验，东西要分着吃才更香！”\n\n一人一口，甜点很快见了底。奔波了一整天的精力果然恢复了！")
    },
    ["1122"] = {
      Name = "1122",
      ID = 1122,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1122_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1122_LOC_OptionText", "见好就收，带走奖品"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1122_LOC_OptionEffectText", "离开。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1122_LOC_OptionContinueText", "就到这里吧。你把剩下的硬币收回口袋。\n\n“哇——这么多的战利品！”艾冻冻一把抱住奖品，“哼哼，帅气的领航员加上聪明的本冻冻，这组合也太无敌了吧？”\n\n一路上，艾冻冻甩着礼品袋，巴不得全世界听见里面的响声。")
    },
    ["1201"] = {
      Name = "1201",
      ID = 1201,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1201_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1201_LOC_OptionText", "把贝壳凑到耳边听"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1201_LOC_OptionEffectText", "强化【{{ServerParams1:LoseItemName]}}】，下一行程开始时，生成{{ServerParams[1]}}个坏格。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1201_LOC_OptionContinueText", "你挑出一枚圆润的鹦鹉螺，放到{partner} 的耳边。\n\n嗡……壳里传来空灵的鸣响，像是退潮时遗留的一小截海声。\n\n就这样，你们交换着手中的海螺，将没说出口的话，一并递到了对方耳边。")
    },
    ["1202"] = {
      Name = "1202",
      ID = 1202,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1202_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1202_LOC_OptionText", "对着满月，许下约定"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1202_LOC_OptionEffectText", "直接完成当前卡蕾多的心愿，{{Icon:DialLv}}降低{{ServerParams[1]}}级。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1202_LOC_OptionContinueText", "你牵着{partner} 坐上了一块礁石。圆月悬在海上，四面是柔软起伏的波光。\n\n“下回月圆的时候，”你说，“我们还来这儿吧？”\n\n{partner}点了点头，把你的手握紧了些。\n\n没有拉钩，也没有誓言。可月亮这么圆，谁又舍得失约呢？")
    },
    ["1301"] = {
      Name = "1301",
      ID = 1301,
      SkillId = 61301,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1301_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1301_LOC_OptionText", "涂鸦时间到！"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1301_LOC_OptionEffectText", "重新随机心札栏位的颜色，获得{{ServerParams[1]}}{{Icon:Gold}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1301_LOC_OptionContinueText", "你们从墙角翻出几罐剩余颜料。\n游希举起刷子，一副大干一场的架势：“我来负责调色，领航员嘛……就勾线开始吧！”\n几笔下去，沉闷的墙面立刻被鲜艳时髦的涂鸦填满。\n店主循声赶来。正当你们准备开溜时，他却塞来一笔酬谢：\"可算有人给这面墙收尾了，简直是……艺术啊！\"")
    },
    ["1302"] = {
      Name = "1302",
      ID = 1302,
      SkillId = 61302,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1302_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1302_LOC_OptionText", "进行战术训练"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1302_LOC_OptionEffectText", "下两次【邂逅】行程开始时，失去{{Icon:Stamina}}，然后永久提升1点精力上限。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1302_LOC_OptionContinueText", "“咳，听好了，这片巷道地形复杂，我觉得……非常适合开展追击训练！”\n\n游希托着下巴，把规则讲得头头是道：一人潜伏，一人搜索，找到就交换身份。\n\n可不到半分钟，你就识破了……这明明就是披着战术外衣的捉迷藏吧？！\n\n尽管如此，你们还是追着彼此跑遍了大半个街区，最终一起瘫在涂鸦墙边喘气。\n\n直到最后，游希仍坚称这是一场严肃训练——如果她能忍住不笑的话。")
    },
    ["1401"] = {
      Name = "1401",
      ID = 1401,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1401_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1401_LOC_OptionText", "选择奢华套餐【蓝境之约】"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1401_LOC_OptionEffectText", "所有心札栏位降低至初始等级，将【{{ServerParams1:LoseItemName]}}】强化为【{{ServerParams2:LoseItemName]}}】。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1401_LOC_OptionContinueText", "正餐结束后，主厨亲自推着餐车来到桌前，为你们呈上一道菜单之外的隐藏甜品。\n\n这道甜品，正是“蓝境之约”名字的由来：深蓝色的糖壳罩着整只瓷盘，像一小片凝固的海。\n\n你和娜娜一起敲开糖壳。糖霜碎落，露出一只透明的盒子。\n\n\"奇怪，最近的惊喜，好像都和你有关。\"娜娜笑着说，“那……这位领航员，会期待里面装着什么呢？”")
    },
    ["1402"] = {
      Name = "1402",
      ID = 1402,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1402_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1402_LOC_OptionText", "选择演出套餐【逐光洄游】"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1402_LOC_OptionEffectText", "获得1件纪念品。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1402_LOC_OptionContinueText", "灯光暗下，鱼群涌来。你出神地望着观景窗前的演出……\n\n“这是为两位留下的一点心意，请收好。”临近尾声，服务生送来演出期间为你们拍下的拍立得。\n\n你翻看照片，发现其中许多张里，娜娜的视线都落在你身上。\n\n“啊，难得走神，竟然也被抓包了。”娜娜笑着摊了摊手，“也许是因为，身边有更想欣赏的景色哦？”")
    },
    ["1501"] = {
      Name = "1501",
      ID = 1501,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1501_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1501_LOC_OptionText", "试着触碰近处的水母"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1501_LOC_OptionEffectText", "立即进入一次不计入路线进程的额外特殊【邂逅】行程挑战。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1501_LOC_OptionContinueText", "几只水母缓缓降到眼前。你的指尖碰上伞缘的刹那，一股凉意爬上手腕——\n\n眼前的景象渐渐模糊，你和{partner}仿佛跌入另一个世界：陌生的水域在脚下铺展，水母群则在前方聚成一条路，领着你们去往未知的空间。\n\n再次眨眼时，你们仍站在池边，像是什么都没发生过。")
    },
    ["1502"] = {
      Name = "1502",
      ID = 1502,
      SkillId = 0,
      LOC_OptionLockText = FLocText("WheelWalkEventOptionCfgClient", "1502_LOC_OptionLockText", ""),
      IsLoop = false,
      LOC_OptionText = FLocText("WheelWalkEventOptionCfgClient", "1502_LOC_OptionText", "驻足池边，静静欣赏"),
      LOC_OptionEffectText = FLocText("WheelWalkEventOptionCfgClient", "1502_LOC_OptionEffectText", "获得{{ServerParams[1]}}{{Icon:Gold}}。"),
      LOC_OptionContinueText = FLocText("WheelWalkEventOptionCfgClient", "1502_LOC_OptionContinueText", "你们停在池边，没有再靠近。\n\n适应这里的光线后，水母的升降渐渐显出节奏，像整片水域正在呼吸。\n\n又一群水母游开时，浅水处露出几枚金色钱币。上面的字已经斑驳不清，只剩细小的光泽闪烁。\n\n{partner}捡起几枚，放进你的掌心：“说不定，是水母给我们的祝福呢？”")
    }
  }
}
