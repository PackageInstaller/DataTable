using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondPositionDirection : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondPositionDirection(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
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
		if (actorSkillBase._0024boC() != battleActorChar)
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
		if (!ActorBufTargetFilter._0024VT(battleActorChar, battleActorBase, _0024DJ(), _1))
		{
			return false;
		}
		Grid2D grid2D = battleActorBase._0024pbC();
		Grid2D grid2D2 = battleActorChar._0024pbC();
		BattleActorChar battleActorChar2 = actorSkillBase._0024oDA();
		if (battleActorChar2 != null)
		{
			if (battleActorChar2 == battleActorChar)
			{
				grid2D2 = actorSkillBase._0024NDA()._0024pbC();
			}
			else if (battleActorChar2 == battleActorBase)
			{
				grid2D = actorSkillBase._0024NDA()._0024pbC();
			}
		}
		if (_0024dJ(grid2D2, grid2D))
		{
			return true;
		}
		if (battleActorChar._0024LI())
		{
			foreach (BattleGrid item in battleActorChar._0024WbC()._0024lH())
			{
				if (_0024dJ(item._0024dH(), battleActorBase._0024pbC()))
				{
					return true;
				}
			}
		}
		else if ((battleActorBase as BattleActorChar)._0024LI())
		{
			foreach (BattleGrid item2 in battleActorBase._0024WbC()._0024lH())
			{
				if (_0024dJ(battleActorChar._0024pbC(), item2._0024dH()))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024dJ(Grid2D _1, Grid2D _1)
	{
		BattleDir? battleDir = Grid2D._0024gfb(_1, _1);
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
