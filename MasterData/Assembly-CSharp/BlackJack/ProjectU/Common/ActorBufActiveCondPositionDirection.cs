using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondPositionDirection : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondPositionDirection(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		BattleActorChar battleActorChar = _1._0024al();
		if (actorSkillBase._0024ysC() != battleActorChar)
		{
			battleActorBase = actorSkillBase._0024ysC();
		}
		else if (actorSkillBase._0024XeA().Count > 0)
		{
			battleActorBase = actorSkillBase._0024XeA().get_Item(0);
		}
		if (battleActorBase == null)
		{
			return false;
		}
		if (!ActorBufTargetFilter._0024vT(battleActorChar, battleActorBase, _0024DJ(), _1))
		{
			return false;
		}
		Grid2D grid2D = battleActorBase._0024lFC();
		Grid2D grid2D2 = battleActorChar._0024lFC();
		BattleActorChar battleActorChar2 = actorSkillBase._0024mDA();
		if (battleActorChar2 != null)
		{
			if (battleActorChar2 == battleActorChar)
			{
				grid2D2 = actorSkillBase._0024LDA()._0024lFC();
			}
			else if (battleActorChar2 == battleActorBase)
			{
				grid2D = actorSkillBase._0024LDA()._0024lFC();
			}
		}
		if (_0024dJ(grid2D2, grid2D))
		{
			return true;
		}
		if (battleActorChar._0024LI())
		{
			foreach (BattleGrid item in battleActorChar._0024SFC()._0024LH())
			{
				if (_0024dJ(item._0024DH(), battleActorBase._0024lFC()))
				{
					return true;
				}
			}
		}
		else if ((battleActorBase as BattleActorChar)._0024LI())
		{
			foreach (BattleGrid item2 in battleActorBase._0024SFC()._0024LH())
			{
				if (_0024dJ(battleActorChar._0024lFC(), item2._0024DH()))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024dJ(Grid2D _1, Grid2D _1)
	{
		BattleDir? battleDir = Grid2D._0024Hfb(_1, _1);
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
