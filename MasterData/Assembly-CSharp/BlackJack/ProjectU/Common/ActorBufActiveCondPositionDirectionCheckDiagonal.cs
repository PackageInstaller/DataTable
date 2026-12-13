using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondPositionDirectionCheckDiagonal : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondPositionDirectionCheckDiagonal(ConfigDataActorBufActiveCondInfo _1)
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
		else
		{
			List<BattleActorBase> list = actorSkillBase._0024XeA();
			if (list != null && list.Count > 0)
			{
				battleActorBase = list.get_Item(0);
			}
		}
		if (battleActorBase == null)
		{
			return false;
		}
		if (_0024EJ() > 0 && !ActorBufTargetFilter._0024vT(battleActorChar, battleActorBase, _0024EJ(), _1))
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
		if (_0024eJ(grid2D2, grid2D))
		{
			return true;
		}
		return false;
	}

	private bool _0024eJ(Grid2D _1, Grid2D _1)
	{
		if (Grid2D._0024bfb(_1, _1))
		{
			return false;
		}
		return ((BattleDir)m_conf.CondParam1) switch
		{
			BattleDir.BattleDir_Down => _1.m_y > _1.m_y, 
			BattleDir.BattleDir_Up => _1.m_y < _1.m_y, 
			BattleDir.BattleDir_Left => _1.m_x > _1.m_x, 
			BattleDir.BattleDir_Right => _1.m_x < _1.m_x, 
			_ => false, 
		};
	}

	private int _0024EJ()
	{
		return m_conf.CondParam2;
	}
}
