using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueStoreUIController : UIControllerBase
{
	public Action<bool> ActionOnCloseUI;

	public Action<XiyouShopEventInfo.ShopItem> ActionOnBuyCardBtnClick;

	public Action<XiyouShopEventInfo.ShopItem> ActionOnRemoveCardBtnClick;

	public Action ActionOnCardShopClick;

	public Action<XiyouShopEventInfo.ShopItem> ActionOnBuyItemOperation;

	public Action<int> ActionOnCurrencyClick;

	private List<XiyouShopEventInfo.ShopItem> m_normalItemList = new List<XiyouShopEventInfo.ShopItem>();

	private ConfigDataItemInfo m_xiyouCoinItmeConf;

	private XiyouGameInfo m_gameInfo;

	private XiYouRogueStoreCurrency m_currencyCtrl;

	private XiYouRoguePlayerInfoUIController m_playerInfoCtrl;

	private XiyouShopEventInfo.ShopItem m_buyCardShopItem;

	private XiyouShopEventInfo.ShopItem m_removeCardShopItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./TitlegGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipBtn;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollRect;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProto;

	[AutoBind("./Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency;

	[AutoBind("./Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currencyState;

	[AutoBind("./DownDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_playerInfoDummy;

	[AutoBind("./Detail/Bg/RightButtonGroup/CustomCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyCardBtn;

	[AutoBind("./Detail/Bg/RightButtonGroup/CustomCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyCardBtnState;

	[AutoBind("./Detail/Bg/RightButtonGroup/RemoveCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_removeCardBtn;

	[AutoBind("./Detail/Bg/RightButtonGroup/RemoveCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_removeCardBtnState;

	[AutoBind("./ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardShopBtn;

	[AutoBind("./ShopButton/ValueGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shopCoinCount;

	[AutoBind("./Detail/Bg/RightButtonGroup/CustomCardButton/CentalFlagGroup/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buyPriceIcon;

	[AutoBind("./Detail/Bg/RightButtonGroup/CustomCardButton/CentalFlagGroup/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buyPriceText;

	[AutoBind("./Detail/Bg/RightButtonGroup/RemoveCardButton/CentalFlagGroup/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_removePriceIcon;

	[AutoBind("./Detail/Bg/RightButtonGroup/RemoveCardButton/CentalFlagGroup/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_removePriceText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_loopScrollRect.prefabPool.EventOnPoolObjectCreated += OnActorItemCreate;
		m_loopScrollRect.prefabPool.CreatePools();
		m_itemProto.SetActiveSafely(_1: false);
		m_playerInfoCtrl = XiYouRoguePlayerInfoUIController.CreateUIController(m_playerInfoDummy);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRogueStoreCurrency>(m_currency);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_skipBtn.AddClickListener(OnSkipBtnClick);
		m_buyCardBtn.AddClickListener(OnBuyCardBtnClick);
		m_removeCardBtn.AddClickListener(OnRemoveCardBtnClick);
		m_cardShopBtn.AddClickListener(OnCardShopBtnClick);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
	}

	private void OnActorItemCreate(string _1, GameObject _1)
	{
		XiYouRogueStoreItem xiYouRogueStoreItem = GameObjectUtility.AddControllerToGameObject<XiYouRogueStoreItem>(_1);
		xiYouRogueStoreItem.Init(xiYouRogueStoreItem);
		xiYouRogueStoreItem.EventOnUIItemNeedFill = OnItemNeedFill;
		xiYouRogueStoreItem.ActionOnBuyOperation = ActionOnBuyItemOperation;
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		XiYouRogueStoreItem xiYouRogueStoreItem = _1 as XiYouRogueStoreItem;
		if (xiYouRogueStoreItem == null || xiYouRogueStoreItem.ItemIndex >= m_normalItemList.Count)
		{
			Debug.LogError("itemCtrl == null || itemCtrl.ItemIndex >= m_normalItemList.Count");
			return;
		}
		XiyouShopEventInfo.ShopItem shopItem = m_normalItemList.get_Item(xiYouRogueStoreItem.ItemIndex);
		xiYouRogueStoreItem.FillInfo(shopItem, m_xiyouCoinItmeConf);
	}

	public void ShowStoreUI(XiyouGameInfo _1, List<XiyouShopEventInfo.ShopItem> _1, bool _1 = true)
	{
		m_gameInfo = _1;
		m_normalItemList.Clear();
		m_buyCardShopItem = null;
		m_removeCardShopItem = null;
		foreach (XiyouShopEventInfo.ShopItem item in _1)
		{
			ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(item.Id);
			if (configDataXiyouShopItemInfo != null)
			{
				if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_CustomizeCard)
				{
					m_buyCardShopItem = item;
					ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1.GameConfId);
					int val = GameStaticVar.gamePlayer._0024oFe() + configDataXiyouGameInfo.CanCustomizeCardCount - _1.CardShopInfo.CustomizeCardTimes;
					m_buyCardShopItem.BuyTimesMax = Math.Min(m_buyCardShopItem.BuyTimesMax, Math.Max(0, val));
				}
				else if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_RemoveCard)
				{
					m_removeCardShopItem = item;
				}
				else
				{
					m_normalItemList.Add(item);
				}
			}
		}
		string text;
		if (m_buyCardShopItem == null)
		{
			text = "NoChance";
		}
		else
		{
			text = ((m_buyCardShopItem.BuyTimes >= m_buyCardShopItem.BuyTimesMax) ? "Sold" : "Text2");
		}
		m_buyCardBtnState.SetToUIStateExtra(text);
		string text2;
		if (m_removeCardShopItem == null)
		{
			text2 = "NoChance";
		}
		else
		{
			text2 = ((m_removeCardShopItem.BuyTimes >= m_removeCardShopItem.BuyTimesMax) ? "Sold" : "Text2");
		}
		m_removeCardBtnState.SetToUIStateExtra(text2);
		ConfigDataXiyouConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataXiyouConstInfo().LastOrDefault().Value;
		m_xiyouCoinItmeConf = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.GoldItemId);
		if (m_xiyouCoinItmeConf != null)
		{
			Image buyPriceIcon = m_buyPriceIcon;
			Sprite sprite = (m_removePriceIcon.sprite = AssetUtility.GetSprite(m_xiyouCoinItmeConf.ItemIcon));
			buyPriceIcon.sprite = sprite;
		}
		if (m_buyCardShopItem != null)
		{
			m_buyPriceText.SetTextSafely(m_buyCardShopItem.Price);
		}
		if (m_removeCardShopItem != null)
		{
			m_removePriceText.SetTextSafely(m_removeCardShopItem.Price);
		}
		m_shopCoinCount.SetTextSafely(_1.CardShopInfo.PackCoinCount);
		m_currencyCtrl.ShowItem(value.GoldItemId, m_gameInfo.Gold);
		m_currencyCtrl.ActionOnCurrencyClick = ActionOnCurrencyClick;
		m_playerInfoCtrl.UpdatePlayerInfo(_1, _1);
		m_loopScrollRect.totalCount = m_normalItemList.Count;
		m_loopScrollRect.RefillCells();
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	public void CloseStoreUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public void ShowCurrencyFlash()
	{
		if (!(m_currencyState == null))
		{
			m_currencyState.SetToUIStateExtra("Show");
		}
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseUI != null)
		{
			ActionOnCloseUI(obj: false);
		}
	}

	private void OnSkipBtnClick()
	{
		if (ActionOnCloseUI != null)
		{
			ActionOnCloseUI(obj: true);
		}
	}

	private void OnBuyCardBtnClick()
	{
		if (ActionOnBuyCardBtnClick != null && m_buyCardShopItem != null && m_buyCardShopItem.BuyTimes < m_buyCardShopItem.BuyTimesMax)
		{
			ActionOnBuyCardBtnClick(m_buyCardShopItem);
		}
	}

	private void OnRemoveCardBtnClick()
	{
		if (ActionOnRemoveCardBtnClick != null && m_removeCardShopItem != null && m_removeCardShopItem.BuyTimes < m_removeCardShopItem.BuyTimesMax)
		{
			ActionOnRemoveCardBtnClick(m_removeCardShopItem);
		}
	}

	private void OnCardShopBtnClick()
	{
		if (ActionOnCardShopClick != null)
		{
			ActionOnCardShopClick();
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_XiYouRogueStoreEvent);
	}
}
