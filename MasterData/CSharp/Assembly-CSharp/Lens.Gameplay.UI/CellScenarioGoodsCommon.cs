using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioGoodsCommon : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_Name";

	protected const string ACTIVE_TIME = "active_time";

	protected const string TXT_TIME = "txt_time";

	protected const string ICON_COST = "icon_cost";

	protected const string TXT_COST = "txt_cost";

	protected const string ACTIVE_SOLD = "active_sold";

	protected const string ON_CLICK_BUY = "onClick_buy";

	protected const string IMG_ATTR = "img_attr";

	protected const string ACTIVE_ITEM = "active_item";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_ATTR = "active_attr";

	protected const string TXT_BTN = "txt_btn";

	protected const string ACTIVE_LIMIT = "active_limit";

	protected const string ON_CLICK_LIMIT = "onClick_limit";

	protected const string LIST_DES = "list_des";

	protected const string ALPHA_ITEM = "alpha_item";

	protected const string ACTIVE_INFO_DEBT = "active_infoDebt";

	protected const string ACTIVE_INFO_COMMON = "active_infoCommon";

	protected const string TXT_COST_DEBT = "txt_costDebt";

	protected const string ICON_COST_DEBT = "icon_costDebt";

	protected const string TXT_COST_DEB_COUNT = "txt_costDebCount";

	protected const string TXT_COST2 = "txt_cost2";

	protected const string ICON_COST2 = "icon_cost2";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LImageBinderWrap<string> m_iconCost;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost;

	protected GameObjectBinderWrapBool m_activeSold;

	protected LButtonBinderWrap<UnityAction> m_onClickBuy;

	protected LImageBinderWrap<string> m_imgAttr;

	protected GameObjectBinderWrapBool m_activeItem;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeAttr;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected GameObjectBinderWrapBool m_activeLimit;

	protected LButtonBinderWrap<UnityAction> m_onClickLimit;

	protected LListBinderModuleWrap<CellScenarioShopDes> m_listDes;

	protected CanvasGroupBinderWrapFloat m_alphaItem;

	protected GameObjectBinderWrapBool m_activeInfoDebt;

	protected GameObjectBinderWrapBool m_activeInfoCommon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCostDebt;

	protected LImageBinderWrap<string> m_iconCostDebt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCostDebCount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost2;

	protected LImageBinderWrap<string> m_iconCost2;

	protected const string CTRL_BUY = "ctrl_buy";

	protected const string DES_SCROLL_VIEW = "desScrollView";

	protected const string SELECTABLE = "selectable";

	protected LUIStateController m_ctrlBuy;

	protected LScrollView m_desScrollView;

	protected LButton m_selectable;

	private const string BuyStatusFree = "free";

	private const string BuyStatusCoins = "coins";

	private int m_goodId;

	private int m_cost;

	private bool m_canBuy;

	private EGoodsLimitState m_limitState;

	private readonly List<string> m_descs = new List<string>();

	private int m_desScrollRefreshVersion;

	public override void BindComponent()
	{
		base.BindComponent();
		m_selectable = bind.GetComponent<LButton>("selectable");
		m_ctrlBuy = bind.GetComponent<LUIStateController>("ctrl_buy");
		m_desScrollView = bind.GetComponent<LScrollView>("desScrollView");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_Name", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_iconCost = new LImageBinderWrap<string>("icon_cost", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeSold = new GameObjectBinderWrapBool("active_sold", bind);
		m_onClickBuy = new LButtonBinderWrap<UnityAction>("onClick_buy", bind);
		m_imgAttr = new LImageBinderWrap<string>("img_attr", bind);
		m_activeItem = new GameObjectBinderWrapBool("active_item", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeAttr = new GameObjectBinderWrapBool("active_attr", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
		m_onClickLimit = new LButtonBinderWrap<UnityAction>("onClick_limit", bind);
		m_listDes = new LListBinderModuleWrap<CellScenarioShopDes>("list_des", bind, this);
		m_alphaItem = new CanvasGroupBinderWrapFloat("alpha_item", bind);
		m_activeInfoDebt = new GameObjectBinderWrapBool("active_infoDebt", bind);
		m_activeInfoCommon = new GameObjectBinderWrapBool("active_infoCommon", bind);
		m_txtCostDebt = new LTextMeshProUGUIBinderWrap<string>("txt_costDebt", bind);
		m_iconCostDebt = new LImageBinderWrap<string>("icon_costDebt", bind);
		m_txtCostDebCount = new LTextMeshProUGUIBinderWrap<string>("txt_costDebCount", bind);
		m_txtCost2 = new LTextMeshProUGUIBinderWrap<string>("txt_cost2", bind);
		m_iconCost2 = new LImageBinderWrap<string>("icon_cost2", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDes.Dispose();
	}

	public override void Created()
	{
		m_onClickBuy.Add = OnClickBuy;
		m_onClickLimit.Add = OnClickLimit;
		m_listDes.SetOnAddAction(OnAddDesCell);
		m_selectable.onSelected.AddListener(OnSelected);
		m_selectable.onDeselected.AddListener(OnDselected);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_selectable.onSelected.RemoveListener(OnSelected);
		m_selectable.onDeselected.RemoveListener(OnDselected);
	}

	public virtual void SetData(GrowUpGoodInfo goodInfo, string currencyIcon)
	{
		if (goodInfo == null)
		{
			m_activeItem.Value = false;
			m_activeSold.Value = false;
			m_activeLimit.Value = false;
			m_activeInfoDebt.Value = false;
			m_activeInfoCommon.Value = false;
			m_activeEmpty.Value = true;
			m_alphaItem.Value = 1f;
			SetDesScrollEnabled(enabled: false);
			return;
		}
		m_activeItem.Value = true;
		m_activeEmpty.Value = false;
		m_goodId = goodInfo.id;
		TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(m_goodId);
		if (data == null)
		{
			return;
		}
		m_cost = AzurWorld.scenarioManager.EffectExcuter.GetShopPrice(data.goodstype, data.cost);
		m_imgIcon.Value = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : "");
		m_txtName.Value = data.name.value;
		m_descs.Clear();
		if (data.desc != null)
		{
			foreach (LangString item in data.desc)
			{
				m_descs.Add(item.value);
			}
		}
		m_listDes.Count = m_descs.Count;
		DelayRefreshDesScroll().Forget();
		m_txtCost.Value = m_cost.ToString();
		m_txtCost2.Value = m_cost.ToString();
		if (!string.IsNullOrEmpty(currencyIcon))
		{
			m_iconCost.Value = currencyIcon;
			m_iconCost2.Value = currencyIcon;
		}
		bool flag = m_cost <= 0;
		m_ctrlBuy.SetToUIState(flag ? "free" : "coins");
		m_txtBtn.Value = TDWordsTable.GetValue(flag ? "Cul_Scenario_pageScenarioShop_btnFree" : "Cul_Scenario_pageScenarioShop_btnCost");
		int debtMoney = GetDebtMoney(data.debt);
		bool flag2 = debtMoney > 0;
		m_activeInfoDebt.Value = flag2;
		m_activeInfoCommon.Value = !flag2;
		if (flag2)
		{
			m_txtCostDebt.Value = debtMoney.ToString();
			int num = ((data.debt != null) ? data.debt.Count : 0);
			m_txtCostDebCount.Value = string.Format(TDWordsTable.GetValue("Cul_Scenario_pageScenarioShop_DebCount"), num);
			if (!string.IsNullOrEmpty(currencyIcon))
			{
				m_iconCostDebt.Value = currencyIcon;
			}
		}
		int curTrainStage = AzurWorld.scenarioManager.RuntimeData.CurTrainStage;
		int b = data.latesttime - curTrainStage;
		int num2 = Mathf.Min(data.duration, b);
		bool flag3 = data.duration > 0 && num2 > 0;
		m_activeTime.Value = flag3;
		if (flag3)
		{
			m_txtTime.Value = string.Format(TDWordsTable.GetValue("Cul_Scenario_pageScenarioShop_remainTime"), num2);
		}
		bool flag4 = goodInfo.state == EGrowUpShopGoodState.SellOut;
		m_activeSold.Value = goodInfo.state == EGrowUpShopGoodState.SellOut;
		m_limitState = ((!flag4) ? CheckLimitState(data.goodstype) : EGoodsLimitState.None);
		m_activeLimit.Value = m_limitState != EGoodsLimitState.None;
		m_canBuy = !flag4 && m_limitState == EGoodsLimitState.None;
		m_alphaItem.Value = (m_canBuy ? 1f : 0.6f);
		bool flag5 = data.typeicon != null && data.typeicon.Length != 0 && !string.IsNullOrEmpty(data.typeicon[0]);
		m_activeAttr.Value = flag5;
		if (flag5)
		{
			m_imgAttr.Value = data.typeicon[0];
		}
	}

	public static EGoodsLimitState CheckLimitState(int goodsType)
	{
		GrowUpSubTypeInfo subTypeInfo = AzurWorld.scenarioManager.RuntimeData.growUpShopData.GetSubTypeInfo(goodsType);
		if (subTypeInfo == null)
		{
			return EGoodsLimitState.None;
		}
		if (subTypeInfo.dayBuyMaxTimes > 0 && subTypeInfo.curDayBuyTimes >= subTypeInfo.dayBuyMaxTimes)
		{
			return EGoodsLimitState.DayLimit;
		}
		if (subTypeInfo.totalBuyMaxTimes > 0 && subTypeInfo.curBuyTimes >= subTypeInfo.totalBuyMaxTimes)
		{
			return EGoodsLimitState.TotalLimit;
		}
		return EGoodsLimitState.None;
	}

	private static int GetDebtMoney(Dictionary<int, int> debt)
	{
		if (debt == null || debt.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in debt)
		{
			num += item.Key;
		}
		return num;
	}

	public static bool ShowLimitTipIfNeeded(int goodId)
	{
		TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(goodId);
		if (data == null)
		{
			return false;
		}
		EGoodsLimitState eGoodsLimitState = CheckLimitState(data.goodstype);
		if (eGoodsLimitState == EGoodsLimitState.None)
		{
			return false;
		}
		TDGameEventsCulGoodstype data2 = TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetData(data.goodstype);
		if (data2 == null)
		{
			return false;
		}
		string data3 = ((eGoodsLimitState == EGoodsLimitState.DayLimit) ? data2.limitbydaytips.value : data2.limitbyalltips.value);
		AzurWorld.FlymsgManager.ShowNormalMsg(data3);
		return true;
	}

	private void OnClickLimit()
	{
		if (m_limitState != EGoodsLimitState.None)
		{
			ShowLimitTipIfNeeded(m_goodId);
		}
	}

	private void OnClickBuy()
	{
		if (m_canBuy)
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelShopBuy, VarList.Get().AddInt(m_goodId));
		}
	}

	private void OnAddDesCell(GameObject go, int index, bool isReload, CellScenarioShopDes cell)
	{
		if (index >= 0 && index < m_descs.Count)
		{
			cell.SetData(m_descs.get_Item(index));
		}
	}

	private async UniTaskVoid DelayRefreshDesScroll()
	{
		int version = ++m_desScrollRefreshVersion;
		await UniTask.DelayFrame(1);
		if (version == m_desScrollRefreshVersion && !(m_desScrollView == null))
		{
			RectTransform rectTransform = ((m_desScrollView.viewport != null) ? m_desScrollView.viewport : (m_desScrollView.transform as RectTransform));
			RectTransform content = m_desScrollView.content;
			if (!(rectTransform == null) && !(content == null))
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(content);
				bool desScrollEnabled = rectTransform.rect.height < content.rect.height;
				SetDesScrollEnabled(desScrollEnabled);
			}
		}
	}

	private void SetDesScrollEnabled(bool enabled)
	{
		if (!(m_desScrollView == null))
		{
			if (!enabled)
			{
				m_desScrollView.verticalNormalizedPosition = 1f;
			}
			m_desScrollView.vertical = enabled;
			m_desScrollView.enabled = enabled;
		}
	}

	private void OnSelected()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
		}
	}

	private void OnDselected()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = false;
		}
	}
}
