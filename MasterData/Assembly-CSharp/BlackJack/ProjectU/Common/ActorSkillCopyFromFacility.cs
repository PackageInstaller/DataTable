using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCopyFromFacility : ActorSkillCopy
{
	public ActorSkillCopyFromFacility(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override BattleActorChar _0024uuC(BattleGrid p1)
	{
		BattleActorFacilitie battleActorFacilitie = p1._0024oH();
		if (battleActorFacilitie == null)
		{
			return null;
		}
		int num = _0024ofA();
		if (num > 0 && battleActorFacilitie.Config.ID != num)
		{
			return null;
		}
		return battleActorFacilitie.StashedActor;
	}

	protected override bool _0024UuC(BattleActorChar p1)
	{
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		base._0024eTC(p1, p2, p3);
		if (m_execResult)
		{
			BattleActorFacilitie battleActorFacilitie = p1._0024oH();
			if (battleActorFacilitie != null)
			{
				battleActorFacilitie._0024KkC();
				battleActorFacilitie._0024uAb(battleActorFacilitie, p3: false);
			}
			m_owner._0024aI()?._0024Ci();
		}
	}

	protected override bool _0024vuC()
	{
		return false;
	}

	protected override bool _0024VuC()
	{
		return false;
	}

	protected override bool _0024wuC()
	{
		return true;
	}

	protected override bool _0024WuC()
	{
		return false;
	}

	protected override bool _0024xuC()
	{
		return true;
	}

	protected override bool _0024XuC()
	{
		return false;
	}

	protected override int _0024yuC()
	{
		return 2;
	}

	protected override bool _0024YuC()
	{
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected int _0024ofA()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return -1;
	}
}
