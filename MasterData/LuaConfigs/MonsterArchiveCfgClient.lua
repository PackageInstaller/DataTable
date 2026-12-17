local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 9,
  is_array = true,
  rows = {
    {
      Name = "1",
      ID = 1,
      MonsterIdList = {
        101001,
        101002,
        101003
      },
      TabID = 1,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "1_LOC_PicName", "天桥"),
      FieldName = "AllField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "1_LOC_PicIntro", "横跨城市的立交桥，不知从何时开始出现在城市中。莫非特米纳尔的市民曾经历过一场离奇的群体失忆吗？"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene07.T_Illustration_Img_Scene07")
    },
    {
      Name = "2",
      ID = 2,
      MonsterIdList = {
        101004,
        102001,
        103002
      },
      TabID = 1,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "2_LOC_PicName", "便利商店广告牌"),
      FieldName = "AllField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "2_LOC_PicIntro", "CONVENIENCE STORE将24小时为您开放！便利商店，将为您提供最大程度的便利！欢迎您前来购买商品！"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene08.T_Illustration_Img_Scene08")
    },
    {
      Name = "3",
      ID = 3,
      MonsterIdList = {
        121001,
        121002,
        121004,
        121003
      },
      TabID = 2,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "3_LOC_PicName", "教学楼空地"),
      FieldName = "SchoolField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "3_LOC_PicIntro", "特米纳尔大学的体育馆，某种意义上算是梦开始的地方……吗？总之算是解决了，但为了学生们着想，还是多来看看吧。"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene04.T_Illustration_Img_Scene04")
    },
    {
      Name = "4",
      ID = 4,
      MonsterIdList = {
        121006,
        123099,
        122002,
        123001
      },
      TabID = 2,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "4_LOC_PicName", "教学楼走廊"),
      FieldName = "SchoolField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "4_LOC_PicIntro", "静悄悄的操场，夏日试胆大会的圣地。只是不知道，试胆大会上到处恶作剧的，是调皮的学生，还是癔兽呢。"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene05.T_Illustration_Img_Scene05")
    },
    {
      Name = "5",
      ID = 5,
      MonsterIdList = {
        131001,
        131005,
        131006
      },
      TabID = 3,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "5_LOC_PicName", "神秘录像带"),
      FieldName = "StreetField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "5_LOC_PicIntro", "神秘录像带放出断断续续的声音，似乎是某场真人秀节目的切片。主持人的声音充满了兴奋和诱惑，这对你来说，会是一个夺得一切的机会吗？"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene01.T_Illustration_Img_Scene01")
    },
    {
      Name = "6",
      ID = 6,
      MonsterIdList = {
        131002,
        131003,
        131004
      },
      TabID = 3,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "6_LOC_PicName", "流星剧场外隧道"),
      FieldName = "StreetField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "6_LOC_PicIntro", "夜晚的流星街笼罩在令人目眩的诡异光芒中。在闪烁的荧光棒和动感音阶的映衬下，天上的星星也失去了光泽。"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene02.T_Illustration_Img_Scene02")
    },
    {
      Name = "7",
      ID = 7,
      MonsterIdList = {
        132001,
        133012,
        133001
      },
      TabID = 3,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "7_LOC_PicName", "莫利哀真人秀舞台"),
      FieldName = "StreetField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "7_LOC_PicIntro", "「只要是人，就会有希望人生重来的念头！只要获得比赛的前三名，就能成为闪耀的新秀！——就能把“狂癔者”这个标签，狠狠踩在脚下！」——是这样吗？"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene03.T_Illustration_Img_Scene03")
    },
    {
      Name = "8",
      ID = 8,
      MonsterIdList = {
        111002,
        111003,
        111004,
        111005,
        111006
      },
      TabID = 4,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "8_LOC_PicName", "标本室"),
      FieldName = "MuseumField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "8_LOC_PicIntro", "水生动物们被封存进不流动的水，被场域力量切割成规则的方块，看起来好像蓝色的标本一般。但危险总潜藏在安静的表象背后……"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene12.T_Illustration_Img_Scene12")
    },
    {
      Name = "9",
      ID = 9,
      MonsterIdList = {
        112001,
        112002,
        113013,
        113002,
        113003
      },
      TabID = 4,
      LOC_PicName = FLocText("MonsterArchiveCfgClient", "9_LOC_PicName", "水下长廊"),
      FieldName = "MuseumField",
      LOC_PicIntro = FLocText("MonsterArchiveCfgClient", "9_LOC_PicIntro", "情侣们最爱光顾的水族馆，以超大面积壮观的水箱闻名。只是，似乎没有人注意到水箱角落的鱼形癔兽。"),
      Picture = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Enemy/Illustration/T_Illustration_Img_Scene10.T_Illustration_Img_Scene10")
    }
  }
}
