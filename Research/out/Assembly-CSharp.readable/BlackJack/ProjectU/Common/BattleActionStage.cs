namespace BlackJack.ProjectU.Common;

public enum BattleActionStage
{
	None,
	AttackCampStart,
	DefendCampStart,
	NeutralCampStart,
	BeforeAttack,
	AfterAttack,
	BeforeCastSkill,
	AfterCastSkill,
	PreActionExec,
	PostActionExec,
	ActionEnd,
	BattleTurnStart,
	BattleTurnEnd
}
