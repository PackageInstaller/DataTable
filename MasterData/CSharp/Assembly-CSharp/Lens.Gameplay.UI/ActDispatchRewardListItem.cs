using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ActDispatchRewardListItem : UIModule
{
	private const string GB_ITEM = "gb_item";

	private TableComponent<CellIconBag> m_item;

	private GameObject item;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_item = AddComponent<TableComponent<CellIconBag>>();
		item = bind.Get<RectTransform>("gb_item").gameObject;
	}

	public void SetData(RewardData info)
	{
		SetData(ToParam(info));
	}

	public void SetData(Protocal.Cs.CommonItem info)
	{
		SetData(ToParam(info));
	}

	private CellIconBag.CellIconBagParams ToParam(Protocal.Cs.CommonItem info)
	{
		return new CellIconBag.CellIconBagParams
		{
			itemId = (int)info.itemid,
			itemNum = (int)info.itemnum,
			itemType = (int)info.itemtype
		};
	}

	private CellIconBag.CellIconBagParams ToParam(RewardData info)
	{
		return new CellIconBag.CellIconBagParams
		{
			itemId = info.itemId,
			itemNum = info.itemNum,
			itemType = info.itemType
		};
	}

	public void SetData(CellIconBag.CellIconBagParams data)
	{
		CellIconBag cellIconBag = m_item.Spawn(item);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", data.itemNum);
		luaTable.Set("itemNumTxt", data.itemNumTxt);
		cellIconBag.scriptObject.DoAction("setGeneralContent", data.itemType, data.itemId, luaTable);
		luaTable.Dispose();
	}
}
