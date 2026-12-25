using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBanPickUIController : UIControllerBase
{
	public PeakArenaDecideFirstHandUIController m_decideFirstHandCtrl;

	public PeakArenaAdjustHeroUIController m_adjustHeroCtrl;

	private int m_currStepOfLeftShowBannedHero;

	private int m_currStepOfRightShowBannedHero;

	public bool m_isBtnOnOfLeftShowAdjustHeroResult;

	public bool m_isBtnOnOfRightShowAdjustHeroResult;

	private CommonUIStateController[] m_opNoticeCharacterStateCtrlArr = new CommonUIStateController[2];

	private PeakArenaHeroUIController[] m_leftBannedHeroUIList = new PeakArenaHeroUIController[2];

	private PeakArenaHeroUIController[] m_rightBannedHeroUIList = new PeakArenaHeroUIController[2];

	private List<int> m_tempBlueBanList = new List<int>();

	private List<int> m_tempBluePickList = new List<int>();

	private List<int> m_tempRedBanList = new List<int>();

	private List<int> m_tempRedPickList = new List<int>();

	private List<PeakArenaHeroData> m_tempHeroDataList = new List<PeakArenaHeroData>();

	private List<PeakArenaHeroUIData> m_leftHeroUIDataList = new List<PeakArenaHeroUIData>(PeakArenaDefine.TeamHeroNum);

	private List<PeakArenaHeroUIData> m_rightHeroUIDataList = new List<PeakArenaHeroUIData>(PeakArenaDefine.TeamHeroNum);

	private List<PeakArenaHeroUIController> m_LeftHeroUIList = new List<PeakArenaHeroUIController>(PeakArenaDefine.TeamHeroNum);

	private List<PeakArenaHeroUIController> m_LeftPickUIList = new List<PeakArenaHeroUIController>(5);

	private List<PeakArenaHeroUIController> m_LeftAdjustUIList = new List<PeakArenaHeroUIController>(PeakArenaDefine.SpareHeroNum);

	private List<PeakArenaHeroUIController> m_RightHeroUIList = new List<PeakArenaHeroUIController>(PeakArenaDefine.TeamHeroNum);

	private List<PeakArenaHeroUIController> m_RightPickUIList = new List<PeakArenaHeroUIController>(5);

	private List<PeakArenaHeroUIController> m_RightAdjustUIList = new List<PeakArenaHeroUIController>(PeakArenaDefine.SpareHeroNum);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./OverAll/MiddleRoot/TopRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapRootState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleGroundPreview/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapNameTxt;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleGroundPreview/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImg;

	[AutoBind("./OverAll/MiddleRoot/CharacterChoosePannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_operateNoticeStateCtrl;

	[AutoBind("./OverAll/MiddleRoot/CharacterChoosePannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noticeTxt;

	[AutoBind("./OverAll/MiddleRoot/CharacterChoosePannel/CharacterGroup/Character1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noticeCharacterStateCtrl1;

	[AutoBind("./OverAll/MiddleRoot/CharacterChoosePannel/CharacterGroup/Character2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noticeCharacterStateCtrl2;

	[AutoBind("./OverAll/MiddleRoot/Tip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_middleOpTipRoot;

	[AutoBind("./OverAll/MiddleRoot/Tip/TopTipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleUpOpTipStateCtrl;

	[AutoBind("./OverAll/MiddleRoot/Tip/TopTipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_middleUpOpTipTxt;

	[AutoBind("./OverAll/MiddleRoot/Tip/CenterTipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleCenterOpTipStateCtrl;

	[AutoBind("./OverAll/MiddleRoot/Tip/CenterTipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_middleCenterOpTipTxt;

	[AutoBind("./OverAll/MiddleRoot/Tip/BottomTipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleBottomOpTipStateCtrl;

	[AutoBind("./OverAll/MiddleRoot/Tip/BottomTipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_middleBottomOpTipTxt;

	[AutoBind("./OverAll/BottomRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomRootStateCtrl;

	[AutoBind("./OverAll/BottomRoot/ConfirmGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmStateCtrl;

	[AutoBind("./OverAll/BottomRoot/ConfirmGroup/MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	[AutoBind("./OverAll/BottomRoot/ConfirmGroup/MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_okBtnStateCtrl;

	[AutoBind("./OverAll/BottomRoot/ConfirmGroup/TimeRemainPannel/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeTxt;

	[AutoBind("./OverAll/BottomRoot/ConfirmGroup/PrepareTimePannel/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spareTimeTxt;

	[AutoBind("./OverAll/LeftRoot/EmoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chatBtn;

	[AutoBind("./OverAll/LeftRoot/QuitButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exitBtn;

	[AutoBind("./OverAll/AdjustHeroResult", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_adjustHeroResultRoot;

	[AutoBind("./OverAll/AdjustHeroResult/LeftPlayerAdjustPanel/HeroList1/HeroArenaUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_adjustResultHeroPrefab;

	[AutoBind("./OverAll/AdjustHeroResult/RightPlayerAdjustPanel/HeroList1/HeroArenaUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_adjustResultHeroPrefab2;

	[AutoBind("./OverAll/AdjustHeroResult/LeftChangeTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftShowAdjustHeroResultBtn;

	[AutoBind("./OverAll/AdjustHeroResult/LeftChangeTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftShowAdjustHeroResultBtnStateCtrl;

	[AutoBind("./OverAll/AdjustHeroResult/LeftPlayerAdjustPanel/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftAdjustTitleTxt;

	[AutoBind("./OverAll/AdjustHeroResult/LeftPlayerAdjustPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftAdjustRootStateCtrl;

	[AutoBind("./OverAll/AdjustHeroResult/LeftPlayerAdjustPanel/HeroList2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftChangeInRoot;

	[AutoBind("./OverAll/AdjustHeroResult/LeftPlayerAdjustPanel/HeroList1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftChangeOutRoot;

	[AutoBind("./OverAll/AdjustHeroResult/RightChangeTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightShowAdjustHeroResultBtn;

	[AutoBind("./OverAll/AdjustHeroResult/RightChangeTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightShowAdjustHeroResultBtnStateCtrl;

	[AutoBind("./OverAll/AdjustHeroResult/RightPlayerAdjustPanel/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightAdjustTitleTxt;

	[AutoBind("./OverAll/AdjustHeroResult/RightPlayerAdjustPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightAdjustRootStateCtrl;

	[AutoBind("./OverAll/AdjustHeroResult/RightPlayerAdjustPanel/HeroList2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightChangeInRoot;

	[AutoBind("./OverAll/AdjustHeroResult/RightPlayerAdjustPanel/HeroList1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightChangeOutRoot;

	[AutoBind("./OverAll/MiddleRoot/SkipBattlePanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackSkipBtn;

	[AutoBind("./OverAll/BottomRoot/BattleRePlayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_playbackGroupStateCtrl;

	[AutoBind("./OverAll/BottomRoot/BattleRePlayGroup/PreStepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackPrevBtn;

	[AutoBind("./OverAll/BottomRoot/BattleRePlayGroup/NextStepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackNextBtn;

	[AutoBind("./OverAll/BottomRoot/BattleRePlayGroup/PauseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playbackPauseBtn;

	[AutoBind("./OverAll/MiddleRoot/Tip/PauseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middlePauseTipStateCtrl;

	[AutoBind("./OverAll/LeftRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerRootStateCtrl;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHeroRoot;

	[AutoBind("./OverAll/LeftFrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHeroFrameGroup;

	[AutoBind("./OverAll/LeftCharacterListButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerTagRoot;

	[AutoBind("./OverAll/LeftCharacterListButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerTagTxt;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerHeadStateCtrl;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerNameTxt;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/HeadGroup2/LevelIconGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerLevelTxt;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/HeadGroup2/UIMask/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerHeadImg;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/WinRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerWinRoot;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/WinRoot/win1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerWin1StateCtrl;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/WinRoot/win2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerWin2StateCtrl;

	[AutoBind("./OverAll/LeftRoot/EmotionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerEmotionStateCtrl;

	[AutoBind("./OverAll/LeftRoot/EmotionGroup/EmotionIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftPlayerEmotionImg;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup/SecondHandGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerFirstHandStateCtrl;

	[AutoBind("./OverAll/LeftRoot/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_leftPlayerHeroScrollView;

	[AutoBind("./OverAll/LeftRoot/HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerHeroRoot;

	[AutoBind("./OverAll/LeftRoot/HeroScrollView/Viewport/Content/HeroArenaUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerHeroPrefab;

	[AutoBind("./OverAll/LeftRoot/HeroMask", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerHeroMaskObj;

	[AutoBind("./OverAll/LeftRoot/LeftBanOtherCharacterPannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerOpTipStateCtrl;

	[AutoBind("./OverAll/LeftRoot/LeftBanOtherCharacterPannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerOpTipTxt;

	[AutoBind("./OverAll/LeftRoot/LeftBanCharacterPannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftPlayerBannedHeroStateCtrl;

	[AutoBind("./OverAll/LeftRoot/LeftBanCharacterPannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftPlayerBannedHeroTitleTxt;

	[AutoBind("./OverAll/LeftRoot/LeftBanCharacterPannel/CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerBannedHeroGroupRoot;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel/OnBoardHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftPlayerPickRoot;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHero1;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHero2;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHero3;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHero4;

	[AutoBind("./OverAll/LeftRoot/SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPlayerPickHero5;

	[AutoBind("./OverAll/RightRoot ", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerRootStateCtrl;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHeroRoot;

	[AutoBind("./OverAll/RightFrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHeroFrameGroup;

	[AutoBind("./OverAll/RightCharacterListButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerTagRoot;

	[AutoBind("./OverAll/RightCharacterListButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerTagTxt;

	[AutoBind("./OverAll/RightRoot /RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerHeadStateCtrl;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerNameTxt;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/HeadGroup2/LevelIconGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerLevelTxt;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/HeadGroup2/UIMask/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerHeadImg;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/WinRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerWinRoot;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/WinRoot/win2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerWin1StateCtrl;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/WinRoot/win1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerWin2StateCtrl;

	[AutoBind("./OverAll/RightRoot /EmotionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerEmotionStateCtrl;

	[AutoBind("./OverAll/RightRoot /EmotionGroup/EmotionIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightPlayerEmotionImg;

	[AutoBind("./OverAll/RightRoot /RightTopGroup/SecondHandGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerFirstHandStateCtrl;

	[AutoBind("./OverAll/RightRoot /HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rightPlayerHeroScrollView;

	[AutoBind("./OverAll/RightRoot /HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerHeroRoot;

	[AutoBind("./OverAll/RightRoot /HeroScrollView/Viewport/Content/HeroArenaUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerHeroPrefab;

	[AutoBind("./OverAll/RightRoot /HeroMask", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerHeroMaskObj;

	[AutoBind("./OverAll/RightRoot /RightBanOtherCharacterPannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerOpTipStateCtrl;

	[AutoBind("./OverAll/RightRoot /RightBanOtherCharacterPannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerOpTipTxt;

	[AutoBind("./OverAll/RightRoot /RightBanCharacterPannel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightPlayerBannedHeroStateCtrl;

	[AutoBind("./OverAll/RightRoot /RightBanCharacterPannel/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightPlayerBannedHeroTitleTxt;

	[AutoBind("./OverAll/RightRoot /RightBanCharacterPannel/CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerBannedHeroGroupRoot;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel/OnBoardHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightPlayerPickRoot;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHero1;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHero2;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHero3;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHero4;

	[AutoBind("./OverAll/RightRoot /SelectedCharacterPaneel/OnBoardHeroGroup/OnBoardCharacterUIPrefab5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPlayerPickHero5;

	private Dictionary<int, List<PeakArenaAssistInfo>> m_heroAssistInfoDict = new Dictionary<int, List<PeakArenaAssistInfo>>();

	private bool m_assistInfoAuto;

	private int m_curAssistSelectIndex;

	private bool m_isAssistToggle;

	private Dictionary<int, int> m_heroAssistDict = new Dictionary<int, int>();

	private List<CharAssistUint> m_heroTempList = new List<CharAssistUint>();

	private List<CharAssistUint> m_heroTempList2 = new List<CharAssistUint>();

	private List<int> m_tempIdList = new List<int>();

	private int m_leftClickAssistId;

	private int m_rightClickAssistId;

	public List<PeakArenaAssistUICtrl> m_assistIconPool = new List<PeakArenaAssistUICtrl>();

	public List<BattleAssistConditionBaseItemUIController> m_assistHeroPool = new List<BattleAssistConditionBaseItemUIController>();

	private const int m_maxHeroPoolCnt = 5;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_assistSwitchState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/TopButtons/BattlegroundPreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battlegroundPreviewButton;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/TopButtons/BattleFormationPreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleFormationPreviewButton;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/EnemeySwitchGroup/PlayerButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_assistPlayerButton;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/EnemeySwitchGroup/EnemeyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_assistEnemyButton;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_assistAutoButton;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/TopButtons/BattlegroundPreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battlegroundPreviewBtnState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/TopButtons/BattleFormationPreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleFormationPreviewBtnState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/EnemeySwitchGroup/PlayerButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_assistPlayerBtnState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/EnemeySwitchGroup/EnemeyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_assistEnemyBtnState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/EnemeySwitchGroup/CenterImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/BottomGroup/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_assistAutoBtnState;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleFormationPreview/UpScrollView/Viewport/Content/SkillItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistIconPrefab;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleFormationPreview/HeroGroup/Heroitem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistHeroPrefab;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleFormationPreview/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistTitleText;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleFormationPreview/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistInfoText;

	[AutoBind("./OverAll/MiddleRoot/PreviewPanel/PreviewGroup/BattleFormationPreview/EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyGroup;

	private const string m_inActivateName = "Inactivate";

	private const string m_activateName = "Activate";

	private const string m_select = "Selected";

	private const string m_unSelect = "Unselected";

	private List<int> m_tempLh = new List<int>(2);

	private List<int> m_tempRh = new List<int>(2);

	private bool m_reinforceHasRefresh;

	private BanPickReinforceItemUICtrl[] m_leftReinforceCtrls;

	private BanPickReinforceItemUICtrl[] m_rightReinforceCtrls;

	[AutoBind("./OverAll/RightRoot /YuanxiPanel/OnBoardHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_rightReinforceGroup;

	[AutoBind("./OverAll/LeftRoot/YuanxiPanel/OnBoardHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_leftReinforceGroup;

	[AutoBind("./OverAll/LeftRoot/YuanxiPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_leftReinforceState;

	private float m_shieldUIShowTime = -1f;

	private PointerEventData m_pointerEventData;

	private List<RaycastResult> m_raycastResults = new List<RaycastResult>();

	[AutoBind("./ShieldEmotionGroup/Left/LeftOperationButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_leftEmotionShieldBtn;

	[AutoBind("./ShieldEmotionGroup/Left/LeftOperationButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_leftEmotionShieldState;

	[AutoBind("./ShieldEmotionGroup/Left/LeftShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_leftShieldCancelBtn;

	[AutoBind("./ShieldEmotionGroup/Left/LeftShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_leftShieldCancelUIState;

	[AutoBind("./ShieldEmotionGroup/Left/LeftShieldOrCancelButton/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_leftShieldCancelState;

	[AutoBind("./ShieldEmotionGroup/Right/RightOperationButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_rightEmotionShieldBtn;

	[AutoBind("./ShieldEmotionGroup/Right/RightOperationButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_rightEmotionShieldState;

	[AutoBind("./ShieldEmotionGroup/Right/RightShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_rightShieldCancelBtn;

	[AutoBind("./ShieldEmotionGroup/Right/RightShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_rightShieldCancelUIState;

	[AutoBind("./ShieldEmotionGroup/Right/RightShieldOrCancelButton/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_rightShieldCancelState;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private string myUserId => GameStaticVar.gamePlayer._0024qkD();

	public List<PeakArenaHeroUIController> leftHeroUIList => m_LeftHeroUIList;

	public event Action<bool, List<int>> EventOnBlueBan;

	public event Action<bool, List<int>> EventOnBluePick;

	public event Action<bool, List<int>> EventOnRedBan;

	public event Action<bool, List<int>> EventOnRedPick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_opNoticeCharacterStateCtrlArr[0] = m_noticeCharacterStateCtrl1;
		m_opNoticeCharacterStateCtrlArr[1] = m_noticeCharacterStateCtrl2;
		SetButtonClickListener("m_okBtn", OnOkBtnClick);
		SetButtonClickListener("m_leftShowAdjustHeroResultBtn", OnLeftShowAdjustHeroResultBtnClick);
		SetButtonClickListener("m_rightShowAdjustHeroResultBtn", OnRightShowAdjustHeroResultBtnClick);
		CreateHeroUI();
		if (SelfInLeft())
		{
			m_rightEmotionShieldBtn.OnClick.AddListener(OnEmotionShieldBtnClick);
			m_rightShieldCancelBtn.onClick.AddListener(OnShieldCancelBtnClick);
		}
		else
		{
			m_leftEmotionShieldBtn.OnClick.AddListener(OnEmotionShieldBtnClick);
			m_leftShieldCancelBtn.onClick.AddListener(OnShieldCancelBtnClick);
		}
		m_battlegroundPreviewButton.OnClick.AddListener(OnBattleGroundClick);
		m_battleFormationPreviewButton.onClick.AddListener(OnBattleFormationClick);
		m_assistPlayerButton.OnClick.AddListener(OnAssistMyClick);
		m_assistEnemyButton.OnClick.AddListener(OnAssistEnemyClick);
		m_assistAutoButton.OnClick.AddListener(OnAssistAutoClick);
		InitAssistInfo();
		InitReinforceUI();
	}

	public override void Clear()
	{
		base.Clear();
		EventOnBlueBan = null;
		EventOnBluePick = null;
		EventOnRedBan = null;
		EventOnRedPick = null;
		m_leftHeroUIDataList.Clear();
		m_rightHeroUIDataList.Clear();
		m_LeftHeroUIList.Clear();
		m_LeftPickUIList.Clear();
		m_RightHeroUIList.Clear();
		m_RightPickUIList.Clear();
		Debug.Log("[PeakArenaBanPickUIController]禁选界面销毁时清理");
	}

	public void Dispose()
	{
		for (int i = 0; i < m_leftHeroUIDataList.Count; i++)
		{
			m_leftHeroUIDataList.get_Item(i).heroData = null;
		}
		for (int j = 0; j < m_rightHeroUIDataList.Count; j++)
		{
			m_rightHeroUIDataList.get_Item(j).heroData = null;
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		if (p1)
		{
			string text;
			if (Singleton<PeakArenaManager>.Instance.isPlayback)
			{
				text = "ShowNew";
			}
			else
			{
				text = (IsShowRightPlayer() ? "Show" : "ShowWithoutRight");
			}
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, text, p3: false, p4: true);
			UIPlayingEffectInfo uIPlayingEffectInfo2 = (m_decideFirstHandCtrl ? m_decideFirstHandCtrl.GetUIPlayInfo(p1: true) : null);
			UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_mapRootState, "ShowAll");
			Debug.Log($"[PeakArenaBanPickUIController]GetUIProcess,showAnim={text},p2={uIPlayingEffectInfo2 != null}");
			if (uIPlayingEffectInfo2 == null)
			{
				return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo3);
			}
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2, uIPlayingEffectInfo3);
		}
		UIPlayingEffectInfo uIPlayingEffectInfo4 = new UIPlayingEffectInfo(m_rootStateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo4);
	}

	public void InitUI()
	{
		string text = (Singleton<PeakArenaManager>.Instance.isPlayback ? "ShowNew" : "Show");
		Debug.Log($"[PeakArenaBanPickUIController]InitUI,initAnim={text}");
		if (!m_rootStateCtrl.CheckCurrentUIState(text))
		{
			m_rootStateCtrl.SetToUIStateExtra(text, p2: true, p3: false);
			Debug.Log("[PeakArenaBanPickUIController]InitUI,初始化UI状态");
		}
		UpdateEmotionShieldInfo();
		ShowOrHideEmotionShieldUI(p1: false);
		InitAssistUI();
	}

	public void RefreshAll()
	{
		m_currStepOfLeftShowBannedHero = -2;
		m_currStepOfRightShowBannedHero = -2;
		RefreshMap();
		RefreshTimer();
		RefreshTwoPlayers();
		RefreshFirstHand();
		RefreshChatBtn();
		RefreshExitBtn();
		RefreshPlaybackBtnGroup();
		RefreshPauseResume();
		RefreshBottomTag();
		RefreshStage();
		RefreshReinforceInfo();
	}

	public void RefreshStage()
	{
		m_tempBlueBanList.Clear();
		m_tempBluePickList.Clear();
		m_tempRedBanList.Clear();
		m_tempRedPickList.Clear();
		RefreshTitle();
		RefreshOkBtn();
		RefreshOkBtnGrayState();
		RefreshPrevNextBtn();
		RefreshStageTip();
		RefreshOperateNotice();
		RefreshActor();
		RefreshHeroMask();
		RefreshBlueHero();
		RefreshRedHero();
		RefreshShowAdjustHeroResultBtn();
		RefreshAdjustHeroResultState();
		PlayOperateVoicePrompt();
		AssistInfoAutoRefresh();
	}

	public void RefreshStageOnActionDone(PeakArenaStage p1)
	{
		if (p1 == PeakArenaStage.AdjustHero)
		{
			Debug.Log("[PeakArenaBanPickUIController]RefreshStageOnActionDone,stage=AdjustHero");
			RefreshOkBtn();
			RefreshOkBtnGrayState();
			RefreshStageTip();
		}
	}

	public void RefreshMap()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		bool flag = currentProcess.currentStage >= PeakArenaStage.DecideFirstHand;
		m_mapRoot.SetActiveSafely(flag);
		if (flag)
		{
			GetMapInfo(currentProcess.battleSceneID, out var p, out var p2);
			m_mapNameTxt.text = p;
			if ((bool)m_mapImg)
			{
				m_mapImg.sprite = (string.IsNullOrEmpty(p2) ? null : AssetUtility.GetSprite(p2));
			}
		}
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			RefreshMapPos_Playback();
		}
		else
		{
			RefreshMapPos_RealTime();
		}
		Debug.Log($"[PeakArenaBanPickUIController]RefreshMap,isShowMap={flag}");
	}

	public void RefreshTimer()
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			RefreshTimer_Playback();
		}
		else
		{
			RefreshTimer_RealTime();
		}
	}

	public void RefreshFirstHand(bool p1 = false)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage > PeakArenaStage.DecideFirstHand)
		{
			bool flag = IsBlueOnLeft();
			if (currentProcess.firstHandPlayer == PeakArenaPlayerType.Blue)
			{
				if (flag)
				{
					m_leftPlayerFirstHandStateCtrl.SetToUIStateExtra("FirstHand", p2: false, p1);
					m_rightPlayerFirstHandStateCtrl.SetToUIStateExtra("SecondHand", p2: false, p1);
				}
				else
				{
					m_leftPlayerFirstHandStateCtrl.SetToUIStateExtra("SecondHand", p2: false, p1);
					m_rightPlayerFirstHandStateCtrl.SetToUIStateExtra("FirstHand", p2: false, p1);
				}
			}
			else if (flag)
			{
				m_leftPlayerFirstHandStateCtrl.SetToUIStateExtra("SecondHand", p2: false, p1);
				m_rightPlayerFirstHandStateCtrl.SetToUIStateExtra("FirstHand", p2: false, p1);
			}
			else
			{
				m_leftPlayerFirstHandStateCtrl.SetToUIStateExtra("FirstHand", p2: false, p1);
				m_rightPlayerFirstHandStateCtrl.SetToUIStateExtra("SecondHand", p2: false, p1);
			}
		}
		else
		{
			m_leftPlayerFirstHandStateCtrl.SetToUIStateExtra("None", p2: true, p3: false);
			m_rightPlayerFirstHandStateCtrl.SetToUIStateExtra("None", p2: true, p3: false);
		}
	}

	public void RefreshTwoPlayers()
	{
		RefreshLeftPlayer();
		RefreshRightPlayer();
		bool flag = IsShowRightPlayer();
		m_rightPlayerRootStateCtrl.SetActiveSafely(flag);
		m_rightPlayerPickHeroFrameGroup.SetActiveSafely(flag);
		m_rightPlayerTagRoot.SetActiveSafely(flag);
		m_leftPlayerPickHeroRoot.SetActiveSafely(flag);
		m_leftPlayerPickHeroFrameGroup.SetActiveSafely(flag);
		Debug.Log($"[PeakArenaBanPickUIController]RefreshTwoPlayers,isShowRightPlayer={flag}");
	}

	public void RefreshBluePlayer()
	{
		if (IsBlueOnLeft())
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
		if (IsBlueOnLeft())
		{
			RefreshRightPlayer();
		}
		else
		{
			RefreshLeftPlayer();
		}
	}

	public void RefreshBlueHero(bool p1 = true)
	{
		if (IsBlueOnLeft())
		{
			RefreshLeftHero(p1);
		}
		else
		{
			RefreshRightHero(p1);
		}
	}

	public void RefreshRedHero(bool p1 = true)
	{
		if (IsBlueOnLeft())
		{
			RefreshRightHero(p1);
		}
		else
		{
			RefreshLeftHero(p1);
		}
	}

	public void RefreshBlueSelectHero()
	{
		RefreshBlueHero(p1: false);
		RefreshOperateNotice(p1: false);
		RefreshOkBtnGrayState();
	}

	public void RefreshRedSelectHero()
	{
		RefreshRedHero(p1: false);
		RefreshOperateNotice(p1: false);
		RefreshOkBtnGrayState();
	}

	public void PlayOperateVoicePrompt()
	{
		if (!Singleton<PeakArenaManager>.Instance.isLoadingViewClosed)
		{
			return;
		}
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				PlayVoice("HO_1218_Voice_Line_Speech_1");
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				PlayVoice("HO_1144_Voice_Line_Victory_1");
			}
			else
			{
				PlayVoice("HO_1011_Voice_Line_Victory_2");
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				PlayVoice("HO_1218_Voice_Line_Victory_2");
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				PlayVoice("HO_1206_Voice_Line_Victory_2");
			}
			else
			{
				PlayVoice("HO_1011_Voice_Line_Victory_1");
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				PlayVoice("HO_1144_Voice_Line_Victory_1");
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				PlayVoice("HO_1218_Voice_Line_Speech_1");
			}
			else
			{
				PlayVoice("HO_1118_Voice_Line_Failure_1");
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				PlayVoice("HO_1206_Voice_Line_Victory_2");
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				PlayVoice("HO_1218_Voice_Line_Victory_2");
			}
			else
			{
				PlayVoice("HO_1118_Voice_Line_Victory_2");
			}
		}
	}

	public void ShowBannedHero(PeakArenaPlayerType p1, List<int> p2)
	{
		bool flag = IsBlueOnLeft();
		bool flag2 = false;
		float p3 = 2f;
		PeakArenaPlayerData peakArenaPlayerData = null;
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (p1 == PeakArenaPlayerType.Blue)
		{
			peakArenaPlayerData = currentProcess.m_redPlayer;
			flag2 = !flag;
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag2)
				{
					m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentBannedHero);
				}
				else
				{
					m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentBannedHero);
				}
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag2)
				{
					m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MyBannedHero);
				}
				else
				{
					m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MyBannedHero);
				}
			}
			else if (flag2)
			{
				m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RedBannedHero);
			}
			else
			{
				m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RedBannedHero);
			}
		}
		else
		{
			peakArenaPlayerData = currentProcess.m_bluePlayer;
			flag2 = flag;
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag2)
				{
					m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MyBannedHero);
				}
				else
				{
					m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MyBannedHero);
				}
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag2)
				{
					m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentBannedHero);
				}
				else
				{
					m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_OpponentBannedHero);
				}
			}
			else if (flag2)
			{
				m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BlueBannedHero);
			}
			else
			{
				m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_BlueBannedHero);
			}
		}
		if (flag2)
		{
			m_currStepOfLeftShowBannedHero = currentProcess.m_currentBanPickStep;
			int num = ((p2 != null) ? p2.Count : 0);
			m_leftPlayerBannedHeroStateCtrl.SetActiveSafely(p2: true);
			m_leftPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
			m_leftPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().StartTimer(p3, () =>
			{
				m_leftPlayerBannedHeroStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			});
			int i;
			for (i = 0; i < m_leftBannedHeroUIList.Length; i++)
			{
				m_leftBannedHeroUIList[i].SetActiveSafely(i < num);
				if (i < num)
				{
					PeakArenaHeroData p4 = peakArenaPlayerData.presentHeros.Find((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == p2.get_Item(i));
					m_leftBannedHeroUIList[i].RefreshBan(p4);
				}
			}
			return;
		}
		m_currStepOfRightShowBannedHero = currentProcess.m_currentBanPickStep;
		int num2 = ((p2 != null) ? p2.Count : 0);
		m_rightPlayerBannedHeroStateCtrl.SetActiveSafely(p2: true);
		m_rightPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		m_rightPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().StartTimer(p3, () =>
		{
			m_rightPlayerBannedHeroStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
		});
		int i2;
		for (i2 = 0; i2 < m_rightBannedHeroUIList.Length; i2++)
		{
			m_rightBannedHeroUIList[i2].SetActiveSafely(i2 < num2);
			if (i2 < num2)
			{
				PeakArenaHeroData p5 = peakArenaPlayerData.presentHeros.Find((PeakArenaHeroData peakArenaHeroData) => peakArenaHeroData.heroId == p2.get_Item(i2));
				m_rightBannedHeroUIList[i2].RefreshBan(p5);
			}
		}
	}

	public void ShowPickedHero(PeakArenaPlayerType p1, List<int> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		bool flag = IsBlueOnLeft();
		_ = Singleton<PeakArenaManager>.Instance.currentProcess;
		switch (p1)
		{
		case PeakArenaPlayerType.Blue:
		{
			if (flag)
			{
				PeakArenaPlayerData leftPlayer2 = GetLeftPlayer();
				for (int k = 0; k < m_LeftPickUIList.Count; k++)
				{
					if (k < leftPlayer2.chooseHeros.Count && p2.Contains(leftPlayer2.chooseHeros.get_Item(k)))
					{
						m_LeftPickUIList.get_Item(k).PlayPickShow();
					}
				}
				break;
			}
			PeakArenaPlayerData rightPlayer2 = GetRightPlayer();
			for (int l = 0; l < m_RightPickUIList.Count; l++)
			{
				if (l < rightPlayer2.chooseHeros.Count && p2.Contains(rightPlayer2.chooseHeros.get_Item(l)))
				{
					m_RightPickUIList.get_Item(l).PlayPickShow();
				}
			}
			break;
		}
		case PeakArenaPlayerType.Red:
		{
			if (flag)
			{
				PeakArenaPlayerData rightPlayer = GetRightPlayer();
				for (int i = 0; i < m_RightPickUIList.Count; i++)
				{
					if (i < rightPlayer.chooseHeros.Count && p2.Contains(rightPlayer.chooseHeros.get_Item(i)))
					{
						m_RightPickUIList.get_Item(i).PlayPickShow();
					}
				}
				break;
			}
			PeakArenaPlayerData leftPlayer = GetLeftPlayer();
			for (int j = 0; j < m_LeftPickUIList.Count; j++)
			{
				if (j < leftPlayer.chooseHeros.Count && p2.Contains(leftPlayer.chooseHeros.get_Item(j)))
				{
					m_LeftPickUIList.get_Item(j).PlayPickShow();
				}
			}
			break;
		}
		}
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
		bool flag = IsBlueOnLeft();
		if (currentProcess.m_bluePlayer.playerId == p1)
		{
			if (flag)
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
			if (flag)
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

	public void ShowAdjustHeroResult()
	{
		float p = Mathf.Max(1, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaAdjustHeroResultAutoShowTime));
		m_isBtnOnOfLeftShowAdjustHeroResult = true;
		m_isBtnOnOfRightShowAdjustHeroResult = true;
		RefreshShowAdjustHeroResultBtn();
		RefreshLeftAdjustHeroResult(p1: true, p);
		RefreshRightAdjustHeroResult(p1: true, p);
	}

	private void RefreshTitle()
	{
		IsBlueOnLeft();
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.None)
		{
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleReady);
		}
		else if (currentProcess.currentStage == PeakArenaStage.Matching)
		{
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleReady);
		}
		else if (currentProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleReady);
		}
		else if (currentProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleReady);
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleIAction);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleOpponentAction);
			}
			else
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleBlueAction);
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleIAction);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleOpponentAction);
			}
			else
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleBlueAction);
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleOpponentAction);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleIAction);
			}
			else
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleRedAction);
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleOpponentAction);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleIAction);
			}
			else
			{
				m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleRedAction);
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.BattleReady)
		{
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleReady);
		}
		else if (currentProcess.currentStage == PeakArenaStage.Battling)
		{
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TitleReady);
		}
	}

	public static void GetMapInfo(int p1, out string p2, out string p3)
	{
		p2 = string.Empty;
		p3 = string.Empty;
		BattleBase battleBase = (Singleton<BattleManager>.HasInstance ? Singleton<BattleManager>.Instance.mainBattle : null);
		if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby && battleBase != null)
		{
			ConfigDataPVPLobbyBattleSceneInfo configDataPVPLobbyBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleSceneInfo(p1);
			if (configDataPVPLobbyBattleSceneInfo != null)
			{
				p2 = configDataPVPLobbyBattleSceneInfo.MapName;
				p3 = configDataPVPLobbyBattleSceneInfo.MapImage;
			}
			else
			{
				p2 = "battleSceneID:" + p1;
			}
		}
		else
		{
			ConfigDataPeakArenaBattleInfo battleInfoByBattleSceneID = PeakArenaUtils.GetBattleInfoByBattleSceneID(p1);
			if (battleInfoByBattleSceneID != null)
			{
				p2 = battleInfoByBattleSceneID.MapName;
				p3 = battleInfoByBattleSceneID.MapImage;
			}
			else
			{
				p2 = "battleSceneID:" + p1;
			}
		}
	}

	private void RefreshBottomTag()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		bool flag = IsBlueOnLeft();
		if (currentProcess.myRole == PeakArenaRoleType.Blue)
		{
			if (flag)
			{
				m_leftPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagMyHero);
				m_rightPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagOpponentHero);
			}
			else
			{
				m_leftPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagOpponentHero);
				m_rightPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagMyHero);
			}
		}
		else if (currentProcess.myRole == PeakArenaRoleType.Red)
		{
			if (flag)
			{
				m_leftPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagOpponentHero);
				m_rightPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagMyHero);
			}
			else
			{
				m_leftPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagMyHero);
				m_rightPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagOpponentHero);
			}
		}
		else if (flag)
		{
			m_leftPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagBlueHero);
			m_rightPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagRedHero);
		}
		else
		{
			m_leftPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagRedHero);
			m_rightPlayerTagTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TagBlueHero);
		}
	}

	private void RefreshChatBtn()
	{
		bool p = !Singleton<PeakArenaManager>.Instance.isPlayback && Singleton<PeakArenaManager>.Instance.realTimeProcess.myRole != PeakArenaRoleType.Audience;
		m_chatBtn.enabled = p;
		EmptyImage component = m_chatBtn.gameObject.GetComponent<EmptyImage>();
		if ((bool)component)
		{
			component.enabled = p;
		}
		for (int i = 0; i < m_chatBtn.transform.childCount; i++)
		{
			m_chatBtn.transform.GetChild(i).SetActiveSafely(p);
		}
	}

	private void RefreshExitBtn()
	{
		bool p = !Singleton<PeakArenaManager>.Instance.isPlayback && Singleton<PeakArenaManager>.Instance.currentProcess.myRole == PeakArenaRoleType.Audience;
		m_exitBtn.enabled = p;
		EmptyImage component = m_exitBtn.gameObject.GetComponent<EmptyImage>();
		if ((bool)component)
		{
			component.enabled = p;
		}
		for (int i = 0; i < m_exitBtn.transform.childCount; i++)
		{
			m_exitBtn.transform.GetChild(i).SetActiveSafely(p);
		}
	}

	private void RefreshOkBtn(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_confirmStateCtrl.SetActiveSafely(p2: false);
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,active={false}");
			return;
		}
		m_confirmStateCtrl.SetActiveSafely(p2: true);
		bool flag = currentProcess.myRole == PeakArenaRoleType.Audience || (currentProcess.currentStage == PeakArenaStage.DecideFirstHand && ((currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.whoDecideFirstHand != PeakArenaPlayerType.Blue) || (currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.whoDecideFirstHand != PeakArenaPlayerType.Red))) || (currentProcess.currentStage == PeakArenaStage.AdjustHero && currentProcess.isActionDone) || (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Red) || (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Red) || (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Blue) || (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Blue) || currentProcess.currentStage >= PeakArenaStage.BattleReady;
		m_confirmStateCtrl.SetToUIStateExtra(flag ? "CoverClose" : "CoverOpen", !p1, p3: false);
		Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,active={true}, isClose={flag}");
		if ((bool)m_confirmStateCtrl)
		{
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,m_confirmStateCtrl activeSelf={m_confirmStateCtrl.gameObject.activeSelf}");
		}
		if ((bool)m_bottomRootStateCtrl)
		{
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,bottomRoot Pos={m_bottomRootStateCtrl.transform.localPosition}");
		}
		if (((currentProcess.prevStage == PeakArenaStage.BluePlayerBanHero || currentProcess.prevStage == PeakArenaStage.BluePlayerChooseHero) && (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero || currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)) || ((currentProcess.prevStage == PeakArenaStage.RedPlayerBanHero || currentProcess.prevStage == PeakArenaStage.RedPlayerChooseHero) && (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero || currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)))
		{
			m_bottomRootStateCtrl.SetToUIStateExtra("UP");
			Debug.Log("[PeakArenaBanPickUIController]RefreshOkBtn,needPlayDownUp");
		}
	}

	private void RefreshOkBtnGrayState()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_okBtnStateCtrl.SetToUIStateExtra("Active", p2: false, p3: false);
			Debug.Log("[PeakArenaBanPickUIController]RefreshOkBtnGrayState,set active");
		}
		else
		{
			bool flag = (currentProcess.currentStage == PeakArenaStage.DecideFirstHand && ((currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Blue) || (currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Red))) || (currentProcess.currentStage == PeakArenaStage.AdjustHero && (currentProcess.myRole == PeakArenaRoleType.Blue || currentProcess.myRole == PeakArenaRoleType.Red) && !currentProcess.isActionDone) || (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Blue && m_tempBlueBanList.Count == currentProcess.currentStepBanNum) || (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Blue && m_tempBluePickList.Count == currentProcess.currentStepPickNum) || (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Red && m_tempRedBanList.Count == currentProcess.currentStepBanNum) || (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Red && m_tempRedPickList.Count == currentProcess.currentStepPickNum);
			m_okBtnStateCtrl.SetToUIStateExtra(flag ? "Active" : "Inactive", p2: false, p3: false);
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtnGrayState,canConfirm={flag}");
		}
	}

	private void RefreshShowAdjustHeroResultBtn()
	{
		bool flag = IsBlueOnLeft();
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			bool flag2 = currentProcess.winRule == PeakArenaWinRule.ThreeRound && currentProcess.currentRound > 1 && currentProcess.currentStage >= PeakArenaStage.AdjustHero;
			bool flag3 = flag2 && currentProcess.currentStage > PeakArenaStage.AdjustHero;
			m_adjustHeroResultRoot.SetActiveSafely(flag2);
			m_leftShowAdjustHeroResultBtn.SetActiveSafely(flag3);
			m_rightShowAdjustHeroResultBtn.SetActiveSafely(flag3);
			if (flag3)
			{
				m_leftShowAdjustHeroResultBtnStateCtrl.SetToUIStateExtra(m_isBtnOnOfLeftShowAdjustHeroResult ? "Activate" : "Normal", p2: true, p3: false);
				m_rightShowAdjustHeroResultBtnStateCtrl.SetToUIStateExtra(m_isBtnOnOfRightShowAdjustHeroResult ? "Activate" : "Normal", p2: true, p3: false);
			}
			return;
		}
		bool flag4 = currentProcess.winRule == PeakArenaWinRule.ThreeRound && currentProcess.currentRound > 1 && currentProcess.currentStage > PeakArenaStage.AdjustHero;
		if (flag4)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Audience || ((currentProcess.myRole == PeakArenaRoleType.Red) & flag))
			{
				_ = 1;
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				_ = !flag;
			}
			else
				_ = 0;
		}
		else
			_ = 0;
		if (flag4)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Audience || ((currentProcess.myRole == PeakArenaRoleType.Blue) & flag))
			{
				_ = 1;
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				_ = !flag;
			}
			else
				_ = 0;
		}
		else
			_ = 0;
		m_adjustHeroResultRoot.SetActiveSafely(flag4);
		m_leftShowAdjustHeroResultBtn.SetActiveSafely(flag4);
		m_rightShowAdjustHeroResultBtn.SetActiveSafely(flag4);
		if (flag4)
		{
			m_leftShowAdjustHeroResultBtnStateCtrl.SetToUIStateExtra(m_isBtnOnOfLeftShowAdjustHeroResult ? "Activate" : "Normal", p2: true, p3: false);
			m_rightShowAdjustHeroResultBtnStateCtrl.SetToUIStateExtra(m_isBtnOnOfRightShowAdjustHeroResult ? "Activate" : "Normal", p2: true, p3: false);
		}
	}

	private void RefreshActor()
	{
		bool flag = IsBlueOnLeft();
		string text = "Action";
		string text2 = "Prepare";
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
		{
			m_leftPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text : text2, p2: false, p3: false);
			m_rightPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text2 : text, p2: false, p3: false);
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
		{
			m_leftPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text : text2, p2: false, p3: false);
			m_rightPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text2 : text, p2: false, p3: false);
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			m_leftPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text2 : text, p2: false, p3: false);
			m_rightPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text : text2, p2: false, p3: false);
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
		{
			m_leftPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text2 : text, p2: false, p3: false);
			m_rightPlayerHeadStateCtrl.SetToUIStateExtra(flag ? text : text2, p2: false, p3: false);
		}
		else
		{
			m_leftPlayerHeadStateCtrl.SetToUIStateExtra(text2, p2: false, p3: false);
			m_rightPlayerHeadStateCtrl.SetToUIStateExtra(text2, p2: false, p3: false);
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

	private void RefreshBannedHeroShowState()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage <= PeakArenaStage.AdjustHero || currentProcess.m_currentBanPickStep != m_currStepOfLeftShowBannedHero)
		{
			m_leftPlayerBannedHeroStateCtrl.SetActiveSafely(p2: false);
		}
		if (currentProcess.currentStage <= PeakArenaStage.AdjustHero || currentProcess.m_currentBanPickStep != m_currStepOfRightShowBannedHero)
		{
			m_rightPlayerBannedHeroStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private void RefreshHeroMask()
	{
		RefreshBannedHeroShowState();
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			RefreshHeroMask_Playback();
		}
		else
		{
			RefreshHeroMask_RealTime();
		}
	}

	private void RefreshLeftPlayer()
	{
		PeakArenaPlayerData leftPlayer = GetLeftPlayer();
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (!Singleton<PeakArenaManager>.Instance.isComparePractice && !Singleton<PeakArenaManager>.Instance.isPlayback && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby && currentProcess.winRule == PeakArenaWinRule.SingleRound && ((leftPlayer.playerType == PeakArenaPlayerType.Blue && currentProcess.myRole == PeakArenaRoleType.Red) || (leftPlayer.playerType == PeakArenaPlayerType.Red && currentProcess.myRole == PeakArenaRoleType.Blue)))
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
			if (leftPlayer.playerInfo != null)
			{
				m_leftPlayerNameTxt.text = leftPlayer.playerInfo.Name;
				m_leftPlayerHeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(leftPlayer.playerInfo.HeadIcon, leftPlayer.playerInfo.BattleShowIcon));
				m_leftPlayerLevelTxt.text = leftPlayer.playerInfo.Level.ToString();
			}
			else
			{
				Debug.LogError("[PeakArenaBanPickUIController]左侧玩家信息为null");
			}
		}
		if (currentProcess.winRule == PeakArenaWinRule.ThreeRound)
		{
			m_leftPlayerWinRoot.SetActiveSafely(p2: true);
			m_leftPlayerWin1StateCtrl.SetToUIStateExtra((leftPlayer.winNum >= 1) ? "Active" : "Inactive", p2: true, p3: false);
			m_leftPlayerWin2StateCtrl.SetToUIStateExtra((leftPlayer.winNum >= 2) ? "Active" : "Inactive", p2: true, p3: false);
		}
		else
		{
			m_leftPlayerWinRoot.SetActiveSafely(p2: false);
		}
	}

	private void RefreshRightPlayer()
	{
		PeakArenaPlayerData rightPlayer = GetRightPlayer();
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (!Singleton<PeakArenaManager>.Instance.isComparePractice && !Singleton<PeakArenaManager>.Instance.isPlayback && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby && currentProcess.winRule == PeakArenaWinRule.SingleRound && ((rightPlayer.playerType == PeakArenaPlayerType.Blue && currentProcess.myRole == PeakArenaRoleType.Red) || (rightPlayer.playerType == PeakArenaPlayerType.Red && currentProcess.myRole == PeakArenaRoleType.Blue)))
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
			if (rightPlayer.playerInfo != null)
			{
				m_rightPlayerNameTxt.text = rightPlayer.playerInfo.Name;
				m_rightPlayerHeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(rightPlayer.playerInfo.HeadIcon, rightPlayer.playerInfo.BattleShowIcon));
				m_rightPlayerLevelTxt.text = rightPlayer.playerInfo.Level.ToString();
			}
			else
			{
				Debug.LogError("[PeakArenaBanPickUIController]右侧玩家信息为null");
			}
		}
		if (currentProcess.winRule == PeakArenaWinRule.ThreeRound)
		{
			m_rightPlayerWinRoot.SetActiveSafely(p2: true);
			m_rightPlayerWin1StateCtrl.SetToUIStateExtra((rightPlayer.winNum >= 1) ? "Active" : "Inactive", p2: true, p3: false);
			m_rightPlayerWin2StateCtrl.SetToUIStateExtra((rightPlayer.winNum >= 2) ? "Active" : "Inactive", p2: true, p3: false);
		}
		else
		{
			m_rightPlayerWinRoot.SetActiveSafely(p2: false);
		}
	}

	private void RefreshLeftHero(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		PeakArenaPlayerData leftPlayer = GetLeftPlayer();
		PeakArenaPlayerData rightPlayer = GetRightPlayer();
		bool flag = IsBlueOnLeft();
		List<int> list = (flag ? m_tempRedBanList : m_tempBlueBanList);
		List<int> list2 = (flag ? m_tempBluePickList : m_tempRedPickList);
		if (flag && currentProcess.myRole == PeakArenaRoleType.Red)
		{
			_ = 1;
		}
		else if (!flag)
		{
			_ = currentProcess.myRole == PeakArenaRoleType.Blue;
		}
		else
			_ = 0;
		bool flag2 = (flag && currentProcess.myRole == PeakArenaRoleType.Blue) || (!flag && currentProcess.myRole == PeakArenaRoleType.Red);
		bool flag3 = (flag && currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero) || (!flag && currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero);
		bool flag4 = (flag && currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero) || (!flag && currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero);
		for (int i = 0; i < m_leftHeroUIDataList.Count; i++)
		{
			PeakArenaHeroUIData peakArenaHeroUIData = m_leftHeroUIDataList.get_Item(i);
			if (p1)
			{
				if (i < leftPlayer.presentHeros.Count)
				{
					peakArenaHeroUIData.heroData = leftPlayer.presentHeros.get_Item(i);
				}
				else
				{
					peakArenaHeroUIData.heroData = null;
				}
			}
			if (peakArenaHeroUIData.heroData != null)
			{
				PeakArenaHeroData heroData = peakArenaHeroUIData.heroData;
				peakArenaHeroUIData.isBanned = rightPlayer.banOpponent.Contains(heroData.heroId);
				peakArenaHeroUIData.isTempBanned = list.Contains(heroData.heroId);
				peakArenaHeroUIData.isPicked = leftPlayer.chooseHeros.Contains(heroData.heroId);
				peakArenaHeroUIData.isTempPicked = list2.Contains(heroData.heroId);
				peakArenaHeroUIData.isUIShowVocation = flag2;
				peakArenaHeroUIData.isUIShowBanned = (flag4 ? peakArenaHeroUIData.isBanned : (peakArenaHeroUIData.isBanned || peakArenaHeroUIData.isTempBanned));
				peakArenaHeroUIData.isUIShowPicked = (flag3 ? peakArenaHeroUIData.isPicked : (peakArenaHeroUIData.isPicked || peakArenaHeroUIData.isTempPicked));
				peakArenaHeroUIData.isUIShowPickSelect = flag3 && peakArenaHeroUIData.isTempPicked;
				peakArenaHeroUIData.isUIShowBanSelect = flag4 && peakArenaHeroUIData.isTempBanned;
			}
		}
		if (leftPlayer.presentHeros.Count != PeakArenaDefine.TeamHeroNum)
		{
			Debug.LogErrorFormat("[PeakArenaBanPickUIController]左侧队伍人数错误，HeroCount={0}", leftPlayer.presentHeros.Count);
		}
		if (p1)
		{
			m_leftHeroUIDataList.Sort(HeroUIDataSortor);
		}
		for (int j = 0; j < m_LeftHeroUIList.Count; j++)
		{
			if (flag)
			{
				m_LeftHeroUIList.get_Item(j).EventOnHeroClick = OnBlueHeroClick;
			}
			else
			{
				m_LeftHeroUIList.get_Item(j).EventOnHeroClick = OnRedHeroClick;
			}
			if (j < m_leftHeroUIDataList.Count && m_leftHeroUIDataList.get_Item(j).heroData != null)
			{
				m_LeftHeroUIList.get_Item(j).RefreshHero(m_leftHeroUIDataList.get_Item(j));
				m_LeftHeroUIList.get_Item(j).SetActiveSafely(p2: true);
			}
			else
			{
				m_LeftHeroUIList.get_Item(j).SetActiveSafely(p2: false);
			}
		}
		int k;
		for (k = 0; k < m_LeftPickUIList.Count; k++)
		{
			if (flag)
			{
				m_LeftPickUIList.get_Item(k).EventOnHeroClick = OnBluePickClick;
			}
			else
			{
				m_LeftPickUIList.get_Item(k).EventOnHeroClick = OnRedPickClick;
			}
			if (k < leftPlayer.chooseHeros.Count)
			{
				PeakArenaHeroData peakArenaHeroData = leftPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == leftPlayer.chooseHeros.get_Item(k));
				m_LeftPickUIList.get_Item(k).RefreshPick(peakArenaHeroData, p2: false, flag2);
				if (peakArenaHeroData != null)
				{
					if (!m_heroAssistDict.ContainsKey(peakArenaHeroData.heroId))
					{
						m_heroAssistDict.set_Item(peakArenaHeroData.heroId, peakArenaHeroData.battleAssistId);
					}
				}
				else
				{
					Debug.LogError("[PeakArenaBanPickUIController]左方英雄错误" + leftPlayer.chooseHeros.get_Item(k));
				}
			}
			else if (k < leftPlayer.chooseHeros.Count + list2.Count)
			{
				int hid = list2.get_Item(k - leftPlayer.chooseHeros.Count);
				PeakArenaHeroData peakArenaHeroData2 = leftPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == hid);
				m_LeftPickUIList.get_Item(k).RefreshPick(peakArenaHeroData2, p2: false, flag2);
				if (peakArenaHeroData2 == null)
				{
					Debug.LogError("[PeakArenaBanPickUIController]左方英雄错误" + leftPlayer.chooseHeros.get_Item(k));
				}
			}
			else
			{
				bool p2 = (flag && currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && k < leftPlayer.chooseHeros.Count + currentProcess.currentStepPickNum) || (!flag && currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && k < leftPlayer.chooseHeros.Count + currentProcess.currentStepPickNum);
				m_LeftPickUIList.get_Item(k).RefreshPick(null, p2, flag2);
			}
		}
		RefreshAssistInfo(p1: true);
		RefreshAssistPanel(p1: true);
	}

	private void RefreshRightHero(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		PeakArenaPlayerData leftPlayer = GetLeftPlayer();
		PeakArenaPlayerData rightPlayer = GetRightPlayer();
		bool flag = IsBlueOnLeft();
		List<int> list = (flag ? m_tempBlueBanList : m_tempRedBanList);
		List<int> list2 = (flag ? m_tempRedPickList : m_tempBluePickList);
		if (flag && currentProcess.myRole == PeakArenaRoleType.Blue)
		{
			_ = 1;
		}
		else if (!flag)
		{
			_ = currentProcess.myRole == PeakArenaRoleType.Red;
		}
		else
			_ = 0;
		bool flag2 = (flag && currentProcess.myRole == PeakArenaRoleType.Red) || (!flag && currentProcess.myRole == PeakArenaRoleType.Blue);
		bool flag3 = (!flag && currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero) || (flag && currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero);
		bool flag4 = (!flag && currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero) || (flag && currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero);
		for (int i = 0; i < m_rightHeroUIDataList.Count; i++)
		{
			PeakArenaHeroUIData peakArenaHeroUIData = m_rightHeroUIDataList.get_Item(i);
			if (p1)
			{
				if (i < rightPlayer.presentHeros.Count)
				{
					peakArenaHeroUIData.heroData = rightPlayer.presentHeros.get_Item(i);
				}
				else
				{
					peakArenaHeroUIData.heroData = null;
				}
			}
			if (peakArenaHeroUIData.heroData != null)
			{
				PeakArenaHeroData heroData = peakArenaHeroUIData.heroData;
				peakArenaHeroUIData.isBanned = leftPlayer.banOpponent.Contains(heroData.heroId);
				peakArenaHeroUIData.isTempBanned = list.Contains(heroData.heroId);
				peakArenaHeroUIData.isPicked = rightPlayer.chooseHeros.Contains(heroData.heroId);
				peakArenaHeroUIData.isTempPicked = list2.Contains(heroData.heroId);
				peakArenaHeroUIData.isUIShowVocation = flag2;
				peakArenaHeroUIData.isUIShowBanned = (flag4 ? peakArenaHeroUIData.isBanned : (peakArenaHeroUIData.isBanned || peakArenaHeroUIData.isTempBanned));
				peakArenaHeroUIData.isUIShowPicked = (flag3 ? peakArenaHeroUIData.isPicked : (peakArenaHeroUIData.isPicked || peakArenaHeroUIData.isTempPicked));
				peakArenaHeroUIData.isUIShowPickSelect = flag3 && peakArenaHeroUIData.isTempPicked;
				peakArenaHeroUIData.isUIShowBanSelect = flag4 && peakArenaHeroUIData.isTempBanned;
			}
		}
		if (rightPlayer.presentHeros.Count != PeakArenaDefine.TeamHeroNum)
		{
			Debug.LogErrorFormat("[PeakArenaBanPickUIController]右侧队伍人数错误，HeroCount={0}", rightPlayer.presentHeros.Count);
		}
		if (p1)
		{
			m_rightHeroUIDataList.Sort(HeroUIDataSortor);
		}
		for (int j = 0; j < m_RightHeroUIList.Count; j++)
		{
			if (flag)
			{
				m_RightHeroUIList.get_Item(j).EventOnHeroClick = OnRedHeroClick;
			}
			else
			{
				m_RightHeroUIList.get_Item(j).EventOnHeroClick = OnBlueHeroClick;
			}
			if (j < m_rightHeroUIDataList.Count && m_rightHeroUIDataList.get_Item(j).heroData != null)
			{
				m_RightHeroUIList.get_Item(j).RefreshHero(m_rightHeroUIDataList.get_Item(j));
				m_RightHeroUIList.get_Item(j).SetActiveSafely(p2: true);
			}
			else
			{
				m_RightHeroUIList.get_Item(j).SetActiveSafely(p2: false);
			}
		}
		int k;
		for (k = 0; k < m_RightPickUIList.Count; k++)
		{
			if (flag)
			{
				m_RightPickUIList.get_Item(k).EventOnHeroClick = OnRedPickClick;
			}
			else
			{
				m_RightPickUIList.get_Item(k).EventOnHeroClick = OnBluePickClick;
			}
			if (k < rightPlayer.chooseHeros.Count)
			{
				PeakArenaHeroData peakArenaHeroData = rightPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == rightPlayer.chooseHeros.get_Item(k));
				m_RightPickUIList.get_Item(k).RefreshPick(peakArenaHeroData, p2: false, flag2);
				if (peakArenaHeroData != null)
				{
					if (!m_heroAssistDict.ContainsKey(peakArenaHeroData.heroId))
					{
						m_heroAssistDict.set_Item(peakArenaHeroData.heroId, peakArenaHeroData.battleAssistId);
					}
				}
				else
				{
					Debug.LogError("[PeakArenaBanPickUIController]右方英雄错误" + rightPlayer.chooseHeros.get_Item(k));
				}
			}
			else if (k < rightPlayer.chooseHeros.Count + list2.Count)
			{
				int hid = list2.get_Item(k - rightPlayer.chooseHeros.Count);
				PeakArenaHeroData peakArenaHeroData2 = rightPlayer.presentHeros.Find((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == hid);
				m_RightPickUIList.get_Item(k).RefreshPick(peakArenaHeroData2, p2: false, flag2);
				if (peakArenaHeroData2 == null)
				{
					Debug.LogError("[PeakArenaBanPickUIController]右方英雄错误" + rightPlayer.chooseHeros.get_Item(k));
				}
			}
			else
			{
				bool p2 = (flag && currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && k < rightPlayer.chooseHeros.Count + currentProcess.currentStepPickNum) || (!flag && currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && k < rightPlayer.chooseHeros.Count + currentProcess.currentStepPickNum);
				m_RightPickUIList.get_Item(k).RefreshPick(null, p2, flag2);
			}
		}
		RefreshAssistInfo(p1: false);
		RefreshAssistPanel(p1: false);
	}

	private void RefreshAdjustHeroResultState()
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			RefreshAdjustHeroResultState_Playback();
		}
		else
		{
			RefreshAdjustHeroResultState_RealTime();
		}
	}

	private void RefreshLeftAdjustHeroResult(bool p1, float p2 = 0f)
	{
		if (p1)
		{
			PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
			PeakArenaPlayerData leftPlayer = GetLeftPlayer();
			bool flag = IsBlueOnLeft();
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag)
				{
					m_leftAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IAdjustHeroResult);
				}
				else
				{
					m_leftAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentAdjustHeroResult);
				}
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag)
				{
					m_leftAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentAdjustHeroResult);
				}
				else
				{
					m_leftAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IAdjustHeroResult);
				}
			}
			else if (flag)
			{
				m_leftAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_BlueAdjustHeroResult);
			}
			else
			{
				m_leftAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_RedAdjustHeroResult);
			}
			int num = leftPlayer.changeInHeros.Count + leftPlayer.changeOutHeros.Count - m_LeftAdjustUIList.Count;
			for (int i = 0; i < num; i++)
			{
				PeakArenaHeroUIController item = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(UnityEngine.Object.Instantiate(m_adjustResultHeroPrefab, m_leftAdjustRootStateCtrl.transform));
				m_LeftAdjustUIList.Add(item);
			}
			for (int j = 0; j < m_LeftAdjustUIList.Count; j++)
			{
				PeakArenaHeroData value = null;
				PeakArenaHeroUIController peakArenaHeroUIController = m_LeftAdjustUIList.get_Item(j);
				if (j < leftPlayer.changeInHeros.Count)
				{
					leftPlayer.allHeroDic.TryGetValue(leftPlayer.changeInHeros.get_Item(j), out value);
					if (peakArenaHeroUIController.transform.parent != m_leftChangeInRoot.transform)
					{
						peakArenaHeroUIController.transform.SetParent(m_leftChangeInRoot.transform);
					}
					peakArenaHeroUIController.transform.SetAsLastSibling();
					peakArenaHeroUIController.RefreshAdjust(value);
				}
				else if (j < leftPlayer.changeInHeros.Count + leftPlayer.changeOutHeros.Count)
				{
					leftPlayer.allHeroDic.TryGetValue(leftPlayer.changeOutHeros.get_Item(j - leftPlayer.changeInHeros.Count), out value);
					if (peakArenaHeroUIController.transform.parent != m_leftChangeOutRoot.transform)
					{
						peakArenaHeroUIController.transform.SetParent(m_leftChangeOutRoot.transform);
					}
					peakArenaHeroUIController.transform.SetAsLastSibling();
					peakArenaHeroUIController.RefreshAdjust(value);
				}
				else
				{
					peakArenaHeroUIController.RefreshAdjust(value);
				}
			}
			if (p2 > 0f)
			{
				m_leftAdjustRootStateCtrl.GetComponent<PeakArenaUITimer>().StartTimer(p2, () =>
				{
					m_isBtnOnOfLeftShowAdjustHeroResult = true;
					OnLeftShowAdjustHeroResultBtnClick(null);
				});
			}
			else
			{
				m_leftAdjustRootStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
			}
			m_leftAdjustRootStateCtrl.SetActiveSafely(p2: true);
			m_leftAdjustRootStateCtrl.SetToUIStateExtra("Show");
		}
		else
		{
			m_leftAdjustRootStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private void RefreshRightAdjustHeroResult(bool p1, float p2 = 0f)
	{
		if (p1)
		{
			PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
			PeakArenaPlayerData rightPlayer = GetRightPlayer();
			bool flag = IsBlueOnLeft();
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag)
				{
					m_rightAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentAdjustHeroResult);
				}
				else
				{
					m_rightAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IAdjustHeroResult);
				}
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag)
				{
					m_rightAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IAdjustHeroResult);
				}
				else
				{
					m_rightAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentAdjustHeroResult);
				}
			}
			else if (flag)
			{
				m_rightAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_RedAdjustHeroResult);
			}
			else
			{
				m_rightAdjustTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_BlueAdjustHeroResult);
			}
			int num = rightPlayer.changeInHeros.Count + rightPlayer.changeOutHeros.Count - m_RightAdjustUIList.Count;
			for (int i = 0; i < num; i++)
			{
				PeakArenaHeroUIController item = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(UnityEngine.Object.Instantiate(m_adjustResultHeroPrefab, m_rightAdjustRootStateCtrl.transform));
				m_RightAdjustUIList.Add(item);
			}
			for (int j = 0; j < m_RightAdjustUIList.Count; j++)
			{
				PeakArenaHeroData value = null;
				PeakArenaHeroUIController peakArenaHeroUIController = m_RightAdjustUIList.get_Item(j);
				if (j < rightPlayer.changeInHeros.Count)
				{
					rightPlayer.allHeroDic.TryGetValue(rightPlayer.changeInHeros.get_Item(j), out value);
					if (peakArenaHeroUIController.transform.parent != m_rightChangeInRoot.transform)
					{
						peakArenaHeroUIController.transform.SetParent(m_rightChangeInRoot.transform);
					}
					peakArenaHeroUIController.transform.SetAsLastSibling();
					peakArenaHeroUIController.RefreshAdjust(value);
				}
				else if (j < rightPlayer.changeInHeros.Count + rightPlayer.changeOutHeros.Count)
				{
					rightPlayer.allHeroDic.TryGetValue(rightPlayer.changeOutHeros.get_Item(j - rightPlayer.changeInHeros.Count), out value);
					if (peakArenaHeroUIController.transform.parent != m_rightChangeOutRoot.transform)
					{
						peakArenaHeroUIController.transform.SetParent(m_rightChangeOutRoot.transform);
					}
					peakArenaHeroUIController.transform.SetAsLastSibling();
					peakArenaHeroUIController.RefreshAdjust(value);
				}
				else
				{
					peakArenaHeroUIController.RefreshAdjust(value);
				}
			}
			if (p2 > 0f)
			{
				m_rightAdjustRootStateCtrl.GetComponent<PeakArenaUITimer>().StartTimer(p2, () =>
				{
					m_isBtnOnOfRightShowAdjustHeroResult = true;
					OnRightShowAdjustHeroResultBtnClick(null);
				});
			}
			else
			{
				m_rightAdjustRootStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
			}
			m_rightAdjustRootStateCtrl.SetActiveSafely(p2: true);
			m_rightAdjustRootStateCtrl.SetToUIStateExtra("Show");
		}
		else
		{
			m_rightAdjustRootStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private void OnOkBtnClick(UIControllerBase p1)
	{
		Debug.Log("[PeakArenaBanPickUIController]点击确定按钮");
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			OnOkBtnClick_Playback();
		}
		else
		{
			OnOkBtnClick_RealTime();
		}
	}

	private void OnBlueHeroClick(int p1)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			OnBlueHeroClick_Playback(p1);
		}
		else
		{
			OnBlueHeroClick_RealTime(p1);
		}
	}

	private void OnBluePickClick(int p1)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			OnBluePickClick_Playback(p1);
		}
		else
		{
			OnBluePickClick_RealTime(p1);
		}
	}

	private void OnRedHeroClick(int p1)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			OnRedHeroClick_Playback(p1);
		}
		else
		{
			OnRedHeroClick_RealTime(p1);
		}
	}

	private void OnRedPickClick(int p1)
	{
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			OnRedPickClick_Playback(p1);
		}
		else
		{
			OnRedPickClick_RealTime(p1);
		}
	}

	private void OnLeftShowAdjustHeroResultBtnClick(UIControllerBase p1)
	{
		if (m_isBtnOnOfLeftShowAdjustHeroResult)
		{
			m_isBtnOnOfLeftShowAdjustHeroResult = false;
			RefreshShowAdjustHeroResultBtn();
			RefreshLeftAdjustHeroResult(p1: false);
		}
		else
		{
			m_isBtnOnOfLeftShowAdjustHeroResult = true;
			RefreshShowAdjustHeroResultBtn();
			RefreshLeftAdjustHeroResult(p1: true, -1f);
		}
	}

	private void OnRightShowAdjustHeroResultBtnClick(UIControllerBase p1)
	{
		if (m_isBtnOnOfRightShowAdjustHeroResult)
		{
			m_isBtnOnOfRightShowAdjustHeroResult = false;
			RefreshShowAdjustHeroResultBtn();
			RefreshRightAdjustHeroResult(p1: false);
		}
		else
		{
			m_isBtnOnOfRightShowAdjustHeroResult = true;
			RefreshShowAdjustHeroResultBtn();
			RefreshRightAdjustHeroResult(p1: true, -1f);
		}
	}

	private void CreateHeroUI()
	{
		m_leftHeroUIDataList.Clear();
		m_rightHeroUIDataList.Clear();
		m_LeftHeroUIList.Clear();
		m_LeftPickUIList.Clear();
		m_RightHeroUIList.Clear();
		m_RightPickUIList.Clear();
		for (int i = 0; i < PeakArenaDefine.TeamHeroNum; i++)
		{
			PeakArenaHeroUIController item = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(UnityEngine.Object.Instantiate(m_leftPlayerHeroPrefab, m_leftPlayerHeroRoot));
			m_LeftHeroUIList.Add(item);
			m_leftHeroUIDataList.Add(new PeakArenaHeroUIData());
			PeakArenaHeroUIController item2 = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(UnityEngine.Object.Instantiate(m_rightPlayerHeroPrefab, m_rightPlayerHeroRoot));
			m_RightHeroUIList.Add(item2);
			m_rightHeroUIDataList.Add(new PeakArenaHeroUIData());
		}
		m_leftPlayerHeroPrefab.SetActive(value: false);
		m_rightPlayerHeroPrefab.SetActive(value: false);
		InitLeftPickHero(m_leftPlayerPickHero1);
		InitLeftPickHero(m_leftPlayerPickHero2);
		InitLeftPickHero(m_leftPlayerPickHero3);
		InitLeftPickHero(m_leftPlayerPickHero4);
		InitLeftPickHero(m_leftPlayerPickHero5);
		InitRightPickHero(m_rightPlayerPickHero1);
		InitRightPickHero(m_rightPlayerPickHero2);
		InitRightPickHero(m_rightPlayerPickHero3);
		InitRightPickHero(m_rightPlayerPickHero4);
		InitRightPickHero(m_rightPlayerPickHero5);
		m_leftPlayerBannedHeroStateCtrl.gameObject.AddComponent<PeakArenaUITimer>();
		GameObject gameObject = m_leftPlayerBannedHeroGroupRoot.GetChild(0).gameObject;
		GameObject p = UnityEngine.Object.Instantiate(gameObject, m_leftPlayerBannedHeroGroupRoot);
		m_leftBannedHeroUIList[0] = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(gameObject);
		m_leftBannedHeroUIList[1] = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(p);
		m_rightPlayerBannedHeroStateCtrl.gameObject.AddComponent<PeakArenaUITimer>();
		GameObject gameObject2 = m_rightPlayerBannedHeroGroupRoot.GetChild(0).gameObject;
		GameObject p2 = UnityEngine.Object.Instantiate(gameObject2, m_rightPlayerBannedHeroGroupRoot);
		m_rightBannedHeroUIList[0] = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(gameObject2);
		m_rightBannedHeroUIList[1] = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(p2);
		m_leftAdjustRootStateCtrl.gameObject.AddComponent<PeakArenaUITimer>();
		m_rightAdjustRootStateCtrl.gameObject.AddComponent<PeakArenaUITimer>();
		m_adjustResultHeroPrefab.SetActiveSafely(p2: false);
		m_adjustResultHeroPrefab2.SetActiveSafely(p2: false);
	}

	private void InitLeftPickHero(GameObject p1)
	{
		p1.SetActiveSafely(p2: true);
		m_LeftPickUIList.Add(GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(p1));
	}

	private void InitRightPickHero(GameObject p1)
	{
		p1.SetActiveSafely(p2: true);
		m_RightPickUIList.Add(GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(p1));
	}

	private bool IsBlueOnLeft()
	{
		return Singleton<PeakArenaManager>.Instance.currentProcess.m_redPlayer.playerId != myUserId;
	}

	private PeakArenaPlayerData GetLeftPlayer()
	{
		if (!IsBlueOnLeft())
		{
			return Singleton<PeakArenaManager>.Instance.currentProcess.m_redPlayer;
		}
		return Singleton<PeakArenaManager>.Instance.currentProcess.m_bluePlayer;
	}

	private PeakArenaPlayerData GetRightPlayer()
	{
		if (!IsBlueOnLeft())
		{
			return Singleton<PeakArenaManager>.Instance.currentProcess.m_bluePlayer;
		}
		return Singleton<PeakArenaManager>.Instance.currentProcess.m_redPlayer;
	}

	private int HeroUIDataSortor(PeakArenaHeroUIData p1, PeakArenaHeroUIData p2)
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
		return p1.heroData.heroId - p2.heroData.heroId;
	}

	private int GetSortLayer(PeakArenaHeroUIData p1)
	{
		if (p1.isPicked)
		{
			return 0;
		}
		if (p1.isBanned)
		{
			return 2;
		}
		return 1;
	}

	private int HeroDataSortByPower(PeakArenaHeroData p1, PeakArenaHeroData p2)
	{
		if (p2.charInfo == null)
		{
			return -1;
		}
		if (p1.charInfo == null)
		{
			return 1;
		}
		return p2.charInfo.m_battlePower - p1.charInfo.m_battlePower;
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

	private void PlayVoice(string p1)
	{
	}

	private int GetAssistId(int p1)
	{
		int value = 0;
		if (m_heroAssistDict.TryGetValue(p1, out value))
		{
			return value;
		}
		value = CharacterUtil.GetBattleAssistByCharId(p1);
		if (value > 0)
		{
			m_heroAssistDict.set_Item(p1, value);
		}
		return value;
	}

	private void OnAssistClick(int p1, bool p2)
	{
		foreach (PeakArenaAssistUICtrl item in m_assistIconPool)
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelectState(item.AssistId == p1);
			}
		}
		UpdateSelectAssistPanel(p1, p2);
	}

	private void InitAssistInfo()
	{
		m_heroAssistInfoDict.set_Item(0, new List<PeakArenaAssistInfo>());
		m_heroAssistInfoDict.set_Item(1, new List<PeakArenaAssistInfo>());
		foreach (PeakArenaHeroData presentHero in GetLeftPlayer().presentHeros)
		{
			int assistId = GetAssistId(presentHero.heroId);
			if (assistId > 0)
			{
				m_heroAssistInfoDict.get_Item(0).Add(new PeakArenaAssistInfo(assistId, presentHero.heroId));
			}
		}
		foreach (PeakArenaHeroData presentHero2 in GetRightPlayer().presentHeros)
		{
			int assistId2 = GetAssistId(presentHero2.heroId);
			if (assistId2 > 0)
			{
				m_heroAssistInfoDict.get_Item(1).Add(new PeakArenaAssistInfo(assistId2, presentHero2.heroId));
			}
		}
		if (m_heroAssistInfoDict.get_Item(0).Count == 0)
		{
			m_heroAssistInfoDict.get_Item(0).Add(new PeakArenaAssistInfo(0, 0));
		}
		if (m_heroAssistInfoDict.get_Item(1).Count == 0)
		{
			m_heroAssistInfoDict.get_Item(1).Add(new PeakArenaAssistInfo(0, 0));
		}
		m_assistIconPrefab.SetActiveSafely(p2: false);
		m_assistHeroPrefab.SetActiveSafely(p2: false);
		m_assistIconPool.Clear();
		int num = Math.Max(m_heroAssistInfoDict.get_Item(0).Count, m_heroAssistInfoDict.get_Item(1).Count);
		for (int i = 0; i < num; i++)
		{
			m_assistIconPool.Add(CreatePeakArenaAssistUICtrl());
		}
		for (int j = 0; j < 5; j++)
		{
			BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = GameObjectUtility.AddControllerToGameObject<BattleAssistConditionBaseItemUIController>(GameObjectInstanteUtil.Instantiate(m_assistHeroPrefab, m_assistHeroPrefab.transform.parent));
			battleAssistConditionBaseItemUIController.SetActiveSafely(p2: false);
			m_assistHeroPool.Add(battleAssistConditionBaseItemUIController);
		}
	}

	private PeakArenaAssistUICtrl CreatePeakArenaAssistUICtrl()
	{
		PeakArenaAssistUICtrl peakArenaAssistUICtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaAssistUICtrl>(GameObjectInstanteUtil.Instantiate(m_assistIconPrefab, m_assistIconPrefab.transform.parent));
		peakArenaAssistUICtrl.SetActiveSafely(p2: false);
		peakArenaAssistUICtrl.SetSelectState(p1: false);
		peakArenaAssistUICtrl.ActionOnClick = OnAssistClick;
		return peakArenaAssistUICtrl;
	}

	public void UpdateAssistInfoForAdjustStage(bool p1 = false)
	{
		if (p1)
		{
			m_heroAssistInfoDict.get_Item(1).Clear();
			foreach (PeakArenaHeroData presentHero in GetRightPlayer().presentHeros)
			{
				int assistId = GetAssistId(presentHero.heroId);
				if (assistId > 0)
				{
					m_heroAssistInfoDict.get_Item(1).Add(new PeakArenaAssistInfo(assistId, presentHero.heroId));
				}
			}
			if (m_heroAssistInfoDict.get_Item(1).Count == 0)
			{
				m_heroAssistInfoDict.get_Item(1).Add(new PeakArenaAssistInfo(0, 0));
			}
		}
		else
		{
			m_heroAssistInfoDict.get_Item(0).Clear();
			foreach (PeakArenaHeroUIController leftHeroUI in m_LeftHeroUIList)
			{
				PeakArenaHeroData heroData = leftHeroUI.HeroData;
				if (heroData != null)
				{
					int assistId2 = GetAssistId(heroData.heroId);
					if (assistId2 > 0)
					{
						m_heroAssistInfoDict.get_Item(0).Add(new PeakArenaAssistInfo(assistId2, heroData.heroId));
					}
				}
			}
			if (m_heroAssistInfoDict.get_Item(0).Count == 0)
			{
				m_heroAssistInfoDict.get_Item(0).Add(new PeakArenaAssistInfo(0, 0));
			}
		}
		int num = Math.Max(m_heroAssistInfoDict.get_Item(0).Count, m_heroAssistInfoDict.get_Item(1).Count);
		int count = m_assistIconPool.Count;
		if (count < num)
		{
			for (int i = count; i < num; i++)
			{
				m_assistIconPool.Add(CreatePeakArenaAssistUICtrl());
			}
		}
		RefreshAssistInfo(p1: true);
		RefreshAssistPanel(p1: true);
	}

	private void InitAssistUI()
	{
		m_isAssistToggle = false;
		m_curAssistSelectIndex = 0;
		m_assistSwitchState.SetToUIStateExtra("BattleGround", p2: true);
		UpdatePreviewBtnBtnState();
	}

	private void RefreshAssistInfo(bool p1)
	{
		int key = ((!p1) ? 1 : 0);
		PeakArenaPlayerData peakArenaPlayerData = (p1 ? GetLeftPlayer() : GetRightPlayer());
		List<int> list = new List<int>();
		list.AddRange(p1 ? GetRightPlayer().banOpponent : GetLeftPlayer().banOpponent);
		list.AddRange(p1 ? m_tempBlueBanList : m_tempRedBanList);
		List<int> list2 = (IsBlueOnLeft() ? m_tempBluePickList : m_tempRedPickList);
		List<PeakArenaAssistInfo> list3 = m_heroAssistInfoDict.get_Item(key);
		m_heroTempList.Clear();
		int count = peakArenaPlayerData.chooseHeros.Count;
		int count2 = list2.Count;
		for (int i = 0; i < count + count2; i++)
		{
			int num = 0;
			if (i < count)
			{
				num = peakArenaPlayerData.chooseHeros.get_Item(i);
			}
			else if (count2 > 0)
			{
				num = list2.get_Item(i - count);
			}
			if (num != 0)
			{
				CharAssistUint charAssistUint = Singleton<ClassPoolManager>.Instance.Fetch<CharAssistUint>();
				charAssistUint.m_charId = num;
				m_heroTempList.Add(charAssistUint);
			}
		}
		foreach (PeakArenaAssistInfo assistInfo in list3)
		{
			if (assistInfo.m_configId == 0)
			{
				continue;
			}
			assistInfo.m_heroOrder = peakArenaPlayerData.chooseHeros.IndexOf(assistInfo.m_eyeHeroId);
			m_heroTempList2.Clear();
			m_heroTempList2.AddRange(m_heroTempList);
			PeakArenaAssistInfo.StateFlag stateFlag = PeakArenaAssistInfo.StateFlag.Active;
			if (!BattleAssistHelper._0024dEb(assistInfo.m_configId, m_heroTempList2, out var _))
			{
				m_tempIdList.Clear();
				foreach (CharAssistUint heroTemp in m_heroTempList)
				{
					m_tempIdList.Add(heroTemp.m_charId);
				}
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(assistInfo.m_configId);
				ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
				int num2 = 0;
				if (configDataBattleAssistActiveCondGroupInfo != null)
				{
					if (m_tempIdList.Contains(assistInfo.m_eyeHeroId))
					{
						m_tempIdList.Remove(assistInfo.m_eyeHeroId);
					}
					int count3 = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count;
					for (int j = 0; j < count3; j++)
					{
						int num3 = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(j);
						ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(num3);
						if (configDataBattleAssistActiveCondInfo != null)
						{
							bool flag = FormationHelper.CheckIsGray(ref m_tempIdList, configDataBattleAssistActiveCondInfo, out var _);
							assistInfo.m_condData.set_Item(j, new KeyValuePair<int, bool>(num3, !flag));
						}
					}
					num2 = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count;
				}
				stateFlag = ((m_heroTempList.FindIndex((CharAssistUint charAssistUint2) => charAssistUint2.m_charId == assistInfo.m_eyeHeroId) >= 0) ? PeakArenaAssistInfo.StateFlag.NotActive : (list.Contains(assistInfo.m_eyeHeroId) ? PeakArenaAssistInfo.StateFlag.Banned : ((assistInfo.CondSatisfiedCnt != num2) ? PeakArenaAssistInfo.StateFlag.CantActive : PeakArenaAssistInfo.StateFlag.CanActive)));
			}
			assistInfo.m_stateFlag = stateFlag;
		}
		list3.Sort(SortAssist);
	}

	private int SortAssist(PeakArenaAssistInfo p1, PeakArenaAssistInfo p2)
	{
		int stateFlag = (int)p1.m_stateFlag;
		int stateFlag2 = (int)p2.m_stateFlag;
		if (stateFlag != stateFlag2)
		{
			return -stateFlag.CompareTo(stateFlag2);
		}
		int condSatisfiedCnt = p1.CondSatisfiedCnt;
		int condSatisfiedCnt2 = p2.CondSatisfiedCnt;
		if (condSatisfiedCnt != condSatisfiedCnt2)
		{
			return -condSatisfiedCnt.CompareTo(condSatisfiedCnt2);
		}
		if (p1.m_heroOrder != p2.m_heroOrder)
		{
			return -p1.m_heroOrder.CompareTo(p2.m_heroOrder);
		}
		return p1.m_configId.CompareTo(p2.m_configId);
	}

	private void RefreshAssistPanel(bool p1)
	{
		if (!m_isAssistToggle || (m_curAssistSelectIndex == 0 && !p1) || ((m_curAssistSelectIndex == 1) & p1))
		{
			return;
		}
		int num = 0;
		List<PeakArenaAssistInfo> list = (p1 ? m_heroAssistInfoDict.get_Item(0) : m_heroAssistInfoDict.get_Item(1));
		int selectAssistId = (p1 ? m_leftClickAssistId : m_rightClickAssistId);
		if (selectAssistId == 0 || !list.Exists((PeakArenaAssistInfo peakArenaAssistInfo) => peakArenaAssistInfo.m_configId == selectAssistId))
		{
			selectAssistId = list.Find((PeakArenaAssistInfo peakArenaAssistInfo) => peakArenaAssistInfo.m_configId > 0)?.m_configId ?? 0;
		}
		if (p1)
		{
			m_leftClickAssistId = selectAssistId;
		}
		else
		{
			m_rightClickAssistId = selectAssistId;
		}
		foreach (PeakArenaAssistInfo item in list)
		{
			PeakArenaAssistUICtrl peakArenaAssistUICtrl = m_assistIconPool.get_Item(num++);
			peakArenaAssistUICtrl.SetActiveSafely(p2: true);
			if (selectAssistId != 0)
			{
				peakArenaAssistUICtrl.SetSelectState(item.m_configId == selectAssistId);
				peakArenaAssistUICtrl.UpdateView(item, p1);
			}
			else
			{
				peakArenaAssistUICtrl.UpdateView4Empty();
			}
		}
		int count = m_assistIconPool.Count;
		for (int num2 = num; num2 < count; num2++)
		{
			m_assistIconPool.get_Item(num2).SetActiveSafely(p2: false);
		}
		UpdateSelectAssistPanel(selectAssistId, p1);
	}

	private void UpdateSelectAssistPanel(int p1, bool p2)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (configDataBattleAssistInfo == null)
		{
			for (int i = 0; i < 5; i++)
			{
				m_assistHeroPool.get_Item(i).SetActiveSafely(p2: false);
			}
			m_assistTitleText.text = string.Empty;
			m_assistInfoText.text = string.Empty;
			m_emptyGroup.SetActiveSafely(p2: true);
			return;
		}
		m_emptyGroup.SetActiveSafely(p2: false);
		m_assistTitleText.text = configDataBattleAssistInfo.AssistName;
		m_assistInfoText.text = configDataBattleAssistInfo.AssistDesc;
		PeakArenaAssistInfo peakArenaAssistInfo = null;
		if (p2)
		{
			m_leftClickAssistId = p1;
			peakArenaAssistInfo = m_heroAssistInfoDict.get_Item(0).Find((PeakArenaAssistInfo peakArenaAssistInfo2) => peakArenaAssistInfo2.m_configId == p1);
		}
		else
		{
			m_rightClickAssistId = p1;
			peakArenaAssistInfo = m_heroAssistInfoDict.get_Item(1).Find((PeakArenaAssistInfo peakArenaAssistInfo2) => peakArenaAssistInfo2.m_configId == p1);
		}
		if (peakArenaAssistInfo == null)
		{
			return;
		}
		int num = 0;
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo != null)
		{
			BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistHeroPool.get_Item(num++);
			battleAssistConditionBaseItemUIController.SetActiveSafely(p2: true);
			battleAssistConditionBaseItemUIController.UpdateInfo(configDataBattleAssistInfo.EyeCharacter);
			battleAssistConditionBaseItemUIController.Gray(!peakArenaAssistInfo.HasEyeCharacter);
			bool flag = peakArenaAssistInfo.m_stateFlag == PeakArenaAssistInfo.StateFlag.Active;
			int count = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count;
			for (int num2 = 0; num2 < count; num2++)
			{
				int p3 = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(num2);
				if (num >= 5)
				{
					break;
				}
				ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(p3);
				if (configDataBattleAssistActiveCondInfo != null)
				{
					bool flag2 = !peakArenaAssistInfo.m_condData.GetValueSafely(num2).Value;
					BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController2 = m_assistHeroPool.get_Item(num++);
					battleAssistConditionBaseItemUIController2.SetActiveSafely(p2: true);
					battleAssistConditionBaseItemUIController2.UpdateInfo(configDataBattleAssistActiveCondInfo);
					battleAssistConditionBaseItemUIController2.Gray(!flag & flag2);
				}
			}
		}
		for (int num3 = num; num3 < 5; num3++)
		{
			m_assistHeroPool.get_Item(num3).SetActiveSafely(p2: false);
		}
	}

	private void OnBattleGroundClick()
	{
		if (m_isAssistToggle)
		{
			m_isAssistToggle = false;
			m_assistSwitchState.SetToUIStateExtra("BattleGround");
			UpdatePreviewBtnBtnState();
			m_emptyGroup.SetActiveSafely(p2: false);
		}
	}

	private void OnBattleFormationClick()
	{
		if (!m_isAssistToggle)
		{
			m_isAssistToggle = true;
			m_assistSwitchState.SetToUIStateExtra("BattleFormation");
			UpdatePreviewBtnBtnState();
			RefreshAssistPanel(m_curAssistSelectIndex == 0);
			UpdateAssistBtnState();
			AssistInfoAutoRefresh();
		}
	}

	private void UpdatePreviewBtnBtnState()
	{
		m_battlegroundPreviewBtnState.SetToUIStateExtra((!m_isAssistToggle) ? "Selected" : "Unselected", p2: true);
		m_battleFormationPreviewBtnState.SetToUIStateExtra(m_isAssistToggle ? "Selected" : "Unselected", p2: true);
	}

	private void OnAssistMyClick()
	{
		m_curAssistSelectIndex = 0;
		RefreshAssistPanel(p1: true);
		UpdateAssistBtnState();
	}

	private void OnAssistEnemyClick()
	{
		m_curAssistSelectIndex = 1;
		RefreshAssistPanel(p1: false);
		UpdateAssistBtnState();
	}

	private void OnAssistAutoClick()
	{
		m_assistInfoAuto = !m_assistInfoAuto;
		AssistInfoAutoRefresh();
		UpdateAssistBtnState();
	}

	private void AssistInfoAutoRefresh()
	{
		if (m_assistInfoAuto)
		{
			bool flag = IsBlueOnLeft();
			PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
			bool flag2 = false;
			if (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero || currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				flag2 = !flag;
			}
			else if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero || currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
			{
				flag2 = flag;
			}
			m_curAssistSelectIndex = ((!flag2) ? 1 : 0);
			RefreshAssistPanel(flag2);
			UpdateAssistBtnState();
		}
	}

	private void UpdateAssistBtnState()
	{
		m_assistAutoBtnState.SetToUIStateExtra(m_assistInfoAuto ? "Activate" : "Inactivate", p2: true);
		m_assistPlayerBtnState.SetToUIStateExtra((m_curAssistSelectIndex == 0) ? "Activate" : "Inactivate", p2: true);
		m_assistEnemyBtnState.SetToUIStateExtra((m_curAssistSelectIndex == 1) ? "Activate" : "Inactivate", p2: true);
		m_centerState.SetToUIStateExtra((m_curAssistSelectIndex == 0) ? "Left" : "Right", p2: true);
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
					m_middlePauseTipStateCtrl.gameObject.SetActiveSafely(p2: true);
					m_middlePauseTipStateCtrl.SetToUIStateExtra("Show", !p1, p3: false);
					if (m_leftPlayerOpTipStateCtrl.CheckCurrentUIState("Show"))
					{
						m_leftPlayerOpTipStateCtrl.Pause();
					}
					if (m_rightPlayerOpTipStateCtrl.CheckCurrentUIState("Show"))
					{
						m_rightPlayerOpTipStateCtrl.Pause();
					}
				}
				else
				{
					m_middlePauseTipStateCtrl.gameObject.SetActiveSafely(p2: true);
					m_middlePauseTipStateCtrl.SetToUIStateExtra("Close", !p1, p3: false);
					m_leftPlayerOpTipStateCtrl.Resume();
					m_rightPlayerOpTipStateCtrl.Resume();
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

	public void PreviewAdjustHeroResult()
	{
		Debug.Log("PeakArenaBanPickUITask 展示 PreviewAdjustHeroResult");
		RefreshLeftAdjustHeroResult(p1: true, -1f);
		RefreshRightAdjustHeroResult(p1: true, -1f);
		if (GetLeftPlayer().changeInHeros.Count > 0)
		{
			RefreshLeftHero();
		}
		if (GetRightPlayer().changeInHeros.Count > 0)
		{
			RefreshRightHero();
		}
	}

	private void RefreshMapPos_Playback()
	{
		Vector3 localPosition = new Vector3(0f, 74f, 0f);
		m_mapRoot.transform.localPosition = localPosition;
	}

	public void RefreshTimer_Playback()
	{
	}

	private void RefreshStageTip_Playback(bool p1 = true)
	{
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		if (playbackProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleBottomOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_PlaybackDecideFirstHand);
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: true);
			m_middleBottomOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
		}
		else if (playbackProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleBottomOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_PlaybackAdjustHero);
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: true);
			m_middleBottomOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
		}
		else if (playbackProcess.currentStage >= PeakArenaStage.BattleReady)
		{
			m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleBottomOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_PlaybackFormationSetup);
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: true);
			m_middleBottomOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
		}
		else
		{
			m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private void RefreshOperateNotice_Playback(bool p1 = true)
	{
		RefreshOperateNotice_RealTime(p1);
	}

	private void RefreshHeroMask_Playback()
	{
		RefreshHeroMask_RealTime();
		bool flag = IsBlueOnLeft();
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		if (playbackProcess.Pausing)
		{
			bool num = (((playbackProcess.currentStage == PeakArenaStage.BluePlayerChooseHero) & flag) && playbackProcess.myRole != PeakArenaRoleType.Blue) || (playbackProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && !flag && playbackProcess.myRole != PeakArenaRoleType.Red);
			bool flag2 = (playbackProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && !flag && playbackProcess.myRole != PeakArenaRoleType.Blue) || (((playbackProcess.currentStage == PeakArenaStage.RedPlayerChooseHero) & flag) && playbackProcess.myRole != PeakArenaRoleType.Red);
			if (num)
			{
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Show", p2: true);
				m_leftPlayerOpTipStateCtrl.Pause();
			}
			else if (!m_leftPlayerOpTipStateCtrl.CheckCurrentUIState("Close"))
			{
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
			}
			if (flag2)
			{
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Show", p2: true);
				m_rightPlayerOpTipStateCtrl.Pause();
			}
			else if (!m_rightPlayerOpTipStateCtrl.CheckCurrentUIState("Close"))
			{
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
			}
		}
	}

	private void RefreshAdjustHeroResultState_Playback()
	{
		if (Singleton<PeakArenaManager>.Instance.playbackProcess.currentStage != PeakArenaStage.AdjustHero)
		{
			if (!m_isBtnOnOfLeftShowAdjustHeroResult && m_leftAdjustRootStateCtrl.gameObject.activeSelf)
			{
				RefreshLeftAdjustHeroResult(p1: false);
			}
			if (!m_isBtnOnOfRightShowAdjustHeroResult && m_rightAdjustRootStateCtrl.gameObject.activeSelf)
			{
				RefreshRightAdjustHeroResult(p1: false);
			}
		}
	}

	private void OnOkBtnClick_Playback()
	{
	}

	private void OnBlueHeroClick_Playback(int p1)
	{
	}

	private void OnBluePickClick_Playback(int p1)
	{
	}

	private void OnRedHeroClick_Playback(int p1)
	{
	}

	private void OnRedPickClick_Playback(int p1)
	{
	}

	public void ShowOperation(string p1, List<int> p2)
	{
		Debug.Log("[ShowOperation]" + p1);
		switch (p1)
		{
		case "BlueBan":
			if (!IsSame(m_tempBlueBanList, p2))
			{
				m_tempBlueBanList.Clear();
				if (p2 != null && p2.Count > 0)
				{
					m_tempBlueBanList.AddRange(p2);
				}
				RefreshRedSelectHero();
			}
			break;
		case "BluePick":
			if (!IsSame(m_tempBluePickList, p2))
			{
				m_tempBluePickList.Clear();
				if (p2 != null && p2.Count > 0)
				{
					m_tempBluePickList.AddRange(p2);
				}
				RefreshBlueSelectHero();
			}
			break;
		case "RedBan":
			if (!IsSame(m_tempRedBanList, p2))
			{
				m_tempRedBanList.Clear();
				if (p2 != null && p2.Count > 0)
				{
					m_tempRedBanList.AddRange(p2);
				}
				RefreshBlueSelectHero();
			}
			break;
		case "RedPick":
			if (!IsSame(m_tempRedPickList, p2))
			{
				m_tempRedPickList.Clear();
				if (p2 != null && p2.Count > 0)
				{
					m_tempRedPickList.AddRange(p2);
				}
				RefreshRedSelectHero();
			}
			break;
		}
	}

	public void AutoActionOnBanPickTimeOut(PeakArenaStage p1)
	{
		Debug.Log("在这里处理禁选超时");
		Debug.Log("[PeakArenaBanPickUIController]禁选超时等待后端处理");
	}

	private void RefreshMapPos_RealTime()
	{
		Vector3 vector = new Vector3(0f, 74f, 0f);
		Vector3 vector2 = new Vector3(620f, 74f, 0f);
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			bool flag = (currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Blue) || (currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Red);
			m_mapRoot.transform.localPosition = (flag ? vector2 : vector);
			m_assistSwitchState.SetToUIStateExtra("BattleGround", p2: true);
			if (flag)
			{
				m_mapRootState.SetToUIStateExtra("Show", p2: true);
			}
			else
			{
				m_mapRootState.SetToUIStateExtra("ShowAll", p2: true);
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			bool flag2 = currentProcess.myRole == PeakArenaRoleType.Blue || currentProcess.myRole == PeakArenaRoleType.Red;
			m_mapRoot.transform.localPosition = (flag2 ? vector2 : vector);
		}
		else
		{
			m_mapRoot.transform.localPosition = vector;
		}
	}

	public void RefreshTimer_RealTime()
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.currentStage <= PeakArenaStage.AdjustHero || realTimeProcess.currentStage >= PeakArenaStage.BattleReady)
		{
			m_leftTimeTxt.text = Mathf.Ceil(realTimeProcess.timer).ToString();
			m_spareTimeTxt.text = "--";
		}
		else
		{
			m_leftTimeTxt.text = Mathf.Ceil(realTimeProcess.timer).ToString();
			m_spareTimeTxt.text = Mathf.Ceil(realTimeProcess.spareTimer).ToString();
		}
	}

	private void RefreshStageTip_RealTime(bool p1 = true)
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (realTimeProcess.whoDecideFirstHand == PeakArenaPlayerType.Blue)
				{
					m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IDecideFirstHand);
					m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
					m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
					m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				}
				else
				{
					m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentDecideFirstHand);
					m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
					m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
					m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				}
			}
			else if (realTimeProcess.myRole == PeakArenaRoleType.Red)
			{
				if (realTimeProcess.whoDecideFirstHand == PeakArenaPlayerType.Blue)
				{
					m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentDecideFirstHand);
					m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
					m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
					m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				}
				else
				{
					m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IDecideFirstHand);
					m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
					m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
					m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				}
			}
			else
			{
				m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_AudienceWaitDecideFirstHand);
				m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
				m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
				m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			}
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: false);
		}
		else if (realTimeProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			if (realTimeProcess.myRole == PeakArenaRoleType.Blue || realTimeProcess.myRole == PeakArenaRoleType.Red)
			{
				if (realTimeProcess.isActionDone)
				{
					m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_OpponentAdjustHero);
					m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
					m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
					m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				}
				else
				{
					m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_IAdjustHero);
					m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
					m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
					m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				}
			}
			else
			{
				m_middleUpOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_AudienceWaitAdjustHero);
				m_middleUpOpTipStateCtrl.SetActiveSafely(p2: true);
				m_middleUpOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
				m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			}
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: false);
		}
		else if (realTimeProcess.currentStage >= PeakArenaStage.BattleReady)
		{
			if (realTimeProcess.myRole == PeakArenaRoleType.Blue || realTimeProcess.myRole == PeakArenaRoleType.Red)
			{
				m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
				m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
				m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
				m_middleBottomOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_AudienceWaitFormationSetupEnd);
				m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: true);
				m_middleBottomOpTipStateCtrl.SetToUIStateExtra("Show", !p1, p1);
			}
		}
		else
		{
			m_middleUpOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleCenterOpTipStateCtrl.SetActiveSafely(p2: false);
			m_middleBottomOpTipStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private void RefreshOperateNotice_RealTime(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		bool flag = IsBlueOnLeft();
		string text = "LeftChooseCharacter";
		string text2 = "RightChooseCharacter";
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
			m_operateNoticeStateCtrl.SetToUIStateExtra(flag ? text2 : text, !p1, p1);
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
			m_operateNoticeStateCtrl.SetToUIStateExtra(flag ? text : text2, !p1, p1);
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
			m_operateNoticeStateCtrl.SetToUIStateExtra(flag ? text : text2, !p1, p1);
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
			m_operateNoticeStateCtrl.SetToUIStateExtra(flag ? text2 : text, !p1, p1);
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

	private void RefreshHeroMask_RealTime()
	{
		bool flag = IsBlueOnLeft();
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.DecideFirstHand || currentProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			bool p = IsShowRightPlayer();
			m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_rightPlayerRootStateCtrl.SetActiveSafely(p);
			m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
			m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
				else
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
				return;
			}
			if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
					m_rightPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
					m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentBanHero);
					int currentStepBanNum = currentProcess.currentStepBanNum;
					for (int i = 0; i < m_rightBannedHeroUIList.Length; i++)
					{
						m_rightBannedHeroUIList[i].SetActiveSafely(i < currentStepBanNum);
						if (i < currentStepBanNum)
						{
							m_rightBannedHeroUIList[i].RefreshBan(null);
						}
					}
					return;
				}
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_leftPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
				m_leftPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
				m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentBanHero);
				int currentStepBanNum2 = currentProcess.currentStepBanNum;
				for (int j = 0; j < m_leftBannedHeroUIList.Length; j++)
				{
					m_leftBannedHeroUIList[j].SetActiveSafely(j < currentStepBanNum2);
					if (j < currentStepBanNum2)
					{
						m_leftBannedHeroUIList[j].RefreshBan(null);
					}
				}
				return;
			}
			if (flag)
			{
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
				m_rightPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
				m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfBlueBanHero);
				int currentStepBanNum3 = currentProcess.currentStepBanNum;
				for (int k = 0; k < m_rightBannedHeroUIList.Length; k++)
				{
					m_rightBannedHeroUIList[k].SetActiveSafely(k < currentStepBanNum3);
					if (k < currentStepBanNum3)
					{
						m_rightBannedHeroUIList[k].RefreshBan(null);
					}
				}
				return;
			}
			m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			m_leftPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
			m_leftPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
			m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfBlueBanHero);
			int currentStepBanNum4 = currentProcess.currentStepBanNum;
			for (int l = 0; l < m_leftBannedHeroUIList.Length; l++)
			{
				m_leftBannedHeroUIList[l].SetActiveSafely(l < currentStepBanNum4);
				if (l < currentStepBanNum4)
				{
					m_leftBannedHeroUIList[l].RefreshBan(null);
				}
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
				else
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_leftPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentPickHero);
				}
				else
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
					m_rightPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentPickHero);
				}
			}
			else if (flag)
			{
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_leftPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfBluePickHero);
			}
			else
			{
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
				m_rightPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfBluePickHero);
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
				else
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
				return;
			}
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_leftPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
					m_leftPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
					m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentBanHero);
					int currentStepBanNum5 = currentProcess.currentStepBanNum;
					for (int m = 0; m < m_leftBannedHeroUIList.Length; m++)
					{
						m_leftBannedHeroUIList[m].SetActiveSafely(m < currentStepBanNum5);
						if (m < currentStepBanNum5)
						{
							m_leftBannedHeroUIList[m].RefreshBan(null);
						}
					}
					return;
				}
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
				m_rightPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
				m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentBanHero);
				int currentStepBanNum6 = currentProcess.currentStepBanNum;
				for (int n = 0; n < m_rightBannedHeroUIList.Length; n++)
				{
					m_rightBannedHeroUIList[n].SetActiveSafely(n < currentStepBanNum6);
					if (n < currentStepBanNum6)
					{
						m_rightBannedHeroUIList[n].RefreshBan(null);
					}
				}
				return;
			}
			if (flag)
			{
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_leftPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
				m_leftPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
				m_leftPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfRedBanHero);
				int currentStepBanNum7 = currentProcess.currentStepBanNum;
				for (int num = 0; num < m_leftBannedHeroUIList.Length; num++)
				{
					m_leftBannedHeroUIList[num].SetActiveSafely(num < currentStepBanNum7);
					if (num < currentStepBanNum7)
					{
						m_leftBannedHeroUIList[num].RefreshBan(null);
					}
				}
				return;
			}
			m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			m_rightPlayerBannedHeroStateCtrl.GetComponent<PeakArenaUITimer>().DisableTimer();
			m_rightPlayerBannedHeroStateCtrl.SetToUIStateExtra("Show");
			m_rightPlayerBannedHeroTitleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfRedBanHero);
			int currentStepBanNum8 = currentProcess.currentStepBanNum;
			for (int num2 = 0; num2 < m_rightBannedHeroUIList.Length; num2++)
			{
				m_rightBannedHeroUIList[num2].SetActiveSafely(num2 < currentStepBanNum8);
				if (num2 < currentStepBanNum8)
				{
					m_rightBannedHeroUIList[num2].RefreshBan(null);
				}
			}
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
				else
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				}
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				if (flag)
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
					m_rightPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentPickHero);
				}
				else
				{
					m_leftPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_rightPlayerHeroMaskObj.SetActiveSafely(p2: true);
					m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
					m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
					m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
					m_leftPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfOpponentPickHero);
				}
			}
			else if (flag)
			{
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
				m_rightPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfRedPickHero);
			}
			else
			{
				m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
				m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Show");
				m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
				m_leftPlayerOpTipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MaskOfRedPickHero);
			}
		}
		else
		{
			m_leftPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_rightPlayerHeroMaskObj.SetActiveSafely(p2: false);
			m_leftPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_rightPlayerRootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_leftPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			m_rightPlayerOpTipStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
		}
	}

	private void RefreshAdjustHeroResultState_RealTime()
	{
		if (Singleton<PeakArenaManager>.Instance.realTimeProcess.currentStage > PeakArenaStage.AdjustHero)
		{
			if (!m_isBtnOnOfLeftShowAdjustHeroResult && m_leftAdjustRootStateCtrl.gameObject.activeSelf)
			{
				RefreshLeftAdjustHeroResult(p1: false);
			}
			if (!m_isBtnOnOfRightShowAdjustHeroResult && m_rightAdjustRootStateCtrl.gameObject.activeSelf)
			{
				RefreshRightAdjustHeroResult(p1: false);
			}
		}
	}

	private void OnOkBtnClick_RealTime()
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			if ((bool)m_decideFirstHandCtrl)
			{
				m_decideFirstHandCtrl.OnOkBtnClick(null);
			}
		}
		else if (realTimeProcess.currentStage == PeakArenaStage.AdjustHero)
		{
			if ((bool)m_adjustHeroCtrl)
			{
				m_adjustHeroCtrl.OnOkBtnClick();
			}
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

	private void OnBlueHeroClick_RealTime(int p1)
	{
		Debug.Log("点击蓝方英雄：" + p1);
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone || realTimeProcess.currentStage == PeakArenaStage.AdjustHero)
			{
				return;
			}
			if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					PeakArenaPlayerData bluePlayer = realTimeProcess.m_bluePlayer;
					if (realTimeProcess.m_redPlayer.banOpponent.Contains(p1))
					{
						Debug.Log("该英雄已被禁用");
					}
					else if (bluePlayer.chooseHeros.Contains(p1))
					{
						Debug.Log("该英雄已上阵");
					}
					else if (m_tempBluePickList.Contains(p1))
					{
						m_tempBluePickList.Remove(p1);
						RefreshBlueSelectHero();
						if (EventOnBluePick != null)
						{
							EventOnBluePick(arg1: false, m_tempBluePickList);
						}
					}
					else if (m_tempBluePickList.Count < realTimeProcess.currentStepPickNum)
					{
						m_tempBluePickList.Add(p1);
						RefreshBlueSelectHero();
						if (EventOnBluePick != null)
						{
							EventOnBluePick(arg1: false, m_tempBluePickList);
						}
						PeakArenaUtils.TryShowGodDemonConflictTip(p1, m_tempBluePickList, bluePlayer);
						PeakArenaUtils.TryShowGodDemonNotFull(p1, bluePlayer);
					}
					else
					{
						Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntPickMore));
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntPickMore);
					}
				}
				else
				{
					Debug.Log("对方操作");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					Debug.Log("对方操作");
					return;
				}
				PeakArenaPlayerData bluePlayer2 = realTimeProcess.m_bluePlayer;
				if (realTimeProcess.m_redPlayer.banOpponent.Contains(p1))
				{
					Debug.Log("该英雄已被禁用");
				}
				else if (bluePlayer2.chooseHeros.Contains(p1))
				{
					Debug.Log("不能禁用已上阵英雄");
				}
				else if (m_tempRedBanList.Contains(p1))
				{
					m_tempRedBanList.Remove(p1);
					RefreshBlueSelectHero();
					if (EventOnRedBan != null)
					{
						EventOnRedBan(arg1: false, m_tempRedBanList);
					}
				}
				else if (m_tempRedBanList.Count < realTimeProcess.currentStepBanNum)
				{
					m_tempRedBanList.Add(p1);
					RefreshBlueSelectHero();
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
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					Debug.Log("请点击对方英雄禁用");
				}
				else
				{
					Debug.Log("对方禁英雄");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					Debug.Log("对方选英雄");
				}
				else
				{
					Debug.Log("请点击自己的英雄选用");
				}
			}
		}
	}

	private void OnBluePickClick_RealTime(int p1)
	{
		Debug.Log("点击蓝方已选：" + p1);
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone)
			{
				return;
			}
			if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					if (m_tempBluePickList.Contains(p1))
					{
						m_tempBluePickList.Remove(p1);
						RefreshBlueSelectHero();
						if (EventOnBluePick != null)
						{
							EventOnBluePick(arg1: false, m_tempBluePickList);
						}
					}
					else
					{
						Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntRemovePickedHero));
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntRemovePickedHero);
					}
				}
				else
				{
					Debug.Log("对方操作");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					Debug.Log("请点击对方英雄禁用");
				}
				else
				{
					Debug.Log("对方操作");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					Debug.Log("对方操作");
				}
				else
				{
					Debug.Log("请点击自己的英雄选用");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Blue)
				{
					Debug.Log("对方操作");
				}
				else
				{
					Debug.Log("不能禁用对方已上阵英雄");
				}
			}
		}
	}

	private void OnRedHeroClick_RealTime(int p1)
	{
		Debug.Log("点击红方英雄：" + p1);
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone || realTimeProcess.currentStage == PeakArenaStage.AdjustHero)
			{
				return;
			}
			if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					PeakArenaPlayerData bluePlayer = realTimeProcess.m_bluePlayer;
					PeakArenaPlayerData redPlayer = realTimeProcess.m_redPlayer;
					if (bluePlayer.banOpponent.Contains(p1))
					{
						Debug.Log("该英雄已被禁用");
					}
					else if (redPlayer.chooseHeros.Contains(p1))
					{
						Debug.Log("该英雄已上阵");
					}
					else if (m_tempRedPickList.Contains(p1))
					{
						m_tempRedPickList.Remove(p1);
						RefreshRedSelectHero();
						if (EventOnRedPick != null)
						{
							EventOnRedPick(arg1: false, m_tempRedPickList);
						}
					}
					else if (m_tempRedPickList.Count < realTimeProcess.currentStepPickNum)
					{
						m_tempRedPickList.Add(p1);
						RefreshRedSelectHero();
						if (EventOnRedPick != null)
						{
							EventOnRedPick(arg1: false, m_tempRedPickList);
						}
						PeakArenaUtils.TryShowGodDemonConflictTip(p1, m_tempRedPickList, redPlayer);
						PeakArenaUtils.TryShowGodDemonNotFull(p1, redPlayer);
					}
					else
					{
						Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntPickMore));
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntPickMore);
					}
				}
				else
				{
					Debug.Log("对方操作");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					Debug.Log("对方操作");
					return;
				}
				PeakArenaPlayerData bluePlayer2 = realTimeProcess.m_bluePlayer;
				PeakArenaPlayerData redPlayer2 = realTimeProcess.m_redPlayer;
				if (bluePlayer2.banOpponent.Contains(p1))
				{
					Debug.Log("该英雄已被禁用");
				}
				else if (redPlayer2.chooseHeros.Contains(p1))
				{
					Debug.Log("不能禁用已上阵英雄");
				}
				else if (m_tempBlueBanList.Contains(p1))
				{
					m_tempBlueBanList.Remove(p1);
					RefreshRedSelectHero();
					if (EventOnBlueBan != null)
					{
						EventOnBlueBan(arg1: false, m_tempBlueBanList);
					}
				}
				else if (m_tempBlueBanList.Count < realTimeProcess.currentStepBanNum)
				{
					m_tempBlueBanList.Add(p1);
					RefreshRedSelectHero();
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
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					Debug.Log("请点击对方英雄禁用");
				}
				else
				{
					Debug.Log("对方禁英雄");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					Debug.Log("对方选英雄");
				}
				else
				{
					Debug.Log("请点击自己的英雄选用");
				}
			}
		}
	}

	private void OnRedPickClick_RealTime(int p1)
	{
		Debug.Log("点击红方已选：" + p1);
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.Log("观众不能操作");
		}
		else
		{
			if (realTimeProcess.isActionDone)
			{
				return;
			}
			if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					if (m_tempRedPickList.Contains(p1))
					{
						m_tempRedPickList.Remove(p1);
						RefreshRedSelectHero();
						if (EventOnRedPick != null)
						{
							EventOnRedPick(arg1: false, m_tempRedPickList);
						}
					}
					else
					{
						Debug.Log(ConfigDataUtils._0024thb(StringTableId.StringTableId_CanntRemovePickedHero));
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntRemovePickedHero);
					}
				}
				else
				{
					Debug.Log("对方操作");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					Debug.Log("请点击对方英雄禁用");
				}
				else
				{
					Debug.Log("对方操作");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					Debug.Log("对方操作");
				}
				else
				{
					Debug.Log("请点击自己英雄选用");
				}
			}
			else if (realTimeProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
			{
				if (realTimeProcess.myRole == PeakArenaRoleType.Red)
				{
					Debug.Log("对方操作");
				}
				else
				{
					Debug.Log("不能禁用对方已上阵英雄");
				}
			}
		}
	}

	private bool IsSame(List<int> p1, List<int> p2)
	{
		if (p1 == p2)
		{
			return true;
		}
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1.Count != p2.Count)
		{
			return false;
		}
		if (p1.Count == 0)
		{
			return true;
		}
		m_tempLh.Clear();
		m_tempLh.AddRange(p1);
		m_tempRh.Clear();
		m_tempRh.AddRange(p2);
		for (int num = m_tempLh.Count - 1; num >= 0; num--)
		{
			int num2 = m_tempRh.IndexOf(m_tempLh.get_Item(num));
			if (num2 >= 0)
			{
				m_tempLh.RemoveAt(num);
				m_tempRh.RemoveAt(num2);
			}
		}
		if (m_tempLh.Count == 0)
		{
			return m_tempRh.Count == 0;
		}
		return false;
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
		if (ReinforceHelper._0024RVb())
		{
			m_leftReinforceState.SetToUIStateExtra(IsShowRightPlayer() ? "Down" : "Up");
			if (!m_reinforceHasRefresh)
			{
				PeakArenaPlayerData leftPlayer = GetLeftPlayer();
				RefreshReinforceInfo(leftPlayer, m_leftReinforceCtrls);
				PeakArenaPlayerData rightPlayer = GetRightPlayer();
				RefreshReinforceInfo(rightPlayer, m_rightReinforceCtrls);
				m_reinforceHasRefresh = true;
			}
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

	protected void Update()
	{
		if (m_shieldUIShowTime > 0f)
		{
			m_shieldUIShowTime -= Time.deltaTime;
			if (m_shieldUIShowTime < 0f)
			{
				ShowOrHideEmotionShieldUI(p1: false);
			}
			CheckClick();
		}
	}

	private void UpdateEmotionShieldInfo()
	{
		if (SelfInLeft())
		{
			m_leftEmotionShieldState.SetToUIStateExtra("None");
			m_rightEmotionShieldState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Shield" : "None");
		}
		else
		{
			m_leftEmotionShieldState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Shield" : "None");
			m_rightEmotionShieldState.SetToUIStateExtra("None");
		}
	}

	private void OnEmotionShieldBtnClick()
	{
		if (!(m_shieldUIShowTime >= 0f))
		{
			ShowOrHideEmotionShieldUI(p1: true);
		}
	}

	private void ShowOrHideEmotionShieldUI(bool p1)
	{
		CommonUIStateController commonUIStateController = (SelfInLeft() ? m_rightShieldCancelUIState : m_leftShieldCancelUIState);
		CommonUIStateController commonUIStateController2 = (SelfInLeft() ? m_leftShieldCancelUIState : m_rightShieldCancelUIState);
		commonUIStateController.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: false);
		commonUIStateController2.SetToUIStateExtra("Close", p2: false, p3: false);
		m_shieldUIShowTime = -1f;
		if (p1)
		{
			(SelfInLeft() ? m_rightShieldCancelState : m_leftShieldCancelState).SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Cancel" : "Shield");
			m_shieldUIShowTime = 5f;
		}
	}

	private void OnShieldCancelBtnClick()
	{
		BattleStaticVar.ForbidEmoji = !BattleStaticVar.ForbidEmoji;
		UpdateEmotionShieldInfo();
		(SelfInLeft() ? m_rightShieldCancelState : m_leftShieldCancelState).SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Cancel" : "Shield");
		m_shieldUIShowTime = 5f;
	}

	private void CheckClick()
	{
		EventSystem current = EventSystem.current;
		m_pointerEventData = new PointerEventData(current);
		if (!DunHuangHelper.IsButtonDown())
		{
			return;
		}
		if (Input.touchCount > 0)
		{
			m_pointerEventData.position = Input.GetTouch(0).position;
		}
		else
		{
			m_pointerEventData.position = Input.mousePosition;
		}
		m_raycastResults.Clear();
		current.RaycastAll(m_pointerEventData, m_raycastResults);
		bool flag = false;
		if (m_raycastResults.Count > 0)
		{
			ButtonEx buttonEx = (SelfInLeft() ? m_rightEmotionShieldBtn : m_leftEmotionShieldBtn);
			ButtonEx buttonEx2 = (SelfInLeft() ? m_rightShieldCancelBtn : m_leftShieldCancelBtn);
			foreach (RaycastResult raycastResult in m_raycastResults)
			{
				if (raycastResult.gameObject == buttonEx.gameObject || raycastResult.gameObject == buttonEx2.gameObject)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			ShowOrHideEmotionShieldUI(p1: false);
		}
	}

	private bool SelfInLeft()
	{
		PeakArenaPlayerData leftPlayer = GetLeftPlayer();
		string text = myUserId;
		return leftPlayer.playerId == text;
	}
}
