using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBanPickUIController : UIControllerBase
{
	public class PeakArenaHeroDataComparer : IEqualityComparer<PeakArenaHeroData>
	{
		public bool Equals(PeakArenaHeroData p1, PeakArenaHeroData p2)
		{
			return p1.heroId == p2.heroId;
		}

		public int GetHashCode(PeakArenaHeroData p1)
		{
			return p1.heroId.GetHashCode();
		}
	}

	public Action<PeakArenaPlayerType, BanpickType, List<int>> ActionOnPrePick;

	private CommonUIStateController[] m_opNoticeCharacterStateCtrlArr = new CommonUIStateController[2];

	private readonly List<int> m_tempBlueBanList = new List<int>();

	private readonly List<int> m_tempBluePickList = new List<int>();

	private readonly List<int> m_tempRedBanList = new List<int>();

	private readonly List<int> m_tempRedPickList = new List<int>();

	private UTuple<bool, CareerType> m_careerFilter = new UTuple<bool, CareerType>(p1: false, CareerType.CareerType_Assassin);

	private UTuple<bool, ActorSign> m_propertyFilter = new UTuple<bool, ActorSign>(p1: false, ActorSign.ActorSign_Unknow);

	private HashSet<ActorSign> m_mergedActorSigns = new HashSet<ActorSign>();

	private HashSet<CareerType> m_mergedJobs = new HashSet<CareerType>();

	private List<PeakArenaHeroUIData> m_mergedHeroUIList = new List<PeakArenaHeroUIData>();

	private List<PeakArenaHeroUIData> m_tempOriginMergedHeroUIList = new List<PeakArenaHeroUIData>();

	private Dictionary<int, IStaticActor> m_actorCache = new Dictionary<int, IStaticActor>();

	private PeakArenaPlusBpMapBannerUIController m_mapBannerCtrl;

	private PeakArenaPlusBpProgressUIController m_opStepProgressCtrl;

	private PeakArenaPlusBpBannedGroupUIController m_leftBannedHeroGroupCtrl;

	private PeakArenaPlusBpBannedGroupUIController m_rightBannedHeroGroupCtrl;

	private PeakArenaPlusBpPickedGroupUIController m_leftPickedHeroGroupCtrl;

	private PeakArenaPlusBpPickedGroupUIController m_rightPickedHeroGroupCtrl;

	private PeakArenaPlusBPHeroPoolUIController m_centerHeroPoolCtrl;

	private PeakArenaPlusBPConfirmTimeUIController m_confirmTimeCtrl;

	private PeakArenaPlusBpBannedBannerUIController m_bannedBannerCtrl;

	private PeakArenaPlusBpJobFilterUIController m_jobFilterCtrl;

	private PeakArenaPlusBpPropertyFilterUIController m_propertyFilterCtrl;

	private PeakArenaPlusBpAssistUIController m_assistCtrl;

	private PeakArenaPlusBpAssistDescUIController m_assistDescCtrl;

	private PeakArenaPlusBpHeroFormationInfoUIController m_heroFormationInfoUICtrl;

	private readonly string arrowLeftState = "LeftChooseCharacter";

	private readonly string arrowRightState = "RightChooseCharacter";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/TopGroup/ProcessBar", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stepRoot;

	[AutoBind("./MapRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./Root/TopGroup/CharacterChoosePannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_operateNoticeStateCtrl;

	[AutoBind("./Root/TopGroup/CharacterChoosePannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noticeTxt;

	[AutoBind("./Root/TopGroup/CharacterChoosePannel/CharacterGroup/Character1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noticeCharacterStateCtrl1;

	[AutoBind("./Root/TopGroup/CharacterChoosePannel/CharacterGroup/Character2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noticeCharacterStateCtrl2;

	[AutoBind("./Root/TopGroup/HeroLeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerBannedHeroRoot;

	[AutoBind("./Root/TopGroup/HeroRightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerBannedHeroRoot;

	[AutoBind("./Root/TopGroup/BG/CenterFrame/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_topCenterMapButton;

	[AutoBind("./Root/TopGroup/BG/CenterFrame/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topCenterMapImg;

	[AutoBind("./Root/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerPoolRoot;

	[AutoBind("./Root/CenterGroup/OccupationList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jobFilterRoot;

	[AutoBind("./Root/CenterGroup/PropertyList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_proertyFilterRoot;

	[AutoBind("./Root/FirstHandPanel/LeftHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickedHeroRoot;

	[AutoBind("./Root/FirstHandPanel/LightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerColorStateCtrl;

	[AutoBind("./Root/FirstHandPanel/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftPlayerHeaderBtn;

	[AutoBind("./Root/FirstHandPanel/TopGroup/NameGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerLevelTxt;

	[AutoBind("./Root/FirstHandPanel/TopGroup/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerNameTxt;

	[AutoBind("./Root/FirstHandPanel/TopGroup/Mask/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerHeadImg;

	[AutoBind("./Root/FirstHandPanel/TopGroup/BG/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerHandState;

	[AutoBind("./Root/ShieldEmotionGroup/Left/LeftShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftPlayerEmotionShieldOrCancelBtn;

	[AutoBind("./Root/ShieldEmotionGroup/Left/LeftShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerEmotionShieldOrCancelState;

	[AutoBind("./Root/ShieldEmotionGroup/Left/EmotionGroup/EmotionIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerEmotionImg;

	[AutoBind("./Root/ShieldEmotionGroup/Left/LeftShieldOrCancelButton/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftShieldCancelState;

	[AutoBind("./Root/ShieldEmotionGroup/Left/LeftOperationButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerShieldStateCtrl;

	[AutoBind("./Root/ShieldEmotionGroup/Left/EmotionGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_leftPlayerEmotionStateCtrl;

	[AutoBind("./Root/SecondHandPanel/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightPlayerHeaderBtn;

	[AutoBind("./Root/SecondHandPanel/LightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerColorStateCtrl;

	[AutoBind("./Root/SecondHandPanel/RightHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickedHeroRoot;

	[AutoBind("./Root/SecondHandPanel/TopGroup/NameGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerLevelTxt;

	[AutoBind("./Root/SecondHandPanel/TopGroup/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerNameTxt;

	[AutoBind("./Root/SecondHandPanel/TopGroup/Mask/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerHeadImg;

	[AutoBind("./Root/SecondHandPanel/TopGroup/BG/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerHandState;

	[AutoBind("./Root/ShieldEmotionGroup/Right/RightShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightPlayerEmotionShieldOrCancelBtn;

	[AutoBind("./Root/ShieldEmotionGroup/Right/RightShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerEmotionShieldOrCancelState;

	[AutoBind("./Root/ShieldEmotionGroup/Right/EmotionGroup/EmotionIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerEmotionImg;

	[AutoBind("./Root/ShieldEmotionGroup/Right/RightShieldOrCancelButton/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightShieldCancelState;

	[AutoBind("./Root/ShieldEmotionGroup/Right/RightOperationButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerShieldStateCtrl;

	[AutoBind("./Root/ShieldEmotionGroup/Right/EmotionGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_rightPlayerEmotionStateCtrl;

	[AutoBind("./BanCharacterPannel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bannedBannerRoot;

	[AutoBind("./Root/CenterGroup/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistRoot;

	[AutoBind("./DescriptionPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_assistDescPanelRoot;

	[AutoBind("./CharacterPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroDescPanelRoot;

	[AutoBind("./Root/ConfirmGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomConfirmTimeRoot;

	[AutoBind("./Root/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chatBtn;

	[AutoBind("./Root/QuitButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exitBtn;

	[AutoBind("./Root/SkipBattlePanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackSkipBtn;

	[AutoBind("./Root/BattleRePlayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_playbackGroupStateCtrl;

	[AutoBind("./Root/BattleRePlayGroup/PreStepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackPrevBtn;

	[AutoBind("./Root/BattleRePlayGroup/NextStepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackNextBtn;

	[AutoBind("./Root/BattleRePlayGroup/PauseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackPauseBtn;

	[AutoBind("./PausePannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middlePauseTipStateCtrl;

	[AutoBind("./PausePannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_middlePauseTipText;

	private bool m_reinforceHasRefresh;

	private BanPickReinforceItemUICtrl[] m_leftReinforceCtrls;

	private BanPickReinforceItemUICtrl[] m_rightReinforceCtrls;

	[AutoBind("./Root/FirstHandPanel/YuanxiPanel/OnBoardHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_leftReinforceGroup;

	[AutoBind("./Root/SecondHandPanel/YuanxiPanel/OnBoardHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_rightReinforceGroup;

	private bool AmIFirstHand => Singleton<PeakArenaManager>.Instance.currentProcess.firstHandPlayer == MyPlayer.playerType;

	private bool LeftIsMy => true;

	private PeakArenaPlayerData MyPlayer
	{
		get
		{
			if (!IamBlue)
			{
				return Singleton<PeakArenaManager>.Instance.currentProcess.m_redPlayer;
			}
			return Singleton<PeakArenaManager>.Instance.currentProcess.m_bluePlayer;
		}
	}

	private PeakArenaPlayerData AnotherPlayer
	{
		get
		{
			if (!IamBlue)
			{
				return Singleton<PeakArenaManager>.Instance.currentProcess.m_bluePlayer;
			}
			return Singleton<PeakArenaManager>.Instance.currentProcess.m_redPlayer;
		}
	}

	private bool LeftIsBlue
	{
		get
		{
			if (!LeftIsMy)
			{
				return !IamBlue;
			}
			return IamBlue;
		}
	}

	private bool IamBlue => Singleton<PeakArenaManager>.Instance.currentProcess.m_bluePlayer.playerId == myUserId;

	private PeakArenaPlayerData LeftPlayer
	{
		get
		{
			if (!LeftIsMy)
			{
				return AnotherPlayer;
			}
			return MyPlayer;
		}
	}

	private PeakArenaPlayerData RightPlayer
	{
		get
		{
			if (!LeftIsMy)
			{
				return MyPlayer;
			}
			return AnotherPlayer;
		}
	}

	private string myUserId => GameStaticVar.gamePlayer._0024qkD();

	public event Action<bool, List<int>> EventOnBlueBan;

	public event Action<bool, List<int>> EventOnBluePick;

	public event Action<bool, List<int>> EventOnRedBan;

	public event Action<bool, List<int>> EventOnRedPick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_opNoticeCharacterStateCtrlArr[0] = m_noticeCharacterStateCtrl1;
		m_opNoticeCharacterStateCtrlArr[1] = m_noticeCharacterStateCtrl2;
		m_mapBannerCtrl = m_mapRoot.AddPrefabController<PeakArenaPlusBpMapBannerUIController>();
		m_opStepProgressCtrl = m_stepRoot.AddPrefabController<PeakArenaPlusBpProgressUIController>();
		m_leftBannedHeroGroupCtrl = m_leftPlayerBannedHeroRoot.AddPrefabController<PeakArenaPlusBpBannedGroupUIController>();
		m_leftPickedHeroGroupCtrl = m_leftPlayerPickedHeroRoot.AddPrefabController<PeakArenaPlusBpPickedGroupUIController>();
		m_rightBannedHeroGroupCtrl = m_rightPlayerBannedHeroRoot.AddPrefabController<PeakArenaPlusBpBannedGroupUIController>();
		m_rightPickedHeroGroupCtrl = m_rightPlayerPickedHeroRoot.AddPrefabController<PeakArenaPlusBpPickedGroupUIController>();
		m_centerHeroPoolCtrl = m_centerPoolRoot.AddPrefabController<PeakArenaPlusBPHeroPoolUIController>();
		m_jobFilterCtrl = m_jobFilterRoot.AddPrefabController<PeakArenaPlusBpJobFilterUIController>();
		m_jobFilterCtrl.ActionOnJobFilter = OnJobFilterBtnClick;
		m_propertyFilterCtrl = m_proertyFilterRoot.AddPrefabController<PeakArenaPlusBpPropertyFilterUIController>();
		m_propertyFilterCtrl.ActionOnActorSignFilter = OnPropertyFilterBtnClick;
		m_centerHeroPoolCtrl.ActionOnHeroClick = OnHeroPoolHeroClick;
		m_centerHeroPoolCtrl.ActionOnHeroLongClick = OnHeroPoolHeroLongClick;
		m_confirmTimeCtrl = m_bottomConfirmTimeRoot.AddPrefabController<PeakArenaPlusBPConfirmTimeUIController>();
		m_confirmTimeCtrl.ActionOnOkBtnClick = OnOkBtnClick;
		m_bannedBannerCtrl = m_bannedBannerRoot.AddPrefabController<PeakArenaPlusBpBannedBannerUIController>();
		m_assistCtrl = m_assistRoot.AddPrefabController<PeakArenaPlusBpAssistUIController>();
		m_assistDescCtrl = m_assistDescPanelRoot.AddPrefabController<PeakArenaPlusBpAssistDescUIController>();
		m_heroFormationInfoUICtrl = m_heroDescPanelRoot.AddPrefabController<PeakArenaPlusBpHeroFormationInfoUIController>();
		m_leftPlayerHeaderBtn.AddClickListener(OnLeftPlayerHeaderBtnClick);
		m_rightPlayerHeaderBtn.AddClickListener(OnRightPlayerHeaderBtnClick);
		m_leftPlayerEmotionShieldOrCancelBtn.AddClickListener(OnLeftShieldCancelBtnClick);
		m_rightPlayerEmotionShieldOrCancelBtn.AddClickListener(OnRightShieldCancelBtnClick);
		m_topCenterMapButton.AddClickListener(OnTopCenterMapClick);
		m_chatBtn.AddClickListener(OnChatBtnClick);
		InitReinforceUI();
	}

	public void InitUI()
	{
		m_mergedHeroUIList.Clear();
		Dictionary<int, PeakArenaHeroData> leftHeroIdDict = new Dictionary<int, PeakArenaHeroData>();
		LeftPlayer.presentHeros.ForEach((PeakArenaHeroData p1) =>
		{
			leftHeroIdDict.Add(p1.heroId, p1);
			if (p1.charInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_PVPPlusBox)
			{
				p1.MyOrEnemy = -1;
			}
		});
		List<PeakArenaHeroData> mergedHeroes = new List<PeakArenaHeroData>(LeftPlayer.presentHeros);
		RightPlayer.presentHeros.ForEach((PeakArenaHeroData p1) =>
		{
			if (!leftHeroIdDict.ContainsKey(p1.heroId))
			{
				p1.MyOrEnemy = 2;
				mergedHeroes.Add(p1);
			}
			else if (p1.charInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_PVPPlusBox)
			{
				leftHeroIdDict.get_Item(p1.heroId).MyOrEnemy++;
			}
		});
		foreach (PeakArenaHeroData item in mergedHeroes)
		{
			m_mergedHeroUIList.Add(new PeakArenaHeroUIData
			{
				heroData = item
			});
		}
		m_leftPlayerColorStateCtrl.SetToUIStateExtra(LeftIsBlue ? "Blue" : "Red");
		m_rightPlayerColorStateCtrl.SetToUIStateExtra((!LeftIsBlue) ? "Blue" : "Red");
		m_leftPlayerHandState.SetToUIStateExtra(AmIFirstHand ? "FirstHand" : "SecondHand");
		m_rightPlayerHandState.SetToUIStateExtra((!AmIFirstHand) ? "FirstHand" : "SecondHand");
		m_mergedHeroUIList = m_mergedHeroUIList.OrderBy((PeakArenaHeroUIData p1) => p1, new ListExtensions.ComparisonComparer<PeakArenaHeroUIData>(HeroUIDataSorter)).ToList();
		m_tempOriginMergedHeroUIList.Clear();
		m_tempOriginMergedHeroUIList.AddRange(m_mergedHeroUIList);
		m_mergedJobs = new HashSet<CareerType>(m_mergedHeroUIList.Select((PeakArenaHeroUIData p1) => p1.heroData.CharacterInfoConf.Career));
		m_mergedActorSigns = new HashSet<ActorSign>(m_mergedHeroUIList.Select((PeakArenaHeroUIData p1) => p1.heroData.CharacterInfoConf.ActorSign));
		m_assistCtrl.InitAssistInfo(LeftPlayer, RightPlayer, m_assistDescCtrl);
		m_jobFilterCtrl.UpdateFilters(p1: false, CareerType.CareerType_Swordsman, m_mergedJobs);
		m_propertyFilterCtrl.UpdateFilters(p1: false, ActorSign.ActorSign_None, m_mergedActorSigns);
	}

	public void RefreshUI(Action p1 = null)
	{
		RefreshAll();
		if (p1 != null)
		{
			p1();
		}
		m_mainState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	public void CloseUI(Action p1 = null)
	{
		p1?.Invoke();
	}

	public void RefreshAll()
	{
		RefreshMap();
		RefreshTwoPlayers();
		RefreshChatBtn();
		RefreshStage();
		RefreshReinforceInfo();
	}

	public void RefreshStage()
	{
		m_tempBlueBanList.Clear();
		m_tempBluePickList.Clear();
		m_tempRedBanList.Clear();
		m_tempRedPickList.Clear();
		m_opStepProgressCtrl.UpdateStepActiveStates();
		RefreshStageTip();
		RefreshOperateNotice();
		RefreshBannedHeroes();
		RefreshPickedHeroes();
		RefreshAllHeroUIData(p1: true);
		RefreshAssistInfo();
		RefreshBottom();
	}

	public void RefreshBannedHeroes(List<int> p1 = null, List<int> p2 = null)
	{
		m_leftBannedHeroGroupCtrl.UpdateBannedHeroUI(LeftPlayer.banOpponent);
		m_rightBannedHeroGroupCtrl.UpdateBannedHeroUI(RightPlayer.banOpponent);
		PeakArenaPlayerType p3 = ((p1 == null) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		List<int> list = p1 ?? p2;
		if (list != null && list.Count > 0)
		{
			m_bannedBannerCtrl.ShowBanner(p3, list);
		}
	}

	public void RefreshPickedHeroes(List<int> p1 = null, List<int> p2 = null)
	{
		if (p1 != null)
		{
			m_tempBluePickList.Clear();
			m_tempBluePickList.AddRange(p1);
		}
		if (p2 != null)
		{
			m_tempRedPickList.Clear();
			m_tempRedPickList.AddRange(p2);
		}
		PeakArenaProcessBase processCtrl = Singleton<PeakArenaManager>.Instance.currentProcess;
		List<PeakArenaHeroData> list = m_tempBluePickList.Select((int num) => processCtrl.m_bluePlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == num)).ToList();
		List<PeakArenaHeroData> list2 = m_tempRedPickList.Select((int num) => processCtrl.m_redPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == num)).ToList();
		bool flag = (LeftIsBlue ? (processCtrl.currentStage == PeakArenaStage.BluePlayerChooseHero) : (processCtrl.currentStage == PeakArenaStage.RedPlayerChooseHero));
		List<PeakArenaHeroData> p3 = LeftPlayer.chooseHeros.Select((int num) => LeftPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == num)).ToList();
		List<PeakArenaHeroData> list3 = (LeftIsBlue ? list : list2);
		while (flag && list3.Count < processCtrl.currentStepPickNum)
		{
			list3.Add(null);
		}
		m_leftPickedHeroGroupCtrl.UpdatePickedHeroes(p3, list3, flag);
		bool flag2 = (LeftIsBlue ? (processCtrl.currentStage == PeakArenaStage.RedPlayerChooseHero) : (processCtrl.currentStage == PeakArenaStage.BluePlayerChooseHero));
		List<PeakArenaHeroData> p4 = RightPlayer.chooseHeros.Select((int num) => RightPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == num)).ToList();
		List<PeakArenaHeroData> list4 = (LeftIsBlue ? list2 : list);
		while (flag2 && list4.Count < processCtrl.currentStepPickNum)
		{
			list4.Add(null);
		}
		m_rightPickedHeroGroupCtrl.UpdatePickedHeroes(p4, list4, flag2);
	}

	private void RefreshAllHeroUIData(bool p1 = false, PeakArenaHeroUIData p2 = null)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		bool flag = (IamBlue ? (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero) : (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero));
		bool flag2 = (IamBlue ? (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero) : (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero));
		foreach (PeakArenaHeroUIData mergedHeroUI in m_mergedHeroUIList)
		{
			if (mergedHeroUI.heroData != null && (p2 == null || p2.heroData == null || p2.heroData.heroId == mergedHeroUI.heroData.heroId))
			{
				PeakArenaHeroData heroData = mergedHeroUI.heroData;
				mergedHeroUI.isBanned = LeftPlayer.banOpponent.Contains(heroData.heroId) || RightPlayer.banOpponent.Contains(heroData.heroId);
				mergedHeroUI.isTempBanned = m_tempRedBanList.Contains(heroData.heroId) || m_tempBlueBanList.Contains(heroData.heroId);
				mergedHeroUI.isPicked = LeftPlayer.chooseHeros.Contains(heroData.heroId) || RightPlayer.chooseHeros.Contains(heroData.heroId);
				mergedHeroUI.isTempPicked = m_tempBluePickList.Contains(heroData.heroId) || m_tempRedPickList.Contains(heroData.heroId);
				mergedHeroUI.isUIShowVocation = true;
				mergedHeroUI.isUIShowBanned = mergedHeroUI.isBanned;
				mergedHeroUI.isUIShowPicked = mergedHeroUI.isPicked;
				mergedHeroUI.isUIShowPickSelect = flag && mergedHeroUI.isTempPicked;
				mergedHeroUI.isUIShowBanSelect = flag2 && mergedHeroUI.isTempBanned;
			}
		}
		if (p1)
		{
			m_mergedHeroUIList = m_mergedHeroUIList.OrderBy((PeakArenaHeroUIData result) => result, new ListExtensions.ComparisonComparer<PeakArenaHeroUIData>(HeroUIDataSorter)).ToList();
		}
		m_centerHeroPoolCtrl.UpdateUI(m_mergedHeroUIList, flag | flag2);
	}

	public void ShowEmotionMsg(string p1, string p2, int p3)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			return;
		}
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.myRole == PeakArenaRoleType.Audience)
		{
			return;
		}
		ConfigDataBigExpressionInfo configDataBigExpressionInfo = ConfigDataLoader.Instance.GetConfigDataBigExpressionInfo(p3);
		if (configDataBigExpressionInfo == null || (BattleStaticVar.ForbidEmoji && !(p1 == myUserId)))
		{
			return;
		}
		if (currentProcess.m_bluePlayer.playerId == p1)
		{
			if (IamBlue)
			{
				m_leftPlayerEmotionImg.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_leftPlayerEmotionStateCtrl.SetToUIStateExtra("ShowOnce");
			}
			else
			{
				m_rightPlayerEmotionImg.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_rightPlayerEmotionStateCtrl.SetToUIStateExtra("ShowOnce");
			}
		}
		else if (currentProcess.m_redPlayer.playerId == p1)
		{
			if (IamBlue)
			{
				m_rightPlayerEmotionImg.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_rightPlayerEmotionStateCtrl.SetToUIStateExtra("ShowOnce");
			}
			else
			{
				m_leftPlayerEmotionImg.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_leftPlayerEmotionStateCtrl.SetToUIStateExtra("ShowOnce");
			}
		}
	}

	private void OnJobFilterBtnClick(bool p1, CareerType p2)
	{
		m_careerFilter = new UTuple<bool, CareerType>(p1, p2);
		m_mergedHeroUIList = m_tempOriginMergedHeroUIList.Where(CommonFilter).OrderBy((PeakArenaHeroUIData result) => result, new ListExtensions.ComparisonComparer<PeakArenaHeroUIData>(HeroUIDataSorter)).ToList();
		RefreshAllHeroUIData();
		m_jobFilterCtrl.UpdateFilters(p1, p2, m_mergedJobs);
	}

	private void OnPropertyFilterBtnClick(bool p1, ActorSign p2)
	{
		m_propertyFilter = new UTuple<bool, ActorSign>(p1, p2);
		m_mergedHeroUIList = m_tempOriginMergedHeroUIList.Where(CommonFilter).OrderBy((PeakArenaHeroUIData result) => result, new ListExtensions.ComparisonComparer<PeakArenaHeroUIData>(HeroUIDataSorter)).ToList();
		RefreshAllHeroUIData();
		m_propertyFilterCtrl.UpdateFilters(p1, p2, m_mergedActorSigns);
	}

	private bool CommonFilter(PeakArenaHeroUIData p1)
	{
		bool num = !m_careerFilter.Item1 || p1.heroData.CharacterInfoConf.Career == m_careerFilter.Item2;
		bool flag = !m_propertyFilter.Item1 || p1.heroData.CharacterInfoConf.ActorSign == m_propertyFilter.Item2;
		return num & flag;
	}

	private void OnHeroPoolHeroClick(PeakArenaHeroUIData p1)
	{
		Debug.Log("[PeakArenaPlusBanPickUIController] OnHeroPoolHeroClick: " + p1.heroData.heroId + "currentStage: " + Singleton<PeakArenaManager>.Instance.realTimeProcess.currentStage);
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero || realTimeProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
		{
			OnPickHero_RealTime(p1);
			if (ActionOnPrePick != null)
			{
				if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
				{
					ActionOnPrePick(PeakArenaPlayerType.Blue, BanpickType.BanpickType_PrePick, m_tempBluePickList);
				}
				else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
				{
					ActionOnPrePick(PeakArenaPlayerType.Red, BanpickType.BanpickType_PrePick, m_tempRedPickList);
				}
			}
		}
		else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerBanHero || realTimeProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			OnBanHero_RealTime(p1);
		}
		RefreshAssistInfo();
	}

	private void OnHeroPoolHeroLongClick(PeakArenaHeroUIData p1, Vector3 p2)
	{
		string text = p1.heroData.heroId.ToString();
		Vector3 vector = p2;
		Debug.Log("[PeakArenaPlusBanPickUIController] OnHeroPoolHeroLongClick: " + text + "position: " + vector.ToString());
		IStaticActor value = null;
		bool p3 = false;
		if (MyPlayer.presentHeros.Any((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == p1.heroData.heroId))
		{
			EquipSeparatorType peakArenaEquipSeparatorType = PeakArenaUtils.GetPeakArenaEquipSeparatorType(BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld);
			if (!m_actorCache.TryGetValue(p1.heroData.heroId, out value))
			{
				value = GameStaticVar.gamePlayer._0024ItD(peakArenaEquipSeparatorType, p1.heroData.heroId);
				m_actorCache.Add(p1.heroData.heroId, value);
			}
			p3 = true;
			m_heroFormationInfoUICtrl.ShowAndUpdateInfo((StaticActor)value, p2, p3: true, p4: false, CharacterDetailDataType.EquipSeparator, peakArenaEquipSeparatorType);
		}
		if (GodDemonUIUtil.IsGodDemon(p1.heroData.heroId))
		{
			CharInstanceGodDemonRefInfo p4 = AnotherPlayer.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == p1.heroData.heroId)?.charInfo.GodDemonInfo;
			m_heroFormationInfoUICtrl.ShowGodDemonLinkPanel((StaticActor)value, p4, p2, p3);
		}
		else
		{
			m_heroFormationInfoUICtrl.GodDemonFoldShowOrClose(p1: false, p2: false, p3: true);
		}
	}

	private void OnOkBtnClick()
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			OnOkBtnClick_Playback();
		}
		else
		{
			OnOkBtnClick_RealTime();
		}
	}

	private void OnLeftPlayerHeaderBtnClick()
	{
		if (!LeftIsMy)
		{
			m_leftShieldCancelState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Cancel" : "Shield");
			bool flag = m_leftPlayerEmotionShieldOrCancelState.GetCurrentUIState()?.StateName.Equals("Show") ?? false;
			m_leftPlayerEmotionShieldOrCancelState.SetToUIStateExtra(flag ? "Close" : "Show");
		}
	}

	private void OnRightPlayerHeaderBtnClick()
	{
		if (LeftIsMy)
		{
			m_rightShieldCancelState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Cancel" : "Shield");
			bool flag = m_rightPlayerEmotionShieldOrCancelState.GetCurrentUIState()?.StateName.Equals("Show") ?? false;
			m_rightPlayerEmotionShieldOrCancelState.SetToUIStateExtra(flag ? "Close" : "Show");
		}
	}

	private void OnTopCenterMapClick()
	{
		m_mapBannerCtrl.ShowMapBanner();
	}

	private void OnLeftShieldCancelBtnClick()
	{
		BattleStaticVar.ForbidEmoji = !BattleStaticVar.ForbidEmoji;
		m_leftPlayerShieldStateCtrl.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Shield" : "None");
		m_leftPlayerEmotionShieldOrCancelState.SetToUIStateExtra("Close");
	}

	private void OnRightShieldCancelBtnClick()
	{
		BattleStaticVar.ForbidEmoji = !BattleStaticVar.ForbidEmoji;
		m_rightPlayerShieldStateCtrl.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Shield" : "None");
		m_rightPlayerEmotionShieldOrCancelState.SetToUIStateExtra("Close");
	}

	private void OnChatBtnClick()
	{
		EmotionUITask.StartEmotionUITaskInBattle(new Vector2(396f, 82f));
	}

	private void RefreshOperateNotice_RealTime(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_IBanHero);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentBanHero);
			}
			else
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BlueBan);
			}
			m_operateNoticeStateCtrl.SetToUIStateExtra(LeftIsBlue ? arrowLeftState : arrowRightState, !p1, p1);
			int currentStepBanNum = currentProcess.currentStepBanNum;
			int count = m_tempBlueBanList.Count;
			for (int i = 0; i < m_opNoticeCharacterStateCtrlArr.Length; i++)
			{
				m_opNoticeCharacterStateCtrlArr[i].SetActiveSafely(i < currentStepBanNum);
				if (i < currentStepBanNum)
				{
					string p2 = ((i < count) ? "Has" : "None");
					m_opNoticeCharacterStateCtrlArr[i].SetToUIStateExtra(p2);
				}
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_IPickHero);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentPickHero);
			}
			else
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BluePick);
			}
			m_operateNoticeStateCtrl.SetToUIStateExtra(LeftIsBlue ? arrowLeftState : arrowRightState, !p1, p1);
			int currentStepPickNum = currentProcess.currentStepPickNum;
			int count2 = m_tempBluePickList.Count;
			for (int j = 0; j < m_opNoticeCharacterStateCtrlArr.Length; j++)
			{
				m_opNoticeCharacterStateCtrlArr[j].SetActiveSafely(j < currentStepPickNum);
				if (j < currentStepPickNum)
				{
					string p3 = ((j < count2) ? "Has" : "None");
					m_opNoticeCharacterStateCtrlArr[j].SetToUIStateExtra(p3);
				}
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentBanHero);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_IBanHero);
			}
			else
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RedBan);
			}
			m_operateNoticeStateCtrl.SetToUIStateExtra(LeftIsBlue ? arrowRightState : arrowLeftState, !p1, p1);
			int currentStepBanNum2 = currentProcess.currentStepBanNum;
			int count3 = m_tempRedBanList.Count;
			for (int k = 0; k < m_opNoticeCharacterStateCtrlArr.Length; k++)
			{
				m_opNoticeCharacterStateCtrlArr[k].SetActiveSafely(k < currentStepBanNum2);
				if (k < currentStepBanNum2)
				{
					string p4 = ((k < count3) ? "Has" : "None");
					m_opNoticeCharacterStateCtrlArr[k].SetToUIStateExtra(p4);
				}
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentPickHero);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_IPickHero);
			}
			else
			{
				m_noticeTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RedPick);
			}
			m_operateNoticeStateCtrl.SetToUIStateExtra(LeftIsBlue ? arrowRightState : arrowLeftState, !p1, p1);
			int currentStepPickNum2 = currentProcess.currentStepPickNum;
			int count4 = m_tempRedPickList.Count;
			for (int l = 0; l < m_opNoticeCharacterStateCtrlArr.Length; l++)
			{
				m_opNoticeCharacterStateCtrlArr[l].SetActiveSafely(l < currentStepPickNum2);
				if (l < currentStepPickNum2)
				{
					string p5 = ((l < count4) ? "Has" : "None");
					m_opNoticeCharacterStateCtrlArr[l].SetToUIStateExtra(p5);
				}
			}
		}
		else
		{
			m_operateNoticeStateCtrl.SetActiveSafely(p2: false);
		}
	}

	public void RefreshAssistInfo()
	{
		List<int> p = LeftPlayer.chooseHeros.Concat(LeftIsBlue ? m_tempBluePickList : m_tempRedPickList).ToList();
		List<int> p2 = RightPlayer.chooseHeros.Concat(LeftIsBlue ? m_tempRedPickList : m_tempBluePickList).ToList();
		List<int> p3 = LeftPlayer.banOpponent.Concat(RightPlayer.banOpponent).Concat(m_tempBlueBanList).Concat(m_tempRedBanList)
			.ToList();
		m_assistCtrl.RefreshAssistInfo(p, p2, p3, LeftIsMy, LeftIsBlue);
	}

	private void RefreshBottom()
	{
		m_confirmTimeCtrl.RefreshBottomState();
		m_confirmTimeCtrl.RefreshOkBtnGrayState(m_tempBlueBanList, m_tempBluePickList, m_tempRedBanList, m_tempRedPickList);
		RefreshPlaybackBtnGroup();
		RefreshTimer(Singleton<PeakArenaManager>.Instance.isPlayback);
	}

	public void RefreshStageOnActionDone(PeakArenaStage p1)
	{
		if (p1 == PeakArenaStage.AdjustHero)
		{
			Debug.Log("[PeakArenaBanPickUIController]RefreshStageOnActionDone,stage=AdjustHero");
			m_confirmTimeCtrl.RefreshBottomState();
			m_confirmTimeCtrl.RefreshOkBtnGrayState(m_tempBlueBanList, m_tempBluePickList, m_tempRedBanList, m_tempRedPickList);
			RefreshStageTip();
		}
	}

	private void RefreshStageTip(bool p1 = true)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			RefreshStageTip_Playback(p1);
		}
		else
		{
			RefreshStageTip_RealTime(p1);
		}
	}

	public void RefreshMap()
	{
		PeakArenaBanPickUIController.GetMapInfo(Singleton<PeakArenaManager>.Instance.currentProcess.battleSceneID, out var _, out var p2);
		m_topCenterMapImg.SetSpriteSafely(string.IsNullOrEmpty(p2) ? null : AssetUtility.GetSprite(p2));
	}

	public void RefreshTimer(bool p1)
	{
		if (p1)
		{
			m_confirmTimeCtrl.RefreshTimer_Playback();
		}
		else
		{
			m_confirmTimeCtrl.RefreshTimer_RealTime();
		}
	}

	public void RefreshFirstHand(bool p1 = false)
	{
	}

	public void RefreshTwoPlayers()
	{
		RefreshLeftPlayer();
		RefreshRightPlayer();
	}

	private void RefreshLeftPlayer()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (!Singleton<PeakArenaManager>.Instance.isComparePractice && !Singleton<PeakArenaManager>.Instance.isPlayback && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby && currentProcess.winRule == PeakArenaWinRule.SingleRound && ((LeftPlayer.playerType == PeakArenaPlayerType.Blue && currentProcess.myRole == PeakArenaRoleType.Red) || (LeftPlayer.playerType == PeakArenaPlayerType.Red && currentProcess.myRole == PeakArenaRoleType.Blue)))
		{
			m_leftPlayerLevelTxt.transform.parent.SetActiveSafely(p2: false);
			m_leftPlayerNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaUnknownEnemy);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(9999970);
			if (configDataCharacterShowInfo != null)
			{
				m_leftPlayerHeadImg.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
			}
			else
			{
				m_leftPlayerHeadImg.sprite = null;
			}
		}
		else
		{
			m_leftPlayerLevelTxt.transform.parent.SetActiveSafely(p2: true);
			if (LeftPlayer.playerInfo != null)
			{
				m_leftPlayerNameTxt.text = LeftPlayer.playerInfo.Name;
				m_leftPlayerHeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(LeftPlayer.playerInfo.HeadIcon, 0L));
				m_leftPlayerLevelTxt.text = LeftPlayer.playerInfo.Level.ToString();
			}
			else
			{
				Debug.LogError("[PeakArenaBanPickUIController]左侧玩家信息为null");
			}
		}
	}

	private void RefreshRightPlayer()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (!Singleton<PeakArenaManager>.Instance.isComparePractice && !Singleton<PeakArenaManager>.Instance.isPlayback && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby && currentProcess.winRule == PeakArenaWinRule.SingleRound && ((RightPlayer.playerType == PeakArenaPlayerType.Blue && currentProcess.myRole == PeakArenaRoleType.Red) || (RightPlayer.playerType == PeakArenaPlayerType.Red && currentProcess.myRole == PeakArenaRoleType.Blue)))
		{
			m_rightPlayerLevelTxt.transform.parent.SetActiveSafely(p2: false);
			m_rightPlayerNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaUnknownEnemy);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(9999970);
			if (configDataCharacterShowInfo != null)
			{
				m_rightPlayerHeadImg.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
			}
			else
			{
				m_rightPlayerHeadImg.sprite = null;
			}
		}
		else
		{
			m_rightPlayerLevelTxt.transform.parent.SetActiveSafely(p2: true);
			if (RightPlayer.playerInfo != null)
			{
				m_rightPlayerNameTxt.text = RightPlayer.playerInfo.Name;
				m_rightPlayerHeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(RightPlayer.playerInfo.HeadIcon, 0L));
				m_rightPlayerLevelTxt.text = RightPlayer.playerInfo.Level.ToString();
			}
			else
			{
				Debug.LogError("[PeakArenaBanPickUIController]右侧玩家信息为null");
			}
		}
	}

	private int HeroUIDataSorter(PeakArenaHeroUIData p1, PeakArenaHeroUIData p2)
	{
		if (p2.heroData == null)
		{
			return -1;
		}
		if (p1.heroData == null)
		{
			return 1;
		}
		int sortLayer = GetSortLayer(p1);
		int sortLayer2 = GetSortLayer(p2);
		if (sortLayer != sortLayer2)
		{
			return sortLayer - sortLayer2;
		}
		if (p1.heroData.MyOrEnemy == p2.heroData.MyOrEnemy)
		{
			return p2.heroData.charInfo.m_battlePower - p1.heroData.charInfo.m_battlePower;
		}
		if (p1.heroData.MyOrEnemy == 0)
		{
			return -1;
		}
		if (p2.heroData.MyOrEnemy == 0)
		{
			return 1;
		}
		return p1.heroData.MyOrEnemy - p2.heroData.MyOrEnemy;
	}

	private int GetSortLayer(PeakArenaHeroUIData p1)
	{
		if (p1.isPicked)
		{
			return 1;
		}
		if (!p1.isBanned)
		{
			return 0;
		}
		return 2;
	}

	public void RefreshBluePlayer()
	{
		if (LeftIsBlue)
		{
			RefreshLeftPlayer();
		}
		else
		{
			RefreshRightPlayer();
		}
	}

	public void RefreshRedPlayer()
	{
		if (LeftIsBlue)
		{
			RefreshRightPlayer();
		}
		else
		{
			RefreshLeftPlayer();
		}
	}

	private void RefreshOperateNotice(bool p1 = true)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			RefreshOperateNotice_Playback(p1);
		}
		else
		{
			RefreshOperateNotice_RealTime(p1);
		}
	}

	public void RefreshClickedHero(PeakArenaHeroUIData p1)
	{
		RefreshAllHeroUIData(p1: false, p1);
		m_centerHeroPoolCtrl.UpdateHeroState(p1);
		RefreshOperateNotice(p1: false);
		m_confirmTimeCtrl.RefreshOkBtnGrayState(m_tempBlueBanList, m_tempRedBanList, m_tempBluePickList, m_tempRedPickList);
	}

	private bool IsShowRightPlayer()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (!Singleton<PeakArenaManager>.Instance.isPlayback && currentProcess.myRole != PeakArenaRoleType.Audience)
		{
			if (currentProcess.currentStage != PeakArenaStage.DecideFirstHand)
			{
				return currentProcess.currentStage != PeakArenaStage.AdjustHero;
			}
			return false;
		}
		return true;
	}

	private void OnOkBtnClick_RealTime()
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			Debug.Log("processCtrl.currentStage == PeakArenaStage.DecideFirstHand");
		}
		else if (realTimeProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			Debug.Log("processCtrl.currentStage == PeakArenaStage.DecideFirstHand");
		}
		else if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone)
			{
				return;
			}
			if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					if (m_tempBlueBanList.Count == realTimeProcess.currentStepBanNum)
					{
						if (EventOnBlueBan != null)
						{
							EventOnBlueBan(arg1: true, m_tempBlueBanList);
						}
					}
					else
					{
						string p = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NeedSelectHero), realTimeProcess.currentStepBanNum);
						Debug.Log(p);
						TipWindowUITask.ShowTipWindow(p);
					}
				}
				else
				{
					Debug.Log("需要对方确认");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					if (m_tempBluePickList.Count == realTimeProcess.currentStepPickNum)
					{
						if (EventOnBluePick != null)
						{
							EventOnBluePick(arg1: true, m_tempBluePickList);
						}
					}
					else
					{
						string p2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NeedSelectHero), realTimeProcess.currentStepPickNum);
						Debug.Log(p2);
						TipWindowUITask.ShowTipWindow(p2);
					}
				}
				else
				{
					Debug.Log("需要对方确认");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					if (m_tempRedBanList.Count == realTimeProcess.currentStepBanNum)
					{
						if (EventOnRedBan != null)
						{
							EventOnRedBan(arg1: true, m_tempRedBanList);
						}
					}
					else
					{
						string p3 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NeedSelectHero), realTimeProcess.currentStepBanNum);
						Debug.Log(p3);
						TipWindowUITask.ShowTipWindow(p3);
					}
				}
				else
				{
					Debug.Log("需要对方确认");
				}
			}
			else
			{
				if (realTimeProcess.currentStage != PeakArenaStage.RedPlayerChooseHero)
				{
					return;
				}
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					if (m_tempRedPickList.Count == realTimeProcess.currentStepPickNum)
					{
						if (EventOnRedPick != null)
						{
							EventOnRedPick(arg1: true, m_tempRedPickList);
						}
					}
					else
					{
						string p4 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NeedSelectHero), realTimeProcess.currentStepPickNum);
						Debug.Log(p4);
						TipWindowUITask.ShowTipWindow(p4);
					}
				}
				else
				{
					Debug.Log("需要对方确认");
				}
			}
		}
	}

	private void OnPickHero_RealTime(PeakArenaHeroUIData p1)
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone || (realTimeProcess.currentStage != PeakArenaStage.BluePlayerChooseHero && realTimeProcess.currentStage != PeakArenaStage.RedPlayerChooseHero))
			{
				return;
			}
			PeakArenaPlayerData bluePlayer = realTimeProcess.m_bluePlayer;
			PeakArenaPlayerData redPlayer = realTimeProcess.m_redPlayer;
			int heroId = p1.heroData.heroId;
			if (bluePlayer.banOpponent.Contains(heroId) || redPlayer.banOpponent.Contains(heroId))
			{
				Debug.Log("不能选择被禁用的英雄: " + heroId);
			}
			else if (bluePlayer.chooseHeros.Contains(heroId) || redPlayer.chooseHeros.Contains(heroId))
			{
				Debug.Log("英雄已选择：" + heroId);
			}
			else if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (bluePlayer.presentHeros.All((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId != heroId))
				{
					Debug.Log("英雄还未获取：" + heroId);
				}
				else if (m_tempBluePickList.Contains(heroId))
				{
					m_tempBluePickList.Remove(heroId);
					RefreshClickedHero(p1);
					if (EventOnBluePick != null)
					{
						EventOnBluePick(arg1: false, m_tempBluePickList);
					}
				}
				else if (m_tempBluePickList.Count < realTimeProcess.currentStepPickNum)
				{
					m_tempBluePickList.Add(heroId);
					RefreshClickedHero(p1);
					if (EventOnBluePick != null)
					{
						EventOnBluePick(arg1: false, m_tempBluePickList);
					}
					PeakArenaUtils.TryShowGodDemonConflictTip(heroId, m_tempBluePickList, MyPlayer);
					PeakArenaUtils.TryShowGodDemonNotFull(heroId, MyPlayer);
				}
				else
				{
					Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntPickMore));
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntPickMore);
				}
			}
			else
			{
				if (realTimeProcess.myRole != PeakArenaRoleType.Red)
				{
					return;
				}
				if (redPlayer.presentHeros.All((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId != heroId))
				{
					Debug.Log("英雄还未获取：" + heroId);
				}
				else if (m_tempRedPickList.Contains(heroId))
				{
					m_tempRedPickList.Remove(heroId);
					RefreshClickedHero(p1);
					if (EventOnRedPick != null)
					{
						EventOnRedPick(arg1: false, m_tempRedPickList);
					}
				}
				else if (m_tempRedPickList.Count < realTimeProcess.currentStepPickNum)
				{
					m_tempRedPickList.Add(heroId);
					RefreshClickedHero(p1);
					if (EventOnRedPick != null)
					{
						EventOnRedPick(arg1: false, m_tempRedPickList);
					}
					PeakArenaUtils.TryShowGodDemonConflictTip(heroId, m_tempRedPickList, MyPlayer);
					PeakArenaUtils.TryShowGodDemonNotFull(heroId, MyPlayer);
				}
				else
				{
					Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntPickMore));
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntPickMore);
				}
			}
		}
	}

	private void OnBanHero_RealTime(PeakArenaHeroUIData p1)
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone || (realTimeProcess.currentStage != PeakArenaStage.BluePlayerBanHero && realTimeProcess.currentStage != PeakArenaStage.RedPlayerBanHero))
			{
				return;
			}
			PeakArenaPlayerData bluePlayer = realTimeProcess.m_bluePlayer;
			PeakArenaPlayerData redPlayer = realTimeProcess.m_redPlayer;
			int heroId = p1.heroData.heroId;
			if (bluePlayer.banOpponent.Contains(heroId) || redPlayer.banOpponent.Contains(heroId))
			{
				Debug.Log("该英雄已被禁用: " + heroId);
			}
			else if (bluePlayer.chooseHeros.Contains(heroId) || redPlayer.chooseHeros.Contains(heroId))
			{
				Debug.Log("该英雄已被选择：" + heroId);
			}
			else if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (m_tempBlueBanList.Contains(heroId))
				{
					m_tempBlueBanList.Remove(heroId);
					RefreshClickedHero(p1);
					if (EventOnBlueBan != null)
					{
						EventOnBlueBan(arg1: false, m_tempBlueBanList);
					}
				}
				else if (m_tempBlueBanList.Count < realTimeProcess.currentStepBanNum)
				{
					m_tempBlueBanList.Add(heroId);
					RefreshClickedHero(p1);
					if (EventOnBlueBan != null)
					{
						EventOnBlueBan(arg1: false, m_tempBlueBanList);
					}
				}
				else
				{
					Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntBanMore));
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntBanMore);
				}
			}
			else
			{
				if (realTimeProcess.myRole != PeakArenaRoleType.Red)
				{
					return;
				}
				if (m_tempRedBanList.Contains(heroId))
				{
					m_tempRedBanList.Remove(heroId);
					RefreshClickedHero(p1);
					if (EventOnRedBan != null)
					{
						EventOnRedBan(arg1: false, m_tempRedBanList);
					}
				}
				else if (m_tempRedBanList.Count < realTimeProcess.currentStepBanNum)
				{
					m_tempRedBanList.Add(heroId);
					RefreshClickedHero(p1);
					if (EventOnRedBan != null)
					{
						EventOnRedBan(arg1: false, m_tempRedBanList);
					}
				}
				else
				{
					Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntBanMore));
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntBanMore);
				}
			}
		}
	}

	private void RefreshChatBtn()
	{
		bool p = !Singleton<PeakArenaManager>.Instance.isPlayback && Singleton<PeakArenaManager>.Instance.realTimeProcess.myRole != PeakArenaRoleType.Audience;
		m_chatBtn.SetActiveSafely(p);
	}

	private void RefreshStageTip_RealTime(bool p1 = true)
	{
		if (Singleton<PeakArenaManager>.Instance.realTimeProcess.currentStage >= PeakArenaStage.BattleReady)
		{
			m_middlePauseTipText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_AudienceWaitFormationSetupEnd));
			m_middlePauseTipStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void InitReinforceUI()
	{
		if (!ReinforceHelper._0024RVb())
		{
			m_leftReinforceGroup.parent.gameObject.SetActive(value: false);
			m_rightReinforceGroup.parent.gameObject.SetActive(value: false);
			return;
		}
		m_leftReinforceCtrls = new BanPickReinforceItemUICtrl[ConstDefine.ReinforceHeroNum];
		m_rightReinforceCtrls = new BanPickReinforceItemUICtrl[ConstDefine.ReinforceHeroNum];
		for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
		{
			GameObject gameObject = m_leftReinforceGroup.GetChild(i).gameObject;
			if (gameObject != null)
			{
				m_leftReinforceCtrls[i] = gameObject.AddPrefabController<BanPickReinforceItemUICtrl>();
			}
			gameObject = m_rightReinforceGroup.GetChild(i).gameObject;
			if (gameObject != null)
			{
				m_rightReinforceCtrls[i] = gameObject.AddPrefabController<BanPickReinforceItemUICtrl>();
			}
		}
	}

	private void RefreshReinforceInfo()
	{
		if (ReinforceHelper._0024RVb() && !m_reinforceHasRefresh)
		{
			RefreshReinforceInfo(LeftPlayer, m_leftReinforceCtrls);
			RefreshReinforceInfo(RightPlayer, m_rightReinforceCtrls);
			m_reinforceHasRefresh = true;
		}
	}

	private void RefreshReinforceInfo(PeakArenaPlayerData p1, BanPickReinforceItemUICtrl[] p2)
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (mainBattle == null || !(mainBattle._0024TDd() is BattleCompFormationSetupBase battleCompFormationSetupBase))
		{
			return;
		}
		ControllerId p3 = battleCompFormationSetupBase._0024yMA(p1.playerInfo.UserId);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = mainBattle._0024pvC(p3);
		for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
		{
			PlayerTeamBattleFormationInfo.ReInforceItem p4 = ((i < list.Count) ? list.get_Item(i) : null);
			BanPickReinforceItemUICtrl banPickReinforceItemUICtrl = p2[i];
			if (!(banPickReinforceItemUICtrl == null))
			{
				banPickReinforceItemUICtrl.UpdateInfo(p4);
			}
		}
	}

	public UIProcess GetPlaybackGroupUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_playbackGroupStateCtrl, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshPlaybackBtnGroup()
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
			if (playbackProcess.currentStage >= PeakArenaStage.Battling)
			{
				m_playbackGroupStateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_playbackGroupStateCtrl.SetActiveSafely(p2: true);
				m_playbackGroupStateCtrl.SetToUIStateExtra(playbackProcess.Pausing ? "Pause" : "Normal", p2: true, p3: false);
			}
			m_playbackSkipBtn.SetActiveSafely(p2: true);
		}
		else
		{
			m_playbackSkipBtn.SetActiveSafely(p2: false);
			m_playbackGroupStateCtrl.SetActiveSafely(p2: false);
		}
		RefreshExitBtn();
		RefreshPauseResume();
	}

	public void RefreshPrevNextBtn()
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
			m_playbackPrevBtn.interactable = playbackProcess.HasPrev();
			m_playbackNextBtn.interactable = playbackProcess.HasNext();
		}
	}

	public void RefreshPauseResume(bool p1 = false)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
			if (playbackProcess.currentStage < PeakArenaStage.Battling)
			{
				if (playbackProcess.Pausing)
				{
					m_middlePauseTipText.SetTextSafely(StringTableId.StringTableId_PeakArenaPlusBanPickIsPausing.GetString());
					m_middlePauseTipStateCtrl.SetToUIStateExtra("Show", !p1, p3: false);
				}
				else
				{
					m_middlePauseTipStateCtrl.SetToUIStateExtra("Close", !p1, p3: false);
				}
			}
			else
			{
				m_middlePauseTipStateCtrl.gameObject.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_middlePauseTipStateCtrl.gameObject.SetActiveSafely(p2: false);
		}
	}

	private void RefreshExitBtn()
	{
		bool p = !Singleton<PeakArenaManager>.Instance.isPlayback && Singleton<PeakArenaManager>.Instance.currentProcess.myRole == PeakArenaRoleType.Audience;
		m_exitBtn.SetActiveSafely(p);
	}

	private void OnOkBtnClick_Playback()
	{
	}

	private void RefreshOperateNotice_Playback(bool p1 = true)
	{
		RefreshOperateNotice_RealTime(p1);
	}

	private void RefreshStageTip_Playback(bool p1 = true)
	{
		if (Singleton<PeakArenaManager>.Instance.playbackProcess.currentStage >= PeakArenaStage.BattleReady)
		{
			m_middlePauseTipText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_PlaybackFormationSetup));
			m_middlePauseTipStateCtrl.SetToUIStateExtra("Show");
		}
	}
}
