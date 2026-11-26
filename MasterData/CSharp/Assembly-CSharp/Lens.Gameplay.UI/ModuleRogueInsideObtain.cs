using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleRogueInsideObtain : UIModule
{
	public class Const
	{
		public const string TXT_TITLE_GET = "txt_title_get";

		public const string TXT_TITLE_LOSE = "txt_title_lose";

		public const string GO_CARDOBJECTS = "go_cardObjects";

		public const string GO_DRAGONOBJECTS = "go_dragonObjects";

		public const string GO_CURRENCYITEM = "go_currencyItem";

		public const string LIST_CARDOBJECTS = "list_cardObjects";

		public const string LIST_DRAGONOBJECTS = "list_dragonObjects";

		public const string LIST_CURRENCYITEM = "list_currencyItem";

		public const string CURRENCYBG = "currencyBg";

		public const string LISTCARPOBJECTS = "listCardObjects";

		public const string LISTDRAGONOBJECTS = "listDragonObjects";

		public const string EFFECT_SYSTEM = "effect_system";
	}

	private LTextMeshProUGUI txt_title_get;

	private LTextMeshProUGUI txt_title_lose;

	private Dictionary<string, GameObject> m_GoDic;

	private PageRogueInsideGetItems m_Params;

	private TableComponent<CellRogueInsideCarpItem> m_RogueCarpItemLst;

	private TableComponent<CellRogueInsideDragonItem> m_RogueDragonItemLst;

	private TableComponent<CellIconBag> m_BagLst;

	private LScrollView m_carpView;

	private LScrollView m_dragonView;

	private LList m_carpLst;

	private LList m_dragonLst;

	private LList m_list_Currency;

	private ParticleSystem m_effectSystem;

	private List<int> dragonList;

	private ERogueItemType m_itemType;

	private bool m_isItemAdd;

	public override void Created()
	{
		txt_title_get = bind.GetComponent<LTextMeshProUGUI>("txt_title_get");
		txt_title_lose = bind.GetComponent<LTextMeshProUGUI>("txt_title_lose");
		m_effectSystem = bind.GetComponent<ParticleSystem>("effect_system");
		m_carpView = bind.GetComponent<LScrollView>("listCardObjects");
		m_dragonView = bind.GetComponent<LScrollView>("listDragonObjects");
		m_GoDic = new Dictionary<string, GameObject>();
		m_GoDic.Add("go_cardObjects", bind.GetComponent<RectTransform>("go_cardObjects").gameObject);
		m_GoDic.Add("go_dragonObjects", bind.GetComponent<RectTransform>("go_dragonObjects").gameObject);
		m_GoDic.Add("go_currencyItem", bind.GetComponent<RectTransform>("go_currencyItem").gameObject);
		m_GoDic.Add("currencyBg", bind.GetComponent<RectTransform>("currencyBg").gameObject);
		m_carpLst = bind.GetComponent<LList>("list_cardObjects");
		m_dragonLst = bind.GetComponent<LList>("list_dragonObjects");
		m_list_Currency = bind.GetComponent<LList>("list_currencyItem");
		LList carpLst = m_carpLst;
		carpLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(carpLst.onAddHandler, new Action<GameObject, int, bool>(OnCardListAddCell));
		LList dragonLst = m_dragonLst;
		dragonLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(dragonLst.onAddHandler, new Action<GameObject, int, bool>(OnDragonListAddCell));
		LList list_Currency = m_list_Currency;
		list_Currency.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list_Currency.onAddHandler, new Action<GameObject, int, bool>(OnCurrencyListAddCell));
		m_RogueCarpItemLst = AddComponent<TableComponent<CellRogueInsideCarpItem>>();
		m_RogueDragonItemLst = AddComponent<TableComponent<CellRogueInsideDragonItem>>();
		m_BagLst = AddComponent<TableComponent<CellIconBag>>();
	}

	public void InitModule(UIOptions options)
	{
		if (options is PageRogueInsideGetItems pageRogueInsideGetItems)
		{
			m_Params = pageRogueInsideGetItems;
		}
		m_itemType = m_Params.m_itemsType;
		m_isItemAdd = m_Params.is_Add;
		int count = m_Params.m_idLst.Count;
		m_GoDic.get_Item("go_cardObjects").SetActive(m_itemType == ERogueItemType.CarpItem);
		m_GoDic.get_Item("go_dragonObjects").SetActive(m_itemType == ERogueItemType.DragonItem);
		if (m_itemType == ERogueItemType.CurrencyItem && m_effectSystem != null)
		{
			m_effectSystem.Play();
		}
		m_GoDic.get_Item("go_currencyItem").SetActive(m_itemType == ERogueItemType.CurrencyItem);
		m_GoDic.get_Item("currencyBg").SetActive(m_itemType == ERogueItemType.CurrencyItem);
		txt_title_get.gameObject.SetActive(m_isItemAdd);
		txt_title_lose.gameObject.SetActive(!m_isItemAdd);
		if (m_itemType == ERogueItemType.CarpItem)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Gain_StardWill");
			if (m_isItemAdd)
			{
				txt_title_get.text = TDWordsTable.GetValue("ui_rogue_get_carp");
			}
			else
			{
				txt_title_lose.text = TDWordsTable.GetValue("ui_rogue_lose_carp");
			}
			m_carpLst.totalCount = count;
			m_carpLst.ReloadData();
			if (count > 3)
			{
				m_carpView.enabled = true;
			}
		}
		else if (m_itemType == ERogueItemType.DragonItem)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_Gain");
			if (m_isItemAdd)
			{
				txt_title_get.text = TDWordsTable.GetValue("ui_rogue_get_dragon");
			}
			else
			{
				txt_title_lose.text = TDWordsTable.GetValue("ui_rogue_lose_dragon");
			}
			m_dragonLst.totalCount = count;
			m_dragonLst.ReloadData();
			if (count > 3)
			{
				m_dragonView.enabled = true;
			}
		}
		else if (m_itemType == ERogueItemType.CurrencyItem)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Gain_Stardust");
			if (m_isItemAdd)
			{
				txt_title_get.text = TDWordsTable.GetValue("ui_rogue_get_coin");
			}
			else
			{
				txt_title_lose.text = TDWordsTable.GetValue("ui_rogue_lose_coin");
			}
			m_list_Currency.totalCount = count;
			m_list_Currency.ReloadData();
		}
	}

	public void Refresh()
	{
	}

	private void OnCardListAddCell(GameObject go, int index, bool isAnim)
	{
		m_RogueCarpItemLst.Spawn(go, index).SetCarpId(m_Params.m_idLst.get_Item(index), isSelectFlag: false, m_isItemAdd);
	}

	private void OnDragonListAddCell(GameObject go, int index, bool isAnim)
	{
		m_RogueDragonItemLst.Spawn(go, index).SetDragonID(m_Params.m_idLst.get_Item(index), is_SelectFlag: false, m_isItemAdd);
	}

	private void OnCurrencyListAddCell(GameObject go, int index, bool isAnim)
	{
		CellIconBag cellIconBag = m_BagLst.Spawn(go, index);
		int itemType = 10;
		int itemId = m_Params.m_idLst.get_Item(index);
		int value = m_Params.m_numLst.get_Item(index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		int currencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		Action value2 = () =>
		{
			LuaShitManager.GetTable("L_ItemTplManager").DoAction("showInfoTipRogueInside", itemType, itemId, t3: true, currencyNum);
		};
		Action value3 = () =>
		{
			LuaShitManager.GetTable("L_ItemTplManager").DoAction("showInfoTipRogueInside", itemType, itemId, t3: true, currencyNum);
		};
		luaTable.Set("itemNum", value);
		luaTable.Set("callback", value2);
		luaTable.Set("longPressCallback", value3);
		cellIconBag.scriptObject.DoAction("setGeneralContent", itemType, itemId, luaTable);
		luaTable.Dispose();
	}

	public override void OnClose()
	{
		LList carpLst = m_carpLst;
		carpLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(carpLst.onAddHandler, new Action<GameObject, int, bool>(OnCardListAddCell));
		LList dragonLst = m_dragonLst;
		dragonLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(dragonLst.onAddHandler, new Action<GameObject, int, bool>(OnDragonListAddCell));
		LList list_Currency = m_list_Currency;
		list_Currency.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_Currency.onAddHandler, new Action<GameObject, int, bool>(OnCurrencyListAddCell));
	}
}
