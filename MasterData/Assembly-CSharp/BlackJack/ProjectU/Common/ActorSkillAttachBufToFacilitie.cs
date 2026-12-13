using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufToFacilitie : ActorSkillAttachBuf
{
	public ActorSkillAttachBufToFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	private int _0024VcA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected override List<int> _0024gSC()
	{
		int count = m_conf.FuncParams.Count;
		if (count > 1)
		{
			return m_conf.FuncParams.GetRange(1, count - 1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	protected override bool _0024jSC(BattleActorBase _1)
	{
		if (_1._0024aFC() != BattleActorType.Facilitie)
		{
			return false;
		}
		if (!(_1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		int num = _0024VcA();
		if (num > 0 && battleActorFacilitie.CurrentState != null && battleActorFacilitie.CurrentState.Config.ID != num)
		{
			return false;
		}
		return true;
	}
}
