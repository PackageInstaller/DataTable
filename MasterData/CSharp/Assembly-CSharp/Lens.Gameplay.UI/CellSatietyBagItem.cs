using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellSatietyBagItem : UIModule
{
	private const string ACTIVE_SATIETY_BG = "active_satiety_bg";

	private const string TXT_SATIETY = "satiety";

	private const string TXT_ITEM_NUM = "itemNum";

	private const string MODULE_CELL_ICON_BAG = "module_cellIconBag";

	private const string ACTIVE_CELL_ICON_BAG = "active_cellIconBag";

	private GameObjectBinderWrapBool m_activeSatietyBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	private GameObjectBinderWrapBool m_activeCellIconBag;

	private const string CELL_RECT = "cellRect";

	private RectTransform m_cellRect;

	private CellSatietyBagItemParams m_data;

	private CellIconBag m_cellIconBag;

	public Action<CellSatietyBagItemParams> OnClickItemCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSatietyBg = new GameObjectBinderWrapBool("active_satiety_bg", bind);
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("satiety", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("itemNum", bind);
		m_activeCellIconBag = new GameObjectBinderWrapBool("active_cellIconBag", bind);
		m_cellRect = bind.GetComponent<RectTransform>("cellRect");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_cellIconBag = AddModule<CellIconBag, GameObject>(this, bind.GetComponent<RectTransform>("module_cellIconBag").gameObject);
	}

	public void SetDataContent(CellSatietyBagItemParams data)
	{
		m_data = data;
		if (m_data == null || m_data.isEmpty)
		{
			RefreshEmpty();
		}
		else
		{
			RefreshContent();
		}
	}

	protected void RefreshEmpty()
	{
		m_activeSatietyBg.Value = false;
		m_txtItemNum.Value = "";
		m_txtSatiety.Value = "";
		m_activeCellIconBag.Value = false;
	}

	protected void RefreshContent()
	{
		m_activeSatietyBg.Value = true;
		m_activeCellIconBag.Value = true;
		m_txtItemNum.Value = m_data.itemNum.ToString();
		m_txtSatiety.Value = $"+{m_data.satietyScore}";
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		Action<LuaTable> value = OnClickBagItem;
		luaTable.Set("itemNumTxt", m_data.itemName);
		luaTable.Set("callback", value);
		m_cellIconBag.scriptObject.DoAction("setGeneralContent", (uint)m_data.itemType, (uint)m_data.itemId, luaTable);
	}

	private void OnClickBagItem(LuaTable cell)
	{
		if (cell != null && OnClickItemCallback != null && m_data != null)
		{
			OnClickItemCallback(m_data);
		}
	}

	public RectTransform GetCellRect()
	{
		return m_cellRect;
	}
}
