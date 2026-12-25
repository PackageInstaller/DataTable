using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveByTargetBase : ActorBufPassiveMove4Targets
{
	protected ActorBufPassiveMoveByTargetBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024uP(), _0024UP(), _0024vP());
	}

	protected override void _0024xMC()
	{
		ActorSkillBase activeSkill = m_owner._0024ghC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleGrid battleGrid;
		if (activeSkill._0024WtC() != _0024al())
		{
			battleGrid = activeSkill._0024WtC()._0024oGC();
		}
		else
		{
			if (activeSkill._0024cEA().Count == 0)
			{
				return;
			}
			battleGrid = activeSkill._0024cEA().get_Item(0)._0024oGC();
		}
		m_passiveMoveCenterActor = battleGrid._0024JH();
		m_passiveMoveCenterGrid = battleGrid;
	}

	protected override void _0024ilC()
	{
		base._0024ilC();
		_0024xMC();
	}
}
