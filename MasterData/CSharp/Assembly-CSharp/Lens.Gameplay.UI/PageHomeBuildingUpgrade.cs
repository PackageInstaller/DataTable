using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeBuildingUpgrade")]
public class PageHomeBuildingUpgrade : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string COMMON_TIP = "commonTip";

	protected const string TXT_BUILDING_DESC = "txt_buildingDesc";

	protected const string TXT_COST = "txt_cost";

	protected const string ACTIVE_BTN_GROUP = "active_btnGroup";

	protected const string ACTIVE_COST = "active_cost";

	protected const string ICON_COST = "icon_cost";

	protected const string ICON_HAVE_COIN = "icon_haveCoin";

	protected const string TXT_HAVE_NUM = "txt_haveNum";

	protected const string TXT_MAX_LV = "txt_maxLv";

	protected const string ACTIVE_MAX = "active_max";

	protected const string ACTIVE_UPGRADE = "active_upgrade";

	protected const string TXT_LV = "txt_lv";

	protected const string TXT_NEW_LV = "txt_newLv";

	protected const string COLOR_COST_TXT = "color_costTxt";

	protected UIBindingBinderWrap<ModuleCommonTip> m_commonTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuildingDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost;

	protected GameObjectBinderWrapBool m_activeBtnGroup;

	protected GameObjectBinderWrapBool m_activeCost;

	protected LImageBinderWrap<string> m_iconCost;

	protected LImageBinderWrap<string> m_iconHaveCoin;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHaveNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaxLv;

	protected GameObjectBinderWrapBool m_activeMax;

	protected GameObjectBinderWrapBool m_activeUpgrade;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNewLv;

	protected LTextMeshProUGUIBinderWrapColor m_colorCostTxt;

	protected const string INPUT_ACTION_BIND = "inputActionBind";

	protected const string LIST_BUFF = "list_buff";

	protected const string IS_FULL_LV_CTL = "isFullLvCtl";

	protected UIInputActionBinding m_inputActionBind;

	protected LList m_listBuff;

	protected LStatusCtrl m_isFullLvCtl;

	private bool isFull;

	private TDHomeTotem lvCfg;

	private TDHomeTotem nextLvCfg;

	private TableComponent<CellUpgradeBuffItem> m_CellUpgradeBuffTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputActionBind = bind.GetComponent<UIInputActionBinding>("inputActionBind");
		m_listBuff = bind.GetComponent<LList>("list_buff");
		m_isFullLvCtl = bind.GetComponent<LStatusCtrl>("isFullLvCtl");
		m_commonTip = new UIBindingBinderWrap<ModuleCommonTip>("commonTip", bind, this);
		m_txtBuildingDesc = new LTextMeshProUGUIBinderWrap<string>("txt_buildingDesc", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeBtnGroup = new GameObjectBinderWrapBool("active_btnGroup", bind);
		m_activeCost = new GameObjectBinderWrapBool("active_cost", bind);
		m_iconCost = new LImageBinderWrap<string>("icon_cost", bind);
		m_iconHaveCoin = new LImageBinderWrap<string>("icon_haveCoin", bind);
		m_txtHaveNum = new LTextMeshProUGUIBinderWrap<string>("txt_haveNum", bind);
		m_txtMaxLv = new LTextMeshProUGUIBinderWrap<string>("txt_maxLv", bind);
		m_activeMax = new GameObjectBinderWrapBool("active_max", bind);
		m_activeUpgrade = new GameObjectBinderWrapBool("active_upgrade", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_txtNewLv = new LTextMeshProUGUIBinderWrap<string>("txt_newLv", bind);
		m_colorCostTxt = new LTextMeshProUGUIBinderWrapColor("color_costTxt", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_commonTip.Dispose();
	}

	public override void Created()
	{
		m_listBuff.onAddHandler = _OnBuffItemAdd;
		m_listBuff.onDeleteHandler = _OnBuffItemDelete;
		m_CellUpgradeBuffTable = AddComponent<TableComponent<CellUpgradeBuffItem>>();
	}

	private void _OnBuffItemDelete(GameObject arg1, int arg2, bool arg3)
	{
	}

	private void _OnBuffItemAdd(GameObject go, int idx, bool arg3)
	{
		int num = idx;
		if (num < lvCfg.desc_buff.Count)
		{
			m_CellUpgradeBuffTable.Spawn(go, idx).RefreshUI(isFull, lvCfg.buff_val.get_Item(num).get_Item(0), "UI/Atlas/" + lvCfg.totem_icon.get_Item(num) + ".png", lvCfg.desc_buff.get_Item(num), lvCfg.buff_val.get_Item(num).get_Item(1), (!isFull) ? nextLvCfg.buff_val.get_Item(num).get_Item(1) : 0);
			return;
		}
		num -= lvCfg.desc_buff.Count;
		if (num < lvCfg.desc_battle_info.Count)
		{
			m_CellUpgradeBuffTable.Spawn(go, idx).RefreshUI(isFull, lvCfg.battle_info.get_Item(num).get_Item(0), "UI/Atlas/" + lvCfg.totem_icon.get_Item(num) + ".png", lvCfg.desc_battle_info_01.get_Item(num).value, lvCfg.battle_info.get_Item(num).get_Item(1), (!isFull) ? nextLvCfg.battle_info.get_Item(num).get_Item(1) : 0);
		}
	}

	public override void OnPreOpen()
	{
		RefreshUI();
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
		RefreshData();
		RefreshUI();
	}

	public override void OnClose()
	{
	}

	private void RefreshUI()
	{
		PageHomeBuildingUpgradeOptions pageHomeBuildingUpgradeOptions = options as PageHomeBuildingUpgradeOptions;
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(pageHomeBuildingUpgradeOptions.BuildingGuid);
		uint buildId = buildData.buildId;
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId);
		int buildLevel = (int)buildData.buildLevel;
		buildLevel = ((buildLevel <= 0) ? 1 : buildLevel);
		int lv = buildLevel + 1;
		TDHomeTotemTable.GetTotemCfg(buildId, buildLevel, out lvCfg);
		bool totemCfg = TDHomeTotemTable.GetTotemCfg(buildId, lv, out nextLvCfg);
		isFull = !totemCfg;
		m_commonTip.Value.InitModule(new CommonTipParams
		{
			txtTitle = $"{data.name}·Lv{buildLevel}",
			txtConfirm = TDWordsTable.Get("home_building_upgrade"),
			hideCancel = false
		});
		m_txtMaxLv.Value = buildLevel.ToString();
		m_txtLv.Value = buildLevel.ToString();
		m_txtBuildingDesc.Value = lvCfg.translate_01.value;
		m_iconHaveCoin.Value = AzurWorld.ItemMgr.GetIcon(10, 103);
		m_txtHaveNum.Value = AzurWorld.ItemMgr.GetItemNum(10, 103).ToString();
		m_isFullLvCtl.ChangeStatus((!isFull) ? 1 : 0);
		m_listBuff.totalCount = lvCfg.desc_buff.Count + lvCfg.desc_battle_info.Count;
		m_listBuff.ReloadData();
		if (!isFull)
		{
			m_txtNewLv.Value = lv.ToString();
			List<RewardData> list = DataUtil.ParseRewardConfig(lvCfg.material);
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(list.get_Item(0).itemType, list.get_Item(0).itemId);
			m_iconCost.Value = itemConfig.icon;
			m_txtCost.Value = DataNumUtil.GetNumString(list.get_Item(0).itemNum);
			int itemNum = AzurWorld.ItemMgr.GetItemNum(10, 103);
			m_colorCostTxt.Value = ((itemNum >= list.get_Item(0).itemNum) ? HomeConst.PageHomeBuildingUpgrade_CostColor_Normal : HomeConst.PageHomeBuildingUpgrade_CostColor_NotFull);
		}
	}

	private void RefreshBottomShortCut(bool showTips)
	{
		if (!(m_inputActionBind == null))
		{
			string groupName = (showTips ? "ShowTips" : "HideTips");
			m_inputActionBind.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
	}

	private void RefreshData()
	{
	}

	private void HandleUpgrade()
	{
		PageHomeBuildingUpgradeOptions pageHomeBuildingUpgradeOptions = options as PageHomeBuildingUpgradeOptions;
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(pageHomeBuildingUpgradeOptions.BuildingGuid);
		int buildLevel = (int)buildData.buildLevel;
		buildLevel = ((buildLevel <= 0) ? 1 : buildLevel);
		int lv = buildLevel + 1;
		TDHomeTotemTable.GetTotemCfg(buildData.buildId, buildLevel, out var cfg);
		if (!TDHomeTotemTable.GetTotemCfg(buildData.buildId, lv, out var _))
		{
			return;
		}
		foreach (RewardData item in DataUtil.ParseRewardConfig(cfg.material))
		{
			if (AzurWorld.ItemMgr.GetItemNum(item.itemType, item.itemId) < item.itemNum)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_product_lack_coin"));
				return;
			}
		}
		CSHomeBuildTotemUpgrade cSHomeBuildTotemUpgrade = ProtoFactory.Get<CSHomeBuildTotemUpgrade>();
		cSHomeBuildTotemUpgrade.guid = buildData.guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeBuildTotemUpgrade, cSHomeBuildTotemUpgrade, (int code, object _) =>
		{
			if (code == 0)
			{
				UIManager.Close(name);
			}
		});
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eve, BaseModuleEventArgs args)
	{
		switch (eve)
		{
		case EModuleCommonTipEvent.ClickCancel:
		case EModuleCommonTipEvent.ClickClose:
			UIManager.Close(name);
			break;
		case EModuleCommonTipEvent.ClickConfirm:
			HandleUpgrade();
			break;
		}
	}
}
