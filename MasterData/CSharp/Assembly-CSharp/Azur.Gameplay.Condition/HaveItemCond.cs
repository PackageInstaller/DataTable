using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;

namespace Azur.Gameplay.Condition;

public class HaveItemCond : WorldCondBase
{
	private int itemType;

	private int itemId;

	private int itemNum;

	protected override ECondType OnGetCondType()
	{
		return ECondType.HaveItem;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("HaveItemCond 参数不足，需 12081#道具大类ID#道具ID#数量");
			return;
		}
		itemType = cond.get_Item(1);
		itemId = cond.get_Item(2);
		itemNum = cond.get_Item(3);
	}

	protected override bool OnCheckCond()
	{
		int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", itemType, itemId);
		return itemNum == num;
	}

	protected override void OnClear()
	{
		itemType = 0;
		itemId = 0;
		itemNum = 0;
	}
}
