using System;
using System.Collections;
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

public class XiYouCardShopUIController : UIControllerBase
{
	private int m_currentSelectedPackId;

	private XiYouCardShopPackItemUIController m_curSelectedPackCtrl;

	private Coroutine m_packOpenCoroutine;

	private readonly List<int> m_chooseCardIndexList = new List<int>(8);

	private SpineActor m_currentPackSpine;

	private readonly Dictionary<string, SpineActor> m_packSpineDictionary = new Dictionary<string, SpineActor>(8);

	private readonly GameObjectPool<XiYouCardShopPackItemUIController> m_packItemPool = new GameObjectPool<XiYouCardShopPackItemUIController>();

	private readonly List<XiYouCardShopCardItemUIController> m_cardItemList = new List<XiYouCardShopCardItemUIController>(5);

	private XiYouRoguePlayerInfoUIController m_playerInfoCtrl;

	private CurrencyItemUIController m_currencyCtrl1;

	private CurrencyItemUIController m_currencyCtrl2;

	private readonly System.Random m_random = new System.Random();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/PlayerInfoDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_playerInfoDummy;

	[AutoBind("./Root/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency1Group;

	[AutoBind("./Root/Currency2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency2Group;

	[AutoBind("./Root/MiddleGroup/LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_packScrollView;

	[AutoBind("./Root/MiddleGroup/LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_packListStateCtrl;

	[AutoBind("./Root/MiddleGroup/LeftScrollView/PrefabGroup/BoxGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_packItemPrefab;

	[AutoBind("./Root/MiddleGroup/LeftScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_packItemContainer;

	[AutoBind("./Root/MiddleGroup/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_packStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/ButtonTitlwState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_packTitleStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/BoxGroup/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_packSpineDummy;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/BoxGroup/ui_jizuo", AutoBindAttribute.InitState.NotInit, false)]
	public SpineActor m_packBaseActor;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buyButton;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyButtonStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/BuyButton/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buyPriceText;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_packNameText;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/TitleGroup/ButtonGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_showPackDetailButton;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/BoxPanel/BoxEffect", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_boxEffectState;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/CardPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cardPanelStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/CardPanel/Root", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cardItemContainer;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/CardPanel/Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cardShowStateCtrl;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/CardPanel/Root/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chooseCountText;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/CardPanel/Root/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skipButton;

	[AutoBind("./Root/MiddleGroup/RightGroup/PosState/CardPanel/Root/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chooseButton;

	private bool HasOpenedPack => GetOpenedPackInfo() != null;

	public UIProcess CreateUIProcess(bool p1)
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		bool flag = xiyouGameInfo != null && xiyouGameInfo.CardShopInfo.OpenedPackInfo != null;
		if (((xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null) & flag) && xiyouGameInfo.CardShopInfo.OpenedPackInfo.IsLucky)
		{
			m_panelStateCtrl.SetToUIStateExtra("Close", p2: true);
			m_packListStateCtrl.SetToUIStateExtra("Close", p2: true);
			m_packTitleStateCtrl.SetToUIStateExtra("Close", p2: true);
			return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Parallel, (Action<bool> p2) =>
			{
				m_contentStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: true, p3: true, (bool flag2) =>
				{
					if (p1)
					{
						m_middleStateCtrl.SetToUIStateExtra("MiddleRight", p2: true);
						m_cardPanelStateCtrl.SetToUIStateExtra("Show");
						m_cardShowStateCtrl.SetToUIStateExtra("5Card", p2: false, p3: true, p2);
					}
					else
					{
						m_cardPanelStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, p2);
					}
				});
			});
		}
		m_middleStateCtrl.SetToUIStateExtra("MiddleLeft", p2: true);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_packListStateCtrl, p1 ? "Show" : "Close");
		UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_contentStateCtrl, p1 ? "Show" : "Close");
		UIPlayingEffectInfo uIPlayingEffectInfo4 = (flag ? new UIPlayingEffectInfo(m_cardPanelStateCtrl, p1 ? "Show" : "Close") : null);
		UIPlayingEffectInfo uIPlayingEffectInfo5 = ((flag & p1) ? new UIPlayingEffectInfo(m_cardShowStateCtrl, "3Card") : null);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2, uIPlayingEffectInfo3, uIPlayingEffectInfo4, uIPlayingEffectInfo5);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_packBaseActor.Init();
		m_packBaseActor.Play("idle_Normal", 0f, p3: true);
		m_packItemPool.Setup(m_packItemPrefab, m_packItemContainer);
		for (int i = 0; i < m_cardItemContainer.childCount; i++)
		{
			Transform child = m_cardItemContainer.GetChild(i);
			if (!child.name.StartsWith("CardDummy"))
			{
				continue;
			}
			XiYouCardShopCardItemUIController xiYouCardShopCardItemUIController = GameObjectUtility.AddControllerToGameObject<XiYouCardShopCardItemUIController>(child.gameObject);
			if (xiYouCardShopCardItemUIController.SimpleItemCtrl != null)
			{
				int index = m_cardItemList.Count;
				SouShenCardSimpleItemUIController simpleItemCtrl = xiYouCardShopCardItemUIController.SimpleItemCtrl;
				simpleItemCtrl.EventOnButtonClick = (Action<int>)Delegate.Combine(simpleItemCtrl.EventOnButtonClick, (Action<int>)((int p1) =>
				{
					OnClickCardItem(index);
				}));
				SouShenCardSimpleItemUIController simpleItemCtrl2 = xiYouCardShopCardItemUIController.SimpleItemCtrl;
				simpleItemCtrl2.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(simpleItemCtrl2.EventOnDetailButtonClick, new Action<int>(OnClickCardItemDetail));
			}
			m_cardItemList.Add(xiYouCardShopCardItemUIController);
		}
		m_buyButton.AddClickListener(OnClickBuyButton);
		m_skipButton.AddClickListener(OnClickSkipButton);
		m_chooseButton.AddClickListener(OnClickChooseButton);
		m_playerInfoCtrl = XiYouRoguePlayerInfoUIController.CreateUIController(m_playerInfoDummy);
		m_currencyCtrl1 = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_currency1Group);
		m_currencyCtrl2 = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_currency2Group);
	}

	public void UpdateView(bool p1 = false)
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		m_playerInfoCtrl.UpdatePlayerInfo(xiyouGameInfo, p1);
		if (xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null)
		{
			UpdateCurrencyInfo(xiyouGameInfo);
			UpdatePackList(p1);
			UpdateCardList(xiyouGameInfo.CardShopInfo.OpenedPackInfo);
		}
	}

	public void ClearOnOpen()
	{
		m_currentSelectedPackId = 0;
		m_curSelectedPackCtrl = null;
		if (m_currentPackSpine != null)
		{
			m_currentPackSpine.SetActiveSafely(p2: false);
			m_currentPackSpine = null;
		}
		m_chooseCardIndexList.Clear();
	}

	private void UpdateCurrencyInfo(XiyouGameInfo p1)
	{
		if (p1 == null || p1.CardShopInfo == null)
		{
			return;
		}
		ConfigDataXiyouConstInfo configDataXiyouConstInfo = ConfigDataLoader.Instance.GetConfigDataXiyouConstInfo(p1.GameConfId);
		if (configDataXiyouConstInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouConstInfo.GoldItemId);
			m_currency1Group.SetActiveSafely(configDataItemInfo != null);
			if (configDataItemInfo != null)
			{
				m_currencyCtrl1.ShowItem(configDataItemInfo.ID, p1.Gold);
			}
			configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouConstInfo.PackCoinItemId);
			m_currency2Group.SetActiveSafely(configDataItemInfo != null);
			if (configDataItemInfo != null)
			{
				m_currencyCtrl2.ShowItem(configDataItemInfo.ID, p1.CardShopInfo.PackCoinCount);
			}
		}
	}

	private void UpdatePackList(bool p1 = false)
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null)
		{
			return;
		}
		if (p1)
		{
			m_packScrollView.ScrollToTop();
		}
		XiyouCardShopInfo cardShopInfo = xiyouGameInfo.CardShopInfo;
		if (cardShopInfo.OpenedPackInfo != null && cardShopInfo.OpenedPackInfo.PackId != 0)
		{
			m_currentSelectedPackId = cardShopInfo.OpenedPackInfo.PackId;
		}
		m_curSelectedPackCtrl = null;
		List<int> list = GameStaticVar.gamePlayer._0024obe(xiyouGameInfo.GameConfId).ToList();
		m_packItemPool.Deactive();
		foreach (KeyValuePair<int, int> item in cardShopInfo.PackId2Count)
		{
			if (item.Value > 0)
			{
				AllocatePackItem(item.Key, item.Value, list.Contains(item.Key));
			}
		}
		foreach (int item2 in list)
		{
			if (!cardShopInfo.PackId2Count.TryGetValue(item2, out var value) || value <= 0)
			{
				AllocatePackItem(item2, 0, list.Contains(item2));
			}
		}
		if (m_curSelectedPackCtrl == null)
		{
			m_currentSelectedPackId = 0;
		}
		if (m_currentSelectedPackId == 0)
		{
			foreach (XiYouCardShopPackItemUIController item3 in m_packItemPool.GetList())
			{
				if (item3 != null && item3.isActiveAndEnabled && item3.PackInfo != null)
				{
					m_curSelectedPackCtrl = item3;
					m_currentSelectedPackId = item3.PackInfo.ID;
					m_curSelectedPackCtrl.SetSelected(p1: true, p2: true);
					break;
				}
			}
		}
		if (cardShopInfo.OpenedPackInfo == null)
		{
			UpdateSelectedPackContent();
			return;
		}
		m_packTitleStateCtrl.SetToUIStateExtra("Close", p2: true);
		m_packStateCtrl.SetToUIStateExtra("Empty", p2: true);
	}

	private void AllocatePackItem(int p1, int p2, bool p3)
	{
		ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(p1);
		if (configDataXiyouCardPackInfo != null)
		{
			XiYouCardShopPackItemUIController xiYouCardShopPackItemUIController = m_packItemPool.Allocate(out var p4);
			xiYouCardShopPackItemUIController.UpdateView(configDataXiyouCardPackInfo, p2, p3);
			if (p4)
			{
				xiYouCardShopPackItemUIController.SetButtonClickListener("m_button", OnClickPackItem);
			}
			xiYouCardShopPackItemUIController.SetSelected(m_currentSelectedPackId == p1, p2: true);
			if (m_currentSelectedPackId == p1)
			{
				m_curSelectedPackCtrl = xiYouCardShopPackItemUIController;
			}
		}
	}

	private void UpdateSelectedPackContent()
	{
		if (m_curSelectedPackCtrl == null)
		{
			m_packTitleStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			m_packStateCtrl.SetToUIStateExtra("Empty");
			m_packBaseActor.Play("idle_Normal", 0f, p3: true);
			m_currentPackSpine.SetActiveSafely(p2: false);
			m_currentPackSpine = null;
		}
		else if (!HasOpenedPack)
		{
			ConfigDataXiyouCardPackInfo packInfo = m_curSelectedPackCtrl.PackInfo;
			m_packBaseActor.Play("idle_Circle", 0f, p3: true);
			m_packTitleStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
			m_packStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: true, (bool p1) =>
			{
				m_boxEffectState.SetToUIStateExtra("Normal");
			});
			m_buyButtonStateCtrl.SetToUIStateExtra((m_curSelectedPackCtrl.Count > 0) ? "Open" : "BuyAndOpen");
			m_buyPriceText.SetTextSafely(packInfo.PackShopCoinCount);
			m_packNameText.SetTextSafely(packInfo.Name);
			SpineActor orCreateSpine = GetOrCreateSpine(packInfo.SpineRes);
			if (orCreateSpine != null && (object)m_currentPackSpine != orCreateSpine)
			{
				m_currentPackSpine.SetActiveSafely(p2: false);
				m_currentPackSpine = orCreateSpine;
			}
			m_currentPackSpine.SetActiveSafely(p2: true);
			if (m_currentPackSpine != null)
			{
				m_currentPackSpine.Play("idle_Circle", 0f, p3: true, OnSpineLoopAnimEnd);
			}
		}
	}

	private void OnSpineLoopAnimEnd()
	{
	}

	private IEnumerator PackOpenCoroutine()
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null || xiyouGameInfo.CardShopInfo.OpenedPackInfo == null)
		{
			yield break;
		}
		UIManager.Instance.GlobalUIInputEnable("PackOpenCoroutine", p2: false);
		int waitEndCount = 0;
		Action<bool> waitEndAction = (bool p1) =>
		{
			waitEndCount--;
		};
		XiyouOpenedCardPackInfo openedPackInfo = xiyouGameInfo.CardShopInfo.OpenedPackInfo;
		if (openedPackInfo.IsLucky)
		{
			waitEndCount = 4;
			m_panelStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, waitEndAction);
			m_packListStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, waitEndAction);
			m_middleStateCtrl.SetToUIStateExtra("MiddleRight", p2: false, p3: true, waitEndAction);
			m_packTitleStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, waitEndAction);
			while (waitEndCount > 0)
			{
				yield return null;
			}
			if (m_currentPackSpine != null)
			{
				waitEndCount = 1;
				m_currentPackSpine.Play("open_Lucky" + m_random.Next(1, 4), 0f, p3: false, () =>
				{
					waitEndAction(obj: true);
				});
				yield return new WaitForSeconds(1.6f);
				yield return PackShowCardCoroutine(openedPackInfo.IsLucky);
				while (waitEndCount > 0)
				{
					yield return null;
				}
				m_currentPackSpine.Play("idle_Normal", 0f, p3: false);
			}
		}
		else
		{
			waitEndCount = 2;
			m_middleStateCtrl.SetToUIStateExtra("MiddleLeft", p2: false, p3: false, waitEndAction);
			m_packTitleStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, waitEndAction);
			while (waitEndCount > 0)
			{
				yield return null;
			}
			if (m_currentPackSpine != null)
			{
				waitEndCount = 1;
				m_currentPackSpine.Play("open_Normal" + m_random.Next(1, 4), 0f, p3: false, () =>
				{
					waitEndAction(obj: true);
				});
				yield return new WaitForSeconds(0.8f);
				yield return PackShowCardCoroutine(openedPackInfo.IsLucky);
				while (waitEndCount > 0)
				{
					yield return null;
				}
				m_currentPackSpine.Play("idle_Normal", 0f, p3: false);
			}
		}
		UIManager.Instance.GlobalUIInputEnable("PackOpenCoroutine", p2: true);
	}

	private IEnumerator PackShowCardCoroutine(bool p1)
	{
		int waitEndCount = 2;
		Action<bool> p2 = (bool flag) =>
		{
			waitEndCount--;
		};
		m_cardPanelStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, p2);
		m_cardShowStateCtrl.SetToUIStateExtra(p1 ? "5Card" : "3Card", p2: false, p3: true, p2);
		while (waitEndCount > 0)
		{
			yield return null;
		}
	}

	private IEnumerator PackCloseCoroutine(bool p1)
	{
		UIManager.Instance.GlobalUIInputEnable("PackCloseCoroutine", p2: false);
		UpdatePackList();
		int waitEndCount = 0;
		Action<bool> waitEndAction = (bool flag) =>
		{
			waitEndCount--;
		};
		if (p1)
		{
			waitEndCount = 5;
			m_panelStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, waitEndAction);
			m_cardPanelStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, waitEndAction);
		}
		else
		{
			waitEndCount = 2;
			m_cardPanelStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, waitEndAction);
		}
		m_playerInfoCtrl.PlayCardDisappearFx(p1, m_chooseCardIndexList, () =>
		{
			if (p1)
			{
				m_packListStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, waitEndAction);
				m_middleStateCtrl.SetToUIStateExtra("MiddleLeft", p2: false, p3: true, waitEndAction);
			}
		}, (bool obj) =>
		{
			waitEndAction(obj);
		});
		while (waitEndCount > 0)
		{
			yield return null;
		}
		UpdateView();
		UIManager.Instance.GlobalUIInputEnable("PackCloseCoroutine", p2: true);
	}

	private void UpdateCardList(XiyouOpenedCardPackInfo p1)
	{
		m_cardItemContainer.SetActiveSafely(p1 != null);
		if (p1 == null || p1.PackId == 0)
		{
			return;
		}
		for (int i = 0; i < m_cardItemList.Count; i++)
		{
			XiYouCardShopCardItemUIController xiYouCardShopCardItemUIController = m_cardItemList.get_Item(i);
			if (i >= p1.PackCards.Count)
			{
				xiYouCardShopCardItemUIController.SetActiveSafely(p2: false);
				continue;
			}
			xiYouCardShopCardItemUIController.SetActiveSafely(p2: true);
			xiYouCardShopCardItemUIController.UpdateView(p1.PackCards.get_Item(i));
			xiYouCardShopCardItemUIController.SetSelected(m_chooseCardIndexList.Contains(p1.PackCards.get_Item(i)));
		}
		m_chooseCountText.SetTextSafely(m_chooseCardIndexList.Count + "/" + p1.SelectCount);
	}

	private SpineActor GetOrCreateSpine(string p1)
	{
		if (m_packSpineDictionary.TryGetValue(p1, out var value))
		{
			return value;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(p1), m_packSpineDummy);
		if (gameObject == null)
		{
			return null;
		}
		value = gameObject.GetComponent<SpineActor>();
		if (value != null)
		{
			value.Init();
		}
		m_packSpineDictionary.set_Item(p1, value);
		return value;
	}

	private void OnClickPackItem(UIControllerBase p1)
	{
		XiYouCardShopPackItemUIController xiYouCardShopPackItemUIController = p1 as XiYouCardShopPackItemUIController;
		if (!(xiYouCardShopPackItemUIController == null))
		{
			if (m_curSelectedPackCtrl != null)
			{
				m_curSelectedPackCtrl.SetSelected(p1: false, p2: false);
			}
			m_curSelectedPackCtrl = xiYouCardShopPackItemUIController;
			m_curSelectedPackCtrl.SetSelected(p1: true, p2: false);
			m_currentSelectedPackId = m_curSelectedPackCtrl.PackInfo.ID;
			UpdateSelectedPackContent();
		}
	}

	private void OnClickBuyButton()
	{
		if (m_currentSelectedPackId == 0)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024mbe(m_currentSelectedPackId, out var p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		new XiyouOpenCardPackNetTask(m_currentSelectedPackId).Send((XiyouOpenCardPackNetTask xiyouOpenCardPackNetTask) =>
		{
			if (xiyouOpenCardPackNetTask.Result == 0)
			{
				m_chooseCardIndexList.Clear();
				UpdateView();
				if (m_packOpenCoroutine != null)
				{
					StopCoroutine(m_packOpenCoroutine);
				}
				m_packOpenCoroutine = StartCoroutine(PackOpenCoroutine());
			}
		});
	}

	private void OnClickCardItem(int p1)
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null || xiyouGameInfo.CardShopInfo.OpenedPackInfo == null)
		{
			return;
		}
		XiyouOpenedCardPackInfo openedPackInfo = xiyouGameInfo.CardShopInfo.OpenedPackInfo;
		if (m_chooseCardIndexList.Contains(p1))
		{
			m_cardItemList.get_Item(p1).SetSelected(p1: false);
			m_chooseCardIndexList.Remove(p1);
		}
		else
		{
			if (m_chooseCardIndexList.Count == 1 && openedPackInfo.SelectCount == 1)
			{
				m_cardItemList.get_Item(m_chooseCardIndexList.get_Item(0)).SetSelected(p1: false);
				m_chooseCardIndexList.Clear();
			}
			if (m_chooseCardIndexList.Count < openedPackInfo.SelectCount)
			{
				m_cardItemList.get_Item(p1).SetSelected(p1: true);
				m_chooseCardIndexList.Add(p1);
			}
		}
		m_chooseCountText.SetTextSafely(m_chooseCardIndexList.Count + "/" + openedPackInfo.SelectCount);
	}

	private void OnClickCardItemDetail(int p1)
	{
		XiYouRogueUIUtil.ShowXiYouCardDetailPanel(p1);
	}

	private void OnClickSkipButton()
	{
		m_chooseCardIndexList.Clear();
		foreach (XiYouCardShopCardItemUIController cardItem in m_cardItemList)
		{
			cardItem.SetSelected(p1: false);
		}
		SendChooseCardNetReq();
	}

	private void OnClickChooseButton()
	{
		if (m_chooseCardIndexList.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(14305, TipWindowUITask.TipType.Normal);
			return;
		}
		XiyouOpenedCardPackInfo openedPackInfo = GetOpenedPackInfo();
		if (m_chooseCardIndexList.Count < openedPackInfo.SelectCount && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ChooseCardCountLessTip))
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_XiYouChooseCardLessTip.GetString(), openedPackInfo.SelectCount, m_chooseCardIndexList.Count), SendChooseCardNetReq, null, (bool p1) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ChooseCardCountLessTip, !p1);
			}, StringTableId.StringTableId_InnerNotHint.GetString());
		}
		else
		{
			SendChooseCardNetReq();
		}
	}

	private void SendChooseCardNetReq()
	{
		if (!GameStaticVar.gamePlayer._0024Mbe(m_chooseCardIndexList, out var p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		bool isLucky = GetOpenedPackInfo()?.IsLucky ?? false;
		new XiyouPackChooseCardNetTask(m_chooseCardIndexList).Send((XiyouPackChooseCardNetTask xiyouPackChooseCardNetTask) =>
		{
			if (xiyouPackChooseCardNetTask.Result == 0)
			{
				if (m_packOpenCoroutine != null)
				{
					StopCoroutine(m_packOpenCoroutine);
				}
				m_packOpenCoroutine = StartCoroutine(PackCloseCoroutine(isLucky));
			}
		});
	}

	private XiyouOpenedCardPackInfo GetOpenedPackInfo()
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null)
		{
			return null;
		}
		return xiyouGameInfo.CardShopInfo.OpenedPackInfo;
	}
}
