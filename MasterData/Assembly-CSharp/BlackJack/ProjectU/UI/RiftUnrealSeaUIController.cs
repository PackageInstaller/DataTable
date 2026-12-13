using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftUnrealSeaUIController : UIControllerBase
{
	private CommonCurrencyItemsUIController m_currencyCtrl;

	private RiftUnrealSeaLevelListUIController m_levelPanelCtrl;

	private List<RiftUnrealSeaChapterItemUIController> m_chapterItemList = new List<RiftUnrealSeaChapterItemUIController>();

	private GameObjectPool<RiftUnrealSeaChapterItemUIController> m_chapterItemPool = new GameObjectPool<RiftUnrealSeaChapterItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_currencyRoot;

	[AutoBind("./Detail/ListScrollView/Viewport/", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_chapterListRootViewport;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_chapterListRoot;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapterObj;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_chapterRootLayOut;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelPanelObj;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./BottomGorup/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeText;

	[AutoBind("./Detail/LeftCoverImage/PaiziImage/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shopButton;

	[AutoBind("./Detail/LeftCoverImage/PaiziImage/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shopRedPoint;

	[AutoBind("./ButtonGroup/HuiGuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./ButtonGroup/AssembleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./ButtonGroup/AssembleButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipSeparatorChuanGongObj;

	[AutoBind("./BottomGorup/GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityJumpButton;

	[AutoBind("./ButtonGroup/YongBinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_yongbingButton;

	[AutoBind("./BottomGorup/GotGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementText;

	[AutoBind("./Detail/LeftCoverImage/PaiziImage/PanelMiddle/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<int> EventOnChapterClick;

	public event Action<int, int, int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyRoot);
		GameObjectUtility.AddControllerToGameObject<RiftUnrealSeaChapterItemUIController>(m_chapterObj);
		m_chapterItemPool.Setup(m_chapterObj, m_chapterListRoot.gameObject);
		m_chapterObj.SetActiveSafely(_1: false);
		m_levelPanelCtrl = GameObjectUtility.AddControllerToGameObject<RiftUnrealSeaLevelListUIController>(m_levelPanelObj);
		m_levelPanelCtrl.EventOnLevelItemClick += OnLevelItemClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, int _1, ILBOperationalActivityBase _1)
	{
		m_currencyCtrl.Init(0, null);
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(_1);
		m_chapterItemPool.Deactive();
		m_chapterItemList.Clear();
		foreach (ConfigDataRiftUnrealSeaChapterInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftUnrealSeaChapterInfo().Values)
		{
			if (value.EntryId == _1)
			{
				bool _2 = false;
				RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController = m_chapterItemPool.Allocate(out _2);
				if (_2)
				{
					riftUnrealSeaChapterItemUIController.Init();
					riftUnrealSeaChapterItemUIController.EventOnChapterClick += OnChapterItemClick;
				}
				riftUnrealSeaChapterItemUIController.UpdateItem(_1._0024dCe(), value.ID);
				m_chapterItemList.Add(riftUnrealSeaChapterItemUIController);
			}
		}
		RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController2 = m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController3) => riftUnrealSeaChapterItemUIController3.ChapterId == _1);
		if (riftUnrealSeaChapterItemUIController2 != null)
		{
			float x = GetTargetPosX(riftUnrealSeaChapterItemUIController2.ChapterId) * -1f;
			Vector2 anchoredPosition = m_chapterListRoot.anchoredPosition;
			anchoredPosition.x = x;
			m_chapterListRoot.anchoredPosition = anchoredPosition;
		}
		else
		{
			Vector2 anchoredPosition2 = m_chapterListRoot.anchoredPosition;
			anchoredPosition2.x = 0f;
			m_chapterListRoot.anchoredPosition = anchoredPosition2;
		}
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_activityTimeText.SetTextSafely($"{_1._0024FCe().ToString(text)}-{_1._0024gCe().ToString(text)}");
		m_rewardTimeText.SetTextSafely($"{_1._0024fCe().ToString(text)}-{_1._0024GCe().ToString(text)}");
		m_nameText.SetTextSafely(configDataRiftUnrealSeaInfo.Name);
		m_levelPanelCtrl.ShowOrHidePanel(false, true);
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataRiftUnrealSeaInfo.EquipSeparatorType);
		m_equipSeparatorChuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
	}

	public void HideCatalogueList()
	{
		for (int i = 0; i < m_chapterItemList.Count; i++)
		{
			m_chapterItemList.get_Item(i).HideItem();
		}
	}

	public void PlayShowUIState()
	{
		for (int i = 0; i < m_chapterItemList.Count; i++)
		{
			m_chapterItemList.get_Item(i).PlayShowState(0.1f * (float)i);
		}
	}

	public void UpdatePanel(int _1, int _1, int _1, int _1, List<int> _1, int _1, int _1, bool _1)
	{
		if (_1 != 0)
		{
			int num = 0;
			foreach (RiftUnrealSeaChapterItemUIController chapterItem in m_chapterItemList)
			{
				chapterItem.RefreshItem();
				chapterItem.transform.SetSiblingIndex(num);
				num++;
				if (_1 == chapterItem.ChapterId)
				{
					m_levelPanelCtrl.transform.SetSiblingIndex(num);
					m_levelPanelCtrl.UpdateLevelList(_1, _1, _1, _1, _1);
					m_levelPanelCtrl.ShowOrHidePanel(true, false);
					num++;
				}
			}
		}
		else
		{
			m_levelPanelCtrl.ShowOrHidePanel(_1: false, _1);
		}
		m_achievementText.SetTextSafely($"{_1}/{_1}");
		m_currencyCtrl.Refresh();
		m_shopRedPoint.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(_1));
	}

	public void UpdateRedPoint(bool _1)
	{
		foreach (RiftUnrealSeaChapterItemUIController chapterItem in m_chapterItemList)
		{
			chapterItem.UpdateRedPoint(_1);
		}
	}

	public RiftUnrealSeaChapterItemUIController GetSelectCatalogueItem(int _1)
	{
		return m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController) => riftUnrealSeaChapterItemUIController.ChapterId == _1);
	}

	public void SetChapterItemToCenter(int _1, Action _1)
	{
		StartCoroutine(DoSetChapterItemToCenter(_1, _1));
	}

	public void SetLevelItemToCenter(int _1)
	{
	}

	private IEnumerator DoSetChapterItemToCenter(int _1, Action _1)
	{
		if (m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController) => riftUnrealSeaChapterItemUIController.ChapterId == _1) == null)
		{
			yield break;
		}
		float targetPosx = GetTargetPosX(_1) * -1f;
		if (Mathf.Approximately(m_chapterListRoot.anchoredPosition.x, targetPosx))
		{
			_1?.Invoke();
			yield break;
		}
		float startPosX = m_chapterListRoot.anchoredPosition.x;
		float totalTime = 0.2f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float t = time / totalTime;
			float x = Mathf.Lerp(startPosX, targetPosx, t);
			Vector2 anchoredPosition = m_chapterListRoot.anchoredPosition;
			anchoredPosition.x = x;
			m_chapterListRoot.anchoredPosition = anchoredPosition;
			yield return null;
		}
		Vector2 anchoredPosition2 = m_chapterListRoot.anchoredPosition;
		anchoredPosition2.x = targetPosx;
		m_chapterListRoot.anchoredPosition = anchoredPosition2;
		_1?.Invoke();
	}

	private float GetTargetPosX(int _1)
	{
		RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController = m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController2) => riftUnrealSeaChapterItemUIController2.ChapterId == _1);
		if (riftUnrealSeaChapterItemUIController == null)
		{
			return 0f;
		}
		int num = m_chapterItemList.IndexOf(riftUnrealSeaChapterItemUIController);
		float num2 = (float)m_chapterRootLayOut.padding.left + (float)num * (riftUnrealSeaChapterItemUIController.Width + m_chapterRootLayOut.spacing) - m_chapterRootLayOut.spacing;
		float num3 = (float)m_chapterRootLayOut.padding.left + riftUnrealSeaChapterItemUIController.Width + m_levelPanelCtrl.Width + (float)(m_chapterItemList.Count - 1) * (riftUnrealSeaChapterItemUIController.Width + m_chapterRootLayOut.spacing) + (float)m_chapterRootLayOut.padding.right;
		if (num3 - num2 < m_chapterListRootViewport.rect.width)
		{
			num2 = num3 - m_chapterListRootViewport.rect.width;
		}
		return num2;
	}

	private void OnChapterItemClick(int _1)
	{
		if (EventOnChapterClick != null)
		{
			EventOnChapterClick(_1);
		}
	}

	private void OnLevelItemClick(int _1, int _1, int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1, _1, _1);
		}
	}
}
