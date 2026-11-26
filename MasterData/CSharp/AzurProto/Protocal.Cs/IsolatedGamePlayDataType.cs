using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum IsolatedGamePlayDataType
{
	[ProtoEnum(Name = "IsolatedGamePlayData_Common")]
	IsolatedGamePlayDataCommon,
	[ProtoEnum(Name = "IsolatedGamePlayData_Rogue")]
	IsolatedGamePlayDataRogue,
	[ProtoEnum(Name = "IsolatedGamePlayData_Nestcoop")]
	IsolatedGamePlayDataNestcoop,
	[ProtoEnum(Name = "IsolatedGamePlayData_Abyss")]
	IsolatedGamePlayDataAbyss,
	[ProtoEnum(Name = "IsolatedGamePlayData_Campaign")]
	IsolatedGamePlayDataCampaign,
	[ProtoEnum(Name = "IsolatedGamePlayData_MultiCampaign")]
	IsolatedGamePlayDataMultiCampaign,
	[ProtoEnum(Name = "IsolatedGamePlayData_KiboduelPVP")]
	IsolatedGamePlayDataKiboduelPVP,
	[ProtoEnum(Name = "IsolatedGamePlayData_PopperParty")]
	IsolatedGamePlayDataPopperParty,
	[ProtoEnum(Name = "IsolatedGamePlayData_KiboduelArena")]
	IsolatedGamePlayDataKiboduelArena,
	[ProtoEnum(Name = "IsolatedGamePlayData_CultTrial")]
	IsolatedGamePlayDataCultTrial,
	[ProtoEnum(Name = "IsolatedGamePlayData_HomeStory")]
	IsolatedGamePlayDataHomeStory
}
