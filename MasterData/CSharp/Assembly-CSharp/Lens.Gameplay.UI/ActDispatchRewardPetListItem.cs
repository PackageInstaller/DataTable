using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ActDispatchRewardPetListItem : UIModule
{
	private const string GB_ITEM = "gb_item";

	private TableComponent<CellPetExpItem> m_item;

	private GameObject item;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_item = AddComponent<TableComponent<CellPetExpItem>>();
		item = bind.Get<RectTransform>("gb_item").gameObject;
	}

	public void SetData(CellPetExpItem.CellPetExpItemParams data)
	{
		CellPetExpItem cellPetExpItem = m_item.Spawn(item);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("guid", data.guid);
		luaTable.Set("nowExp", data.nowExp);
		luaTable.Set("oldExp", data.oldExp);
		luaTable.Set("nowLevel", data.nowLevel);
		luaTable.Set("oldLevel", data.oldLevel);
		cellPetExpItem.scriptObject.DoAction("setPetContent", luaTable);
		luaTable.Dispose();
	}
}
