using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveByTargetBase : ActorBufPassiveMove4Targets
{
	protected ActorBufPassiveMoveByTargetBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024TP(), _0024uP(), _0024UP());
	}

	protected override void _0024dHC()
	{
		ActorSkillBase activeSkill = m_owner._0024OBC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleGrid battleGrid;
		if (activeSkill._0024boC() != _0024al())
		{
			battleGrid = activeSkill._0024boC()._0024WbC();
		}
		else
		{
			if (activeSkill._0024ZeA().Count == 0)
			{
				return;
			}
			battleGrid = activeSkill._0024ZeA().get_Item(0)._0024WbC();
		}
		m_passiveMoveCenterActor = battleGrid._0024jH();
		m_passiveMoveCenterGrid = battleGrid;
	}

	protected override void _0024oFC()
	{
		base._0024oFC();
		_0024dHC();
	}
}
