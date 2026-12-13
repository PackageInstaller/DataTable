using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleStageType
{
	[OriginalName("BattleStageType_Unknow")]
	BattleStageType_Unknow,
	[OriginalName("BattleStageType_BeforeCastSkill")]
	BattleStageType_BeforeCastSkill,
	[OriginalName("BattleStageType_AfterCastSkill")]
	BattleStageType_AfterCastSkill,
	[OriginalName("BattleStageType_BeforeAttack")]
	BattleStageType_BeforeAttack,
	[OriginalName("BattleStageType_InAttack")]
	BattleStageType_InAttack,
	[OriginalName("BattleStageType_AfterAttack")]
	BattleStageType_AfterAttack,
	[OriginalName("BattleStageType_BattleTurnStart")]
	BattleStageType_BattleTurnStart,
	[OriginalName("BattleStageType_BattleTurnEnd")]
	BattleStageType_BattleTurnEnd,
	[OriginalName("BattleStageType_BeforeActionExec")]
	BattleStageType_BeforeActionExec,
	[OriginalName("BattleStageType_AfterActionExec")]
	BattleStageType_AfterActionExec,
	[OriginalName("BattleStageType_ActionEnd")]
	BattleStageType_ActionEnd,
	[OriginalName("BattleStageType_CampStart")]
	BattleStageType_CampStart,
	[OriginalName("BattleStageType_AfterSkill")]
	BattleStageType_AfterSkill,
	[OriginalName("BattleStageType_ActionExec")]
	BattleStageType_ActionExec,
	[OriginalName("BattleStageType_BeforeActionIncludeExtraMoveExec")]
	BattleStageType_BeforeActionIncludeExtraMoveExec,
	[OriginalName("BattleStageType_OnExtraAction")]
	BattleStageType_OnExtraAction,
	[OriginalName("BattleStageType_OnEnterBattle")]
	BattleStageType_OnEnterBattle,
	[OriginalName("BattleStageType_Dead")]
	BattleStageType_Dead,
	[OriginalName("BattleStageType_Retreat")]
	BattleStageType_Retreat,
	[OriginalName("BattleStageType_AfterActionExecBeforeExtraSkill")]
	BattleStageType_AfterActionExecBeforeExtraSkill
}
