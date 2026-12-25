using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBLinearGiftOperationalActivityBase : LBOperationalActivityBase, ILBLinearGiftOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly LinearGiftOperationalActivityInfo _0024aob;

	protected List<LinearGiftItem> m_linearGiftItemCache = new List<LinearGiftItem>();

	public LBLinearGiftOperationalActivityBase(LinearGiftOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024aob = p1;
	}

	public List<LinearGiftItem> _0024ske()
	{
		if (m_linearGiftItemCache.Count != m_config.OperationalActivityParms.Count)
		{
			m_linearGiftItemCache.Clear();
			for (int i = 0; i < m_config.OperationalActivityParms.Count; i++)
			{
				m_linearGiftItemCache.Add(new LinearGiftItem
				{
					GiftId = m_config.OperationalActivityParms.get_Item(i).P1,
					IsFree = (m_config.OperationalActivityParms.get_Item(i).P2 == 1)
				});
			}
		}
		for (int j = 0; j < m_linearGiftItemCache.Count; j++)
		{
			LinearGiftItem linearGiftItem = m_linearGiftItemCache.get_Item(j);
			if (_0024Ske(linearGiftItem.GiftId, linearGiftItem.IsFree))
			{
				linearGiftItem.HasBought = true;
			}
			if (j == 0)
			{
				linearGiftItem.IsUnlocked = true;
				continue;
			}
			LinearGiftItem linearGiftItem2 = m_linearGiftItemCache.get_Item(j - 1);
			if (linearGiftItem2.GiftId != 0 && _0024Ske(linearGiftItem2.GiftId, linearGiftItem2.IsFree))
			{
				linearGiftItem.IsUnlocked = true;
			}
		}
		return m_linearGiftItemCache;
	}

	public bool _0024Ske(int p1, bool p2)
	{
		if (p2)
		{
			return _0024aob.BoughtItems.Contains(p1);
		}
		return m_env._0024Tle(p1);
	}
}
