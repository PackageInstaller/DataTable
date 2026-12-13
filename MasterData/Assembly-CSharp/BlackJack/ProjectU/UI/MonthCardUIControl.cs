using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MonthCardUIControl : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private BuyButtonCtrl m_buyState;

	private ConfigDataGiftStoreItemInfo m_Cfg;

	public GameObject spineObj;

	public Action<ConfigDataGiftStoreItemInfo> OnBuyOperation;

	public Action<ConfigDataGiftStoreItemInfo, GameObject> OnPickOperation;

	[AutoBind("./MonthGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_btnBuy;

	[AutoBind("./MonthGroup/SubscribeButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_btnContinue;

	[AutoBind("./MonthGroup/CardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItem;

	[AutoBind("./MonthGroup/CardImage/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSpineDummy;

	[AutoBind("./MonthGroup/StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiMonthCardState;

	[AutoBind("./MonthGroup/StateGroup/SurplusCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMonthCardState;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./MonthGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint;

	[AutoBind("./MonthGroup/BuyButton/FoldGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_discountRoot;

	[AutoBind("./MonthGroup/BuyButton/FoldGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_discountText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyState = GameObjectUtility.AddControllerToGameObject<BuyButtonCtrl>(m_btnBuy.gameObject);
		m_btnBuy.onClick.AddListener(OnMonthCardBuy);
		m_btnContinue.onClick.AddListener(OnMonthCardBuy);
	}

	public void Show(ConfigDataGiftStoreItemInfo _1)
	{
		m_Cfg = _1;
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
		m_nameText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1.GiftParams1);
		if (configDataMonthCardInfo == null)
		{
			return;
		}
		if (_1.Reward.Count > 0 && _1.Reward.get_Item(0).ItemType == ItemType.ItemType_Currency)
		{
			_ = _1.Reward.get_Item(0).ItemId;
			_ = _1.Reward.get_Item(0).Count;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(configDataMonthCardInfo.Spine);
		if (asset != null)
		{
			spineObj = GameObjectInstanteUtil.Instantiate(asset);
			if (spineObj != null)
			{
				spineObj.SetParent(m_goSpineDummy.gameObject);
				spineObj.transform.localPosition = Vector3.zero;
				spineObj.transform.localScale = Vector3.one;
			}
		}
		string text = "NTD";
		double price = _1.Price;
		m_redPoint.SetActiveSafely(_1: false);
		m_discountRoot.SetActiveSafely(_1: false);
		if (configDataMonthCardInfo.NeedItems == null || configDataMonthCardInfo.NeedItems.Count == 0)
		{
			m_buyState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price, text);
			m_buyState.CheckShowVoucher(_1);
		}
		else
		{
			m_buyState.ShowBuyPrice((CurrencyType)configDataMonthCardInfo.NeedItems.get_Item(0).ItemId, configDataMonthCardInfo.NeedItems.get_Item(0).Count);
			if (Math.Abs(_1.Discount) > 0.001)
			{
				m_discountRoot.SetActiveSafely(_1: true);
				m_discountText.text = _1.Discount.ToString("0.#");
			}
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		MonthCard monthCard = projectUPlayerContext.GamePlayer._0024IuD(_1.GiftParams1);
		if (monthCard != null)
		{
			if (monthCard.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
			{
				m_uiMonthCardState.SetToUIStateExtra("Surplus");
				if (projectUPlayerContext.GamePlayer._0024UTD(configDataMonthCardInfo.ID) >= _1.Count)
				{
					m_btnBuy.SetActiveSafely(_1: false);
					m_btnContinue.SetActiveSafely(_1: false);
				}
				else
				{
					m_btnBuy.SetActiveSafely(_1: false);
					m_btnContinue.SetActiveSafely(_1: true);
				}
				string text2 = UIUtility.TimeSpanToStringJustDay(monthCard.ExpiredTime - projectUPlayerContext.GetCurrServerTime());
				m_txtMonthCardState.text = text2;
			}
			else
			{
				m_btnBuy.SetActiveSafely(_1: true);
				m_btnContinue.SetActiveSafely(_1: false);
				m_uiMonthCardState.SetToUIStateExtra("Overdue");
			}
			if (Singleton<RedPointSystem>.Instance._0024mpb(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI)) > 0)
			{
				TimeSpan timeSpan = monthCard.ExpiredTime - GameStaticVar.playerContext.GetCurrServerTime();
				if (timeSpan.TotalDays < (double)StoreUITask.s_MonthCardRedDays && timeSpan.TotalDays > 0.0)
				{
					m_redPoint.SetActiveSafely(_1: true);
				}
			}
		}
		else
		{
			m_btnBuy.SetActiveSafely(_1: true);
			m_btnContinue.SetActiveSafely(_1: false);
			m_uiMonthCardState.SetActiveSafely(_1: false);
			List<int> _2 = new List<int>();
			GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_MonthCard, 0, out _2);
			if (_2 == null || !_2.Contains(_1.GiftParams1))
			{
				m_redPoint.SetActiveSafely(_1: true);
			}
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		OnMonthPick();
	}

	private void OnMonthCardBuy()
	{
		if (OnBuyOperation != null)
		{
			OnBuyOperation(m_Cfg);
		}
	}

	private void OnMonthPick()
	{
		m_redPoint.SetActiveSafely(_1: false);
		if (OnPickOperation != null)
		{
			OnPickOperation(m_Cfg, gameObject);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
	}
}
