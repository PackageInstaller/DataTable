using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DialogueFuncEnum
{
	[OriginalName("DialogueFuncEnum_None")]
	DialogueFuncEnum_None,
	[OriginalName("DialogueFuncEnum_ActiveWayPoint")]
	DialogueFuncEnum_ActiveWayPoint,
	[OriginalName("DialogueFuncEnum_Food")]
	DialogueFuncEnum_Food,
	[OriginalName("DialogueFuncEnum_OpenUI")]
	DialogueFuncEnum_OpenUI,
	[OriginalName("DialogueFuncEnum_ReName")]
	DialogueFuncEnum_ReName,
	[OriginalName("DialogueFuncEnum_StartBattle")]
	DialogueFuncEnum_StartBattle,
	[OriginalName("DialogueFuncEnum_StartBattleChoice")]
	DialogueFuncEnum_StartBattleChoice,
	[OriginalName("DialogueFuncEnum_PlayAction")]
	DialogueFuncEnum_PlayAction
}
