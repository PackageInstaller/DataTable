using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellIconItemSatiety : UIModule
{
	private const string TXT_SATIETY = "satiety";

	private const string ACTIVE_SATIETY = "activeSatiety";

	private const string ACTIVE_SELECT = "isSelect";

	private const string ACTIVE_EMPTY = "activeEmpty";

	private LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	private GameObjectBinderWrapBool m_activeSatiety;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeEmpty;

	private const string MODULE_CELL_ITEM = "cellItem";

	private const string CELL_RECT = "cellRect";

	private RectTransform m_cellRect;

	private CellSatietyBagItemParams m_data;

	private CellIconBag m_cellIconBag;

	public Action<CellSatietyBagItemParams> OnClickItemCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("satiety", bind);
		m_activeSatiety = new GameObjectBinderWrapBool("activeSatiety", bind);
		m_activeSelect = new GameObjectBinderWrapBool("isSelect", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_cellRect = bind.GetComponent<RectTransform>("cellRect");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_cellIconBag = AddModule<CellIconBag, GameObject>(this, bind.GetComponent<RectTransform>("cellItem").gameObject);
		m_activeSelect.Value = false;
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
		m_activeSatiety.Value = false;
		m_txtSatiety.Value = "";
		m_activeEmpty.Value = true;
	}

	protected void RefreshContent()
	{
		m_activeEmpty.Value = false;
		m_activeSatiety.Value = true;
		int satietyScore = m_data.satietyScore;
		long num = 0L;
		if (!m_data.isDisableBuff)
		{
			int foodBuffAdded = StoreManager.GetStore<HomeStore>().satietyModule.GetFoodBuffAdded();
			if (foodBuffAdded > 0)
			{
				num = Math.Max(1, satietyScore * foodBuffAdded / 10000);
			}
		}
		m_txtSatiety.Value = $"+{satietyScore + num}";
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", m_data.itemNum);
		luaTable.Set("noTip", value: true);
		Action<LuaTable> value = OnClickBagItem;
		luaTable.Set("callback", value);
		m_cellIconBag.scriptObject.DoAction("setGeneralContent", (uint)m_data.itemType, (uint)m_data.itemId, luaTable);
		m_activeSelect.Value = false;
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

	public void ChangeSelect(bool isSelect)
	{
		m_activeSelect.Value = isSelect;
	}

	public int GetItemId()
	{
		if (m_data == null)
		{
			return -1;
		}
		return m_data.itemId;
	}
}
