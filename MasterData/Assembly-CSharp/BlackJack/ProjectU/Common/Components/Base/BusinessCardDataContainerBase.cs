using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BusinessCardDataContainerBase : IBusinessCardDataContainerBase
{
	private BusinessCardDataSectionBase _0024Nsb;

	public virtual void _0024tZe(BusinessCardDataSectionBase _1)
	{
		_0024Nsb = _1;
	}

	public PlayerBusinessCardInfo _0024pZe()
	{
		return _0024Nsb.m_businessCardInfo;
	}

	public void _0024PZe(PlayerBusinessCardInfo _1)
	{
		_0024Nsb.m_businessCardInfo = _1;
		_0024Nsb._0024uGd();
	}

	public void _0024qZe(IList<KeyValuePair<int, DateTime>> _1)
	{
		_0024Nsb.m_businessCardInfo.EquipBadges.Clear();
		_0024Nsb.m_businessCardInfo.EquipBadges.AddRange(_1);
		_0024Nsb._0024uGd();
	}

	public void _0024QZe(int _1)
	{
		_0024Nsb.m_businessCardInfo.UnlockBadgeCount = _1;
		_0024Nsb._0024uGd();
	}

	public IList<KeyValuePair<int, DateTime>> _0024rZe()
	{
		return _0024Nsb.m_businessCardInfo.EquipBadges;
	}

	public IDictionary<Rarity, int> _0024RZe()
	{
		return _0024Nsb.m_businessCardInfo.UnlockTrophiesRarityAndCount;
	}

	public void _0024sZe(IDictionary<Rarity, int> _1)
	{
		_0024Nsb.m_businessCardInfo.UnlockTrophiesRarityAndCount.Clear();
		_0024Nsb.m_businessCardInfo.UnlockTrophiesRarityAndCount = _1.ToDictionary((KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Value);
		_0024Nsb._0024uGd();
	}

	public void _0024SZe(PlayerBusinessCardInfo _1)
	{
		_0024Nsb.m_businessCardInfo = _1;
		_0024Nsb._0024uGd();
	}
}
