using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetHpPercent : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024ug;

	private readonly int _0024Ug;

	public ActorBufActiveCondAttackTargetHpPercent(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024ug = _1.CondParam1;
		_0024Ug = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		_0024tj();
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		if (actorSkillBase._0024boC() != _1._0024al())
		{
			battleActorBase = actorSkillBase._0024boC();
		}
		else if (actorSkillBase._0024ZeA().Count > 0)
		{
			battleActorBase = actorSkillBase._0024ZeA().get_Item(0);
		}
		if (battleActorBase == null)
		{
			return false;
		}
		int hpPercent = battleActorBase.GetHpPercent();
		if (_0024ug == 0)
		{
			return hpPercent >= _0024Ug;
		}
		if (_0024ug == 1)
		{
			return hpPercent > _0024Ug;
		}
		if (_0024ug == 2)
		{
			return hpPercent <= _0024Ug;
		}
		if (_0024ug == 3)
		{
			return hpPercent < _0024Ug;
		}
		return false;
	}
}
