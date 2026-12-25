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

public class MoziRoadMainUIController : UIControllerBase
{
	public Action<MoziRoadStoryLevelItemData> ItemClickCallback;

	public Action<MoziRoadStoryLevelItemData> ItemSelectCallback;

	public Action<int, MoziRoadMainUISlotController> SlotClickCallback;

	private bool m_isShowStory;

	private bool m_isCanPlayScoreAnim;

	private int m_bossInfoId;

	private int m_maxScore;

	private int m_curScore;

	private int m_scoreIncrease;

	private float m_timer;

	private float m_timerInterval = 0.05f;

	private float m_timerDuration = 0.8f;

	private MoziRoadLevelItemController m_curLevelItem;

	private MoziRoadMapUIController m_mapCtrl;

	private List<int> m_tempIntList = new List<int>();

	private List<MoziRoadStoryLevelItemData> m_levelDatas = new List<MoziRoadStoryLevelItemData>();

	private List<MoziRoadLevelItemController> m_levelItems = new List<MoziRoadLevelItemController>();

	private MoziRoadMainUISlotController[] m_slots = new MoziRoadMainUISlotController[4];

	private UIPlayingEffectInfo[] m_slotPlayInfoCacheArr = new UIPlayingEffectInfo[8];

	private List<MoziRoadBossFeatureItemUIController> m_bossFeatureObjList = new List<MoziRoadBossFeatureItemUIController>();

	private List<GameObject> m_bossFeatureDescObjList = new List<GameObject>();

	private GameObjectPool<MoziRoadRecommandHeroItemUIController> m_recommendHeroPool = new GameObjectPool<MoziRoadRecommandHeroItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./SwichState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchStateCtrl;

	[AutoBind("./GotoChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goChallengeStateCtrl;

	[AutoBind("./ChallengePanel/MiddleGroup/SlotButton1/QualityState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_coreQualityStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./MissionButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionBtn;

	[AutoBind("./MissionButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionBtnRedPoint;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./RewardButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardBtnRedPoint;

	[AutoBind("./RankButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_rankBtn;

	[AutoBind("./ChallengeLeftGroup/BestTitleText/RankButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_rankBtn2;

	[AutoBind("./RankButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rankBtnStateCtrl;

	[AutoBind("./ChallengeLeftGroup/BestTitleText/RankButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rankBtnStateCtrl2;

	[AutoBind("./StoryChapterBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgMap;

	[AutoBind("./StoryPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_storyRoot;

	[AutoBind("./StoryPanel/ChapterRollView", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./StoryPanel/ChapterRollView/ChapterItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelScrollItem;

	[AutoBind("./WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wheelStateCtrl;

	[AutoBind("./WheelGroup/ButtonGroup/StroyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeStoryBtn;

	[AutoBind("./WheelGroup/ButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeChallengeBtn;

	[AutoBind("./ChallengePanel/MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleGroupStateCtrl;

	[AutoBind("./ChallengePanel/MiddleGroup/SlotButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj1;

	[AutoBind("./ChallengePanel/MiddleGroup/SlotButton2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj2;

	[AutoBind("./ChallengePanel/MiddleGroup/SlotButton3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj3;

	[AutoBind("./ChallengePanel/MiddleGroup/SlotButton4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj4;

	[AutoBind("./ChallengeAttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_attackBtnStateCtrl;

	[AutoBind("./ChallengeAttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackBtn;

	[AutoBind("./ChallengeAttackButton/EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackEnergyValueText;

	[AutoBind("./ChallengeAttackButton/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chanllengeAttackTipsText;

	[AutoBind("./ChallengeLeftGroup/BossTitleText/BossLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossLevelText;

	[AutoBind("./ChallengeLeftGroup/SkillTitleText/SkillCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossSkillNumText;

	[AutoBind("./ChallengeLeftGroup/TopScoreTitleText/ThisTimeScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxScoreText;

	[AutoBind("./ChallengeLeftGroup/BestTitleText/BestScoreText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bestScoreText;

	[AutoBind("./PlayerCurrency/SurplusTimes", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftTimeObj;

	[AutoBind("./PlayerCurrency/SurplusTimes/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeValueText;

	[AutoBind("/ChallengeLeftGroup/TopicGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_bossInfoRoot;

	[AutoBind("/ChallengeLeftGroup/TopicGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_bossInfoNameFirstText;

	[AutoBind("/ChallengeLeftGroup/TopicGroup/Text1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_bossInfoNameText;

	[AutoBind("/ChallengeLeftGroup/TypeTitleText/SkillCountText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_bossDamageTypeText;

	[AutoBind("/ChallengeLeftGroup/CharacteristicTitleText", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_bossFeatureRoot;

	[AutoBind("/LeaderPopup", AutoBindAttribute.InitState.Inactive, true)]
	public CommonUIStateController m_bossFeatureDetailPanelStateCtrl;

	[AutoBind("/LeaderPopup/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_bossFeatureDetailCloseButton;

	[AutoBind("./YingLingGroup/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./YingLingGroup/PeiZhuangButton/TagImage", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_equipSeparatorChuanGongObj;

	[AutoBind("/YingLingGroup/Recommend/ItemGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_recommondHeroListRoot;

	[AutoBind("/YingLingGroup/Recommend/ItemGroup/ScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_recommondHeroItemObj;

	[AutoBind("/YingLingGroup/Recommend/ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_recommonedHeroDescButton;

	[AutoBind("/RecommendPopup/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_recommonedHeroDescCloseButton;

	[AutoBind("/RecommendPopup", AutoBindAttribute.InitState.Inactive, true)]
	public CommonUIStateController m_recommendHeroDescPanelStateCtrl;

	[AutoBind("/RecommendPopup/TextGroup/ScrollView/Viewport/Content/Text1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_recommendHeroTipText;

	public bool isShowStory => m_isShowStory;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private void Update()
	{
		UpdateScoreAnim();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelScrollItem.SetActiveSafely(p2: false);
		m_mapCtrl = m_bgMap.GetOrAddComponent<MoziRoadMapUIController>();
		InitSlot(m_slotObj1, 0);
		InitSlot(m_slotObj2, 1);
		InitSlot(m_slotObj3, 2);
		InitSlot(m_slotObj4, 3);
		SetButtonClickListener("m_bossFeatureDetailCloseButton", OnBossFeaturePanelCloseButtonClick);
		SetButtonClickListener("m_recommonedHeroDescButton", OnRecommendHeroDescButtonClick);
		SetButtonClickListener("m_recommonedHeroDescCloseButton", OnRecommendHeroDescButtonClick);
		if (m_bossFeatureRoot != null)
		{
			m_bossFeatureObjList.Clear();
			foreach (GameObject child in m_bossFeatureRoot.GetChildren())
			{
				MoziRoadBossFeatureItemUIController moziRoadBossFeatureItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadBossFeatureItemUIController>(child);
				moziRoadBossFeatureItemUIController.Init();
				moziRoadBossFeatureItemUIController.EventOnButtonClick += OnBossFeatureButtonClick;
				m_bossFeatureObjList.Add(moziRoadBossFeatureItemUIController);
			}
		}
		if (m_bossFeatureDetailPanelStateCtrl != null)
		{
			m_bossFeatureDescObjList.Clear();
			foreach (GameObject child2 in m_bossFeatureDetailPanelStateCtrl.gameObject.GetChildren())
			{
				if (child2.transform.name.Contains("Group"))
				{
					m_bossFeatureDescObjList.Add(child2);
				}
			}
		}
		if (m_recommondHeroItemObj != null && m_recommondHeroListRoot != null)
		{
			GameObjectUtility.AddControllerToGameObject<MoziRoadRecommandHeroItemUIController>(m_recommondHeroItemObj);
			m_recommendHeroPool.Setup(m_recommondHeroItemObj, m_recommondHeroListRoot);
			m_recommondHeroItemObj.SetActiveSafely(p2: false);
		}
		if (m_recommendHeroTipText != null)
		{
			m_recommendHeroTipText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziRecommendHeroTip));
		}
	}

	public UIProcess GetOpenProcess(bool p1, bool p2)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "ShowStory" : "ShowChallenge", p2, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_wheelStateCtrl, p1 ? "StartStroy" : "StartChallenge", p2, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	public UIProcess GetGoChallengeProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_goChallengeStateCtrl, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetSlotFocusProcess(int p1, bool p2)
	{
		int num = (p2 ? (p1 * 2) : (p1 * 2 + 1));
		if (num < 0 || num >= m_slotPlayInfoCacheArr.Length)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel);
		}
		if (m_slotPlayInfoCacheArr[num] == null)
		{
			string p3 = string.Format("{0}{1}", p2 ? "OpenSlot" : "CloseSlot", p1 + 1);
			m_slotPlayInfoCacheArr[num] = new UIPlayingEffectInfo(m_middleGroupStateCtrl, p3, p3: false, p4: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, m_slotPlayInfoCacheArr[num]);
	}

	public void SwitchView(bool p1)
	{
		m_switchStateCtrl.SetToUIStateExtra(p1 ? "Story" : "Challenge");
		m_wheelStateCtrl.SetToUIStateExtra(p1 ? "SelectStory" : "SelectChallenge");
	}

	public void PlayCantChange()
	{
		m_wheelStateCtrl.SetToUIStateExtra("CanNotChange");
	}

	public void PlayMaxScoreAnim()
	{
		m_isCanPlayScoreAnim = true;
	}

	public void Freeze()
	{
		m_mapCtrl.SetMapFreeze(p1: true);
		m_rootStateCtrl.SetToUIStateExtra("ShowStory");
		m_rootStateCtrl.Pause();
	}

	public void UnFreeze()
	{
		m_mapCtrl.SetMapFreeze(p1: false);
		UpdateMapCtrl();
	}

	public void UpdateStoryView(List<MoziRoadStoryLevelItemData> p1, int p2)
	{
		m_isShowStory = true;
		m_levelDatas.Clear();
		m_levelDatas.AddRange(p1);
		UpdateScrollList(p2);
		UpdateBtns();
		UpdateRedPoints();
	}

	public void UpdateChallengeView(int[] p1, bool p2)
	{
		m_isShowStory = false;
		m_isCanPlayScoreAnim = false;
		m_bossInfoId = 0;
		UpdateBossInfo();
		UpdateRecommendHeroList();
		UpdateChallengeInfo(p1, p2);
		UpdateSlots(p1);
		UpdateCoreQuality(p1);
		UpdateBtns();
		UpdateRedPoints();
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_MotseTheroy, MoziRoadUITask.s_moziActivityId);
		m_equipSeparatorChuanGongObj.SetActiveSafely(equipSeparatorTypeInfoByActivity != null && equipSeparatorTypeInfoByActivity.CharKongFu > 0);
	}

	public void UpdateRedPoints()
	{
		m_missionBtnRedPoint.SetActive(MoziRoadUtils.IsMissionShowRedPoint(MoziRoadUITask.s_moziContentId));
		m_rewardBtnRedPoint.SetActive(MoziRoadUtils.IsScoreRewardShowRedPoint(MoziRoadUITask.s_moziContentId));
	}

	private void InitSlot(GameObject p1, int p2)
	{
		MoziRoadMainUISlotController moziRoadMainUISlotController = GameObjectUtility.AddControllerToGameObject<MoziRoadMainUISlotController>(p1);
		moziRoadMainUISlotController.Init(p2);
		moziRoadMainUISlotController.EventOnSlotBtnClick = OnSlotBtnClick;
		m_slots[p2] = moziRoadMainUISlotController;
	}

	private void UpdateScrollList(int p1)
	{
		ClearLevelList();
		int p2 = 0;
		for (int i = 0; i < m_levelDatas.Count; i++)
		{
			MoziRoadLevelItemController item = GetItem(i);
			item.Refresh(m_levelDatas.get_Item(i), i);
			m_rollScrollView.m_listRollItems.Add(item);
			if (m_levelDatas.get_Item(i).isLevelUnlock)
			{
				p2 = i;
			}
		}
		m_rollScrollView.Initlize(p2);
	}

	private void ClearLevelList()
	{
		for (int i = 0; i < m_levelItems.Count; i++)
		{
			m_levelItems.get_Item(i).SetActiveSafely(p2: false);
		}
		m_rollScrollView.Clear();
		m_curLevelItem = null;
	}

	private MoziRoadLevelItemController GetItem(int p1)
	{
		if (m_levelItems.Count <= p1)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_levelScrollItem);
			gameObject.transform.SetParent(m_rollScrollView.transform, worldPositionStays: false);
			gameObject.transform.localScale = Vector3.one;
			gameObject.gameObject.SetActive(value: true);
			MoziRoadLevelItemController moziRoadLevelItemController = GameObjectUtility.AddControllerToGameObject<MoziRoadLevelItemController>(gameObject);
			moziRoadLevelItemController.ItemClickCallback = OnLevelItemClick;
			moziRoadLevelItemController.ItemSelectCallback = OnLevelItemSelect;
			m_levelItems.Add(moziRoadLevelItemController);
			return moziRoadLevelItemController;
		}
		MoziRoadLevelItemController moziRoadLevelItemController2 = m_levelItems.get_Item(p1);
		moziRoadLevelItemController2.gameObject.SetActive(value: true);
		return moziRoadLevelItemController2;
	}

	private void UpdateMapCtrl()
	{
		if (!(m_curLevelItem == null) && m_curLevelItem.Data != null)
		{
			m_mapCtrl.SetFocus(m_curLevelItem.Data.levelConfig.UIimage.ToString());
		}
	}

	private void UpdateBossInfo()
	{
		ConfigDataMoziContentBossFeatureInfo bossFeatureInfo = MoziRoadUtils.GetBossFeatureInfo(MoziRoadUITask.s_moziContentId);
		if (bossFeatureInfo == null)
		{
			return;
		}
		string[] array = bossFeatureInfo.FeatureName.Split('/');
		string[] array2 = bossFeatureInfo.FeatureDesc.Split('/');
		m_bossInfoNameFirstText.SetTextSafely(bossFeatureInfo.Name.Substring(0, 1));
		m_bossInfoNameText.SetTextSafely(bossFeatureInfo.Name.Substring(1));
		m_bossDamageTypeText.SetTextSafely(bossFeatureInfo.DamageType);
		if (m_bossFeatureRoot != null)
		{
			foreach (MoziRoadBossFeatureItemUIController bossFeatureObj in m_bossFeatureObjList)
			{
				bossFeatureObj.SetActiveSafely(p2: false);
			}
			int num = 0;
			string[] array3 = array;
			foreach (string p in array3)
			{
				if (!m_bossFeatureObjList.IsIndexValid(num))
				{
					break;
				}
				MoziRoadBossFeatureItemUIController moziRoadBossFeatureItemUIController = m_bossFeatureObjList.get_Item(num);
				moziRoadBossFeatureItemUIController.UpdateItem(num, p);
				moziRoadBossFeatureItemUIController.SetActiveSafely(p2: true);
				num++;
			}
		}
		if (!(m_bossFeatureDetailPanelStateCtrl != null))
		{
			return;
		}
		int num2 = 0;
		foreach (GameObject bossFeatureDescObj in m_bossFeatureDescObjList)
		{
			if (!array.IsIndexValid(num2) || !array2.IsIndexValid(num2))
			{
				bossFeatureDescObj.SetActiveSafely(p2: false);
			}
			else
			{
				Text component = bossFeatureDescObj.transform.GetChild(1).GetComponent<Text>();
				Text component2 = bossFeatureDescObj.transform.GetChild(2).GetComponent<Text>();
				component.SetTextSafely(array[num2]);
				component2.SetTextSafely(array2[num2]);
				bossFeatureDescObj.SetActiveSafely(p2: true);
			}
			num2++;
		}
		m_bossFeatureDetailPanelStateCtrl.SetToUIStateExtra("Close", p2: true);
	}

	private void UpdateRecommendHeroList()
	{
		if (m_recommondHeroListRoot == null)
		{
			return;
		}
		List<int> recommendHeroList = MoziRoadUtils.GetRecommendHeroList(MoziRoadUITask.s_moziContentId);
		m_recommendHeroPool.Deactive();
		foreach (int item in recommendHeroList)
		{
			bool p = false;
			MoziRoadRecommandHeroItemUIController moziRoadRecommandHeroItemUIController = m_recommendHeroPool.Allocate(out p);
			if (p)
			{
				moziRoadRecommandHeroItemUIController.Init();
			}
			moziRoadRecommandHeroItemUIController.UpdateItem(item);
		}
	}

	private void UpdateChallengeInfo(int[] p1, bool p2)
	{
		int num = 0;
		int num2 = playerContext.GamePlayer._0024fAe(MoziRoadUITask.s_moziContentId);
		int num3 = p1[0];
		ConfigDataMoziCoreUnit configDataMoziCoreUnit = ((num3 > 0) ? ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(num3) : null);
		if (configDataMoziCoreUnit != null)
		{
			m_tempIntList.Clear();
			for (int i = 1; i < p1.Length; i++)
			{
				if (p1[i] > 0)
				{
					m_tempIntList.Add(p1[i]);
				}
			}
			int count = m_tempIntList.Count;
			m_bossInfoId = MoziRoadSkillTree.ResolveMapid(MoziRoadUITask.s_moziContentId, num3, m_tempIntList, null);
			num = playerContext.GamePlayer._0024pAe(m_bossInfoId);
			m_bossLevelText.text = configDataMoziCoreUnit.BossLevel.ToString();
			m_bossSkillNumText.text = count.ToString();
		}
		else
		{
			num = 0;
			m_bossLevelText.text = "0";
			m_bossSkillNumText.text = "0";
		}
		m_bestScoreText.text = num2.ToString();
		SetMaxScore(num, p2);
		if (MoziRoadUtils.IsNeedTicket(MoziRoadUITask.s_moziContentId))
		{
			m_leftTimeObj.SetActiveSafely(p2: true);
			int maxTicket = MoziRoadUtils.GetMaxTicket(MoziRoadUITask.s_moziContentId);
			int num4 = Mathf.Min(MoziRoadUtils.GetUsedTicket(MoziRoadUITask.s_moziContentId), maxTicket);
			int num5 = maxTicket - num4;
			if (num5 > 0)
			{
				m_leftTimeValueText.text = $"{num5}/{maxTicket}";
			}
			else
			{
				m_leftTimeValueText.text = $"<color=#F39800FF>{num5}</color>/{maxTicket}";
			}
		}
		else
		{
			m_leftTimeObj.SetActiveSafely(p2: false);
		}
	}

	private void UpdateSlots(int[] p1)
	{
		int num = p1[0];
		ConfigDataMoziCoreUnit configDataMoziCoreUnit = ((num > 0) ? ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(num) : null);
		if (configDataMoziCoreUnit != null)
		{
			MoziRoadMainUISlotController obj = m_slots[0];
			obj.SetUIState(MoziRoadMainUISlotController.UIState.Normal);
			obj.SetIcon(configDataMoziCoreUnit.Icon);
			obj.SetRedPoint(p1: false);
			int num2 = 0;
			for (int i = 1; i < m_slots.Length; i++)
			{
				if (p1[i] > 0)
				{
					num2++;
					MoziRoadMainUISlotController obj2 = m_slots[i];
					ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(p1[i]);
					obj2.SetUIState(MoziRoadMainUISlotController.UIState.Normal);
					obj2.SetIcon((configDataMoziSkillUnit != null) ? configDataMoziSkillUnit.Icon : string.Empty);
					obj2.SetRedPoint(p1: false);
				}
			}
			for (int j = 1; j < m_slots.Length; j++)
			{
				if (p1[j] <= 0)
				{
					MoziRoadMainUISlotController moziRoadMainUISlotController = m_slots[j];
					if (num2 < configDataMoziCoreUnit.BossSkillNum)
					{
						num2++;
						moziRoadMainUISlotController.SetUIState(MoziRoadMainUISlotController.UIState.Empty);
						moziRoadMainUISlotController.SetRedPoint(p1: false);
					}
					else
					{
						moziRoadMainUISlotController.SetUIState(MoziRoadMainUISlotController.UIState.Lock);
						moziRoadMainUISlotController.SetRedPoint(p1: false);
					}
				}
			}
		}
		else
		{
			MoziRoadMainUISlotController obj3 = m_slots[0];
			obj3.SetUIState(MoziRoadMainUISlotController.UIState.Empty);
			obj3.SetRedPoint(p1: false);
			for (int k = 1; k < m_slots.Length; k++)
			{
				m_slots[k].SetUIState(MoziRoadMainUISlotController.UIState.Lock);
				m_slots[k].SetRedPoint(p1: false);
			}
		}
	}

	private void UpdateCoreQuality(int[] p1)
	{
		int num = p1[0];
		ConfigDataMoziCoreUnit configDataMoziCoreUnit = ((num > 0) ? ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(num) : null);
		string p2 = "None";
		m_chanllengeAttackTipsText.SetActiveSafely(configDataMoziCoreUnit != null && configDataMoziCoreUnit.SkillStage == 1);
		if (configDataMoziCoreUnit != null)
		{
			switch (configDataMoziCoreUnit.CoreQuality)
			{
			case 1:
				p2 = "None";
				break;
			case 2:
				p2 = "N";
				break;
			case 3:
				p2 = "R";
				break;
			case 4:
				p2 = "SR";
				break;
			case 5:
				p2 = "SSR";
				break;
			}
		}
		if (m_coreQualityStateCtrl != null)
		{
			m_coreQualityStateCtrl.SetToUIStateExtra(p2);
		}
	}

	private void UpdateBtns()
	{
		string p = ((!OperateActivityUIUtil.GetActivityInfo(MoziRoadUITask.s_moziActivityId)._0024Fke().IsResident) ? "Normal" : "None");
		if (m_rankBtnStateCtrl != null)
		{
			m_rankBtnStateCtrl.SetToUIStateExtra(p);
		}
		if (m_rankBtnStateCtrl2 != null)
		{
			m_rankBtnStateCtrl2.SetToUIStateExtra(p);
		}
		if (!m_isShowStory)
		{
			ConfigDataMoziBossInfo configDataMoziBossInfo = ((m_bossInfoId > 0) ? ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(m_bossInfoId) : null);
			if (configDataMoziBossInfo != null)
			{
				m_attackBtnStateCtrl.SetToUIStateExtra("Normal");
				m_attackEnergyValueText.text = configDataMoziBossInfo.EnergySuccess.ToString();
			}
			else
			{
				m_attackBtnStateCtrl.SetToUIStateExtra("Grey");
				m_attackEnergyValueText.text = "0";
			}
		}
	}

	private void SetMaxScore(int p1, bool p2)
	{
		if (!p2 || m_maxScore == p1)
		{
			m_curScore = (m_maxScore = p1);
			m_maxScoreText.text = m_maxScore.ToString();
			return;
		}
		m_isCanPlayScoreAnim = false;
		m_curScore = m_maxScore;
		m_maxScore = p1;
		m_timer = 0f;
		float num = Mathf.Ceil(m_timerDuration / m_timerInterval);
		m_scoreIncrease = Mathf.CeilToInt((float)Mathf.Abs(m_maxScore - m_curScore) / num);
		m_scoreIncrease = ((m_maxScore > m_curScore) ? m_scoreIncrease : (-m_scoreIncrease));
	}

	private void UpdateScoreAnim()
	{
		if (!m_isCanPlayScoreAnim || m_curScore == m_maxScore)
		{
			return;
		}
		m_timer += Time.deltaTime;
		if (m_timer >= m_timerInterval)
		{
			m_timer -= m_timerInterval;
			if (Mathf.Abs(m_curScore - m_maxScore) <= Mathf.Abs(m_scoreIncrease))
			{
				m_curScore = m_maxScore;
			}
			else
			{
				m_curScore += m_scoreIncrease;
			}
			m_maxScoreText.text = m_curScore.ToString();
		}
	}

	private void OnLevelItemClick(MoziRoadLevelItemController p1)
	{
		if (m_curLevelItem == p1)
		{
			if (ItemClickCallback != null)
			{
				ItemClickCallback(p1.Data);
			}
		}
		else
		{
			m_rollScrollView.SetTargetItemIndex(p1);
			m_curLevelItem = p1;
			UpdateMapCtrl();
		}
	}

	private void OnLevelItemSelect(MoziRoadLevelItemController p1)
	{
		bool flag = m_curLevelItem != p1;
		m_curLevelItem = p1;
		if (flag)
		{
			UpdateMapCtrl();
			if (ItemSelectCallback != null)
			{
				ItemSelectCallback(p1.Data);
			}
		}
	}

	private void OnSlotBtnClick(int p1, MoziRoadMainUISlotController p2)
	{
		if (SlotClickCallback != null)
		{
			SlotClickCallback(p1, p2);
		}
	}

	private void OnBossFeatureButtonClick(int p1)
	{
		if (MoziRoadUtils.GetBossFeatureInfo(MoziRoadUITask.s_moziContentId) != null && !(m_bossFeatureDetailPanelStateCtrl == null))
		{
			m_bossFeatureDetailPanelStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void OnBossFeaturePanelCloseButtonClick(UIControllerBase p1)
	{
		if (!(m_bossFeatureDetailPanelStateCtrl == null))
		{
			m_bossFeatureDetailPanelStateCtrl.SetToUIStateExtra("Close");
		}
	}

	private void OnRecommendHeroDescButtonClick(UIControllerBase p1)
	{
		if (!(m_recommendHeroDescPanelStateCtrl == null))
		{
			if (m_recommendHeroDescPanelStateCtrl.gameObject.activeSelf)
			{
				m_recommendHeroDescPanelStateCtrl.SetToUIStateExtra("Close");
			}
			else
			{
				m_recommendHeroDescPanelStateCtrl.SetToUIStateExtra("Show");
			}
		}
	}

	[ContextMenu("删除保存技能")]
	private void ClearLocalSavedSlotID()
	{
		PlayerPrefs.DeleteKey(string.Format(MoziRoadUtils.s_playerPrefsMoziRoadSlotIDArr, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId));
	}

	[ContextMenu("删除通关")]
	private void ClearLocalSavedPassLevel()
	{
		PlayerPrefs.DeleteKey(string.Format(MoziRoadUtils.s_playerPrefsMoziRoadPassLevel, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId));
	}

	[ContextMenu("删除每日任务")]
	private void ClearLocalSavedDailyMission()
	{
		PlayerPrefs.DeleteKey(string.Format(MoziRoadUtils.s_playerPrefsMoziRoadDailyMissionCheck, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId));
	}

	[ContextMenu("删除首次打开")]
	private void ClearFirstOpen()
	{
		PlayerPrefs.SetInt(string.Format(MoziRoadUtils.s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId), -1);
	}

	[ContextMenu("删除每日墨子道")]
	private void ClearDailyMoziRoad()
	{
		PlayerPrefs.DeleteKey(string.Format(MoziRoadUtils.s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId, MoziRoadUITask.s_moziContentId));
	}
}
