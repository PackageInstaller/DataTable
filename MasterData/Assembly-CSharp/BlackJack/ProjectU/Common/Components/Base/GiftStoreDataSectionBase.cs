using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GiftStoreDataSectionBase : DataSection
{
	protected List<GiftStoreItem> m_boughtItems = new List<GiftStoreItem>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_GiftStore;
	}

	public override void ClearInitedData()
	{
		m_boughtItems.Clear();
	}

	public GiftStoreItem _0024RQc(int _1)
	{
		return m_boughtItems.Find((GiftStoreItem giftStoreItem) => giftStoreItem.Id == _1);
	}

	public IEnumerable<GiftStoreItem> _0024sQc()
	{
		return m_boughtItems;
	}

	public void _0024SQc(int _1, DateTime _1)
	{
		GiftStoreItem giftStoreItem = _0024RQc(_1);
		if (giftStoreItem != null)
		{
			giftStoreItem.BoughtNum = 0;
			giftStoreItem.NextRefreshTime = _1;
			_0024scd();
		}
	}

	public void _0024tQc(IEnumerable<int> _1)
	{
		foreach (int id in _1)
		{
			m_boughtItems.RemoveAll((GiftStoreItem giftStoreItem) => giftStoreItem.Id == id);
		}
		_0024scd();
	}

	public void _0024TQc(GiftStoreItem _1)
	{
		m_boughtItems.Add(_1);
		_0024scd();
	}

	public void _0024uQc(GiftStoreItem _1)
	{
		if (m_boughtItems.Find((GiftStoreItem giftStoreItem) => giftStoreItem.Id == _1.Id) == null)
		{
			m_boughtItems.Add(_1);
		}
	}

	public void _0024UQc(GiftStoreItem _1)
	{
		int num = m_boughtItems.FindIndex((GiftStoreItem giftStoreItem) => giftStoreItem.Id == _1.Id);
		if (num != -1)
		{
			m_boughtItems.set_Item(num, _1);
			_0024scd();
		}
	}
}
