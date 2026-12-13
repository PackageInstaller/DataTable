using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCopyFromFacility : ActorSkillCopy
{
	public ActorSkillCopyFromFacility(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override BattleActorChar _0024utC(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024oH();
		if (battleActorFacilitie == null)
		{
			return null;
		}
		int num = _0024jfA();
		if (num > 0 && battleActorFacilitie.Config.ID != num)
		{
			return null;
		}
		return battleActorFacilitie.StashedActor;
	}

	protected override bool _0024UtC(BattleActorChar _1)
	{
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024FSC(_1, _1, _1);
		if (m_execResult)
		{
			BattleActorFacilitie battleActorFacilitie = _1._0024oH();
			if (battleActorFacilitie != null)
			{
				battleActorFacilitie._0024OjC();
				battleActorFacilitie._0024Pab(battleActorFacilitie, false);
			}
			m_owner._0024aI()?._0024Ci();
		}
	}

	protected override bool _0024vtC()
	{
		return false;
	}

	protected override bool _0024VtC()
	{
		return false;
	}

	protected override bool _0024wtC()
	{
		return true;
	}

	protected override bool _0024WtC()
	{
		return false;
	}

	protected override bool _0024xtC()
	{
		return true;
	}

	protected override bool _0024XtC()
	{
		return false;
	}

	protected override int _0024ytC()
	{
		return 2;
	}

	protected override bool _0024YtC()
	{
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected int _0024jfA()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return -1;
	}
}
