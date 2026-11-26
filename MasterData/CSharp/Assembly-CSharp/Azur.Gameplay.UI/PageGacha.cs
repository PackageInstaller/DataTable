using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageGacha")]
public class PageGacha : Page, ICheckable, ITopBarRefreshable
{
	protected const string ON_SELECT_TAB_GACHA_GROUP = "ON_SELECT_TAB_GACHA_GROUP";

	protected const string LIST_TAB_GACHA_GROUP = "LIST_TAB_GACHA_GROUP";

	protected const string MODULE_GACHA_POOL = "module_gachaPool";

	protected const string TAB_GACHA_GROUP = "tab_gachaGroup";

	protected const string BTN_SHOP = "btn_shop";

	protected const string SC_TABS = "sc_tabs";

	protected const string MODULE_NAME = "module_name";

	protected const string BTN_GIFT_PACK = "btn_giftPack";

	protected const string GO_GIFT_PACK = "go_giftPack";

	protected const string BTN_CHOOSE_UP = "btn_chooseUp";

	protected const string GO_CHOOSE_UP = "go_chooseUp";

	protected const string MODULE_MODULE_GACHA_GM_INFO_PRINTER = "module_moduleGachaGMInfoPrinter";

	protected const string CELL_SHOP_TAG = "cellShopTag";

	protected const string IMG_GIFT_PACK = "img_GiftPack";

	protected const string TXT_SHOP = "txtShop";

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabGachaGroup;

	protected LListBinderModuleWrap<CellGachaGroupItem> m_listTabGachaGroup;

	protected UIBindingBinderWrap<ModuleGachaPool> m_moduleGachaPool;

	protected LTabGroupBinderWrapInt m_tabGachaGroup;

	protected LButtonBinderWrap<UnityAction> m_btnShop;

	protected LScrollViewBinderWrapFloat m_scTabs;

	protected LDynamicModuleBinderWrap<string> m_moduleName;

	protected LButtonBinderWrap<UnityAction> m_btnGiftPack;

	protected GameObjectBinderWrapBool m_goGiftPack;

	protected LButtonBinderWrap<UnityAction> m_btnChooseUp;

	protected GameObjectBinderWrapBool m_goChooseUp;

	protected LDynamicModuleBinderWrap<string> m_moduleModuleGachaGminfoPrinter;

	protected UIBindingBinderWrap<ShopTagItem> m_cellShopTag;

	protected LImageBinderWrap<string> m_imgGiftPack;

	protected LTextMeshProUGUIBinderWrap<string> m_txtShop;

	protected const string MODULE_GM_PRINTER = "module_gm_printer";

	protected const string RECT_TABS = "rect_tabs";

	protected const string TAB_GROUP = "tab_group";

	protected const string MODULE_BG = "module_bg";

	protected const string ANIM_GACHA_POOL = "anim_GachaPool";

	protected const string ANIM_UP_SSR = "anim_upSSR";

	protected const string CTRL = "ctrl";

	protected const string RECT_SOUL_RED_UP = "rect_soulRedUp";

	protected LDynamicModule m_moduleGmPrinter;

	protected RectTransform m_rectTabs;

	protected RectTransform m_tabGroup;

	protected LDynamicModule m_moduleBg;

	protected Animator m_animGachaPool;

	protected Animator m_animUpSsr;

	protected LUIStateController m_ctrl;

	protected RectTransform m_rectSoulRedUp;

	private List<GachaPoolItem> m_gachaGroups = new List<GachaPoolItem>();

	private GachaPoolItem curSelectGachaPool;

	private ulong m_lastSelectPoolId;

	private LTabGroup tabGroup;

	private ModuleGachaBg m_currentBgModule;

	private CellGachaGroupItem m_lastSelectedCell;

	private string m_boundAimTargetRedDot;

	private const string INPUT_AREA_NAV = "TabInputNav";

	private const string INPUT_AREA_DIRECT = "TabInputDirect";

	private const string BOTTOM_GROUP_TAB_CHARACTER = "TabCharacter";

	private const string BOTTOM_GROUP_TAB_COMMON = "TabCommon";

	private int goodsId;

	private bool firstInit;

	private ModuleGachaBg preModuleGachaBg;

	private ShopStore m_ShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleGmPrinter = bind.GetComponent<LDynamicModule>("module_gm_printer");
		m_rectTabs = bind.GetComponent<RectTransform>("rect_tabs");
		m_tabGroup = bind.GetComponent<RectTransform>("tab_group");
		m_moduleBg = bind.GetComponent<LDynamicModule>("module_bg");
		m_animGachaPool = bind.GetComponent<Animator>("anim_GachaPool");
		m_animUpSsr = bind.GetComponent<Animator>("anim_upSSR");
		m_ctrl = bind.GetComponent<LUIStateController>("ctrl");
		m_rectSoulRedUp = bind.GetComponent<RectTransform>("rect_soulRedUp");
		m_onSelectTabGachaGroup = new LTabGroupBinderWrap<UnityAction<int>>("ON_SELECT_TAB_GACHA_GROUP", bind);
		m_listTabGachaGroup = new LListBinderModuleWrap<CellGachaGroupItem>("LIST_TAB_GACHA_GROUP", bind, this);
		m_moduleGachaPool = new UIBindingBinderWrap<ModuleGachaPool>("module_gachaPool", bind, this);
		m_tabGachaGroup = new LTabGroupBinderWrapInt("tab_gachaGroup", bind);
		m_btnShop = new LButtonBinderWrap<UnityAction>("btn_shop", bind);
		m_scTabs = new LScrollViewBinderWrapFloat("sc_tabs", bind);
		m_moduleName = new LDynamicModuleBinderWrap<string>("module_name", bind);
		m_btnGiftPack = new LButtonBinderWrap<UnityAction>("btn_giftPack", bind);
		m_goGiftPack = new GameObjectBinderWrapBool("go_giftPack", bind);
		m_btnChooseUp = new LButtonBinderWrap<UnityAction>("btn_chooseUp", bind);
		m_goChooseUp = new GameObjectBinderWrapBool("go_chooseUp", bind);
		m_moduleModuleGachaGminfoPrinter = new LDynamicModuleBinderWrap<string>("module_moduleGachaGMInfoPrinter", bind);
		m_cellShopTag = new UIBindingBinderWrap<ShopTagItem>("cellShopTag", bind, this);
		m_imgGiftPack = new LImageBinderWrap<string>("img_GiftPack", bind);
		m_txtShop = new LTextMeshProUGUIBinderWrap<string>("txtShop", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTabGachaGroup.Dispose();
		m_moduleGachaPool.Dispose();
		m_cellShopTag.Dispose();
	}

	public override void Created()
	{
		m_rectSoulRedUp.gameObject.SetActive(value: false);
		AudioManager.Play("Play_Music_System_Gacha_General");
		firstInit = true;
		m_animGachaPool.keepAnimatorStateOnDisable = true;
		m_animUpSsr.keepAnimatorStateOnDisable = true;
		tabGroup = m_tabGroup.GetComponent<LTabGroup>();
		m_listTabGachaGroup.SetOnAddAction(OnAddCellGachaGroupItem);
		m_listTabGachaGroup.SetOnDeleteAction(OnDeleteCellGachaGroupItem);
		m_onSelectTabGachaGroup.Add = OnSelectTabGachaGroup;
		m_btnShop.Add = OnClickShop;
		EventAdapter<EGachaEvent>.instance.RegisterEvent(EGachaEvent.GachaInfo, OnGachaInfo);
		EventAdapter<EGachaEvent>.instance.RegisterEvent(EGachaEvent.OnGachaPoolClosed, OnGachaPoolClosed);
		EventAdapter<EGachaEvent>.instance.RegisterEvent(EGachaEvent.RefreshCurrentGachaPool, OnGachaBgRefresh);
		m_moduleBg.AddToggleModuleDef("moduleGachaComRoleMore", "UI/Pages/Gacha/GachaBg/moduleGachaComRoleMore");
		foreach (KeyValuePair<int, TDGacha> item in TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance())
		{
			TDGacha value = item.Value;
			if (value.gachaType == 1)
			{
				string text = "moduleGachaComRoleOne_" + value.gachaId;
				m_moduleBg.AddToggleModuleDef(text, "UI/Pages/Gacha/GachaBg/" + text);
			}
		}
		m_moduleBg.AddToggleModuleDef("moduleGachaSoulessence", "UI/Pages/Gacha/GachaBg/moduleGachaSoulessence");
		m_moduleBg.AddToggleModuleDef("moduleGachaSoulessenceChoose", "UI/Pages/Gacha/GachaBg/moduleGachaSoulessenceChoose");
		m_btnGiftPack.Add = OnClickGiftPack;
		m_btnChooseUp.Add = OnClickChooseUp;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnBuyGoodsRefreshGift);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoodsRefreshGift);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetSingleGoodsInfo, OnBuyGoodsRefreshGift);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnEventDayChange);
		AzurWorld.GachaMgr.ReqGachaInfo();
		ReqAllGiftPackInfo();
	}

	public override void Destroy()
	{
		UnBindGachaAimTargetRedDot();
		AudioManager.Play("Stop_Music_System_Gacha_General");
		base.Destroy();
		m_onSelectTabGachaGroup.Remove = OnSelectTabGachaGroup;
		m_btnShop.Remove = OnClickShop;
		EventAdapter<EGachaEvent>.instance.UnregisterEvent(EGachaEvent.GachaInfo, OnGachaInfo);
		EventAdapter<EGachaEvent>.instance.UnregisterEvent(EGachaEvent.OnGachaPoolClosed, OnGachaPoolClosed);
		EventAdapter<EGachaEvent>.instance.UnregisterEvent(EGachaEvent.RefreshCurrentGachaPool, OnGachaBgRefresh);
		m_btnGiftPack.Remove = OnClickGiftPack;
		m_btnChooseUp.Remove = OnClickChooseUp;
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnBuyGoodsRefreshGift);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoodsRefreshGift);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetSingleGoodsInfo, OnBuyGoodsRefreshGift);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnEventDayChange);
	}

	private bool CheckPool()
	{
		bool flag = true;
		SCGetGachaInfo gachaInfo = AzurWorld.GachaMgr.GetGachaInfo();
		if (gachaInfo == null || gachaInfo.gachaPools == null || gachaInfo.gachaPools.Count == 0)
		{
			flag = false;
		}
		foreach (KeyValuePair<int, TDGacha> item in TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance())
		{
			TDGacha value = item.Value;
			bool flag2 = false;
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == value.gachaId)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				GameUtil.GetTimelimitById(value.timelimit, out var startTime, out var endTime);
				if (startTime <= TimeUtility.NowServer && endTime >= TimeUtility.NowServer)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_gacha_closed"));
		}
		return flag;
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		if (!CheckPool())
		{
			return false;
		}
		return true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		SelectGachaTab();
		if (curSelectGachaPool == null)
		{
			return;
		}
		NewOrResetTimer("showGachaTop", (float go) =>
		{
			OnRefreshTopBar();
			if (pageTopIndex == 0)
			{
				RefreshGamepadInfo();
			}
		});
	}

	public void OnRefreshTopBar()
	{
		if (curSelectGachaPool != null)
		{
			m_moduleGachaPool.Value.UpdateResBar(curSelectGachaPool);
		}
	}

	public void OnGachaInfo(EGachaEvent events, VarList varList)
	{
		m_txtShop.Value = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(4).shopGroupName.value;
		SCGetGachaInfo gachaInfo = AzurWorld.GachaMgr.GetGachaInfo();
		SetGachaTabData(gachaInfo);
		int poolId = 0;
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null && luaTable.Length > 0)
			{
				poolId = luaTable.Get<int, int>(1);
			}
		}
		if (options is PageGachaOptions pageGachaOptions)
		{
			poolId = pageGachaOptions.poolId;
		}
		if (GetGuideJumpPoolId() != 0)
		{
			poolId = GetGuideJumpPoolId();
		}
		SelectGachaTab(poolId);
		UIManager.CloseCutin();
	}

	private void SelectGachaTab(int poolId = 0)
	{
		if (poolId == 0 && m_lastSelectPoolId != 0L)
		{
			poolId = (int)m_lastSelectPoolId;
		}
		if (poolId != 0)
		{
			if (m_gachaGroups != null)
			{
				for (int i = 0; i < m_gachaGroups.Count; i++)
				{
					if (m_gachaGroups.get_Item(i).pooInfo != null && m_gachaGroups.get_Item(i).pooInfo.gachaPool.poolId == poolId)
					{
						if (m_tabGachaGroup.Value == i)
						{
							OnSelectTabGachaGroup(i);
						}
						m_tabGachaGroup.Value = i;
						break;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < m_gachaGroups.Count; j++)
			{
				if (!(m_gachaGroups.get_Item(j).tDGacha != null))
				{
					continue;
				}
				GameUtil.GetTimelimitById(m_gachaGroups.get_Item(j).tDGacha.timelimit, out var startTime, out var endTime);
				if (startTime <= TimeUtility.NowServer && endTime >= TimeUtility.NowServer)
				{
					m_tabGachaGroup.Value = j;
					if (m_tabGachaGroup.Value == j)
					{
						OnSelectTabGachaGroup(j);
						break;
					}
				}
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTabs);
		m_scTabs.Value = 1f - (float)m_tabGachaGroup.Value / (float)(m_gachaGroups.Count - 1);
	}

	private void SetGachaTabData(SCGetGachaInfo data)
	{
		m_gachaGroups.Clear();
		foreach (KeyValuePair<int, TDGacha> item in TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance())
		{
			bool flag = true;
			TDGacha value = item.Value;
			GachaPoolItem gachaPoolItem = new GachaPoolItem();
			if (data != null)
			{
				flag = false;
				for (int i = 0; i < data.gachaPools.Count; i++)
				{
					if (data.gachaPools.get_Item(i).gachaPool.poolId == value.gachaId)
					{
						flag = true;
						gachaPoolItem.pooInfo = data.gachaPools.get_Item(i);
					}
				}
			}
			if (flag)
			{
				TDGachaType data2 = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(value.gachaType);
				gachaPoolItem.tDGacha = value;
				gachaPoolItem.tdGachaType = data2;
				gachaPoolItem.tDGachaPool = TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetData(value.gachaId);
				m_gachaGroups.Add(gachaPoolItem);
			}
		}
		m_gachaGroups.Sort((GachaPoolItem a, GachaPoolItem b) =>
		{
			int num = ((a.tdGachaType != null) ? a.tdGachaType.order : 99999);
			int num2 = ((b.tdGachaType != null) ? b.tdGachaType.order : 99999);
			return (num != num2) ? num.CompareTo(num2) : b.tDGacha.gachaId.CompareTo(a.tDGacha.gachaId);
		});
		m_listTabGachaGroup.Count = m_gachaGroups.Count;
	}

	public void OnGachaPoolClosed(EGachaEvent events, VarList varList)
	{
		if (varList.GetInt(0) == curSelectGachaPool.pooInfo.gachaPool.poolId)
		{
			OnGachaInfo(events, null);
		}
	}

	private void OnAddCellGachaGroupItem(GameObject go, int index, bool isNew, CellGachaGroupItem item)
	{
		item.SetData(m_gachaGroups.get_Item(index).tDGacha, index, tabGroup);
		item.SetChooseAnimation(choose: false);
	}

	private void OnDeleteCellGachaGroupItem(GameObject go, int index, bool isNew, CellGachaGroupItem item)
	{
		item.Reset();
	}

	private void OnSelectTabGachaGroup(int index)
	{
		GachaPoolItem gachaGroup = m_gachaGroups.get_Item(index);
		if (curSelectGachaPool == gachaGroup)
		{
			return;
		}
		bool num = curSelectGachaPool == null || curSelectGachaPool.tDGacha.gachaId != gachaGroup.tDGacha.gachaId;
		curSelectGachaPool = gachaGroup;
		if (m_lastSelectedCell != null)
		{
			m_lastSelectedCell.SetChooseAnimation(choose: false);
		}
		if (m_listTabGachaGroup.ModuleTable.TryGetCell(index, out var cell))
		{
			cell.SetChooseAnimation(choose: true);
			m_lastSelectedCell = cell;
		}
		if (gachaGroup.pooInfo != null)
		{
			m_lastSelectPoolId = gachaGroup.pooInfo.gachaPool.poolId;
		}
		ModuleGachaBg moduleGachaBg = null;
		AzurWorld.RedDotMgr.MarkNew($"GachaPoolNew_{gachaGroup.tDGacha.gachaId}");
		AzurWorld.RedDotMgr.MarkDirty($"GachaPoolNew_{gachaGroup.tDGacha.gachaId}");
		if (gachaGroup.tDGacha.gachaType == 1)
		{
			m_moduleBg.SetCurrentModuleByKey(this, "moduleGachaComRoleOne_" + gachaGroup.tDGacha.gachaId, ELPrefabLoadType.ForceSync, (ModuleGachaBgOneRole module) =>
			{
				moduleGachaBg = module;
				m_currentBgModule = module;
				module.SetData(gachaGroup.tDGacha.gachaId);
			});
		}
		else if (gachaGroup.tDGacha.gachaType == 2)
		{
			m_moduleBg.SetCurrentModuleByKey(this, "moduleGachaSoulessence", ELPrefabLoadType.ForceSync, (ModuleGachaBgSoulessence module) =>
			{
				moduleGachaBg = module;
				m_currentBgModule = module;
				module.SetData(gachaGroup);
			});
		}
		else if (gachaGroup.tDGacha.gachaType == 10)
		{
			m_moduleBg.SetCurrentModuleByKey(this, "moduleGachaSoulessenceChoose", ELPrefabLoadType.ForceSync, (ModuleGachaBgSoulessenceChoose module) =>
			{
				moduleGachaBg = module;
				m_currentBgModule = module;
				module.SetData(gachaGroup);
			});
		}
		else
		{
			m_moduleBg.SetCurrentModuleByKey(this, "moduleGachaComRoleMore", ELPrefabLoadType.ForceSync, (ModuleGachaBgMoreRole module) =>
			{
				moduleGachaBg = module;
				m_currentBgModule = module;
				module.SetData(gachaGroup.tDGacha.gachaId);
			});
		}
		SetGoodsData(gachaGroup);
		StopTimer("changePoolAnim");
		StopTimer("changePoolAnim1");
		if (moduleGachaBg == preModuleGachaBg)
		{
			moduleGachaBg.SetAnimatorShow(show: false);
		}
		moduleGachaBg.SetAnimatorShow(show: true);
		if (num)
		{
			PlayPoolOpenAudio(gachaGroup);
		}
		m_animUpSsr.Play("Hide", 0, 0f);
		string curShowState = ((gachaGroup.tDGacha.gachaType == 1) ? "Show_gacha" : "Show");
		string text = ((gachaGroup.tDGacha.gachaType == 1) ? "Show" : "Show_gacha");
		m_animUpSsr.SetBool(curShowState, value: false);
		m_animUpSsr.SetBool(text, value: false);
		if (!firstInit)
		{
			m_animGachaPool.Play("Hide", 0, 0f);
			firstInit = false;
		}
		m_animGachaPool.SetBool(curShowState, value: false);
		m_animGachaPool.SetBool(text, value: false);
		NewOrResetTimer("changePoolAnim", (float go) =>
		{
			m_moduleGachaPool.Value.SetData(gachaGroup);
			m_ctrl.SetToUIState(gachaGroup.tDGachaPool.gachaId.ToString());
			m_goChooseUp.Value = gachaGroup.tDGacha.gachaType == 10 && gachaGroup.tDGacha.selfChooseEntry == 1;
			BindGachaAimTargetRedDot();
		}, 0.17f);
		NewOrResetTimer("changePoolAnim1", (float go) =>
		{
			m_animGachaPool.SetBool(curShowState, value: true);
			m_animUpSsr.SetBool(curShowState, value: true);
		}, 0.5f);
		preModuleGachaBg = moduleGachaBg;
		RefreshGamepadInfo();
	}

	private void PlayPoolOpenAudio(GachaPoolItem gachaPool)
	{
		string text;
		switch ((GachaTypeEnum)gachaPool.tDGacha.gachaType)
		{
		default:
			return;
		case GachaTypeEnum.Soulessence:
			text = "01";
			break;
		case GachaTypeEnum.GreenHand:
		case GachaTypeEnum.Custom:
			text = "02";
			break;
		case GachaTypeEnum.SoulessenceChooseUp:
			text = "03";
			break;
		case GachaTypeEnum.Character:
		{
			if (gachaPool.tDGachaPool == null)
			{
				return;
			}
			List<List<int>> uP_hero_SSR = gachaPool.tDGachaPool.uP_hero_SSR;
			if (uP_hero_SSR == null || uP_hero_SSR.Count == 0 || uP_hero_SSR.get_Item(0) == null || uP_hero_SSR.get_Item(0).Count < 2)
			{
				return;
			}
			text = uP_hero_SSR.get_Item(0).get_Item(1).ToString();
			break;
		}
		}
		AudioManager.Play("Play_SFX_System_UI_Activity_Observe_Open_" + text);
	}

	private void SetGoodsData(GachaPoolItem gachaGroup)
	{
		List<int> paygoodsid = gachaGroup.tDGacha.paygoodsid;
		goodsId = 0;
		for (int i = 0; i < paygoodsid.Count; i++)
		{
			if (StoreManager.GetStore<ShopStore>().CheckGiftPackageCanShow(paygoodsid.get_Item(i)))
			{
				goodsId = paygoodsid.get_Item(i);
				break;
			}
		}
		m_goGiftPack.Value = paygoodsid != null && paygoodsid.Count > 0 && goodsId != 0;
		if (goodsId != 0)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
			(m_cellShopTag.bindData.obj as Component).gameObject.SetActive(data.specialTips.Count > 0);
			if (data.specialTips.Count > 0)
			{
				m_cellShopTag.Value.SetTagType(data.specialTips.get_Item(0), (data.specialTips.Count > 1) ? data.specialTips.get_Item(1) : null);
			}
			if (data.icon.Length != 0)
			{
				m_imgGiftPack.Value = data.icon[0];
			}
		}
	}

	private void OnBuyGoodsRefreshGift(EShopEvent id, VarList args)
	{
		if (curSelectGachaPool != null)
		{
			SetGoodsData(curSelectGachaPool);
		}
	}

	private void OnClickShop()
	{
		int intVal = TDGameTable.GetData("GACHA_SHOP_JUMP").intVal;
		AzurWorld.JumpMgr.JumpToCs(intVal);
	}

	private void OnEventDayChange(EPlayerEvent id, VarList args)
	{
		ReqAllGiftPackInfo();
	}

	private void ReqAllGiftPackInfo()
	{
		if (m_gachaGroups == null)
		{
			return;
		}
		for (int i = 0; i < m_gachaGroups.Count; i++)
		{
			GachaPoolItem gachaPoolItem = m_gachaGroups.get_Item(i);
			if (gachaPoolItem == null || gachaPoolItem.tDGacha == null)
			{
				continue;
			}
			List<int> paygoodsid = gachaPoolItem.tDGacha.paygoodsid;
			if (paygoodsid != null)
			{
				for (int j = 0; j < paygoodsid.Count; j++)
				{
					m_ShopStore.ReqGetPurchaseGoodsInfo(paygoodsid.get_Item(j));
				}
			}
		}
	}

	private void OnClickGiftPack()
	{
		if (curSelectGachaPool == null)
		{
			return;
		}
		List<int> paygoodsid = curSelectGachaPool.tDGacha.paygoodsid;
		List<int> list = new List<int>();
		for (int i = 0; i < paygoodsid.Count; i++)
		{
			if (StoreManager.GetStore<ShopStore>().CheckGiftPackageCanShow(paygoodsid.get_Item(i)))
			{
				list.Add(paygoodsid.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			UIManager.Open("pageGachaGift", new PageGachaGiftOptions
			{
				goodsIds = list
			});
		}
	}

	private void OnClickChooseUp()
	{
		PageGachaChooseUpOptions pageGachaChooseUpOptions = ClassManager.Get<PageGachaChooseUpOptions>();
		pageGachaChooseUpOptions.gachaPoolItem = curSelectGachaPool;
		pageGachaChooseUpOptions.onCloseCallback = () =>
		{
			RefreshGamepadInfo();
		};
		UIManager.Open("pageGachaChooseUp", pageGachaChooseUpOptions);
	}

	private void BindGachaAimTargetRedDot()
	{
		if (curSelectGachaPool == null || curSelectGachaPool.tDGacha.gachaType != 10 || curSelectGachaPool.tDGacha.selfChooseEntry != 1)
		{
			UnBindGachaAimTargetRedDot();
			return;
		}
		m_boundAimTargetRedDot = $"GachaAimTarget_{curSelectGachaPool.tDGacha.gachaId}";
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_boundAimTargetRedDot, m_rectSoulRedUp.gameObject);
	}

	private void UnBindGachaAimTargetRedDot()
	{
		if (!string.IsNullOrEmpty(m_boundAimTargetRedDot))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_boundAimTargetRedDot);
			m_boundAimTargetRedDot = null;
		}
		m_rectSoulRedUp.gameObject.SetActive(value: false);
	}

	private void OnGachaBgRefresh(EGachaEvent events, VarList varList)
	{
		if (curSelectGachaPool == null)
		{
			return;
		}
		SCGetGachaInfo gachaInfo = AzurWorld.GachaMgr.GetGachaInfo();
		if (gachaInfo != null && gachaInfo.gachaPools != null)
		{
			foreach (GachaPoolInfo gachaPool in gachaInfo.gachaPools)
			{
				if (gachaPool.gachaPool.poolId == curSelectGachaPool.tDGacha.gachaId)
				{
					curSelectGachaPool.pooInfo = gachaPool;
					break;
				}
			}
		}
		if (m_currentBgModule != null && curSelectGachaPool.tDGacha.gachaType == 10)
		{
			m_currentBgModule.SetData(curSelectGachaPool);
		}
	}

	private int GetGuideJumpPoolId()
	{
		if (!LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return 0;
		}
		TDGame data = TDGameTable.GetData("GUIDE_JUMP_GACHA");
		if (data == null)
		{
			return 0;
		}
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(data);
		if (readOnlyList == null)
		{
			return 0;
		}
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i).Count >= 2)
			{
				int t = readOnlyList.get_Item(i).get_Item(0);
				int result = readOnlyList.get_Item(i).get_Item(1);
				if (LuaShitManager.GuideManager.DoFunc<int, bool>("isGuideOnRunning", t))
				{
					return result;
				}
			}
		}
		return 0;
	}

	private void RefreshGamepadInfo()
	{
		string text = "TabInputNav";
		string groupName = "TabCommon";
		int gachaType = curSelectGachaPool.tDGacha.gachaType;
		if ((uint)(gachaType - 1) <= 1u)
		{
			text = "TabInputNav";
			groupName = "TabCharacter";
		}
		else
		{
			text = "TabInputDirect";
		}
		if (AppConfigManager.IsMobilePlatformForUI && (bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(null, text, bDispatchEvent: true);
		}
		else if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(groupName, text, bDispatchEvent: true);
		}
		UIPageAreaStateMachine.instance.ReplaceArea("pageGacha", text);
	}
}
