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

	public UIProcess GetShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public UIProcess GetPanelUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_contentPanelStateCtrl, _1 ? "Close" : "Show"));
	}

	public void UpdatePanel(bool _1, int _1, List<ConfigDataUnrealSeaInfo> _1)
	{
		m_settingId = _1;
		for (int i = 0; i < _1.Count && i < m_levelItems.Count; i++)
		{
			FestivalShiTangItemUIController festivalShiTangItemUIController = m_levelItems.get_Item(i);
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = _1.get_Item(i);
			festivalShiTangItemUIController.UpdateLevel(_1, configDataUnrealSeaInfo);
		}
	}

	public void UpdateSelectLevel(ConfigDataUnrealSeaInfo _1, bool _1 = true)
	{
		int num = -1;
		for (int num2 = m_levelItems.Count - 1; num2 >= 0; num2--)
		{
			FestivalShiTangItemUIController festivalShiTangItemUIController = m_levelItems.get_Item(num2);
			if (festivalShiTangItemUIController.SeaInfoCnf == _1)
			{
				num = num2;
				SelectLevelItem(festivalShiTangItemUIController);
				break;
			}
		}
		m_startStateCtrl.SetToUIStateExtra((num >= 0) ? "Normal" : "Gray");
	}

	public void UpdateContentPanel(ConfigDataUnrealSeaInfo _1)
	{
		if (_1 != null)
		{
			ConfigDataFestiveShiTang configDataFestiveShiTang = ConfigDataLoader.Instance.GetConfigDataFestiveShiTang(_1.ID);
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

	private void OnLevelItemClick(FestivalShiTangItemUIController _1)
	{
		if (OnLevelClick != null)
		{
			OnLevelClick(_1.SeaInfoCnf);
		}
	}

	private void SelectLevelItem(FestivalShiTangItemUIController _1)
	{
		if (!(m_selectedLevelItem == _1))
		{
			if (m_selectedLevelItem != _1 && null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(_1: false);
			}
			m_selectedLevelItem = _1;
			if (null != m_selectedLevelItem)
			{
				m_selectedLevelItem.SetSelected(_1: true);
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
