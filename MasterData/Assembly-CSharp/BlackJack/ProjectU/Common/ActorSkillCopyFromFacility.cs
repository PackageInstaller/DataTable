using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCopyFromFacility : ActorSkillCopy
{
	public ActorSkillCopyFromFacility(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override BattleActorChar _0024XOC(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		if (battleActorFacilitie == null)
		{
			return null;
		}
		int num = _0024lfA();
		if (num > 0 && battleActorFacilitie.Config.ID != num)
		{
			return null;
		}
		return battleActorFacilitie.StashedActor;
	}

	protected override bool _0024yOC(BattleActorChar _1)
	{
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024IoC(_1, _1, _1);
		if (m_execResult)
		{
			BattleActorFacilitie battleActorFacilitie = _1._0024NH();
			if (battleActorFacilitie != null)
			{
				battleActorFacilitie._0024SEC();
				battleActorFacilitie._0024oab(battleActorFacilitie, false);
			}
			m_owner._0024aI()?._0024ci();
		}
	}

	protected override bool _0024YOC()
	{
		return false;
	}

	protected override bool _0024zOC()
	{
		return false;
	}

	protected override bool _0024ZOC()
	{
		return true;
	}

	protected override bool _0024apC()
	{
		return false;
	}

	protected override bool _0024ApC()
	{
		return true;
	}

	protected override bool _0024bpC()
	{
		return false;
	}

	protected override int _0024BpC()
	{
		return 2;
	}

	protected override bool _0024cpC()
	{
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected int _0024lfA()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return -1;
	}
}
