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

	public void Show(ConfigDataGiftStoreItemInfo p1)
	{
		m_Cfg = p1;
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
		m_nameText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(p1.GiftParams1);
		if (configDataMonthCardInfo == null)
		{
			return;
		}
		if (p1.Reward.Count > 0 && p1.Reward.get_Item(0).ItemType == ItemType.ItemType_Currency)
		{
			_ = p1.Reward.get_Item(0).ItemId;
			_ = p1.Reward.get_Item(0).Count;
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
		string p2 = "NTD";
		double price = p1.Price;
		m_redPoint.SetActiveSafely(p2: false);
		m_discountRoot.SetActiveSafely(p2: false);
		if (configDataMonthCardInfo.NeedItems == null || configDataMonthCardInfo.NeedItems.Count == 0)
		{
			m_buyState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price, p2);
			m_buyState.CheckShowVoucher(p1);
		}
		else
		{
			m_buyState.ShowBuyPrice((CurrencyType)configDataMonthCardInfo.NeedItems.get_Item(0).ItemId, configDataMonthCardInfo.NeedItems.get_Item(0).Count);
			if (Math.Abs(p1.Discount) > 0.001)
			{
				m_discountRoot.SetActiveSafely(p2: true);
				m_discountText.text = p1.Discount.ToString("0.#");
			}
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		MonthCard monthCard = projectUPlayerContext.GamePlayer._0024cAe(p1.GiftParams1);
		if (monthCard != null)
		{
			if (monthCard.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
			{
				m_uiMonthCardState.SetToUIStateExtra("Surplus");
				if (projectUPlayerContext.GamePlayer._0024oae(configDataMonthCardInfo.ID) >= p1.Count)
				{
					m_btnBuy.SetActiveSafely(p2: false);
					m_btnContinue.SetActiveSafely(p2: false);
				}
				else
				{
					m_btnBuy.SetActiveSafely(p2: false);
					m_btnContinue.SetActiveSafely(p2: true);
				}
				string text = UIUtility.TimeSpanToStringJustDay(monthCard.ExpiredTime - projectUPlayerContext.GetCurrServerTime());
				m_txtMonthCardState.text = text;
			}
			else
			{
				m_btnBuy.SetActiveSafely(p2: true);
				m_btnContinue.SetActiveSafely(p2: false);
				m_uiMonthCardState.SetToUIStateExtra("Overdue");
			}
			if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI)) > 0)
			{
				TimeSpan timeSpan = monthCard.ExpiredTime - GameStaticVar.playerContext.GetCurrServerTime();
				if (timeSpan.TotalDays < (double)StoreUITask.s_MonthCardRedDays && timeSpan.TotalDays > 0.0)
				{
					m_redPoint.SetActiveSafely(p2: true);
				}
			}
		}
		else
		{
			m_btnBuy.SetActiveSafely(p2: true);
			m_btnContinue.SetActiveSafely(p2: false);
			m_uiMonthCardState.SetActiveSafely(p2: false);
			List<int> p3 = new List<int>();
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_MonthCard, 0, out p3);
			if (p3 == null || !p3.Contains(p1.GiftParams1))
			{
				m_redPoint.SetActiveSafely(p2: true);
			}
		}
	}

	public void OnPointerClick(PointerEventData p1)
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
		m_redPoint.SetActiveSafely(p2: false);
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
