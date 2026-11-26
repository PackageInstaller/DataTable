using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ActivityType
{
	[ProtoEnum(Name = "AT_SIGN")]
	AtSign = 1,
	[ProtoEnum(Name = "AT_Main")]
	ATMain = 2,
	[ProtoEnum(Name = "AT_DAILY_SIGN")]
	AtDailySign = 3,
	[ProtoEnum(Name = "AT_VERSION_SIGN")]
	AtVersionSign = 4,
	[ProtoEnum(Name = "AT_Level")]
	ATLevel = 7,
	[ProtoEnum(Name = "AT_Kibo_Tour_Group")]
	ATKiboTourGroup = 8,
	[ProtoEnum(Name = "AT_KIBO_DUEL")]
	AtKiboDuel = 20,
	[ProtoEnum(Name = "AT_SUBMIT_ITEM_TASK")]
	AtSubmitItemTask = 30,
	[ProtoEnum(Name = "AT_DOUBLE_DROP")]
	AtDoubleDrop = 40,
	[ProtoEnum(Name = "AT_PARTY")]
	AtParty = 50,
	[ProtoEnum(Name = "AT_GROWUP")]
	AtGrowup = 60,
	[ProtoEnum(Name = "AT_NDAY")]
	AtNday = 70,
	[ProtoEnum(Name = "AT_JADEGAME_WEB")]
	AtJadegameWeb = 80,
	[ProtoEnum(Name = "AT_Companion")]
	ATCompanion = 90,
	[ProtoEnum(Name = "AT_REPEAT_EVENT")]
	AtRepeatEvent = 100,
	[ProtoEnum(Name = "AT_TeachingUp")]
	ATTeachingUp = 110,
	[ProtoEnum(Name = "AT_JOURNEY")]
	AtJourney = 120,
	[ProtoEnum(Name = "AT_KIBO_SURVEY")]
	AtKiboSurvey = 130,
	[ProtoEnum(Name = "AT_SUNSET")]
	AtSunset = 131,
	[ProtoEnum(Name = "AT_APP_SHARE")]
	AtAppShare = 140,
	[ProtoEnum(Name = "AT_FOLLOW")]
	AtFollow = 150,
	[ProtoEnum(Name = "AT_GENERAL")]
	AtGeneral = 161,
	[ProtoEnum(Name = "AT_Main_Plot")]
	ATMainPlot = 200,
	[ProtoEnum(Name = "AT_Unlock_Map")]
	ATUnlockMap = 210,
	[ProtoEnum(Name = "AT_RewardsGuide")]
	ATRewardsGuide = 220,
	[ProtoEnum(Name = "AT_Mass_Kibo")]
	ATMassKibo = 230,
	[ProtoEnum(Name = "AT_Link_Vehicle")]
	ATLinkVehicle = 290,
	[ProtoEnum(Name = "AT_SIMPLE_SIGN")]
	AtSimpleSign = 350,
	[ProtoEnum(Name = "AT_Only_Show")]
	ATOnlyShow = 998,
	[ProtoEnum(Name = "AT_DAILY_TASK")]
	AtDailyTask = 999
}
