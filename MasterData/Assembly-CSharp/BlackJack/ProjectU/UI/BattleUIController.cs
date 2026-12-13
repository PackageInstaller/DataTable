using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleUIController : UIControllerBase
{
	private bool m_isShowActorDetailUI;

	public static int MaxCameraVisionIndex = 2;

	private int m_cameraVisionIndex;

	private string m_overrideAttackBgm;

	private string m_overrideDefendBgm;

	private BattleTeamUIController m_battleTeamUIController;

	private BattleActorUIController m_battleActorUIController;

	private BattleBossBasicInfoUICtrl m_battleBossUIController;

	private BattleBase m_curMainBattle;

	private bool m_hasBigBloodActor;

	private BattleActorDetailUIController m_battleActorDetailUICtrl;

	private BattleActorDetailDivineUIController m_battleActorDetailDivineUICtrl;

	private BattleActorHuanShouDetailUIController m_battleActorHuanShouDetailUICtrl;

	private BattleActorSBSectTrapDetailUIController m_battleActorSbSectTrapDetailUIController;

	private BattleActorMRIDetailUICtrl m_battleActorMRIDetailUICtrl;

	private BattleActorAIUIController m_battleActorAICtrl;

	private SkillFunctionUIController m_skillFunctionUIController;

	private BattleRoundUIController m_battleRoundUIController;

	private BattleWinConditionUIController m_battleConditionUIController;

	private BattleSceneBuffUIController m_battleSceneBuffUIController;

	private BattlePourUIController m_battlePourUIController;

	private BattleBossDamageNumUIController m_abyssBossDamageUIController;

	private FacilityUIController m_facilityUIController;

	private BossSkillWarningUIController m_bossSkillWarningUIController;

	private ActionRemainTimeUIController m_actionRemainTimeUIController;

	private int m_currentWeatherSkillId;

	private GameObject m_weatherSkillUIEffect;

	private GuildBattleFetterUIController m_guildBattleFetterUIController;

	public FaBaoSkillFunctionUIController m_faBaoSkillFunctionUIController;

	private BuddhaAffixInBattleUIController m_affixInBattleUIController;

	private InBattlePlayerSBVBeastInfoPreviewUI m_beastInfoPreviewUI;

	private int m_souShenCardCustomBufId;

	public BattleCardUIMask m_currentBattleCardUIMask;

	public BattleCardGameHandUIController m_battleCardGameHandUIController;

	public BattleCardHandInvokeBtnUI m_cardHandInvokeBtnUI;

	public BattleSouShenHandItemRootUI dragHandItemRootUI;

	[FormerlySerializedAs("m_dragRefinerSkillUI")]
	public BattleSouShenDragRefinerSKillItemUI mDragDragRefinerSkillUI;

	public BattleCardHistoryUIController m_cardHistoryUIController;

	public BattleCardCharInfoUI m_battleCardCharInfoUI;

	public BattleCardYokaiInfoUI m_battleCardYokaiInfoUI;

	public BattleCardSpellInfoUI m_battleCardSpellInfoUI;

	public SkillDescUIController m_skillDescUIController;

	public BattleXiYouRelicBagUIController m_xiyouRelicBagUI;

	private BattleMoraleProcessUICtrl m_moraleProcessUI;

	public FaBaoChallengeTipUIController m_faBaoChallengeTipUI;

	private BattleRelicBattleMissionUICtrl m_relicMissionUI;

	private BattleLingHangSkillUIController m_lingHangSkillUICtrl;

	[AutoBind("./MainRoot/TopRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_topRoot;

	[AutoBind("./MainRoot/TopRoot/PropertyRestraintRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_armyRelationUIState;

	[AutoBind("./MainRoot/TopRoot/PropertyRestraintRoot/Detail/PlacementButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_placementButton;

	[AutoBind("./MainRoot/TopRoot/RoundNumRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_roundNumRoot;

	[AutoBind("./MainRoot/TopRoot/RoundNumRoot/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_roundNumText;

	[AutoBind("./MainRoot/TopRoot/RoundNumRoot/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_conditionText;

	[AutoBind("./MainRoot/TopRoot/ActorInfoRoot", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_actorInfoRoot;

	[AutoBind("./MainRoot/TopRoot/BGRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_backgroundParent;

	[AutoBind("./MainRoot/TopRoot/BGRoot/Default", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_defaultBG;

	[AutoBind("./MainRoot/TopRoot/BGRoot/TopSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_defaultBGUIState;

	[AutoBind("./MainRoot/TopRoot/SkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_weatherSkillIconGroup;

	[AutoBind("./MainRoot/TopRoot/SkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_weatherSkillIconUIState;

	[AutoBind("./MainRoot/TopRoot/SkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_weatherSkillButton;

	[AutoBind("./MainRoot/TopRoot/SkillIconGroup/MainIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_weatherSkillIcon;

	[AutoBind("./MainRoot/TopRoot/SkillIconGroup/CornerIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_weatherSkillEnemySign;

	[AutoBind("./MainRoot/TopRoot/SkillIconGroup/LifeTime", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_weatherSkillLifeTime;

	[AutoBind("./MainRoot/TeamUIDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_teamUIDummy;

	[AutoBind("./MainRoot/Margin", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_marginRoot;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_commonButtonRoot;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/PositionChange", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buttonPositionStateCtrl;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/MenuButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_menuButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/DangerRangeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_dangerRangeButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_chatButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_chatUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/SpeedButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_speedButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/SpeedButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_speedUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/SpeedButton", AutoBindAttribute.InitState.NotInit, false)]
	protected UIGraphicGrayComponent m_speedGrayComponent;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/AnimationControlButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_animationControlButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/AnimationControlButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_animationControlUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/AutoCombatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_autoCombatButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/AutoCombatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_autoBattleButtonUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/AutoCombatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected UIGraphicGrayComponent m_autoCombatGrayComponent;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/VisionButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_visionButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/VisionButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_visionUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/GridBorderButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_gridBorderButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/GridBorderButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_gridBorderUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/XunZiButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_xunZiButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/CameraResetButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_smartFocusButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/CameraResetButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_smartFocusButtonText;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/TurnFinishButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_turnFinishButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/TurnFinishButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_turnFinishButtonUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/WithdrawButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_withdrawButtonUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/WithdrawButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_withdrawButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/WithdrawButton/PosState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_withdrawBtnPosState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/WithdrawButton/NumGroup/Num", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_withDrawNumText;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/DanMuRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_danmuUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/DanMuRoot/Main", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_danmuButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/DanMuRoot/Write", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_danmuWriteButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/DanMuRoot/StrategyButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_strategyButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/SkipBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skipBattleButton;

	[AutoBind("./MainRoot/Margin/FacilityRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_facilityRoot;

	[AutoBind("./MainRoot/Margin/ActionRemainTime", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_actionRemainTimeRoot;

	[AutoBind("./MainRoot/Margin/AbyssRating", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_abyssRatingRoot;

	[AutoBind("./MainRoot/Margin/UnionBattleCountdownTips/MineActionTip", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_mineActionTip;

	[AutoBind("./MainRoot/Margin/UnionBattleCountdownTips/MineActionTip/Detail/TextGroup/TextLimitNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ContinueBattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_continueBattleGroup;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ContinueBattleGroup/ContinueBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_continueBattleButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ContinueBattleGroup/ContinueBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_continueUIState;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ContinueBattleGroup/EnergyGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_energyGroup;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ContinueBattleGroup/EnergyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_energyValueText;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/CouponButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_couponButton;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/CouponButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_couponButtonTxt;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/ResetLevelButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_resetBattleBtn;

	[AutoBind("./MainRoot/Margin/CommonDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_commonDummy;

	[AutoBind("./MainRoot/BottomRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_bottomRoot;

	[AutoBind("./MainRoot/BottomRoot/SkillFunctionRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillFunctionRoot;

	[AutoBind("./MainRoot/DanmakuInputGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_danmuInputGroup;

	[AutoBind("./MainRoot/DanmakuInputGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_inputFieldCloseButton;

	[AutoBind("./MainRoot/DanmakuInputGroup/SendButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_sendDanmuButton;

	[AutoBind("./MainRoot/DanmakuInputGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_danmuInputField;

	[AutoBind("./MainRoot/Component0", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_componentRoot0;

	[AutoBind("./MainRoot/Component", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_componentRoot;

	[AutoBind("./MainRoot/Component/ActorAIInfo", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_actorAIInfo;

	[AutoBind("./MainRoot/TopRoot/BeastButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_beastButton;

	[AutoBind("./MainRoot/TopRoot/BeastButton/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_beastBtnImage;

	[AutoBind("./MainRoot/TopRoot/BeastButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_beastButtonUIState;

	[AutoBind("./MainRoot/TopRoot/BeastButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_beastBtnCdText;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/PreviousCheckButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_cardHistoryBtn;

	[AutoBind("./MainRoot/DragingRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_dragingRoot;

	[AutoBind("./MainRoot/Margin/CommonButtonRoot/VisionButton/PositionChangeState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_visionBtnPosUIState;

	private CloseSelfUIWhenClickOut m_buffGroupCloseSelfUIWhenClickOut;

	[AutoBind("./MainRoot/TopRoot/BattleEffectButton", AutoBindAttribute.InitState.Inactive, false)]
	protected ButtonEx m_battleBuffButton;

	[AutoBind("./MainRoot/Component/BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buffGroupRoot;

	[AutoBind("./MainRoot/Component/BuffGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_buffNameText;

	[AutoBind("./MainRoot/Component/BuffGroup/Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_buffDescText;

	[AutoBind("./MainRoot/TopRoot/SecrteBagButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_xiyouRelicBagBtn;

	[AutoBind("./MainRoot/TopRoot/ConditionGroup", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_fabaoChallengeTipGroup;

	[AutoBind("./MainRoot/TopRoot/LingqiTask", AutoBindAttribute.InitState.Inactive, false)]
	protected ButtonEx m_relicMissionBtn;

	[AutoBind("./MainRoot/TopRoot/LingqiTask/TextShu", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_relicMissionText;

	[AutoBind("./MainRoot/Margin/LingQiDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_relicMissionDummy;

	[AutoBind("./MainRoot/Margin/LingQiGroup", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_relicScoreGroup;

	[AutoBind("./MainRoot/Margin/LingQiGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_relicScoreTxt0;

	[AutoBind("./MainRoot/Margin/LingQiGroup/ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_relicScoreTxt1;

	private BattleCtriditionalStyleUICtrl m_ctriditionalStyleUICtrl;

	private BattleActorEnclosureBuf m_currentEnclosureBuf;

	private ConfigDataEnclosureBufLevelInfo m_currentEnclosureLevelInfo;

	private int m_currentEnclosureLifeTime;

	private GameObject m_enclosureSkillUIEffect;

	[AutoBind("./MainRoot/TopRoot/EnclosureSkillIconGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_enclosureSkillIconGroup;

	[AutoBind("./MainRoot/TopRoot/EnclosureSkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_enclosureSkillIconUIState;

	[AutoBind("./MainRoot/TopRoot/EnclosureSkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_enclosureSkillButton;

	[AutoBind("./MainRoot/TopRoot/EnclosureSkillIconGroup/MainIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_enclosureSkillIcon;

	[AutoBind("./MainRoot/TopRoot/EnclosureSkillIconGroup/CornerIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enclosureSkillEnemySign;

	[AutoBind("./MainRoot/TopRoot/EnclosureSkillIconGroup/LifeTime", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enclosureSkillLifeTime;

	[AutoBind("./MainRoot/TopRoot/EnclosureEffectRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_enclosureEffectParent;

	private bool IsShowFightViewButton
	{
		get
		{
			if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_FightView, out var _))
			{
				return false;
			}
			RepeatedField<int> cameraVisions = Singleton<BattleManager>.Instance.mainBattle._0024eYC().CameraVisions;
			if (cameraVisions == null || cameraVisions.Count < 2)
			{
				return false;
			}
			return true;
		}
	}

	private bool IsShowChatButton
	{
		get
		{
			if (BattleStaticVar.isSpectator || BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
			{
				return false;
			}
			if (BattleCardGameHelper.IsCardGame())
			{
				return BattleHelper._0024IUb();
			}
			return true;
		}
	}

	private bool IsShowDangerRangeButton
	{
		get
		{
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			return true;
		}
	}

	private bool IsShowAutoButtonButton
	{
		get
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
			{
				return false;
			}
			if (Singleton<BattleManager>.Instance.isReportReplay)
			{
				return false;
			}
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
			{
				return false;
			}
			if (BattleCardGameHelper.IsCardGame())
			{
				return false;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				return !configDataBattleSceneInfo.IsHideAutoBattle;
			}
			return false;
		}
	}

	private bool IsShowXunZiButton => BattleStaticVar.battleType == BattleType.BattleType_Crossword;

	private bool IsShowWithdrawButton
	{
		get
		{
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			if (!BattleStaticVar.isPlayerTurnEnd)
			{
				return Singleton<WithdrawLocalHandler>.Instance.CanShowWithdrawButton();
			}
			return false;
		}
	}

	private bool IsShowBeastBtn
	{
		get
		{
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			if (!BattleStaticVar.isPlayerTurnEnd && !Singleton<BattleManager>.Instance.isReportReplay)
			{
				return ControllerUtility.HasControllerPermission(BattleStaticVar.activeTeam);
			}
			return false;
		}
	}

	private bool IsShowSmartFocusButton
	{
		get
		{
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			if (!IsAutoFight && !BattleStaticVar.isPlayerTurnEnd && !Singleton<BattleManager>.Instance.isReportReplay)
			{
				return ControllerUtility.HasControllerPermission(BattleStaticVar.activeTeam);
			}
			return false;
		}
	}

	private bool IsShowTurnFinishButton
	{
		get
		{
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			if (!IsAutoFight && !BattleStaticVar.isPlayerTurnEnd && !BattleStaticVar.isTeamUpMode && !BattleHelper._0024jUb() && BattleStaticVar.battleType != BattleType.BattleType_ArenaBattle && !Singleton<BattleManager>.Instance.isReportReplay)
			{
				return ControllerUtility.HasControllerPermission(BattleStaticVar.activeTeam);
			}
			return false;
		}
	}

	private bool IsDivineWeaponSkillAccessible
	{
		get
		{
			if (CurrentActiveActor == null)
			{
				return false;
			}
			if (CurrentActiveActor.WeaponGradeId < 4)
			{
				return false;
			}
			CharInstanceInfo charInstanceInfo = CurrentActiveActor.BattleActor._0024mI();
			if (charInstanceInfo.m_divineWeaponUnitInfo == null)
			{
				return false;
			}
			return charInstanceInfo.m_divineWeaponUnitInfo._0024VFb() > 0;
		}
	}

	private bool IsSouShenMonsterWithEffect
	{
		get
		{
			if (CurrentActiveActor == null)
			{
				return false;
			}
			ConfigDataSouShenMonsterCardInfo ;
			return BattleCardGameHelper.IsSouShenMonsterWithEffect(CurrentActiveActor.BattleActor, out );
		}
	}

	private bool CurrentActorIsHuansHou
	{
		get
		{
			if (CurrentActiveActor == null || CurrentActiveActor.BattleActor == null)
			{
				return false;
			}
			return CurrentActiveActor.BattleActor._0024ebC() == BattleActorType.HuanShou;
		}
	}

	private bool CurrentActorIsMRI
	{
		get
		{
			if (CurrentActiveActor == null || CurrentActiveActor.BattleActor == null)
			{
				return false;
			}
			return CurrentActiveActor._0024Vtb();
		}
	}

	private bool CurrentActorIsSBSectOrgan
	{
		get
		{
			if (CurrentActiveActor == null || CurrentActiveActor.BattleActor == null)
			{
				return false;
			}
			return CurrentActiveActor.BattleActor._0024dFC();
		}
	}

	public bool CanShowFaBaoUI
	{
		get
		{
			if (Singleton<BattleManager>.Instance.isReportReplay)
			{
				return false;
			}
			if (BattleStaticVar.isSpectator)
			{
				return false;
			}
			return true;
		}
	}

	public BattleUILayoutEnum CurrentLayoutState { get; private set; }

	public BattleActorInfo CurrentActiveActor { get; private set; }

	public bool IsAutoFight { get; private set; }

	private bool IsImmediatelyReplaying
	{
		get
		{
			if (BattleLocalManager.Instance.IsReplaying)
			{
				return BattleLocalManager.Instance.needSkipPerform;
			}
			return false;
		}
	}

	public bool BattleUIActiveState { get; private set; }

	public event Action<bool, BattleActorChar, bool> EventOnSixXuanXuUIShowOrHide;

	public event Action EventOnBeastPreviewUIBgBtnClick;

	public event Action<BattleCardDetailInfoUIBase> EventOnCardDetailUIClose;

	private void NotifySixXuanXuUIShowOrHide(bool _1, bool _1 = false)
	{
		if (EventOnSixXuanXuUIShowOrHide != null)
		{
			EventOnSixXuanXuUIShowOrHide(_1, CurrentActiveActor?.BattleActor, _1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_withdrawBtnPosState.SetToUIStateExtra("Normal", true);
		GameObject assetInContainer = GetAssetInContainer<GameObject>("BattleRoundPrefab");
		m_battleRoundUIController = GameObjectUtility.AddControllerToGameObject<BattleRoundUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_componentRoot));
		GameObject assetInContainer2 = GetAssetInContainer<GameObject>("BattleBeginUIPrefab");
		m_battleConditionUIController = GameObjectUtility.AddControllerToGameObject<BattleWinConditionUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer2, m_componentRoot));
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleActorDetailUIPrefab"), m_bottomRoot);
		m_battleActorDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleActorDetailUIController>(gameObject);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleActorGodWeaponDetailUIPrefab"), m_bottomRoot);
		m_battleActorDetailDivineUICtrl = GameObjectUtility.AddControllerToGameObject<BattleActorDetailDivineUIController>(gameObject2);
		if (BattleStaticVar.mainBattle._0024twA() > 0)
		{
			m_battleBossUIController = BattleBossBasicInfoUICtrl.Create(m_topRoot.transform);
		}
		else
		{
			m_battleActorUIController = GameObjectUtility.AddControllerToGameObject<BattleActorUIController>(m_actorInfoRoot);
			m_battleActorUIController.SetButtonClickListener("m_actorHeadButton", OnActorHeadButtonClick);
		}
		m_curMainBattle = BattleStaticVar.mainBattle;
		m_curMainBattle.EventBigBloodBossChanged += InitBossBasicInfo;
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.ShowSceneActorBlood, OnBigBloodActorShown);
		GameObject assetInContainer3 = GetAssetInContainer<GameObject>("BossSkillWarningUIPrefab");
		m_bossSkillWarningUIController = GameObjectUtility.AddControllerToGameObject<BossSkillWarningUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer3, m_componentRoot0));
		if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattleAttack && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			GameObject assetInContainer4 = GetAssetInContainer<GameObject>("GuildBattleFetterUIPrefab");
			m_guildBattleFetterUIController = GameObjectUtility.AddControllerToGameObject<GuildBattleFetterUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer4, m_marginRoot));
			m_guildBattleFetterUIController.UpdateTitleText(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleEnemyFetter));
			m_guildBattleFetterUIController.UpdateFetterButtonUIState(_1: true);
			m_guildBattleFetterUIController.Hide();
		}
		m_facilityUIController = GameObjectUtility.AddControllerToGameObject<FacilityUIController>(m_facilityRoot);
		m_skillFunctionUIController = GameObjectUtility.AddControllerToGameObject<SkillFunctionUIController>(m_skillFunctionRoot);
		m_actionRemainTimeUIController = GameObjectUtility.AddControllerToGameObject<ActionRemainTimeUIController>(m_actionRemainTimeRoot);
		m_abyssBossDamageUIController = GameObjectUtility.AddControllerToGameObject<BattleBossDamageNumUIController>(m_abyssRatingRoot);
		DisableBossDamageNum();
		SetButtonClickListener("m_danmuWriteButton", OnDanmuWriteButtonClick);
		SetButtonClickListener("m_inputFieldCloseButton", OnDanmuInputFieldCloseButtonClick);
		SetButtonClickListener("m_visionButton", OnVisionButtonClick);
		SetButtonClickListener("m_weatherSkillButton", OnWeatherSkillButtonClick);
		SetButtonClickListener("m_enclosureSkillButton", OnEnclosureSkillButtonClick);
		m_danmuInputField.characterLimit = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MaxLevelDanmakuEntryLength);
		m_danmuInputField.onEndEdit.AddListener(OnEditEnd);
		MaxCameraVisionIndex = Singleton<BattleManager>.Instance.mainBattle._0024eYC().CameraVisions.Count;
		RegisterEvents();
		ShowOrHideBattleUI(_1: false);
		m_danmuInputGroup.SetActiveSafely(_1: false);
		InitAffixUI();
		InitCTriditionalStyleUI();
		InitBattleUIByBattleMode();
		SetCommonButtonState(BattleUILayoutEnum.None);
		m_chatUIState.SetToUIStateExtra(((BattleHelper._0024jUb(_1: false) || BattleHelper._0024IUb()) && !Singleton<BattleManager>.Instance.isReportReplay) ? "Expression" : "Chat");
		m_cardHistoryBtn.SetActiveSafely(_1: false);
		m_couponButton.SetActiveSafely(BattleHelper._0024zUb());
		m_couponButtonTxt.SetTextSafely(BagUtilty.GetWorldRiftBattleTicketNum());
		m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
		InitBeastUI();
		TryInitXiYouUI();
		InitMoraleUI();
		InitView4Relic();
	}

	public override void Clear()
	{
		if (m_curMainBattle != null)
		{
			m_curMainBattle.EventBigBloodBossChanged -= InitBossBasicInfo;
			m_curMainBattle = null;
		}
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.ShowSceneActorBlood, OnBigBloodActorShown);
		base.Clear();
		UnregisterEvents();
		if (m_skillFunctionUIController != null)
		{
			m_skillFunctionUIController.Clear();
		}
		if (m_battleActorDetailUICtrl != null)
		{
			m_battleActorDetailUICtrl.Clear();
		}
		if (m_battleActorDetailDivineUICtrl != null)
		{
			m_battleActorDetailDivineUICtrl.Clear();
		}
		if (m_battleActorHuanShouDetailUICtrl != null)
		{
			m_battleActorHuanShouDetailUICtrl.Clear();
		}
		if (m_battleActorMRIDetailUICtrl != null)
		{
			m_battleActorMRIDetailUICtrl.Clear();
		}
		if (m_battleActorUIController != null)
		{
			m_battleActorUIController.Clear();
		}
		if (m_battleBossUIController != null)
		{
			m_battleBossUIController.Clear();
		}
		if (m_battleRoundUIController != null)
		{
			m_battleRoundUIController.Clear();
		}
		if (m_battleConditionUIController != null)
		{
			m_battleConditionUIController.Clear();
		}
		if (m_battleTeamUIController != null)
		{
			m_battleTeamUIController.Clear();
		}
		if (m_facilityUIController != null)
		{
			m_facilityUIController.Clear();
		}
		if (m_battleSceneBuffUIController != null)
		{
			m_battleSceneBuffUIController.Clear();
		}
		if (m_battleActorAICtrl != null)
		{
			m_battleActorAICtrl.Clear();
		}
		if (m_actionRemainTimeUIController != null)
		{
			m_actionRemainTimeUIController.Clear();
		}
		if (m_faBaoSkillFunctionUIController != null)
		{
			m_faBaoSkillFunctionUIController.Clear();
		}
		if (m_lingHangSkillUICtrl != null)
		{
			m_lingHangSkillUICtrl.Clear();
		}
		TryDestroyWeatherSkillEffect();
		m_currentWeatherSkillId = -1;
		ClearEnclosureSkill();
	}

	public void UpdateLingHangSkillInfo(int _1)
	{
		if (!BattleHelper._0024PUb() || _1 <= 0)
		{
			if (m_lingHangSkillUICtrl != null)
			{
				m_lingHangSkillUICtrl.UpdateView(0);
			}
			return;
		}
		if (m_lingHangSkillUICtrl == null)
		{
			m_lingHangSkillUICtrl = BattleLingHangSkillUIController.Create(m_topRoot.transform, _1: false);
		}
		m_lingHangSkillUICtrl.UpdateView(_1);
	}

	protected void RegisterEvents()
	{
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.Change_BattleBgm, EventOnBattleBgmChanged);
		Singleton<EventManager>.Instance._0024MNb(EventID.Update_BattleBgm, UpdateCurBgm);
		Singleton<EventManager>.Instance._0024MNb(EventID.Reset_BattleBgm, EventOnBattleBgmResetted);
		Singleton<EventManager>.Instance._0024MNb(EventID.SET_BATTLE_CHANGE, EventOnSettingChange);
		Singleton<EventManager>.Instance._0024ONb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024nNb<Action>(EventID.BattleMessage_ShowBattleCondition, EventOnBattleConditionShow);
		Singleton<EventManager>.Instance._0024MNb(EventID.UnityTimelineBegin, EventOnUnityTimelineBegin);
		Singleton<EventManager>.Instance._0024MNb(EventID.UnityTimelineEnd, EventOnUnityTimelineEnd);
		Singleton<EventManager>.Instance._0024oNb<long, bool, string>(EventID.BattleEvent_BossSkillWarning, EventOnBossSkillWarning);
		Singleton<EventManager>.Instance._0024NNb<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024nNb<BattleActorWeatherBuf>(EventID.BattleEvent_WeatherSkillChange, EventOnWeatherSkillChange);
		Singleton<EventManager>.Instance._0024oNb<BattleActorEnclosureBuf, int, int>(EventID.BattleEvent_EnclosureSkillChange, EventOnEnclosureSkillChange);
		Singleton<EventManager>.Instance._0024nNb<BattleActorEnclosureBuf>(EventID.BattleEvent_EnclosureSkillRetreat, EventOnEnclosureSkillRetreat);
		Singleton<EventManager>.Instance._0024MNb(EventID.BattleTreasureBoxGained, UpdateBattleSkipButtonState);
	}

	protected void UnregisterEvents()
	{
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.Change_BattleBgm, EventOnBattleBgmChanged);
		Singleton<EventManager>.Instance._0024pNb(EventID.Update_BattleBgm, UpdateCurBgm);
		Singleton<EventManager>.Instance._0024pNb(EventID.Reset_BattleBgm, EventOnBattleBgmResetted);
		Singleton<EventManager>.Instance._0024rNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024PNb<Action>(EventID.BattleMessage_ShowBattleCondition, EventOnBattleConditionShow);
		Singleton<EventManager>.Instance._0024pNb(EventID.SET_BATTLE_CHANGE, EventOnSettingChange);
		Singleton<EventManager>.Instance._0024pNb(EventID.UnityTimelineBegin, EventOnUnityTimelineBegin);
		Singleton<EventManager>.Instance._0024pNb(EventID.UnityTimelineEnd, EventOnUnityTimelineEnd);
		Singleton<EventManager>.Instance._0024QNb<long, bool, string>(EventID.BattleEvent_BossSkillWarning, EventOnBossSkillWarning);
		Singleton<EventManager>.Instance._0024qNb<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024PNb<BattleActorWeatherBuf>(EventID.BattleEvent_WeatherSkillChange, EventOnWeatherSkillChange);
		Singleton<EventManager>.Instance._0024QNb<BattleActorEnclosureBuf, int, int>(EventID.BattleEvent_EnclosureSkillChange, EventOnEnclosureSkillChange);
		Singleton<EventManager>.Instance._0024PNb<BattleActorEnclosureBuf>(EventID.BattleEvent_EnclosureSkillRetreat, EventOnEnclosureSkillRetreat);
		Singleton<EventManager>.Instance._0024pNb(EventID.BattleTreasureBoxGained, UpdateBattleSkipButtonState);
	}

	public void UpdateButtonDefaultState()
	{
		m_skipBattleButton.SetActiveSafely(_1: false);
		if (Singleton<BattleManager>.Instance.mainBattle._0024gyC())
		{
			Debug.Log("[Tip]竞技场强制自动战斗开启");
			OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, true, false);
		}
		else if (Singleton<BattleManager>.Instance.IsActiveContinuousBattle)
		{
			OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, true, false);
		}
		else
		{
			OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, BattleStaticVar.isHostTeamTrusteeship, _1: true);
		}
		ShowOrHideContinueBattleButton(BattleHelper._0024hUb());
		UpdateContinueBattleState(Singleton<BattleManager>.Instance.IsActiveContinuousBattle);
		int ;
		if (BattleStaticVar.battleType == BattleType.BattleType_OldRegionTeam)
		{
			m_speedGrayComponent.SetGrayState(_1: false);
			Singleton<TimeScaleManager>.Instance.SetPerformTimeScaleMode(EPerformTimeScaleMode.SpeedX2);
			m_speedUIState.SetToUIStateExtra("2TimesFast");
			SetAnimationSwitchButtonState(CombatAniMode.Close);
		}
		else
		{
			bool flag = GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_TwoTimesSpeed, out );
			UpdateBattleSpeed(_1: false, !flag);
			SetAnimationSwitchButtonState((CombatAniMode)BattleStaticVar.CombatAniMode);
		}
		m_autoCombatGrayComponent.SetGrayState(!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_FightAuto, out ));
		m_cameraVisionIndex = 0;
		UpdateVisionButtonUIState(m_cameraVisionIndex);
		bool flag2 = BattleHelper._0024EUb();
		m_danmuUIState.SetActiveSafely(_1: true);
		m_danmuWriteButton.SetActiveSafely(flag2);
		m_danmuButton.SetActiveSafely(flag2);
		if (flag2)
		{
			bool flag3 = BattleHelper._0024fUb();
			m_danmuUIState.SetToUIStateExtra(flag3 ? "Open" : "Close");
		}
		m_strategyButton.SetActiveSafely(BattleHelper._0024eUb());
		InitFaBaoSkillFunctionUIController();
		UpdateBattleRoundInfo();
	}

	public void Reset()
	{
		if (m_curMainBattle != BattleStaticVar.mainBattle)
		{
			if (m_curMainBattle != null)
			{
				m_curMainBattle.EventBigBloodBossChanged -= InitBossBasicInfo;
			}
			m_curMainBattle = BattleStaticVar.mainBattle;
			m_curMainBattle.EventBigBloodBossChanged += InitBossBasicInfo;
		}
		TryDestroyWeatherSkillEffect();
		m_currentWeatherSkillId = -1;
		ResetMoraleUI();
		ClearEnclosureSkill();
	}

	public void UpdateConditionValue(string _1)
	{
		m_conditionText.text = _1;
	}

	public void UpdateBattleTeamInfo()
	{
		if (BattleHelper._0024KUb())
		{
			if (m_battleTeamUIController == null)
			{
				GameObject assetInContainer = GetAssetInContainer<GameObject>("BattleTeamUIPrefab");
				m_battleTeamUIController = GameObjectUtility.AddControllerToGameObject<BattleTeamUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_teamUIDummy));
			}
			if (m_battleTeamUIController != null)
			{
				m_battleTeamUIController.UpdateTeamPlayers();
			}
		}
	}

	public string GetDanmuInputFieldValue()
	{
		return m_danmuInputField.text;
	}

	public void CloseDanmuInputFieldPanel()
	{
		m_danmuInputGroup.SetActiveSafely(_1: false);
		m_danmuInputField.text = "";
		ShowOrHideFaBaoSkillFunctionUI(true, false, true);
	}

	public void ShowActorInfoUI(BattleActorInfo _1, bool _1 = false)
	{
		if (!(m_battleActorUIController == null))
		{
			m_battleActorUIController.UpdateAndShowActorBaseUI(_1);
		}
	}

	public void UpdateBattleSpeed(bool _1, bool _1 = false)
	{
		m_speedGrayComponent.SetGrayState(_1);
		if (_1)
		{
			int num = BattleStaticVar.CombatSpeed++;
			int combatSpeed = BattleStaticVar.CombatSpeed;
			int num2 = num % 3 + 1;
			if (combatSpeed == num)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CombatSpeedCannotChange);
			}
			else if (num2 != combatSpeed)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CombatSpeedLimitTip), num2));
			}
		}
		switch (BattleStaticVar.CombatSpeed)
		{
		case 1:
			Singleton<TimeScaleManager>.Instance.SetPerformTimeScaleMode(EPerformTimeScaleMode.Normal);
			m_speedUIState.SetToUIStateExtra("Normal");
			break;
		case 2:
			Singleton<TimeScaleManager>.Instance.SetPerformTimeScaleMode(EPerformTimeScaleMode.SpeedX2);
			m_speedUIState.SetToUIStateExtra("2TimesFast");
			break;
		case 3:
			Singleton<TimeScaleManager>.Instance.SetPerformTimeScaleMode(EPerformTimeScaleMode.SpeedX3);
			m_speedUIState.SetToUIStateExtra("3TimesFast");
			break;
		}
	}

	public void SetAnimationSwitchButtonState(CombatAniMode _1)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_SkipAnimation, out var _))
		{
			m_animationControlUIState.SetToUIStateExtra("Gray");
			return;
		}
		switch (_1)
		{
		case CombatAniMode.Open:
			m_animationControlUIState.SetToUIStateExtra("Open");
			break;
		case CombatAniMode.Close:
			m_animationControlUIState.SetToUIStateExtra("Close");
			break;
		case CombatAniMode.Mine:
			m_animationControlUIState.SetToUIStateExtra("OnlyMe");
			break;
		}
	}

	public void OnAutoBattleStateChange(ControllerId _1, bool _1, bool _1 = false)
	{
		bool isAutoFight = IsAutoFight;
		OnAutoBattleUIStateChange(_1, _1);
		if (isAutoFight != _1 && !_1)
		{
			ManualActionCtxMakeSetTrusteeship(_1, IsAutoFight);
			if (BattleStaticVar.battleType == BattleType.BattleType_GMTest)
			{
				BattleTeamPlayer battleTeamPlayer = Singleton<BattleManager>.Instance.mainBattle._0024WqC(ProjectUPlayerContext.GmPlayerCtxKey);
				ManualActionCtxMakeSetTrusteeship(battleTeamPlayer._0024rHA(), IsAutoFight);
			}
			SetCommonButtonState(CurrentLayoutState, CurrentActiveActor);
			if (BattleStaticVar.isHostTeamTrusteeship)
			{
				DialogUITask.IsAutoPlayDialog = true;
			}
		}
	}

	private void ManualActionCtxMakeSetTrusteeship(ControllerId _1, bool _1)
	{
		if (GameStaticVar.playerContext.ManualActionCtxMakeSetTrusteeship(_1, _1, out var _))
		{
			if (_1)
			{
				ExpandOrShrinkFaBaoSkillFunctionUI(false, false, false);
			}
			Debug.Log(string.Format("[BattleAction] AutoFight{0}, ControllerId: {1}", _1 ? "Begin" : "End", _1));
		}
	}

	public void UpdateSmartFocusButtonInfo(int _1, int _1)
	{
		m_smartFocusButtonText.text = $"{_1}/{_1}";
	}

	public void ShowFacilitieInfo(List<BattleActorChar> _1)
	{
		m_facilityUIController.ShowFacilityInfo(_1);
		if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			if (_1.Count > 0 && BattleUIActiveState)
			{
				NotifySixXuanXuUIShowOrHide(false, true);
			}
			else
			{
				ShowOrHideUIByBattleType(_1.Count == 0);
			}
		}
	}

	public void ShowOrHideBattleUI(bool _1)
	{
		BattleUIActiveState = _1;
		if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			ShowOrHideUIByBattleType(_1);
		}
		gameObject.SetActiveSafely(BattleUIActiveState);
	}

	public void UpdateWithdrawNumText()
	{
		if (Singleton<WithdrawLocalHandler>.Instance.CanShowWithdrawButton())
		{
			bool flag = Singleton<WithdrawLocalHandler>.Instance.CanWithdraw();
			m_withdrawButtonUIState.SetToUIStateExtra(flag ? "Normal" : "Grey");
		}
		m_withDrawNumText.text = Singleton<WithdrawLocalHandler>.Instance.GetCanWithdrawTimes();
	}

	public void SwitchToShowOrHideActorDetailInfo()
	{
		m_isShowActorDetailUI = !m_isShowActorDetailUI;
		HideCurrentActorDetailInfo();
		ShowOrHideActorInfo(m_isShowActorDetailUI);
		HandleSwitchActorDetailUIInSouShen();
	}

	public void UpdateDanmuUIState(bool _1, bool _1)
	{
		if (_1)
		{
			m_danmuUIState.SetToUIStateExtra(_1 ? "Open" : "Close");
			return;
		}
		m_danmuWriteButton.SetActiveSafely(_1: false);
		m_danmuButton.SetActiveSafely(_1: false);
	}

	public void HideBossSkillWarningTip(int _1, bool _1 = false)
	{
		m_bossSkillWarningUIController.HideBossSkillWarningTip(_1, _1);
	}

	public void StartActorActionRemainTiming(ControllerId _1)
	{
		m_actionRemainTimeUIController.StartActorActionRemainTiming(_1);
	}

	public void FinishActorActionRemainTiming()
	{
		m_actionRemainTimeUIController.FinishActorActionRemainTiming();
	}

	public void TryShowOrHideRemainTime(bool _1)
	{
		m_actionRemainTimeUIController.TryShowOrHideRemainTime(_1, false, false);
	}

	public void UpdateActorActionRemainTime(float _1, float _1, ControllerId _1)
	{
		m_actionRemainTimeUIController.UpdateActorActionRemainTimeText(_1, _1, _1);
	}

	public void ShowOrHideContinueBattleButton(bool _1)
	{
		m_continueBattleGroup.SetActiveSafely(_1 && IsAutoFight);
	}

	public void UpdateContinueBattleState(bool _1)
	{
		m_continueUIState.SetToUIStateExtra(_1 ? "Select" : "Unselect");
		int num = GameStaticVar.playerContext.GamePlayer._0024aDD();
		int num2 = GameStaticVar.playerContext.GamePlayer._0024BDD();
		m_energyValueText.text = $"{num}/{num2}";
		m_energyGroup.SetActiveSafely(_1: true);
	}

	public void ShowOrHideGridBorderButton(bool _1)
	{
		m_gridBorderButton.SetActiveSafely(_1);
		if (_1)
		{
			UpdateGridBorderButtonUIState(_1: false);
		}
	}

	public void UpdateGridBorderButtonUIState(bool _1)
	{
		m_gridBorderUIState.SetToUIStateExtra(_1 ? "Open" : "Close");
	}

	public void UpdateGuildFetterInfo(List<int> _1)
	{
		if (m_guildBattleFetterUIController != null)
		{
			m_guildBattleFetterUIController.UpdateView(_1);
		}
	}

	public void ShowOrHideGuildAttackRemainTime(bool _1)
	{
		m_mineActionTip.SetActiveSafely(_1);
	}

	public void UpdateGuildAttackTimeText(int _1)
	{
		m_timeText.text = _1.ToString();
	}

	public void UpdateWeatherSkill(BattleActorWeatherBuf _1)
	{
		UpdateWeatherSkillInternal(_1);
	}

	public void InitBossDamageNum(int _1, AbysslChallengeLevel _1)
	{
		m_abyssBossDamageUIController.InitAbyssDamageInfo(_1, _1);
	}

	public void DisableBossDamageNum()
	{
		m_abyssBossDamageUIController.SetActiveSafely(_1: false);
	}

	public void ShowOrHideBossDamageNum(bool _1)
	{
		if (IsBossDamageNumSupported())
		{
			if (_1)
			{
				int num = BattleStaticVar.mainBattle._0024UZC(BattleStaticVar.hostUserId);
				m_abyssBossDamageUIController.ShowBossTotalDamage(num);
			}
			else
			{
				m_abyssBossDamageUIController.HideBossTotalDamage();
			}
		}
	}

	private bool IsBossDamageNumSupported()
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_AbysslChallenge:
		case BattleType.BattleType_SouShenBoss:
		case BattleType.BattleType_XiyouBoss:
		case BattleType.BattleType_AbyssReappear:
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			return true;
		case BattleType.BattleType_AbysslChallengeNewHard:
			return !BattleHelper._0024vUb();
		case BattleType.BattleType_BossChallenge:
			return BattleHelper._0024avb();
		case BattleType.BattleType_SixXuanXu:
			return SixXuanXuUtil.IsChallengeBattle();
		default:
			return false;
		}
	}

	public void UpdateFaBaoSkillFunctionInfo(bool _1)
	{
		if (!(m_faBaoSkillFunctionUIController == null) && !IsImmediatelyReplaying)
		{
			m_faBaoSkillFunctionUIController.ShowAndUpdateInfo(_1);
		}
	}

	public void ShowOrHideFaBaoSkillFunctionUI(bool _1, bool _1 = false, bool _1 = true)
	{
		if (m_faBaoSkillFunctionUIController == null || IsImmediatelyReplaying)
		{
			return;
		}
		if (_1)
		{
			if (BattleStaticVar.hostTeamCamp == BattleStaticVar.activeCamp)
			{
				m_faBaoSkillFunctionUIController.ShowOrCloseUI(_1: true, _1, _1);
			}
		}
		else
		{
			m_faBaoSkillFunctionUIController.ShowOrCloseUI(_1: false, _1, _1);
		}
	}

	public void ExpandOrShrinkFaBaoSkillFunctionUI(bool _1, bool _1 = false, bool _1 = true)
	{
		if (!(m_faBaoSkillFunctionUIController == null) && !IsImmediatelyReplaying)
		{
			m_faBaoSkillFunctionUIController.ExpandOrShrinkUI(_1, _1, _1);
		}
	}

	public void ShowOrHideBeastPreviewUI(bool _1, bool _1)
	{
		if (_1)
		{
			m_beastInfoPreviewUI.ShowAndUpdatePlayerBeastUI(_1);
		}
		else
		{
			m_beastInfoPreviewUI.HideUI(_1);
		}
	}

	public bool IsBeastPreviewUIOpen()
	{
		return m_beastInfoPreviewUI.m_isOpen;
	}

	public void SwitchToPutHandToHandUI(Action<bool> _1 = null)
	{
		SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		Singleton<BattleModeHandler>.Instance.ResetActionActor();
		ShowBattleCardUIMode(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn, _1: true, _1);
	}

	public void InitBossBasicInfo()
	{
		m_hasBigBloodActor = false;
		int num = BattleStaticVar.mainBattle._0024twA();
		if (num <= 0)
		{
			if (m_battleBossUIController != null)
			{
				m_battleBossUIController.SetActiveSafely(_1: false);
			}
			if (m_battleActorUIController == null)
			{
				m_battleActorUIController = GameObjectUtility.AddControllerToGameObject<BattleActorUIController>(m_actorInfoRoot);
				m_battleActorUIController.SetButtonClickListener("m_actorHeadButton", OnActorHeadButtonClick);
			}
			m_actorInfoRoot.SetActiveSafely(_1: true);
			m_battleActorUIController.UpdateAndShowActorBaseUI(null);
			return;
		}
		m_actorInfoRoot.SetActiveSafely(_1: false);
		m_armyRelationUIState.SetActiveSafely(_1: false);
		if (m_battleBossUIController == null)
		{
			m_battleBossUIController = BattleBossBasicInfoUICtrl.Create(m_topRoot.transform);
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(ControllerId.ControllerId_AI, num, CharInstanceSourceFrom.SourceFrom_None);
		if (actor == null || BattleSceneActorManager.Instance.GetSceneActor(actor.ActorId) == null)
		{
			m_battleBossUIController.SetActiveSafely(_1: false);
			return;
		}
		m_battleBossUIController.SetBossActorInfo(actor);
		m_battleBossUIController.UpdateBossUI();
		m_hasBigBloodActor = true;
		m_battleBossUIController.SetActiveSafely(_1: true);
	}

	private void OnBigBloodActorShown(int _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (sceneActor != null && sceneActor.BattleActorInfo.CharacterId == BattleStaticVar.mainBattle._0024twA())
		{
			InitBossBasicInfo();
		}
	}

	public void UpdateBossBasicInfo()
	{
		if (!(m_battleBossUIController == null))
		{
			m_battleBossUIController.UpdateBossUI();
		}
	}

	public void SetCommonButtonState(BattleUILayoutEnum _1, BattleActorInfo _1 = null, bool _1 = false)
	{
		m_isShowActorDetailUI = false;
		CurrentLayoutState = _1;
		CurrentActiveActor = _1;
		if (IsImmediatelyReplaying)
		{
			m_commonButtonRoot.SetActiveSafely(_1: false);
			m_menuButton.SetActiveSafely(_1: false);
			m_resetBattleBtn.SetActiveSafely(_1: false);
			m_speedButton.SetActiveSafely(_1: false);
			m_animationControlButton.SetActiveSafely(_1: false);
			m_autoCombatButton.SetActiveSafely(_1: false);
			m_smartFocusButton.SetActiveSafely(_1: false);
			m_turnFinishButton.SetActiveSafely(_1: false);
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: false);
			m_visionButton.SetActiveSafely(_1: false);
			m_facilityUIController.HideFacilityInfo();
			m_withdrawButton.SetActiveSafely(_1: false);
			m_affixInBattleUIController.SetActiveSafely(_1: false);
			m_xunZiButton.SetActiveSafely(_1: false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.None, true);
			ShowOrHideMoraleUI(_1: true);
			return;
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.BattleFocusActor, _1);
		m_chatButton.SetActiveSafely(IsShowChatButton);
		m_dangerRangeButton.SetActiveSafely(IsShowDangerRangeButton);
		HandleLayoutStateInSouShen();
		switch (CurrentLayoutState)
		{
		case BattleUILayoutEnum.None:
			m_commonButtonRoot.SetActiveSafely(_1: false);
			m_menuButton.SetActiveSafely(_1: false);
			m_resetBattleBtn.SetActiveSafely(_1: false);
			m_speedButton.SetActiveSafely(_1: false);
			m_animationControlButton.SetActiveSafely(_1: false);
			m_autoCombatButton.SetActiveSafely(_1: false);
			m_smartFocusButton.SetActiveSafely(_1: false);
			m_turnFinishButton.SetActiveSafely(_1: false);
			m_withdrawButton.SetActiveSafely(_1: false);
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: false);
			ShowOrHideUIByBattleType(_1: false);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(false, false, false);
			m_facilityUIController.HideFacilityInfo();
			m_xunZiButton.SetActiveSafely(_1: false);
			RefreshBeastBtnUI(_1: false);
			RefreshAutoBattleBtnUI();
			ShowBattleCardUIMode(BattleCardUIMask.HideCardTips | BattleCardUIMask.HideCardHistoryTips, true);
			ShowOrHideMoraleUI(_1: false);
			break;
		case BattleUILayoutEnum.BasicCommonButton:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(_1: true);
			m_animationControlButton.SetActiveSafely(_1: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(_1: false, CurrentActiveActor);
			ShowOrHideActorInfoUI(_1: false, null, _1: true);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			UpdateAndShowCurrentActorDetailUI();
			ShowOrHideBossDamageNum(CurrentActiveActor == null);
			ShowOrHideMoraleUI(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			if (CurrentActiveActor != null)
			{
				m_chatButton.SetActiveSafely(_1: false);
				m_dangerRangeButton.SetActiveSafely(_1: false);
				m_visionButton.SetActiveSafely(_1: false);
				m_turnFinishButton.SetActiveSafely(_1: false);
				m_smartFocusButton.SetActiveSafely(_1: false);
				TryShowOrHideRemainTime(BattleHelper._0024IUb());
				ShowOrHideFaBaoSkillFunctionUI(false, false, false);
				RefreshBeastBtnUI(_1: false);
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
				m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
				m_visionButton.SetActiveSafely(IsShowFightViewButton);
				TryShowOrHideRemainTime(_1: true);
				RefreshBeastBtnUI(IsShowBeastBtn);
				ShowOrHideFaBaoSkillFunctionUI(CanShowFaBaoUI, false, false);
				ShowBattleCardUIMode(BattleCardUIMask.InvokeBtn | BattleCardUIMask.CardHistoryBtn);
			}
			break;
		case BattleUILayoutEnum.Actor_Skill:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(_1: true);
			m_animationControlButton.SetActiveSafely(_1: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
			m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(!IsAutoFight, CurrentActiveActor, Singleton<BattleModeHandler>.Instance.ParentSkillId, _1);
			ShowOrHideActorInfoUI(_1: true, CurrentActiveActor);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			TryShowOrHideRemainTime(_1: true);
			ShowOrHideFaBaoSkillFunctionUI(CanShowFaBaoUI, false, false);
			RefreshBeastBtnUI(IsShowBeastBtn);
			HandleSwitchActorDetailUIInSouShen();
			ShowOrHideMoraleUI(_1: true);
			break;
		case BattleUILayoutEnum.Actor_CastExtraSkill:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(_1: true);
			m_animationControlButton.SetActiveSafely(_1: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
			m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowExtraSkillButtonInfo(CurrentActiveActor);
			ShowOrHideActorInfoUI(_1: true, CurrentActiveActor);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			TryShowOrHideRemainTime(_1: true);
			ShowOrHideFaBaoSkillFunctionUI(true, false, false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn, true);
			ShowOrHideMoraleUI(_1: true);
			break;
		case BattleUILayoutEnum.Actor_OnlyStandby:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(_1: true);
			m_animationControlButton.SetActiveSafely(_1: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
			m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideActorStandbyButton(CurrentActiveActor, !IsAutoFight);
			ShowOrHideActorInfoUI(_1: true, CurrentActiveActor);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			TryShowOrHideRemainTime(_1: true);
			ShowOrHideFaBaoSkillFunctionUI(true, false, false);
			RefreshBeastBtnUI(_1: true);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			ShowOrHideMoraleUI(_1: true);
			break;
		case BattleUILayoutEnum.Actor_CastSkillConfirmBtn:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: false);
			m_resetBattleBtn.SetActiveSafely(_1: false);
			m_speedButton.SetActiveSafely(_1: false);
			m_animationControlButton.SetActiveSafely(_1: false);
			m_autoCombatButton.SetActiveSafely(_1: false);
			m_smartFocusButton.SetActiveSafely(_1: false);
			m_turnFinishButton.SetActiveSafely(_1: false);
			m_withdrawButton.SetActiveSafely(_1: false);
			m_skillFunctionUIController.ShowOrHideConfirmAndCancelButton(_1: true);
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(false, true);
			m_facilityUIController.HideFacilityInfo();
			TryShowOrHideRemainTime(_1: true);
			ShowOrHideFaBaoSkillFunctionUI(false, false, false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			ShowOrHideMoraleUI(_1: true);
			m_xunZiButton.SetActiveSafely(_1: false);
			break;
		case BattleUILayoutEnum.Actor_SelectSkillTargetBtn:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: false);
			m_resetBattleBtn.SetActiveSafely(_1: false);
			m_speedButton.SetActiveSafely(_1: false);
			m_animationControlButton.SetActiveSafely(_1: false);
			m_autoCombatButton.SetActiveSafely(_1: false);
			m_smartFocusButton.SetActiveSafely(_1: false);
			m_turnFinishButton.SetActiveSafely(_1: false);
			m_withdrawButton.SetActiveSafely(_1: false);
			m_skillFunctionUIController.ShowOrHideSelectTargetCancelButton(_1: true);
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(false, true);
			m_facilityUIController.HideFacilityInfo();
			TryShowOrHideRemainTime(_1: true);
			ShowOrHideFaBaoSkillFunctionUI(false, false, false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			ShowOrHideMoraleUI(_1: true);
			m_xunZiButton.SetActiveSafely(_1: false);
			break;
		case BattleUILayoutEnum.CastSkill:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: false);
			m_resetBattleBtn.SetActiveSafely(_1: false);
			m_speedButton.SetActiveSafely(_1: false);
			m_animationControlButton.SetActiveSafely(_1: false);
			m_autoCombatButton.SetActiveSafely(IsAutoFight && IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(_1: false);
			m_turnFinishButton.SetActiveSafely(_1: false);
			m_withdrawButton.SetActiveSafely(_1: false);
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			m_visionButton.SetActiveSafely(_1: false);
			ShowOrHideArmyRelationUI(false, true);
			m_facilityUIController.HideFacilityInfo();
			ShowOrHideFaBaoSkillFunctionUI(false, false, false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.None);
			ShowOrHideMoraleUI(_1: false);
			m_xunZiButton.SetActiveSafely(_1: false);
			break;
		case BattleUILayoutEnum.Withdrew:
			m_commonButtonRoot.SetActiveSafely(_1: false);
			m_facilityUIController.HideFacilityInfo();
			ShowOrHideArmyRelationUI(false, true);
			m_skillFunctionUIController.HideAllButton();
			m_withdrawButton.SetActiveSafely(_1: false);
			m_xunZiButton.SetActiveSafely(_1: false);
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.HideCardTips | BattleCardUIMask.HideCardHistoryTips);
			ShowOrHideMoraleUI(_1: true);
			break;
		case BattleUILayoutEnum.BattleReplay:
			ShowOrHideFaBaoSkillFunctionUI(false, false, false);
			RefreshBeastBtnUI(_1: false);
			ShowBattleCardUIMode(BattleCardUIMask.None);
			break;
		case BattleUILayoutEnum.SouShenHandCard:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(_1: true);
			m_animationControlButton.SetActiveSafely(_1: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(_1: false, CurrentActiveActor);
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			ShowOrHideBossDamageNum(_1: true);
			ShowOrHideUIByBattleType(_1: true);
			UpdateAndShowCurrentActorDetailUI();
			if (CurrentActiveActor != null)
			{
				m_chatButton.SetActiveSafely(_1: false);
				m_dangerRangeButton.SetActiveSafely(_1: false);
				m_visionButton.SetActiveSafely(_1: false);
				m_turnFinishButton.SetActiveSafely(_1: false);
				m_smartFocusButton.SetActiveSafely(_1: false);
				TryShowOrHideRemainTime(BattleHelper._0024IUb());
				ShowOrHideFaBaoSkillFunctionUI(false, false, false);
				RefreshBeastBtnUI(_1: false);
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
				m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
				m_visionButton.SetActiveSafely(IsShowFightViewButton);
				TryShowOrHideRemainTime(_1: true);
				RefreshBeastBtnUI(IsShowBeastBtn);
				ShowBattleCardUIMode(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn);
			}
			break;
		case BattleUILayoutEnum.SouShenBasicBasicCommon:
			m_commonButtonRoot.SetActiveSafely(_1: true);
			m_menuButton.SetActiveSafely(_1: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(_1: true);
			m_animationControlButton.SetActiveSafely(_1: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(_1: false, CurrentActiveActor);
			ShowOrHideActorInfoUI(_1: false, null, _1: false);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			UpdateAndShowCurrentActorDetailUI();
			if (CurrentActiveActor != null)
			{
				m_chatButton.SetActiveSafely(_1: false);
				m_dangerRangeButton.SetActiveSafely(_1: false);
				m_visionButton.SetActiveSafely(_1: false);
				m_turnFinishButton.SetActiveSafely(_1: false);
				m_smartFocusButton.SetActiveSafely(_1: false);
				TryShowOrHideRemainTime(BattleHelper._0024IUb());
				ShowOrHideFaBaoSkillFunctionUI(false, false, false);
				RefreshBeastBtnUI(_1: false);
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
				m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
				m_visionButton.SetActiveSafely(IsShowFightViewButton);
				TryShowOrHideRemainTime(_1: true);
				RefreshBeastBtnUI(IsShowBeastBtn);
				ShowBattleCardUIMode(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn);
			}
			break;
		}
		if (BuddhaAffixInBattleUIController.IsNeedShowUI())
		{
			m_affixInBattleUIController.ShowOrHideUIByBattleUILayoutEnum(_1);
		}
		RefreshActivityUIByLayoutState(_1);
	}

	public void RefreshCommonButtonState()
	{
		SetCommonButtonState(CurrentLayoutState, CurrentActiveActor, _1: true);
	}

	private void RefreshActivityUIByLayoutState(BattleUILayoutEnum _1)
	{
		bool flag = _1 == BattleUILayoutEnum.BasicCommonButton || _1 == BattleUILayoutEnum.Actor_Skill;
		if (BattleHelper._0024tUb())
		{
			ShowOrHideFaBaoChallengeBattleTipUI(flag);
		}
	}

	private void ShowOrHideFaBaoChallengeBattleTipUI(bool _1)
	{
		if (!m_faBaoChallengeTipUI)
		{
			m_faBaoChallengeTipUI = GameObjectUtility.AddControllerToGameObject<FaBaoChallengeTipUIController>(m_fabaoChallengeTipGroup);
			m_faBaoChallengeTipUI.Init();
		}
		m_faBaoChallengeTipUI.SetActiveSafely(_1);
	}

	private void HandleLayoutStateInSouShen()
	{
		if (BattleStaticVar.ActiveTeamControllerId == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId || Singleton<BattleManager>.Instance.IsPausedInReplayReport)
		{
			if (BattleCardGameHelper.IsCardGame() && CurrentLayoutState == BattleUILayoutEnum.BasicCommonButton)
			{
				CurrentLayoutState = BattleUILayoutEnum.SouShenHandCard;
			}
			RefreshFinishBtnUIInSouShen();
		}
	}

	private void RefreshAutoBattleBtnUI()
	{
		Debug.Log($"RefreshAutoBattleBtnUI AutoBattleType:{BattleStaticVar.mainBattle._0024eYC().AutoBattleType}");
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = BattleStaticVar.mainBattle._0024eYC();
		bool flag = false;
		flag = BattleCardGameHelper.IsCardGame();
		if (configDataBattleSceneInfo.IsHideAutoBattle | flag)
		{
			m_autoCombatButton.SetActiveSafely(_1: false);
		}
		else if (BattleStaticVar.mainBattle._0024eYC().AutoBattleType == BattleAutoPlayType.BattleAutoPlayType_Disable)
		{
			m_autoCombatButton.SetActiveSafely(_1: true);
			m_autoBattleButtonUIState.SetToUIStateExtra("Gray", true);
		}
		else
		{
			m_autoBattleButtonUIState.SetToUIStateExtra(IsAutoFight ? "Open" : "Close", true);
		}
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
				m_beastButton.SetActiveSafely(_1: false);
				return;
			}
			m_beastButton.SetActiveSafely(_1: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastInfoDescUIPrefab.prefab"), m_componentRoot);
			m_beastInfoPreviewUI = GameObjectUtility.AddControllerToGameObject<InBattlePlayerSBVBeastInfoPreviewUI>(gameObject);
			m_beastInfoPreviewUI.SetActiveSafely(_1: false);
			m_beastInfoPreviewUI.m_bGButton.OnClick.AddListener(() =>
			{
				if (EventOnBeastPreviewUIBgBtnClick != null)
				{
					EventOnBeastPreviewUIBgBtnClick();
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void RefreshBeastBtnUI(bool _1)
	{
		if (!Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou())
		{
			return;
		}
		if (!_1)
		{
			m_beastButton.SetActiveSafely(_1: false);
			return;
		}
		int huanShouId = Singleton<BattleManager>.Instance.mainBattle._0024aTC(BattleStaticVar.hostTeamControllerId).HuanShouId;
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(huanShouId);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			Debug.LogError("huanshouConfig==null id:" + huanShouId);
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("charConfig==null id:" + configDataSBSectHuanShouBaseInfo.CharId);
			return;
		}
		m_beastBtnImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		m_beastButton.SetActiveSafely(_1: true);
		int num = Singleton<BattleManager>.Instance.mainBattle._0024JUC(BattleStaticVar.hostTeamControllerId);
		if (num == 0)
		{
			m_beastButtonUIState.SetToUIStateExtra("Normal", true);
			return;
		}
		m_beastButtonUIState.SetToUIStateExtra("Count", true);
		m_beastBtnCdText.text = num.ToString();
	}

	private void InitBattleUIByBattleMode()
	{
		m_turnFinishButtonUIState.SetToUIStateExtra("Normal", true);
		if (BattleCardGameHelper.IsCardGame())
		{
			if (BattleStaticVar.isSpectator || Singleton<BattleManager>.Instance.isReportReplay)
			{
				m_buttonPositionStateCtrl.SetToUIStateExtra("Position3");
			}
			else if (BattleHelper._0024IUb())
			{
				m_buttonPositionStateCtrl.SetToUIStateExtra("Position2");
			}
			else
			{
				m_buttonPositionStateCtrl.SetToUIStateExtra("Postition1");
				m_visionBtnPosUIState.SetToUIStateExtra("Position2", true);
			}
			InitSouShenUI();
		}
		else
		{
			InitClasicSRPGUI();
		}
	}

	private void InitSouShenUI()
	{
		m_battleCardGameHandUIController = BattleCardGameHandUIController.Create(m_bottomRoot);
		m_battleCardGameHandUIController.ShowMainUI(false, true);
		m_battleCardGameHandUIController.SetActiveSafely(_1: false);
		m_cardHandInvokeBtnUI = BattleCardHandInvokeBtnUI.Create(m_bottomRoot);
		m_cardHandInvokeBtnUI.SetActiveSafely(_1: false);
		dragHandItemRootUI = BattleSouShenHandItemRootUI.Create(m_dragingRoot.transform);
		dragHandItemRootUI.SetActiveSafely(_1: false);
		m_cardHistoryUIController = BattleCardHistoryUIController.Create(m_componentRoot);
		m_battleCardCharInfoUI = BattleCardCharInfoUI.Create(m_componentRoot);
		m_battleCardCharInfoUI.SetActiveSafely(_1: false);
		m_battleCardCharInfoUI.EventOnCardDetailUIClose += delegate
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardCharInfoUI);
			}
		};
		m_battleCardYokaiInfoUI = BattleCardYokaiInfoUI.Create(m_componentRoot);
		m_battleCardYokaiInfoUI.SetActiveSafely(_1: false);
		m_battleCardYokaiInfoUI.EventOnCardDetailUIClose += delegate
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardYokaiInfoUI);
			}
		};
		m_battleCardSpellInfoUI = BattleCardSpellInfoUI.Create(m_componentRoot);
		m_battleCardSpellInfoUI.SetActiveSafely(_1: false);
		m_battleCardSpellInfoUI.EventOnCardDetailUIClose += delegate
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardSpellInfoUI);
			}
		};
		m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleCardCharInfoUI.m_bGImage.gameObject);
		m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleCardYokaiInfoUI.m_bGImage.gameObject);
		m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleCardSpellInfoUI.m_bGImage.gameObject);
		m_cardHistoryUIController.SetActiveSafely(_1: false);
		m_skillDescUIController = SkillDescUIController.Create(m_componentRoot);
		m_skillDescUIController.SetActiveSafely(_1: false);
		mDragDragRefinerSkillUI = UnityEngine.Object.Instantiate(m_battleCardGameHandUIController.mDragRefinerSKillItemUI.gameObject, m_dragingRoot.transform).GetComponent<BattleSouShenDragRefinerSKillItemUI>();
		mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
		m_battleCardCharInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_battleCardYokaiInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_souShenCardCustomBufId = GetSouShenCardCustomBufId();
		ConfigDataSouShenCardCustomBuf configDataSouShenCardCustomBuf = ((m_souShenCardCustomBufId != 0) ? ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(m_souShenCardCustomBufId) : null);
		m_battleBuffButton.SetActiveSafely(m_souShenCardCustomBufId != 0);
		if (configDataSouShenCardCustomBuf != null)
		{
			m_buffNameText.SetTextSafely(configDataSouShenCardCustomBuf.Name);
			m_buffDescText.SetTextSafely(configDataSouShenCardCustomBuf.Description);
			m_buffGroupCloseSelfUIWhenClickOut = m_buffGroupRoot.AddComponent<CloseSelfUIWhenClickOut>();
			m_buffGroupCloseSelfUIWhenClickOut.AddSelfUIFromRoot(m_buffGroupRoot);
			m_buffGroupCloseSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleBuffButton.gameObject);
			m_buffGroupCloseSelfUIWhenClickOut.EventOnCloseUI += () =>
			{
				m_buffGroupRoot.SetActiveSafely(_1: false);
			};
			m_battleBuffButton.AddClickListener(() =>
			{
				if (m_buffGroupCloseSelfUIWhenClickOut.m_isOpen)
				{
					m_buffGroupCloseSelfUIWhenClickOut.Close();
				}
				else
				{
					m_buffGroupCloseSelfUIWhenClickOut.OpenUI();
					m_buffGroupRoot.SetActiveSafely(_1: true);
				}
			});
		}
		m_currentBattleCardUIMask = BattleCardUIMask.None;
	}

	private int GetSouShenCardCustomBufId()
	{
		FormationPlayerInfo formationPlayerInfo = BattleStaticVar.mainBattle._0024sSC(ControllerId.ControllerId_AttackPlayer0);
		FormationPlayerInfo formationPlayerInfo2 = BattleStaticVar.mainBattle._0024sSC(ControllerId.ControllerId_DefendPlayer0);
		if (formationPlayerInfo != null)
		{
			using IEnumerator<int> enumerator = BattleStaticVar.mainBattle._0024wZC(formationPlayerInfo.UserId, BufSrcType.SouShenCardCustomBuf).GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		if (formationPlayerInfo2 != null)
		{
			using IEnumerator<int> enumerator = BattleStaticVar.mainBattle._0024wZC(formationPlayerInfo2.UserId, BufSrcType.SouShenCardCustomBuf).GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return 0;
	}

	private void InitClasicSRPGUI()
	{
		m_visionBtnPosUIState.SetToUIStateExtra("Position1", true);
	}

	public void HandleUIStateInSouShenCardBattle(BattleUILayoutEnum _1)
	{
		switch (_1)
		{
		case BattleUILayoutEnum.None:
			ShowBattleCardUIMode(BattleCardUIMask.None, true);
			break;
		case BattleUILayoutEnum.BasicCommonButton:
			if (CurrentActiveActor != null)
			{
				ShowBattleCardUIMode(BattleCardUIMask.None);
			}
			else
			{
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			break;
		}
	}

	public void ShowBattleCardUIMode(BattleCardUIMask _1, bool _1 = false, Action<bool> _1 = null)
	{
		if (!BattleCardGameHelper.IsCardGame() || IsImmediatelyReplaying)
		{
			return;
		}
		if (_1.IsMaskEnable(BattleCardUIMask.InvokeBtn) != m_currentBattleCardUIMask.IsMaskEnable(BattleCardUIMask.InvokeBtn))
		{
			if (_1.IsMaskEnable(BattleCardUIMask.InvokeBtn))
			{
				m_cardHandInvokeBtnUI.UpdateUI();
				m_cardHandInvokeBtnUI.ShowOrHide(_1: true, _1);
			}
			else
			{
				m_cardHandInvokeBtnUI.ShowOrHide(_1: false, _1);
			}
		}
		if (_1.IsMaskEnable(BattleCardUIMask.HandUI) != m_currentBattleCardUIMask.IsMaskEnable(BattleCardUIMask.HandUI))
		{
			if (_1.IsMaskEnable(BattleCardUIMask.HandUI))
			{
				m_battleCardGameHandUIController.ShowMainUI(_1: true, _1, _1);
				m_battleCardGameHandUIController.RefreshUI();
			}
			else
			{
				dragHandItemRootUI.SetActiveSafely(_1: false);
				mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
				m_battleCardGameHandUIController.ShowMainUI(_1: false, _1, _1);
			}
		}
		else
		{
			if (_1.IsMaskEnable(BattleCardUIMask.HandUI))
			{
				m_battleCardGameHandUIController.RefreshUI();
			}
			_1?.Invoke(obj: true);
		}
		if (_1.IsMaskEnable(BattleCardUIMask.CardHistoryBtn) != m_currentBattleCardUIMask.IsMaskEnable(BattleCardUIMask.CardHistoryBtn))
		{
			if (_1.IsMaskEnable(BattleCardUIMask.CardHistoryBtn))
			{
				m_cardHistoryBtn.SetActiveSafely(_1: true);
				m_battleBuffButton.SetActiveSafely(m_souShenCardCustomBufId != 0);
			}
			else
			{
				m_cardHistoryBtn.SetActiveSafely(_1: false);
				m_battleBuffButton.SetActiveSafely(_1: false);
			}
		}
		if (_1.IsMaskEnable(BattleCardUIMask.HideCardTips))
		{
			if (m_battleCardCharInfoUI.m_closeSelfUIWhenClickOut.m_isOpen)
			{
				m_battleCardCharInfoUI.m_closeSelfUIWhenClickOut.Close();
			}
			if (m_battleCardYokaiInfoUI.m_closeSelfUIWhenClickOut.m_isOpen)
			{
				m_battleCardYokaiInfoUI.m_closeSelfUIWhenClickOut.Close();
			}
			if (m_battleCardSpellInfoUI.m_closeSelfUIWhenClickOut.m_isOpen)
			{
				m_battleCardSpellInfoUI.m_closeSelfUIWhenClickOut.Close();
			}
		}
		if (_1.IsMaskEnable(BattleCardUIMask.HideCardHistoryTips))
		{
			if (m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_isOpen)
			{
				m_cardHistoryUIController.m_closeSelfUIWhenClickOut.Close();
			}
			if (m_buffGroupCloseSelfUIWhenClickOut != null && m_buffGroupCloseSelfUIWhenClickOut.m_isOpen)
			{
				m_buffGroupCloseSelfUIWhenClickOut.Close();
			}
		}
		m_currentBattleCardUIMask = _1;
	}

	public void RefreshFinishBtnUIInSouShen()
	{
		if (BattleCardGameHelper.IsCardGame() && IsShowTurnFinishButton)
		{
			string stateName = m_turnFinishButtonUIState.GetCurrentUIState().StateName;
			m_turnFinishButtonUIState.SetToUIStateExtra((!BattleCardGameHelper.HasCanDoActionsInSouShen()) ? "Highlight" : "Normal", true, false);
			if (!BattleCardGameHelper.HasCanDoActionsInSouShen() && stateName != "Highlight")
			{
				AudioPlayUtility.PlayUISound("UI_SSBX_KaPai_TiShi");
			}
		}
	}

	private void ShowOrHideCardHandUI(bool _1, bool _1)
	{
		if (!(m_cardHandInvokeBtnUI == null))
		{
			m_cardHandInvokeBtnUI.ShowOrHide(_1, _1);
		}
	}

	public void ShowCardHistoryBtnUIAnim()
	{
		m_cardHistoryBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("ReceiveCard");
	}

	private void HandleSwitchActorDetailUIInSouShen()
	{
		if (BattleCardGameHelper.IsCardGame() && CurrentLayoutState == BattleUILayoutEnum.Actor_Skill)
		{
			if (m_isShowActorDetailUI)
			{
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				ShowBattleCardUIMode(BattleCardUIMask.InvokeBtn | BattleCardUIMask.CardHistoryBtn);
			}
		}
	}

	private void TryInitXiYouUI()
	{
		if (BattleHelper._0024RUb())
		{
			m_xiyouRelicBagBtn.SetActiveSafely(_1: true);
			m_xiyouRelicBagUI = BattleXiYouRelicBagUIController.Create(m_componentRoot);
			m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_xiyouRelicBagBtn.gameObject);
		}
	}

	private void ShowOrHideMoraleUI(bool _1)
	{
		if (!(m_moraleProcessUI == null))
		{
			m_moraleProcessUI.ShowOrHide(_1);
		}
	}

	public void UpdateMoraleInfo(int _1, int _1)
	{
		if (!(m_moraleProcessUI == null))
		{
			int num = Singleton<BattleManager>.Instance.mainBattle._0024YZC();
			int num2 = Singleton<BattleManager>.Instance.mainBattle._0024zZC();
			m_moraleProcessUI.RefreshInfo(_1, num, num2);
		}
	}

	private void ResetMoraleUI()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		ConfigDataBattleSceneMoraleInfo moraleInitConfig = ConfigDataLoader.Instance.GetMoraleInitConfig(mainBattle._0024YYC());
		if (!mainBattle._0024bad() || moraleInitConfig == null)
		{
			if (m_moraleProcessUI != null)
			{
				m_moraleProcessUI.ChangeInfo(0);
				m_moraleProcessUI.SetActiveSafely(_1: false);
			}
		}
		else if (m_moraleProcessUI == null)
		{
			InitMoraleUI(moraleInitConfig.ID);
		}
		else
		{
			m_moraleProcessUI.SetActiveSafely(_1: true);
			m_moraleProcessUI.ChangeInfo(moraleInitConfig.ID);
			m_moraleProcessUI.RefreshInfo(mainBattle._0024yZC(), mainBattle._0024YZC(), mainBattle._0024zZC());
		}
	}

	public void ChangeMoraleBar(int _1)
	{
		if (_1 == 0)
		{
			if (m_moraleProcessUI != null)
			{
				m_moraleProcessUI.ChangeInfo(_1);
				m_moraleProcessUI.SetActiveSafely(_1: false);
			}
			return;
		}
		if (m_moraleProcessUI == null)
		{
			InitMoraleUI(_1);
		}
		if (!(m_moraleProcessUI == null))
		{
			m_moraleProcessUI.ChangeInfo(_1);
		}
	}

	private void InitMoraleUI(int _1 = 0)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		bool flag = mainBattle._0024bad();
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = null;
		configDataBattleSceneMoraleInfo = ((_1 != 0) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(_1) : ConfigDataLoader.Instance.GetMoraleInitConfig(mainBattle._0024YYC()));
		if (flag && configDataBattleSceneMoraleInfo != null)
		{
			m_moraleProcessUI = BattleMoraleProcessUICtrl.Create(m_topRoot.transform);
			if (!(m_moraleProcessUI == null))
			{
				m_moraleProcessUI.InitInfo(configDataBattleSceneMoraleInfo);
				int num = mainBattle._0024yZC();
				int num2 = mainBattle._0024YZC();
				int num3 = mainBattle._0024zZC();
				m_moraleProcessUI.RefreshInfo(num, num2, num3);
				m_moraleProcessUI.SetActiveSafely(_1: false);
			}
		}
	}

	private void TryDestroyWeatherSkillEffect()
	{
		if (m_weatherSkillUIEffect != null)
		{
			UnityEngine.Object.Destroy(m_weatherSkillUIEffect);
			m_weatherSkillUIEffect = null;
		}
	}

	private void EventOnWeatherSkillChange(BattleActorWeatherBuf _1)
	{
		UpdateWeatherSkillInternal(_1);
	}

	private void UpdateWeatherSkillInternal(BattleActorWeatherBuf _1)
	{
		if (IsImmediatelyReplaying)
		{
			return;
		}
		if (_1 != null)
		{
			m_defaultBG.SetActiveSafely(_1: false);
			if (m_currentWeatherSkillId != _1.WeatherBufLevelInfoId)
			{
				ConfigDataWeatherBufLevelInfo configDataWeatherBufLevelInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufLevelInfo(_1.WeatherBufLevelInfoId);
				if (configDataWeatherBufLevelInfo != null)
				{
					if (!string.IsNullOrEmpty(configDataWeatherBufLevelInfo.Icon))
					{
						m_weatherSkillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataWeatherBufLevelInfo.Icon);
					}
					TryDestroyWeatherSkillEffect();
					m_weatherSkillUIEffect = GameObjectInstanteUtil.Instantiate(Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataWeatherBufLevelInfo.UIEffectPath), m_backgroundParent);
					if (m_weatherSkillUIEffect != null)
					{
						CommonUIStateController component = m_weatherSkillUIEffect.GetComponent<CommonUIStateController>();
						if (component != null)
						{
							component.SetToUIStateExtra("Show");
						}
					}
				}
			}
			if (!TeamUtility.IsFriendTeamType(_1._0024kbC()))
			{
				m_weatherSkillEnemySign.SetActiveSafely(_1: true);
				m_weatherSkillIconUIState.SetToUIStateExtra("Enemy");
			}
			else
			{
				m_weatherSkillEnemySign.SetActiveSafely(_1: false);
				m_weatherSkillIconUIState.SetToUIStateExtra("Player");
			}
			m_weatherSkillIconGroup.SetActiveSafely(_1: true);
			m_weatherSkillLifeTime.text = _1.ElapseTurn.ToString();
			m_currentWeatherSkillId = _1.WeatherBufLevelInfoId;
		}
		else
		{
			m_defaultBG.SetActiveSafely(_1: true);
			m_defaultBGUIState.SetToUIStateExtra("Show");
			m_weatherSkillIconGroup.SetActiveSafely(_1: false);
			TryDestroyWeatherSkillEffect();
			m_currentWeatherSkillId = -1;
		}
	}

	private void OnAutoBattleUIStateChange(ControllerId _1, bool _1)
	{
		if (_1 == BattleStaticVar.hostTeamControllerId)
		{
			Debug.Log("OnAutoBattleUIStateChange {0}", _1);
			IsAutoFight = _1;
			if ((BattleStaticVar.mainBattle._0024eYC().AutoBattleType == BattleAutoPlayType.BattleAutoPlayType_Disable) & _1)
			{
				Debug.LogError($"开启自动战斗错误 battleSceneId:{BattleStaticVar.mainBattle._0024YYC()}");
			}
			RefreshAutoBattleBtnUI();
		}
		UpdateBattleSkipButtonState();
	}

	private void OnEditEnd(string _1)
	{
		m_danmuInputField.text = CommonUtility.FilterEmoji(_1);
	}

	private void EventOnBattleConditionShow(Action _1)
	{
		Action action = () =>
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_Mountain)
			{
				IEnumerable<int> source = GameStaticVar.gamePlayer._0024stD();
				int num = (source.Any() ? source.First() : 0);
				if (m_battleSceneBuffUIController == null)
				{
					GameObject assetInContainer = GetAssetInContainer<GameObject>("BattleSceneBuffPrefab");
					m_battleSceneBuffUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneBuffUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_bottomRoot));
				}
				if (m_battleSceneBuffUIController != null)
				{
					m_battleSceneBuffUIController.ShowBattleCondition(num, _1);
				}
				else if (_1 != null)
				{
					_1();
				}
			}
			else if ((BattleHelper._0024jUb() || BattleHelper._0024IUb()) && !Singleton<BattleManager>.Instance.isReportReplay)
			{
				if (m_battlePourUIController == null)
				{
					GameObject assetInContainer2 = GetAssetInContainer<GameObject>("BattlePourUIPrefab");
					m_battlePourUIController = GameObjectUtility.AddControllerToGameObject<BattlePourUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer2, m_componentRoot));
				}
				if (m_battlePourUIController != null)
				{
					m_battlePourUIController.ShowBattleCondition(_1);
				}
				else if (_1 != null)
				{
					_1();
				}
			}
			else if (_1 != null)
			{
				_1();
			}
		};
		m_battleConditionUIController.ShowBattleCondition(action);
	}

	private void EventOnCampActionStarting(BattleCamp _1, bool _1, bool _1, Action _1)
	{
		UpdateBattleRoundInfo();
		UpdateCurBgm();
	}

	private void EventOnBattleBgmChanged(string _1)
	{
		if (!_1.Contains(','))
		{
			m_overrideAttackBgm = _1;
			m_overrideDefendBgm = _1;
		}
		else
		{
			string[] array = _1.Split(',');
			if (array.Length == 2)
			{
				m_overrideAttackBgm = array[0].Trim();
				m_overrideDefendBgm = array[1].Trim();
			}
			else
			{
				Debug.LogError("播放Bgm错误 " + _1);
			}
		}
		UpdateCurBgm();
	}

	private void EventOnBattleBgmResetted()
	{
		m_overrideAttackBgm = string.Empty;
		m_overrideDefendBgm = string.Empty;
	}

	private void EventOnMoveSectionBegin(int _1)
	{
		m_skillFunctionUIController.EnableOrDisableSkillButtons(_1: false);
	}

	private void EventOnMoveSectionEnd(int _1)
	{
		m_skillFunctionUIController.EnableOrDisableSkillButtons(_1: true);
	}

	private void EventOnSettingChange()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_OldRegionTeam)
		{
			UpdateBattleSpeed(false, false);
			SetAnimationSwitchButtonState((CombatAniMode)BattleStaticVar.CombatAniMode);
		}
	}

	private void EventOnUnityTimelineBegin()
	{
		if (Singleton<BattleSceneManager>.Instance.CurrentMapType == MapType.E_MAIN && !BattleStaticVar.isPerformanceBattle && BattleStaticVar.isInMainBattleState)
		{
			ShowOrHideBattleUI(_1: false);
		}
	}

	private void EventOnUnityTimelineEnd()
	{
		if (Singleton<BattleSceneManager>.Instance.CurrentMapType == MapType.E_MAIN && !BattleStaticVar.isPerformanceBattle && BattleStaticVar.isInMainBattleState)
		{
			ShowOrHideBattleUI(_1: true);
		}
	}

	private void UpdateCurBgm()
	{
		if (BattleLocalManager.Instance.needSkipPerform)
		{
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
		if (configDataBattleSceneInfo != null)
		{
			string text;
			if (TeamUtility.IsTeamCamp(TeamUtility.GetHostTeamType(), BattleStaticVar.activeCamp))
			{
				text = (string.IsNullOrEmpty(m_overrideAttackBgm) ? configDataBattleSceneInfo.AttackTeamBGM : m_overrideAttackBgm);
			}
			else
			{
				text = (string.IsNullOrEmpty(m_overrideDefendBgm) ? configDataBattleSceneInfo.DefendTeamBGM : m_overrideDefendBgm);
			}
			AudioPlayUtility.PlayBackGroundMusic(text);
		}
	}

	private void ShowOrHideArmyRelationUI(bool _1, bool _1 = false, bool _1 = false)
	{
		if (BattleStaticVar.mainBattle._0024twA() > 0)
		{
			m_armyRelationUIState.SetActiveSafely(_1: false);
		}
		else
		{
			m_armyRelationUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1);
		}
	}

	private void UpdateBattleRoundInfo()
	{
		int num = Singleton<BattleManager>.Instance.mainBattle._0024gUC() + 1;
		int num2 = Singleton<BattleManager>.Instance.mainBattle._0024TZC();
		UpdateBattleSkipButtonState();
		m_roundNumText.text = $"{num}/{num2}";
		m_roundNumRoot.SetActiveSafely(_1: true);
	}

	private void UpdateBattleSkipButtonState()
	{
		bool flag = Singleton<BattleManager>.Instance.mainBattle._0024gUC() + 1 >= ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ArenaSkipBattleTurnNum);
		bool flag2 = Singleton<BattleManager>.Instance.mainBattle._0024gyC();
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = BattleHelper._0024dUb(BattleStaticVar.battleType, BattleStaticVar.battleSceneId);
		bool flag3 = configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous;
		IEnumerable<int> source = BattleStaticVar.mainBattle._0024FXA();
		IEnumerable<int> source2 = BattleStaticVar.mainBattle._0024gXA();
		bool flag4 = source.Count() == source2.Count();
		if (flag && (flag2 || ((flag3 && IsAutoFight) & flag4)))
		{
			m_skipBattleButton.SetActiveSafely(_1: true);
		}
		else
		{
			m_skipBattleButton.SetActiveSafely(_1: false);
		}
	}

	private void ShowOrHideActorInfo(bool _1)
	{
		if (_1)
		{
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(_1: false, null, _1: true);
			RefreshBeastBtnUI(_1: false);
			UpdateAndShowCurrentActorDetailUI(_1: false);
			ShowOrHideFaBaoSkillFunctionUI(false, false, false);
			ShowOrHideCardHandUI(false, false);
			ShowOrHideBossDamageNum(CurrentActiveActor == null);
			ShowOrHideUIByBattleType(_1: false);
			m_chatButton.SetActiveSafely(_1: false);
			m_dangerRangeButton.SetActiveSafely(_1: false);
			m_visionButton.SetActiveSafely(_1: false);
			m_turnFinishButton.SetActiveSafely(_1: false);
			m_smartFocusButton.SetActiveSafely(_1: false);
			TryShowOrHideRemainTime(_1: false);
		}
		else
		{
			SetCommonButtonState(CurrentLayoutState, CurrentActiveActor);
		}
	}

	private void HideActorDetailInfo()
	{
		m_battleActorDetailUICtrl.HideActorDetailUI();
		m_battleActorDetailDivineUICtrl.HideActorDetailUI();
		HideHuanShouDetailUI();
		HideMRIDetailUI();
		HideSBSectTrapDetailUI();
	}

	private void HideCurrentActorDetailInfo()
	{
		if (CurrentActorIsHuansHou)
		{
			HideHuanShouDetailUI();
		}
		else if (CurrentActorIsSBSectOrgan)
		{
			HideSBSectTrapDetailUI();
		}
		else if (CurrentActorIsMRI)
		{
			HideMRIDetailUI();
		}
		else if (IsDivineWeaponSkillAccessible || IsSouShenMonsterWithEffect)
		{
			m_battleActorDetailUICtrl.HideActorDetailUI();
		}
		else
		{
			m_battleActorDetailDivineUICtrl.HideActorDetailUI();
		}
	}

	private void UpdateAndShowCurrentActorDetailUI(bool _1 = true)
	{
		if (CurrentActorIsHuansHou)
		{
			if (_1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
				HideSBSectTrapDetailUI();
			}
			UpdateAndShowHuanShouDetailUI(CurrentActiveActor);
		}
		else if (CurrentActorIsSBSectOrgan)
		{
			if (_1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
				HideHuanShouDetailUI();
			}
			UpdateAndShowSBSectTrapDetailUI(CurrentActiveActor);
		}
		else if (CurrentActorIsMRI)
		{
			if (_1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
			}
			UpdateAndShowMRIDetailUI(CurrentActiveActor);
		}
		else if (IsDivineWeaponSkillAccessible || IsSouShenMonsterWithEffect)
		{
			if (_1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				HideHuanShouDetailUI();
				HideSBSectTrapDetailUI();
				HideMRIDetailUI();
			}
			m_battleActorDetailDivineUICtrl.UpdateAndShowActorDetailUI(CurrentActiveActor);
		}
		else
		{
			if (_1)
			{
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
				HideHuanShouDetailUI();
				HideSBSectTrapDetailUI();
				HideMRIDetailUI();
			}
			m_battleActorDetailUICtrl.UpdateAndShowActorDetailUI(CurrentActiveActor);
		}
	}

	private void UpdateAndShowHuanShouDetailUI(BattleActorInfo _1)
	{
		if (m_battleActorHuanShouDetailUICtrl == null)
		{
			m_battleActorHuanShouDetailUICtrl = BattleActorHuanShouDetailUIController.CreateUIController(m_bottomRoot);
		}
		m_battleActorHuanShouDetailUICtrl.UpdateAndShowActorDetailUI(_1);
	}

	private void HideHuanShouDetailUI()
	{
		if (m_battleActorHuanShouDetailUICtrl != null)
		{
			m_battleActorHuanShouDetailUICtrl.HideActorDetailUI();
		}
	}

	private void UpdateAndShowSBSectTrapDetailUI(BattleActorInfo _1)
	{
		if (m_battleActorSbSectTrapDetailUIController == null)
		{
			m_battleActorSbSectTrapDetailUIController = BattleActorSBSectTrapDetailUIController.CreateUIController(m_bottomRoot);
		}
		m_battleActorSbSectTrapDetailUIController.UpdateAndShowActorDetailUI(_1);
	}

	private void HideSBSectTrapDetailUI()
	{
		if (m_battleActorSbSectTrapDetailUIController != null)
		{
			m_battleActorSbSectTrapDetailUIController.HideActorDetailUI();
		}
	}

	private void UpdateAndShowMRIDetailUI(BattleActorInfo _1)
	{
		if (m_battleActorMRIDetailUICtrl == null)
		{
			m_battleActorMRIDetailUICtrl = BattleActorMRIDetailUICtrl.CreateUIController(m_bottomRoot);
		}
		m_battleActorMRIDetailUICtrl.UpdateAndShowActorDetailUI(_1);
	}

	private void HideMRIDetailUI()
	{
		if (m_battleActorMRIDetailUICtrl != null)
		{
			m_battleActorMRIDetailUICtrl.HideActorDetailUI();
		}
	}

	private void EventOnBossSkillWarning(long _1, bool _1, string _1)
	{
		if (_1)
		{
			m_bossSkillWarningUIController.ShowBossSkillWarningTip(_1, _1);
		}
		else
		{
			m_bossSkillWarningUIController.HideBossSkillWarningTip(_1);
		}
	}

	private void UpdateVisionButtonUIState(int _1)
	{
		if (IsShowFightViewButton)
		{
			if (m_cameraVisionIndex == 0)
			{
				m_visionUIState.SetToUIStateExtra("Vision1");
			}
			else
			{
				m_visionUIState.SetToUIStateExtra("Vision2");
			}
		}
	}

	private void InitFaBaoSkillFunctionUIController()
	{
		if (BattleHelper._0024tUb())
		{
			InitFaBaoSkillFunctionUIControllerInternal();
		}
		else if (BattleFaBaoHelper.IsFaBaoFunctionOpen() || BattleFaBaoHelper.IsCustomFabaoBattleType())
		{
			if (BattleFaBaoHelper.IsBattleEquippedAnyFaBao())
			{
				InitFaBaoSkillFunctionUIControllerInternal();
			}
			else
			{
				ClearFaBaoSkillFunctionUICtrl();
			}
		}
		else
		{
			ClearFaBaoSkillFunctionUICtrl();
		}
	}

	private void InitFaBaoSkillFunctionUIControllerInternal()
	{
		if (!m_faBaoSkillFunctionUIController)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleSkillTurntablePrefab"), m_bottomRoot);
			gameObject.transform.SetAsFirstSibling();
			m_faBaoSkillFunctionUIController = GameObjectUtility.AddControllerToGameObject<FaBaoSkillFunctionUIController>(gameObject);
		}
	}

	private void ClearFaBaoSkillFunctionUICtrl()
	{
		if ((bool)m_faBaoSkillFunctionUIController)
		{
			m_faBaoSkillFunctionUIController.Clear();
			GameObject obj = m_faBaoSkillFunctionUIController.gameObject;
			m_faBaoSkillFunctionUIController = null;
			UnityEngine.Object.Destroy(obj);
		}
	}

	private void InitAffixUI()
	{
		if (!BuddhaAffixInBattleUIController.IsNeedShowUI())
		{
			return;
		}
		if (m_affixInBattleUIController != null)
		{
			m_affixInBattleUIController.InitByCurrentBattle();
			m_affixInBattleUIController.ShowUI(false, true);
			return;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SealUIPrefab.prefab");
		if (!(gameObject == null))
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, transform);
			m_affixInBattleUIController = GameObjectUtility.AddControllerToGameObject<BuddhaAffixInBattleUIController>(gameObject2);
			m_affixInBattleUIController.InitByCurrentBattle();
			m_affixInBattleUIController.ShowUI(false, true);
			m_affixInBattleUIController.m_sealButton.OnClick.AddListener(() =>
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2Default();
			});
		}
	}

	private void OnDanmuWriteButtonClick(UIControllerBase _1)
	{
		m_danmuInputGroup.SetActiveSafely(_1: true);
		m_danmuInputField.text = "";
		m_danmuInputField.ActivateInputField();
		ShowOrHideFaBaoSkillFunctionUI(false, false, true);
	}

	private void OnDanmuInputFieldCloseButtonClick(UIControllerBase _1)
	{
		m_danmuInputGroup.SetActiveSafely(_1: false);
		m_danmuInputField.text = "";
		ShowOrHideFaBaoSkillFunctionUI(true, false, true);
	}

	private void OnVisionButtonClick(UIControllerBase _1)
	{
		if (MonoSingleton<BattleSceneCameraManager>.Instance.IsBlending())
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_FightView, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FightView);
			return;
		}
		m_cameraVisionIndex++;
		if (m_cameraVisionIndex == MaxCameraVisionIndex)
		{
			m_cameraVisionIndex -= MaxCameraVisionIndex;
		}
		UpdateVisionButtonUIState(m_cameraVisionIndex);
		RepeatedField<int> cameraVisions = Singleton<BattleManager>.Instance.mainBattle._0024eYC().CameraVisions;
		if (m_cameraVisionIndex >= cameraVisions.Count)
		{
			m_cameraVisionIndex = 0;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.SwitchSceneMapCamera(cameraVisions.get_Item(m_cameraVisionIndex));
	}

	private void OnActorHeadButtonClick(UIControllerBase _1)
	{
		m_isShowActorDetailUI = true;
		HideCurrentActorDetailInfo();
		ShowOrHideActorInfo(_1: true);
	}

	private void OnClickGMButton(UIControllerBase _1)
	{
	}

	private void OnWeatherSkillButtonClick(UIControllerBase _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		list.Add(Singleton<BattleManager>.Instance.mainBattle._0024TYC());
		m_facilityUIController.ShowFacilityInfo(list);
	}

	private void InitView4Relic()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_RelicBattle)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LingQiZhanZhanZhongPanel.prefab"), m_relicMissionDummy);
			m_relicMissionUI = GameObjectUtility.AddControllerToGameObject<BattleRelicBattleMissionUICtrl>(gameObject);
			m_relicMissionUI.SetActiveSafely(_1: false);
			UpdateRelicMissionInfo();
		}
	}

	public void UpdateRelicMissionInfo()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RelicBattle)
		{
			return;
		}
		int num = GameStaticVar.gamePlayer._0024wUd();
		if (num != 0)
		{
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num);
			if (configDataRelicBattleLevelInfo != null)
			{
				IEnumerable<int> source = Singleton<BattleManager>.Instance.mainBattle._0024fXA();
				m_relicMissionText.SetTextSafely($"{source.Count()}/{configDataRelicBattleLevelInfo.BattleAchievement.Count}");
			}
		}
	}

	public void ShowOrHideRelicUI(bool _1)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RelicBattle || !(Singleton<BattleManager>.Instance.mainBattle is Battle4Relic battle4Relic))
		{
			return;
		}
		m_relicScoreGroup.SetActiveSafely(_1);
		m_relicMissionBtn.SetActiveSafely(_1);
		if (battle4Relic._0024zAd(out var _2, out var _3))
		{
			m_relicScoreTxt1.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_2));
			m_relicScoreTxt0.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_3));
			if (_1)
			{
				UpdateRelicMissionInfo();
			}
		}
	}

	public void ShowRelicMissionUI(int _1, Action _1, bool _1)
	{
		if (!(m_relicMissionUI == null))
		{
			m_relicMissionUI.ShowOrHideUI(_1, _1, _1);
			if (_1)
			{
				UpdateRelicMissionInfo();
			}
		}
	}

	public void ShowOrHideUIByBattleType(bool _1)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_RelicBattle:
			ShowOrHideRelicUI(_1);
			break;
		case BattleType.BattleType_CTriditionalStyle:
			ShowOrHideCtriditionStyleUI(_1);
			break;
		case BattleType.BattleType_GDTribulation:
			m_lingHangSkillUICtrl?.SetActiveSafely(_1);
			break;
		case BattleType.BattleType_SixXuanXu:
			_1 &= BattleUIActiveState;
			NotifySixXuanXuUIShowOrHide(_1, _1 && m_facilityUIController.hasFacilityShow);
			break;
		}
	}

	private void ShowOrHideActorInfoUI(bool _1, BattleActorInfo _1 = null, bool _1 = false)
	{
		if (_1)
		{
			if (m_battleActorUIController != null)
			{
				m_battleActorUIController.UpdateAndShowActorBaseUI(_1);
			}
			if (m_battleBossUIController != null && m_hasBigBloodActor)
			{
				m_battleBossUIController.SetActiveSafely(_1: true);
			}
		}
		else
		{
			if (m_battleActorUIController != null)
			{
				m_battleActorUIController.HideActorBaseUI();
			}
			if (m_battleBossUIController != null && !_1)
			{
				m_battleBossUIController.SetActiveSafely(_1: false);
			}
		}
	}

	public void PlayCtriditionalExpAni(ActionProcessGetKillExp _1, Action _1)
	{
		if (!(m_ctriditionalStyleUICtrl == null))
		{
			m_ctriditionalStyleUICtrl.PlayExpAni(_1, _1);
			m_ctriditionalStyleUICtrl.PlayScoreAni(_1);
			m_ctriditionalStyleUICtrl.UpdateView();
		}
	}

	private void InitCTriditionalStyleUI()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_CTriditionalStyle)
		{
			m_withdrawBtnPosState.SetToUIStateExtra("Activity", true);
			string text = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SanGuoBattlePanel.prefab";
			GameObject asset = AssetUtility.GetAsset<GameObject>(text);
			if (null == asset)
			{
				Debug.LogError("InitCTriditionalStyleUI, assetPrefab is null, path = " + text);
				return;
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_commonDummy);
			m_ctriditionalStyleUICtrl = GameObjectUtility.AddControllerToGameObject<BattleCtriditionalStyleUICtrl>(gameObject);
			m_ctriditionalStyleUICtrl.SetActiveSafely(_1: false);
		}
	}

	private void ShowOrHideCtriditionStyleUI(bool _1)
	{
		if (!(m_ctriditionalStyleUICtrl == null))
		{
			m_ctriditionalStyleUICtrl.SetActiveSafely(_1);
			if (_1)
			{
				m_ctriditionalStyleUICtrl.UpdateView();
			}
		}
	}

	public void UpdateCtriditionStyleTotalScore()
	{
		if (!(m_ctriditionalStyleUICtrl == null))
		{
			m_ctriditionalStyleUICtrl.UpdateView(_1: true);
		}
	}

	public void UpdateEnclosureSkill(BattleActorEnclosureBuf _1)
	{
		EventOnEnclosureSkillChange(_1, _1?.EnclosureLevel ?? 0, _1?.ElapseTurn ?? 0);
	}

	private void EventOnEnclosureSkillChange(BattleActorEnclosureBuf _1, int _1, int _1)
	{
		if (IsImmediatelyReplaying)
		{
			return;
		}
		if (_1 == null)
		{
			ClearEnclosureSkill();
			return;
		}
		LevelInfo levelInfo = _1.Config.LevelInfos.Find((LevelInfo levelInfo2) => levelInfo2.Level == _1);
		ConfigDataEnclosureBufLevelInfo configDataEnclosureBufLevelInfo = ((levelInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataEnclosureBufLevelInfo(levelInfo.LevelConfigId));
		if (configDataEnclosureBufLevelInfo == null)
		{
			ClearEnclosureSkill();
			return;
		}
		if (m_currentEnclosureBuf != _1 || m_currentEnclosureLevelInfo != configDataEnclosureBufLevelInfo)
		{
			m_enclosureSkillIcon.sprite = (string.IsNullOrEmpty(configDataEnclosureBufLevelInfo.Icon) ? null : Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataEnclosureBufLevelInfo.Icon));
			m_enclosureSkillIcon.enabled = m_enclosureSkillIcon.sprite != null;
			TryDestroyEnclosureSkillEffect();
			if (!string.IsNullOrEmpty(configDataEnclosureBufLevelInfo.UIEffectPath))
			{
				GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataEnclosureBufLevelInfo.UIEffectPath);
				if (resource != null)
				{
					m_enclosureSkillUIEffect = GameObjectInstanteUtil.Instantiate(resource, m_enclosureEffectParent);
					CommonUIStateController component = m_enclosureSkillUIEffect.GetComponent<CommonUIStateController>();
					if (component != null && component.GetUIStateDescByName("Show") != null)
					{
						component.SetToUIStateExtra("Show");
					}
				}
			}
		}
		if (m_currentEnclosureBuf != null && m_currentEnclosureBuf != _1 && m_facilityUIController.ShowingEnclosure == m_currentEnclosureBuf)
		{
			m_facilityUIController.HideFacilityInfo();
		}
		bool flag = !TeamUtility.IsFriendTeamType(_1._0024kbC());
		m_enclosureSkillEnemySign.SetActiveSafely(flag);
		m_enclosureSkillIconUIState.SetToUIStateExtra(flag ? "Enemy" : "Player");
		m_enclosureSkillLifeTime.text = ((_1 < 0) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever) : _1.ToString());
		m_enclosureSkillIconGroup.SetActiveSafely(_1: true);
		m_currentEnclosureBuf = _1;
		m_currentEnclosureLevelInfo = configDataEnclosureBufLevelInfo;
		m_currentEnclosureLifeTime = _1;
		if (m_facilityUIController.ShowingEnclosure == _1)
		{
			m_facilityUIController.ShowEnclosureInfo(_1, configDataEnclosureBufLevelInfo, _1);
		}
	}

	private void EventOnEnclosureSkillRetreat(BattleActorEnclosureBuf _1)
	{
		if (!IsImmediatelyReplaying && m_currentEnclosureBuf == _1)
		{
			ClearEnclosureSkill();
		}
	}

	private void OnEnclosureSkillButtonClick(UIControllerBase _1)
	{
		if (m_currentEnclosureBuf != null && m_currentEnclosureLevelInfo != null)
		{
			m_facilityUIController.ShowEnclosureInfo(m_currentEnclosureBuf, m_currentEnclosureLevelInfo, m_currentEnclosureLifeTime);
		}
	}

	private void ClearEnclosureSkill()
	{
		m_enclosureSkillIconGroup.SetActiveSafely(_1: false);
		m_enclosureSkillEnemySign.SetActiveSafely(_1: false);
		m_enclosureSkillIcon.sprite = null;
		m_enclosureSkillIcon.enabled = false;
		m_enclosureSkillLifeTime.text = string.Empty;
		TryDestroyEnclosureSkillEffect();
		if (m_currentEnclosureBuf != null && m_facilityUIController != null && m_facilityUIController.ShowingEnclosure == m_currentEnclosureBuf)
		{
			m_facilityUIController.HideFacilityInfo();
		}
		m_currentEnclosureBuf = null;
		m_currentEnclosureLevelInfo = null;
		m_currentEnclosureLifeTime = 0;
	}

	private void TryDestroyEnclosureSkillEffect()
	{
		if (m_enclosureSkillUIEffect != null)
		{
			m_enclosureSkillUIEffect.SetActive(value: false);
			UnityEngine.Object.Destroy(m_enclosureSkillUIEffect);
			m_enclosureSkillUIEffect = null;
		}
	}
}
