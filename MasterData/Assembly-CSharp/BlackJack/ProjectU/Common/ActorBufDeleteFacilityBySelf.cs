using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDeleteFacilityBySelf : ActorBufTriggerable
{
	public ActorBufDeleteFacilityBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		return true;
	}

	protected void _0024VN()
	{
		List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
		List<BattleGrid> list2 = SkillFormHelper._0024ay(_0024El(), _0024al()._0024SFC(), _0024al()._0024LFC(), _0024yN()) as List<BattleGrid>;
		int num = 0;
		foreach (BattleActorChar item in _0024El()._0024QUC())
		{
			if ((_0024WN() > 0 && num >= _0024WN()) || list2 == null || item == null)
			{
				break;
			}
			if (item._0024JIC() && list2.Contains(item._0024SFC()) && (_0024xN() != 1 || BattleTeamTypeRelationship._0024hyA(m_owner, item)) && (_0024xN() != 2 || !BattleTeamTypeRelationship._0024hyA(m_owner, item)) && item is BattleActorFacilitie battleActorFacilitie && battleActorFacilitie.Config.ID == _0024wN())
			{
				list.Add(battleActorFacilitie);
				num++;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null && (!list.get_Item(i)._0024MFC() || !list.get_Item(i)._0024ojC()))
			{
				list.get_Item(i)._0024OjC();
				list.get_Item(i)._0024Pab(list.get_Item(i), true);
			}
		}
		list.Clear();
	}

	protected override void _0024ikC()
	{
		_0024VN();
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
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
}
