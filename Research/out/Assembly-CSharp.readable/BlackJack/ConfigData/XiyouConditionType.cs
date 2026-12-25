using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouConditionType
{
	[OriginalName("XiyouConditionType_None")]
	XiyouConditionType_None,
	[OriginalName("XiyouConditionType_Gold")]
	XiyouConditionType_Gold,
	[OriginalName("XiyouConditionType_MonsterRefinerHp")]
	XiyouConditionType_MonsterRefinerHp,
	[OriginalName("XiyouConditionType_OwnCard")]
	XiyouConditionType_OwnCard,
	[OriginalName("XiyouConditionType_OwnRelic")]
	XiyouConditionType_OwnRelic
}
