using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampMonsterManualUIControl : UIControllerBase
{
	private GameObjectPool<CampDiaryChapterItemUIController> m_chapterItemPool = new GameObjectPool<CampDiaryChapterItemUIController>();

	private CampDiaryChapterItemUIController m_curChapter;

	[AutoBind("./Detail/DetailGroup/ChapterListScrollViewPanel/Viewport/Content/ChapterItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapterItemObj;

	[AutoBind("./Detail/DetailGroup/ChapterListScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapterContent;

	[AutoBind("./Detail/DetailGroup/ChapterListScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_chapterListScoll;

	[AutoBind("./Detail/DetailGroup/ToggleGroup/AchToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_achToggle;

	[AutoBind("./Detail/DetailGroup/ToggleGroup/MemeryToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_memoryToggle;

	[AutoBind("./Detail/DetailGroup/ToggleGroup/ChapterToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_chapterToggle;

	[AutoBind("./Detail/DetailGroup/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_toggleGroup;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DialogIamge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogImage;

	[AutoBind("./Detail/DetailGroup/ToggleGroup/AchTipBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achTipBtn;

	[AutoBind("./Detail/DetailGroup/ToggleGroup/MemeryTipBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_memoryTipBtn;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<DiaryUIMode> EventOnShowPanel;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ResetScrollViewToTop();
		ShowChapterList();
	}

	public void RefreshTipUI()
	{
		bool flag = m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Memory, out var p);
		m_memoryTipBtn.SetActiveSafely(!flag);
		flag = m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Achievement, out p);
		m_achTipBtn.SetActiveSafely(!flag);
	}

	public void CleanCache()
	{
		m_curChapter = null;
	}

	public void SetDialogBg(bool p1)
	{
		m_dialogImage.SetActiveSafely(p1);
	}

	public void InitToggle(DiaryUIMode p1)
	{
		if (p1 == DiaryUIMode.Chapter)
		{
			m_chapterToggle.isOn = true;
		}
		if (p1 == DiaryUIMode.Memory)
		{
			m_memoryToggle.isOn = true;
		}
		RefreshTipUI();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.OnClick.AddListener(OnBackCb);
		m_chapterToggle.onValueChanged.AddListener(OnChapterCb);
		m_achToggle.onValueChanged.AddListener(OnAchCb);
		m_memoryToggle.onValueChanged.AddListener(OnMemoryCb);
		m_chapterItemPool.Setup(m_chapterItemObj, m_chapterContent);
		m_chapterItemObj.SetActiveSafely(p2: false);
		m_achTipBtn.onClick.AddListener(() =>
		{
		});
		m_memoryTipBtn.onClick.AddListener(() =>
		{
			OnShowFunTip(DiaryUIMode.Memory);
		});
	}

	private void OnBackCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnChapterCb(bool p1)
	{
		if (p1)
		{
			SetToggleMode(DiaryUIMode.Chapter);
		}
	}

	private void OnMemoryCb(bool p1)
	{
		if (p1)
		{
			SetToggleMode(DiaryUIMode.Memory);
		}
	}

	private void OnAchCb(bool p1)
	{
	}

	private void SetToggleMode(DiaryUIMode p1)
	{
		if (EventOnShowPanel != null)
		{
			EventOnShowPanel(p1);
		}
	}

	private void OnShowFunTip(DiaryUIMode p1)
	{
		if (p1 == DiaryUIMode.Memory)
		{
			if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Memory, out var _))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Memory);
			}
			else
			{
				Debug.LogError("the button should Close");
			}
		}
	}

	private void ShowChapterList()
	{
		m_chapterItemPool.Deactive();
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			ConfigDataWayPointChapterInfo value = item.Value;
			bool p = false;
			if (m_playerContext.GamePlayer._0024eMD(value.ID))
			{
				CampDiaryChapterItemUIController campDiaryChapterItemUIController = m_chapterItemPool.Allocate(out p);
				if (p)
				{
					campDiaryChapterItemUIController.EventOnClock += OnChapterItemClick;
				}
				campDiaryChapterItemUIController.ShowView(value);
				campDiaryChapterItemUIController.SetSelect(p1: false);
			}
		}
	}

	private void OnChapterItemClick(CampDiaryChapterItemUIController p1)
	{
		foreach (CampDiaryChapterItemUIController item in m_chapterItemPool.GetList())
		{
			item.SetSelect(p1: false);
		}
		if (m_curChapter == null)
		{
			p1.SetSelect(p1: true);
			m_curChapter = p1;
		}
		else if (p1 == m_curChapter)
		{
			m_curChapter = null;
		}
		else
		{
			p1.SetSelect(p1: true);
			m_curChapter = p1;
		}
	}

	private void ResetScrollViewToTop()
	{
		m_chapterListScoll.normalizedPosition = Vector2.one;
	}
}
