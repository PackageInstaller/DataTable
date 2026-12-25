using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryUIController : UIControllerBase
{
	public int oFfset = 30;

	public DiaryUIMode m_curMode;

	private GameObjectPool<CampDiaryChapterItemUIController> m_chapterItemPool = new GameObjectPool<CampDiaryChapterItemUIController>();

	private CampDiaryChapterItemUIController m_curChapter;

	private GameObject m_chapterDetailObj;

	private CampDiaryChapterDetailUIController m_chapterDetailCtrl;

	private GameObjectPool<CampDiaryStoryItemUIController> m_scenarioItemPool = new GameObjectPool<CampDiaryStoryItemUIController>();

	private CampDiaryStoryItemUIController m_curScenarioItem;

	private GameObject m_scenarioDetailObj;

	private CampDiaryStoryDetailUIController m_scenarioDetailCtrl;

	[AutoBind("./DetailGroup/Detail/ChapterScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapterContent;

	[AutoBind("./DetailGroup/Detail/ChapterScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_chapterListScoll;

	[AutoBind("./DetailGroup/ToggleGroup/MemeryToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_memeryToggle;

	[AutoBind("./DetailGroup/ToggleGroup/PlotToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_plotToggle;

	[AutoBind("./DetailGroup/ToggleGroup/ChapterToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chapterToggle;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailGroupCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DetailGroup/Detail/PlotScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_plotScrollViewPanel;

	[AutoBind("./DetailGroup/Detail/PlotScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plotContent;

	[AutoBind("./DialogImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogImage;

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./ItemGroup/ItemDetails", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDetails;

	[AutoBind("./ItemGroup/LineItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineItem;

	[AutoBind("./BottomDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomDummy;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<DiaryUIMode> EventOnShowPanel;

	public event Action<ConfigDataWayPointChapterInfo> EventOnReceiveChapterReward;

	public event Action<ConfigDataCampDiaryScenarioGroup> EventOnReceiveScenarioGroupReward;

	public event Action<ConfigDataOperationInCamp> EventScenarioGroupOnOperationCb;

	public event Action<ItemType, int, int> EventShowItemApproach;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		if (m_curMode == DiaryUIMode.Chapter)
		{
			ResetScrollViewToTop();
			ShowChapterList();
		}
		else if (m_curMode == DiaryUIMode.Scenario)
		{
			ResetScenarioViewToTop();
			ShowScenarioList();
		}
	}

	public void ChapterOrStoryFirstOpen()
	{
		if (m_curMode == DiaryUIMode.Chapter)
		{
			ChapterCurItemOpen();
			return;
		}
		_ = m_curMode;
		_ = 2;
	}

	public void UpdateChapterDetail()
	{
		if (m_curChapter != null)
		{
			m_chapterDetailCtrl.ShowChapter(m_curChapter.ChapterConf);
		}
	}

	public void UpdateScenarioDetail()
	{
		if (m_curScenarioItem != null)
		{
			m_scenarioDetailCtrl.ShowGroup(m_curScenarioItem.ScenarioGroupConf);
		}
		UpdateScenarioList();
	}

	public void CleanCache()
	{
		m_curMode = DiaryUIMode.Chapter;
		m_curChapter = null;
		m_curScenarioItem = null;
	}

	public void SetDialogBg(bool p1)
	{
		m_dialogImage.SetActiveSafely(p1);
	}

	public void InitMode(DiaryUIMode p1)
	{
		m_curMode = p1;
		SetBtnState(m_memeryToggle, p2: false);
		SetBtnState(m_plotToggle, p2: false);
		SetBtnState(m_chapterToggle, p2: false);
		switch (p1)
		{
		case DiaryUIMode.Chapter:
			SetBtnState(m_chapterToggle, p2: true);
			m_detailGroupCtrl.SetToUIStateExtra("Chapter");
			break;
		case DiaryUIMode.Memory:
			SetBtnState(m_memeryToggle, p2: true);
			m_detailGroupCtrl.SetToUIStateExtra("Memery");
			break;
		case DiaryUIMode.Scenario:
			SetBtnState(m_plotToggle, p2: true);
			m_detailGroupCtrl.SetToUIStateExtra("Plot");
			break;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.OnClick.AddListener(OnBackCb);
		m_chapterToggle.onClick.AddListener(OnChapterCb);
		m_memeryToggle.onClick.AddListener(OnMemoryCb);
		m_plotToggle.onClick.AddListener(OnPlotCb);
		m_chapterItemPool.Setup(m_item1, m_chapterContent);
		m_item1.SetActiveSafely(p2: false);
		m_chapterDetailObj = GameObjectInstanteUtil.Instantiate(m_itemDetails);
		m_chapterDetailCtrl = GameObjectUtility.AddControllerToGameObject<CampDiaryChapterDetailUIController>(m_chapterDetailObj);
		m_chapterDetailObj.transform.SetParent(m_chapterContent.transform);
		m_chapterDetailObj.transform.localPosition = Vector3.zero;
		m_chapterDetailObj.transform.localScale = Vector3.one;
		m_chapterDetailObj.SetActiveSafely(p2: false);
		m_chapterDetailCtrl.SetLevelItemPrefab(m_lineItem);
		m_chapterDetailCtrl.EventOnReceiveChapterReward += OnReceiveChapterReward;
		m_scenarioItemPool.Setup(m_item1, m_plotContent);
		m_scenarioDetailObj = GameObjectInstanteUtil.Instantiate(m_itemDetails);
		m_scenarioDetailCtrl = GameObjectUtility.AddControllerToGameObject<CampDiaryStoryDetailUIController>(m_scenarioDetailObj);
		m_scenarioDetailObj.transform.SetParent(m_plotContent.transform);
		m_scenarioDetailObj.transform.localPosition = Vector3.zero;
		m_scenarioDetailObj.transform.localScale = Vector3.one;
		m_scenarioDetailObj.SetActiveSafely(p2: false);
		m_scenarioDetailCtrl.SetLevelItemPrefab(m_lineItem);
		m_scenarioDetailCtrl.EventOnReceiveScenarioGroupReward += OnReceiveGroupReward;
		m_scenarioDetailCtrl.EventOnOperationCb += ScenarioDetailOnOperationCb;
		m_scenarioDetailCtrl.EventShowItemApproach += CtrlOnEventShowItemApproach;
	}

	private void SetBtnState(Button p1, bool p2)
	{
		CommonUIStateController componentInChildren = p1.GetComponentInChildren<CommonUIStateController>(includeInactive: true);
		if ((bool)componentInChildren)
		{
			componentInChildren.SetToUIStateExtra(p2 ? "Selected" : "Normal");
		}
	}

	private void OnBackCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnChapterCb()
	{
		SetToggleMode(DiaryUIMode.Chapter, GameFunctionType.GameFunctionType_Diary);
	}

	private void OnMemoryCb()
	{
		SetToggleMode(DiaryUIMode.Memory, GameFunctionType.GameFunctionType_Memory);
	}

	private void OnPlotCb()
	{
		SetToggleMode(DiaryUIMode.Scenario, GameFunctionType.GameFunctionType_Story);
	}

	private void OnReceiveChapterReward(ConfigDataWayPointChapterInfo p1)
	{
		if (EventOnReceiveChapterReward != null)
		{
			EventOnReceiveChapterReward(p1);
		}
	}

	private void OnReceiveGroupReward(ConfigDataCampDiaryScenarioGroup p1)
	{
		if (EventOnReceiveScenarioGroupReward != null)
		{
			EventOnReceiveScenarioGroupReward(p1);
		}
	}

	private void ScenarioDetailOnOperationCb(ConfigDataOperationInCamp p1)
	{
		if (EventScenarioGroupOnOperationCb != null)
		{
			EventScenarioGroupOnOperationCb(p1);
		}
	}

	private void CtrlOnEventShowItemApproach(ItemType p1, int p2, int p3)
	{
		if (EventShowItemApproach != null)
		{
			EventShowItemApproach(ItemType.ItemType_Currency, p2, p3);
		}
	}

	private void SetToggleMode(DiaryUIMode p1, GameFunctionType p2)
	{
		if (UIUtility.CheckFunctionOpen(p2))
		{
			m_curChapter = null;
			m_curScenarioItem = null;
			if (EventOnShowPanel != null)
			{
				EventOnShowPanel(p1);
			}
		}
	}

	private void ShowChapterList()
	{
		m_chapterItemPool.Deactive();
		Dictionary<int, ConfigDataWayPointChapterInfo> allConfigDataWayPointChapterInfo = ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo();
		List<ConfigDataWayPointChapterInfo> list = new List<ConfigDataWayPointChapterInfo>();
		list.AddRange(allConfigDataWayPointChapterInfo.Values);
		list.Sort(SortOperationInCamp);
		foreach (ConfigDataWayPointChapterInfo item in list)
		{
			bool p = false;
			m_playerContext.GamePlayer._0024eMD(item.ID);
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(item.WorldMapID);
			if (configDataWorldMapInfo != null && WorldMapUtil.IsWorldMapByType(configDataWorldMapInfo.Type) && !item.IsHideInCampDiary)
			{
				CampDiaryChapterItemUIController campDiaryChapterItemUIController = m_chapterItemPool.Allocate(out p);
				if (p)
				{
					campDiaryChapterItemUIController.EventOnClock += OnChapterItemClick;
				}
				campDiaryChapterItemUIController.ShowView(item);
				campDiaryChapterItemUIController.SetSelect(p1: false);
			}
		}
		m_chapterDetailCtrl.SetActiveSafely(p2: false);
	}

	public static int SortOperationInCamp(ConfigDataWayPointChapterInfo p1, ConfigDataWayPointChapterInfo p2)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = obj.GamePlayer._0024eMD(p1.ID);
		bool flag2 = obj.GamePlayer._0024eMD(p2.ID);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		return p1.ID - p2.ID;
	}

	private void ChapterCurItemOpen()
	{
		foreach (CampDiaryChapterItemUIController item in m_chapterItemPool.GetList())
		{
			bool isOpen = item.IsOpen;
			bool isComplete = item.IsComplete;
			if (isOpen && !isComplete)
			{
				OnChapterItemClick(item);
				break;
			}
		}
	}

	private void OnChapterItemClick(CampDiaryChapterItemUIController p1)
	{
		List<CampDiaryChapterItemUIController> list = m_chapterItemPool.GetList();
		foreach (CampDiaryChapterItemUIController item in list)
		{
			item.SetSelect(p1: false);
		}
		if (p1 == m_curChapter)
		{
			m_curChapter = null;
			m_chapterDetailCtrl.SetActiveSafely(p2: false);
			return;
		}
		float num = 0f;
		float num2 = (p1.transform as RectTransform).rect.width * (float)list.Count + m_chapterDetailCtrl.GetComponent<LayoutElement>().preferredWidth - (m_chapterListScoll.transform as RectTransform).rect.width;
		p1.SetSelect(p1: true);
		m_curChapter = p1;
		m_chapterDetailCtrl.SetActiveSafely(p2: true);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == p1)
			{
				m_chapterDetailCtrl.transform.SetSiblingIndex(i + 1);
				num = (float)i * (p1.transform as RectTransform).rect.width;
			}
		}
		m_chapterDetailCtrl.ResetScrollViewToTop();
		m_chapterDetailCtrl.ShowChapter(p1.ChapterConf);
		Canvas.ForceUpdateCanvases();
		DOTween.To(() => m_chapterListScoll.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_chapterListScoll.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, Mathf.Clamp01((num - (float)oFfset) / num2), 0.4f);
	}

	private void ResetScrollViewToTop()
	{
		m_chapterListScoll.normalizedPosition = Vector2.zero;
	}

	private void ShowScenarioList()
	{
		m_scenarioItemPool.Deactive();
		Dictionary<int, ConfigDataCampDiaryScenarioGroup> allConfigDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup();
		List<ConfigDataCampDiaryScenarioGroup> list = new List<ConfigDataCampDiaryScenarioGroup>();
		List<ConfigDataCampDiaryScenarioGroup> list2 = new List<ConfigDataCampDiaryScenarioGroup>();
		List<ConfigDataCampDiaryScenarioGroup> list3 = new List<ConfigDataCampDiaryScenarioGroup>();
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in allConfigDataCampDiaryScenarioGroup)
		{
			if (CampDiaryUtils.IsScenarioGroupOpen(item.Value.ID))
			{
				list.Add(item.Value);
			}
			else
			{
				list2.Add(item.Value);
			}
		}
		list3.AddRange(list);
		list3.AddRange(list2);
		foreach (ConfigDataCampDiaryScenarioGroup item2 in list3)
		{
			bool p = false;
			CampDiaryStoryItemUIController campDiaryStoryItemUIController = m_scenarioItemPool.Allocate(out p);
			if (p)
			{
				campDiaryStoryItemUIController.EventOnClock += OnStoryItemClick;
			}
			campDiaryStoryItemUIController.ShowScenarioGroupView(item2);
			campDiaryStoryItemUIController.SetSelect(p1: false);
		}
		m_scenarioDetailCtrl.SetActiveSafely(p2: false);
	}

	public void UpdateScenarioList()
	{
		foreach (CampDiaryStoryItemUIController item in m_scenarioItemPool.GetList())
		{
			item.UpdateGroupItem();
		}
	}

	private void OnStoryItemClick(CampDiaryStoryItemUIController p1)
	{
		List<CampDiaryStoryItemUIController> list = m_scenarioItemPool.GetList();
		foreach (CampDiaryStoryItemUIController item in list)
		{
			item.SetSelect(p1: false);
		}
		if (p1 == m_curScenarioItem)
		{
			m_curScenarioItem = null;
			m_scenarioDetailCtrl.SetActiveSafely(p2: false);
			return;
		}
		float num = 0f;
		float num2 = (p1.transform as RectTransform).rect.width * (float)list.Count + m_chapterDetailCtrl.GetComponent<LayoutElement>().preferredWidth - (m_plotScrollViewPanel.transform as RectTransform).rect.width;
		p1.SetSelect(p1: true);
		m_curScenarioItem = p1;
		m_scenarioDetailCtrl.SetActiveSafely(p2: true);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == p1)
			{
				m_scenarioDetailCtrl.transform.SetSiblingIndex(i + 1);
				num = (float)i * (p1.transform as RectTransform).rect.width;
			}
		}
		m_scenarioDetailCtrl.ShowGroup(p1.ScenarioGroupConf);
		m_scenarioDetailCtrl.ResetScrollViewToTop();
		Canvas.ForceUpdateCanvases();
		DOTween.To(() => m_plotScrollViewPanel.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_plotScrollViewPanel.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, Mathf.Clamp01(num / num2), 0.4f);
	}

	private void ResetScenarioViewToTop()
	{
		m_plotScrollViewPanel.normalizedPosition = Vector2.zero;
	}
}
