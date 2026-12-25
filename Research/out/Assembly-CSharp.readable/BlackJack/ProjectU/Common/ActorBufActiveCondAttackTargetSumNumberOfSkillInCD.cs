using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetSumNumberOfSkillInCD : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024vg;

	private readonly int _0024Vg;

	public ActorBufActiveCondAttackTargetSumNumberOfSkillInCD(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024vg = p1.CondParam1;
		_0024Vg = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (fightCtx.CurrentAffectTargets == null)
		{
			return false;
		}
		int num = 0;
		foreach (BattleActorBase currentAffectTarget in fightCtx.CurrentAffectTargets)
		{
			num += currentAffectTarget._0024ciC();
		}
		return PropertyCompare._0024mf(_0024vg, num, _0024Vg);
	}
}
