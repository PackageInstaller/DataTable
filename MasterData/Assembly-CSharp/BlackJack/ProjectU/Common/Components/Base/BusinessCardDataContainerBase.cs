using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BusinessCardDataContainerBase : IBusinessCardDataContainerBase
{
	private BusinessCardDataSectionBase _0024kSb;

	public virtual void _0024ibE(BusinessCardDataSectionBase p1)
	{
		_0024kSb = p1;
	}

	public PlayerBusinessCardInfo _0024ebE()
	{
		return _0024kSb.m_businessCardInfo;
	}

	public void _0024EbE(PlayerBusinessCardInfo p1)
	{
		_0024kSb.m_businessCardInfo = p1;
		_0024kSb._0024wHd();
	}

	public void _0024fbE(IList<KeyValuePair<int, DateTime>> p1)
	{
		_0024kSb.m_businessCardInfo.EquipBadges.Clear();
		_0024kSb.m_businessCardInfo.EquipBadges.AddRange(p1);
		_0024kSb._0024wHd();
	}

	public void _0024FbE(int p1)
	{
		_0024kSb.m_businessCardInfo.UnlockBadgeCount = p1;
		_0024kSb._0024wHd();
	}

	public IList<KeyValuePair<int, DateTime>> _0024gbE()
	{
		return _0024kSb.m_businessCardInfo.EquipBadges;
	}

	public IDictionary<Rarity, int> _0024GbE()
	{
		return _0024kSb.m_businessCardInfo.UnlockTrophiesRarityAndCount;
	}

	public void _0024hbE(IDictionary<Rarity, int> p1)
	{
		_0024kSb.m_businessCardInfo.UnlockTrophiesRarityAndCount.Clear();
		_0024kSb.m_businessCardInfo.UnlockTrophiesRarityAndCount = p1.ToDictionary((KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Value);
		_0024kSb._0024wHd();
	}

	public void _0024HbE(PlayerBusinessCardInfo p1)
	{
		_0024kSb.m_businessCardInfo = p1;
		_0024kSb._0024wHd();
	}
}
