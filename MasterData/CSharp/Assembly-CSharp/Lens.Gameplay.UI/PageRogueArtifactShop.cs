using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueArtifactShop")]
public class PageRogueArtifactShop : Page, IEscSystem, IUISystem
{
	public class CellTopTabItem : UIModule
	{
		private const string IMG_ICON = "img_icon";

		private const string IMG_ALL = "img_all";

		private const string TXT_UNIVERSAL = "txt_Universal";

		private const string IMG_ICONSELECT = "img_iconSelect";

		private const string IMG_ALLSELECT = "img_allSelect";

		private const string TXT_UNIVERSALSELECT = "txt_UniversalSelect";

		private const string CELL_TAB_ITEM = "cellRogueCommonTabItem";

		private const string IMG_LINE = "img_line";

		private LImage m_imgIcon;

		private LImage m_imgIconSelect;

		private GameObject m_imgAll;

		private GameObject m_txtUniversal;

		private GameObject m_imgLine;

		private GameObject m_imgAllSelect;

		private GameObject m_txtUniversalSelect;

		private LTabItem m_cellTabItem;

		private int m_id;

		private RogueRunTimeData m_rogueRuntimeData => AzurWorld.rogueMgr.rogueRuntimeData;

		public override void Created()
		{
			m_imgIcon = bind.GetComponent<LImage>("img_icon");
			m_imgAll = bind.GetComponent<RectTransform>("img_all").gameObject;
			m_txtUniversal = bind.GetComponent<RectTransform>("txt_Universal").gameObject;
			m_imgLine = bind.GetComponent<RectTransform>("img_line").gameObject;
			m_imgIconSelect = bind.GetComponent<LImage>("img_iconSelect");
			m_imgAllSelect = bind.GetComponent<RectTransform>("img_allSelect").gameObject;
			m_txtUniversalSelect = bind.GetComponent<RectTransform>("txt_UniversalSelect").gameObject;
			m_cellTabItem = bind.GetComponent<LTabItem>("cellRogueCommonTabItem");
		}

		public void SetTabId(int id, bool isShowLine = true)
		{
			m_id = id;
			bool flag = id > 0;
			bool active = id == -1;
			bool active2 = id == 0;
			m_imgIcon.gameObject.SetActive(flag);
			m_imgAll.SetActive(active);
			m_txtUniversal.SetActive(active2);
			m_imgIconSelect.gameObject.SetActive(flag);
			m_imgAllSelect.SetActive(active);
			m_txtUniversalSelect.SetActive(active2);
			m_imgLine.SetActive(isShowLine);
			m_cellTabItem.id = id;
			if (!flag)
			{
				return;
			}
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_id);
			if (data != null)
			{
				int index = 0;
				if (m_rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(m_id))
				{
					index = m_rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(m_id).m_NowLevel - 1;
				}
				string icon = data.GetIcon(index);
				m_imgIcon.LoadSprite(icon);
				m_imgIconSelect.LoadSprite(icon);
			}
		}
	}

	public class ModuleBuyRogueCarpInfo : UIModule
	{
		private const string CARP_NAME = "carp_name";

		private const string CARP_ICON = "carp_icon";

		private const string DRAGON_ICON = "dragon_icon";

		private const string CARP_DESC = "carp_desc";

		private const string BTN_BUY = "btn_buy";

		private const string IMG_CURRENCY = "img_currency";

		private const string ITEM_RARITY = "item_Rarity";

		private const string TXT_COST = "txt_cost";

		private const string MODULE_SELECTNUMGREY = "module_selectNumGrey";

		private const string DRAGONITEM = "DragonItem";

		private LTextMeshProUGUI m_carpName;

		private LTextMeshProUGUI m_carpDesc;

		private LTextMeshProUGUI m_txtCost;

		private LImage m_carpIcon;

		private LImage m_dargonIcon;

		private LImage m_currency;

		private LImage m_itemRarity;

		private LButton m_btnBuy;

		private GameObject m_dragonItem;

		private ModuleSelectNumDarkGrey m_moduleSelectNumDarkGrey;

		private int m_id;

		private string m_SimpleDesc = "";

		private string m_rarityPath = "UI/Atlas/Bag/tex_bag_rarity_tips_w_";

		public Action OnClickBuyCarp;

		public ERogueShopType shopType;

		public override void Created()
		{
			m_moduleSelectNumDarkGrey = AddModule<ModuleSelectNumDarkGrey, GameObject>(this, bind.GetComponent<RectTransform>("module_selectNumGrey").gameObject);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("max", 1);
			luaTable.Set("min", 1);
			luaTable.Set("defaultSelectNum", 1);
			ModuleSelectNumDarkGrey moduleSelectNumDarkGrey = m_moduleSelectNumDarkGrey;
			if (moduleSelectNumDarkGrey != null)
			{
				moduleSelectNumDarkGrey.scriptObject.DoAction("initModule", luaTable);
			}
			m_carpName = bind.GetComponent<LTextMeshProUGUI>("carp_name");
			m_carpDesc = bind.GetComponent<LTextMeshProUGUI>("carp_desc");
			m_txtCost = bind.GetComponent<LTextMeshProUGUI>("txt_cost");
			m_carpIcon = bind.GetComponent<LImage>("carp_icon");
			m_dargonIcon = bind.GetComponent<LImage>("dragon_icon");
			m_currency = bind.GetComponent<LImage>("img_currency");
			m_itemRarity = bind.GetComponent<LImage>("item_Rarity");
			m_btnBuy = bind.GetComponent<LButton>("btn_buy");
			m_dragonItem = bind.GetComponent<RectTransform>("DragonItem").gameObject;
			m_btnBuy.onClick.AddListener(OnClickBuy);
		}

		private void Refresh()
		{
			if (shopType == ERogueShopType.Dragon)
			{
				TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_id);
				if (data != null)
				{
					m_carpName.text = data.name.value;
					m_SimpleDesc = data.simpleDesc.value;
					m_carpDesc.text = m_SimpleDesc;
					m_carpIcon.LoadSprite(data.GetIcon(0));
					m_itemRarity.LoadSprite(m_rarityPath + (data.quality + 1));
					TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.costId);
					if (data2 != null)
					{
						m_currency.LoadSprite(data2.iconSmall[0]);
						m_txtCost.text = Mathf.Floor(data.costNum * AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectShopParams()).ToString();
					}
					m_dragonItem.SetActive(value: false);
				}
			}
			else
			{
				if (shopType != ERogueShopType.Carp)
				{
					return;
				}
				TDRogueCarp data3 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_id);
				if (!(data3 != null))
				{
					return;
				}
				m_carpName.text = data3.name.value;
				m_SimpleDesc = data3.simpleDesc.value;
				m_carpDesc.text = m_SimpleDesc;
				m_carpIcon.LoadSprite(data3.littleicon[0]);
				m_itemRarity.LoadSprite(m_rarityPath + (data3.quality + 1));
				TDCurrency data4 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data3.costId);
				if (data4 != null)
				{
					m_currency.LoadSprite(data4.iconSmall[0]);
					m_txtCost.text = Mathf.Floor(data3.costNum * AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectShopParams()).ToString();
				}
				m_dragonItem.SetActive(data3.type != 0);
				int exclusiveDragon = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.GetExclusiveDragon(data3.type);
				if (exclusiveDragon == 0)
				{
					return;
				}
				TDRogueDragon data5 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(exclusiveDragon);
				if (data5 != null)
				{
					int index = 0;
					if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(exclusiveDragon))
					{
						index = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(exclusiveDragon).m_NowLevel - 1;
					}
					m_dargonIcon.LoadSprite(data5.GetIcon(index));
				}
			}
		}

		public void SetCarpId(int id)
		{
			m_id = id;
			Refresh();
		}

		private void OnClickBuy()
		{
			OnClickBuyCarp?.Invoke();
		}

		public override void OnClose()
		{
			base.OnClose();
			m_btnBuy.onClick.RemoveListener(OnClickBuy);
		}
	}

	public class CellRogueStoreCarp : UIModule
	{
		private const string BTN_ACTIVE = "btn_active";

		private const string BTN_BG = "btnBg";

		private const string BG_QUALITY = "bg_quality";

		private const string IMG_ICON = "img_icon";

		private const string TXT_CARPNAME = "txt_carpName";

		private const string IMG_CURRENCY = "img_currency";

		private const string TXT_COST = "txt_cost";

		private const string SOLDOUTMASK = "soldOutMask";

		private const string DRAGONITEM = "DragonItem";

		private const string IMG_DRAGONICON = "img_dragonIcon";

		private const string ANIM_ROGUESTORECARP = "anim_rogueStoreCarp";

		private const string LIST_STAR = "list_spiritronStar";

		private LTextMeshProUGUI m_carpName;

		private LTextMeshProUGUI m_txtCost;

		private LImage m_carpIcon;

		private LImage m_dargonIcon;

		private LImage m_currency;

		private LImage m_itemQuality;

		private LButton m_btnBg;

		private GameObject m_btnActive;

		private GameObject m_dragonItem;

		private GameObject m_soldOutMask;

		private Animation m_anim;

		private LList m_listStar;

		public Action<int> OnClickCallBack;

		private int m_id;

		private string m_rarityPath = "UI/Atlas/ShopPage/tex_npcshop_icon_rarity";

		private bool m_isBuy;

		private ERogueShopType m_shopType;

		public int id => m_id;

		public override void Created()
		{
			m_carpName = bind.GetComponent<LTextMeshProUGUI>("txt_carpName");
			m_txtCost = bind.GetComponent<LTextMeshProUGUI>("txt_cost");
			m_carpIcon = bind.GetComponent<LImage>("img_icon");
			m_dargonIcon = bind.GetComponent<LImage>("img_dragonIcon");
			m_currency = bind.GetComponent<LImage>("img_currency");
			m_itemQuality = bind.GetComponent<LImage>("bg_quality");
			m_btnBg = bind.GetComponent<LButton>("btnBg");
			m_btnActive = bind.GetComponent<RectTransform>("btn_active").gameObject;
			m_dragonItem = bind.GetComponent<RectTransform>("DragonItem").gameObject;
			m_soldOutMask = bind.GetComponent<RectTransform>("soldOutMask").gameObject;
			m_listStar = bind.GetComponent<LList>("list_spiritronStar");
			m_anim = bind.GetComponent<Animation>("anim_rogueStoreCarp");
			m_btnBg.onClick.AddListener(OnClickSelect);
		}

		private void Refresh()
		{
			if (m_shopType == ERogueShopType.Carp)
			{
				TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_id);
				if (!(data != null))
				{
					return;
				}
				m_carpName.text = data.name.value;
				m_carpIcon.LoadSprite(data.littleicon[0]);
				m_itemQuality.LoadSprite(m_rarityPath + (data.quality + 1));
				TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.costId);
				if (data2 != null)
				{
					m_currency.LoadSprite(data2.iconSmall[0]);
					m_txtCost.text = Mathf.Floor(data.costNum * AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectShopParams()).ToString();
				}
				m_dragonItem.SetActive(data.type != 0);
				int exclusiveDragon = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.GetExclusiveDragon(data.type);
				if (exclusiveDragon != 0)
				{
					TDRogueDragon data3 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(exclusiveDragon);
					if (data3 != null)
					{
						int index = 0;
						if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(exclusiveDragon))
						{
							index = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(exclusiveDragon).m_NowLevel - 1;
						}
						m_dargonIcon.LoadSprite(data3.GetIcon(index));
					}
				}
				m_listStar.totalCount = data.quality + 2;
				m_listStar.ReloadData();
			}
			else
			{
				if (m_shopType != ERogueShopType.Dragon)
				{
					return;
				}
				TDRogueDragon data4 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_id);
				if (data4 != null)
				{
					m_carpName.text = data4.name.value;
					m_carpIcon.LoadSprite(data4.GetIcon(0));
					m_itemQuality.LoadSprite(m_rarityPath + (data4.quality + 1));
					TDCurrency data5 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data4.costId);
					if (data5 != null)
					{
						m_currency.LoadSprite(data5.iconSmall[0]);
						m_txtCost.text = Mathf.Floor(data4.costNum * AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectShopParams()).ToString();
					}
					m_dragonItem.SetActive(value: false);
					m_listStar.totalCount = data4.quality + 2;
					m_listStar.ReloadData();
				}
			}
		}

		public void IsBuyCarp(bool isBuy)
		{
			m_isBuy = isBuy;
			m_soldOutMask.SetActive(isBuy);
		}

		public void SetShopType(ERogueShopType m_shopType)
		{
			this.m_shopType = m_shopType;
		}

		public void SetCarpId(int id)
		{
			m_id = id;
			Refresh();
		}

		public void ShowBtnActive(bool isActive)
		{
			m_btnActive.SetActive(isActive);
		}

		private void OnClickSelect()
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Shop_Goods_Choose");
			if (m_isBuy)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("msg_pageshop_goodssoldout"));
				return;
			}
			ShowBtnActive(isActive: true);
			OnClickCallBack?.Invoke(m_id);
		}

		public void OnPlayShow()
		{
			m_anim.Play("anim_shop_cell_item_show");
		}

		public override void OnClose()
		{
			base.OnClose();
			m_btnBg.onClick.RemoveListener(OnClickSelect);
		}
	}

	private const string BTN_CLOSE = "btn_close";

	private const string GO_PURCHASE = "go_purchase";

	private const string SHOP_ICON = "shop_Icon";

	private const string SHOP_NAME = "shop_Name";

	private const string LIST_CARPITEM = "list_carpItem";

	private const string MODULE_ROGUECOMMONTABLIST = "moduleRogueCommonTabList";

	private const string MODULE_BUYROGUECARPINFO = "moduleBuyRogueCarpInfo";

	private const string TAB_GROUP = "tabGroup";

	private const string MODULE_CURRENCY = "moduleCurrency";

	private const string LIST_DRAGON = "list_Dragon";

	private const string HORIZONLST = "horizonLst";

	private const string VOLUME = "Volume";

	private const string BTN_DRAGON = "btn_dragon";

	private const string MODULE_ROGUECOST_REFRESH = "moduleRogueCostRefresh";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LButtonBinderWrap<UnityAction> m_btnDragon;

	private GameObjectBinderWrapBool m_purchase;

	private ModuleCurrency m_moduleCurrency;

	private LList m_tabList;

	private LGridView m_listItem;

	private LList m_listDragonActivation;

	private RectTransform m_dragonActivation;

	private HorizontalLayoutGroup m_dragoonActivationLayout;

	private RectTransform m_horizonLst;

	private LTabGroup m_tabGroup;

	private ModuleBuyRogueCarpInfo m_moduleBuyRogueCarpInfo;

	private GameObject m_Volume;

	private LScrollView m_tabView;

	private ModuleRogueCostRefresh m_moduleRogueCostRefresh;

	private CellRogueAttr m_curItemAttr;

	private TableComponent<CellTopTabItem> tableCellTopTab;

	private TableComponent<CellRogueStoreCarp> tableCellRogueCarp;

	private TableComponent<CellRogueInsideActivation> tableCellDragonItem;

	private List<int> m_dragons = new List<int>();

	private EntityHandle m_WorldEntityHandle;

	private const int ALL_TYPE_ID = -1;

	private Dictionary<int, List<int>> m_shopTypeLookup;

	private HashSet<int> m_soldOut;

	private int m_selectShopId;

	private bool m_IsShowPlay;

	private int m_refreshCount;

	private int m_maxCount;

	private int m_currencyNum;

	private int m_wordNpcId = -1;

	private UINPCLightModule npcLight;

	private ERogueShopType m_shopType;

	private int selectShopId
	{
		get
		{
			return m_selectShopId;
		}
		set
		{
			if (m_selectShopId == value)
			{
				return;
			}
			m_selectShopId = value;
			if (m_shopType != ERogueShopType.Dragon)
			{
				return;
			}
			m_dragons.Clear();
			foreach (int dragon in m_rogueRuntimeData.dragonHolder.dragonList)
			{
				m_dragons.Add(dragon);
			}
			m_dragons.Sort(SortBottomDragonList);
			if (m_selectShopId != 0 && !m_dragons.Contains(m_selectShopId))
			{
				m_dragons.Insert(0, m_selectShopId);
			}
			m_listDragonActivation.totalCount = m_dragons.Count;
			m_listDragonActivation.ReloadData();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_dragonActivation);
		}
	}

	private RogueRunTimeData m_rogueRuntimeData => AzurWorld.rogueMgr.rogueRuntimeData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_btnDragon = new LButtonBinderWrap<UnityAction>("btn_dragon", bind);
		m_purchase = new GameObjectBinderWrapBool("go_purchase", bind);
	}

	public override void Created()
	{
		m_moduleCurrency = AddModule<ModuleCurrency, GameObject>(this, bind.GetComponent<UIBinding>("moduleCurrency").gameObject);
		m_moduleRogueCostRefresh = AddModule<ModuleRogueCostRefresh, GameObject>(this, bind.GetComponent<UIBinding>("moduleRogueCostRefresh").gameObject);
		m_moduleBuyRogueCarpInfo = AddModule<ModuleBuyRogueCarpInfo, GameObject>(this, bind.GetComponent<UIBinding>("moduleBuyRogueCarpInfo").gameObject);
		m_curItemAttr = AddModule<CellRogueAttr, GameObject>(this, bind.GetComponent<UIBinding>("cellRogueAttr").gameObject);
		m_moduleBuyRogueCarpInfo.OnClickBuyCarp = OnClickConfirm;
		m_tabList = bind.GetComponent<LList>("moduleRogueCommonTabList");
		m_listItem = bind.GetComponent<LGridView>("list_carpItem");
		m_tabView = bind.GetComponent<LScrollView>("tabView");
		m_listDragonActivation = bind.GetComponent<LList>("list_Dragon");
		m_dragonActivation = m_listDragonActivation.gameObject.GetComponent<RectTransform>();
		m_dragoonActivationLayout = m_listDragonActivation.gameObject.GetComponent<HorizontalLayoutGroup>();
		m_horizonLst = bind.GetComponent<RectTransform>("horizonLst");
		m_tabGroup = bind.GetComponent<LTabGroup>("tabGroup");
		m_Volume = bind.GetComponent<Transform>("Volume").gameObject;
		tableCellTopTab = AddComponent<TableComponent<CellTopTabItem>>();
		tableCellRogueCarp = AddComponent<TableComponent<CellRogueStoreCarp>>();
		tableCellDragonItem = AddComponent<TableComponent<CellRogueInsideActivation>>();
		m_btnDragon.Add = OnOpenDragon;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Shop_Enter");
		m_tabGroup.onSelectTab += OnSelectTabItem;
		LList tabList = m_tabList;
		tabList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(tabList.onAddHandler, new Action<GameObject, int, bool>(OnAddTypeItem));
		LGridView listItem = m_listItem;
		listItem.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listItem.cellOnUseDelegate, new CellOnUseDelegate(OnAddListItem));
		LList listDragonActivation = m_listDragonActivation;
		listDragonActivation.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDragonActivation.onAddHandler, new Action<GameObject, int, bool>(OnAddDragonItem));
		m_btnClose.Add = CloseName;
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RefreshCarpsInfo, OnArtifactHolderRefresh);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RefreshDragonsInfo, OnArtifactHolderRefresh);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueInsideRefreshCount, RefreshRefreshCount);
		RefreshCurrencyUpdate();
		GameObject gameObject = m_WorldEntityHandle?.GetEntity<WorldEntity>()?.model.gameObject;
		if (gameObject != null)
		{
			npcLight = UINPCLightModule.CreateLight(gameObject);
		}
		OnRefreshPage(isRefresh: false);
		OnRefreshCount();
	}

	public void OnRefreshPage(bool isRefresh = true)
	{
		OnRefreshView(isRefresh);
	}

	private void OnRefreshCount()
	{
		bool effectTypeRefresh = AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectTypeRefresh(1);
		m_moduleRogueCostRefresh?.SetActive(isActive: false);
		if (!effectTypeRefresh || m_shopType != ERogueShopType.Carp)
		{
			return;
		}
		RogueRoom curRogueRoom = AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom();
		RefreshData refreshData = null;
		int num = 0;
		if (curRogueRoom.curRefreshData != null)
		{
			foreach (RefreshData curRefreshDatum in curRogueRoom.curRefreshData)
			{
				if (curRefreshDatum.type == RogueSelectionType.RstShop)
				{
					refreshData = curRefreshDatum;
					break;
				}
			}
		}
		if (refreshData != null && refreshData.infos.Count > 0)
		{
			num = (int)refreshData.infos.get_Item(0).times;
		}
		m_maxCount = AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectTypeRefreshCount(1);
		m_moduleRogueCostRefresh?.SetActive(isActive: true);
		m_refreshCount = m_maxCount - num;
		IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.ROGUE_SHOP_REFRESH_PRICE);
		int num2 = m_maxCount - m_refreshCount;
		if (readOnlyList != null)
		{
			int count = readOnlyList.Count;
			if (count > num2)
			{
				m_currencyNum = readOnlyList.get_Item(num2);
			}
			else
			{
				m_currencyNum = readOnlyList.get_Item(count - 1);
			}
		}
		if (options is PageRogueArtifactShopParams pageRogueArtifactShopParams)
		{
			m_moduleRogueCostRefresh?.InitModule(m_maxCount, m_refreshCount, m_currencyNum, RogueSelectionType.RstShop, pageRogueArtifactShopParams.npcId, pageRogueArtifactShopParams.worldMapId);
		}
		else
		{
			m_moduleRogueCostRefresh?.InitModule(m_maxCount, m_refreshCount, m_currencyNum, RogueSelectionType.RstShop);
		}
	}

	private void OnRefreshView(bool isRefresh)
	{
		m_soldOut = new HashSet<int>();
		selectShopId = 0;
		if (options is PageRogueArtifactShopParams pageRogueArtifactShopParams)
		{
			m_shopTypeLookup = new Dictionary<int, List<int>> { 
			{
				-1,
				new List<int>()
			} };
			m_shopType = pageRogueArtifactShopParams.shopType;
			m_moduleBuyRogueCarpInfo.shopType = m_shopType;
			if (pageRogueArtifactShopParams.productIds != null)
			{
				List<int> list = new List<int>(pageRogueArtifactShopParams.productIds.Length);
				for (int i = 0; i < pageRogueArtifactShopParams.productIds.Length; i++)
				{
					int item = (int)pageRogueArtifactShopParams.productIds[i];
					list.Add(item);
				}
				list.Sort();
				foreach (int item2 in list)
				{
					if (m_shopType == ERogueShopType.Carp)
					{
						TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(item2);
						if (data != default(TDRogueCarp))
						{
							if (!m_shopTypeLookup.TryGetValue(data.type, out var value))
							{
								value = new List<int>();
								m_shopTypeLookup.set_Item(data.type, value);
							}
							value.Add(item2);
							m_shopTypeLookup.get_Item(-1).Add(item2);
						}
					}
					else if (m_shopType == ERogueShopType.Dragon && TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(item2) != default(TDRogueDragon))
					{
						m_shopTypeLookup.get_Item(-1).Add(item2);
					}
				}
			}
			if (pageRogueArtifactShopParams.productBuys != null)
			{
				for (int j = 0; j < pageRogueArtifactShopParams.productBuys.Length; j++)
				{
					m_soldOut.Add((int)pageRogueArtifactShopParams.productBuys[j]);
				}
			}
			if (m_wordNpcId == -1)
			{
				m_wordNpcId = pageRogueArtifactShopParams.worldMapId;
				ShowCameraNpc(isShow: true, pageRogueArtifactShopParams.worldMapId);
			}
		}
		SortShopList();
		m_dragons.Clear();
		foreach (int dragon in m_rogueRuntimeData.dragonHolder.dragonList)
		{
			m_dragons.Add(dragon);
		}
		if (m_shopTypeLookup.Count > 4)
		{
			m_tabView.enabled = true;
		}
		if (m_shopType == ERogueShopType.Carp)
		{
			m_tabList.totalCount = m_shopTypeLookup.Count;
			m_tabList.ReloadData();
			if (isRefresh)
			{
				OnSelectByIdItem(-1);
			}
			else
			{
				m_tabGroup.SelectItemById(-1);
			}
		}
		else if (m_shopType == ERogueShopType.Dragon)
		{
			m_tabList.totalCount = 0;
			List<int> list2 = m_shopTypeLookup.get_Item(-1);
			OnClickListItem(list2.get_Item(0));
			m_listItem.totalCount = list2.Count;
			m_listItem.ReloadData();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_IsShowPlay)
		{
			foreach (KeyValuePair<GameObject, CellRogueStoreCarp> cell in tableCellRogueCarp.GetCells())
			{
				cell.Value.OnPlayShow();
			}
		}
		m_IsShowPlay = true;
	}

	private void RefreshCurrency(ERogueEvent id, VarList args)
	{
		RefreshCurrencyUpdate();
		OnRefreshCount();
	}

	private void RefreshRefreshCount(ERogueEvent id, VarList args)
	{
		OnRefreshCount();
	}

	private void RefreshCurrencyUpdate()
	{
		int rogueCurrencyId = m_rogueRuntimeData.currencyData.rogueCurrencyId;
		int rogueCurrencyNum = m_rogueRuntimeData.currencyData.rogueCurrencyNum;
		if (rogueCurrencyId != 0)
		{
			if (TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(rogueCurrencyId) != null)
			{
				m_moduleCurrency.AddCurrency(rogueCurrencyId, rogueCurrencyNum, isRogueInside: true);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_horizonLst);
		}
	}

	private void CloseName()
	{
		m_Volume.SetActive(value: false);
		UIManager.Close(name);
	}

	public override void OnClose()
	{
		base.OnClose();
		ShowCameraNpc(isShow: false);
		m_tabGroup.onSelectTab -= OnSelectTabItem;
		LList tabList = m_tabList;
		tabList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(tabList.onAddHandler, new Action<GameObject, int, bool>(OnAddTypeItem));
		LGridView listItem = m_listItem;
		listItem.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listItem.cellOnUseDelegate, new CellOnUseDelegate(OnAddListItem));
		LList listDragonActivation = m_listDragonActivation;
		listDragonActivation.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDragonActivation.onAddHandler, new Action<GameObject, int, bool>(OnAddDragonItem));
		m_btnDragon.Remove = OnOpenDragon;
		m_btnClose.Remove = CloseName;
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshCarpsInfo, OnArtifactHolderRefresh);
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshDragonsInfo, OnArtifactHolderRefresh);
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueInsideRefreshCount, RefreshRefreshCount);
		UINPCLightModule.ReleaseLightObj(npcLight);
		OnCloseCallback();
	}

	private void OnOpenDragon()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Click");
		UIManager.Open<PageRogueInsideCheckDragon>();
	}

	private void OnClickConfirm()
	{
		if (selectShopId == 0)
		{
			return;
		}
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(selectShopId);
		float num = 0f;
		if (data != null)
		{
			num = Mathf.Floor(data.costNum * m_rogueRuntimeData.dialogueEvent.GetEffectShopParams());
		}
		if ((float)m_rogueRuntimeData.currencyData.rogueCurrencyNum < num)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Shop_BuyFail");
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_rogue_coin_lack"));
			return;
		}
		AzurWorld.rogueMgr.netReq.ReqRogueLikeBuy((uint)selectShopId, (int error, object obj) =>
		{
			if (error == 0)
			{
				selectShopId = 0;
				SCRogueLikeBuy sCRogueLikeBuy = obj as SCRogueLikeBuy;
				List<int> list = new List<int>();
				if (sCRogueLikeBuy != null && sCRogueLikeBuy.carpIds != null)
				{
					for (int i = 0; i < sCRogueLikeBuy.carpIds.Length; i++)
					{
						m_soldOut.Add((int)sCRogueLikeBuy.carpIds[i]);
						list.Add((int)sCRogueLikeBuy.carpIds[i]);
					}
				}
				SortShopList();
				m_listItem.ReloadData();
				AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RogueArtifactShopBuy, VarList.Get().AddInt(list.get_Item(0)).AddInt(1));
			}
		});
	}

	private void SortShopList()
	{
		foreach (List<int> value in m_shopTypeLookup.Values)
		{
			if (m_shopType == ERogueShopType.Carp)
			{
				value.Sort(SortCarpList);
			}
			else if (m_shopType == ERogueShopType.Dragon)
			{
				value.Sort(SortDragonList);
			}
		}
	}

	private void OnSelectTabItem(LTabItem tabItem)
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Shop_Goods_Switch");
		OnSelectByIdItem(tabItem.id);
	}

	private void OnSelectByIdItem(int id)
	{
		if (m_shopTypeLookup.TryGetValue(id, out var value) && value != null && value.Count > 0)
		{
			selectShopId = 0;
			OnClickListItem(value.get_Item(0));
			m_listItem.totalCount = value.Count;
			m_listItem.ReloadData();
		}
	}

	private void OnAddDragonItem(GameObject go, int index, bool isAnim)
	{
		if (index < 0 || index >= m_dragons.Count)
		{
			return;
		}
		CellRogueInsideActivation cellRogueInsideActivation = tableCellDragonItem.Spawn(go, index);
		cellRogueInsideActivation.SetActivationId(m_dragons.get_Item(index));
		if (selectShopId != 0 && m_shopType == ERogueShopType.Carp)
		{
			cellRogueInsideActivation.HintElement(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(selectShopId).type);
		}
		else if (m_shopType == ERogueShopType.Dragon && m_dragons.Count > 0 && m_dragons.get_Item(index) == selectShopId)
		{
			if (!m_rogueRuntimeData.dragonHolder.HasExisted(selectShopId))
			{
				cellRogueInsideActivation.LoopPlayFirstStar();
			}
			else
			{
				cellRogueInsideActivation.HintElement(0);
			}
		}
		else
		{
			cellRogueInsideActivation.HintElement(0);
		}
	}

	private void OnAddTypeItem(GameObject go, int index, bool isAnim)
	{
		int[] array = m_shopTypeLookup.Keys.ToArray();
		if (index >= 0 && index < array.Length)
		{
			tableCellTopTab.Spawn(go, index).SetTabId(array[index], index < array.Length - 1);
		}
	}

	private void OnAddListItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (m_shopTypeLookup.TryGetValue(m_tabGroup.SelectedId, out var value))
		{
			int id = cell.id;
			if (id >= 0 && id < value.Count)
			{
				int num = value.get_Item(id);
				CellRogueStoreCarp cellRogueStoreCarp = tableCellRogueCarp.Spawn(cell.gameObject, id);
				cellRogueStoreCarp.SetShopType(m_shopType);
				cellRogueStoreCarp.SetCarpId(num);
				cellRogueStoreCarp.IsBuyCarp(m_soldOut.Contains(num));
				cellRogueStoreCarp.ShowBtnActive(num == selectShopId);
				cellRogueStoreCarp.OnClickCallBack = OnClickListItem;
			}
		}
	}

	private void OnClickListItem(int id)
	{
		if (selectShopId != id)
		{
			selectShopId = id;
			m_purchase.Value = true;
			m_moduleBuyRogueCarpInfo.SetCarpId(selectShopId);
			RogueItemBattleAttribute rogueItemBattleAttribute = null;
			if (m_shopType == ERogueShopType.Carp)
			{
				rogueItemBattleAttribute = RogueAttrUtil.GetRogueCarpAttr(id);
			}
			else if (m_shopType == ERogueShopType.Dragon)
			{
				rogueItemBattleAttribute = RogueAttrUtil.GetRogueDragonAttr(id, 0);
			}
			if (rogueItemBattleAttribute != null)
			{
				CellRogueAttrOptions cellRogueAttrOptions = ClassManager.Get<CellRogueAttrOptions>();
				cellRogueAttrOptions.OnReset();
				cellRogueAttrOptions.attrId = rogueItemBattleAttribute.Id;
				if (rogueItemBattleAttribute.isRatio == 0)
				{
					cellRogueAttrOptions.buffValue = rogueItemBattleAttribute.Value.ToString();
				}
				else
				{
					cellRogueAttrOptions.buffValue = (float)rogueItemBattleAttribute.Value / 100f + "%";
				}
				m_curItemAttr?.SetActive(isActive: true);
				m_curItemAttr?.RefreshByData(cellRogueAttrOptions);
			}
			else
			{
				m_curItemAttr?.SetActive(isActive: false);
			}
		}
		else
		{
			selectShopId = 0;
			m_purchase.Value = false;
		}
		foreach (KeyValuePair<GameObject, CellRogueStoreCarp> cell in tableCellRogueCarp.GetCells())
		{
			if (cell.Value.id != selectShopId)
			{
				cell.Value.ShowBtnActive(isActive: false);
			}
		}
		RefreshArtifacth();
	}

	private void OnArtifactHolderRefresh(ERogueEvent id, VarList args)
	{
		m_dragons.Clear();
		foreach (int dragon in m_rogueRuntimeData.dragonHolder.dragonList)
		{
			m_dragons.Add(dragon);
		}
		RefreshArtifacth();
	}

	private void RefreshArtifacth()
	{
		m_dragons.Sort(SortBottomDragonList);
		m_listDragonActivation.totalCount = m_dragons.Count;
		m_listDragonActivation.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_dragonActivation);
	}

	private int SortCarpList(int a, int b)
	{
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(a);
		TDRogueCarp data2 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(b);
		if (data == null || data2 == null)
		{
			return 0;
		}
		bool flag = m_soldOut.Contains(a);
		bool flag2 = m_soldOut.Contains(b);
		if (flag != flag2)
		{
			if (!flag)
			{
				return -1;
			}
			return 1;
		}
		if (data.quality != data2.quality)
		{
			if (data.quality >= data2.quality)
			{
				return -1;
			}
			return 1;
		}
		if (data.id <= data2.id)
		{
			return -1;
		}
		return 1;
	}

	private int SortDragonList(int a, int b)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(a);
		TDRogueDragon data2 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(b);
		if (data == null || data2 == null)
		{
			return 0;
		}
		bool flag = m_soldOut.Contains(a);
		bool flag2 = m_soldOut.Contains(b);
		if (flag != flag2)
		{
			if (!flag)
			{
				return -1;
			}
			return 1;
		}
		if (data.quality != data2.quality)
		{
			if (data.quality >= data2.quality)
			{
				return -1;
			}
			return 1;
		}
		if (data.id <= data2.id)
		{
			return -1;
		}
		return 1;
	}

	private int SortBottomDragonList(int a, int b)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(a);
		TDRogueDragon data2 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(b);
		TDRogueCarp data3 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(selectShopId);
		int num = 0;
		if (data3 != null)
		{
			num = data3.type;
		}
		if (data == null || data2 == null)
		{
			return 0;
		}
		if (data.id == num)
		{
			return -1;
		}
		if (data2.id == num)
		{
			return 1;
		}
		return 0;
	}

	private void ShowCameraNpc(bool isShow, int npcId = 0)
	{
		if ((m_WorldEntityHandle == null || m_WorldEntityHandle.entity == null) && npcId != 0)
		{
			m_WorldEntityHandle = AzurWorld.WorldMapMgr.TryGetEntity(npcId);
		}
		if (isShow)
		{
			LoadVirtualCamera(m_WorldEntityHandle);
		}
		else
		{
			UnloadVirtualCamera(m_WorldEntityHandle);
		}
	}

	private void LoadVirtualCamera(EntityHandle worldEntityHandle)
	{
		if (worldEntityHandle?.GetEntity<WorldEntity>() != null)
		{
			worldEntityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
			CameraManager.ActivateTactics(ECameraType.Customize, CinemachineBlendDefinition.Style.EaseIn, 1000);
			(CameraManager.GetTactics(ECameraType.Customize) as CustomizeCameraTacticsManager)?.SetNpcData(worldEntityHandle.GetEntity<WorldEntity>().GetTransform(), new Vector3(0.6f, 0.7f, -1.6f), 174f, -0.3f, isHorizontal: true);
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: false, "PageRogueArtifactShop");
		}
	}

	private void UnloadVirtualCamera(EntityHandle worldEntityHandle)
	{
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom, 1000);
		CameraManager.DeactivateTactics(ECameraType.Customize);
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "PageRogueArtifactShop");
		if (worldEntityHandle?.GetEntity<WorldEntity>() != null)
		{
			worldEntityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
		}
	}

	public void OnEsc()
	{
		CloseName();
	}
}
