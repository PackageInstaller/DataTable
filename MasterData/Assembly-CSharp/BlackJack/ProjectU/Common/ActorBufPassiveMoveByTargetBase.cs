using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveByTargetBase : ActorBufPassiveMove4Targets
{
	protected ActorBufPassiveMoveByTargetBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024TP(), _0024uP(), _0024UP());
	}

	protected override void _0024ZLC()
	{
		ActorSkillBase activeSkill = m_owner._0024kgC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleGrid battleGrid;
		if (activeSkill._0024ysC() != _0024al())
		{
			battleGrid = activeSkill._0024ysC()._0024SFC();
		}
		else
		{
			if (activeSkill._0024XeA().Count == 0)
			{
				return;
			}
			battleGrid = activeSkill._0024XeA().get_Item(0)._0024SFC();
		}
		m_passiveMoveCenterActor = battleGrid._0024JH();
		m_passiveMoveCenterGrid = battleGrid;
	}

	protected override void _0024KkC()
	{
		base._0024KkC();
		_0024ZLC();
	}
}
