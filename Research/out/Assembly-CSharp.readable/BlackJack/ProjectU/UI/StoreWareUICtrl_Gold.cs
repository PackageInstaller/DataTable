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
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreWareUICtrl_Gold : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public Action<int, int> BuyOperation;

	public int m_StoreItemId;

	public int m_StoreItemIdx;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itempivot;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyicon;

	[AutoBind("./ExtraGet", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_extraGet;

	[AutoBind("./Sellout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sellOut;

	[AutoBind("./Sellout/RefreshText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sellOutrefreshTxt;

	[AutoBind("./ResidueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_remainTime;

	[AutoBind("./ResidueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remianTimeTxt;

	[AutoBind("./LimitBuy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitRoot;

	[AutoBind("./LimitBuy/LimitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitNameTxt;

	[AutoBind("./LimitBuy/LimitValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitValueTxt;

	[AutoBind("./LimitBuy/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitValueTxt2;

	[AutoBind("./PrestigeMask/PrestigeLv", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtunlockLvName;

	[AutoBind("./PrestigeMask/LocalText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtunlockType;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_pickButton", OnClickBuyButton);
	}

	public void ShowData(GoldWareItemData p1)
	{
		m_StoreItemId = p1.storeitemId;
		m_StoreItemIdx = p1.storeitemIdx;
		bool flag = SetUnlockState(p1.sellout, p1.lockedType, p1.lockParam1, p1.lockLevel);
		SetItemInfo(p1.info);
		SetLimitTime(p1.maxtimes, p1.limittimes, flag, p1.refreshType);
		SetOtherInfo(p1.price, p1.currencyType, p1.sellout, flag, p1.showrefresh, p1.refreshTime);
	}

	public void ShowData(FixedStoreItem p1)
	{
		if (p1 != null)
		{
			DateTime p2 = PlayerContext.GamePlayer._0024PUd();
			m_StoreItemId = p1._0024sib();
			bool flag = SetUnlockState(p1._0024cIb(), p1.LockType, p1._0024jIb(), p1._0024JIb());
			SetItemInfo(p1._0024Sib());
			SetLimitTime(p1._0024aIb(), p1._0024Zib(), flag, p1.RefreshType);
			SetOtherInfo(p1._0024Tib(p2), p1._0024tib(), p1._0024cIb(), flag, p5: true, p1._0024eIb());
		}
	}

	private bool SetUnlockState(bool p1, StoreItemUnlockType p2, int p3, int p4)
	{
		bool result = false;
		if (p1)
		{
			m_commonUIState.SetToUIStateExtra("Sellout");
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
				m_commonUIState.SetToUIStateExtra("PrestigeLocked");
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
			}
		}
		return result;
	}

	private void SetItemInfo(ItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (m_itempivot.gameObject.activeSelf)
		{
			CommonItemIconUIController commonItemIconUIController = null;
			if (m_itempivot.childCount > 0)
			{
				commonItemIconUIController = m_itempivot.GetChild(0).GetComponent<CommonItemIconUIController>();
			}
			else
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject);
				gameObject.transform.SetParent(m_itempivot, worldPositionStays: false);
				commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			}
			if (commonItemIconUIController != null)
			{
				commonItemIconUIController.SetItemInfo(p1.ItemType, p1.ItemId, p1.Count.ToString());
				Button component = commonItemIconUIController.GetComponent<Button>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}
		m_nameTxt.text = UIUtility.GetItemName(p1.ItemId, p1.ItemType);
	}

	private void SetLimitTime(int p1, int p2, bool p3, StoreItemRefreshType p4)
	{
		if (p1 > 0 && !p3)
		{
			m_limitRoot.SetActiveSafely(p2: true);
			m_limitValueTxt.text = p2.ToString();
			m_limitValueTxt2.text = p1.ToString();
			switch (p4)
			{
			case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
				m_limitNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_WeekBuyLimit);
				break;
			case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
				m_limitNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_MonthBuyLimit);
				break;
			default:
				m_limitNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit);
				break;
			}
		}
		else
		{
			m_limitRoot.SetActiveSafely(p2: false);
		}
	}

	private void SetOtherInfo(int p1, CurrencyType p2, bool p3, bool p4, bool p5, DateTime p6)
	{
		m_valueTxt.text = p1.ToString();
		string p7 = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p2);
		m_currencyicon.sprite = AssetUtility.GetSprite(p7);
		string text = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p2);
		if (!string.IsNullOrEmpty(text))
		{
			m_currencyicon.sprite = AssetUtility.GetSprite(text);
		}
		m_sellOut.SetActiveSafely(p3 && !p4);
		if (m_sellOut.gameObject.activeSelf)
		{
			m_sellOutrefreshTxt.SetActiveSafely(p5);
		}
		else
		{
			m_sellOutrefreshTxt.SetActiveSafely(p2: false);
		}
		if (m_sellOutrefreshTxt.gameObject.activeSelf)
		{
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_RefreshAfterwards);
			m_sellOutrefreshTxt.text = UIUtility.TimeSpanToString3(p6 - PlayerContext.GetCurrServerTime(), "00:00:00") + text2;
		}
	}

	private void OnClickBuyButton(UIControllerBase p1)
	{
		Debug.Log("OnClickPickButton");
		if (BuyOperation != null)
		{
			BuyOperation(m_StoreItemId, m_StoreItemIdx);
		}
	}

	public void OnPointerClick(PointerEventData p1)
	{
		Debug.Log("OnPointerClick");
		if (BuyOperation != null)
		{
			BuyOperation(m_StoreItemId, m_StoreItemIdx);
		}
	}
}
