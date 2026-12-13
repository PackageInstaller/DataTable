using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum VersionInfoId
{
	[OriginalName("VersionInfoId_Unknow")]
	VersionInfoId_Unknow,
	[OriginalName("VersionInfoId_ClientProgram")]
	VersionInfoId_ClientProgram,
	[OriginalName("VersionInfoId_AssetBundle")]
	VersionInfoId_AssetBundle,
	[OriginalName("VersionInfoId_BattleReport")]
	VersionInfoId_BattleReport
}
