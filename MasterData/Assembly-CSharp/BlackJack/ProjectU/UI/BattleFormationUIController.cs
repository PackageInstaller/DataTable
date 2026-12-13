using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFormationUIController : FormationUIControllerBase
{
	public List<SimpleHeroItemController> m_simpleHeroItems = new List<SimpleHeroItemController>();

	private BattleTeamUIController m_battleTeamUIController;

	private JiuRuFetterFormationUIController m_jiuRuFetterFormationUIController;

	private GuildBattleFetterUIController m_guildBattleFetterUIController;

	public BattleFormationFaBaoGroupUIController m_faBaoGroupUIController;

	private BattleFormationRiftBufUICtrl m_riftBufUICtrl;

	public SBVBeastRightUIInFormation m_beastRightUIInFormation;

	public bool m_isShowBeastRightUI;

	public SBVBeastSelectDescUI m_beastSelectDescUI;

	public FaBaoChallengeTipUIController m_faBaoChallengeTipUI;

	private ReinforceFormationUICtrl m_reinforceFormationUICtrl;

	private List<Image> m_reinforceHeroIcons;

	private BattleLingHangSkillUIController m_lingHangSkillUICtrl;

	[AutoBind("./TopInfo", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_topInfo;

	[AutoBind("./TopInfo/BattleWinConditionRoot/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_conditionText;

	[AutoBind("./TopInfo/ArmyGroup/Detail/PlacementButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_placementButton;

	[AutoBind("./TopInfo/CombatPowerRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_combatPowerRoot;

	[AutoBind("./TopInfo/BattleTipGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_battleTipUIState;

	[AutoBind("./TeamUIDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_teamUIDummy;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_margin;

	[AutoBind("./Margin/MenuButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_menuButtonButton;

	[AutoBind("./Margin/LeftButtonGroup/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_chatButton;

	[AutoBind("./Margin/LeftButtonGroup/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_chatUIState;

	[AutoBind("./Margin/LeftButtonGroup/ActorOrderButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_actorOrderButton;

	[AutoBind("./Margin/LeftButtonGroup/ZhuLiButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_friendHelperBtn;

	[AutoBind("./Margin/LeftButtonGroup/ZhuLiButton/BorderImage", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_botGameAssistIcon;

	[AutoBind("./Margin/LeftButtonGroup/MagicTreasureGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_faBaoGroup;

	[AutoBind("./Margin/LeftButtonGroup/YongBingButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_yongBingBtn;

	[AutoBind("./Margin/LeftButtonGroup/YongBingButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_yongBingState;

	[AutoBind("./Margin/LeftButtonGroup/YongBingButton/HintGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_yongBingHintState;

	[AutoBind("./Margin/LeftButtonGroup/XunZiButton", AutoBindAttribute.InitState.Inactive, false)]
	protected ButtonEx m_xunZiButton;

	[AutoBind("./Margin/LeftButtonGroup/CouponButton", AutoBindAttribute.InitState.Inactive, false)]
	protected ButtonEx m_couponButton;

	[AutoBind("./Margin/LeftButtonGroup/CouponButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_couponButtonTxt;

	[AutoBind("./Margin/ContinueBattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_continueBattleGroup;

	[AutoBind("./Margin/ContinueBattleGroup/ContinueBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_continueBattleButton;

	[AutoBind("./Margin/ContinueBattleGroup/ContinueBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_continueUIState;

	[AutoBind("./Margin/ContinueBattleGroup/EnergyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_energyValueText;

	[AutoBind("./Margin/ContinueBattleGroup/CountDownText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_countDownText;

	[AutoBind("./Margin/CountDownTip", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_countDownTip;

	[AutoBind("./Margin/CountDownTip/TextState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_textState;

	[AutoBind("./Margin/CountDownTip/Detail/TextGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_textNumUIState;

	[AutoBind("./Margin/CountDownTip/Detail/TextGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_textNum;

	[AutoBind("./Margin/StrategyButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_strategyButton;

	[AutoBind("./Components2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_components2Transform;

	[AutoBind("./BottomRoot/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_startButton;

	[AutoBind("./BottomRoot/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_startButtonUIState;

	[AutoBind("./BottomRoot/TeamReadyTips", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_teamReadyTipUIState;

	[AutoBind("./Components/GMPanel", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_gmPanel;

	[AutoBind("./Components/GMPanel/EnemyFormation", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_enemyFormationToggle;

	[AutoBind("./BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_assistBuffGroup;

	[AutoBind("./BuffGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_assistBuffName;

	[AutoBind("./BuffGroup/DescScroll/Viewport/Content/Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_assistBuffDesc;

	[AutoBind("./Components/JiuRuFetterGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_jiuRuFetterGroup;

	[AutoBind("./BottomRoot/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_heroGroup;

	[AutoBind("./BottomRoot/EnemyHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_enemyHeroGroup;

	[AutoBind("./BottomRoot/EnemyHeroGroup/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_content;

	[AutoBind("./Prefab/SimpleHeroItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_simpleHeroItem;

	[AutoBind("./BottomRoot/AssistChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_switchAssistOrBeastButton;

	[AutoBind("./Margin/LeftButtonGroup/ZhuLiAndMagicTreasureGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_friendAidAndFabaoGroup;

	[AutoBind("./ConditionGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_fabaoChallengeTipGroup;

	[AutoBind("./BattlefieldGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_battlefieldGroup;

	[AutoBind("./TopInfo/relic", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_relic;

	[AutoBind("./TopInfo/relic/Lingqi/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_relicIcon;

	[AutoBind("./TopInfo/relic/Lingqi/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_relicDescText;

	[AutoBind("./TopInfo/relic/LingqiTask", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_relicMissionBtn;

	[AutoBind("./TopInfo/relic/LingqiTask/TextShu", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_relicMissionText;

	[AutoBind("./BottomRoot/HouYuanGroup", AutoBindAttribute.InitState.Inactive, false)]
	private ButtonEx m_reinforceButton;

	[AutoBind("./BottomRoot/HouYuanGroup/AddGroup/Add01/SimpleHeroItem/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image reinforceHeroIcon0;

	[AutoBind("./BottomRoot/HouYuanGroup/AddGroup/Add02/SimpleHeroItem/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image reinforceHeroIcon1;

	[AutoBind("./BottomRoot/HouYuanGroup/AddGroup/Add03/SimpleHeroItem/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image reinforceHeroIcon2;

	public ReinforceFormationUICtrl ReinforceFormationUICtrl
	{
		get
		{
			if (m_reinforceFormationUICtrl == null)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleHouYuanUIPrefab.prefab"), m_components2Transform);
				m_reinforceFormationUICtrl = GameObjectUtility.AddControllerToGameObject<ReinforceFormationUICtrl>(gameObject);
			}
			return m_reinforceFormationUICtrl;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_startButtonUIState.SetToUIStateExtra("Confirm");
		m_actorOrderButton.SetActiveSafely(!BattleStaticVar.isTeamUpMode && BattleStaticVar.battleType != BattleType.BattleType_SkillEffectPreview);
		m_countDownTip.SetToUIStateExtra("Close", true, false);
		if (BattleStaticVar.battleType != BattleType.BattleType_SkillEffectPreview)
		{
			m_chatUIState.SetToUIStateExtra(BattleHelper._0024NUb(_1: false) ? "Expression" : "Chat");
		}
		else
		{
			m_combatPowerRoot.SetActiveSafely(_1: false);
			m_chatButton.SetActiveSafely(_1: false);
			AssistUICtrl.SetActiveSafely(_1: false);
		}
		m_xunZiButton.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_Crossword);
		m_couponButton.SetActiveSafely(BattleHelper._0024Dvb());
		m_couponButtonTxt.SetTextSafely(BagUtilty.GetWorldRiftBattleTicketNum());
		m_yongBingBtn.SetActiveSafely(_1: false);
		if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattleAttack)
		{
			GameObject assetInContainer = GetAssetInContainer<GameObject>("GuildBattleFetterUIPrefab");
			m_guildBattleFetterUIController = GameObjectUtility.AddControllerToGameObject<GuildBattleFetterUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_margin));
			m_guildBattleFetterUIController.UpdateTitleText(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleEnemyFetter));
			m_guildBattleFetterUIController.UpdateFetterButtonUIState(_1: true);
			m_guildBattleFetterUIController.Show();
		}
		InitBeastUI();
		InitBattleAssistModeUI();
		InitRiftBufUI();
		InitReinforceUI();
		InitCtriditionalStyleEveInfo();
		switch (Singleton<BattleManager>.Instance.mainBattle._0024gdd().BattleRule)
		{
		case BattleRuleType.BattleRuleType_NormalTeamBNpcFirst:
			m_battleTipUIState.SetToUIStateExtra("enemy");
			break;
		case BattleRuleType.BattleRuleType_RotationTeamAFirst:
			m_battleTipUIState.SetToUIStateExtra("commute");
			break;
		default:
			m_battleTipUIState.SetActiveSafely(_1: false);
			break;
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (m_battleTeamUIController != null)
		{
			m_battleTeamUIController.Clear();
		}
		if (m_jiuRuFetterFormationUIController != null)
		{
			m_jiuRuFetterFormationUIController.Clear();
		}
		if (m_faBaoGroupUIController != null)
		{
			m_faBaoGroupUIController.Clear();
			m_faBaoGroupUIController = null;
		}
		if (m_lingHangSkillUICtrl != null)
		{
			m_lingHangSkillUICtrl.Clear();
		}
	}

	public override void UpdateFormationWinCondition(string _1)
	{
		m_conditionText.text = _1;
	}

	public void UpdateGMFormationPanel(bool _1)
	{
		m_gmPanel.SetActiveSafely(_1);
	}

	public override void EnableOrDisableButton(bool _1)
	{
		base.EnableOrDisableButton(_1);
		m_startButton.interactable = _1;
		m_placementButton.interactable = _1;
		m_enemyFormationToggle.interactable = _1;
		m_strategyButton.interactable = _1;
	}

	public void UpdateForamtionTeamPlayer()
	{
		if (m_battleTeamUIController == null)
		{
			GameObject assetInContainer = GetAssetInContainer<GameObject>("BattleTeamUIPrefab");
			m_battleTeamUIController = GameObjectUtility.AddControllerToGameObject<BattleTeamUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_teamUIDummy));
		}
		m_battleTeamUIController.UpdateTeamPlayers();
	}

	public void UpdateAssistBuffInfo()
	{
		m_assistBuffGroup.SetActiveSafely(_1: false);
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_Mountain:
			UpdateMountainBuffUI();
			break;
		case BattleType.BattleType_ArenaAttack:
		case BattleType.BattleType_ArenaBattle:
			UpdateArenaBuffUI();
			break;
		case BattleType.BattleType_JiuruTower:
			UpdateJiuRuTowerAffixBuffInfo();
			break;
		case BattleType.BattleType_SelfBuildSect:
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			UpdateSbSectStrategyUI();
			break;
		case BattleType.BattleType_JiuruCompanion:
			UpdateJiuRuCompanionBuffInfo();
			break;
		case BattleType.BattleType_WuDaoCup:
			UpdateWuDaoCupBuffInfo();
			break;
		case BattleType.BattleType_SixXuanXu:
			UpdateSixXuanXuBuffInfo();
			break;
		}
		UpdateAssistBuffScrollRect();
	}

	public void UpdateView()
	{
		m_strategyButton.SetActiveSafely(BattleHelper._0024IUb());
		UpdateRelicUI();
	}

	public void UpdateLingHangSkillInfo(int _1)
	{
		if (!BattleHelper._0024uUb() || _1 <= 0)
		{
			if (m_lingHangSkillUICtrl != null)
			{
				m_lingHangSkillUICtrl.UpdateView(0);
			}
			return;
		}
		if (m_lingHangSkillUICtrl == null)
		{
			m_lingHangSkillUICtrl = BattleLingHangSkillUIController.Create(m_topInfo, _1: true);
		}
		m_lingHangSkillUICtrl.UpdateView(_1);
	}

	private void UpdateMountainBuffUI()
	{
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024JYD();
		int num = 0;
		if (enumerable != null && enumerable.Any())
		{
			num = enumerable.First();
		}
		ConfigDataMountainAssistCampInfo configDataMountainAssistCampInfo = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(num);
		if (configDataMountainAssistCampInfo != null)
		{
			m_assistBuffName.text = ConfigDataUtils._0024MGb(configDataMountainAssistCampInfo.NameStrKey);
			m_assistBuffDesc.text = ConfigDataUtils._0024MGb(configDataMountainAssistCampInfo.DescStrKey);
			m_assistBuffGroup.SetActiveSafely(_1: true);
		}
	}

	private void UpdateArenaBuffUI()
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(Singleton<BattleManager>.Instance.mainBattle._0024gdd().AttackBatteAssistId);
		if (configDataBattleAssistInfo != null)
		{
			m_assistBuffName.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.SceneNameStrKey);
			m_assistBuffDesc.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey);
			m_assistBuffGroup.SetActiveSafely(_1: true);
		}
	}

	private void UpdateSbSectStrategyUI()
	{
		Debug.Log("UpdateSbSectStrategyUI");
		int num = GameStaticVar.gamePlayer._0024IJd(3);
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num);
		if (configDataBattleAssistInfo == null)
		{
			m_assistBuffGroup.SetActiveSafely(_1: false);
			return;
		}
		m_assistBuffName.text = configDataBattleAssistInfo.AssistName;
		m_assistBuffDesc.text = configDataBattleAssistInfo.AssistDesc;
		m_assistBuffGroup.SetActiveSafely(_1: true);
	}

	private void UpdateJiuRuTowerAffixBuffInfo()
	{
		string text = string.Empty;
		int num = GameStaticVar.playerContext.GamePlayer._0024IJd(1);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (configDataJiuruTowerLevelInfo.SubLevelList != null && configDataJiuruTowerLevelInfo.SubLevelList.Count > 0)
		{
			int num2 = GameStaticVar.playerContext.GamePlayer._0024IJd(2);
			ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num2);
			if (configDataJiuruSubLevelInfo != null)
			{
				list.AddRange(configDataJiuruSubLevelInfo.AffixIdList);
			}
		}
		else
		{
			list.AddRange(configDataJiuruTowerLevelInfo.AffixIdList);
		}
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuTowerAffixTitlePattern);
		bool flag = true;
		foreach (int item in list)
		{
			ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(item);
			if (configDataJiuruAffixInfo != null && configDataJiuruAffixInfo.Visible)
			{
				string arg = string.Format(format, configDataJiuruAffixInfo.Name);
				text += string.Format("{0}{1}{2}", (!flag) ? "\n" : string.Empty, arg, configDataJiuruAffixInfo.Desc);
				flag = false;
			}
		}
		m_assistBuffName.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuTowerAffixTitleValue);
		m_assistBuffDesc.text = text;
		m_assistBuffGroup.SetActiveSafely(_1: true);
	}

	private void UpdateJiuRuCompanionBuffInfo()
	{
		string text = string.Empty;
		int num = GameStaticVar.playerContext.GamePlayer._0024IJd(0);
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(num);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		list.AddRange(configDataJiuruCompanionLevelInfo.AffixList);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuTowerAffixTitlePattern);
		bool flag = true;
		foreach (int item in list)
		{
			ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(item);
			if (configDataJiuruCompanionAffixInfo != null && configDataJiuruCompanionAffixInfo.Visible)
			{
				string arg = string.Format(format, configDataJiuruCompanionAffixInfo.Name);
				text += string.Format("{0}{1}{2}", (!flag) ? "\n" : string.Empty, arg, configDataJiuruCompanionAffixInfo.Desc);
				flag = false;
			}
		}
		m_assistBuffName.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuCompanionAffixTitle);
		m_assistBuffDesc.text = text;
		m_assistBuffGroup.SetActiveSafely(!string.IsNullOrEmpty(text));
	}

	private void UpdateWuDaoCupBuffInfo()
	{
		string text = string.Empty;
		int num = GameStaticVar.playerContext.GamePlayer._0024IJd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num);
		if (configDataWuDaoCupLevelInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		list.AddRange(configDataWuDaoCupLevelInfo.AffixList);
		bool flag = true;
		foreach (int item in list)
		{
			ConfigDataWuDaoCupAffixInfo configDataWuDaoCupAffixInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupAffixInfo(item);
			if (configDataWuDaoCupAffixInfo != null)
			{
				text = text + ((!flag) ? "\n" : string.Empty) + configDataWuDaoCupAffixInfo.Desc;
				flag = false;
			}
		}
		m_assistBuffName.text = StringTableId.StringTableId_WuDaoCupTip3.GetString();
		m_assistBuffDesc.text = text;
		m_assistBuffGroup.SetActiveSafely(!string.IsNullOrEmpty(text));
	}

	private void UpdateSixXuanXuBuffInfo()
	{
		int num = GameStaticVar.playerContext.GamePlayer._0024IJd(0);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (configDataSixXuanXuLevelInfo != null && configDataSixXuanXuLevelInfo.MutationId > 0)
		{
			m_assistBuffName.SetTextSafely(StringTableId.StringTableId_SixXuanXuTip0.GetString());
			m_assistBuffDesc.SetTextSafely(ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(configDataSixXuanXuLevelInfo.MutationId)?.Desc);
			m_assistBuffGroup.SetActiveSafely(configDataSixXuanXuLevelInfo.MutationId > 0);
		}
	}

	private void UpdateAssistBuffScrollRect()
	{
	}

	public void UpdateFormationUIState(bool _1, bool _1 = false)
	{
		m_startButtonUIState.SetToUIStateExtra(_1 ? "Cancel" : "Confirm", _1);
		m_teamReadyTipUIState.SetToUIStateExtra(_1 ? "Waiting" : "QuitWaiting", _1);
		if (ReinforceHelper._0024Kvb())
		{
			m_reinforceButton.SetActiveSafely(!_1);
		}
	}

	public void UpdateFormationRemainTime(int _1)
	{
		m_textNumUIState.SetToUIStateExtra((_1 <= 10) ? "Reciprocal" : "Normal");
		m_textNum.text = _1.ToString();
	}

	public void ShowOrHideFormationRemainTime(bool _1)
	{
		m_countDownTip.SetToUIStateExtra(_1 ? "Show" : "Close", false, false);
		if (_1)
		{
			m_textState.SetToUIStateExtra("TimeLimit");
		}
	}

	public void ShowOrHideContinueBattleButton(bool _1)
	{
		m_continueBattleGroup.SetActiveSafely(_1);
	}

	public void UpdateContinueBattleState(bool _1)
	{
		m_continueUIState.SetToUIStateExtra(_1 ? "Select" : "Unselect");
		int num = GameStaticVar.playerContext.GamePlayer._0024YiD();
		if (num < 0)
		{
			num = 0;
		}
		int num2 = GameStaticVar.playerContext.GamePlayer._0024aID();
		m_energyValueText.text = $"{num}/{num2}";
	}

	public void UpdateContinueCountDownText(int _1)
	{
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ContinuousBattleCountDownTip);
		m_countDownText.text = string.Format(format, _1);
	}

	public void UpdateJiuRuFetterInfo(ConfigDataBattleSceneInfo _1, List<int> _1)
	{
		if ((BattleStaticVar.battleType == BattleType.BattleType_JiuruTower || BattleStaticVar.battleType == BattleType.BattleType_JiuruCompanion) && _1 != null && _1.CondBufFilter == CondBufFilterType.CondBufFilterType_FormationFetter)
		{
			m_jiuRuFetterGroup.SetActiveSafely(_1: true);
			if (m_jiuRuFetterFormationUIController == null)
			{
				m_jiuRuFetterFormationUIController = GameObjectUtility.AddControllerToGameObject<JiuRuFetterFormationUIController>(m_jiuRuFetterGroup);
			}
			m_jiuRuFetterFormationUIController.UpdateInfo(_1.CondBufList, _1);
		}
		else
		{
			m_jiuRuFetterGroup.SetActiveSafely(_1: false);
		}
	}

	public void UpdateEnemyHeroInfo(IEnumerable<BattleActorBase> _1)
	{
		m_heroGroup.SetActiveSafely(_1: false);
		m_enemyHeroGroup.SetActiveSafely(_1: true);
		m_simpleHeroItems.ForEach((SimpleHeroItemController simpleHeroItemController) =>
		{
			simpleHeroItemController.SetActiveSafely(_1: false);
		});
		if (_1 == null)
		{
			return;
		}
		int num = 0;
		foreach (BattleActorBase item in _1)
		{
			if (item is BattleActorChar battleActorChar)
			{
				if (num >= m_simpleHeroItems.Count)
				{
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_simpleHeroItem, m_content);
					m_simpleHeroItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleHeroItemController>(gameObject));
				}
				m_simpleHeroItems.get_Item(num).UpdateInfo(battleActorChar);
				m_simpleHeroItems.get_Item(num).SetActiveSafely(_1: true);
				num++;
			}
		}
	}

	public void UpdateAndShowFaBaoEquipGroupInfo()
	{
		if (BattleStaticVar.BattleAssistMode == BattleAssistMode.Fabao && m_faBaoGroupUIController != null)
		{
			m_faBaoGroupUIController.UpdateInfo();
		}
	}

	public void UpdateGuildFetterInfo(List<int> _1)
	{
		m_guildBattleFetterUIController.UpdateView(_1);
	}

	public void UpdateYongBingState()
	{
		m_yongBingBtn.SetActiveSafely(m_isSupportYongBing);
		if (m_isSupportYongBing)
		{
			string text = ((GetYongBingSelectState() == 1) ? "YongBing" : "YingLing");
			m_yongBingState.SetToUIStateExtra(text);
		}
	}

	public void ShowOrHideYongBingHint(bool _1)
	{
		m_yongBingHintState.SetToUIStateExtra(_1 ? "Show" : "Close", false, false);
	}

	private void InitBeastUI()
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			Debug.LogError("BattleManager.HasInstance =null");
			return;
		}
		try
		{
			if (!Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou())
			{
				m_switchAssistOrBeastButton.SetActiveSafely(_1: false);
				return;
			}
			m_switchAssistOrBeastButton.SetActiveSafely(_1: true);
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastAssistUIPrefab.prefab"), m_componentTransform);
			m_beastRightUIInFormation = GameObjectUtility.AddControllerToGameObject<SBVBeastRightUIInFormation>(gameObject);
			m_beastRightUIInFormation.SetActiveSafely(_1: false);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastProgrammeDescPanel.prefab"), m_componentTransform);
			m_beastSelectDescUI = GameObjectUtility.AddControllerToGameObject<SBVBeastSelectDescUI>(gameObject2);
			m_beastSelectDescUI.SetActiveSafely(_1: false);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void SwitchRightUI()
	{
		if (!m_isShowBeastRightUI)
		{
			AssistUICtrl.SetActiveSafely(_1: false);
			m_beastRightUIInFormation.SetActiveSafely(_1: true);
			m_beastRightUIInFormation.RefreshUI();
			m_beastRightUIInFormation.ShowBeastScrollView(false, true);
			m_switchAssistOrBeastButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Beast");
		}
		else
		{
			AssistUICtrl.SetActiveSafely(_1: true);
			AssistUICtrl.ShowOrHideAssistsPanel(false, true);
			m_beastRightUIInFormation.CloseBeastDescUI();
			m_beastRightUIInFormation.SetActiveSafely(_1: false);
			m_switchAssistOrBeastButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Assist");
		}
		m_isShowBeastRightUI = !m_isShowBeastRightUI;
	}

	private void InitOnlyOpenFabaoModeUI()
	{
		if (m_faBaoGroupUIController == null)
		{
			m_faBaoGroupUIController = GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupUIController>(m_faBaoGroup);
			m_faBaoGroupUIController.SetButtonClickListener("m_refreshButton", delegate
			{
				BattleFaBaoEquipUITask.StartTask();
			});
			m_faBaoGroupUIController.SetActiveSafely(_1: true);
		}
	}

	private void InitFriendAidAndFaBaoModeUI()
	{
		m_friendAidAndFabaoGroup.SetActiveSafely(_1: true);
		m_faBaoGroupUIController = GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupUIController>(m_friendAidAndFabaoGroup);
		m_faBaoGroupUIController.SetButtonClickListener("m_refreshButton", delegate
		{
			BattleFaBaoEquipUITask.StartTask();
		});
		m_faBaoGroupUIController.InitForFriendAidAndFaBaoUI();
		m_faBaoGroupUIController.SetActiveSafely(_1: true);
		m_faBaoGroupUIController.UpdateInfo();
	}

	private void InitFaBaoChallengeUI()
	{
		m_friendAidAndFabaoGroup.SetActiveSafely(_1: true);
		m_faBaoGroupUIController = GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupUIController>(m_friendAidAndFabaoGroup);
		m_faBaoGroupUIController.SetActiveSafely(_1: true);
		m_faBaoGroupUIController.InitForFaBaoChallengeUI();
		m_fabaoChallengeTipGroup.SetActiveSafely(_1: true);
		m_faBaoChallengeTipUI = GameObjectUtility.AddControllerToGameObject<FaBaoChallengeTipUIController>(m_fabaoChallengeTipGroup);
		m_faBaoChallengeTipUI.Init();
	}

	private void InitBattleAssistModeUI()
	{
		if (BattleHelper._0024XUb())
		{
			m_friendHelperBtn.SetActiveSafely(_1: false);
			m_faBaoGroup.SetActiveSafely(_1: false);
			BattleStaticVar.SetBattleAssistMode(BattleAssistMode.FabaoChallenge);
			InitFaBaoChallengeUI();
			return;
		}
		m_friendHelperBtn.SetActiveSafely(FormationHelper.IsFriendAidFunctionOpen());
		bool flag = FormationHelper.IsFriendAidFunctionOpen();
		bool flag2 = BattleFaBaoHelper.IsFaBaoFunctionOpen();
		if (!flag && !flag2)
		{
			m_friendHelperBtn.SetActiveSafely(_1: false);
			m_faBaoGroup.SetActiveSafely(_1: false);
			BattleStaticVar.SetBattleAssistMode(BattleAssistMode.None);
			return;
		}
		bool flag3 = BotGameAssistUIUtil.IsFuncOpen();
		if (flag && !flag2)
		{
			m_friendHelperBtn.SetActiveSafely(_1: true);
			m_faBaoGroup.SetActiveSafely(_1: false);
			m_botGameAssistIcon.SetActiveSafely(flag3);
			BattleStaticVar.SetBattleAssistMode((!flag3) ? BattleAssistMode.Friend : BattleAssistMode.BotGame);
		}
		else if (!flag & flag2)
		{
			m_friendHelperBtn.SetActiveSafely(_1: false);
			InitOnlyOpenFabaoModeUI();
			BattleStaticVar.SetBattleAssistMode(BattleAssistMode.Fabao);
		}
		else
		{
			m_friendHelperBtn.SetActiveSafely(_1: false);
			m_faBaoGroup.SetActiveSafely(_1: false);
			BattleStaticVar.SetBattleAssistMode(flag3 ? BattleAssistMode.BotGame : BattleAssistMode.Fabao);
			InitFriendAidAndFaBaoModeUI();
		}
	}

	private void InitRiftBufUI()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RiftReview)
		{
			return;
		}
		int num = GameStaticVar.gamePlayer._0024IJd(0);
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(num);
		if (configDataRiftReviewSectionInfo == null)
		{
			return;
		}
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		if (configDataRiftReviewLevelInfo.AttackTeamBufId != 0)
		{
			if (m_riftBufUICtrl == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(BattleFormationRiftBufUICtrl.Res), m_componentTransform);
				m_riftBufUICtrl = GameObjectUtility.AddControllerToGameObject<BattleFormationRiftBufUICtrl>(gameObject);
			}
			m_riftBufUICtrl.UpdateView(configDataRiftReviewLevelInfo.AttackTeamBufId);
		}
	}

	private void UpdateRelicUI()
	{
		m_relic.SetActiveSafely(_1: false);
		if (BattleStaticVar.battleType == BattleType.BattleType_RelicBattle)
		{
			int num = GameStaticVar.gamePlayer._0024GZd();
			ConfigDataRelicBattleRelicInfo configDataRelicBattleRelicInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(num);
			if (configDataRelicBattleRelicInfo != null)
			{
				m_relic.SetActiveSafely(_1: true);
				m_relicIcon.sprite = AssetUtility.GetSprite(configDataRelicBattleRelicInfo.ResPath);
				string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_RelicBattleFormationTip);
				format = string.Format(format, configDataRelicBattleRelicInfo.Name);
				m_relicDescText.SetTextSafely(format);
				int num2 = GameStaticVar.gamePlayer._0024gZd();
				ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num2);
				m_relicMissionText.SetTextSafely($"0/{configDataRelicBattleLevelInfo.BattleAchievement.Count}");
			}
		}
	}

	private void InitReinforceUI()
	{
		if (ReinforceHelper._0024Kvb())
		{
			m_reinforceButton.SetActiveSafely(_1: true);
			m_reinforceHeroIcons = new List<Image>(3) { reinforceHeroIcon0, reinforceHeroIcon1, reinforceHeroIcon2 };
			UpdateReinforceItemInfo();
		}
	}

	public void UpdateReinforceItemInfo()
	{
		if (!ReinforceHelper._0024Kvb() || !m_reinforceButton.gameObject.activeSelf)
		{
			return;
		}
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = BattleStaticVar.mainBattle._0024OuC(BattleStaticVar.hostTeamControllerId);
		int num = 0;
		foreach (Image reinforceHeroIcon in m_reinforceHeroIcons)
		{
			reinforceHeroIcon.transform.parent.SetActiveSafely(_1: false);
			if (num < list.Count)
			{
				PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = list.get_Item(num++);
				reinforceHeroIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(reInforceItem.m_charId, reInforceItem.m_skinId));
				reinforceHeroIcon.transform.parent.SetActiveSafely(_1: true);
			}
		}
	}

	public void ShowOrHideReinforceItemGroup(bool _1)
	{
		m_reinforceButton.SetActiveSafely(_1);
		if (_1)
		{
			UpdateReinforceItemInfo();
		}
	}

	private void InitCtriditionalStyleEveInfo()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_CTriditionalStyle)
		{
			ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = GameStaticVar.gamePlayer._0024clD();
			if (configDataCTriditionalStyleEntryInfo != null && configDataCTriditionalStyleEntryInfo.IsExtMode())
			{
				m_battlefieldGroup.SetActiveSafely(_1: true);
				m_battlefieldGroup.AddPrefabController<CTriditionalStyleBattleEnvUICtrl>().UpdateView();
			}
		}
	}
}
