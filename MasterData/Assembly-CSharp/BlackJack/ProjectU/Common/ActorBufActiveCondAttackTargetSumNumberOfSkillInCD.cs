using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetSumNumberOfSkillInCD : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024vg;

	private readonly int _0024Vg;

	public ActorBufActiveCondAttackTargetSumNumberOfSkillInCD(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024vg = _1.CondParam1;
		_0024Vg = _1.CondParam2;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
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
			num += currentAffectTarget._0024ghC();
		}
		return PropertyCompare._0024mf(_0024vg, num, _0024Vg);
	}
}
