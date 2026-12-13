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

	public void ShowData(GoldWareItemData _1)
	{
		m_StoreItemId = _1.storeitemId;
		m_StoreItemIdx = _1.storeitemIdx;
		bool flag = SetUnlockState(_1.sellout, _1.lockedType, _1.lockParam1, _1.lockLevel);
		SetItemInfo(_1.info);
		SetLimitTime(_1.maxtimes, _1.limittimes, flag, _1.refreshType);
		SetOtherInfo(_1.price, _1.currencyType, _1.sellout, flag, _1.showrefresh, _1.refreshTime);
	}

	public void ShowData(FixedStoreItem _1)
	{
		if (_1 != null)
		{
			DateTime dateTime = PlayerContext.GamePlayer._0024NTd();
			m_StoreItemId = _1._0024mHb();
			bool flag = SetUnlockState(_1._0024wHb(), _1.LockType, _1._0024dib(), _1._0024Dib());
			SetItemInfo(_1._0024MHb());
			SetLimitTime(_1._0024uHb(), _1._0024THb(), flag, _1.RefreshType);
			SetOtherInfo(_1._0024NHb(dateTime), _1._0024nHb(), _1._0024wHb(), flag, _1: true, _1._0024yHb());
		}
	}

	private bool SetUnlockState(bool _1, StoreItemUnlockType _1, int _1, int _1)
	{
		bool result = false;
		if (_1)
		{
			m_commonUIState.SetToUIStateExtra("Sellout");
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
				m_commonUIState.SetToUIStateExtra("PrestigeLocked");
				ConfigDataPrestigeLevelInfo configDataPrestigeLevelInfo = ConfigDataLoader.Instance.GetConfigDataPrestigeLevelInfo(_1);
				if (configDataPrestigeLevelInfo != null)
				{
					m_txtunlockLvName.text = ConfigDataUtils._0024MGb(configDataPrestigeLevelInfo.NameStrKey);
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
			}
		}
		return result;
	}

	private void SetItemInfo(ItemInfo _1)
	{
		if (_1 == null)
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
				commonItemIconUIController.SetItemInfo(_1.ItemType, _1.ItemId, _1.Count.ToString());
				Button component = commonItemIconUIController.GetComponent<Button>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}
		m_nameTxt.text = UIUtility.GetItemName(_1.ItemId, _1.ItemType);
	}

	private void SetLimitTime(int _1, int _1, bool _1, StoreItemRefreshType _1)
	{
		if (_1 > 0 && !_1)
		{
			m_limitRoot.SetActiveSafely(_1: true);
			m_limitValueTxt.text = _1.ToString();
			m_limitValueTxt2.text = _1.ToString();
			switch (_1)
			{
			case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
				m_limitNameTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Store_WeekBuyLimit);
				break;
			case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
				m_limitNameTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Store_MonthBuyLimit);
				break;
			default:
				m_limitNameTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Store_BuyLimit);
				break;
			}
		}
		else
		{
			m_limitRoot.SetActiveSafely(_1: false);
		}
	}

	private void SetOtherInfo(int _1, CurrencyType _1, bool _1, bool _1, bool _1, DateTime _1)
	{
		m_valueTxt.text = _1.ToString();
		string text = BagItemHelper._0024kLB(ItemType.ItemType_Currency, (int)_1);
		m_currencyicon.sprite = AssetUtility.GetSprite(text);
		string text2 = BagItemHelper._0024kLB(ItemType.ItemType_Currency, (int)_1);
		if (!string.IsNullOrEmpty(text2))
		{
			m_currencyicon.sprite = AssetUtility.GetSprite(text2);
		}
		m_sellOut.SetActiveSafely(_1 && !_1);
		if (m_sellOut.gameObject.activeSelf)
		{
			m_sellOutrefreshTxt.SetActiveSafely(_1);
		}
		else
		{
			m_sellOutrefreshTxt.SetActiveSafely(_1: false);
		}
		if (m_sellOutrefreshTxt.gameObject.activeSelf)
		{
			string text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_RefreshAfterwards);
			m_sellOutrefreshTxt.text = UIUtility.TimeSpanToString3(_1 - PlayerContext.GetCurrServerTime(), "00:00:00") + text3;
		}
	}

	private void OnClickBuyButton(UIControllerBase _1)
	{
		Debug.Log("OnClickPickButton");
		if (BuyOperation != null)
		{
			BuyOperation(m_StoreItemId, m_StoreItemIdx);
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		Debug.Log("OnPointerClick");
		if (BuyOperation != null)
		{
			BuyOperation(m_StoreItemId, m_StoreItemIdx);
		}
	}
}
