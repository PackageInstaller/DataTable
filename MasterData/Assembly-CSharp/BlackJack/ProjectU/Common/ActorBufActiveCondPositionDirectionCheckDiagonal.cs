using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondPositionDirectionCheckDiagonal : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondPositionDirectionCheckDiagonal(ConfigDataActorBufActiveCondInfo p1)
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
		else
		{
			List<BattleActorBase> list = actorSkillBase._0024cEA();
			if (list != null && list.Count > 0)
			{
				battleActorBase = list.get_Item(0);
			}
		}
		if (battleActorBase == null)
		{
			return false;
		}
		if (_0024EJ() > 0 && !ActorBufTargetFilter._0024vx(battleActorChar, battleActorBase, _0024EJ(), p1))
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
		if (_0024eJ(p3, p2))
		{
			return true;
		}
		return false;
	}

	private bool _0024eJ(Grid2D p1, Grid2D p2)
	{
		if (Grid2D._0024hFb(p1, p2))
		{
			return false;
		}
		return ((BattleDir)m_conf.CondParam1) switch
		{
			BattleDir.BattleDir_Down => p1.m_y > p2.m_y, 
			BattleDir.BattleDir_Up => p1.m_y < p2.m_y, 
			BattleDir.BattleDir_Left => p1.m_x > p2.m_x, 
			BattleDir.BattleDir_Right => p1.m_x < p2.m_x, 
			_ => false, 
		};
	}

	private int _0024EJ()
	{
		return m_conf.CondParam2;
	}
}
