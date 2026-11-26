using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.SortFilter;

public class PageMultiplySortFilterOptions : UIOptions
{
	public int SystemFilterId;

	public int SortOrFilter;

	public List<int> SortKeyList;

	public Dictionary<int, List<int>> FilterKeyDic;

	public bool IsSortReverse;

	public Action<List<int>> SortConfirmCallback;

	public Action<Dictionary<int, List<int>>> FilterConfirmCallback;

	public override void OnReset()
	{
		base.OnReset();
		SystemFilterId = 0;
		SortOrFilter = 0;
		SortKeyList = null;
		FilterKeyDic = null;
		IsSortReverse = false;
		SortConfirmCallback = null;
		FilterConfirmCallback = null;
	}
}
