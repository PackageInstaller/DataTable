using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouChooseEventUIController : UIControllerBase
{
	private int m_currentSelectedId;

	private XiYouChooseEventChooseItemUIController m_curSelectedChooseCtrl;

	private readonly GameObjectPool<XiYouChooseEventChooseItemUIController> m_chooseItemPool = new GameObjectPool<XiYouChooseEventChooseItemUIController>();

	private CurrencyItemUIController m_currencyCtrl1;

	private CurrencyItemUIController m_currencyCtrl2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./PlayerCurrency/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency1Group;

	[AutoBind("./PlayerCurrency/Currency2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency2Group;

	[AutoBind("./BGImage/SoftMask/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_backgroundImage;

	[AutoBind("./PanelTitle/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chooseItemTemplate;

	public event Action<int> EventOnConfirm;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_chooseItemPool.Setup(m_chooseItemTemplate, m_chooseItemTemplate.transform.parent.gameObject);
		m_currencyCtrl1 = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_currency1Group);
		m_currencyCtrl2 = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_currency2Group);
	}

	public void UpdateView(XiyouChooseEventInfo p1)
	{
		UpdateCurrencyInfo(GameStaticVar.gamePlayer._0024nbe());
		if (p1 == null || p1.EventType != XiyouEventType.XiyouEventType_Choose)
		{
			return;
		}
		ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(p1.EventId);
		if (configDataXiyouChooseEventInfo == null)
		{
			return;
		}
		m_title.SetTextSafely(configDataXiyouChooseEventInfo.Name);
		m_desc.SetTextSafely(configDataXiyouChooseEventInfo.Desc);
		if (m_backgroundImage != null)
		{
			m_backgroundImage.SetSpriteSafely(configDataXiyouChooseEventInfo.Background);
			Vector3 vector = m_backgroundImage.rectTransform.anchoredPosition;
			vector.x = configDataXiyouChooseEventInfo.BgPosX;
			vector.y = configDataXiyouChooseEventInfo.BgPosY;
			m_backgroundImage.rectTransform.anchoredPosition = vector;
		}
		m_chooseItemPool.Deactive();
		for (int i = 0; i < configDataXiyouChooseEventInfo.XiyouEffectList.Count; i++)
		{
			int num = configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(i);
			ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(num);
			if (configDataXiyouChooseEffectInfo != null)
			{
				XiYouChooseEventChooseItemUIController xiYouChooseEventChooseItemUIController = m_chooseItemPool.Allocate(out var p2);
				bool p3 = GameStaticVar.gamePlayer._0024lfD(p1.EventId, i, out var p4);
				xiYouChooseEventChooseItemUIController.UpdateView(configDataXiyouChooseEffectInfo, p3, p4);
				xiYouChooseEventChooseItemUIController.SetSelected(m_currentSelectedId == num, p2: true);
				if (p2)
				{
					xiYouChooseEventChooseItemUIController.SetButtonClickListener("m_button", OnClickPackItem);
					xiYouChooseEventChooseItemUIController.SetButtonClickListener("m_confirmButton", OnClickConfirm);
				}
			}
		}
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

	private void OnClickPackItem(UIControllerBase p1)
	{
		XiYouChooseEventChooseItemUIController xiYouChooseEventChooseItemUIController = p1 as XiYouChooseEventChooseItemUIController;
		if (xiYouChooseEventChooseItemUIController == null || xiYouChooseEventChooseItemUIController.EffectInfo == null)
		{
			return;
		}
		if (xiYouChooseEventChooseItemUIController.ErrorCode != 0)
		{
			TipWindowUITask.ShowTipWindow(xiYouChooseEventChooseItemUIController.ErrorCode, TipWindowUITask.TipType.Normal);
			return;
		}
		if (m_curSelectedChooseCtrl != null && m_curSelectedChooseCtrl.gameObject.activeSelf)
		{
			m_curSelectedChooseCtrl.SetSelected(p1: false, p2: false);
		}
		m_curSelectedChooseCtrl = xiYouChooseEventChooseItemUIController;
		m_curSelectedChooseCtrl.SetSelected(p1: true, p2: false);
		m_currentSelectedId = m_curSelectedChooseCtrl.EffectInfo.ID;
	}

	private void OnClickConfirm(UIControllerBase p1)
	{
		XiYouChooseEventChooseItemUIController xiYouChooseEventChooseItemUIController = p1 as XiYouChooseEventChooseItemUIController;
		if (!(xiYouChooseEventChooseItemUIController == null) && EventOnConfirm != null)
		{
			EventOnConfirm(xiYouChooseEventChooseItemUIController.EffectInfo.ID);
		}
	}
}
