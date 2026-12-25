using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalShiTangUIController : UIControllerBase
{
	public Action<ConfigDataUnrealSeaInfo> OnLevelClick;

	public Action<ConfigDataUnrealSeaInfo> OnLevelConfirmClick;

	private List<FestivalShiTangItemUIController> m_levelItems = new List<FestivalShiTangItemUIController>();

	private FestivalShiTangItemUIController m_selectedLevelItem;

	private Tweener m_rect2DMaskTween;

	private int m_settingId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_taskButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./TaskButton/Group/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_taskRedPoint;

	[AutoBind("./StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startButton;

	[AutoBind("./StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_startStateCtrl;

	[AutoBind("./DishGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	[AutoBind("./DishPanel", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_contentPanelStateCtrl;

	[AutoBind("./DishPanel/Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_panelBtn;

	[AutoBind("./DishPanel/Detail/TitText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_panelTitle;

	[AutoBind("./DishPanel/Detail/ClickButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_panelBottomTxt;

	[AutoBind("./DishPanel/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_panelScroll;

	[AutoBind("./DishPanel/Detail/ScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panelMask2DRect;

	[AutoBind("./DishPanel/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_panelConent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_itemParent.childCount; i++)
		{
			FestivalShiTangItemUIController festivalShiTangItemUIController = GameObjectUtility.AddControllerToGameObject<FestivalShiTangItemUIController>(m_itemParent.GetChild(i).gameObject);
			festivalShiTangItemUIController.OnLevelItemClick = OnLevelItemClick;
			m_levelItems.Add(festivalShiTangItemUIController);
		}
		if (null != m_panelBtn)
		{
			m_panelBtn.onClick.AddListener(OnPanelBtnClick);
		}
	}

	public UIProcess GetShowUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", p3: false, p1));
	}

	public UIProcess GetCloseUIProcess(bool p1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", p1));
	}

	public UIProcess GetPanelUIProcess(bool p1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_contentPanelStateCtrl, p1 ? "Close" : "Show"));
	}

	public void UpdatePanel(bool p1, int p2, List<ConfigDataUnrealSeaInfo> p3)
	{
		m_settingId = p2;
		for (int i = 0; i < p3.Count && i < m_levelItems.Count; i++)
		{
			FestivalShiTangItemUIController festivalShiTangItemUIController = m_levelItems.get_Item(i);
			ConfigDataUnrealSeaInfo p4 = p3.get_Item(i);
			festivalShiTangItemUIController.UpdateLevel(p2, p4);
		}
	}

	public void UpdateSelectLevel(ConfigDataUnrealSeaInfo p1, bool p2 = true)
	{
		int num = -1;
		for (int num2 = m_levelItems.Count - 1; num2 >= 0; num2--)
		{
			FestivalShiTangItemUIController festivalShiTangItemUIController = m_levelItems.get_Item(num2);
			if (festivalShiTangItemUIController.SeaInfoCnf == p1)
			{
				num = num2;
				SelectLevelItem(festivalShiTangItemUIController);
				break;
			}
		}
		m_startStateCtrl.SetToUIStateExtra((num >= 0) ? "Normal" : "Gray");
	}

	public void UpdateContentPanel(ConfigDataUnrealSeaInfo p1)
	{
		if (p1 != null)
		{
			ConfigDataFestiveShiTang configDataFestiveShiTang = ConfigDataLoader.Instance.GetConfigDataFestiveShiTang(p1.ID);
			if (configDataFestiveShiTang != null)
			{
				m_panelBottomTxt.SetTextSafely(configDataFestiveShiTang.PageBottom);
				m_panelConent.SetTextSafely(configDataFestiveShiTang.PageContent);
				m_panelTitle.SetTextSafely(configDataFestiveShiTang.Name);
				m_panelMask2DRect.SetHeight(0f);
				RectTransform component = m_panelScroll.GetComponent<RectTransform>();
				m_rect2DMaskTween = m_panelMask2DRect.DOSizeDelta(new Vector2(m_panelMask2DRect.sizeDelta.x, component.sizeDelta.y), 15f).SetDelay(0.5f);
			}
		}
	}

	private void OnLevelItemClick(FestivalShiTangItemUIController p1)
	{
		if (OnLevelClick != null)
		{
			OnLevelClick(p1.SeaInfoCnf);
		}
	}

	private void SelectLevelItem(FestivalShiTangItemUIController p1)
	{
		if (!(m_selectedLevelItem == p1))
		{
			if (m_selectedLevelItem != p1 && null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(p1: false);
			}
			m_selectedLevelItem = p1;
			if (null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(p1: true);
			}
		}
	}

	private void OnPanelBtnClick()
	{
		float y = m_panelMask2DRect.sizeDelta.y;
		RectTransform component = m_panelScroll.GetComponent<RectTransform>();
		bool flag = y > m_panelConent.preferredHeight + 20f || y >= component.sizeDelta.y - 1f;
		m_rect2DMaskTween.Complete();
		if ((OnLevelConfirmClick != null) & flag)
		{
			OnLevelConfirmClick(m_selectedLevelItem.SeaInfoCnf);
		}
	}
}
