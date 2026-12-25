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

public class ArenaUIController : UIControllerBase
{
	private bool m_refreshBoxIsShow;

	private ArenaWinPointRewardUIController m_arenaWinPointRewardUIController;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./TopRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./TopRoot/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_explainButton;

	[AutoBind("./TopRoot/MainButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_mainButton;

	[AutoBind("./LeftRoot/PlayerInfoGroup/LevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_arenaRewardButton;

	[AutoBind("./LeftRoot/PlayerInfoGroup/LevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./LeftRoot/PlayerInfoGroup/IntegralGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_integralValueText;

	[AutoBind("./LeftRoot/PlayerInfoGroup/FiveActorPowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_fiveActorPowerText;

	[AutoBind("./LeftRoot/PlayerInfoGroup/WinRateGroup/WinTimes/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_winTimesText;

	[AutoBind("./LeftRoot/PlayerInfoGroup/WinRateGroup/LoseTimes/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_loseTimesText;

	[AutoBind("./LeftRoot/PlayerInfoGroup/WinRateGroup/WinRateValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_winRateValueText;

	[AutoBind("./LeftRoot/PlayerInfoGroup/ArenaReportButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_arenaReportButton;

	[AutoBind("./LeftRoot/PlayerInfoGroup/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_achievementButton;

	[AutoBind("./LeftRoot/PlayerInfoGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_rankButton;

	[AutoBind("./LeftRoot/PlayerInfoGroup/RankGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rankValueText;

	[AutoBind("./LeftRoot/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_refreshButton;

	[AutoBind("./LeftRoot/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_sweepButton;

	[AutoBind("./BottomRoot/ButtonGroup/DefendMapButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_defendMapButton;

	[AutoBind("./BottomRoot/ButtonGroup/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_shopButton;

	[AutoBind("./BottomRoot/WinPointRewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_winPointRewardGroup;

	[AutoBind("./CenterRoot/PlayerGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_playerGroup;

	[AutoBind("./CenterRoot/PlayerGroup/LeftPlayer", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_leftOpponentButton;

	[AutoBind("./CenterRoot/PlayerGroup/LeftPlayer/CharGroup/UnderMaskImage/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_leftOpponentHeadIcon;

	[AutoBind("./CenterRoot/PlayerGroup/LeftPlayer/InfoGroup/IntegralText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftOpponentIntegralText;

	[AutoBind("./CenterRoot/PlayerGroup/LeftPlayer/InfoGroup/PowerText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftOpponentPowerText;

	[AutoBind("./CenterRoot/PlayerGroup/LeftPlayer/NameGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftOpponentLevelText;

	[AutoBind("./CenterRoot/PlayerGroup/LeftPlayer/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftOpponentNameText;

	[AutoBind("./CenterRoot/PlayerGroup/RightPlayer", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_rightOpponentButton;

	[AutoBind("./CenterRoot/PlayerGroup/RightPlayer/CharGroup/UnderMaskImage/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rightOpponentHeadIcon;

	[AutoBind("./CenterRoot/PlayerGroup/RightPlayer/InfoGroup/IntegralText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightOpponentIntegralText;

	[AutoBind("./CenterRoot/PlayerGroup/RightPlayer/InfoGroup/PowerText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightOpponentPowerText;

	[AutoBind("./CenterRoot/PlayerGroup/RightPlayer/NameGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightOpponentLevelText;

	[AutoBind("./CenterRoot/PlayerGroup/RightPlayer/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rightOpponentNameText;

	[AutoBind("./CenterRoot/PlayerGroup/MysteryPlayer", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_mysteryOpponentButton;

	[AutoBind("./CenterRoot/PlayerGroup/MysteryPlayer/CharGroup/UnderMaskImage/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_mysteryHeadIcon;

	[AutoBind("./CenterRoot/PlayerGroup/MysteryPlayer/DebugText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mysteryDebugText;

	[AutoBind("./Component/ArenaRefreshUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_refreshOpponentUIState;

	[AutoBind("./Component/ArenaRefreshUIPrefab/Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_refreshOpponentConfirmButton;

	[AutoBind("./Component/ArenaRefreshUIPrefab/Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_refreshOpponentCancelButton;

	[AutoBind("./Component/ArenaRefreshUIPrefab/Detail/CostTextGroup/CoinNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_refreshOpponentCoinNum;

	[AutoBind("./Component/ArenaRefreshUIPrefab/Detail/RemainTextGroup/RemainNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_refreshOpponentRemainNum;

	[AutoBind("./Component/ArenaRefreshUIPrefab/Detail/AutoTimeTextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_refreshOpponentTimeText;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_arenaWinPointRewardUIController = GameObjectUtility.AddControllerToGameObject<ArenaWinPointRewardUIController>(m_winPointRewardGroup);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_arenaWinPointRewardUIController != null)
		{
			m_arenaWinPointRewardUIController.Clear();
		}
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePlayerInfo(ArenaPlayerInfo p1)
	{
		ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonLevelInfo(p1.Level);
		if (configDataArenaSeasonLevelInfo != null)
		{
			m_levelText.text = ConfigDataUtils._0024Shb(configDataArenaSeasonLevelInfo.LevelTextStrKey);
		}
		m_fiveActorPowerText.text = PlayerContext.GamePlayer._0024IND().ToString();
		m_integralValueText.text = p1.Points.ToString();
		m_winTimesText.text = p1.ThisWeekVictoryTimes.ToString();
		m_loseTimesText.text = (p1.ThisWeekTotalBattleTimes - p1.ThisWeekVictoryTimes).ToString();
		if (p1.ThisWeekTotalBattleTimes > 0)
		{
			m_winRateValueText.text = $"{Mathf.FloorToInt((float)p1.ThisWeekVictoryTimes * 100f / (float)p1.ThisWeekTotalBattleTimes)}%";
		}
		else
		{
			m_winRateValueText.text = "0%";
		}
		m_arenaWinPointRewardUIController.UpdatePointRewardPanel(p1);
		m_rankValueText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaRankNum), p1.MineRank);
		UpdateOpponentListInfo(p1.Opponents);
		m_sweepButton.SetActiveSafely(ArenaHelper._0024oeb(p1: false));
	}

	public void UpdateOpponentListInfo(List<ArenaPlayerSimpleInfo> p1)
	{
		if (p1.Count < 3)
		{
			Debug.LogError("[Arena] 竞技场进攻对手初始化失败");
			m_playerGroup.SetActiveSafely(p2: false);
			return;
		}
		m_playerGroup.SetActiveSafely(p2: true);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(9999970);
		m_mysteryHeadIcon.sprite = ((configDataCharacterShowInfo != null) ? AssetUtility.GetSprite(configDataCharacterShowInfo.Head) : null);
		m_rightOpponentHeadIcon.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.get_Item(1).HeadIcon, p1.get_Item(1).BattleShowIcon));
		m_rightOpponentIntegralText.text = p1.get_Item(1).ArenaPoints.ToString();
		m_rightOpponentPowerText.text = p1.get_Item(1).DefensiveBattlePower.ToString();
		m_rightOpponentLevelText.text = p1.get_Item(1).Level.ToString();
		m_rightOpponentNameText.text = p1.get_Item(1).Name;
		m_leftOpponentHeadIcon.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.get_Item(2).HeadIcon, p1.get_Item(2).BattleShowIcon));
		m_leftOpponentIntegralText.text = p1.get_Item(2).ArenaPoints.ToString();
		m_leftOpponentPowerText.text = p1.get_Item(2).DefensiveBattlePower.ToString();
		m_leftOpponentLevelText.text = p1.get_Item(2).Level.ToString();
		m_leftOpponentNameText.text = p1.get_Item(2).Name;
	}

	public void ShowOrHideRefreshOpponentBox(ArenaPlayerInfo p1, bool p2)
	{
		if (p2)
		{
			m_refreshBoxIsShow = true;
			UpdateRefreshTime(p1);
			m_refreshOpponentCoinNum.text = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice).ToString();
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaOpponentManualFlushMaxNums);
			int num2 = num - p1.ManualFlushOpponentTimes;
			m_refreshOpponentRemainNum.text = string.Format((num2 == 0) ? "<color=#FF4040FF>{0}</color>/{1}" : "{0}/{1}", num2, num);
			m_refreshOpponentUIState.SetToUIStateExtra("Show");
			m_refreshOpponentUIState.SetActiveSafely(p2: true);
		}
		else
		{
			m_refreshBoxIsShow = false;
			m_refreshOpponentUIState.SetActiveSafely(p2: false);
		}
	}

	public void UpdateRefreshTime(ArenaPlayerInfo p1)
	{
		if (m_refreshBoxIsShow && p1 != null)
		{
			TimeSpan p2 = p1.NextFlushOpponentTime - GameStaticVar.gamePlayer._0024PUd();
			m_refreshOpponentTimeText.text = UIUtility.TimeSpanToString3(p2);
		}
	}

	public void UpdateRedPoint()
	{
		ArenaPlayerInfo p = PlayerContext.GamePlayer._0024lHD();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_LEVEL, ArenaHelper._0024Oeb(p) ? 1 : 0);
		ArenaHelper._0024reb(p);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ARENA_REPORT, ArenaHelper._0024peb(p) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ARENA_ACHIEVEMENT, ArenaHelper._0024qeb(p) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ARENA_DEFEND, (ArenaHelper._0024seb(p) || ArenaHelper._0024Teb(p)) ? 1 : 0);
	}
}
