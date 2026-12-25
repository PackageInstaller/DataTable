using System;
using System.Collections.Generic;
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

public class StoreExchangeWareItem2 : StoreItem<StoreExchangeItemData2>
{
	public Action<StoreExchangeWareItem2> BuyOperation;

	public float m_fRefreshTime;

	public bool m_bWaitRefresh;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_pickButton;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ItemCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./ValueItemLayoutGroup/ValueIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyicon1;

	[AutoBind("./ValueItemLayoutGroup/ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue1;

	[AutoBind("./ValueItemLayoutGroup/ValueIconImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyicon2;

	[AutoBind("./ValueItemLayoutGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue2;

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

	public override void FillItem(StoreExchangeItemData2 p1)
	{
		base.FillItem(p1);
		bool flag = SetUnlockState(p1.sellout, p1.lockedType, p1.lockParam1, p1.lockLevel);
		SetItemInfo(p1.goodsItemInfo);
		SetLimitTime(p1.maxLimitExchangeTimes, p1.currentExchangeTimes, flag, p1.refreshType, p1.itemfix.ResetParam);
		SetOtherInfo(p1.materialItemInfos, p1.sellout, flag, p1.itemfix._0024DIb(), p1.itemfix._0024eIb());
		SetDiscount();
		ShowSurplus(p1);
		if (flag)
		{
			m_goNew.SetActiveSafely(p2: false);
		}
		else
		{
			SetNew(p1.itemfix._0024sib());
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

	public void SetOtherInfo(List<ItemInfo> p1, bool p2, bool p3, bool p4, DateTime p5)
	{
		if (p1.Count >= 1)
		{
			m_txtValue1.text = p1.get_Item(0).Count.ToString();
			string text = BagItemHelper._0024SmB(p1.get_Item(0).ItemType, p1.get_Item(0).ItemId);
			if (!string.IsNullOrEmpty(text))
			{
				m_currencyicon1.sprite = AssetUtility.GetSprite(text);
			}
			m_txtValue1.SetActiveSafely(p2: true);
			m_currencyicon1.SetActiveSafely(p2: true);
		}
		m_txtValue2.SetActiveSafely(p2: false);
		m_currencyicon2.SetActiveSafely(p2: false);
		if (p1.Count >= 2)
		{
			m_txtValue2.text = p1.get_Item(1).Count.ToString();
			string text2 = BagItemHelper._0024SmB(p1.get_Item(1).ItemType, p1.get_Item(1).ItemId);
			if (!string.IsNullOrEmpty(text2))
			{
				m_currencyicon2.sprite = AssetUtility.GetSprite(text2);
			}
			m_txtValue2.SetActiveSafely(p2: true);
			m_currencyicon2.SetActiveSafely(p2: true);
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

	public void ShowSurplus(StoreExchangeItemData2 p1)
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

	public void SetDiscount()
	{
		m_goDiscount.SetActiveSafely(p2: false);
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
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_FixedStore, p1);
	}

	public static bool IsNew(int p1)
	{
		return !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024xaD(GameFunctionType.GameFunctionType_FixedStore, p1);
	}

	public static int StoreItemRefreshTurnID(FixedStoreItem p1)
	{
		_ = GameManager.Instance.PlayerContext;
		if (p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever || p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity || p1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			return 0;
		}
		return p1._0024eIb().DayOfYear;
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
		m_bWaitRefresh = (m_data.itemfix._0024eIb() - PlayerContext.GetCurrServerTime()).TotalSeconds <= 1.0;
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
		m_txtComingsoon.SetTextSafely(string.Format(format, UIUtility.TimeSpanToStringDay2(m_data.itemfix._0024eIb() - currServerTime)));
	}
}
