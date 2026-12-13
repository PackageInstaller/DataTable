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

public class FlopGameRandomStoreUIController : UIControllerBase
{
	public int linenum = 10;

	public Action<FlopGameRandomStoreItemUIController> Event_OnItemClicked;

	public Action<FlopGameRandomStoreCurrencyUIController> Event_OnCurrencyClicked;

	private GameObjectPool<FlopGameRandomStoreItemUIController> m_storeItemPool = new GameObjectPool<FlopGameRandomStoreItemUIController>();

	private GameObjectPool<FlopGameRandomStoreCurrencyUIController> m_currencyPool = new GameObjectPool<FlopGameRandomStoreCurrencyUIController>();

	private GameObjectPoolIns m_barPool = new GameObjectPoolIns();

	private List<Text> m_titleList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listScrollView;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GridLayoutGroup m_contentGridLayoutGroup;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/BorderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_borderGroup;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/BorderGroup/BorderImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_borderImage;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shopItem;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./PlayerCurrency/Currency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency;

	[AutoBind("./TitlegGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText0;

	[AutoBind("./TitlegGroup/TextGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText1;

	[AutoBind("./TitlegGroup/TextGroup/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	[AutoBind("./TitlegGroup/TextGroup/Text (3)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText3;

	[AutoBind("./TitlegGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_explainButton;

	[AutoBind("./Detail/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refreshButton;

	[AutoBind("./Detail/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_refreshButtonUIState;

	[AutoBind("./Detail/RefreshButton/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_refreshImageIcon;

	[AutoBind("./Detail/RefreshButton/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_refreshTextNum;

	[AutoBind("./Detail/None", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_none;

	[AutoBind("./Detail/NoneCat", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_noneCat;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storeItemPool.Setup(m_shopItem, m_content);
		m_currencyPool.Setup(m_currency, m_playerCurrency);
		m_barPool.Setup(m_borderImage, m_borderGroup);
		m_shopItem.SetActiveSafely(_1: false);
		m_currency.SetActiveSafely(_1: false);
		m_borderImage.SetActiveSafely(_1: false);
		m_titleList = new List<Text> { m_titleText0, m_titleText1, m_titleText2, m_titleText3 };
	}

	public void CleanComponent()
	{
		m_storeItemPool.Destroy();
		m_currencyPool.Destroy();
		m_barPool.Destroy();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, bool _1 = false)
	{
		m_refreshButton.SetActiveSafely(_1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitView(TearlessGateRandomShopGridInfo _1, List<FlopGameRandomStoreUITask.RandomStoreItemData> _1, HashSet<int> _1)
	{
		if (_1 != null)
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			ConfigDataTearlessGateRandomStoreInitRuleInfo configDataTearlessGateRandomStoreInitRuleInfo = ((configDataTearlessGateEventInfo != null) ? ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreInitRuleInfo(configDataTearlessGateEventInfo.Param1) : null);
			if (configDataTearlessGateRandomStoreInitRuleInfo != null)
			{
				int num = 0;
				char[] array = configDataTearlessGateRandomStoreInitRuleInfo.TITLE.ToArray();
				foreach (char c in array)
				{
					if (num >= m_titleList.Count)
					{
						break;
					}
					m_titleList.get_Item(num).SetActiveSafely(_1: true);
					m_titleList.get_Item(num).text = c.ToString();
					num++;
				}
				for (int j = configDataTearlessGateRandomStoreInitRuleInfo.TITLE.Length; j < m_titleList.Count; j++)
				{
					m_titleList.get_Item(j).SetActiveSafely(_1: false);
				}
			}
			else
			{
				foreach (Text title in m_titleList)
				{
					title.SetActiveSafely(_1: false);
				}
			}
		}
		if (_1 == null || _1.Count == 0)
		{
			m_none.SetActiveSafely(_1: true);
			m_noneCat.SetActiveSafely(_1: true);
			return;
		}
		m_none.SetActiveSafely(_1: false);
		m_noneCat.SetActiveSafely(_1: false);
		m_storeItemPool.Deactive();
		foreach (FlopGameRandomStoreUITask.RandomStoreItemData item in _1)
		{
			bool _2 = false;
			FlopGameRandomStoreItemUIController flopGameRandomStoreItemUIController = m_storeItemPool.Allocate(out _2);
			if (_2)
			{
				flopGameRandomStoreItemUIController.SetButtonClickListener("m_buttonEx", OnItemClicked);
			}
			flopGameRandomStoreItemUIController.InitItem(item);
		}
		int num2 = Mathf.FloorToInt((2f * RectTransformUtility.CalculateRelativeRectTransformBounds(m_content.transform).extents.x - (float)m_contentGridLayoutGroup.padding.left - (float)m_contentGridLayoutGroup.padding.right + m_contentGridLayoutGroup.spacing.x) / (m_contentGridLayoutGroup.cellSize.x + m_contentGridLayoutGroup.spacing.x));
		int num3 = Mathf.CeilToInt((float)linenum / (float)num2);
		m_barPool.Deactive();
		for (int k = 0; k < num3; k++)
		{
			bool _3 = false;
			m_barPool.Allocate(out _3);
		}
		m_currencyPool.Deactive();
		foreach (int item2 in _1)
		{
			bool _4 = false;
			FlopGameRandomStoreCurrencyUIController flopGameRandomStoreCurrencyUIController = m_currencyPool.Allocate(out _4);
			if (_4)
			{
				flopGameRandomStoreCurrencyUIController.SetButtonClickListener("m_clickAreaButton", OnCurrencyClicked);
			}
			flopGameRandomStoreCurrencyUIController.InitItem(item2);
		}
	}

	public void UpdateCurrency()
	{
		foreach (FlopGameRandomStoreCurrencyUIController item in m_currencyPool.GetList())
		{
			item.UpdateView();
		}
	}

	public void UpdateRefreshButton()
	{
		int  = 0;
		if (GameStaticVar.gamePlayer._0024OWD(out ))
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			if (configDataItemInfo != null)
			{
				UIUtility.SetItemIcon(m_refreshImageIcon, configDataItemInfo.ID, configDataItemInfo.ItemType);
			}
			m_refreshTextNum.text = .ToString();
			m_refreshButtonUIState.SetToUIStateExtra(( > 0) ? "Normal" : "Free");
		}
	}

	private void OnItemClicked(UIControllerBase _1)
	{
		if (Event_OnItemClicked != null)
		{
			FlopGameRandomStoreItemUIController flopGameRandomStoreItemUIController = _1 as FlopGameRandomStoreItemUIController;
			if (flopGameRandomStoreItemUIController != null)
			{
				Event_OnItemClicked(flopGameRandomStoreItemUIController);
			}
		}
	}

	private void OnCurrencyClicked(UIControllerBase _1)
	{
		if (Event_OnCurrencyClicked != null)
		{
			FlopGameRandomStoreCurrencyUIController flopGameRandomStoreCurrencyUIController = _1 as FlopGameRandomStoreCurrencyUIController;
			if (flopGameRandomStoreCurrencyUIController != null)
			{
				Event_OnCurrencyClicked(flopGameRandomStoreCurrencyUIController);
			}
		}
	}
}
