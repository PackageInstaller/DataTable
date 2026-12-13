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
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PriviledgeShortCutUIControl : UIControllerBase
{
	private List<ConfigDataGiftStoreItemInfo> giftcfgs = new List<ConfigDataGiftStoreItemInfo>();

	private MonthCardUIControl m_CardCtrl1;

	private MonthCardUIControl m_CardCtrl2;

	private MonthCardUIControl m_CardCtrl3;

	private MonthCardUIControl m_CardCtrl4;

	public Func<ConfigDataGiftStoreItemInfo, bool> OnBuyConfirm;

	public Func<ConfigDataFixedStoreItemInfo, bool> OnFixStoreBuyConfirm;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/LeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_MonthCard1;

	[AutoBind("./Detail/LeftPanel01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_MonthCard2;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_MonthCard3;

	[AutoBind("./Detail/RightGroup01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_MonthCard4;

	[AutoBind("./DescTipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTipPanel;

	[AutoBind("./DescTipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateTipPanel;

	[AutoBind("./DescTipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnTipPanel;

	[AutoBind("./DescTipPanel/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDes;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_CardCtrl1 = GameObjectUtility.AddControllerToGameObject<MonthCardUIControl>(m_MonthCard1);
		m_CardCtrl2 = GameObjectUtility.AddControllerToGameObject<MonthCardUIControl>(m_MonthCard2);
		m_CardCtrl3 = GameObjectUtility.AddControllerToGameObject<MonthCardUIControl>(m_MonthCard3);
		m_CardCtrl4 = GameObjectUtility.AddControllerToGameObject<MonthCardUIControl>(m_MonthCard4);
		m_CardCtrl1.OnBuyOperation = OnBuy;
		m_CardCtrl1.OnPickOperation = OnClick;
		m_CardCtrl2.OnBuyOperation = OnBuy;
		m_CardCtrl2.OnPickOperation = OnClick;
		m_CardCtrl3.OnBuyOperation = OnBuy;
		m_CardCtrl3.OnPickOperation = OnClick;
		m_CardCtrl4.OnBuyOperation = OnBuy;
		m_CardCtrl4.OnPickOperation = OnClick;
		m_btnTipPanel.onClick.AddListener(OnCloseTip);
	}

	public void Refresh()
	{
		m_goTipPanel.SetActiveSafely(_1: false);
		Dictionary<int, ConfigDataMonthCardInfo> allConfigDataMonthCardInfo = ConfigDataLoader.Instance.GetAllConfigDataMonthCardInfo();
		giftcfgs.Clear();
		foreach (KeyValuePair<int, ConfigDataMonthCardInfo> item in allConfigDataMonthCardInfo)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Key);
			if (configDataGiftStoreItemInfo != null)
			{
				giftcfgs.Add(configDataGiftStoreItemInfo);
			}
		}
		giftcfgs.Sort((ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo2, ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo3) =>
		{
			int num = configDataGiftStoreItemInfo2.Sort - configDataGiftStoreItemInfo3.Sort;
			return (num != 0) ? num : (configDataGiftStoreItemInfo2.ID - configDataGiftStoreItemInfo3.ID);
		});
		if (giftcfgs.Count > 0)
		{
			m_CardCtrl1.Show(giftcfgs.get_Item(0));
		}
		if (giftcfgs.Count > 1)
		{
			m_CardCtrl2.Show(giftcfgs.get_Item(1));
		}
		if (giftcfgs.Count > 2)
		{
			m_CardCtrl3.Show(giftcfgs.get_Item(2));
		}
		if (giftcfgs.Count > 3)
		{
			m_CardCtrl4.Show(giftcfgs.get_Item(3));
		}
	}

	public void Show()
	{
		m_commonUIState.SetToUIStateExtra("Show");
		Refresh();
		PlayerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_MonthCard);
		PlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_MonthCard, PlayerContext.GetCurrServerTime().DayOfYear);
		PlayerContext.GamePlayer._0024aZd(GameFunctionType.GameFunctionType_MonthCard);
		PlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_MonthCard, 0, new List<int>(ConfigDataLoader.Instance.GetAllConfigDataMonthCardInfo().Keys));
		StoreUITask.UpdatePrivilegeRedPoint();
	}

	public void OnClose(Action _1)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			_1();
		});
	}

	public void OnBuy(ConfigDataGiftStoreItemInfo _1)
	{
		if (OnBuyConfirm != null)
		{
			OnBuyConfirm(_1);
		}
	}

	public void OnClick(ConfigDataGiftStoreItemInfo _1, GameObject _1)
	{
		m_stateTipPanel.GetComponent<RectTransform>().anchoredPosition = _1.GetComponent<RectTransform>().anchoredPosition;
		m_stateTipPanel.SetToUIStateExtra("Show");
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1.ID);
		if (configDataMonthCardInfo != null)
		{
			m_txtDes.text = ConfigDataUtils._0024MGb(configDataMonthCardInfo.DescStrKey);
		}
	}

	public void OnCloseTip()
	{
		m_stateTipPanel.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_goTipPanel.SetActiveSafely(_1: false);
		});
	}
}
