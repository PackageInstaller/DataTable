using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsAttackSrcActorInDir : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsAttackSrcActorInDir(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actionInitiatorActiveSkill = p1._0024El()._0024Wed().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = actionInitiatorActiveSkill._0024WtC();
		if (battleActorBase == null)
		{
			return false;
		}
		BattleGrid battleGrid = p1._0024al()._0024oGC();
		BattleGrid battleGrid2 = battleActorBase._0024oGC();
		if (battleGrid == null || battleGrid2 == null)
		{
			return false;
		}
		return _0024zj(battleGrid._0024DH(), battleGrid2._0024DH());
	}

	private bool _0024zj(Grid2D p1, Grid2D p2)
	{
		int num = p2.m_x - p1.m_x;
		int num2 = p2.m_y - p1.m_y;
		if (num == 0 && num2 == 0)
		{
			return false;
		}
		BattleDir battleDir = ((Math.Abs(num) <= Math.Abs(num2)) ? ((num2 <= 0) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up) : ((num > 0) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left));
		return battleDir == (BattleDir)m_conf.CondParam1;
	}
}
