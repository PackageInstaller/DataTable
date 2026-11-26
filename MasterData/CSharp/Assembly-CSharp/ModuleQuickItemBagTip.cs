using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;

public class ModuleQuickItemBagTip : UIModule
{
	private LImage m_bgImg;

	private LTextMeshProUGUI m_itemNameText;

	private LTextMeshProUGUI m_itemNumText;

	private LImage m_iconImg;

	private LImage m_iconFilterImg;

	private LList m_starList;

	private LList m_cellBagTagList;

	private TableComponent<CellBagTag> m_cellBagTagTableComponent;

	private LTextMeshProUGUI m_descText;

	private LTextMeshProUGUI m_specialDescText;

	private LList m_cellItemAccessList;

	private TableComponent<CellItemAccess> m_cellItemAccessTableComponent;

	private LButton m_clickBtn;

	private LTextMeshProUGUI m_clickBtnText;

	private const int ItemAccessSystemId = 71;

	private RectTransform m_moduleRectTrans;

	private int m_itemId;

	private TDCommonItem m_tdCommonItem;

	private void InitBindComponents()
	{
		m_bgImg = bind.GetComponent<LImage>("bgImg");
		m_itemNameText = bind.GetComponent<LTextMeshProUGUI>("itemNameText");
		m_itemNumText = bind.GetComponent<LTextMeshProUGUI>("itemNumText");
		m_iconImg = bind.GetComponent<LImage>("iconImg");
		m_iconFilterImg = bind.GetComponent<LImage>("iconFilterImg");
		m_starList = bind.GetComponent<LList>("starList");
		m_starList.SetNeedClearCache(isNeedClearCache: false);
		m_cellBagTagList = bind.GetComponent<LList>("cellBagTagList");
		LList cellBagTagList = m_cellBagTagList;
		cellBagTagList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(cellBagTagList.onAddHandler, new Action<GameObject, int, bool>(OnAddCellBagTag));
		m_cellBagTagTableComponent = AddComponent<TableComponent<CellBagTag>>();
		m_descText = bind.GetComponent<LTextMeshProUGUI>("descText");
		m_specialDescText = bind.GetComponent<LTextMeshProUGUI>("specialDescText");
		m_cellItemAccessList = bind.GetComponent<LList>("cellItemAccessList");
		LList cellItemAccessList = m_cellItemAccessList;
		cellItemAccessList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(cellItemAccessList.onAddHandler, new Action<GameObject, int, bool>(OnAddCellItemAccess));
		m_cellItemAccessTableComponent = AddComponent<TableComponent<CellItemAccess>>();
		m_clickBtn = bind.GetComponent<LButton>("clickBtn");
		m_clickBtn.onClick.AddListener(OnClickBtn);
		m_clickBtnText = bind.GetComponent<LTextMeshProUGUI>("clickBtnText");
	}

	private void DisposeBindComponents()
	{
		m_bgImg = null;
		m_itemNameText = null;
		m_itemNumText = null;
		m_iconImg = null;
		m_iconFilterImg = null;
		m_starList = null;
		m_cellBagTagList = null;
		m_cellBagTagTableComponent = null;
		m_descText = null;
		m_specialDescText = null;
		m_cellItemAccessList = null;
		m_cellItemAccessTableComponent = null;
		m_clickBtn?.onClick.RemoveAllListeners();
		m_clickBtn = null;
		m_clickBtnText = null;
	}

	private void InitFields()
	{
		m_moduleRectTrans = gameObject.GetComponent<RectTransform>();
		m_itemId = -1;
		m_tdCommonItem = default;
	}

	private void DisposeFields()
	{
		m_moduleRectTrans = null;
		m_itemId = -1;
		m_tdCommonItem = default;
	}

	public override void Created()
	{
		InitBindComponents();
		InitFields();
		RegisterEvents();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		DisposeBindComponents();
		DisposeFields();
		UnRegisterEvents();
	}

	public void SetTipVisible(bool isVisible)
	{
		m_moduleRectTrans.gameObject.SetActive(isVisible);
	}

	public void SetItemId(int itemId)
	{
		if (itemId == -1)
		{
			m_itemId = -1;
			m_tdCommonItem = default;
			SetTipVisible(isVisible: false);
		}
		else if (itemId == m_itemId)
		{
			RefreshNum();
			RefreshClickBtn();
		}
		else
		{
			m_itemId = itemId;
			m_tdCommonItem = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
			RefreshItemInfo();
			RefreshClickBtn();
		}
	}

	private void RefreshItemInfo()
	{
		SetTipVisible(isVisible: true);
		m_itemNameText.text = m_tdCommonItem.name.value;
		RefreshNum();
		LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", 3, m_itemId);
		m_iconImg.LoadSprite(luaTable.Get<string>("icon"));
		m_iconFilterImg.LoadSprite((m_tdCommonItem.filterIcon.Length != 0) ? m_tdCommonItem.filterIcon[0] : "");
		m_starList.totalCount = AzurWorld.ItemMgr.GetItemShowStarNum(3, m_itemId);
		m_starList.ReloadData();
		string path = $"UI/Texture/Bag/tex_bag_rarity_tips_bg_{m_tdCommonItem.rarity}.png";
		m_bgImg.LoadSprite(path, isAtlas: false);
		m_cellBagTagList.totalCount = m_tdCommonItem.tag.Count;
		m_cellBagTagList.ReloadData();
		m_descText.text = m_tdCommonItem.desc.value;
		m_specialDescText.text = m_tdCommonItem.specialDesc.value;
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71))
		{
			m_cellItemAccessList.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			List<int> wayList = m_tdCommonItem.GetWayList();
			m_cellItemAccessList.totalCount = wayList?.Count ?? 0;
			m_cellItemAccessList.ReloadData();
		}
		else
		{
			m_cellItemAccessList.GetComponent<RectTransform>().localScale = new Vector3(0f, 0f, 0f);
		}
	}

	private void RefreshNum()
	{
		m_itemNumText.text = AzurWorld.BagMgr.getItemNumByItemId(m_itemId).ToString();
	}

	private void OnAddCellBagTag(GameObject go, int index, bool isAnim)
	{
		CellBagTag cellBagTag = m_cellBagTagTableComponent.Spawn(go, index);
		string value = m_tdCommonItem.tag.get_Item(index).value;
		cellBagTag.SetTagText(value);
	}

	private void OnAddCellItemAccess(GameObject go, int index, bool isAnim)
	{
		CellItemAccess cellItemAccess = m_cellItemAccessTableComponent.Spawn(go, index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemId", m_itemId);
		luaTable.Set("itemType", 3);
		List<int> wayList = m_tdCommonItem.GetWayList();
		List<LangString> wayDescList = m_tdCommonItem.GetWayDescList();
		luaTable.Set("systemId", wayList.get_Item(index));
		luaTable.Set("txt_access", (wayDescList != null && index < wayDescList.Count) ? wayDescList.get_Item(index).value : string.Empty);
		cellItemAccess.SetDataContent(luaTable);
	}

	private void RefreshClickBtn()
	{
		if (!AzurWorld.BagMgr.IsItemInQuickItemBar(m_itemId))
		{
			m_clickBtnText.text = TDWordsTable.GetValue("ui_quickItemBagTip_btn_1");
		}
		else
		{
			m_clickBtnText.text = TDWordsTable.GetValue("ui_quickItemBagTip_btn_2");
		}
	}

	private void RegisterEvents()
	{
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.ShortcutDataSync, OnShortcutDataSync);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.ShortcutDataSync, OnShortcutDataSync);
	}

	private void OnShortcutDataSync(EBagEvent eBagEvent, VarList varList)
	{
		RefreshClickBtn();
	}

	public void OnClickBtn()
	{
		if (AzurWorld.BagMgr.IsItemInQuickItemBar(m_itemId))
		{
			int quickItemBarShortcutByItemId = AzurWorld.BagMgr.GetQuickItemBarShortcutByItemId(m_itemId);
			AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Withdraw");
			AzurWorld.BagMgr.req_removeShortcutItem(quickItemBarShortcutByItemId, m_itemId);
			return;
		}
		int firstEmptyQuickItemBarShortcut = AzurWorld.BagMgr.GetFirstEmptyQuickItemBarShortcut();
		if (firstEmptyQuickItemBarShortcut == -1)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_notice_quickItemBar_full"));
			return;
		}
		AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Store");
		AzurWorld.BagMgr.req_addShortcutItem(m_itemId, firstEmptyQuickItemBarShortcut);
	}
}
