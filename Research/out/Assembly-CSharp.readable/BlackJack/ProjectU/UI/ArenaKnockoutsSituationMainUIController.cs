using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsSituationMainUIController : UIControllerBase
{
	private string m_filterfinalText;

	public string m_centerGroupTextTem;

	public ArenaKnockoutsGroupType m_currentGroupType;

	public List<ArenaKnockoutsPlayerItemUIController> m_knockoutsPlayerItemUIControllerList = new List<ArenaKnockoutsPlayerItemUIController>();

	public List<CommonUIStateController> m_playerItemUIStateControllerList;

	public List<CommonUIStateController> m_lineUIStateControllersRoundOne;

	public List<CommonUIStateController> m_lineUIStateControllersRoundTwo;

	public List<CommonUIStateController> m_lineUIStateControllersRoundThree;

	public List<CommonUIStateController> m_lineUIStateControllersRoundFour;

	public List<ArenaKnockoutsBattleBtnUIController> m_battleBtnsRoundOne = new List<ArenaKnockoutsBattleBtnUIController>();

	public List<ArenaKnockoutsBattleBtnUIController> m_battleBtnsRoundTwo = new List<ArenaKnockoutsBattleBtnUIController>();

	public List<ArenaKnockoutsBattleBtnUIController> m_battleBtnsRoundThree = new List<ArenaKnockoutsBattleBtnUIController>();

	public ArenaKnockoutsBattleBtnUIController m_battleBtnRoundFour;

	public ArenaKnockoutsFilterUIController m_filterUIController;

	public ArenaKnockoutsBuyTicketsUIController m_buyTicketsUIController;

	public ArenaKnockoutsBetUIController m_betUIController;

	public ArenaKnockoutsInfoUIController m_knockoutsInfoUIController;

	public ArenaKnockoutWatchBattleUIController m_watchBattlePanelUIController;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Money/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_coinAddButton;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Money/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_coinText;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Gold/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_diamondAddButton;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Gold/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_diamondText;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Ticket/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_ticketAddButton;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Ticket/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_ticketText;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Money", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_moneyUI;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Gold", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_diamondUI;

	[AutoBind("./OverAll/TopRoot/PlayerCurrency/Ticket", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_ticketUI;

	[AutoBind("./OverAll/TopRoot/RightTopGroup/SessionIcon/SessionNumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sessionNumberText;

	[AutoBind("./OverAll/TopRoot/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./OverAll/BottomRoot/LeftBottomGroup/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_filterButton;

	[AutoBind("./OverAll/BottomRoot/LeftBottomGroup/SessionButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_knockoutsInfoPanelButton;

	[AutoBind("./OverAll/BottomRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sessionInfoTipsTxt;

	[AutoBind("./OverAll/BottomRoot/LeftBottomGroup/FilterButton/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_filterBtnGroupTxt;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup1/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer1;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup1/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer2;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup2/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer3;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup2/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer4;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup3/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer5;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup3/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer6;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup4/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer7;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/TwoCompetitorsGroup4/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup1/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer9;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup1/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer10;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup2/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer11;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup2/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer12;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup3/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer13;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup3/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer14;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup4/CompetitorGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer15;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/TwoCompetitorsGroup4/CompetitorGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_competitorPlayer16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup1_2", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button1_2;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup3_4", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button3_4;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup1_4", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button1_4;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup5_6", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button5_6;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup7_8", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button7_8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup5_8", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button5_8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/ButtonGroup1_8", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button1_8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup1_2", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button9_10;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup3_4", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button11_12;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup1_4", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button9_12;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup5_6", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button13_14;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup7_8", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button15_16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup5_8", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button13_16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/ButtonGroup1_8", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button9_16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/MiddleRoot/CenterFrame/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button1_16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup1;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup2;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroupQuarter1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter1_2;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup3;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup4", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup4;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroupQuarter2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter3_4;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup5", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup5;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup6", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup6;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroupQuarter3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter5_6;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup7", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup7;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroup8", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroupQuarter4", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter7_8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroupSemiFinal1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupSemiFinal1_4;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/LeftPart/LineGroupSemiFinal2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupSemiFinal5_8;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup9;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup10;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroupQuarter1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter9_10;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup11;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup4", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup12;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroupQuarter2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter11_12;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup5", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup13;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup6", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup14;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroupQuarter3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter13_14;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup7", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup15;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroup8", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroup16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroupQuarter4", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupQuarter15_16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroupSemiFinal1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupSemiFinal9_12;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/RightPart/LineGroupSemiFinal2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineGroupSemiFinal13_16;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/MiddleRoot/LeftArrow", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_leftArrow;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/MiddleRoot/RightArrow", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rightArrow;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/MiddleRoot/CenterFrame", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_centerFrame;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/MiddleRoot/CenterFrame/TeamFinal1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_centerGroupText;

	[AutoBind("./Component/BuyDebtPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyTicketPanel;

	[AutoBind("./Component/DebtAmountPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_betPanel;

	[AutoBind("./Component/CompetitionInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_knockoutsInfoPanel;

	[AutoBind("./Component/FliterPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterPanel;

	[AutoBind("./OverAll/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./OverAll/ScrollView/Viewport/Content/MiddleRoot/CenterFrame/HeroGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_centerHeroImage;

	public int m_seasonId => ArenaKnockoutsHelper.GetCurrentOrBreakSeasonId();

	public event Action<ArenaKnockoutsBattleBtnUIController> EventOnWatchBattle;

	public event Action<ArenaKnockoutsBattleBtnUIController> EventOnReplayBattle;

	public event Action<ArenaKnockoutsPlayerItemUIController> EventOnOpenBetPanelBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLine();
		InitPlayerItemUI();
		InitFilterPanel();
		InitBuyTicketPanel();
		InitBetUI();
		InitKnockoutsInfoUI();
		InitBattleBtn();
		InitWatchBattleUIPanel();
		m_centerGroupTextTem = m_centerGroupText.text;
		m_filterfinalText = m_filterBtnGroupTxt.text;
	}

	public void SetGroupType(ArenaKnockoutsGroupType p1, bool p2)
	{
		m_filterUIController.SetButtonSelectUI(p1);
		if (m_currentGroupType == p1 && !p2)
		{
			return;
		}
		m_currentGroupType = p1;
		foreach (ArenaKnockoutsPlayerItemUIController knockoutsPlayerItemUIController in m_knockoutsPlayerItemUIControllerList)
		{
			knockoutsPlayerItemUIController.m_knockoutsGroupType = p1;
			knockoutsPlayerItemUIController.SetPlayerInfo(p1: true);
		}
		SetFilterBtnUI();
		RefreshKnockoutsUI(p1: true);
		Debug.Log($"赛程页设置当前显示的小组 groupType： {p1.ToString()}");
	}

	public void RefreshKnockoutsUI(bool p1)
	{
		Debug.Log("StartRefreshKnockoutsUI");
		foreach (ArenaKnockoutsPlayerItemUIController knockoutsPlayerItemUIController in m_knockoutsPlayerItemUIControllerList)
		{
			knockoutsPlayerItemUIController.RefreshUI(p1);
		}
		RefreshLineBtnUI();
		PeakArenaPlayOffMatchupInfo roundFourMatch = ArenaKnockoutsHelper.GetRoundFourMatch(m_currentGroupType);
		if (roundFourMatch != null)
		{
			SetCenterBattleUI(roundFourMatch);
		}
		else
		{
			Debug.LogError("No roundFourMatchInfo");
		}
		RefreshCurrencyUI();
		RefreshTipsTxt();
		m_betUIController.RefreshUI();
		Debug.Log("EndRefreshKnockoutsUI");
	}

	public UIProcess CreateUIProcess(CommonUIStateController p1, string p2)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(p1, p2, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void RefreshCurrencyUI()
	{
		if (ArenaKnockoutsHelper.IsTicketFuncActive())
		{
			m_ticketUI.SetActiveSafely(p2: true);
			m_ticketText.text = ArenaKnockoutsHelper.GetPlayerTotalTicketCount().ToString();
			m_ticketAddButton.SetActiveSafely(ArenaKnockoutsHelper.CanByJetton());
		}
		else
		{
			m_ticketUI.SetActiveSafely(p2: false);
		}
		m_coinText.text = ArenaKnockoutsHelper.GetPlayerCurrency(CurrencyType.CurrencyType_Gold).ToString();
		m_diamondText.text = ArenaKnockoutsHelper.GetPlayerCurrency(CurrencyType.CurrencyType_Crystal).ToString();
	}

	private void InitPlayerItemUI()
	{
		m_playerItemUIStateControllerList = new List<CommonUIStateController>
		{
			m_competitorPlayer1, m_competitorPlayer2, m_competitorPlayer3, m_competitorPlayer4, m_competitorPlayer5, m_competitorPlayer6, m_competitorPlayer7, m_competitorPlayer8, m_competitorPlayer9, m_competitorPlayer10,
			m_competitorPlayer11, m_competitorPlayer12, m_competitorPlayer13, m_competitorPlayer14, m_competitorPlayer15, m_competitorPlayer16
		};
		foreach (CommonUIStateController playerItemUIStateController in m_playerItemUIStateControllerList)
		{
			m_knockoutsPlayerItemUIControllerList.Add(GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsPlayerItemUIController>(playerItemUIStateController.gameObject));
		}
		for (int i = 0; i < m_knockoutsPlayerItemUIControllerList.Count; i++)
		{
			ArenaKnockoutsPlayerItemUIController controller = m_knockoutsPlayerItemUIControllerList.get_Item(i);
			controller.m_ticketButton.OnClick.RemoveAllListeners();
			controller.m_ticketButton.OnClick.AddListener(() =>
			{
				if (EventOnOpenBetPanelBtnClick != null)
				{
					EventOnOpenBetPanelBtnClick(controller);
				}
			});
			controller.m_matchIndexInGroup = i / 2;
			controller.m_playerIndexInMatch = i % 2;
		}
	}

	private void InitFilterPanel()
	{
		m_filterUIController = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsFilterUIController>(m_filterPanel.gameObject);
	}

	private void InitBuyTicketPanel()
	{
		m_buyTicketsUIController = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsBuyTicketsUIController>(m_buyTicketPanel.gameObject);
	}

	private void InitBetUI()
	{
		m_betUIController = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsBetUIController>(m_betPanel.gameObject);
	}

	private void InitKnockoutsInfoUI()
	{
		m_knockoutsInfoUIController = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsInfoUIController>(m_knockoutsInfoPanel.gameObject);
	}

	private void InitLine()
	{
		m_lineUIStateControllersRoundOne = new List<CommonUIStateController>
		{
			m_lineGroup1, m_lineGroup2, m_lineGroup3, m_lineGroup4, m_lineGroup5, m_lineGroup6, m_lineGroup7, m_lineGroup8, m_lineGroup9, m_lineGroup10,
			m_lineGroup11, m_lineGroup12, m_lineGroup13, m_lineGroup14, m_lineGroup15, m_lineGroup16
		};
		m_lineUIStateControllersRoundTwo = new List<CommonUIStateController> { m_lineGroupQuarter1_2, m_lineGroupQuarter3_4, m_lineGroupQuarter5_6, m_lineGroupQuarter7_8, m_lineGroupQuarter9_10, m_lineGroupQuarter11_12, m_lineGroupQuarter13_14, m_lineGroupQuarter15_16 };
		m_lineUIStateControllersRoundThree = new List<CommonUIStateController> { m_lineGroupSemiFinal1_4, m_lineGroupSemiFinal5_8, m_lineGroupSemiFinal9_12, m_lineGroupSemiFinal13_16 };
		m_lineUIStateControllersRoundFour = new List<CommonUIStateController> { m_leftArrow, m_rightArrow };
	}

	private void InitBattleBtn()
	{
		foreach (ButtonEx item in new List<ButtonEx> { m_button1_2, m_button3_4, m_button5_6, m_button7_8, m_button9_10, m_button11_12, m_button13_14, m_button15_16 })
		{
			m_battleBtnsRoundOne.Add(GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsBattleBtnUIController>(item.gameObject));
			RegisterBattleBtn(item);
		}
		foreach (ButtonEx item2 in new List<ButtonEx> { m_button1_4, m_button5_8, m_button9_12, m_button13_16 })
		{
			m_battleBtnsRoundTwo.Add(GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsBattleBtnUIController>(item2.gameObject));
			RegisterBattleBtn(item2);
		}
		foreach (ButtonEx item3 in new List<ButtonEx> { m_button1_8, m_button9_16 })
		{
			m_battleBtnsRoundThree.Add(GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsBattleBtnUIController>(item3.gameObject));
			RegisterBattleBtn(item3);
		}
		m_battleBtnRoundFour = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsBattleBtnUIController>(m_button1_16.gameObject);
		RegisterBattleBtn(m_button1_16);
	}

	private void InitWatchBattleUIPanel()
	{
		GameObject p = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaInBattleUIPrefab.prefab"), transform);
		m_watchBattlePanelUIController = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutWatchBattleUIController>(p);
		m_watchBattlePanelUIController.transform.SetParent(transform);
		m_watchBattlePanelUIController.GetComponent<CommonUIStateController>().SetToUIStateExtra("Close", p2: true);
	}

	private void RegisterBattleBtn(ButtonEx p1)
	{
		ArenaKnockoutsBattleBtnUIController uiController = p1.GetComponent<ArenaKnockoutsBattleBtnUIController>();
		uiController.m_button.OnClick.AddListener(() =>
		{
			switch (uiController.m_btnType)
			{
			case ArenaKnockoutsPlayerFightBtnType.Replay:
				if (EventOnReplayBattle != null)
				{
					EventOnReplayBattle(uiController);
				}
				break;
			case ArenaKnockoutsPlayerFightBtnType.Watch:
			case ArenaKnockoutsPlayerFightBtnType.WatchBattle:
				if (EventOnWatchBattle != null)
				{
					EventOnWatchBattle(uiController);
				}
				break;
			}
			Debug.Log($"BattleBtnClick：{uiController.m_btnType.ToString()} ");
		});
	}

	private void ReSetLineUI()
	{
		foreach (CommonUIStateController item in m_lineUIStateControllersRoundOne)
		{
			item.SetToUIStateExtra("Normal");
		}
		foreach (CommonUIStateController item2 in m_lineUIStateControllersRoundTwo)
		{
			item2.SetToUIStateExtra("Normal");
		}
		foreach (CommonUIStateController item3 in m_lineUIStateControllersRoundThree)
		{
			item3.SetToUIStateExtra("Normal");
		}
		foreach (CommonUIStateController item4 in m_lineUIStateControllersRoundFour)
		{
			item4.SetToUIStateExtra("Normal");
		}
	}

	private void ReSetBtnUI()
	{
		foreach (ArenaKnockoutsBattleBtnUIController item in m_battleBtnsRoundOne)
		{
			item.ResetBtn();
		}
		foreach (ArenaKnockoutsBattleBtnUIController item2 in m_battleBtnsRoundTwo)
		{
			item2.ResetBtn();
		}
		foreach (ArenaKnockoutsBattleBtnUIController item3 in m_battleBtnsRoundThree)
		{
			item3.ResetBtn();
		}
	}

	private void SetLineUI(ArenaKnockoutsPlayerState p1, int p2, int p3)
	{
		if (p2 >= 16 || p2 < 0)
		{
			Debug.LogError("playerItemIndex 索引错误");
			return;
		}
		CommonUIStateController commonUIStateController = null;
		commonUIStateController = p3 switch
		{
			1 => m_lineUIStateControllersRoundOne.get_Item(p2), 
			2 => m_lineUIStateControllersRoundTwo.get_Item(p2 / 2), 
			3 => m_lineUIStateControllersRoundThree.get_Item(p2 / 4), 
			_ => m_lineUIStateControllersRoundFour.get_Item(p2 / 8), 
		};
		if (commonUIStateController != null)
		{
			switch (p1)
			{
			case ArenaKnockoutsPlayerState.Win:
				commonUIStateController.SetToUIStateExtra("Winner", p2: true, p3: false);
				break;
			case ArenaKnockoutsPlayerState.Fail:
				commonUIStateController.SetToUIStateExtra("Normal", p2: true, p3: false);
				break;
			case ArenaKnockoutsPlayerState.Fighting:
				commonUIStateController.SetToUIStateExtra("Champion", p2: true, p3: false);
				break;
			default:
				commonUIStateController.SetToUIStateExtra("Normal", p2: true, p3: false);
				break;
			}
		}
		else
		{
			Debug.LogError("lineUiStateController = null");
		}
		Debug.Log($"SetLineUI playerItemIndex: {p2.ToString()}  round: {p3.ToString()} playerState: {p1.ToString()}");
	}

	private void SetBattleBtnUI(PeakArenaPlayOffMatchupInfo p1, int p2, int p3)
	{
		if (p2 >= 16 || p2 < 0)
		{
			Debug.LogError("playerItemIndex 索引错误");
			return;
		}
		switch (p3)
		{
		case 1:
			m_battleBtnsRoundOne.get_Item(p2 / 2).SetBtnByMatchInfo(m_currentGroupType, p1);
			break;
		case 2:
			m_battleBtnsRoundTwo.get_Item(p2 / 4).SetBtnByMatchInfo(m_currentGroupType, p1);
			break;
		case 3:
			m_battleBtnsRoundThree.get_Item(p2 / 8).SetBtnByMatchInfo(m_currentGroupType, p1);
			break;
		case 4:
			m_battleBtnRoundFour.SetBtnByMatchInfo(m_currentGroupType, p1);
			break;
		}
	}

	private void SetCenterBattleUI(PeakArenaPlayOffMatchupInfo p1)
	{
		ArenaKnockoutsMatchState matchState = ArenaKnockoutsHelper.GetMatchState(p1.MatchupId);
		Debug.Log($"SetCenterBattleUI: {matchState.ToString()}");
		if (m_currentGroupType == ArenaKnockoutsGroupType.Finals)
		{
			switch (matchState)
			{
			case ArenaKnockoutsMatchState.NoMatch:
			case ArenaKnockoutsMatchState.NotStarted:
				m_centerFrame.SetToUIStateExtra("Final1", p2: true, p3: false);
				break;
			case ArenaKnockoutsMatchState.Fighting:
				m_centerFrame.SetToUIStateExtra("Final3", p2: true, p3: false);
				break;
			case ArenaKnockoutsMatchState.HasResult:
				if (p1.WinnerId == "0")
				{
					m_centerFrame.SetToUIStateExtra("Final1", p2: true, p3: false);
					break;
				}
				SetCenterHeroImage(p1.WinnerId);
				m_centerFrame.SetToUIStateExtra("Final2", p2: true, p3: false);
				break;
			}
			return;
		}
		switch (matchState)
		{
		case ArenaKnockoutsMatchState.NoMatch:
		case ArenaKnockoutsMatchState.NotStarted:
			m_centerFrame.SetToUIStateExtra("TeamFinal1", p2: true, p3: false);
			m_centerGroupText.text = string.Format(m_centerGroupTextTem, ArenaKnockoutsHelper.GetGroupTxt(m_currentGroupType));
			break;
		case ArenaKnockoutsMatchState.Fighting:
			m_centerGroupText.text = string.Format(m_centerGroupTextTem, ArenaKnockoutsHelper.GetGroupTxt(m_currentGroupType));
			m_centerFrame.SetToUIStateExtra("TeamFinal3", p2: true, p3: false);
			break;
		case ArenaKnockoutsMatchState.HasResult:
			if (p1.WinnerId == "0")
			{
				m_centerFrame.SetToUIStateExtra("TeamFinal1", p2: true, p3: false);
				break;
			}
			SetCenterHeroImage(p1.WinnerId);
			m_centerFrame.SetToUIStateExtra("TeamFinal2", p2: true, p3: false);
			break;
		}
	}

	private void RefreshLineBtnUI()
	{
		Debug.Log("StartRefreshLineBtnUI");
		ReSetLineUI();
		ReSetBtnUI();
		int num = -1;
		for (int i = 0; i < m_knockoutsPlayerItemUIControllerList.Count; i++)
		{
			ArenaKnockoutsPlayerItemUIController arenaKnockoutsPlayerItemUIController = m_knockoutsPlayerItemUIControllerList.get_Item(i);
			if (arenaKnockoutsPlayerItemUIController.m_knockoutsPlayerInfo.IsEmpty)
			{
				Debug.Log($"playerItem.m_knockoutsPlayerInfo IsEmpty  playerIndex: {i.ToString()}");
				continue;
			}
			if (arenaKnockoutsPlayerItemUIController.m_knockoutsPlayerInfo.FirstRoundMatchUpInfo == null)
			{
				Debug.LogError($"playerItem.m_knockoutsPlayerInfo.FirstRoundMatchUpInfo is null playerIndex: {i.ToString()}");
				break;
			}
			int num2 = arenaKnockoutsPlayerItemUIController.m_knockoutsPlayerInfo.FirstRoundMatchUpInfo.MatchupId;
			int num3 = 1;
			while (true)
			{
				if (num != num2)
				{
					Debug.Log($"设置对战按钮 playerIndex: {i.ToString()}, round: {num3.ToString()}");
					SetBattleBtnUI(arenaKnockoutsPlayerItemUIController.m_knockoutsPlayerInfo.GetMatchUpInfo(num2), i, num3);
				}
				num = num2;
				ArenaKnockoutsPlayerState playerStateByMatch = arenaKnockoutsPlayerItemUIController.m_knockoutsPlayerInfo.GetPlayerStateByMatch(num2);
				Debug.Log(string.Format("GetPlayerStateByMatch PlayerIndex: " + i + " Round: " + num3 + "MatchId: " + num2 + "PlayerState:" + playerStateByMatch));
				if (playerStateByMatch == ArenaKnockoutsPlayerState.Win)
				{
					SetLineUI(playerStateByMatch, i, num3);
					num3++;
					if (num3 > 4)
					{
						break;
					}
					num2 = arenaKnockoutsPlayerItemUIController.m_knockoutsPlayerInfo.GetMatchUpInfo(num2).NextMatchupId;
					continue;
				}
				SetLineUI(playerStateByMatch, i, num3);
				break;
			}
		}
	}

	private void RefreshTipsTxt()
	{
		Debug.Log($"开始刷新底部Tips 赛季id： {m_seasonId.ToString()}");
		if (ArenaKnockoutsHelper.CheckArenaRoundFinish(8))
		{
			Debug.Log($"当前赛季淘汰赛已结束");
			m_sessionInfoTipsTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOffMatchEnd);
			return;
		}
		int currentPlayOffRound = ArenaKnockoutsHelper.GetCurrentPlayOffRound();
		Debug.Log($"currentRoundIndex{currentPlayOffRound.ToString()}");
		if (currentPlayOffRound == -1 || currentPlayOffRound == 0 || ArenaKnockoutsHelper.CheckArenaRoundFinish(currentPlayOffRound))
		{
			int nextNotFinishRound = ArenaKnockoutsHelper.GetNextNotFinishRound();
			string roundTextByIndex = ArenaKnockoutsHelper.GetRoundTextByIndex(nextNotFinishRound);
			if (!ArenaKnockoutsHelper.GetRoundStartTime(m_seasonId, nextNotFinishRound, out var p))
			{
				Debug.LogError($"无法获取轮次开始时间 赛季id： {m_seasonId.ToString()}  轮次： {nextNotFinishRound.ToString()}");
				m_sessionInfoTipsTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOffMatchEnd);
				return;
			}
			Debug.Log($"当前赛季淘汰赛未结束  下轮未开始 赛季id： {m_seasonId.ToString()}  下个轮次： {nextNotFinishRound.ToString()}");
			m_sessionInfoTipsTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOffSchedule), roundTextByIndex, p.Month.ToString(), p.Day.ToString(), p.ToString("HH:mm"));
		}
		else
		{
			Debug.Log($"当前赛季淘汰赛未结束  某轮进行中 赛季id： {m_seasonId.ToString()}  轮次： {currentPlayOffRound.ToString()}");
			string roundTextByIndex2 = ArenaKnockoutsHelper.GetRoundTextByIndex(currentPlayOffRound);
			m_sessionInfoTipsTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOffOnSchedule), roundTextByIndex2);
		}
	}

	private void SetFilterBtnUI()
	{
		if (m_currentGroupType == ArenaKnockoutsGroupType.Finals)
		{
			m_filterBtnGroupTxt.text = m_filterfinalText;
			return;
		}
		ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_DivideGroup);
		string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_DivideGroup), ArenaKnockoutsHelper.GetGroupTxt(m_currentGroupType));
		m_filterBtnGroupTxt.text = text;
	}

	private void SetCenterHeroImage(string p1)
	{
		UserSummary userSummaryFromId = ArenaKnockoutsHelper.GetUserSummaryFromId(p1);
		if (userSummaryFromId == null)
		{
			Debug.LogError("Winner userSummary is null");
			return;
		}
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(userSummaryFromId.HeadIcon);
		Debug.Log($"SetCenterHeroImage  headImgStr: {headSmallIconNameByHeadIcon}");
		m_centerHeroImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
	}
}
