using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GiftStoreDataSectionBase : DataSection
{
	protected List<GiftStoreItem> m_boughtItems = new List<GiftStoreItem>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_GiftStore;
	}

	public override void ClearInitedData()
	{
		m_boughtItems.Clear();
	}

	public GiftStoreItem _0024Hwc(int p1)
	{
		return m_boughtItems.Find((GiftStoreItem giftStoreItem) => giftStoreItem.Id == p1);
	}

	public IEnumerable<GiftStoreItem> _0024iwc()
	{
		return m_boughtItems;
	}

	public void _0024Iwc(int p1, DateTime p2)
	{
		GiftStoreItem giftStoreItem = _0024Hwc(p1);
		if (giftStoreItem != null)
		{
			giftStoreItem.BoughtNum = 0;
			giftStoreItem.NextRefreshTime = p2;
			_0024wHd();
		}
	}

	public void _0024jwc(IEnumerable<int> p1)
	{
		foreach (int id in p1)
		{
			m_boughtItems.RemoveAll((GiftStoreItem giftStoreItem) => giftStoreItem.Id == id);
		}
		_0024wHd();
	}

	public void _0024Jwc(GiftStoreItem p1)
	{
		m_boughtItems.Add(p1);
		_0024wHd();
	}

	public void _0024kwc(GiftStoreItem p1)
	{
		if (m_boughtItems.Find((GiftStoreItem giftStoreItem) => giftStoreItem.Id == p1.Id) == null)
		{
			m_boughtItems.Add(p1);
		}
	}

	public void _0024Kwc(GiftStoreItem p1)
	{
		int num = m_boughtItems.FindIndex((GiftStoreItem giftStoreItem) => giftStoreItem.Id == p1.Id);
		if (num != -1)
		{
			m_boughtItems.set_Item(num, p1);
			_0024wHd();
		}
	}
}
