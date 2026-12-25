using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDeleteFacilityBySelf : ActorBufTriggerable
{
	public ActorBufDeleteFacilityBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		return true;
	}

	protected void _0024VN()
	{
		List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
		List<BattleGrid> list2 = SkillFormHelper._0024Cy(_0024El(), _0024al()._0024oGC(), _0024al()._0024hGC(), _0024yN()) as List<BattleGrid>;
		int num = _0024Zac();
		int num2 = 0;
		foreach (BattleActorChar item in _0024El()._0024rVC())
		{
			if ((_0024WN() > 0 && num2 >= _0024WN()) || list2 == null || item == null)
			{
				break;
			}
			if (item._0024FJC() && list2.Contains(item._0024oGC()) && (_0024xN() != 1 || BattleTeamTypeRelationship._0024bYA(m_owner, item)) && (_0024xN() != 2 || !BattleTeamTypeRelationship._0024bYA(m_owner, item)) && item is BattleActorFacilitie battleActorFacilitie && battleActorFacilitie.Config.ID == _0024wN() && (num == 0 || ActorBufTargetFilter._0024vx(m_owner, battleActorFacilitie, num, this)))
			{
				list.Add(battleActorFacilitie);
				num2++;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null && (!list.get_Item(i)._0024iGC() || !list.get_Item(i)._0024kkC()))
			{
				list.get_Item(i)._0024KkC();
				list.get_Item(i)._0024uAb(list.get_Item(i), p3: true);
			}
		}
		list.Clear();
	}

	protected override void _0024FlC()
	{
		_0024VN();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	protected int _0024wN()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024WN()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024xN()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024XN()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024yN()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Zac()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}
}
