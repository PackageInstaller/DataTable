using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MockCurrencyType
{
	[OriginalName("MockCurrencyType_Unknow")]
	MockCurrencyType_Unknow = 0,
	[OriginalName("MockCurrencyType_Energy")]
	MockCurrencyType_Energy = 999,
	[OriginalName("MockCurrencyType_Wakan")]
	MockCurrencyType_Wakan = 1000,
	[OriginalName("MockCurrencyType_DistrictPlain")]
	MockCurrencyType_DistrictPlain = 1001,
	[OriginalName("MockCurrencyType_DistrictBorder")]
	MockCurrencyType_DistrictBorder = 1002,
	[OriginalName("MockCurrencyType_DistrictWater")]
	MockCurrencyType_DistrictWater = 1003,
	[OriginalName("MockCurrencyType_DistrictDesert")]
	MockCurrencyType_DistrictDesert = 1004,
	[OriginalName("MockCurrencyType_DistrictForest")]
	MockCurrencyType_DistrictForest = 1005,
	[OriginalName("MockCurrencyType_DistrictSecret")]
	MockCurrencyType_DistrictSecret = 1006,
	[OriginalName("MockCurrencyType_DistrictSnow")]
	MockCurrencyType_DistrictSnow = 1007,
	[OriginalName("MockCurrencyType_ActivityFresh1")]
	MockCurrencyType_ActivityFresh1 = 1008,
	[OriginalName("MockCurrencyType_ActivityFresh2")]
	MockCurrencyType_ActivityFresh2 = 1009,
	[OriginalName("MockCurrencyType_ExperiencePoint")]
	MockCurrencyType_ExperiencePoint = 1010,
	[OriginalName("MockCurrencyType_SpiritStones")]
	MockCurrencyType_SpiritStones = 1011,
	[OriginalName("MockCurrencyType_ComposeProgess")]
	MockCurrencyType_ComposeProgess = 1012,
	[OriginalName("MockCurrencyType_Footprint")]
	MockCurrencyType_Footprint = 1013,
	[OriginalName("MockCurrencyType_TeamExp")]
	MockCurrencyType_TeamExp = 1014,
	[OriginalName("MockCurrencyType_InnerPowerPoint")]
	MockCurrencyType_InnerPowerPoint = 1015,
	[OriginalName("MockCurrencyType_ArenaTicket")]
	MockCurrencyType_ArenaTicket = 1016,
	[OriginalName("MockCurrencyType_ClimbTowerTalentPoints")]
	MockCurrencyType_ClimbTowerTalentPoints = 1017
}
