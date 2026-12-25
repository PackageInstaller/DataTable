using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufToFacilitie : ActorSkillAttachBuf
{
	public ActorSkillAttachBufToFacilitie(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	private int _0024ACA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected override List<int> _0024ETC()
	{
		int count = m_conf.FuncParams.Count;
		if (count > 1)
		{
			return m_conf.FuncParams.GetRange(1, count - 1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	protected override bool _0024HTC(BattleActorBase p1)
	{
		if (p1._0024VgC() != BattleActorType.Facilitie)
		{
			return false;
		}
		if (!(p1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		int num = _0024ACA();
		if (num > 0 && battleActorFacilitie.CurrentState != null && battleActorFacilitie.CurrentState.Config.ID != num)
		{
			return false;
		}
		return true;
	}
}
