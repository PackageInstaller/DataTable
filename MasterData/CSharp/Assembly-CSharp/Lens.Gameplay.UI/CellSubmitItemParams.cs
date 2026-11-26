using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSubmitItemParams : UIOptions
{
	public int itemType;

	public int itemId;

	public int guid;

	public int itemNum;

	public int stackIndex;

	public bool activeMask;

	public bool bLock;

	public int quality;

	public int itemShowType;

	public int itemSubType;

	public int bagType;

	public int cellItemNum;

	public int cellItemMaxNum;

	public int needCount;

	public bool isSelect;

	public Action<CellSubmitItemCS> callback;

	public Action<CellSubmitItemCS> longPressCallback;

	public Action<CellSubmitItemCS> removeCallback;

	public Action<CellSubmitItemCS> selectCallback;

	public Action<CellSubmitItemCS> deselectCallback;

	public override void OnReset()
	{
		base.OnReset();
		itemType = 0;
	}
}
