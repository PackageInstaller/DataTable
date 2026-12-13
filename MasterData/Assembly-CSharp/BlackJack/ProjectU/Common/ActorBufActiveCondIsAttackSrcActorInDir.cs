using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsAttackSrcActorInDir : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsAttackSrcActorInDir(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase actionInitiatorActiveSkill = _1._0024El()._0024Udd().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = actionInitiatorActiveSkill._0024ysC();
		if (battleActorBase == null)
		{
			return false;
		}
		BattleGrid battleGrid = _1._0024al()._0024SFC();
		BattleGrid battleGrid2 = battleActorBase._0024SFC();
		if (battleGrid == null || battleGrid2 == null)
		{
			return false;
		}
		return _0024zj(battleGrid._0024DH(), battleGrid2._0024DH());
	}

	private bool _0024zj(Grid2D _1, Grid2D _1)
	{
		int num = _1.m_x - _1.m_x;
		int num2 = _1.m_y - _1.m_y;
		if (num == 0 && num2 == 0)
		{
			return false;
		}
		BattleDir battleDir = ((Math.Abs(num) <= Math.Abs(num2)) ? ((num2 <= 0) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up) : ((num > 0) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left));
		return battleDir == (BattleDir)m_conf.CondParam1;
	}
}
