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

public class StoreGoldWareItem : StoreItem<GoldWareItemData>
{
	public Action<StoreGoldWareItem> BuyOperation;

	public float m_fRefreshTime;

	public bool m_bWaitRefresh;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_pickButton;

	[AutoBind("./ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ItemCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./ValueIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyicon;

	[AutoBind("./Seldout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sellOut;

	[AutoBind("./SurplusGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRemainCount;

	[AutoBind("./SurplusGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateRemainCount;

	[AutoBind("./SurplusGroup/SurplusValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRemianCount;

	[AutoBind("./DaysLater", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDaysLater;

	[AutoBind("./DaysLater/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtComingsoon;

	[AutoBind("./LimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitRoot;

	[AutoBind("./LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitNameTxt;

	[AutoBind("./LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitValueTxt;

	[AutoBind("./Prestige/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtunlockLvName;

	[AutoBind("./Prestige/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtunlockType;

	public Text m_txtunlock;

	[AutoBind("./HomeUnlockConditon/ConditionGroup/LevelText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtLevel;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNew;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQuality;

	[AutoBind("./Discount", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDiscount;

	[AutoBind("./Discount/NumText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtDiscount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_pickButton", OnClickBuyButton);
	}

	private void OnClickBuyButton(UIControllerBase p1)
	{
		Debug.Log("OnClickPickButton");
		OnClick();
		if (BuyOperation != null)
		{
			BuyOperation(this);
		}
	}

	public override void FillItem(GoldWareItemData p1)
	{
		base.FillItem(p1);
		bool flag = SetUnlockState(p1.sellout, p1.lockedType, p1.lockParam1, p1.lockLevel);
		SetItemInfo(p1.info);
		SetLimitTime(p1.maxtimes, p1.limittimes, flag, p1.refreshType, p1.resetParam);
		SetOtherInfo(p1, p1.sellout, flag, p1.showrefresh, p1.refreshTime);
		SetDiscount(p1.hasdiscount, p1.price, p1.normalprice);
		ShowSurplus(p1);
		if ((p1.itemrandom != null) | flag)
		{
			m_goNew.SetActiveSafely(p2: false);
		}
		else
		{
			SetNew(p1.storeitemId);
		}
	}

	private bool SetUnlockState(bool p1, StoreItemUnlockType p2, int p3, int p4)
	{
		bool result = false;
		if (p1)
		{
			m_commonUIState.SetToUIStateExtra("Seldout");
		}
		else
		{
			switch (p2)
			{
			case StoreItemUnlockType.StoreItemUnlockType_None:
				m_commonUIState.SetToUIStateExtra("Normal");
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			{
				m_commonUIState.SetToUIStateExtra("Prestige");
				ConfigDataPrestigeLevelInfo configDataPrestigeLevelInfo = ConfigDataLoader.Instance.GetConfigDataPrestigeLevelInfo(p4);
				if (configDataPrestigeLevelInfo != null)
				{
					m_txtunlockLvName.text = ConfigDataUtils._0024Shb(configDataPrestigeLevelInfo.NameStrKey);
					ConfigDataDistrictInfo configDataDistrictInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo(p3);
					if (configDataDistrictInfo != null)
					{
						m_txtunlockType.text = configDataDistrictInfo.Name;
					}
					else
					{
						m_txtunlockType.text = "??";
					}
				}
				else
				{
					m_txtunlockLvName.text = "??";
				}
				result = true;
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				m_commonUIState.SetToUIStateExtra("HomeUnlockConditon");
				ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p4);
				m_txtLevel.text = ((configDataNumberInfo == null) ? p4.ToString() : ConfigDataUtils._0024Shb(configDataNumberInfo.ComplexStrKey));
				result = true;
				break;
			}
			default:
				m_commonUIState.SetToUIStateExtra("Prestige");
				if (m_txtunlock != null)
				{
					if (p2 == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
					{
						m_txtunlock.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditLockHint);
						if (m_data.itemfix != null)
						{
							int storeItemUnlockParam = m_data.itemfix.Cfg.StoreItemUnlockParam1;
							ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(storeItemUnlockParam);
							if (configDataWayPointEventInfo != null)
							{
								string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StoreWayPointLock);
								if (!string.IsNullOrEmpty(text))
								{
									m_txtunlock.text = string.Format(text, ConfigDataUtils._0024Shb(configDataWayPointEventInfo.NameStrKey));
								}
							}
						}
					}
					else
					{
						m_txtunlock.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditLockHint);
					}
				}
				m_txtunlockType.text = "";
				m_txtunlockLvName.text = "";
				result = true;
				break;
			}
		}
		return result;
	}

	private void SetItemInfo(ItemInfo p1)
	{
		if (p1 != null)
		{
			UIUtility.SetItemIcon(m_imgIcon, p1.ItemId, p1.ItemType);
			m_txtCount.text = p1.Count.ToString();
			int itemRarity = (int)UIUtility.GetItemRarity(p1.ItemId, p1.ItemType);
			if (itemRarity > 0 && itemRarity <= ConstDefine.StoreItemRarityBg.Length)
			{
				m_imgQuality.SetActiveSafely(p2: true);
				m_imgQuality.SetSpriteSafely(AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[itemRarity - 1]));
			}
			else
			{
				m_imgQuality.SetActiveSafely(p2: false);
			}
			string itemName = UIUtility.GetItemName(p1.ItemId, p1.ItemType);
			m_txtName.text = itemName;
			if (itemName.Length >= 8)
			{
				m_txtName.alignment = TextAnchor.MiddleRight;
			}
			else
			{
				m_txtName.alignment = TextAnchor.MiddleCenter;
			}
		}
	}

	private void SetLimitTime(int p1, int p2, bool p3, StoreItemRefreshType p4, int p5)
	{
		if (p1 > 0 && !p3)
		{
			m_limitRoot.SetActiveSafely(p2: true);
			m_limitValueTxt.text = $"({p2}/{p1})";
			switch (p4)
			{
			case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
				m_limitNameTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_WeekBuyLimit), p1);
				break;
			case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
				m_limitNameTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_MonthBuyLimit), p1);
				break;
			case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
				if (p5 == 1)
				{
					string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_DayBuyLimit);
					m_limitNameTxt.text = string.Format(format2, p1);
				}
				else
				{
					string arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit), p1);
					string arg2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
					m_limitNameTxt.text = $"{p5}{arg2}{arg}";
				}
				break;
			default:
			{
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit);
				m_limitNameTxt.text = string.Format(format, p1);
				break;
			}
			}
		}
		else
		{
			m_limitRoot.SetActiveSafely(p2: false);
		}
	}

	public virtual void SetOtherInfo(GoldWareItemData p1, bool p2, bool p3, bool p4, DateTime p5)
	{
		m_txtValue.text = p1.price.ToString();
		string text = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p1.currencyType);
		if (!string.IsNullOrEmpty(text))
		{
			m_currencyicon.sprite = AssetUtility.GetSprite(text);
		}
		m_sellOut.SetActiveSafely(p2 && !p3);
		if (m_sellOut.gameObject.activeSelf)
		{
			m_goDaysLater.SetActiveSafely(p4);
		}
		else
		{
			m_goDaysLater.SetActiveSafely(p2: false);
		}
		m_bWaitRefresh = false;
		m_fRefreshTime = 0f;
		if (m_goDaysLater.gameObject.activeSelf)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(p5 - PlayerContext.GetCurrServerTime()));
			m_fRefreshTime = 1f;
		}
	}

	public void ShowSurplus(GoldWareItemData p1)
	{
		if (p1.itemfix == null)
		{
			m_goRemainCount.SetActiveSafely(p2: false);
			return;
		}
		TimeSpan p2 = p1.itemfix.ShowEndTime - PlayerContext.GetCurrServerTime();
		if (p2.Days > 30)
		{
			m_goRemainCount.SetActiveSafely(p2: false);
			return;
		}
		if (m_stateRemainCount != null)
		{
			if (m_goDaysLater.gameObject.activeSelf)
			{
				m_stateRemainCount.SetToUIStateExtra("Dark");
			}
			else
			{
				m_stateRemainCount.SetToUIStateExtra("Normal");
			}
		}
		m_goRemainCount.SetActiveSafely(p2: true);
		m_txtRemianCount.text = UIUtility.TimeSpanToStringJustDay(p2);
	}

	public void SetDiscount(bool p1, int p2, int p3)
	{
		if (m_data.itemfix != null && m_data.itemfix.Cfg.IncrementalPrices.Count > 0)
		{
			m_goDiscount.SetActiveSafely(p2: false);
			return;
		}
		p1 |= p2 < p3;
		m_goDiscount.SetActiveSafely(p1);
		if (p1)
		{
			m_txtDiscount.text = (10f * (float)p2 / (float)p3).ToString("0.#");
		}
	}

	public void SetNew(int p1)
	{
		if (IsNew(p1))
		{
			m_goNew.SetActiveSafely(p2: true);
			ClearNew(p1);
		}
		else
		{
			m_goNew.SetActiveSafely(p2: false);
		}
	}

	public static void ClearNew(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1);
		if (configDataFixedStoreItemInfo != null)
		{
			if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, configDataFixedStoreItemInfo.ID);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, configDataFixedStoreItemInfo.ID, dayOfYear);
				return;
			}
			if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_OldWorldClassic)
			{
				int p2 = StoreItemRefreshTurnID(null, configDataFixedStoreItemInfo);
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_OldWorldClassicShop, configDataFixedStoreItemInfo.ID);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_OldWorldClassicShop, configDataFixedStoreItemInfo.ID, p2);
				return;
			}
		}
		projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_FixedStore, p1);
	}

	public static bool IsNew(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1);
		if (configDataFixedStoreItemInfo != null)
		{
			if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				int num = projectUPlayerContext.GamePlayer._0024wjD();
				if (!StoreUITask.IsStoreUnlock(StoreId.StoreId_NewPlayerLimitGiftFree) || num < configDataFixedStoreItemInfo.PlayerBuyMinLevel)
				{
					return false;
				}
				int p2;
				return !GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1, out p2);
			}
			if (configDataFixedStoreItemInfo.StoreID == StoreId.StoreId_OldWorldClassic)
			{
				int num2 = StoreItemRefreshTurnID(null, configDataFixedStoreItemInfo);
				if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_OldWorldClassicShop, p1, out var p3))
				{
					return num2 != p3;
				}
				return true;
			}
		}
		return !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_FixedStore, p1);
	}

	public static int StoreItemRefreshTurnID(FixedStoreItem p1, ConfigDataFixedStoreItemInfo p2 = null)
	{
		if (p1 != null)
		{
			if (p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever || p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity || p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_Unknow)
			{
				return 0;
			}
			return p1._0024eIb().DayOfYear;
		}
		if (p2 != null)
		{
			if (p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever || p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity || p2.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Unknow)
			{
				return 0;
			}
			return StoreItemRefreshHelper._0024UDb(p2.StoreItemRefreshType, 0, GameStaticVar.playerContext.GetCurrServerTime(), 0L).DayOfYear;
		}
		return 0;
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
		m_bWaitRefresh = (m_data.refreshTime - PlayerContext.GetCurrServerTime()).TotalSeconds <= 1.0;
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
		m_txtComingsoon.SetTextSafely(string.Format(format, UIUtility.TimeSpanToStringDay2(m_data.refreshTime - currServerTime)));
	}
}
