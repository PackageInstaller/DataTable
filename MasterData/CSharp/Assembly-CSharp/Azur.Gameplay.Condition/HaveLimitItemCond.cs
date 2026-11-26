using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;

namespace Azur.Gameplay.Condition;

public class HaveLimitItemCond : WorldCondBase
{
	private int itemType;

	private int itemId;

	private int itemMinNum;

	private int itemMaxNum;

	protected override ECondType OnGetCondType()
	{
		return ECondType.HaveLimitItem;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("HaveLimitItemCond 参数不足，需 12083#道具大类ID#道具ID#数量下限#数量上限");
			return;
		}
		itemType = cond.get_Item(1);
		itemId = cond.get_Item(2);
		itemMinNum = cond.get_Item(3);
		itemMaxNum = cond.get_Item(4);
	}

	protected override bool OnCheckCond()
	{
		int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", itemType, itemId);
		if (num >= itemMinNum)
		{
			return num <= itemMaxNum;
		}
		return false;
	}

	protected override void OnClear()
	{
		itemType = 0;
		itemId = 0;
		itemMinNum = 0;
		itemMaxNum = 0;
	}
}
