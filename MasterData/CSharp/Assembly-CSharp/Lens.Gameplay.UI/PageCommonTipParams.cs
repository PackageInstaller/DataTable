using System;
using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class PageCommonTipParams : CommonTipParams
{
	public string txtContent;

	public string txtSubContent;

	public string txtBottomSubContent;

	public Action cancelCallback;

	public Action confirmCallback;

	public Action closeCallback;

	public Action pageClosedCallback;

	public Action customClosedCallBack;

	public EOpenSourceType OpenSourceType;

	public EShowNoMoreType showNoMoreType;

	public string showNoMoreKey;

	public string customTips;

	public bool showNoMoreDefaultValue;

	public int overrideSortingOrder;

	public List<CellIconBag.CellIconBagParams> itemList;

	public bool refreshItemNumFromBag;

	public Action<List<CellIconBag.CellIconBagParams>> onItemNumRefresh;

	public bool useStaticBackGround = true;

	public bool autoClose = true;

	public Action extraCallback;

	public override void OnReset()
	{
		base.OnReset();
		txtContent = null;
		txtSubContent = null;
		txtBottomSubContent = null;
		cancelCallback = null;
		confirmCallback = null;
		closeCallback = null;
		pageClosedCallback = null;
		extraCallback = null;
		OpenSourceType = EOpenSourceType.Default;
		showNoMoreType = EShowNoMoreType.None;
		showNoMoreKey = null;
		showNoMoreDefaultValue = false;
		overrideSortingOrder = 0;
		itemList?.Clear();
		itemList = null;
		refreshItemNumFromBag = false;
		onItemNumRefresh = null;
		useStaticBackGround = true;
		autoClose = true;
	}
}
