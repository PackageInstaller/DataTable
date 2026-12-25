using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreGiftWareItem : StoreItem<GiftWareItemData>
{
	public Action<StoreGiftWareItem> BuyOperation;

	public float m_fRefreshTime;

	public bool m_bWaitRefresh;

	public bool m_bSeldOut;

	private bool m_useNewLayout;

	private readonly CommonItemIconUIController[] m_rewardItems = new CommonItemIconUIController[3];

	private readonly Vector2[] m_rewardPositions = new Vector2[3];

	[AutoBind("./Old", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_oldRoot;

	[AutoBind("./New", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_newRoot;

	[AutoBind("./New/ValueGroup/OriginalPrice", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_originalPrice;

	[AutoBind("./New/Add", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_moreRewards;

	[AutoBind("./Old/ValueGroup/ItemValueText1", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_oldValue1;

	[AutoBind("./Old/ValueGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_oldValue2;

	[AutoBind("./New/ValueGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_newValue2;

	[AutoBind("./Old/ItemIconImage", AutoBindAttribute.InitState.NotInit, true)]
	private Image m_oldItemIcon;

	[AutoBind("./New/ItemIconImage", AutoBindAttribute.InitState.NotInit, true)]
	private Image m_newItemIcon;

	[AutoBind("./Old/ValueGroup", AutoBindAttribute.InitState.NotInit, true)]
	private CommonUIStateController m_oldVoucherState;

	[AutoBind("./New/ValueGroup", AutoBindAttribute.InitState.NotInit, true)]
	private CommonUIStateController m_newVoucherState;

	[AutoBind("./Old/LimitGroup", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_oldLimitRoot;

	[AutoBind("./New/LimitGroup", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_newLimitRoot;

	[AutoBind("./Old/LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_oldLimitTitle;

	[AutoBind("./New/LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_newLimitTitle;

	[AutoBind("./Old/LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_oldLimitValue;

	[AutoBind("./New/LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_newLimitValue;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_pickButton;

	[AutoBind("./ValueGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtValue2;

	[AutoBind("./ValueGroup/ItemValueText1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtValue1;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_imgItem;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_uiStateVoucher;

	[AutoBind("./DaysLater", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDaysLater;

	[AutoBind("./DaysLater/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtComingsoon;

	[AutoBind("./LimitGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_limitRoot;

	[AutoBind("./LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtlimitTime;

	[AutoBind("./LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_limitValueTxt;

	[AutoBind("./SurplusGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSurplusGroup;

	[AutoBind("./SurplusGroup/SurplusValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSurplusValue;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNew;

	[AutoBind("./TehuiImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDiscountLabel;

	[AutoBind("./TehuiImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDiscountNum;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SelectGiftLayout(p1: false);
		if (m_newRoot != null)
		{
			for (int i = 0; i < m_rewardPositions.Length; i++)
			{
				m_rewardPositions[i] = ((RectTransform)m_newRoot.transform.Find("Dummy" + (i + 1))).anchoredPosition;
			}
		}
		SetButtonClickListener("m_pickButton", OnClickBuyButton);
	}

	private void SelectGiftLayout(bool p1)
	{
		m_newRoot.SetActiveSafely(p1);
		m_oldRoot.SetActiveSafely(!p1);
		if (m_useNewLayout != p1 || !(m_imgItem != null))
		{
			m_useNewLayout = p1;
			m_txtValue2 = (p1 ? m_newValue2 : (m_oldValue2 ?? m_txtValue2));
			m_imgItem = (p1 ? m_newItemIcon : (m_oldItemIcon ?? m_imgItem));
			m_uiStateVoucher = (p1 ? m_newVoucherState : (m_oldVoucherState ?? m_uiStateVoucher));
			m_limitRoot = (p1 ? m_newLimitRoot : (m_oldLimitRoot ?? m_limitRoot));
			m_txtlimitTime = (p1 ? m_newLimitTitle : (m_oldLimitTitle ?? m_txtlimitTime));
			m_limitValueTxt = (p1 ? m_newLimitValue : (m_oldLimitValue ?? m_limitValueTxt));
			if (!p1)
			{
				m_txtValue1 = m_oldValue1 ?? m_txtValue1;
			}
		}
	}

	private void RefreshSpecialGift(GiftWareItemData p1, double p2)
	{
		bool flag = m_goDiscountLabel.activeSelf && p1.ItemCfg.Discount > 0.0 && p1.ItemCfg.Discount < 10.0;
		m_originalPrice.SetTextSafely(flag ? (p2 * 10.0 / p1.ItemCfg.Discount).ToString("0") : string.Empty);
		m_originalPrice.SetActiveSafely(flag);
		m_moreRewards.SetActiveSafely(p1.ItemCfg.Reward.Count > m_rewardItems.Length);
		int num = Math.Min(p1.ItemCfg.Reward.Count, m_rewardItems.Length);
		float x = ((num > 0 && num < m_rewardItems.Length) ? ((0f - (m_rewardPositions[0].x + m_rewardPositions[num - 1].x)) * 0.5f) : 0f);
		for (int i = 0; i < m_rewardItems.Length; i++)
		{
			RectTransform rectTransform = (RectTransform)m_newRoot.transform.Find("Dummy" + (i + 1));
			rectTransform.anchoredPosition = m_rewardPositions[i] + new Vector2(x, 0f);
			rectTransform.SetActiveSafely(i < p1.ItemCfg.Reward.Count);
			if (i < p1.ItemCfg.Reward.Count)
			{
				if (m_rewardItems[i] == null)
				{
					m_rewardItems[i] = UIUtility.AttachCommonItemIconCtrl(rectTransform, p2: false, p3: true);
				}
				m_rewardItems[i].SetItemInfo(p1.ItemCfg.Reward.get_Item(i));
			}
		}
	}

	public void OnClickBuyButton(UIControllerBase p1)
	{
		Debug.Log((!m_data.IsFixStoreItem) ? $"[StoreGiftWareItem] OnClickBuyButton: {m_data.ItemCfg.ID} {m_data.ItemCfg.Name}" : string.Format("[StoreGiftWareItem] OnClickBuyButton: FixedStoreItem {0} {1}", (m_data.ItemGold.itemfix.Cfg != null) ? m_data.ItemGold.itemfix.Cfg.ID.ToString() : "-1", (m_data.ItemGold.itemfix.Cfg != null) ? m_data.ItemGold.itemfix.Cfg.Name : "???"));
		OnClick();
		if (m_data.IsFixStoreItem || m_data.ItemCfg.GiftType != GiftType.GiftType_BackFlow || OperateBackFlowUtil.CheckActvityValid())
		{
			if (m_data.IsNewPlayerLimitGift && PlayerContext.GamePlayer._0024wjD() < m_data.PlayerBuyMinLevel)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_NewPlayerGiftBuyLevelTip.GetString(), m_data.PlayerBuyMinLevel));
			}
			else if (BuyOperation != null)
			{
				BuyOperation(this);
			}
		}
	}

	public void ShowVoucher(BagItem p1)
	{
		m_uiStateVoucher.SetToUIStateExtra("Ticket", p2: true);
	}

	public void CheckShowVoucher(GiftWareItemData p1)
	{
		m_uiStateVoucher.SetToUIStateExtra("Monoey", p2: true);
		GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == p1.ItemCfg.GoodsRegisterId);
	}

	public void ShowLimit(GiftWareItemData p1)
	{
		if (p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime)
		{
			m_limitRoot.SetActiveSafely(p2: true);
			if (p1.RefreshParam == 1)
			{
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_DayBuyLimit);
				m_txtlimitTime.text = string.Format(format, p1.MaxCount);
			}
			else
			{
				string arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit), p1.MaxCount);
				string arg2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
				m_txtlimitTime.text = $"{p1.RefreshParam}{arg2}{arg}";
			}
		}
		else if (p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime)
		{
			m_limitRoot.SetActiveSafely(p2: true);
			string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_WeekBuyLimit), p1.MaxCount);
			m_txtlimitTime.text = text;
		}
		else if (p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime)
		{
			m_limitRoot.SetActiveSafely(p2: true);
			string text2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_MonthBuyLimit), p1.MaxCount);
			m_txtlimitTime.text = text2;
		}
		else if (p1.MaxCount > 0)
		{
			m_limitRoot.SetActiveSafely(p2: true);
			string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit);
			m_txtlimitTime.text = string.Format(format2, p1.MaxCount);
		}
		else
		{
			m_limitRoot.SetActiveSafely(p2: false);
		}
		if (m_limitRoot.activeSelf)
		{
			if (!m_bSeldOut)
			{
				m_limitValueTxt.text = $"({p1.BoughtCount}/{p1.MaxCount})";
			}
			else
			{
				m_limitValueTxt.text = $"({p1.MaxCount}/{p1.MaxCount})";
			}
		}
	}

	public static bool IsGiftItemSellOut(GiftStoreItem p1, ConfigDataGiftStoreItemInfo p2, ref ConfigDataGiftStoreItemInfo p3, ref GiftStoreItem p4)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		p3 = p2;
		p4 = p1;
		int num = p1?.BoughtNum ?? 0;
		if (p2.Count > 0 && num >= p2.Count)
		{
			return true;
		}
		if (p2.Group > 0)
		{
			p3 = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p2.Group);
			if (p3 == null)
			{
				return false;
			}
			p4 = playerContext.GamePlayer._0024nae(p3.ID);
			if (p4 == null)
			{
				return false;
			}
			if (p3.Count > 0 && p4.BoughtNum >= p3.Count)
			{
				return true;
			}
		}
		return false;
	}

	public void ShowSeldOutAndRefresh(GiftWareItemData p1)
	{
		m_bSeldOut = false;
		m_bWaitRefresh = false;
		m_goNew.SetActiveSafely(p2: false);
		m_goRedMark.SetActiveSafely(p2: false);
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		m_fRefreshTime = 0f;
		m_goSurplusGroup.SetActiveSafely(p2: false);
		if (p1.StartSaleTime > currServerTime)
		{
			if (p1.Price > 0.0)
			{
				m_commonUIState.SetToUIStateExtra("DaysLater");
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("DaysLaterFree");
			}
			TimeSpan p2 = p1.StartSaleTime - currServerTime;
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(p2));
			m_fRefreshTime = 1f;
		}
		else if (p1.EndSaleTime > currServerTime)
		{
			if (p1.IsFixStoreItem)
			{
				if (p1.ItemGold.sellout)
				{
					if (p1.RefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever)
					{
						if (p1.Price > 0.0)
						{
							m_commonUIState.SetToUIStateExtra("DaysLaterAndSeldout");
						}
						else
						{
							m_commonUIState.SetToUIStateExtra("DaysLaterAndSeldoutFree");
						}
						string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
						m_txtComingsoon.text = string.Format(format2, UIUtility.TimeSpanToStringDay2(p1.ItemGold.refreshTime - PlayerContext.GetCurrServerTime()));
						m_fRefreshTime = 1f;
					}
					else
					{
						m_commonUIState.SetToUIStateExtra("Seldout");
					}
					m_bSeldOut = true;
				}
				else
				{
					bool flag = (p1.IsLevelGift || p1.IsNewPlayerLimitGift) && PlayerContext.GamePlayer._0024wjD() < p1.PlayerBuyMinLevel;
					if (p1.Price > 0.0)
					{
						m_commonUIState.SetToUIStateExtra(flag ? "Grey" : "Normal");
					}
					else
					{
						m_commonUIState.SetToUIStateExtra(flag ? "GreyFree" : "Free");
					}
					ShowSurplus(p1);
					UpdateNewState(p1.ItemGold);
				}
				return;
			}
			ConfigDataGiftStoreItemInfo p3 = null;
			GiftStoreItem p4 = null;
			if (IsGiftItemSellOut(p1.StoreItem, p1.ItemCfg, ref p3, ref p4))
			{
				if (p3.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever && p3.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_OperationalActivity)
				{
					m_commonUIState.SetToUIStateExtra("DaysLaterAndSeldout");
					if (p4 != null)
					{
						string format3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
						m_txtComingsoon.text = string.Format(format3, UIUtility.TimeSpanToStringDay2(p4.NextRefreshTime - PlayerContext.GetCurrServerTime()));
						m_fRefreshTime = 1f;
					}
				}
				else
				{
					m_commonUIState.SetToUIStateExtra("Seldout");
				}
				m_bSeldOut = true;
				return;
			}
			bool flag2 = (p1.IsLevelGift || p1.IsNewPlayerLimitGift) && PlayerContext.GamePlayer._0024wjD() < p1.PlayerBuyMinLevel;
			CommonUIStateController commonUIState = m_commonUIState;
			string p5;
			if (flag2)
			{
				p5 = "Grey";
			}
			else if (m_useNewLayout)
			{
				p5 = ((p1.ItemCfg.DisplayGrade == 1) ? "Normal2" : "Normal3");
			}
			else
			{
				p5 = "Normal";
			}
			commonUIState.SetToUIStateExtra(p5);
			ShowSurplus(p1);
			UpdateNewState(p1);
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Seldout");
			m_bSeldOut = true;
		}
	}

	private void UpdateNewState()
	{
		if (m_data.IsFixStoreItem)
		{
			UpdateNewState(m_data.ItemGold);
		}
		else if (m_data.ItemCfg != null)
		{
			UpdateNewState(m_data);
		}
	}

	protected virtual void UpdateNewState(GiftWareItemData p1)
	{
		bool p2 = p1.ItemCfg.GiftType != GiftType.GiftType_BackFlow;
		int p3 = StoreItemRefreshTurnID(p1.StoreItem, p1.ItemCfg);
		if (IsNew(p1.ItemCfg.ID, p3, p2))
		{
			if (p1.ItemCfg.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
			{
				ClearNew(p1.ItemCfg.ID, p3, p2);
			}
			m_goNew.SetActiveSafely(p2: true);
		}
		else
		{
			m_goNew.SetActiveSafely(p2: false);
		}
	}

	protected virtual void UpdateNewState(GoldWareItemData p1)
	{
		int p2 = StoreGoldWareItem.StoreItemRefreshTurnID(p1.itemfix);
		if (IsNew(p1.storeitemId, p2, p3: false, GameFunctionType.GameFunctionType_FixedStore))
		{
			ClearNew(p1.storeitemId, p2, p3: false, GameFunctionType.GameFunctionType_FixedStore);
			m_goRedMark.SetActiveSafely(p2: true);
		}
		else
		{
			m_goRedMark.SetActiveSafely(p2: false);
		}
	}

	public override void FillItem(GiftWareItemData p1)
	{
		SelectGiftLayout(m_newRoot != null && !p1.IsFixStoreItem && p1.ItemCfg.StoreId == StoreId.StoreId_SpGift);
		base.FillItem(p1);
		StopAllCoroutines();
		m_data.ActionOnRefreshGiftNewState = UpdateNewState;
		_ = p1.BoughtCount;
		PlayerContext.GetCurrServerTime();
		m_txtName.SetTextSafely(p1.Name);
		double price = p1.Price;
		if (!m_useNewLayout)
		{
			m_txtValue1.SetTextSafely(p1.Price.ToString());
		}
		m_txtValue2.SetTextSafely(p1.Price.ToString());
		m_imgItem.SetSpriteSafely(AssetUtility.GetSprite(p1.Icon));
		if (p1.IsFixStoreItem)
		{
			m_uiStateVoucher.SetToUIStateExtra("Monoey", p2: true);
			ShowSeldOutAndRefresh(p1);
			ShowLimit(p1);
			m_goDiscountLabel.SetActiveSafely(p2: false);
		}
		else
		{
			CheckShowVoucher(p1);
			ShowSeldOutAndRefresh(p1);
			ShowLimit(p1);
			m_goDiscountLabel.SetActiveSafely(!m_bSeldOut && p1.ItemCfg.Lable == LabelType.LabelType_Discount && (!m_useNewLayout || (p1.ItemCfg.Discount > 0.0 && p1.ItemCfg.Discount < 10.0)));
			if (m_goDiscountLabel.activeSelf)
			{
				m_txtDiscountNum.SetTextSafely(p1.ItemCfg.Discount.ToString("0.#"));
			}
		}
		if (m_useNewLayout)
		{
			RefreshSpecialGift(p1, price);
		}
	}

	public virtual void ShowSurplus(GiftWareItemData p1)
	{
		if (p1.HasEndSaleTime)
		{
			m_goSurplusGroup.SetActiveSafely(p2: true);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
			TimeSpan timeSpan = p1.EndSaleTime - PlayerContext.GetCurrServerTime();
			m_txtSurplusValue.text = timeSpan.Days + 1 + text;
			if (m_useNewLayout)
			{
				m_fRefreshTime = 1f;
			}
		}
		if (p1.IsFixStoreItem && p1.IsNewPlayerLimitGift && PlayerContext.GamePlayer._0024wjD() < p1.PlayerBuyMinLevel)
		{
			m_commonUIState.SetToUIStateExtra("GreyFree");
		}
	}

	public static int StoreItemRefreshTurnID(GiftStoreItem p1, ConfigDataGiftStoreItemInfo p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity && p2.GiftType == GiftType.GiftType_BackFlow)
		{
			LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
			if (backFlowActivityBase == null)
			{
				return 0;
			}
			if (backFlowActivityBase._0024uJe() == null)
			{
				return 0;
			}
			DateTime dateTime = backFlowActivityBase._0024hke();
			return dateTime.DayOfYear + dateTime.Year * 1000;
		}
		if (p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever || p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity || p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			return 0;
		}
		return p1?.NextRefreshTime.DayOfYear ?? StoreItemRefreshHelper._0024UDb(p2.StoreItemRefreshType, p2.StoreItemRefreshParam, projectUPlayerContext.GetCurrServerTime(), 0L).DayOfYear;
	}

	public static void ClearNew(int p1, int p2, bool p3, GameFunctionType p4 = GameFunctionType.GameFunctionType_RMBGift)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		switch (p4)
		{
		case GameFunctionType.GameFunctionType_RMBGift:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
			if (configDataGiftStoreItemInfo != null && configDataGiftStoreItemInfo.StoreId == StoreId.StoreId_NewPlayerLimitGift && configDataGiftStoreItemInfo.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
			{
				GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, configDataGiftStoreItemInfo.ID);
				GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, configDataGiftStoreItemInfo.ID, p2);
				return;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_FixedStore:
		{
			ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1);
			if (configDataFixedStoreItemInfo != null && configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, configDataFixedStoreItemInfo.ID);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, configDataFixedStoreItemInfo.ID, p2);
				return;
			}
			break;
		}
		}
		int p5 = 0;
		if (projectUPlayerContext.GamePlayer._0024BAD(p4, p1, out p5))
		{
			int p6 = p2;
			if (p5 > 0)
			{
				if (p2 != p5)
				{
					if (p3)
					{
						p6 = 0;
					}
					projectUPlayerContext.GamePlayer._0024bAD(p4, p1);
					projectUPlayerContext.GamePlayer._0024AAD(p4, p1, p6);
				}
			}
			else if (p5 == 0 && !p3)
			{
				projectUPlayerContext.GamePlayer._0024bAD(p4, p1);
				projectUPlayerContext.GamePlayer._0024AAD(p4, p1, p6);
			}
		}
		else
		{
			projectUPlayerContext.GamePlayer._0024AAD(p4, p1, (!p3) ? p2 : 0);
		}
	}

	public static bool IsNew(int p1, int p2, bool p3 = true, GameFunctionType p4 = GameFunctionType.GameFunctionType_RMBGift)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		switch (p4)
		{
		case GameFunctionType.GameFunctionType_FixedStore:
		{
			ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1);
			if (configDataFixedStoreItemInfo == null)
			{
				break;
			}
			if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_LevelGiftFree)
			{
				int num3 = projectUPlayerContext.GamePlayer._0024wjD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_LevelGiftFree) || num3 < configDataFixedStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
			}
			else if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				int num4 = projectUPlayerContext.GamePlayer._0024wjD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_NewPlayerLimitGiftFree) || num4 < configDataFixedStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
				int p6;
				return !GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1, out p6);
			}
			break;
		}
		case GameFunctionType.GameFunctionType_RMBGift:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
			if (configDataGiftStoreItemInfo == null)
			{
				break;
			}
			if (configDataGiftStoreItemInfo.StoreId == StoreId.StoreId_LevelGift)
			{
				int num = projectUPlayerContext.GamePlayer._0024wjD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_LevelGift) || num < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.StoreId == StoreId.StoreId_NewPlayerLimitGift)
			{
				int num2 = projectUPlayerContext.GamePlayer._0024wjD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_NewPlayerLimitGift) || num2 < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
				int p5;
				return !GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, configDataGiftStoreItemInfo.ID, out p5);
			}
			break;
		}
		}
		int p7 = 0;
		if (projectUPlayerContext.GamePlayer._0024BAD(p4, p1, out p7))
		{
			if (p3 && p7 == 0)
			{
				return false;
			}
			return p7 != p2;
		}
		return true;
	}

	public void LateUpdate()
	{
		if (m_fRefreshTime > 0f)
		{
			m_fRefreshTime -= Time.deltaTime;
			if (m_fRefreshTime <= 0f)
			{
				UpdateRefreshTimer();
				m_fRefreshTime = 1f;
			}
		}
	}

	private void UpdateRefreshTimer()
	{
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		m_bWaitRefresh = false;
		if (m_useNewLayout && m_data.StartSaleTime <= currServerTime && !m_bSeldOut)
		{
			m_bWaitRefresh = m_goDaysLater.activeSelf || m_data.EndSaleTime <= currServerTime;
			if (!m_bWaitRefresh)
			{
				ShowSurplus(m_data);
			}
		}
		else if (m_data.StartSaleTime > currServerTime)
		{
			TimeSpan p = m_data.StartSaleTime - currServerTime;
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(p));
			m_bWaitRefresh = p.TotalSeconds <= 1.0;
		}
		else
		{
			if (!(m_data.EndSaleTime > currServerTime))
			{
				return;
			}
			if (m_data.IsFixStoreItem)
			{
				if (m_data.ItemGold.sellout)
				{
					if (m_data.RefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever)
					{
						string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
						m_txtComingsoon.text = string.Format(format2, UIUtility.TimeSpanToStringDay2(m_data.ItemGold.refreshTime - PlayerContext.GetCurrServerTime()));
						m_fRefreshTime = 1f;
					}
				}
				else
				{
					m_bWaitRefresh = true;
				}
				return;
			}
			ConfigDataGiftStoreItemInfo p2 = null;
			GiftStoreItem p3 = null;
			if (IsGiftItemSellOut(m_data.StoreItem, m_data.ItemCfg, ref p2, ref p3))
			{
				if (m_data.ItemCfg.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever && p2.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_OperationalActivity && p3 != null)
				{
					string format3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
					TimeSpan p4 = p3.NextRefreshTime - PlayerContext.GetCurrServerTime();
					m_txtComingsoon.text = string.Format(format3, UIUtility.TimeSpanToStringDay2(p4));
					m_bWaitRefresh = p4.TotalSeconds <= 1.0;
				}
			}
			else
			{
				m_bWaitRefresh = true;
			}
		}
	}
}
