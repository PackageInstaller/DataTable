using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum OldRegionCopyType
{
	[OriginalName("OldRegionCopyType_None")]
	OldRegionCopyType_None,
	[OriginalName("OldRegionCopyType_Single")]
	OldRegionCopyType_Single,
	[OriginalName("OldRegionCopyType_Team")]
	OldRegionCopyType_Team,
	[OriginalName("OldRegionCopyType_Guild")]
	OldRegionCopyType_Guild,
	[OriginalName("OldRegionCopyType_Buddha")]
	OldRegionCopyType_Buddha
}
