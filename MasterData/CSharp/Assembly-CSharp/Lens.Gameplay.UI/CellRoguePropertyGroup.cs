using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellRoguePropertyGroup : UIModule
{
	private LList m_propertyBgList;

	private LList m_propertyList;

	private TableComponent<CellRoguePropertyBg> m_propertyBgData;

	private TableComponent<CellAttrItem> m_propertyData;

	private List<CellAttrItem.CellAttrItemParams> m_AttrItemParams;

	public override void Created()
	{
		m_propertyBgData = AddComponent<TableComponent<CellRoguePropertyBg>>();
		m_propertyData = AddComponent<TableComponent<CellAttrItem>>();
		m_propertyBgList = bind.GetComponent<LList>("propertyBgList");
		m_propertyList = bind.GetComponent<LList>("propertyList");
		m_propertyBgList.onAddHandler = OnPropertyBg;
		m_propertyList.onAddHandler = OnProperty;
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_propertyList.GetComponent<GridLayoutGroup>().cellSize = new Vector2(400f, 37f);
		}
	}

	public void SetBattleAttr(List<RogueItemBattleAttribute> rogueBattleAttrs)
	{
		int num = 0;
		num = ((rogueBattleAttrs.Count % 2 != 0) ? (rogueBattleAttrs.Count / 2 + 1) : (rogueBattleAttrs.Count / 2));
		m_AttrItemParams = new List<CellAttrItem.CellAttrItemParams>(rogueBattleAttrs.Count);
		foreach (RogueItemBattleAttribute rogueBattleAttr in rogueBattleAttrs)
		{
			CellAttrItem.CellAttrItemParams cellAttrItemParams = new CellAttrItem.CellAttrItemParams();
			TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(rogueBattleAttr.Id);
			if (data != null)
			{
				cellAttrItemParams.attrIcon = data.icon[0];
				cellAttrItemParams.name = data.name.value;
				if (rogueBattleAttr.isRatio == 0)
				{
					cellAttrItemParams.value = "+" + rogueBattleAttr.Value;
				}
				else
				{
					cellAttrItemParams.value = "+" + (float)rogueBattleAttr.Value / 100f + "%";
				}
				m_AttrItemParams.Add(cellAttrItemParams);
			}
		}
		m_propertyList.totalCount = m_AttrItemParams.Count;
		m_propertyList.ReloadData();
		m_propertyBgList.totalCount = num;
		m_propertyBgList.ReloadData();
	}

	private void OnPropertyBg(GameObject go, int index, bool isAnim)
	{
		m_propertyBgData.Spawn(go, index).IsActive((index + 1) % 2 == 0);
	}

	private void OnProperty(GameObject go, int index, bool isAnim)
	{
		CellAttrItem cellAttrItem = m_propertyData.Spawn(go, index);
		CellAttrItem.CellAttrItemParams cellAttrItemParams = m_AttrItemParams.get_Item(index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("attrIcon", cellAttrItemParams.attrIcon);
		luaTable.Set("value", cellAttrItemParams.value);
		luaTable.Set("name", cellAttrItemParams.name);
		luaTable.Set("attrId", cellAttrItemParams.attrId);
		cellAttrItem.scriptObject.DoAction("refreshAttrCS", luaTable);
		luaTable.Dispose();
	}
}
