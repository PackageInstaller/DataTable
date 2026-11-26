using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceSubmitItemParams : UIOptions
{
	public bool empty;

	public int itemType;

	public int itemId;

	public int guid;

	public List<int> guidList;

	public int itemSelectNum;

	public int itemNum;

	public int level;

	public int rank;

	public int rarity;

	public int getTime;

	public int lockState;

	public bool bMuti;

	public bool bSoulEssenceStack;

	public bool bGrayDisplay;

	public Func<int, int, bool> selectDeltaFunc;

	public Action clickAddBtnCallback;

	public Action<CellSoulEssenceSubmitItem> selectCallback;

	public Action<CellSoulEssenceSubmitItem> deselectCallback;

	public override void OnReset()
	{
		base.OnReset();
		itemType = 0;
		itemId = 0;
		guid = 0;
		guidList = null;
		itemSelectNum = 0;
		itemNum = 0;
		level = 0;
		rank = 0;
		rarity = 0;
		getTime = 0;
		lockState = 0;
		bMuti = true;
		bSoulEssenceStack = false;
		bGrayDisplay = false;
		selectDeltaFunc = null;
		clickAddBtnCallback = null;
	}
}
