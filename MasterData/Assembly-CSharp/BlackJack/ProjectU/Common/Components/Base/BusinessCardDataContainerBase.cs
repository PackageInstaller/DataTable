using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BusinessCardDataContainerBase : IBusinessCardDataContainerBase
{
	private BusinessCardDataSectionBase _0024rpb;

	public virtual void _0024zte(BusinessCardDataSectionBase _1)
	{
		_0024rpb = _1;
	}

	public PlayerBusinessCardInfo _0024vte()
	{
		return _0024rpb.m_businessCardInfo;
	}

	public void _0024Vte(PlayerBusinessCardInfo _1)
	{
		_0024rpb.m_businessCardInfo = _1;
		_0024rpb._0024scd();
	}

	public void _0024wte(IList<KeyValuePair<int, DateTime>> _1)
	{
		_0024rpb.m_businessCardInfo.EquipBadges.Clear();
		_0024rpb.m_businessCardInfo.EquipBadges.AddRange(_1);
		_0024rpb._0024scd();
	}

	public void _0024Wte(int _1)
	{
		_0024rpb.m_businessCardInfo.UnlockBadgeCount = _1;
		_0024rpb._0024scd();
	}

	public IList<KeyValuePair<int, DateTime>> _0024xte()
	{
		return _0024rpb.m_businessCardInfo.EquipBadges;
	}

	public IDictionary<Rarity, int> _0024Xte()
	{
		return _0024rpb.m_businessCardInfo.UnlockTrophiesRarityAndCount;
	}

	public void _0024yte(IDictionary<Rarity, int> _1)
	{
		_0024rpb.m_businessCardInfo.UnlockTrophiesRarityAndCount.Clear();
		_0024rpb.m_businessCardInfo.UnlockTrophiesRarityAndCount = _1.ToDictionary((KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<Rarity, int> keyValuePair) => keyValuePair.Value);
		_0024rpb._0024scd();
	}

	public void _0024Yte(PlayerBusinessCardInfo _1)
	{
		_0024rpb.m_businessCardInfo = _1;
		_0024rpb._0024scd();
	}
}
