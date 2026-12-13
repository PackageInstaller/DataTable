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

	private void OnClickBuyButton(UIControllerBase _1)
	{
		Debug.Log("OnClickPickButton");
		OnClick();
		if (BuyOperation != null)
		{
			BuyOperation(this);
		}
	}

	public override void FillItem(StoreExchangeItemData2 _1)
	{
		base.FillItem(_1);
		bool flag = SetUnlockState(_1.sellout, _1.lockedType, _1.lockParam1, _1.lockLevel);
		SetItemInfo(_1.goodsItemInfo);
		SetLimitTime(_1.maxLimitExchangeTimes, _1.currentExchangeTimes, flag, _1.refreshType, _1.itemfix.ResetParam);
		SetOtherInfo(_1.materialItemInfos, _1.sellout, flag, _1.itemfix._0024vHb(), _1.itemfix._0024VHb());
		SetDiscount();
		ShowSurplus(_1);
		if (flag)
		{
			m_goNew.SetActiveSafely(_1: false);
		}
		else
		{
			SetNew(_1.itemfix._0024JHb());
		}
	}

	private bool SetUnlockState(bool _1, StoreItemUnlockType _1, int _1, int _1)
	{
		bool result = false;
		if (_1)
		{
			m_commonUIState.SetToUIStateExtra("Seldout");
		}
		else
		{
			switch (_1)
			{
			case StoreItemUnlockType.StoreItemUnlockType_None:
				m_commonUIState.SetToUIStateExtra("Normal");
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			{
				m_commonUIState.SetToUIStateExtra("Prestige");
				ConfigDataPrestigeLevelInfo configDataPrestigeLevelInfo = ConfigDataLoader.Instance.GetConfigDataPrestigeLevelInfo(_1);
				if (configDataPrestigeLevelInfo != null)
				{
					m_txtunlockLvName.text = ConfigDataUtils._0024kGb(configDataPrestigeLevelInfo.NameStrKey);
					ConfigDataDistrictInfo configDataDistrictInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo(_1);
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
				ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1);
				m_txtLevel.text = ((configDataNumberInfo == null) ? _1.ToString() : ConfigDataUtils._0024kGb(configDataNumberInfo.ComplexStrKey));
				result = true;
				break;
			}
			default:
				m_commonUIState.SetToUIStateExtra("Prestige");
				if (m_txtunlock != null)
				{
					if (_1 == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
					{
						m_txtunlock.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditLockHint);
						if (m_data.itemfix != null)
						{
							int storeItemUnlockParam = m_data.itemfix.Cfg.StoreItemUnlockParam1;
							ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(storeItemUnlockParam);
							if (configDataWayPointEventInfo != null)
							{
								string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_StoreWayPointLock);
								if (!string.IsNullOrEmpty(text))
								{
									m_txtunlock.text = string.Format(text, ConfigDataUtils._0024kGb(configDataWayPointEventInfo.NameStrKey));
								}
							}
						}
					}
					else
					{
						m_txtunlock.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditLockHint);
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

	private void SetItemInfo(ItemInfo _1)
	{
		if (_1 != null)
		{
			UIUtility.SetItemIcon(m_imgIcon, _1.ItemId, _1.ItemType);
			m_txtCount.text = _1.Count.ToString();
			int itemRarity = (int)UIUtility.GetItemRarity(_1.ItemId, _1.ItemType);
			if (itemRarity > 0 && itemRarity <= ConstDefine.StoreItemRarityBg.Length)
			{
				m_imgQuality.SetActiveSafely(_1: true);
				m_imgQuality.SetSpriteSafely(AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[itemRarity - 1]));
			}
			else
			{
				m_imgQuality.SetActiveSafely(_1: false);
			}
			string itemName = UIUtility.GetItemName(_1.ItemId, _1.ItemType);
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

	private void SetLimitTime(int _1, int _1, bool _1, StoreItemRefreshType _1, int _1)
	{
		if (_1 > 0 && !_1)
		{
			m_limitRoot.SetActiveSafely(_1: true);
			m_limitValueTxt.text = $"({_1}/{_1})";
			switch (_1)
			{
			case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
				m_limitNameTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_WeekBuyLimit), _1);
				break;
			case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
				m_limitNameTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_MonthBuyLimit), _1);
				break;
			case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
				if (_1 == 1)
				{
					string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_DayBuyLimit);
					m_limitNameTxt.text = string.Format(format2, _1);
				}
				else
				{
					string arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit), _1);
					string arg2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
					m_limitNameTxt.text = $"{_1}{arg2}{arg}";
				}
				break;
			default:
			{
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit);
				m_limitNameTxt.text = string.Format(format, _1);
				break;
			}
			}
		}
		else
		{
			m_limitRoot.SetActiveSafely(_1: false);
		}
	}

	public void SetOtherInfo(List<ItemInfo> _1, bool _1, bool _1, bool _1, DateTime _1)
	{
		if (_1.Count >= 1)
		{
			m_txtValue1.text = _1.get_Item(0).Count.ToString();
			string text = BagItemHelper._0024lKB(_1.get_Item(0).ItemType, _1.get_Item(0).ItemId);
			if (!string.IsNullOrEmpty(text))
			{
				m_currencyicon1.sprite = AssetUtility.GetSprite(text);
			}
			m_txtValue1.SetActiveSafely(_1: true);
			m_currencyicon1.SetActiveSafely(_1: true);
		}
		m_txtValue2.SetActiveSafely(_1: false);
		m_currencyicon2.SetActiveSafely(_1: false);
		if (_1.Count >= 2)
		{
			m_txtValue2.text = _1.get_Item(1).Count.ToString();
			string text2 = BagItemHelper._0024lKB(_1.get_Item(1).ItemType, _1.get_Item(1).ItemId);
			if (!string.IsNullOrEmpty(text2))
			{
				m_currencyicon2.sprite = AssetUtility.GetSprite(text2);
			}
			m_txtValue2.SetActiveSafely(_1: true);
			m_currencyicon2.SetActiveSafely(_1: true);
		}
		m_sellOut.SetActiveSafely(_1 && !_1);
		if (m_sellOut.gameObject.activeSelf)
		{
			m_goDaysLater.SetActiveSafely(_1);
		}
		else
		{
			m_goDaysLater.SetActiveSafely(_1: false);
		}
		m_bWaitRefresh = false;
		m_fRefreshTime = 0f;
		if (m_goDaysLater.gameObject.activeSelf)
		{
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(_1 - PlayerContext.GetCurrServerTime()));
			m_fRefreshTime = 1f;
		}
	}

	public void ShowSurplus(StoreExchangeItemData2 _1)
	{
		if (_1.itemfix == null)
		{
			m_goRemainCount.SetActiveSafely(_1: false);
			return;
		}
		TimeSpan timeSpan = _1.itemfix.ShowEndTime - PlayerContext.GetCurrServerTime();
		if (timeSpan.Days > 30)
		{
			m_goRemainCount.SetActiveSafely(_1: false);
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
		m_goRemainCount.SetActiveSafely(_1: true);
		m_txtRemianCount.text = UIUtility.TimeSpanToStringJustDay(timeSpan);
	}

	public void SetDiscount()
	{
		m_goDiscount.SetActiveSafely(_1: false);
	}

	public void SetNew(int _1)
	{
		if (IsNew(_1))
		{
			m_goNew.SetActiveSafely(_1: true);
			ClearNew(_1);
		}
		else
		{
			m_goNew.SetActiveSafely(_1: false);
		}
	}

	public static void ClearNew(int _1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024NUd(GameFunctionType.GameFunctionType_FixedStore, _1);
	}

	public static bool IsNew(int _1)
	{
		return !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lUd(GameFunctionType.GameFunctionType_FixedStore, _1);
	}

	public static int StoreItemRefreshTurnID(FixedStoreItem _1)
	{
		_ = GameManager.Instance.PlayerContext;
		if (_1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever || _1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_OperationalActivity || _1.RefreshType == StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			return 0;
		}
		return _1._0024VHb().DayOfYear;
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
		m_bWaitRefresh = (m_data.itemfix._0024VHb() - PlayerContext.GetCurrServerTime()).TotalSeconds <= 1.0;
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
		m_txtComingsoon.SetTextSafely(string.Format(format, UIUtility.TimeSpanToStringDay2(m_data.itemfix._0024VHb() - currServerTime)));
	}
}
