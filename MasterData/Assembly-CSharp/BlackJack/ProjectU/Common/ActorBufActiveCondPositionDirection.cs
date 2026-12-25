using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondPositionDirection : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondPositionDirection(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		BattleActorChar battleActorChar = p1._0024al();
		if (actorSkillBase._0024WtC() != battleActorChar)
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
		if (!ActorBufTargetFilter._0024vx(battleActorChar, battleActorBase, _0024DJ(), p1))
		{
			return false;
		}
		Grid2D p2 = battleActorBase._0024GGC();
		Grid2D p3 = battleActorChar._0024GGC();
		BattleActorChar battleActorChar2 = actorSkillBase._0024QDA();
		if (battleActorChar2 != null)
		{
			if (battleActorChar2 == battleActorChar)
			{
				p3 = actorSkillBase._0024qDA()._0024GGC();
			}
			else if (battleActorChar2 == battleActorBase)
			{
				p2 = actorSkillBase._0024qDA()._0024GGC();
			}
		}
		if (_0024dJ(p3, p2))
		{
			return true;
		}
		if (battleActorChar._0024LI())
		{
			foreach (BattleGrid item in battleActorChar._0024oGC()._0024LH())
			{
				if (_0024dJ(item._0024DH(), battleActorBase._0024GGC()))
				{
					return true;
				}
			}
		}
		else if ((battleActorBase as BattleActorChar)._0024LI())
		{
			foreach (BattleGrid item2 in battleActorBase._0024oGC()._0024LH())
			{
				if (_0024dJ(battleActorChar._0024GGC(), item2._0024DH()))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024dJ(Grid2D p1, Grid2D p2)
	{
		BattleDir? battleDir = Grid2D._0024NFb(p1, p2);
		if (battleDir.HasValue)
		{
			return battleDir.Value == (BattleDir)m_conf.CondParam1;
		}
		return false;
	}

	private int _0024DJ()
	{
		return m_conf.CondParam2;
	}
}
