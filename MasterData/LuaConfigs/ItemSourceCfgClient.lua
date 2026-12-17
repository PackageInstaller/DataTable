local FLocText = UE.FLocText
return {
  count = 126,
  rows = {
    ["10000"] = {
      Name = "10000",
      ID = 10000,
      LOC_Name = FLocText("ItemSourceCfgClient", "10000_LOC_Name", "合成获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{ 
WorkType = 0, 
}]]
    },
    ["10001"] = {
      Name = "10001",
      ID = 10001,
      LOC_Name = FLocText("ItemSourceCfgClient", "10001_LOC_Name", "置换获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{ 
WorkType = 0, 
}]]
    },
    ["20001"] = {
      Name = "20001",
      ID = 20001,
      LOC_Name = FLocText("ItemSourceCfgClient", "20001_LOC_Name", "分解A级徽记获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{

WorkType = 1,

BreakDownPageID=3,

CloseSelf = true, 

}]]
    },
    ["20002"] = {
      Name = "20002",
      ID = 20002,
      LOC_Name = FLocText("ItemSourceCfgClient", "20002_LOC_Name", "分解S级徽记获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{

WorkType = 1,

BreakDownPageID=3,

CloseSelf = true, 

}]]
    },
    ["20003"] = {
      Name = "20003",
      ID = 20003,
      LOC_Name = FLocText("ItemSourceCfgClient", "20003_LOC_Name", "分解徽记获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{

WorkType = 1,

BreakDownPageID=3,

CloseSelf = true, 

}]]
    },
    ["20004"] = {
      Name = "20004",
      ID = 20004,
      LOC_Name = FLocText("ItemSourceCfgClient", "20004_LOC_Name", "分解B级或以上品质引擎获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{

WorkType = 1,
BreakDownPageID = 0,
CloseSelf = true,

}]]
    },
    ["20005"] = {
      Name = "20005",
      ID = 20005,
      LOC_Name = FLocText("ItemSourceCfgClient", "20005_LOC_Name", "分解癔兽核心获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{

WorkType = 1,
BreakDownPageID = 0,
CloseSelf = true,

}]]
    },
    ["50000"] = {
      Name = "50000",
      ID = 50000,
      LOC_Name = FLocText("ItemSourceCfgClient", "50000_LOC_Name", "场域探索获得"),
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{

ChapterType = 9,

}]]
    },
    ["50001"] = {
      Name = "50001",
      ID = 50001,
      LOC_Name = FLocText("ItemSourceCfgClient", "50001_LOC_Name", "文泽区探索获得"),
      JumpKey = "ToAreaMap",
      JumpParamString = [[
{

MajorAreaID = 101

}]]
    },
    ["50002"] = {
      Name = "50002",
      ID = 50002,
      LOC_Name = FLocText("ItemSourceCfgClient", "50002_LOC_Name", "海川区探索获得"),
      JumpKey = "ToAreaMap",
      JumpParamString = [[
{

MajorAreaID = 102

}]]
    },
    ["50003"] = {
      Name = "50003",
      ID = 50003,
      LOC_Name = FLocText("ItemSourceCfgClient", "50003_LOC_Name", "多摩区探索获得"),
      JumpKey = "ToAreaMap",
      JumpParamString = [[
{

MajorAreaID = 103

}]]
    },
    ["50004"] = {
      Name = "50004",
      ID = 50004,
      LOC_Name = FLocText("ItemSourceCfgClient", "50004_LOC_Name", "场域探索获得"),
      JumpKey = "ToAreaMap",
      JumpParamString = [[
{

bFindNavigatorExpEvent=true

}]]
    },
    ["50005"] = {
      Name = "50005",
      ID = 50005,
      LOC_Name = FLocText("ItemSourceCfgClient", "50005_LOC_Name", "故事获得"),
      JumpKey = "ToMainStory",
      JumpParamString = ""
    },
    ["60000"] = {
      Name = "60000",
      ID = 60000,
      LOC_Name = FLocText("ItemSourceCfgClient", "60000_LOC_Name", "资源搜集系列关卡获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 1,

}]]
    },
    ["60001"] = {
      Name = "60001",
      ID = 60001,
      LOC_Name = FLocText("ItemSourceCfgClient", "60001_LOC_Name", "资源搜集-异象寻查获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{

ChapterType = 9,

CombatTrainingID = 1,

DungeonsID = 101

}]]
    },
    ["60002"] = {
      Name = "60002",
      ID = 60002,
      LOC_Name = FLocText("ItemSourceCfgClient", "60002_LOC_Name", "资源搜集-深度解析获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 1,

DungeonsID = 102

}]]
    },
    ["60003"] = {
      Name = "60003",
      ID = 60003,
      LOC_Name = FLocText("ItemSourceCfgClient", "60003_LOC_Name", "资源搜集-幻境构象获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 1,

DungeonsID = 103

}]]
    },
    ["60004"] = {
      Name = "60004",
      ID = 60004,
      LOC_Name = FLocText("ItemSourceCfgClient", "60004_LOC_Name", "资源搜集-巡游勘测获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 1,

DungeonsID = 104

}]]
    },
    ["69999"] = {
      Name = "69999",
      ID = 69999,
      LOC_Name = FLocText("ItemSourceCfgClient", "69999_LOC_Name", "作战特训系列关卡获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 1,

}]]
    },
    ["70000"] = {
      Name = "70000",
      ID = 70000,
      LOC_Name = FLocText("ItemSourceCfgClient", "70000_LOC_Name", "战术演练系列关卡获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

}]]
    },
    ["70001"] = {
      Name = "70001",
      ID = 70001,
      LOC_Name = FLocText("ItemSourceCfgClient", "70001_LOC_Name", "战术演练-机动作战获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

DungeonsID = 201

}]]
    },
    ["70002"] = {
      Name = "70002",
      ID = 70002,
      LOC_Name = FLocText("ItemSourceCfgClient", "70002_LOC_Name", "战术演练-渗透作战获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

DungeonsID = 202

}]]
    },
    ["70003"] = {
      Name = "70003",
      ID = 70003,
      LOC_Name = FLocText("ItemSourceCfgClient", "70003_LOC_Name", "战术演练-迅捷作战获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

DungeonsID = 203

}]]
    },
    ["70004"] = {
      Name = "70004",
      ID = 70004,
      LOC_Name = FLocText("ItemSourceCfgClient", "70004_LOC_Name", "战术演练-伏击作战获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

DungeonsID = 204

}]]
    },
    ["70005"] = {
      Name = "70005",
      ID = 70005,
      LOC_Name = FLocText("ItemSourceCfgClient", "70005_LOC_Name", "战术演练-遭遇作战获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

DungeonsID = 205

}]]
    },
    ["70006"] = {
      Name = "70006",
      ID = 70006,
      LOC_Name = FLocText("ItemSourceCfgClient", "70006_LOC_Name", "战术演练-歼灭作战获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 2,

DungeonsID = 206

}]]
    },
    ["80000"] = {
      Name = "80000",
      ID = 80000,
      LOC_Name = FLocText("ItemSourceCfgClient", "80000_LOC_Name", "癔兽核心系列关卡获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 3,

}]]
    },
    ["80001"] = {
      Name = "80001",
      ID = 80001,
      LOC_Name = FLocText("ItemSourceCfgClient", "80001_LOC_Name", "癔兽核心-窥见之眼获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 3,

DungeonsID = 301

}]]
    },
    ["80002"] = {
      Name = "80002",
      ID = 80002,
      LOC_Name = FLocText("ItemSourceCfgClient", "80002_LOC_Name", "癔兽核心-流星之乐获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 3,

DungeonsID = 302

}]]
    },
    ["80003"] = {
      Name = "80003",
      ID = 80003,
      LOC_Name = FLocText("ItemSourceCfgClient", "80003_LOC_Name", "癔兽核心-迷失之路获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 3,

DungeonsID = 303

}]]
    },
    ["80004"] = {
      Name = "80004",
      ID = 80004,
      LOC_Name = FLocText("ItemSourceCfgClient", "80004_LOC_Name", "癔兽核心-透骨之刺获得"),
      JumpKey = "ToCombatTraining",
      JumpParamString = [[
{
ChapterType = 9,
CombatTrainingID = 3,

DungeonsID = 304

}]]
    },
    ["90000"] = {
      Name = "90000",
      ID = 90000,
      LOC_Name = FLocText("ItemSourceCfgClient", "90000_LOC_Name", "大都会巡查系列玩法获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true

}]]
    },
    ["90001"] = {
      Name = "90001",
      ID = 90001,
      LOC_Name = FLocText("ItemSourceCfgClient", "90001_LOC_Name", "大都会巡查-特米纳尔学区·I获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 1,
Difficulty = 1
}
}]]
    },
    ["90002"] = {
      Name = "90002",
      ID = 90002,
      LOC_Name = FLocText("ItemSourceCfgClient", "90002_LOC_Name", "大都会巡查-特米纳尔学区·II获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 1,
Difficulty = 2
}
}]]
    },
    ["90003"] = {
      Name = "90003",
      ID = 90003,
      LOC_Name = FLocText("ItemSourceCfgClient", "90003_LOC_Name", "大都会巡查-特米纳尔学区·III获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 1,
Difficulty = 3
}
}]]
    },
    ["90004"] = {
      Name = "90004",
      ID = 90004,
      LOC_Name = FLocText("ItemSourceCfgClient", "90004_LOC_Name", "大都会巡查-流星街·I获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 2,
Difficulty = 1
}
}]]
    },
    ["90005"] = {
      Name = "90005",
      ID = 90005,
      LOC_Name = FLocText("ItemSourceCfgClient", "90005_LOC_Name", "大都会巡查-流星街·II获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 2,
Difficulty = 2
}
}]]
    },
    ["90006"] = {
      Name = "90006",
      ID = 90006,
      LOC_Name = FLocText("ItemSourceCfgClient", "90006_LOC_Name", "大都会巡查-流星街·III获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 2,
Difficulty = 3
}
}]]
    },
    ["90007"] = {
      Name = "90007",
      ID = 90007,
      LOC_Name = FLocText("ItemSourceCfgClient", "90007_LOC_Name", "大都会巡查-白海滩·I获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 3,
Difficulty = 1
}
}]]
    },
    ["90008"] = {
      Name = "90008",
      ID = 90008,
      LOC_Name = FLocText("ItemSourceCfgClient", "90008_LOC_Name", "大都会巡查-白海滩·II获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 3,
Difficulty = 2
}
}]]
    },
    ["90009"] = {
      Name = "90009",
      ID = 90009,
      LOC_Name = FLocText("ItemSourceCfgClient", "90009_LOC_Name", "大都会巡查-白海滩·III获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
RoguePrepareData = {
ThemeId = 3,
Difficulty = 3
}
}]]
    },
    ["90010"] = {
      Name = "90010",
      ID = 90010,
      LOC_Name = FLocText("ItemSourceCfgClient", "90010_LOC_Name", "区域巡查系列关卡获得"),
      JumpKey = "ToAreaMap",
      JumpParamString = [[
{

MiniRogue = true

}]]
    },
    ["90100"] = {
      Name = "90100",
      ID = 90100,
      LOC_Name = FLocText("ItemSourceCfgClient", "90100_LOC_Name", "大都会巡查等级奖励获得"),
      JumpKey = "ToAreaRogue",
      JumpParamString = [[
{

ChapterType = 9,
bAutoEnterRogue = true,
bAutoOpenRoguePatrol = true

}]]
    },
    ["100000"] = {
      Name = "100000",
      ID = 100000,
      LOC_Name = FLocText("ItemSourceCfgClient", "100000_LOC_Name", "灭虫计划系列玩法获得"),
      JumpKey = "ToBossRush",
      JumpParamString = ""
    },
    ["100001"] = {
      Name = "100001",
      ID = 100001,
      LOC_Name = FLocText("ItemSourceCfgClient", "100001_LOC_Name", "灭虫计划排名奖励获得"),
      JumpKey = "ToBossRush",
      JumpParamString = [[
{
bShowRank = true,
}]]
    },
    ["101001"] = {
      Name = "101001",
      ID = 101001,
      LOC_Name = FLocText("ItemSourceCfgClient", "101001_LOC_Name", "显影行动获得"),
      JumpKey = "ToDailyChallenge",
      JumpParamString = ""
    },
    ["109996"] = {
      Name = "109996",
      ID = 109996,
      LOC_Name = FLocText("ItemSourceCfgClient", "109996_LOC_Name", "「一隅万花」限时获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["109997"] = {
      Name = "109997",
      ID = 109997,
      LOC_Name = FLocText("ItemSourceCfgClient", "109997_LOC_Name", "「世界课题」限时获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["109998"] = {
      Name = "109998",
      ID = 109998,
      LOC_Name = FLocText("ItemSourceCfgClient", "109998_LOC_Name", "「一隅万花」获得"),
      JumpKey = "ToBattlePass",
      JumpParamString = ""
    },
    ["109999"] = {
      Name = "109999",
      ID = 109999,
      LOC_Name = FLocText("ItemSourceCfgClient", "109999_LOC_Name", "「世界课题」获得"),
      JumpKey = "ToBattlePass",
      JumpParamString = "{BattlePassType = 1}"
    },
    ["109995"] = {
      Name = "109995",
      ID = 109995,
      LOC_Name = FLocText("ItemSourceCfgClient", "109995_LOC_Name", "「世界课题-结题手稿」获得"),
      JumpKey = "ToBattlePass",
      JumpParamString = "{BattlePassType = 1}"
    },
    ["109994"] = {
      Name = "109994",
      ID = 109994,
      LOC_Name = FLocText("ItemSourceCfgClient", "109994_LOC_Name", "「世界课题-特约手稿」获得"),
      JumpKey = "ToBattlePass",
      JumpParamString = "{bOpenUnlockPay = true}"
    },
    ["110000"] = {
      Name = "110000",
      ID = 110000,
      LOC_Name = FLocText("ItemSourceCfgClient", "110000_LOC_Name", "乐队巡演活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 2,

}]]
    },
    ["110001"] = {
      Name = "110001",
      ID = 110001,
      LOC_Name = FLocText("ItemSourceCfgClient", "110001_LOC_Name", "日常任务获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 999,

}]]
    },
    ["110002"] = {
      Name = "110002",
      ID = 110002,
      LOC_Name = FLocText("ItemSourceCfgClient", "110002_LOC_Name", "日常签到获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["110003"] = {
      Name = "110003",
      ID = 110003,
      LOC_Name = FLocText("ItemSourceCfgClient", "110003_LOC_Name", "领航执照获得"),
      JumpKey = "ToPilotCertificateLobby",
      JumpParamString = ""
    },
    ["110004"] = {
      Name = "110004",
      ID = 110004,
      LOC_Name = FLocText("ItemSourceCfgClient", "110004_LOC_Name", "地火在地下运行获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 5,

}]]
    },
    ["110005"] = {
      Name = "110005",
      ID = 110005,
      LOC_Name = FLocText("ItemSourceCfgClient", "110005_LOC_Name", "卡蕾多假期活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 7,

}]]
    },
    ["110006"] = {
      Name = "110006",
      ID = 110006,
      LOC_Name = FLocText("ItemSourceCfgClient", "110006_LOC_Name", "爆破嘉年华活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 8,

}]]
    },
    ["110007"] = {
      Name = "110007",
      ID = 110007,
      LOC_Name = FLocText("ItemSourceCfgClient", "110007_LOC_Name", "活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 2,

}]]
    },
    ["110008"] = {
      Name = "110008",
      ID = 110008,
      LOC_Name = FLocText("ItemSourceCfgClient", "110008_LOC_Name", "充值返利活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 12,

}]]
    },
    ["110009"] = {
      Name = "110009",
      ID = 110009,
      LOC_Name = FLocText("ItemSourceCfgClient", "110009_LOC_Name", "驶入特米纳尔活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 4,

}]]
    },
    ["110010"] = {
      Name = "110010",
      ID = 110010,
      LOC_Name = FLocText("ItemSourceCfgClient", "110010_LOC_Name", "心动告白活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 24,

}]]
    },
    ["110011"] = {
      Name = "110011",
      ID = 110011,
      LOC_Name = FLocText("ItemSourceCfgClient", "110011_LOC_Name", "领航初启动活动获得"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 13,

}]]
    },
    ["110101"] = {
      Name = "110101",
      ID = 110101,
      LOC_Name = FLocText("ItemSourceCfgClient", "110101_LOC_Name", "巡游活动相关玩法获得"),
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultTabIndex = 1,
}]]
    },
    ["110102"] = {
      Name = "110102",
      ID = 110102,
      LOC_Name = FLocText("ItemSourceCfgClient", "110102_LOC_Name", "巡游场域关卡获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["110103"] = {
      Name = "110103",
      ID = 110103,
      LOC_Name = FLocText("ItemSourceCfgClient", "110103_LOC_Name", "解锁巡游活动后每日发放2个"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["110104"] = {
      Name = "110104",
      ID = 110104,
      LOC_Name = FLocText("ItemSourceCfgClient", "110104_LOC_Name", "都市漫步玩法获得"),
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultTabIndex = 3,
}]]
    },
    ["110105"] = {
      Name = "110105",
      ID = 110105,
      LOC_Name = FLocText("ItemSourceCfgClient", "110105_LOC_Name", "巡游活动排行奖励"),
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultSubpage = "Ranking",
DefaultSubpageParams = {},
}
]]
    },
    ["110106"] = {
      Name = "110106",
      ID = 110106,
      LOC_Name = FLocText("ItemSourceCfgClient", "110106_LOC_Name", "巡游礼物限时获取"),
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultSubpage = "Shop",
DefaultSubpageParams = {},
}]]
    },
    ["110107"] = {
      Name = "110107",
      ID = 110107,
      LOC_Name = FLocText("ItemSourceCfgClient", "110107_LOC_Name", "巡游场域限时获取"),
      JumpKey = "ToMonthlyActivityArea",
      JumpParamString = ""
    },
    ["119999"] = {
      Name = "119999",
      ID = 119999,
      LOC_Name = FLocText("ItemSourceCfgClient", "119999_LOC_Name", "限时活动获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["120000"] = {
      Name = "120000",
      ID = 120000,
      LOC_Name = FLocText("ItemSourceCfgClient", "120000_LOC_Name", "「珍藏」商店购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 905,

}]]
    },
    ["120001"] = {
      Name = "120001",
      ID = 120001,
      LOC_Name = FLocText("ItemSourceCfgClient", "120001_LOC_Name", "「荒市流转」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 11,

}]]
    },
    ["120002"] = {
      Name = "120002",
      ID = 120002,
      LOC_Name = FLocText("ItemSourceCfgClient", "120002_LOC_Name", "「巡查补给」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 10,

}]]
    },
    ["120003"] = {
      Name = "120003",
      ID = 120003,
      LOC_Name = FLocText("ItemSourceCfgClient", "120003_LOC_Name", "「结晶铸形」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 11,

}]]
    },
    ["120004"] = {
      Name = "120004",
      ID = 120004,
      LOC_Name = FLocText("ItemSourceCfgClient", "120004_LOC_Name", "「新装橱窗」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 904,

}]]
    },
    ["120005"] = {
      Name = "120005",
      ID = 120005,
      LOC_Name = FLocText("ItemSourceCfgClient", "120005_LOC_Name", "「余料交易」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 12,

}]]
    },
    ["120006"] = {
      Name = "120006",
      ID = 120006,
      LOC_Name = FLocText("ItemSourceCfgClient", "120006_LOC_Name", "「卡蕾多之泪」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 900,

}]]
    },
    ["120007"] = {
      Name = "120007",
      ID = 120007,
      LOC_Name = FLocText("ItemSourceCfgClient", "120007_LOC_Name", "「特惠礼包」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 903,

}]]
    },
    ["120008"] = {
      Name = "120008",
      ID = 120008,
      LOC_Name = FLocText("ItemSourceCfgClient", "120008_LOC_Name", "「特惠礼包」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 903,
    TargetItemId = 1090304,
}]]
    },
    ["120009"] = {
      Name = "120009",
      ID = 120009,
      LOC_Name = FLocText("ItemSourceCfgClient", "120009_LOC_Name", "「特惠礼包」购买获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 903,
    TargetItemId = 1090310,
}]]
    },
    ["120010"] = {
      Name = "120010",
      ID = 120010,
      LOC_Name = FLocText("ItemSourceCfgClient", "120010_LOC_Name", "商店限时出售"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["120011"] = {
      Name = "120011",
      ID = 120011,
      LOC_Name = FLocText("ItemSourceCfgClient", "120011_LOC_Name", "购买礼物袋可获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 10,
    TargetItemId = 1091801,
}]]
    },
    ["120012"] = {
      Name = "120012",
      ID = 120012,
      LOC_Name = FLocText("ItemSourceCfgClient", "120012_LOC_Name", "购买言纹收集箱可获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 11,
    TargetItemId = 1090302,
}]]
    },
    ["120013"] = {
      Name = "120013",
      ID = 120013,
      LOC_Name = FLocText("ItemSourceCfgClient", "120013_LOC_Name", "购买蛤蜊币储存箱可获得"),
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 10,
    TargetItemId = 1080032,
}]]
    },
    ["130000"] = {
      Name = "130000",
      ID = 130000,
      LOC_Name = FLocText("ItemSourceCfgClient", "130000_LOC_Name", "机车集结获得"),
      JumpKey = "ToGacha",
      JumpParamString = [[
{
    GachaType = 3,

}]]
    },
    ["130001"] = {
      Name = "130001",
      ID = 130001,
      LOC_Name = FLocText("ItemSourceCfgClient", "130001_LOC_Name", "分解对应机车获得"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{

WorkType = 1,
BreakDownPageID = 1,
CloseSelf = true,

}]]
    },
    ["130002"] = {
      Name = "130002",
      ID = 130002,
      LOC_Name = FLocText("ItemSourceCfgClient", "130002_LOC_Name", "角色集结获得"),
      JumpKey = "ToGacha",
      JumpParamString = [[
{
    GachaType = 1,

}]]
    },
    ["140001"] = {
      Name = "140001",
      ID = 140001,
      LOC_Name = FLocText("ItemSourceCfgClient", "140001_LOC_Name", "羁绊相关玩法获得"),
      JumpKey = "ToCharaFav",
      JumpParamString = ""
    },
    ["140002"] = {
      Name = "140002",
      ID = 140002,
      LOC_Name = FLocText("ItemSourceCfgClient", "140002_LOC_Name", "约会获得"),
      JumpKey = "ToCharaFav",
      JumpParamString = ""
    },
    ["140003"] = {
      Name = "140003",
      ID = 140003,
      LOC_Name = FLocText("ItemSourceCfgClient", "140003_LOC_Name", "羁绊等级奖励获得"),
      JumpKey = "ToCharaFav",
      JumpParamString = "{CurrentCharaFavPage = 6}"
    },
    ["140010"] = {
      Name = "140010",
      ID = 140010,
      LOC_Name = FLocText("ItemSourceCfgClient", "140010_LOC_Name", "告白图鉴获得"),
      JumpKey = "ToConfessionCodex",
      JumpParamString = ""
    },
    ["150101"] = {
      Name = "150101",
      ID = 150101,
      LOC_Name = FLocText("ItemSourceCfgClient", "150101_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=101,
SceneType=3
}]]
    },
    ["150102"] = {
      Name = "150102",
      ID = 150102,
      LOC_Name = FLocText("ItemSourceCfgClient", "150102_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=102,
SceneType=3
}]]
    },
    ["150103"] = {
      Name = "150103",
      ID = 150103,
      LOC_Name = FLocText("ItemSourceCfgClient", "150103_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=103,
SceneType=3
}]]
    },
    ["150104"] = {
      Name = "150104",
      ID = 150104,
      LOC_Name = FLocText("ItemSourceCfgClient", "150104_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=104,
SceneType=3
}]]
    },
    ["150105"] = {
      Name = "150105",
      ID = 150105,
      LOC_Name = FLocText("ItemSourceCfgClient", "150105_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=105,
SceneType=3
}]]
    },
    ["150106"] = {
      Name = "150106",
      ID = 150106,
      LOC_Name = FLocText("ItemSourceCfgClient", "150106_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=106,
SceneType=3
}]]
    },
    ["150107"] = {
      Name = "150107",
      ID = 150107,
      LOC_Name = FLocText("ItemSourceCfgClient", "150107_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=107,
SceneType=3
}]]
    },
    ["150108"] = {
      Name = "150108",
      ID = 150108,
      LOC_Name = FLocText("ItemSourceCfgClient", "150108_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=108,
SceneType=3
}]]
    },
    ["150109"] = {
      Name = "150109",
      ID = 150109,
      LOC_Name = FLocText("ItemSourceCfgClient", "150109_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=109,
SceneType=3
}]]
    },
    ["150110"] = {
      Name = "150110",
      ID = 150110,
      LOC_Name = FLocText("ItemSourceCfgClient", "150110_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=110,
SceneType=3
}]]
    },
    ["150111"] = {
      Name = "150111",
      ID = 150111,
      LOC_Name = FLocText("ItemSourceCfgClient", "150111_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=111,
SceneType=3
}]]
    },
    ["150112"] = {
      Name = "150112",
      ID = 150112,
      LOC_Name = FLocText("ItemSourceCfgClient", "150112_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=112,
SceneType=3
}]]
    },
    ["150115"] = {
      Name = "150115",
      ID = 150115,
      LOC_Name = FLocText("ItemSourceCfgClient", "150115_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=115,
SceneType=3
}]]
    },
    ["150116"] = {
      Name = "150116",
      ID = 150116,
      LOC_Name = FLocText("ItemSourceCfgClient", "150116_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=116,
SceneType=3
}]]
    },
    ["150117"] = {
      Name = "150117",
      ID = 150117,
      LOC_Name = FLocText("ItemSourceCfgClient", "150117_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=117,
SceneType=3
}]]
    },
    ["150119"] = {
      Name = "150119",
      ID = 150119,
      LOC_Name = FLocText("ItemSourceCfgClient", "150119_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=119,
SceneType=3
}]]
    },
    ["150120"] = {
      Name = "150120",
      ID = 150120,
      LOC_Name = FLocText("ItemSourceCfgClient", "150120_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=120,
SceneType=3
}]]
    },
    ["150121"] = {
      Name = "150121",
      ID = 150121,
      LOC_Name = FLocText("ItemSourceCfgClient", "150121_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=121,
SceneType=3
}]]
    },
    ["150122"] = {
      Name = "150122",
      ID = 150122,
      LOC_Name = FLocText("ItemSourceCfgClient", "150122_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=122,
SceneType=3
}]]
    },
    ["150123"] = {
      Name = "150123",
      ID = 150123,
      LOC_Name = FLocText("ItemSourceCfgClient", "150123_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=123,
SceneType=3
}]]
    },
    ["150124"] = {
      Name = "150124",
      ID = 150124,
      LOC_Name = FLocText("ItemSourceCfgClient", "150124_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=124,
SceneType=3
}]]
    },
    ["150125"] = {
      Name = "150125",
      ID = 150125,
      LOC_Name = FLocText("ItemSourceCfgClient", "150125_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=125,
SceneType=3
}]]
    },
    ["150126"] = {
      Name = "150126",
      ID = 150126,
      LOC_Name = FLocText("ItemSourceCfgClient", "150126_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=126,
SceneType=3
}]]
    },
    ["150127"] = {
      Name = "150127",
      ID = 150127,
      LOC_Name = FLocText("ItemSourceCfgClient", "150127_LOC_Name", ""),
      JumpKey = "ToLobby",
      JumpParamString = [[
{
Deep=2,
CharaId=127,
SceneType=3
}]]
    },
    ["160001"] = {
      Name = "160001",
      ID = 160001,
      LOC_Name = FLocText("ItemSourceCfgClient", "160001_LOC_Name", "故事关卡获得"),
      JumpKey = "ToMainStory",
      JumpParamString = ""
    },
    ["160002"] = {
      Name = "160002",
      ID = 160002,
      LOC_Name = FLocText("ItemSourceCfgClient", "160002_LOC_Name", "卡蕾喵调查任务获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["170001"] = {
      Name = "170001",
      ID = 170001,
      LOC_Name = FLocText("ItemSourceCfgClient", "170001_LOC_Name", "意识海系列玩法获得"),
      JumpKey = "ToTower",
      JumpParamString = ""
    },
    ["180001"] = {
      Name = "180001",
      ID = 180001,
      LOC_Name = FLocText("ItemSourceCfgClient", "180001_LOC_Name", "藏卡升级道具转化获得"),
      JumpKey = "",
      JumpParamString = ""
    },
    ["200001"] = {
      Name = "200001",
      ID = 200001,
      LOC_Name = FLocText("ItemSourceCfgClient", "200001_LOC_Name", "约会"),
      JumpKey = "ToDatingScene",
      JumpParamString = ""
    },
    ["200002"] = {
      Name = "200002",
      ID = 200002,
      LOC_Name = FLocText("ItemSourceCfgClient", "200002_LOC_Name", "送礼"),
      JumpKey = "ToCharaFav",
      JumpParamString = "{CurrentCharaFavPage = 2}"
    },
    ["200003"] = {
      Name = "200003",
      ID = 200003,
      LOC_Name = FLocText("ItemSourceCfgClient", "200003_LOC_Name", "亲密等级奖励获得"),
      JumpKey = "ToCharaFav",
      JumpParamString = ""
    },
    ["200004"] = {
      Name = "200004",
      ID = 200004,
      LOC_Name = FLocText("ItemSourceCfgClient", "200004_LOC_Name", "同行等级奖励获得"),
      JumpKey = "ToCharaFav",
      JumpParamString = ""
    },
    ["200005"] = {
      Name = "200005",
      ID = 200005,
      LOC_Name = FLocText("ItemSourceCfgClient", "200005_LOC_Name", "戒指商店获得"),
      JumpKey = "ToRingShop",
      JumpParamString = ""
    }
  }
}
