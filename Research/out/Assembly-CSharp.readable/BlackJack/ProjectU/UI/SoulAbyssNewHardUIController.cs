using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardUIController : UIControllerBase
{
	private SoulAbyssNewHardFirstHalfUIController m_firstHalfPanelCtrl;

	private SoulAbyssNewHardLastHalfUIController m_lastHalfPanelCtrl;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private PopWindowPositionAdjustComponent m_buffDescPanelPosAdjust;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/MenuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quickButton;

	[AutoBind("./Root/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankButton;

	[AutoBind("./Root/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Root/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./Root/RightBottomButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./Root/NameGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNameText;

	[AutoBind("./Root/NameGroup/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossActorSignImage;

	[AutoBind("./Root/NameGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossDetailButton;

	[AutoBind("./Root/DaysLeftPanel/UPGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_firstHalfButton;

	[AutoBind("./Root/DaysLeftPanel/UPGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_firstHalfButtonStateCtrl;

	[AutoBind("./Root/DaysLeftPanel/DownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lastHalfButton;

	[AutoBind("./Root/DaysLeftPanel/DownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lastHalfButtonStateCtrl;

	[AutoBind("./Root/DaysLeftPanel/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_refreshTimeText;

	[AutoBind("./Root/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffDescPanelStateCtrl;

	[AutoBind("./Root/DescPrefab/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buffDescPanelCloseButton;

	[AutoBind("./Root/DescPrefab/Group1/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffDescText;

	[AutoBind("./Root/DescPrefab/Group1/Icon (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buffDescImage;

	public SoulAbyssNewHardFirstHalfUIController FirstHalfCtrl => m_firstHalfPanelCtrl;

	public SoulAbyssNewHardLastHalfUIController LastHalfCtrl => m_lastHalfPanelCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_firstHalfPanelCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardFirstHalfUIController>(gameObject);
		m_lastHalfPanelCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardLastHalfUIController>(gameObject);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyRoot);
		m_currencyCtrl.Init(0, null);
		m_buffDescPanelPosAdjust = m_buffDescPanelStateCtrl.gameObject.AddComponent<PopWindowPositionAdjustComponent>();
		m_buffDescPanelPosAdjust.Init(new Vector2(0f, 1.2f));
		ShowOrHideBuffDescPanel(p1: false, p2: true);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(AbyssChallengeRoundInfo p1, int p2, bool p3)
	{
		m_currencyCtrl.Refresh();
		ConfigDataAbysslChallengeHalfPartInfo configDataAbysslChallengeHalfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(p2);
		m_firstHalfButtonStateCtrl.SetToUIStateExtra(configDataAbysslChallengeHalfPartInfo.IsFirstHalf ? "Selected" : "Unselected", p2: false, p3);
		m_lastHalfButtonStateCtrl.SetToUIStateExtra(configDataAbysslChallengeHalfPartInfo.IsFirstHalf ? "Unselected" : "Selected", p2: false, p3);
		ConfigDataAbysslChallengeBattleSceneInfo configDataAbysslChallengeBattleSceneInfo = null;
		if (configDataAbysslChallengeHalfPartInfo.IsFirstHalf)
		{
			m_panelStateCtrl.SetToUIStateExtra("FirstHalf", p2: false, p3);
			m_firstHalfPanelCtrl.UpdatePanel(p1);
			ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(p1.FirstBattlePoolId);
			configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(configDataAbysslChallengeBattlePoolInfo.BattleSceneId);
		}
		else
		{
			m_panelStateCtrl.SetToUIStateExtra("SecondHalf", p2: false, p3);
			m_lastHalfPanelCtrl.UpdatePanel(p1);
			configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(p1.SecondBattleSceneId);
		}
		if (configDataAbysslChallengeBattleSceneInfo != null)
		{
			m_bossNameText.SetTextSafely(configDataAbysslChallengeBattleSceneInfo.Name);
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataAbysslChallengeBattleSceneInfo.MonsterSignActor.GetValueSafely(0, ActorSign.ActorSign_Unknow));
			m_bossActorSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
		}
		UpdateTime(p1);
	}

	private void UpdateTime(AbyssChallengeRoundInfo p1)
	{
		m_refreshTimeText.SetTextSafely(UIUtility.TimeSpanToString2(p1.EndTime - GameStaticVar.playerContext.GetCurrServerTime()) + ConfigDataUtils._0024thb(StringTableId.StringTableId_RefreshAfterwards));
	}

	public void UpdateBuffDescPanel(int p1, GameObject p2)
	{
		ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(p1);
		if (configDataAbysslChallengeAchieveAssistInfo != null)
		{
			m_buffDescImage.sprite = AssetUtility.GetSprite(configDataAbysslChallengeAchieveAssistInfo.Icon);
			m_buffDescText.SetTextSafely($"「{configDataAbysslChallengeAchieveAssistInfo.AssistName}」{configDataAbysslChallengeAchieveAssistInfo.AssistDesc}");
		}
		m_buffDescPanelPosAdjust.AdjustPosition(p2);
		ShowOrHideBuffDescPanel(p1: true, p2: false);
	}

	public void ShowOrHideBuffDescPanel(bool p1, bool p2)
	{
		m_buffDescPanelStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2);
	}
}
