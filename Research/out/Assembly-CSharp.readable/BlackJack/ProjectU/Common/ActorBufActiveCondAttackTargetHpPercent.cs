using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetHpPercent : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024ug;

	private readonly int _0024Ug;

	public ActorBufActiveCondAttackTargetHpPercent(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024ug = p1.CondParam1;
		_0024Ug = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		_0024tj();
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		if (actorSkillBase._0024WtC() != p1._0024al())
		{
			battleActorBase = actorSkillBase._0024WtC();
		}
		else if (actorSkillBase._0024cEA().Count > 0)
		{
			battleActorBase = actorSkillBase._0024cEA().get_Item(0);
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
