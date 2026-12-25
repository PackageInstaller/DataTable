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
		m_chapterObj.SetActiveSafely(p2: false);
		m_levelPanelCtrl = GameObjectUtility.AddControllerToGameObject<RiftUnrealSeaLevelListUIController>(m_levelPanelObj);
		m_levelPanelCtrl.EventOnLevelItemClick += OnLevelItemClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1, int p2, ILBOperationalActivityBase p3)
	{
		m_currencyCtrl.Init(0, null);
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(p1);
		m_chapterItemPool.Deactive();
		m_chapterItemList.Clear();
		foreach (ConfigDataRiftUnrealSeaChapterInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftUnrealSeaChapterInfo().Values)
		{
			if (value.EntryId == p1)
			{
				bool p4 = false;
				RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController = m_chapterItemPool.Allocate(out p4);
				if (p4)
				{
					riftUnrealSeaChapterItemUIController.Init();
					riftUnrealSeaChapterItemUIController.EventOnChapterClick += OnChapterItemClick;
				}
				riftUnrealSeaChapterItemUIController.UpdateItem(p3._0024eke(), value.ID);
				m_chapterItemList.Add(riftUnrealSeaChapterItemUIController);
			}
		}
		RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController2 = m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController3) => riftUnrealSeaChapterItemUIController3.ChapterId == p2);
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
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_activityTimeText.SetTextSafely($"{p3._0024Gke().ToString(text)}-{p3._0024hke().ToString(text)}");
		m_rewardTimeText.SetTextSafely($"{p3._0024gke().ToString(text)}-{p3._0024Hke().ToString(text)}");
		m_nameText.SetTextSafely(configDataRiftUnrealSeaInfo.Name);
		m_levelPanelCtrl.ShowOrHidePanel(p1: false, p2: true);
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

	public void UpdatePanel(int p1, int p2, int p3, int p4, List<int> p5, int p6, int p7, bool p8)
	{
		if (p3 != 0)
		{
			int num = 0;
			foreach (RiftUnrealSeaChapterItemUIController chapterItem in m_chapterItemList)
			{
				chapterItem.RefreshItem();
				chapterItem.transform.SetSiblingIndex(num);
				num++;
				if (p3 == chapterItem.ChapterId)
				{
					m_levelPanelCtrl.transform.SetSiblingIndex(num);
					m_levelPanelCtrl.UpdateLevelList(p1, p2, p3, p4, p5);
					m_levelPanelCtrl.ShowOrHidePanel(p1: true, p2: false);
					num++;
				}
			}
		}
		else
		{
			m_levelPanelCtrl.ShowOrHidePanel(p1: false, p8);
		}
		m_achievementText.SetTextSafely($"{p7}/{p6}");
		m_currencyCtrl.Refresh();
		m_shopRedPoint.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(p1));
	}

	public void UpdateRedPoint(bool p1)
	{
		foreach (RiftUnrealSeaChapterItemUIController chapterItem in m_chapterItemList)
		{
			chapterItem.UpdateRedPoint(p1);
		}
	}

	public RiftUnrealSeaChapterItemUIController GetSelectCatalogueItem(int p1)
	{
		return m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController) => riftUnrealSeaChapterItemUIController.ChapterId == p1);
	}

	public void SetChapterItemToCenter(int p1, Action p2)
	{
		StartCoroutine(DoSetChapterItemToCenter(p1, p2));
	}

	public void SetLevelItemToCenter(int p1)
	{
	}

	private IEnumerator DoSetChapterItemToCenter(int p1, Action p2)
	{
		if (m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController) => riftUnrealSeaChapterItemUIController.ChapterId == p1) == null)
		{
			yield break;
		}
		float targetPosx = GetTargetPosX(p1) * -1f;
		if (Mathf.Approximately(m_chapterListRoot.anchoredPosition.x, targetPosx))
		{
			p2?.Invoke();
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
		p2?.Invoke();
	}

	private float GetTargetPosX(int p1)
	{
		RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController = m_chapterItemList.Find((RiftUnrealSeaChapterItemUIController riftUnrealSeaChapterItemUIController2) => riftUnrealSeaChapterItemUIController2.ChapterId == p1);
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

	private void OnChapterItemClick(int p1)
	{
		if (EventOnChapterClick != null)
		{
			EventOnChapterClick(p1);
		}
	}

	private void OnLevelItemClick(int p1, int p2, int p3)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1, p2, p3);
		}
	}
}
