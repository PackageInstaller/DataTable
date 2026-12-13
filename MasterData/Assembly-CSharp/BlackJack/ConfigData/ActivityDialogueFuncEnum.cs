using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivityDialogueFuncEnum
{
	[OriginalName("ActivityDialogueFuncEnum_None")]
	ActivityDialogueFuncEnum_None,
	[OriginalName("ActivityDialogueFuncEnum_ActiveWayPoint")]
	ActivityDialogueFuncEnum_ActiveWayPoint,
	[OriginalName("ActivityDialogueFuncEnum_Food")]
	ActivityDialogueFuncEnum_Food,
	[OriginalName("ActivityDialogueFuncEnum_OpenUI")]
	ActivityDialogueFuncEnum_OpenUI,
	[OriginalName("ActivityDialogueFuncEnum_ReName")]
	ActivityDialogueFuncEnum_ReName,
	[OriginalName("ActivityDialogueFuncEnum_StartBattle")]
	ActivityDialogueFuncEnum_StartBattle,
	[OriginalName("ActivityDialogueFuncEnum_StartBattleChoice")]
	ActivityDialogueFuncEnum_StartBattleChoice,
	[OriginalName("ActivityDialogueFuncEnum_PlayAction")]
	ActivityDialogueFuncEnum_PlayAction
}
