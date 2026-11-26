using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioWanted")]
public class PageScenarioWanted : Page
{
	protected const string ONCLICK_CLOSE_PANEL = "onclick_closePanel";

	protected const string LIST_WANTED = "list_wanted";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DES = "txt_des";

	protected const string ONCLICK_PICK = "onclick_pick";

	protected const string MODULE_CURRENCY = "module_currency";

	protected const string ICON_COST = "icon_cost";

	protected const string TXT_COST = "txt_cost";

	protected const string ACTIVE_PANEL = "active_panel";

	protected LButtonBinderWrap<UnityAction> m_onclickClosePanel;

	protected LListBinderModuleWrap<CellScenarioGoodsWanted> m_listWanted;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDes;

	protected LButtonBinderWrap<UnityAction> m_onclickPick;

	protected UIBindingBinderWrap<ModuleScenarioCurrency> m_moduleCurrency;

	protected LImageBinderWrap<string> m_iconCost;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost;

	protected GameObjectBinderWrapBool m_activePanel;

	protected const string ANCHORS = "anchors";

	protected const string CTRL_STATUS = "ctrl_status";

	protected const string ANIM_PANEL = "anim_panel";

	protected RectTransform m_anchors;

	protected LUIStateController m_ctrlStatus;

	protected Animation m_animPanel;

	private const string ANIM_PANEL_IN = "anim_scenario_wanted_panel_in";

	private const string ANIM_PANEL_FRESH = "anim_scenario_wanted_panel_refresh";

	private const string ANIM_PANEL_OUT = "anim_scenario_wanted_panel_out";

	private const int WANTED_SHOP_TYPE = 4;

	private int m_curSelectedGoodId = -1;

	private readonly List<TDGameEventsCulEventWanted> m_wantedConfigs = new List<TDGameEventsCulEventWanted>();

	private string m_currencyIcon;

	private TimerComponent m_timer;

	private int m_panelCloseTimerId;

	private bool m_isPanelClosing;

	private static readonly string[] WantedStatusNames = new string[4] { "canPick", "accepted", "done", "locked" };

	private GrowUpShopData ShopData => AzurWorld.scenarioManager.RuntimeData.growUpShopData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anchors = bind.GetComponent<RectTransform>("anchors");
		m_ctrlStatus = bind.GetComponent<LUIStateController>("ctrl_status");
		m_animPanel = bind.GetComponent<Animation>("anim_panel");
		m_onclickClosePanel = new LButtonBinderWrap<UnityAction>("onclick_closePanel", bind);
		m_listWanted = new LListBinderModuleWrap<CellScenarioGoodsWanted>("list_wanted", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
		m_onclickPick = new LButtonBinderWrap<UnityAction>("onclick_pick", bind);
		m_moduleCurrency = new UIBindingBinderWrap<ModuleScenarioCurrency>("module_currency", bind, this);
		m_iconCost = new LImageBinderWrap<string>("icon_cost", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activePanel = new GameObjectBinderWrapBool("active_panel", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listWanted.Dispose();
		m_moduleCurrency.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_onclickClosePanel.Add = OnClickClosePanel;
		m_onclickPick.Add = OnClickPick;
		m_listWanted.SetOnAddAction(OnAddWantedHandle);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVShopDataChange, OnDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVShopPriceEffectChange, OnDataChange);
		RefreshList(resetSelection: true);
	}

	public override void OnClose()
	{
		CancelPanelClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVShopDataChange, OnDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVShopPriceEffectChange, OnDataChange);
		base.OnClose();
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		RefreshList(resetSelection: false);
	}

	private void RefreshList(bool resetSelection)
	{
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(ShopData.CurrencyId);
		m_currencyIcon = ((data != null && data.iconSmall != null && data.iconSmall.Length != 0) ? data.iconSmall[0] : "");
		CollectWantedConfigs();
		int num = (resetSelection ? (-1) : m_curSelectedGoodId);
		m_listWanted.Count = m_wantedConfigs.Count;
		if (resetSelection || num < 0 || !ContainsWantedShopId(num))
		{
			m_curSelectedGoodId = -1;
			HidePanelImmediate();
		}
		else
		{
			SelectWantedGood(num);
		}
	}

	private void CollectWantedConfigs()
	{
		m_wantedConfigs.Clear();
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		int systemId = ((runtimeData.ActivityID > 0) ? runtimeData.ActivityID : ShopData.ActivityId);
		int startId = runtimeData.StartId;
		List<TDGameEventsCulEventWanted> listBySystemId = TDGameEventsCulEventWantedTable.GetListBySystemId(systemId);
		for (int i = 0; i < listBySystemId.Count; i++)
		{
			TDGameEventsCulEventWanted item = listBySystemId.get_Item(i);
			TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(item.shopid);
			if (!(data == null) && data.type == 4)
			{
				List<int> staringId = data.staringId;
				if (staringId == null || staringId.Count <= 0 || staringId.Contains(startId))
				{
					m_wantedConfigs.Add(item);
				}
			}
		}
	}

	private bool ContainsWantedShopId(int shopId)
	{
		for (int i = 0; i < m_wantedConfigs.Count; i++)
		{
			if (m_wantedConfigs.get_Item(i).shopid == shopId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnAddWantedHandle(GameObject go, int index, bool isReload, CellScenarioGoodsWanted cell)
	{
		if (index >= 0 && index < m_wantedConfigs.Count)
		{
			TDGameEventsCulEventWanted wantedCfg = m_wantedConfigs.get_Item(index);
			GrowUpGoodInfo goodInfo = ShopData.GetGoodInfo(wantedCfg.shopid);
			cell.SetData(wantedCfg, goodInfo, SelectWantedGood, m_currencyIcon);
			cell.SetSelection(wantedCfg.shopid == m_curSelectedGoodId);
			if (m_anchors.childCount > 0)
			{
				int index2 = (wantedCfg.posid - 1) % m_anchors.childCount;
				(go.transform as RectTransform).anchoredPosition = (m_anchors.GetChild(index2) as RectTransform).anchoredPosition;
			}
		}
	}

	private void SelectWantedGood(int goodId)
	{
		bool isPanelClosing = m_isPanelClosing;
		bool flag = !isPanelClosing && m_activePanel.Value && m_curSelectedGoodId >= 0 && m_curSelectedGoodId != goodId;
		CancelPanelClose();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("scenarioWanted", hidden: true);
		m_curSelectedGoodId = goodId;
		TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(goodId);
		if (data != null)
		{
			m_txtName.Value = data.name.value;
			m_txtDes.Value = ((data.desc != null && data.desc.Count > 0) ? data.desc.get_Item(0).value : "");
		}
		if (ShopData.GetGoodInfo(goodId) != null)
		{
			int shopPriceByGoodId = AzurWorld.scenarioManager.EffectExcuter.GetShopPriceByGoodId(goodId);
			m_txtCost.Value = shopPriceByGoodId.ToString();
		}
		EWantedState eWantedState = EWantedState.CanPick;
		foreach (KeyValuePair<GameObject, CellScenarioGoodsWanted> cell in m_listWanted.ModuleTable.GetCells())
		{
			CellScenarioGoodsWanted value = cell.Value;
			value.SetSelection(value.GoodId == goodId);
			if (value.GoodId == goodId)
			{
				eWantedState = value.State;
			}
		}
		m_ctrlStatus.SetToUIState(WantedStatusNames[(int)eWantedState]);
		m_activePanel.Value = true;
		if (isPanelClosing)
		{
			PlayPanelAnim("anim_scenario_wanted_panel_in");
		}
		else if (flag)
		{
			PlayPanelAnim("anim_scenario_wanted_panel_refresh");
		}
		if (eWantedState == EWantedState.Locked)
		{
			m_txtDes.Value = TDWordsTable.GetValue("Cul_Scenario_pageScenarioWanted_lockDes");
		}
	}

	private void OnClickPick()
	{
		if (m_curSelectedGoodId >= 0 && ShopData.GetGoodInfo(m_curSelectedGoodId) != null && !CellScenarioGoodsCommon.ShowLimitTipIfNeeded(m_curSelectedGoodId))
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelShopBuy, VarList.Get().AddInt(m_curSelectedGoodId));
			UIManager.Close(name);
		}
	}

	private void OnClickClosePanel()
	{
		if (!m_activePanel.Value || m_isPanelClosing)
		{
			return;
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("scenarioWanted", hidden: false);
		m_curSelectedGoodId = -1;
		foreach (KeyValuePair<GameObject, CellScenarioGoodsWanted> cell in m_listWanted.ModuleTable.GetCells())
		{
			cell.Value.SetSelection(selected: false);
		}
		m_isPanelClosing = true;
		PlayPanelAnim("anim_scenario_wanted_panel_out");
		AnimationClip animationClip = ((m_animPanel != null) ? m_animPanel.GetClip("anim_scenario_wanted_panel_out") : null);
		float num = ((animationClip != null) ? animationClip.length : 0f);
		if (num <= 0f)
		{
			HidePanelImmediate();
			return;
		}
		m_panelCloseTimerId = m_timer.AddTimerOnce((float _) =>
		{
			m_panelCloseTimerId = 0;
			HidePanelImmediate();
		}, num);
	}

	private void PlayPanelAnim(string animName)
	{
		if (!(m_animPanel == null))
		{
			m_animPanel.Stop();
			m_animPanel.Play(animName);
		}
	}

	private void HidePanelImmediate()
	{
		CancelPanelClose();
		m_activePanel.Value = false;
	}

	private void CancelPanelClose()
	{
		m_isPanelClosing = false;
		if (m_panelCloseTimerId != 0)
		{
			m_timer.RemoveTimer(m_panelCloseTimerId);
			m_panelCloseTimerId = 0;
		}
	}
}
