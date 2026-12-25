using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GroupType
{
	[OriginalName("GroupType_Unknow")]
	GroupType_Unknow,
	[OriginalName("GroupType_Function")]
	GroupType_Function,
	[OriginalName("GroupType_zhuxian")]
	GroupType_zhuxian,
	[OriginalName("GroupType_Show")]
	GroupType_Show,
	[OriginalName("GroupType_Tactics")]
	GroupType_Tactics,
	[OriginalName("GroupType_zaoyu")]
	GroupType_zaoyu,
	[OriginalName("GroupType_shizhixi")]
	GroupType_shizhixi,
	[OriginalName("GroupType_xunhuan")]
	GroupType_xunhuan,
	[OriginalName("GroupType_qita")]
	GroupType_qita
}
