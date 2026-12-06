using System.Collections.Generic;
using GameLogic;
using GameLogic.UI;

public class UIPage_Item : UIPageBase
{
	public DList_PageItem DListPageItem;

	private BackPackItemFilterData _itemFilter;

	private bool _isQuality;

	private List<BackPackItemType> _packItemType = new List<BackPackItemType> { BackPackItemType.All };

	public BackPackItemFilterData ItemFilterData => _itemFilter;

	public bool NowOrder => !_isQuality;

	public override string PageLabel { get; }

	public override byte UniqueID { get; }

	public void SetInit()
	{
		if (DListPageItem != null)
		{
			_itemFilter = new BackPackItemFilterData(null, new FiltType[1] { FiltType.ItemType }, null, RefreshData);
		}
	}

	public void RefreshInit()
	{
		RefreshData();
	}

	private void RefreshData()
	{
		DListPageItem.SetPackItemType(_packItemType);
		DListPageItem.SetQuality(_isQuality);
		DListPageItem.InitList();
	}

	public void RP_SetOrder(bool inQuality)
	{
		_isQuality = inQuality;
		RefreshData();
	}

	public void RP_SetFilter(List<int> filterList)
	{
		_packItemType = new List<BackPackItemType>();
		for (int i = 0; i < filterList.Count; i++)
		{
			_packItemType.Add((BackPackItemType)filterList.get_Item(i));
		}
		if (_packItemType.Count == 0)
		{
			_packItemType.Add(BackPackItemType.All);
		}
	}

	public void ChangeQuality()
	{
		_itemFilter.SetType(SortType.Star);
	}

	public int GetItemsNum()
	{
		return DListPageItem.CompItemDatas.Count;
	}
}
