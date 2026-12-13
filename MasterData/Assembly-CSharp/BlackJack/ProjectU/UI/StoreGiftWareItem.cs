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

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_pickButton;

	[AutoBind("./ValueGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue2;

	[AutoBind("./ValueGroup/ItemValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue1;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItem;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateVoucher;

	[AutoBind("./DaysLater", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDaysLater;

	[AutoBind("./DaysLater/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtComingsoon;

	[AutoBind("./LimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitRoot;

	[AutoBind("./LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtlimitTime;

	[AutoBind("./LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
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
		SetButtonClickListener("m_pickButton", OnClickBuyButton);
	}

	public void OnClickBuyButton(UIControllerBase _1)
	{
		Debug.Log((!m_data.IsFixStoreItem) ? $"[StoreGiftWareItem] OnClickBuyButton: {m_data.ItemCfg.ID} {m_data.ItemCfg.Name}" : string.Format("[StoreGiftWareItem] OnClickBuyButton: FixedStoreItem {0} {1}", (m_data.ItemGold.itemfix.Cfg != null) ? m_data.ItemGold.itemfix.Cfg.ID.ToString() : "-1", (m_data.ItemGold.itemfix.Cfg != null) ? m_data.ItemGold.itemfix.Cfg.Name : "???"));
		OnClick();
		if (m_data.IsFixStoreItem || m_data.ItemCfg.GiftType != GiftType.GiftType_BackFlow || OperateBackFlowUtil.CheckActvityValid())
		{
			if (m_data.IsNewPlayerLimitGift && PlayerContext.GamePlayer._0024VdD() < m_data.PlayerBuyMinLevel)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_NewPlayerGiftBuyLevelTip.GetString(), m_data.PlayerBuyMinLevel));
			}
			else if (BuyOperation != null)
			{
				BuyOperation(this);
			}
		}
	}

	public void ShowVoucher(BagItem _1)
	{
		m_uiStateVoucher.SetToUIStateExtra("Ticket", true);
	}

	public void CheckShowVoucher(GiftWareItemData _1)
	{
		m_uiStateVoucher.SetToUIStateExtra("Monoey", true);
		GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == _1.ItemCfg.GoodsRegisterId);
	}

	public void ShowLimit(GiftWareItemData _1)
	{
		if (_1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime)
		{
			m_limitRoot.SetActiveSafely(_1: true);
			if (_1.RefreshParam == 1)
			{
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_DayBuyLimit);
				m_txtlimitTime.text = string.Format(format, _1.MaxCount);
			}
			else
			{
				string arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit), _1.MaxCount);
				string arg2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
				m_txtlimitTime.text = $"{_1.RefreshParam}{arg2}{arg}";
			}
		}
		else if (_1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime)
		{
			m_limitRoot.SetActiveSafely(_1: true);
			string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_WeekBuyLimit), _1.MaxCount);
			m_txtlimitTime.text = text;
		}
		else if (_1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime)
		{
			m_limitRoot.SetActiveSafely(_1: true);
			string text2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_MonthBuyLimit), _1.MaxCount);
			m_txtlimitTime.text = text2;
		}
		else if (_1.MaxCount > 0)
		{
			m_limitRoot.SetActiveSafely(_1: true);
			string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit);
			m_txtlimitTime.text = string.Format(format2, _1.MaxCount);
		}
		else
		{
			m_limitRoot.SetActiveSafely(_1: false);
		}
		if (m_limitRoot.activeSelf)
		{
			if (!m_bSeldOut)
			{
				m_limitValueTxt.text = $"({_1.BoughtCount}/{_1.MaxCount})";
			}
			else
			{
				m_limitValueTxt.text = $"({_1.MaxCount}/{_1.MaxCount})";
			}
		}
	}

	public static bool IsGiftItemSellOut(GiftStoreItem _1, ConfigDataGiftStoreItemInfo _1, ref ConfigDataGiftStoreItemInfo _1, ref GiftStoreItem _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		_1 = _1;
		_1 = _1;
		int num = _1?.BoughtNum ?? 0;
		if (_1.Count > 0 && num >= _1.Count)
		{
			return true;
		}
		if (_1.Group > 0)
		{
			_1 = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1.Group);
			if (_1 == null)
			{
				return false;
			}
			_1 = playerContext.GamePlayer._0024TTD(_1.ID);
			if (_1 == null)
			{
				return false;
			}
			if (_1.Count > 0 && _1.BoughtNum >= _1.Count)
			{
				return true;
			}
		}
		return false;
	}

	public void ShowSeldOutAndRefresh(GiftWareItemData _1)
	{
		m_bSeldOut = false;
		m_bWaitRefresh = false;
		m_goNew.SetActiveSafely(_1: false);
		m_goRedMark.SetActiveSafely(_1: false);
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		m_fRefreshTime = 0f;
		m_goSurplusGroup.SetActiveSafely(_1: false);
		if (_1.StartSaleTime > currServerTime)
		{
			if (_1.Price > 0.0)
			{
				m_commonUIState.SetToUIStateExtra("DaysLater");
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("DaysLaterFree");
			}
			TimeSpan timeSpan = _1.StartSaleTime - currServerTime;
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(timeSpan));
			m_fRefreshTime = 1f;
		}
		else if (_1.EndSaleTime > currServerTime)
		{
			if (_1.IsFixStoreItem)
			{
				if (_1.ItemGold.sellout)
				{
					if (_1.RefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever)
					{
						if (_1.Price > 0.0)
						{
							m_commonUIState.SetToUIStateExtra("DaysLaterAndSeldout");
						}
						else
						{
							m_commonUIState.SetToUIStateExtra("DaysLaterAndSeldoutFree");
						}
						string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
						m_txtComingsoon.text = string.Format(format2, UIUtility.TimeSpanToStringDay2(_1.ItemGold.refreshTime - PlayerContext.GetCurrServerTime()));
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
					bool flag = (_1.IsLevelGift || _1.IsNewPlayerLimitGift) && PlayerContext.GamePlayer._0024VdD() < _1.PlayerBuyMinLevel;
					if (_1.Price > 0.0)
					{
						m_commonUIState.SetToUIStateExtra(flag ? "Grey" : "Normal");
					}
					else
					{
						m_commonUIState.SetToUIStateExtra(flag ? "GreyFree" : "Free");
					}
					ShowSurplus(_1);
					UpdateNewState(_1.ItemGold);
				}
				return;
			}
			ConfigDataGiftStoreItemInfo _2 = null;
			GiftStoreItem _3 = null;
			if (IsGiftItemSellOut(_1.StoreItem, _1.ItemCfg, ref _2, ref _3))
			{
				if (_2.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever && _2.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_OperationalActivity)
				{
					m_commonUIState.SetToUIStateExtra("DaysLaterAndSeldout");
					if (_3 != null)
					{
						string format3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
						m_txtComingsoon.text = string.Format(format3, UIUtility.TimeSpanToStringDay2(_3.NextRefreshTime - PlayerContext.GetCurrServerTime()));
						m_fRefreshTime = 1f;
					}
				}
				else
				{
					m_commonUIState.SetToUIStateExtra("Seldout");
				}
				m_bSeldOut = true;
			}
			else
			{
				bool flag2 = (_1.IsLevelGift || _1.IsNewPlayerLimitGift) && PlayerContext.GamePlayer._0024VdD() < _1.PlayerBuyMinLevel;
				m_commonUIState.SetToUIStateExtra(flag2 ? "Grey" : "Normal");
				ShowSurplus(_1);
				UpdateNewState(_1);
			}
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

	protected virtual void UpdateNewState(GiftWareItemData _1)
	{
		bool flag = _1.ItemCfg.GiftType != GiftType.GiftType_BackFlow;
		int num = StoreItemRefreshTurnID(_1.StoreItem, _1.ItemCfg);
		if (IsNew(_1.ItemCfg.ID, num, flag))
		{
			if (_1.ItemCfg.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
			{
				ClearNew(_1.ItemCfg.ID, num, flag);
			}
			m_goNew.SetActiveSafely(_1: true);
		}
		else
		{
			m_goNew.SetActiveSafely(_1: false);
		}
	}

	protected virtual void UpdateNewState(GoldWareItemData _1)
	{
		int num = StoreGoldWareItem.StoreItemRefreshTurnID(_1.itemfix);
		if (IsNew(_1.storeitemId, num, _1: false, GameFunctionType.GameFunctionType_FixedStore))
		{
			ClearNew(_1.storeitemId, num, _1: false, GameFunctionType.GameFunctionType_FixedStore);
			m_goRedMark.SetActiveSafely(_1: true);
		}
		else
		{
			m_goRedMark.SetActiveSafely(_1: false);
		}
	}

	public override void FillItem(GiftWareItemData _1)
	{
		base.FillItem(_1);
		StopAllCoroutines();
		m_data.ActionOnRefreshGiftNewState = UpdateNewState;
		_ = _1.BoughtCount;
		PlayerContext.GetCurrServerTime();
		m_txtName.text = _1.Name;
		Text txtValue = m_txtValue1;
		string text = (m_txtValue2.text = _1.Price.ToString());
		txtValue.text = text;
		m_imgItem.SetSpriteSafely(AssetUtility.GetSprite(_1.Icon));
		if (_1.IsFixStoreItem)
		{
			m_uiStateVoucher.SetToUIStateExtra("Monoey", true);
			ShowSeldOutAndRefresh(_1);
			ShowLimit(_1);
			m_goDiscountLabel.SetActiveSafely(_1: false);
			return;
		}
		CheckShowVoucher(_1);
		ShowSeldOutAndRefresh(_1);
		ShowLimit(_1);
		m_goDiscountLabel.SetActiveSafely(!m_bSeldOut && _1.ItemCfg.Lable == LabelType.LabelType_Discount);
		if (m_goDiscountLabel.activeSelf)
		{
			m_txtDiscountNum.text = _1.ItemCfg.Discount.ToString("0.#");
		}
	}

	public virtual void ShowSurplus(GiftWareItemData _1)
	{
		if (_1.HasEndSaleTime)
		{
			m_goSurplusGroup.SetActiveSafely(_1: true);
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
			TimeSpan timeSpan = _1.EndSaleTime - PlayerContext.GetCurrServerTime();
			m_txtSurplusValue.text = timeSpan.Days + 1 + text;
		}
		if (_1.IsFixStoreItem && _1.IsNewPlayerLimitGift && PlayerContext.GamePlayer._0024VdD() < _1.PlayerBuyMinLevel)
		{
			m_commonUIState.SetToUIStateExtra("GreyFree");
		}
	}

	public static int StoreItemRefreshTurnID(GiftStoreItem _1, ConfigDataGiftStoreItemInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity && _1.GiftType == GiftType.GiftType_BackFlow)
		{
			LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
			if (backFlowActivityBase == null)
			{
				return 0;
			}
			if (backFlowActivityBase._0024tce() == null)
			{
				return 0;
			}
			DateTime dateTime = backFlowActivityBase._0024gCe();
			return dateTime.DayOfYear + dateTime.Year * 1000;
		}
		if (_1.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever || _1.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity || _1.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			return 0;
		}
		return _1?.NextRefreshTime.DayOfYear ?? StoreItemRefreshHelper._0024Ndb(_1.StoreItemRefreshType, _1.StoreItemRefreshParam, projectUPlayerContext.GetCurrServerTime(), 0L).DayOfYear;
	}

	public static void ClearNew(int _1, int _1, bool _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_RMBGift)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_RMBGift:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
			if (configDataGiftStoreItemInfo != null && configDataGiftStoreItemInfo.StoreId == StoreId.StoreId_NewPlayerLimitGift && configDataGiftStoreItemInfo.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
			{
				GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, configDataGiftStoreItemInfo.ID);
				GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, configDataGiftStoreItemInfo.ID, _1);
				return;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_FixedStore:
		{
			ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_1);
			if (configDataFixedStoreItemInfo != null && configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				projectUPlayerContext.GamePlayer._0024pUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, configDataFixedStoreItemInfo.ID);
				projectUPlayerContext.GamePlayer._0024OUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, configDataFixedStoreItemInfo.ID, _1);
				return;
			}
			break;
		}
		}
		int _2 = 0;
		if (projectUPlayerContext.GamePlayer._0024PUd(_1, _1, out _2))
		{
			int num = _1;
			if (_2 > 0)
			{
				if (_1 != _2)
				{
					if (_1)
					{
						num = 0;
					}
					projectUPlayerContext.GamePlayer._0024pUd(_1, _1);
					projectUPlayerContext.GamePlayer._0024OUd(_1, _1, num);
				}
			}
			else if (_2 == 0 && !_1)
			{
				projectUPlayerContext.GamePlayer._0024pUd(_1, _1);
				projectUPlayerContext.GamePlayer._0024OUd(_1, _1, num);
			}
		}
		else
		{
			projectUPlayerContext.GamePlayer._0024OUd(_1, _1, (!_1) ? _1 : 0);
		}
	}

	public static bool IsNew(int _1, int _1, bool _1 = true, GameFunctionType _1 = GameFunctionType.GameFunctionType_RMBGift)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_FixedStore:
		{
			ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_1);
			if (configDataFixedStoreItemInfo == null)
			{
				break;
			}
			if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_LevelGiftFree)
			{
				int num3 = projectUPlayerContext.GamePlayer._0024VdD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_LevelGiftFree) || num3 < configDataFixedStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
			}
			else if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				int num4 = projectUPlayerContext.GamePlayer._0024VdD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_NewPlayerLimitGiftFree) || num4 < configDataFixedStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
				int _3;
				return !GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, _1, out _3);
			}
			break;
		}
		case GameFunctionType.GameFunctionType_RMBGift:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
			if (configDataGiftStoreItemInfo == null)
			{
				break;
			}
			if (configDataGiftStoreItemInfo.StoreId == StoreId.StoreId_LevelGift)
			{
				int num = projectUPlayerContext.GamePlayer._0024VdD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_LevelGift) || num < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.StoreId == StoreId.StoreId_NewPlayerLimitGift)
			{
				int num2 = projectUPlayerContext.GamePlayer._0024VdD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_NewPlayerLimitGift) || num2 < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
				int _2;
				return !GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, configDataGiftStoreItemInfo.ID, out _2);
			}
			break;
		}
		}
		int _4 = 0;
		if (projectUPlayerContext.GamePlayer._0024PUd(_1, _1, out _4))
		{
			if (_1 && _4 == 0)
			{
				return false;
			}
			return _4 != _1;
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
		if (m_data.StartSaleTime > currServerTime)
		{
			TimeSpan timeSpan = m_data.StartSaleTime - currServerTime;
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(timeSpan));
			m_bWaitRefresh = timeSpan.TotalSeconds <= 1.0;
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
						string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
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
			ConfigDataGiftStoreItemInfo  = null;
			GiftStoreItem _2 = null;
			if (IsGiftItemSellOut(m_data.StoreItem, m_data.ItemCfg, ref , ref _2))
			{
				if (m_data.ItemCfg.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever && .StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_OperationalActivity && _2 != null)
				{
					string format3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
					TimeSpan timeSpan2 = _2.NextRefreshTime - PlayerContext.GetCurrServerTime();
					m_txtComingsoon.text = string.Format(format3, UIUtility.TimeSpanToStringDay2(timeSpan2));
					m_bWaitRefresh = timeSpan2.TotalSeconds <= 1.0;
				}
			}
			else
			{
				m_bWaitRefresh = true;
			}
		}
	}
}
