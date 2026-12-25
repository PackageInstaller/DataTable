using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouEventType
{
	[OriginalName("XiyouEventType_None")]
	XiyouEventType_None,
	[OriginalName("XiyouEventType_Shop")]
	XiyouEventType_Shop,
	[OriginalName("XiyouEventType_Choose")]
	XiyouEventType_Choose,
	[OriginalName("XiyouEventType_Reward")]
	XiyouEventType_Reward,
	[OriginalName("XiyouEventType_NormalBattle")]
	XiyouEventType_NormalBattle,
	[OriginalName("XiyouEventType_EliteBattle")]
	XiyouEventType_EliteBattle,
	[OriginalName("XiyouEventType_BossBattle")]
	XiyouEventType_BossBattle
}
