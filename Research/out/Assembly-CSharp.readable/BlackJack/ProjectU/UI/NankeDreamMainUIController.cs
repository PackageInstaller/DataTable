using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NankeDreamMainUIController : UIControllerBase
{
	private RiftChapterDifficult m_difficult;

	private ConfigDataRiftReviewInfo m_confRiftInfo;

	public NankeDreamLevelUIController m_levelUIController;

	public RiftReviewMercenaryUIController m_mercenaryCtrl;

	private GameObjectPool<NankeDreamLimitedHeroItemController> m_limitedHeroCtrlPool = new GameObjectPool<NankeDreamLimitedHeroItemController>();

	private List<NankeDreamSectionItemUIController> m_sectionItemCtrlList = new List<NankeDreamSectionItemUIController>();

	private List<CommonUIStateController> m_achievementPontUIStateControllerList = new List<CommonUIStateController>();

	private ConfigDataRiftReviewAchievementDialogue m_achievementDialogueConfig;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./ZongPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateController;

	[AutoBind("./StageInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stageInfoPanel;

	[AutoBind("./YongBingPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_yongBingUIStateController;

	[AutoBind("./ZongPanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./ZongPanel/HeroGroup/ItemGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_limitedHeroButton;

	[AutoBind("./ZongPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_difficultySelectionButton;

	[AutoBind("./ZongPanel/DifficultySelection/TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelStageText;

	[AutoBind("./ZongPanel/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_missionButton;

	[AutoBind("./ZongPanel/LoadoutButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_loadOutButton;

	[AutoBind("./ZongPanel/BottomTextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./ZongPanel/HeroGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./ZongPanel/HeroGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ZongPanel/HeroGroup/ClickImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_limitedHeroClickImage;

	[AutoBind("./ZongPanel/LoadoutButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_loadTagImage;

	[AutoBind("./ZongPanel/YongBingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yongBingButton;

	[AutoBind("./ZongPanel/PVButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_playPVButton;

	[AutoBind("./ZongPanel/CharacterGroup/DialogPop", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dialogBubbleButton;

	[AutoBind("./ZongPanel/CharacterGroup/DialogPop", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dialogBubbleButtonUIStateController;

	[AutoBind("./ZongPanel/ProcessGroup/Point1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementPointUIStateController1;

	[AutoBind("./ZongPanel/ProcessGroup/Point2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementPointUIStateController2;

	[AutoBind("./ZongPanel/ProcessGroup/Point3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementPointUIStateController3;

	[AutoBind("./ZongPanel/ProcessGroup/Point4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementPointUIStateController4;

	[AutoBind("./ZongPanel/ProcessGroup/Point5", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementPointUIStateController5;

	[AutoBind("./ZongPanel/ProcessGroup/Point6", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementPointUIStateController6;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup1_L", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup1_L;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup2_L", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup2_L;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup3_L", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup3_L;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup1_R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup1_R;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup2_R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup2_R;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup3_R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup3_R;

	public event Action EventOnLimitedHeroBtnClick;

	public event Action<int> EventOnStartDialogue;

	public event Action<int, int> EventOnStartBattleScene;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_dialogBubbleButton", OnDialogBubbleButtonClick);
		Initialize();
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateAchievementUnlockUIProcess()
	{
		int num = NankeDreamUtils.GetAchievementCompletedCount() - 1;
		if (num < 0)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_achievementPontUIStateControllerList.get_Item(num), "Activate");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftReviewInfo p1, RiftChapterDifficult p2)
	{
		m_confRiftInfo = p1;
		m_difficult = p2;
		m_difficultyStateController.SetToUIStateExtra((m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard) ? "Hard" : "Challenge");
		UpdateSectionInfo();
		UpdateAchievePoints();
		UpdateLimitedHero();
		UpdateDifficultySelectionButton();
		UpdateActivityTime();
		UpdateDialogBubble();
		UpdateLoadImage();
		NankeDreamUtils.UpdateRedPoint();
	}

	public void TickSection()
	{
		foreach (NankeDreamSectionItemUIController sectionItemCtrl in m_sectionItemCtrlList)
		{
			sectionItemCtrl.TickSections();
		}
	}

	private void UpdateLoadImage()
	{
		m_loadTagImage.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_NanKeYiMeng));
	}

	private void Initialize()
	{
		InitLimitedHeroItemPool();
		InitLevelItemList();
		InitAchievementPoints();
	}

	private void InitLimitedHeroItemPool()
	{
		m_limitedHeroCtrlPool.Setup(m_limitedHeroButton.gameObject, m_itemGroup);
		m_limitedHeroButton.SetActiveSafely(p2: false);
		m_limitedHeroClickImage.SetActiveSafely(p2: false);
		m_mercenaryCtrl = GameObjectUtility.AddControllerToGameObject<RiftReviewMercenaryUIController>(m_yongBingUIStateController.gameObject);
		m_mercenaryCtrl.SetActiveSafely(p2: false);
	}

	private void InitLevelItemList()
	{
		Button[] array = new Button[6] { m_itemGroup1_L, m_itemGroup2_L, m_itemGroup3_L, m_itemGroup1_R, m_itemGroup2_R, m_itemGroup3_R };
		for (int i = 0; i < array.Length; i++)
		{
			NankeDreamSectionItemUIController nankeDreamSectionItemUIController = GameObjectUtility.AddControllerToGameObject<NankeDreamSectionItemUIController>(array[i].gameObject);
			nankeDreamSectionItemUIController.EventOnSectionItemClick += OnSectionItemButtonClick;
			m_sectionItemCtrlList.Add(nankeDreamSectionItemUIController);
		}
		m_levelUIController = GameObjectUtility.AddControllerToGameObject<NankeDreamLevelUIController>(m_stageInfoPanel.gameObject);
		m_levelUIController.SetActiveSafely(p2: false);
	}

	private void InitAchievementPoints()
	{
		CommonUIStateController[] collection = new CommonUIStateController[6] { m_achievementPointUIStateController1, m_achievementPointUIStateController2, m_achievementPointUIStateController3, m_achievementPointUIStateController4, m_achievementPointUIStateController5, m_achievementPointUIStateController6 };
		m_achievementPontUIStateControllerList.AddRange(collection);
		foreach (CommonUIStateController achievementPontUIStateController in m_achievementPontUIStateControllerList)
		{
			achievementPontUIStateController.SetActiveSafely(p2: false);
		}
	}

	private void UpdateSectionInfo()
	{
		List<int> list = ((m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard) ? m_confRiftInfo.HardSectionIds : m_confRiftInfo.RealSectionIds);
		if (list.Count != 0)
		{
			for (int i = 0; i < m_sectionItemCtrlList.Count; i++)
			{
				NankeDreamSectionItemUIController nankeDreamSectionItemUIController = m_sectionItemCtrlList.get_Item(i);
				ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(list.get_Item(i));
				nankeDreamSectionItemUIController.UpdateView(configDataRiftReviewSectionInfo, m_difficult);
			}
		}
	}

	private void UpdateLimitedHero()
	{
		m_limitedHeroCtrlPool.Deactive();
		bool p;
		foreach (int limitHeroId in m_confRiftInfo.LimitHeroIds)
		{
			NankeDreamLimitedHeroItemController nankeDreamLimitedHeroItemController = m_limitedHeroCtrlPool.Allocate(out p);
			nankeDreamLimitedHeroItemController.ShowInfo(limitHeroId);
			if (p)
			{
				nankeDreamLimitedHeroItemController.EventOnLimitedHeroBtnClick += OnLimitedHeroBtnClick;
			}
		}
		NankeDreamLimitedHeroItemController nankeDreamLimitedHeroItemController2 = m_limitedHeroCtrlPool.Allocate(out p);
		nankeDreamLimitedHeroItemController2.ShowInfo(0);
		if (p)
		{
			nankeDreamLimitedHeroItemController2.EventOnLimitedHeroBtnClick += OnLimitedHeroBtnClick;
		}
	}

	private void UpdateDifficultySelectionButton()
	{
		CommonUIStateController component = m_difficultySelectionButton.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			switch (m_difficult)
			{
			case RiftChapterDifficult.RiftChapterDifficult_Normal:
				component.SetToUIStateExtra("Normal");
				break;
			case RiftChapterDifficult.RiftChapterDifficult_Hard:
				component.SetToUIStateExtra("Hard");
				break;
			case RiftChapterDifficult.RiftChapterDifficult_Difficult:
				component.SetToUIStateExtra("Challenge");
				break;
			}
		}
		ConfigDataRiftReviewDifficultyInfo difficultConf = RiftReviewUtils.GetDifficultConf(m_difficult);
		m_levelStageText.text = difficultConf.RecommendLevel.ToString();
	}

	private void UpdateDialogBubble()
	{
		m_dialogBubbleButtonUIStateController.SetActiveSafely(p2: false);
		foreach (ConfigDataRiftReviewAchievementDialogue nankeDreamAchievementDialogueInfo in NankeDreamUtils.GetNankeDreamAchievementDialogueInfos())
		{
			int iD = nankeDreamAchievementDialogueInfo.ID;
			if (GameStaticVar.gamePlayer._0024Tde(iD, out var p) && p == 0)
			{
				m_achievementDialogueConfig = nankeDreamAchievementDialogueInfo;
				m_dialogBubbleButtonUIStateController.SetToUIStateExtra("Show");
				break;
			}
		}
	}

	private void UpdateActivityTime()
	{
		m_activityTimeText.text = NankeDreamUtils.GetActivityDatetime();
	}

	private void UpdateAchievePoints()
	{
		for (int i = 0; i < NankeDreamUtils.s_achievementCompleteCount; i++)
		{
			m_achievementPontUIStateControllerList.get_Item(i).SetToUIStateExtra("Normal", p2: true);
		}
	}

	private void OnLimitedHeroBtnClick()
	{
		if (EventOnLimitedHeroBtnClick != null)
		{
			EventOnLimitedHeroBtnClick();
		}
	}

	private void OnSectionItemButtonClick(bool p1, string p2, ConfigDataRiftReviewSectionInfo p3)
	{
		if (p1)
		{
			m_levelUIController.UpdateView(p3, m_difficult);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p2);
		}
	}

	private void OnDialogBubbleButtonClick(UIControllerBase p1)
	{
		m_dialogBubbleButtonUIStateController.SetToUIStateExtra("Close");
		if (m_achievementDialogueConfig.StartDialogId > 0)
		{
			if (EventOnStartDialogue != null)
			{
				EventOnStartDialogue(m_achievementDialogueConfig.ID);
			}
		}
		else if (m_achievementDialogueConfig.BattleSceneId > 0 && EventOnStartBattleScene != null)
		{
			EventOnStartBattleScene(m_achievementDialogueConfig.ID, m_achievementDialogueConfig.BattleSceneId);
		}
	}
}
