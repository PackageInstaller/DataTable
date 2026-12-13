using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GiftStoreDataSectionBase : DataSection
{
	protected List<GiftStoreItem> m_boughtItems = new List<GiftStoreItem>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_GiftStore;
	}

	public override void ClearInitedData()
	{
		m_boughtItems.Clear();
	}

	public GiftStoreItem _0024Mvc(int _1)
	{
		return m_boughtItems.Find((GiftStoreItem giftStoreItem) => giftStoreItem.Id == _1);
	}

	public IEnumerable<GiftStoreItem> _0024nvc()
	{
		return m_boughtItems;
	}

	public void _0024Nvc(int _1, DateTime _1)
	{
		GiftStoreItem giftStoreItem = _0024Mvc(_1);
		if (giftStoreItem != null)
		{
			giftStoreItem.BoughtNum = 0;
			giftStoreItem.NextRefreshTime = _1;
			_0024uGd();
		}
	}

	public void _0024ovc(IEnumerable<int> _1)
	{
		foreach (int id in _1)
		{
			m_boughtItems.RemoveAll((GiftStoreItem giftStoreItem) => giftStoreItem.Id == id);
		}
		_0024uGd();
	}

	public void _0024Ovc(GiftStoreItem _1)
	{
		m_boughtItems.Add(_1);
		_0024uGd();
	}

	public void _0024pvc(GiftStoreItem _1)
	{
		if (m_boughtItems.Find((GiftStoreItem giftStoreItem) => giftStoreItem.Id == _1.Id) == null)
		{
			m_boughtItems.Add(_1);
		}
	}

	public void _0024Pvc(GiftStoreItem _1)
	{
		int num = m_boughtItems.FindIndex((GiftStoreItem giftStoreItem) => giftStoreItem.Id == _1.Id);
		if (num != -1)
		{
			m_boughtItems.set_Item(num, _1);
			_0024uGd();
		}
	}
}
