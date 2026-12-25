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
			if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_FightView, out var _))
			{
				return false;
			}
			RepeatedField<int> cameraVisions = Singleton<BattleManager>.Instance.mainBattle._0024ied().CameraVisions;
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
				return BattleHelper._0024Uvb();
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
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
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
			if (!IsAutoFight && !BattleStaticVar.isPlayerTurnEnd && !BattleStaticVar.isTeamUpMode && !BattleHelper._0024vvb() && BattleStaticVar.battleType != BattleType.BattleType_ArenaBattle && !Singleton<BattleManager>.Instance.isReportReplay)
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
			return charInstanceInfo.m_divineWeaponUnitInfo._0024eGb() > 0;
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
			ConfigDataSouShenMonsterCardInfo p;
			return BattleCardGameHelper.IsSouShenMonsterWithEffect(CurrentActiveActor.BattleActor, out p);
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
			return CurrentActiveActor.BattleActor._0024VgC() == BattleActorType.HuanShou;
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
			return CurrentActiveActor._0024Hub();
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
			return CurrentActiveActor.BattleActor._0024xKC();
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

	public MajorBattleFieldSuppliesGroupUIController SuppliesUIController { get; private set; }

	public event Action<bool, BattleActorChar, bool> EventOnSixXuanXuUIShowOrHide;

	public event Action EventOnBeastPreviewUIBgBtnClick;

	public event Action<BattleCardDetailInfoUIBase> EventOnCardDetailUIClose;

	private void NotifySixXuanXuUIShowOrHide(bool p1, bool p2 = false)
	{
		if (EventOnSixXuanXuUIShowOrHide != null)
		{
			EventOnSixXuanXuUIShowOrHide(p1, CurrentActiveActor?.BattleActor, p2);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_withdrawBtnPosState.SetToUIStateExtra("Normal", p2: true);
		GameObject assetInContainer = GetAssetInContainer<GameObject>("BattleRoundPrefab");
		m_battleRoundUIController = GameObjectUtility.AddControllerToGameObject<BattleRoundUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_componentRoot));
		GameObject assetInContainer2 = GetAssetInContainer<GameObject>("BattleBeginUIPrefab");
		m_battleConditionUIController = GameObjectUtility.AddControllerToGameObject<BattleWinConditionUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer2, m_componentRoot));
		GameObject p = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleActorDetailUIPrefab"), m_bottomRoot);
		m_battleActorDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleActorDetailUIController>(p);
		GameObject p2 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("BattleActorGodWeaponDetailUIPrefab"), m_bottomRoot);
		m_battleActorDetailDivineUICtrl = GameObjectUtility.AddControllerToGameObject<BattleActorDetailDivineUIController>(p2);
		if (BattleStaticVar.mainBattle._0024OWA() > 0)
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
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.ShowSceneActorBlood, OnBigBloodActorShown);
		GameObject assetInContainer3 = GetAssetInContainer<GameObject>("BossSkillWarningUIPrefab");
		m_bossSkillWarningUIController = GameObjectUtility.AddControllerToGameObject<BossSkillWarningUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer3, m_componentRoot0));
		if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattleAttack && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			GameObject assetInContainer4 = GetAssetInContainer<GameObject>("GuildBattleFetterUIPrefab");
			m_guildBattleFetterUIController = GameObjectUtility.AddControllerToGameObject<GuildBattleFetterUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer4, m_marginRoot));
			m_guildBattleFetterUIController.UpdateTitleText(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleEnemyFetter));
			m_guildBattleFetterUIController.UpdateFetterButtonUIState(p1: true);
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
		m_danmuInputField.characterLimit = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxLevelDanmakuEntryLength);
		m_danmuInputField.onEndEdit.AddListener(OnEditEnd);
		MaxCameraVisionIndex = Singleton<BattleManager>.Instance.mainBattle._0024ied().CameraVisions.Count;
		RegisterEvents();
		ShowOrHideBattleUI(p1: false);
		m_danmuInputGroup.SetActiveSafely(p2: false);
		InitAffixUI();
		InitCTriditionalStyleUI();
		InitBattleUIByBattleMode();
		SetCommonButtonState(BattleUILayoutEnum.None);
		m_chatUIState.SetToUIStateExtra(((BattleHelper._0024vvb(p1: false) || BattleHelper._0024Uvb()) && !Singleton<BattleManager>.Instance.isReportReplay) ? "Expression" : "Chat");
		m_cardHistoryBtn.SetActiveSafely(p2: false);
		m_couponButton.SetActiveSafely(BattleHelper._0024lVb());
		m_couponButtonTxt.SetTextSafely(BagUtilty.GetWorldRiftBattleTicketNum());
		m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
		InitBeastUI();
		TryInitXiYouUI();
		InitMoraleUI();
		InitView4Relic();
	}

	public override void Clear()
	{
		if (SuppliesUIController != null)
		{
			SuppliesUIController.Clear();
			UnityEngine.Object.Destroy(SuppliesUIController.gameObject);
			SuppliesUIController = null;
		}
		if (m_curMainBattle != null)
		{
			m_curMainBattle.EventBigBloodBossChanged -= InitBossBasicInfo;
			m_curMainBattle = null;
		}
		Singleton<EventManager>.Instance._0024zob<int>(EventID.ShowSceneActorBlood, OnBigBloodActorShown);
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

	public void UpdateLingHangSkillInfo(int p1)
	{
		if (!BattleHelper._0024BVb() || p1 <= 0)
		{
			if (m_lingHangSkillUICtrl != null)
			{
				m_lingHangSkillUICtrl.UpdateView(0);
			}
			return;
		}
		if (m_lingHangSkillUICtrl == null)
		{
			m_lingHangSkillUICtrl = BattleLingHangSkillUIController.Create(m_topRoot.transform, p2: false);
		}
		m_lingHangSkillUICtrl.UpdateView(p1);
	}

	protected void RegisterEvents()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.Change_BattleBgm, EventOnBattleBgmChanged);
		Singleton<EventManager>.Instance._0024wob(EventID.Update_BattleBgm, UpdateCurBgm);
		Singleton<EventManager>.Instance._0024wob(EventID.Reset_BattleBgm, EventOnBattleBgmResetted);
		Singleton<EventManager>.Instance._0024wob(EventID.SET_BATTLE_CHANGE, EventOnSettingChange);
		Singleton<EventManager>.Instance._0024yob<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024Wob<Action>(EventID.BattleMessage_ShowBattleCondition, EventOnBattleConditionShow);
		Singleton<EventManager>.Instance._0024wob(EventID.UnityTimelineBegin, EventOnUnityTimelineBegin);
		Singleton<EventManager>.Instance._0024wob(EventID.UnityTimelineEnd, EventOnUnityTimelineEnd);
		Singleton<EventManager>.Instance._0024Xob<long, bool, string>(EventID.BattleEvent_BossSkillWarning, EventOnBossSkillWarning);
		Singleton<EventManager>.Instance._0024xob<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024Wob<BattleActorWeatherBuf>(EventID.BattleEvent_WeatherSkillChange, EventOnWeatherSkillChange);
		Singleton<EventManager>.Instance._0024Xob<BattleActorEnclosureBuf, int, int>(EventID.BattleEvent_EnclosureSkillChange, EventOnEnclosureSkillChange);
		Singleton<EventManager>.Instance._0024Wob<BattleActorEnclosureBuf>(EventID.BattleEvent_EnclosureSkillRetreat, EventOnEnclosureSkillRetreat);
		Singleton<EventManager>.Instance._0024wob(EventID.BattleTreasureBoxGained, UpdateBattleSkipButtonState);
	}

	protected void UnregisterEvents()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.Change_BattleBgm, EventOnBattleBgmChanged);
		Singleton<EventManager>.Instance._0024Yob(EventID.Update_BattleBgm, UpdateCurBgm);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reset_BattleBgm, EventOnBattleBgmResetted);
		Singleton<EventManager>.Instance._0024AOb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024zob<Action>(EventID.BattleMessage_ShowBattleCondition, EventOnBattleConditionShow);
		Singleton<EventManager>.Instance._0024Yob(EventID.SET_BATTLE_CHANGE, EventOnSettingChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.UnityTimelineBegin, EventOnUnityTimelineBegin);
		Singleton<EventManager>.Instance._0024Yob(EventID.UnityTimelineEnd, EventOnUnityTimelineEnd);
		Singleton<EventManager>.Instance._0024aOb<long, bool, string>(EventID.BattleEvent_BossSkillWarning, EventOnBossSkillWarning);
		Singleton<EventManager>.Instance._0024Zob<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024zob<BattleActorWeatherBuf>(EventID.BattleEvent_WeatherSkillChange, EventOnWeatherSkillChange);
		Singleton<EventManager>.Instance._0024aOb<BattleActorEnclosureBuf, int, int>(EventID.BattleEvent_EnclosureSkillChange, EventOnEnclosureSkillChange);
		Singleton<EventManager>.Instance._0024zob<BattleActorEnclosureBuf>(EventID.BattleEvent_EnclosureSkillRetreat, EventOnEnclosureSkillRetreat);
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleTreasureBoxGained, UpdateBattleSkipButtonState);
	}

	public void UpdateButtonDefaultState()
	{
		m_skipBattleButton.SetActiveSafely(p2: false);
		if (Singleton<BattleManager>.Instance.mainBattle._0024kDd())
		{
			Debug.Log("[Tip]竞技场强制自动战斗开启");
			OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, p2: true);
		}
		else if (Singleton<BattleManager>.Instance.IsActiveContinuousBattle)
		{
			OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, p2: true);
		}
		else
		{
			OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, BattleStaticVar.isHostTeamTrusteeship, p3: true);
		}
		ShowOrHideContinueBattleButton(BattleHelper._0024tvb());
		UpdateContinueBattleState(Singleton<BattleManager>.Instance.IsActiveContinuousBattle);
		int p;
		if (BattleStaticVar.battleType == BattleType.BattleType_OldRegionTeam)
		{
			m_speedGrayComponent.SetGrayState(p1: false);
			Singleton<TimeScaleManager>.Instance.SetPerformTimeScaleMode(EPerformTimeScaleMode.SpeedX2);
			m_speedUIState.SetToUIStateExtra("2TimesFast");
			SetAnimationSwitchButtonState(CombatAniMode.Close);
		}
		else
		{
			bool flag = GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_TwoTimesSpeed, out p);
			UpdateBattleSpeed(p1: false, !flag);
			SetAnimationSwitchButtonState((CombatAniMode)BattleStaticVar.CombatAniMode);
		}
		m_autoCombatGrayComponent.SetGrayState(!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_FightAuto, out p));
		m_cameraVisionIndex = 0;
		UpdateVisionButtonUIState(m_cameraVisionIndex);
		bool flag2 = BattleHelper._0024Qvb();
		m_danmuUIState.SetActiveSafely(p2: true);
		m_danmuWriteButton.SetActiveSafely(flag2);
		m_danmuButton.SetActiveSafely(flag2);
		if (flag2)
		{
			bool flag3 = BattleHelper._0024rvb();
			m_danmuUIState.SetToUIStateExtra(flag3 ? "Open" : "Close");
		}
		m_strategyButton.SetActiveSafely(BattleHelper._0024qvb());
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
		if (BattleStaticVar.battleType == BattleType.BattleType_MajorBattleField)
		{
			if (SuppliesUIController == null)
			{
				SuppliesUIController = MajorBattleFieldSuppliesGroupUIController.Create(m_topRoot.transform);
				SuppliesUIController.SetActiveSafely(p2: false);
			}
			SuppliesUIController.InitSupply();
		}
	}

	public void UpdateConditionValue(string p1)
	{
		m_conditionText.text = p1;
	}

	public void UpdateBattleTeamInfo()
	{
		if (BattleHelper._0024Wvb())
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
		m_danmuInputGroup.SetActiveSafely(p2: false);
		m_danmuInputField.text = "";
		ShowOrHideFaBaoSkillFunctionUI(p1: true);
	}

	public void ShowActorInfoUI(BattleActorInfo p1, bool p2 = false)
	{
		if (!(m_battleActorUIController == null))
		{
			m_battleActorUIController.UpdateAndShowActorBaseUI(p1);
		}
	}

	public void UpdateBattleSpeed(bool p1, bool p2 = false)
	{
		m_speedGrayComponent.SetGrayState(p2);
		if (p1)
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
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatSpeedLimitTip), num2));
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

	public void SetAnimationSwitchButtonState(CombatAniMode p1)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SkipAnimation, out var _))
		{
			m_animationControlUIState.SetToUIStateExtra("Gray");
			return;
		}
		switch (p1)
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

	public void OnAutoBattleStateChange(ControllerId p1, bool p2, bool p3 = false)
	{
		bool isAutoFight = IsAutoFight;
		OnAutoBattleUIStateChange(p1, p2);
		if (isAutoFight != p2 && !p3)
		{
			ManualActionCtxMakeSetTrusteeship(p1, IsAutoFight);
			if (BattleStaticVar.battleType == BattleType.BattleType_GMTest)
			{
				BattleTeamPlayer battleTeamPlayer = Singleton<BattleManager>.Instance.mainBattle._0024ZVC(ProjectUPlayerContext.GmPlayerCtxKey);
				ManualActionCtxMakeSetTrusteeship(battleTeamPlayer._0024CiA(), IsAutoFight);
			}
			SetCommonButtonState(CurrentLayoutState, CurrentActiveActor);
			if (BattleStaticVar.isHostTeamTrusteeship)
			{
				DialogUITask.IsAutoPlayDialog = true;
			}
		}
	}

	private void ManualActionCtxMakeSetTrusteeship(ControllerId p1, bool p2)
	{
		if (GameStaticVar.playerContext.ManualActionCtxMakeSetTrusteeship(p1, p2, out var _))
		{
			if (p2)
			{
				ExpandOrShrinkFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			}
			Debug.Log(string.Format("[BattleAction] AutoFight{0}, ControllerId: {1}", p2 ? "Begin" : "End", p1));
		}
	}

	public void UpdateSmartFocusButtonInfo(int p1, int p2)
	{
		m_smartFocusButtonText.text = $"{p1}/{p2}";
	}

	public void ShowFacilitieInfo(List<BattleActorChar> p1)
	{
		m_facilityUIController.ShowFacilityInfo(p1);
		if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			if (p1.Count > 0 && BattleUIActiveState)
			{
				NotifySixXuanXuUIShowOrHide(p1: false, p2: true);
			}
			else
			{
				ShowOrHideUIByBattleType(p1.Count == 0);
			}
		}
	}

	public void ShowOrHideBattleUI(bool p1)
	{
		BattleUIActiveState = p1;
		if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			ShowOrHideUIByBattleType(p1);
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

	public void UpdateDanmuUIState(bool p1, bool p2)
	{
		if (p1)
		{
			m_danmuUIState.SetToUIStateExtra(p2 ? "Open" : "Close");
			return;
		}
		m_danmuWriteButton.SetActiveSafely(p2: false);
		m_danmuButton.SetActiveSafely(p2: false);
	}

	public void HideBossSkillWarningTip(int p1, bool p2 = false)
	{
		m_bossSkillWarningUIController.HideBossSkillWarningTip(p1, p2);
	}

	public void StartActorActionRemainTiming(ControllerId p1)
	{
		m_actionRemainTimeUIController.StartActorActionRemainTiming(p1);
	}

	public void FinishActorActionRemainTiming()
	{
		m_actionRemainTimeUIController.FinishActorActionRemainTiming();
	}

	public void TryShowOrHideRemainTime(bool p1)
	{
		m_actionRemainTimeUIController.TryShowOrHideRemainTime(p1, p2: false, p3: false);
	}

	public void UpdateActorActionRemainTime(float p1, float p2, ControllerId p3)
	{
		m_actionRemainTimeUIController.UpdateActorActionRemainTimeText(p1, p2, p3);
	}

	public void ShowOrHideContinueBattleButton(bool p1)
	{
		m_continueBattleGroup.SetActiveSafely(p1 && IsAutoFight);
	}

	public void UpdateContinueBattleState(bool p1)
	{
		m_continueUIState.SetToUIStateExtra(p1 ? "Select" : "Unselect");
		int num = GameStaticVar.playerContext.GamePlayer._0024AJD();
		int num2 = GameStaticVar.playerContext.GamePlayer._0024cJD();
		m_energyValueText.text = $"{num}/{num2}";
		m_energyGroup.SetActiveSafely(p2: true);
	}

	public void ShowOrHideGridBorderButton(bool p1)
	{
		m_gridBorderButton.SetActiveSafely(p1);
		if (p1)
		{
			UpdateGridBorderButtonUIState(p1: false);
		}
	}

	public void UpdateGridBorderButtonUIState(bool p1)
	{
		m_gridBorderUIState.SetToUIStateExtra(p1 ? "Open" : "Close");
	}

	public void UpdateGuildFetterInfo(List<int> p1)
	{
		if (m_guildBattleFetterUIController != null)
		{
			m_guildBattleFetterUIController.UpdateView(p1);
		}
	}

	public void ShowOrHideGuildAttackRemainTime(bool p1)
	{
		m_mineActionTip.SetActiveSafely(p1);
	}

	public void UpdateGuildAttackTimeText(int p1)
	{
		m_timeText.text = p1.ToString();
	}

	public void UpdateWeatherSkill(BattleActorWeatherBuf p1)
	{
		UpdateWeatherSkillInternal(p1);
	}

	public void InitBossDamageNum(int p1, AbysslChallengeLevel p2)
	{
		m_abyssBossDamageUIController.InitAbyssDamageInfo(p1, p2);
	}

	public void DisableBossDamageNum()
	{
		m_abyssBossDamageUIController.SetActiveSafely(p2: false);
	}

	public void ShowOrHideBossDamageNum(bool p1)
	{
		if (IsBossDamageNumSupported())
		{
			if (p1)
			{
				int p2 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
				m_abyssBossDamageUIController.ShowBossTotalDamage(p2);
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
			return !BattleHelper._0024hVb();
		case BattleType.BattleType_BossChallenge:
			return BattleHelper._0024mVb();
		case BattleType.BattleType_SixXuanXu:
			return SixXuanXuUtil.IsChallengeBattle();
		default:
			return false;
		}
	}

	public void UpdateFaBaoSkillFunctionInfo(bool p1)
	{
		if (!(m_faBaoSkillFunctionUIController == null) && !IsImmediatelyReplaying)
		{
			m_faBaoSkillFunctionUIController.ShowAndUpdateInfo(p1);
		}
	}

	public void ShowOrHideFaBaoSkillFunctionUI(bool p1, bool p2 = false, bool p3 = true)
	{
		if (m_faBaoSkillFunctionUIController == null || IsImmediatelyReplaying)
		{
			return;
		}
		if (p1)
		{
			if (BattleStaticVar.hostTeamCamp == BattleStaticVar.activeCamp)
			{
				m_faBaoSkillFunctionUIController.ShowOrCloseUI(p1: true, p2, p3);
			}
		}
		else
		{
			m_faBaoSkillFunctionUIController.ShowOrCloseUI(p1: false, p2, p3);
		}
	}

	public void ExpandOrShrinkFaBaoSkillFunctionUI(bool p1, bool p2 = false, bool p3 = true)
	{
		if (!(m_faBaoSkillFunctionUIController == null) && !IsImmediatelyReplaying)
		{
			m_faBaoSkillFunctionUIController.ExpandOrShrinkUI(p1, p2, p3);
		}
	}

	public void ShowOrHideBeastPreviewUI(bool p1, bool p2)
	{
		if (p1)
		{
			m_beastInfoPreviewUI.ShowAndUpdatePlayerBeastUI(p2);
		}
		else
		{
			m_beastInfoPreviewUI.HideUI(p2);
		}
	}

	public bool IsBeastPreviewUIOpen()
	{
		return m_beastInfoPreviewUI.m_isOpen;
	}

	public void SwitchToPutHandToHandUI(Action<bool> p1 = null)
	{
		SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		Singleton<BattleModeHandler>.Instance.ResetActionActor();
		ShowBattleCardUIMode(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn, p2: true, p1);
	}

	public void InitBossBasicInfo()
	{
		m_hasBigBloodActor = false;
		int num = BattleStaticVar.mainBattle._0024OWA();
		if (num <= 0)
		{
			if (m_battleBossUIController != null)
			{
				m_battleBossUIController.SetActiveSafely(p2: false);
			}
			if (m_battleActorUIController == null)
			{
				m_battleActorUIController = GameObjectUtility.AddControllerToGameObject<BattleActorUIController>(m_actorInfoRoot);
				m_battleActorUIController.SetButtonClickListener("m_actorHeadButton", OnActorHeadButtonClick);
			}
			m_actorInfoRoot.SetActiveSafely(p2: true);
			m_battleActorUIController.UpdateAndShowActorBaseUI(null);
			return;
		}
		m_actorInfoRoot.SetActiveSafely(p2: false);
		m_armyRelationUIState.SetActiveSafely(p2: false);
		if (m_battleBossUIController == null)
		{
			m_battleBossUIController = BattleBossBasicInfoUICtrl.Create(m_topRoot.transform);
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(ControllerId.ControllerId_AI, num, CharInstanceSourceFrom.SourceFrom_None);
		if (actor == null || BattleSceneActorManager.Instance.GetSceneActor(actor.ActorId) == null)
		{
			m_battleBossUIController.SetActiveSafely(p2: false);
			return;
		}
		m_battleBossUIController.SetBossActorInfo(actor);
		m_battleBossUIController.UpdateBossUI();
		m_hasBigBloodActor = true;
		m_battleBossUIController.SetActiveSafely(p2: true);
	}

	private void OnBigBloodActorShown(int p1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (sceneActor != null && sceneActor.BattleActorInfo.CharacterId == BattleStaticVar.mainBattle._0024OWA())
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

	public void SetCommonButtonState(BattleUILayoutEnum p1, BattleActorInfo p2 = null, bool p3 = false)
	{
		m_isShowActorDetailUI = false;
		CurrentLayoutState = p1;
		CurrentActiveActor = p2;
		if (IsImmediatelyReplaying)
		{
			m_commonButtonRoot.SetActiveSafely(p2: false);
			m_menuButton.SetActiveSafely(p2: false);
			m_resetBattleBtn.SetActiveSafely(p2: false);
			m_speedButton.SetActiveSafely(p2: false);
			m_animationControlButton.SetActiveSafely(p2: false);
			m_autoCombatButton.SetActiveSafely(p2: false);
			m_smartFocusButton.SetActiveSafely(p2: false);
			m_turnFinishButton.SetActiveSafely(p2: false);
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(p1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: false);
			m_visionButton.SetActiveSafely(p2: false);
			m_facilityUIController.HideFacilityInfo();
			m_withdrawButton.SetActiveSafely(p2: false);
			m_affixInBattleUIController.SetActiveSafely(p2: false);
			m_xunZiButton.SetActiveSafely(p2: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.None, p2: true);
			ShowOrHideMoraleUI(p1: true);
			return;
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.BattleFocusActor, p2);
		m_chatButton.SetActiveSafely(IsShowChatButton);
		m_dangerRangeButton.SetActiveSafely(IsShowDangerRangeButton);
		HandleLayoutStateInSouShen();
		switch (CurrentLayoutState)
		{
		case BattleUILayoutEnum.None:
			m_commonButtonRoot.SetActiveSafely(p2: false);
			m_menuButton.SetActiveSafely(p2: false);
			m_resetBattleBtn.SetActiveSafely(p2: false);
			m_speedButton.SetActiveSafely(p2: false);
			m_animationControlButton.SetActiveSafely(p2: false);
			m_autoCombatButton.SetActiveSafely(p2: false);
			m_smartFocusButton.SetActiveSafely(p2: false);
			m_turnFinishButton.SetActiveSafely(p2: false);
			m_withdrawButton.SetActiveSafely(p2: false);
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(p1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: false);
			ShowOrHideUIByBattleType(p1: false);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(p1: false);
			m_facilityUIController.HideFacilityInfo();
			m_xunZiButton.SetActiveSafely(p2: false);
			RefreshBeastBtnUI(p1: false);
			RefreshAutoBattleBtnUI();
			ShowBattleCardUIMode(BattleCardUIMask.HideCardTips | BattleCardUIMask.HideCardHistoryTips, p2: true);
			ShowOrHideMoraleUI(p1: false);
			break;
		case BattleUILayoutEnum.BasicCommonButton:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(p2: true);
			m_animationControlButton.SetActiveSafely(p2: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(p1: false, CurrentActiveActor);
			ShowOrHideActorInfoUI(p1: false, null, p3: true);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			UpdateAndShowCurrentActorDetailUI();
			ShowOrHideBossDamageNum(CurrentActiveActor == null);
			ShowOrHideMoraleUI(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			if (CurrentActiveActor != null)
			{
				m_chatButton.SetActiveSafely(p2: false);
				m_dangerRangeButton.SetActiveSafely(p2: false);
				m_visionButton.SetActiveSafely(p2: false);
				m_turnFinishButton.SetActiveSafely(p2: false);
				m_smartFocusButton.SetActiveSafely(p2: false);
				TryShowOrHideRemainTime(BattleHelper._0024Uvb());
				ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
				RefreshBeastBtnUI(p1: false);
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
				m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
				m_visionButton.SetActiveSafely(IsShowFightViewButton);
				TryShowOrHideRemainTime(p1: true);
				RefreshBeastBtnUI(IsShowBeastBtn);
				ShowOrHideFaBaoSkillFunctionUI(CanShowFaBaoUI, p2: false, p3: false);
				ShowBattleCardUIMode(BattleCardUIMask.InvokeBtn | BattleCardUIMask.CardHistoryBtn);
			}
			break;
		case BattleUILayoutEnum.Actor_Skill:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(p2: true);
			m_animationControlButton.SetActiveSafely(p2: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
			m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(!IsAutoFight, CurrentActiveActor, Singleton<BattleModeHandler>.Instance.ParentSkillId, p3);
			ShowOrHideActorInfoUI(p1: true, CurrentActiveActor);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			TryShowOrHideRemainTime(p1: true);
			ShowOrHideFaBaoSkillFunctionUI(CanShowFaBaoUI, p2: false, p3: false);
			RefreshBeastBtnUI(IsShowBeastBtn);
			HandleSwitchActorDetailUIInSouShen();
			ShowOrHideMoraleUI(p1: true);
			break;
		case BattleUILayoutEnum.Actor_CastExtraSkill:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(p2: true);
			m_animationControlButton.SetActiveSafely(p2: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
			m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowExtraSkillButtonInfo(CurrentActiveActor);
			ShowOrHideActorInfoUI(p1: true, CurrentActiveActor);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			TryShowOrHideRemainTime(p1: true);
			ShowOrHideFaBaoSkillFunctionUI(p1: true, p2: false, p3: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn, p2: true);
			ShowOrHideMoraleUI(p1: true);
			break;
		case BattleUILayoutEnum.Actor_OnlyStandby:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(p2: true);
			m_animationControlButton.SetActiveSafely(p2: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
			m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideActorStandbyButton(CurrentActiveActor, !IsAutoFight);
			ShowOrHideActorInfoUI(p1: true, CurrentActiveActor);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			TryShowOrHideRemainTime(p1: true);
			ShowOrHideFaBaoSkillFunctionUI(p1: true, p2: false, p3: false);
			RefreshBeastBtnUI(p1: true);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			ShowOrHideMoraleUI(p1: true);
			break;
		case BattleUILayoutEnum.Actor_CastSkillConfirmBtn:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: false);
			m_resetBattleBtn.SetActiveSafely(p2: false);
			m_speedButton.SetActiveSafely(p2: false);
			m_animationControlButton.SetActiveSafely(p2: false);
			m_autoCombatButton.SetActiveSafely(p2: false);
			m_smartFocusButton.SetActiveSafely(p2: false);
			m_turnFinishButton.SetActiveSafely(p2: false);
			m_withdrawButton.SetActiveSafely(p2: false);
			m_skillFunctionUIController.ShowOrHideConfirmAndCancelButton(p1: true);
			ShowOrHideActorInfoUI(p1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(p1: false, p2: true);
			m_facilityUIController.HideFacilityInfo();
			TryShowOrHideRemainTime(p1: true);
			ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			ShowOrHideMoraleUI(p1: true);
			m_xunZiButton.SetActiveSafely(p2: false);
			break;
		case BattleUILayoutEnum.Actor_SelectSkillTargetBtn:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: false);
			m_resetBattleBtn.SetActiveSafely(p2: false);
			m_speedButton.SetActiveSafely(p2: false);
			m_animationControlButton.SetActiveSafely(p2: false);
			m_autoCombatButton.SetActiveSafely(p2: false);
			m_smartFocusButton.SetActiveSafely(p2: false);
			m_turnFinishButton.SetActiveSafely(p2: false);
			m_withdrawButton.SetActiveSafely(p2: false);
			m_skillFunctionUIController.ShowOrHideSelectTargetCancelButton(p1: true);
			ShowOrHideActorInfoUI(p1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			m_visionButton.SetActiveSafely(IsShowFightViewButton);
			ShowOrHideArmyRelationUI(p1: false, p2: true);
			m_facilityUIController.HideFacilityInfo();
			TryShowOrHideRemainTime(p1: true);
			ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			ShowOrHideMoraleUI(p1: true);
			m_xunZiButton.SetActiveSafely(p2: false);
			break;
		case BattleUILayoutEnum.CastSkill:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: false);
			m_resetBattleBtn.SetActiveSafely(p2: false);
			m_speedButton.SetActiveSafely(p2: false);
			m_animationControlButton.SetActiveSafely(p2: false);
			m_autoCombatButton.SetActiveSafely(IsAutoFight && IsShowAutoButtonButton);
			m_smartFocusButton.SetActiveSafely(p2: false);
			m_turnFinishButton.SetActiveSafely(p2: false);
			m_withdrawButton.SetActiveSafely(p2: false);
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(p1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			m_visionButton.SetActiveSafely(p2: false);
			ShowOrHideArmyRelationUI(p1: false, p2: true);
			m_facilityUIController.HideFacilityInfo();
			ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.None);
			ShowOrHideMoraleUI(p1: false);
			m_xunZiButton.SetActiveSafely(p2: false);
			break;
		case BattleUILayoutEnum.Withdrew:
			m_commonButtonRoot.SetActiveSafely(p2: false);
			m_facilityUIController.HideFacilityInfo();
			ShowOrHideArmyRelationUI(p1: false, p2: true);
			m_skillFunctionUIController.HideAllButton();
			m_withdrawButton.SetActiveSafely(p2: false);
			m_xunZiButton.SetActiveSafely(p2: false);
			ShowOrHideActorInfoUI(p1: false);
			HideActorDetailInfo();
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.HideCardTips | BattleCardUIMask.HideCardHistoryTips);
			ShowOrHideMoraleUI(p1: true);
			break;
		case BattleUILayoutEnum.BattleReplay:
			ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			RefreshBeastBtnUI(p1: false);
			ShowBattleCardUIMode(BattleCardUIMask.None);
			break;
		case BattleUILayoutEnum.SouShenHandCard:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(p2: true);
			m_animationControlButton.SetActiveSafely(p2: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(p1: false, CurrentActiveActor);
			ShowOrHideActorInfoUI(p1: false);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			ShowOrHideBossDamageNum(p1: true);
			ShowOrHideUIByBattleType(p1: true);
			UpdateAndShowCurrentActorDetailUI();
			if (CurrentActiveActor != null)
			{
				m_chatButton.SetActiveSafely(p2: false);
				m_dangerRangeButton.SetActiveSafely(p2: false);
				m_visionButton.SetActiveSafely(p2: false);
				m_turnFinishButton.SetActiveSafely(p2: false);
				m_smartFocusButton.SetActiveSafely(p2: false);
				TryShowOrHideRemainTime(BattleHelper._0024Uvb());
				ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
				RefreshBeastBtnUI(p1: false);
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
				m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
				m_visionButton.SetActiveSafely(IsShowFightViewButton);
				TryShowOrHideRemainTime(p1: true);
				RefreshBeastBtnUI(IsShowBeastBtn);
				ShowBattleCardUIMode(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn);
			}
			break;
		case BattleUILayoutEnum.SouShenBasicBasicCommon:
			m_commonButtonRoot.SetActiveSafely(p2: true);
			m_menuButton.SetActiveSafely(p2: true);
			m_resetBattleBtn.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview);
			m_speedButton.SetActiveSafely(p2: true);
			m_animationControlButton.SetActiveSafely(p2: true);
			m_autoCombatButton.SetActiveSafely(IsShowAutoButtonButton);
			m_withdrawButton.SetActiveSafely(IsShowWithdrawButton);
			m_xunZiButton.SetActiveSafely(IsShowXunZiButton);
			m_skillFunctionUIController.ShowOrHideSkillButtonInfo(p1: false, CurrentActiveActor);
			ShowOrHideActorInfoUI(p1: false);
			ShowOrHideArmyRelationUI(CurrentActiveActor == null);
			UpdateAndShowCurrentActorDetailUI();
			if (CurrentActiveActor != null)
			{
				m_chatButton.SetActiveSafely(p2: false);
				m_dangerRangeButton.SetActiveSafely(p2: false);
				m_visionButton.SetActiveSafely(p2: false);
				m_turnFinishButton.SetActiveSafely(p2: false);
				m_smartFocusButton.SetActiveSafely(p2: false);
				TryShowOrHideRemainTime(BattleHelper._0024Uvb());
				ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
				RefreshBeastBtnUI(p1: false);
				ShowBattleCardUIMode(BattleCardUIMask.CardHistoryBtn);
			}
			else
			{
				m_smartFocusButton.SetActiveSafely(IsShowSmartFocusButton);
				m_turnFinishButton.SetActiveSafely(IsShowTurnFinishButton);
				m_visionButton.SetActiveSafely(IsShowFightViewButton);
				TryShowOrHideRemainTime(p1: true);
				RefreshBeastBtnUI(IsShowBeastBtn);
				ShowBattleCardUIMode(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn);
			}
			break;
		}
		if (BuddhaAffixInBattleUIController.IsNeedShowUI())
		{
			m_affixInBattleUIController.ShowOrHideUIByBattleUILayoutEnum(p1);
		}
		RefreshActivityUIByLayoutState(p1);
	}

	public void RefreshCommonButtonState()
	{
		SetCommonButtonState(CurrentLayoutState, CurrentActiveActor, p3: true);
	}

	private void RefreshActivityUIByLayoutState(BattleUILayoutEnum p1)
	{
		bool p2 = p1 == BattleUILayoutEnum.BasicCommonButton || p1 == BattleUILayoutEnum.Actor_Skill;
		if (BattleHelper._0024fVb())
		{
			ShowOrHideFaBaoChallengeBattleTipUI(p2);
		}
	}

	private void ShowOrHideFaBaoChallengeBattleTipUI(bool p1)
	{
		if (!m_faBaoChallengeTipUI)
		{
			m_faBaoChallengeTipUI = GameObjectUtility.AddControllerToGameObject<FaBaoChallengeTipUIController>(m_fabaoChallengeTipGroup);
			m_faBaoChallengeTipUI.Init();
		}
		m_faBaoChallengeTipUI.SetActiveSafely(p1);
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
		Debug.Log($"RefreshAutoBattleBtnUI AutoBattleType:{BattleStaticVar.mainBattle._0024ied().AutoBattleType}");
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = BattleStaticVar.mainBattle._0024ied();
		bool flag = false;
		flag = BattleCardGameHelper.IsCardGame();
		if (configDataBattleSceneInfo.IsHideAutoBattle | flag)
		{
			m_autoCombatButton.SetActiveSafely(p2: false);
		}
		else if (BattleStaticVar.mainBattle._0024ied().AutoBattleType == BattleAutoPlayType.BattleAutoPlayType_Disable)
		{
			m_autoCombatButton.SetActiveSafely(p2: true);
			m_autoBattleButtonUIState.SetToUIStateExtra("Gray", p2: true);
		}
		else
		{
			m_autoBattleButtonUIState.SetToUIStateExtra(IsAutoFight ? "Open" : "Close", p2: true);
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
				m_beastButton.SetActiveSafely(p2: false);
				return;
			}
			m_beastButton.SetActiveSafely(p2: false);
			GameObject p = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastInfoDescUIPrefab.prefab"), m_componentRoot);
			m_beastInfoPreviewUI = GameObjectUtility.AddControllerToGameObject<InBattlePlayerSBVBeastInfoPreviewUI>(p);
			m_beastInfoPreviewUI.SetActiveSafely(p2: false);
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

	public void RefreshBeastBtnUI(bool p1)
	{
		if (!Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou())
		{
			return;
		}
		if (!p1)
		{
			m_beastButton.SetActiveSafely(p2: false);
			return;
		}
		int huanShouId = Singleton<BattleManager>.Instance.mainBattle._0024dzC(BattleStaticVar.hostTeamControllerId).HuanShouId;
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
		m_beastButton.SetActiveSafely(p2: true);
		int num = Singleton<BattleManager>.Instance.mainBattle._0024Mad(BattleStaticVar.hostTeamControllerId);
		if (num == 0)
		{
			m_beastButtonUIState.SetToUIStateExtra("Normal", p2: true);
			return;
		}
		m_beastButtonUIState.SetToUIStateExtra("Count", p2: true);
		m_beastBtnCdText.text = num.ToString();
	}

	private void InitBattleUIByBattleMode()
	{
		m_turnFinishButtonUIState.SetToUIStateExtra("Normal", p2: true);
		if (BattleCardGameHelper.IsCardGame())
		{
			if (BattleStaticVar.isSpectator || Singleton<BattleManager>.Instance.isReportReplay)
			{
				m_buttonPositionStateCtrl.SetToUIStateExtra("Position3");
			}
			else if (BattleHelper._0024Uvb())
			{
				m_buttonPositionStateCtrl.SetToUIStateExtra("Position2");
			}
			else
			{
				m_buttonPositionStateCtrl.SetToUIStateExtra("Postition1");
				m_visionBtnPosUIState.SetToUIStateExtra("Position2", p2: true);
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
		m_battleCardGameHandUIController.ShowMainUI(p1: false, p2: true);
		m_battleCardGameHandUIController.SetActiveSafely(p2: false);
		m_cardHandInvokeBtnUI = BattleCardHandInvokeBtnUI.Create(m_bottomRoot);
		m_cardHandInvokeBtnUI.SetActiveSafely(p2: false);
		dragHandItemRootUI = BattleSouShenHandItemRootUI.Create(m_dragingRoot.transform);
		dragHandItemRootUI.SetActiveSafely(p2: false);
		m_cardHistoryUIController = BattleCardHistoryUIController.Create(m_componentRoot);
		m_battleCardCharInfoUI = BattleCardCharInfoUI.Create(m_componentRoot);
		m_battleCardCharInfoUI.SetActiveSafely(p2: false);
		m_battleCardCharInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardCharInfoUI);
			}
		};
		m_battleCardYokaiInfoUI = BattleCardYokaiInfoUI.Create(m_componentRoot);
		m_battleCardYokaiInfoUI.SetActiveSafely(p2: false);
		m_battleCardYokaiInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardYokaiInfoUI);
			}
		};
		m_battleCardSpellInfoUI = BattleCardSpellInfoUI.Create(m_componentRoot);
		m_battleCardSpellInfoUI.SetActiveSafely(p2: false);
		m_battleCardSpellInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardSpellInfoUI);
			}
		};
		m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleCardCharInfoUI.m_bGImage.gameObject);
		m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleCardYokaiInfoUI.m_bGImage.gameObject);
		m_cardHistoryUIController.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_battleCardSpellInfoUI.m_bGImage.gameObject);
		m_cardHistoryUIController.SetActiveSafely(p2: false);
		m_skillDescUIController = SkillDescUIController.Create(m_componentRoot);
		m_skillDescUIController.SetActiveSafely(p2: false);
		mDragDragRefinerSkillUI = UnityEngine.Object.Instantiate(m_battleCardGameHandUIController.mDragRefinerSKillItemUI.gameObject, m_dragingRoot.transform).GetComponent<BattleSouShenDragRefinerSKillItemUI>();
		mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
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
				m_buffGroupRoot.SetActiveSafely(p2: false);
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
					m_buffGroupRoot.SetActiveSafely(p2: true);
				}
			});
		}
		m_currentBattleCardUIMask = BattleCardUIMask.None;
	}

	private int GetSouShenCardCustomBufId()
	{
		FormationPlayerInfo formationPlayerInfo = BattleStaticVar.mainBattle._0024vyC(ControllerId.ControllerId_AttackPlayer0);
		FormationPlayerInfo formationPlayerInfo2 = BattleStaticVar.mainBattle._0024vyC(ControllerId.ControllerId_DefendPlayer0);
		if (formationPlayerInfo != null)
		{
			using IEnumerator<int> enumerator = BattleStaticVar.mainBattle._0024aFd(formationPlayerInfo.UserId, BufSrcType.SouShenCardCustomBuf).GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		if (formationPlayerInfo2 != null)
		{
			using IEnumerator<int> enumerator = BattleStaticVar.mainBattle._0024aFd(formationPlayerInfo2.UserId, BufSrcType.SouShenCardCustomBuf).GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return 0;
	}

	private void InitClasicSRPGUI()
	{
		m_visionBtnPosUIState.SetToUIStateExtra("Position1", p2: true);
	}

	public void HandleUIStateInSouShenCardBattle(BattleUILayoutEnum p1)
	{
		switch (p1)
		{
		case BattleUILayoutEnum.None:
			ShowBattleCardUIMode(BattleCardUIMask.None, p2: true);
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

	public void ShowBattleCardUIMode(BattleCardUIMask p1, bool p2 = false, Action<bool> p3 = null)
	{
		if (!BattleCardGameHelper.IsCardGame() || IsImmediatelyReplaying)
		{
			return;
		}
		if (p1.IsMaskEnable(BattleCardUIMask.InvokeBtn) != m_currentBattleCardUIMask.IsMaskEnable(BattleCardUIMask.InvokeBtn))
		{
			if (p1.IsMaskEnable(BattleCardUIMask.InvokeBtn))
			{
				m_cardHandInvokeBtnUI.UpdateUI();
				m_cardHandInvokeBtnUI.ShowOrHide(p1: true, p2);
			}
			else
			{
				m_cardHandInvokeBtnUI.ShowOrHide(p1: false, p2);
			}
		}
		if (p1.IsMaskEnable(BattleCardUIMask.HandUI) != m_currentBattleCardUIMask.IsMaskEnable(BattleCardUIMask.HandUI))
		{
			if (p1.IsMaskEnable(BattleCardUIMask.HandUI))
			{
				m_battleCardGameHandUIController.ShowMainUI(p1: true, p2, p3);
				m_battleCardGameHandUIController.RefreshUI();
			}
			else
			{
				dragHandItemRootUI.SetActiveSafely(p2: false);
				mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
				m_battleCardGameHandUIController.ShowMainUI(p1: false, p2, p3);
			}
		}
		else
		{
			if (p1.IsMaskEnable(BattleCardUIMask.HandUI))
			{
				m_battleCardGameHandUIController.RefreshUI();
			}
			p3?.Invoke(obj: true);
		}
		if (p1.IsMaskEnable(BattleCardUIMask.CardHistoryBtn) != m_currentBattleCardUIMask.IsMaskEnable(BattleCardUIMask.CardHistoryBtn))
		{
			if (p1.IsMaskEnable(BattleCardUIMask.CardHistoryBtn))
			{
				m_cardHistoryBtn.SetActiveSafely(p2: true);
				m_battleBuffButton.SetActiveSafely(m_souShenCardCustomBufId != 0);
			}
			else
			{
				m_cardHistoryBtn.SetActiveSafely(p2: false);
				m_battleBuffButton.SetActiveSafely(p2: false);
			}
		}
		if (p1.IsMaskEnable(BattleCardUIMask.HideCardTips))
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
		if (p1.IsMaskEnable(BattleCardUIMask.HideCardHistoryTips))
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
		m_currentBattleCardUIMask = p1;
	}

	public void RefreshFinishBtnUIInSouShen()
	{
		if (BattleCardGameHelper.IsCardGame() && IsShowTurnFinishButton)
		{
			string stateName = m_turnFinishButtonUIState.GetCurrentUIState().StateName;
			m_turnFinishButtonUIState.SetToUIStateExtra((!BattleCardGameHelper.HasCanDoActionsInSouShen()) ? "Highlight" : "Normal", p2: true, p3: false);
			if (!BattleCardGameHelper.HasCanDoActionsInSouShen() && stateName != "Highlight")
			{
				AudioPlayUtility.PlayUISound("UI_SSBX_KaPai_TiShi");
			}
		}
	}

	private void ShowOrHideCardHandUI(bool p1, bool p2)
	{
		if (!(m_cardHandInvokeBtnUI == null))
		{
			m_cardHandInvokeBtnUI.ShowOrHide(p1, p2);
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
		if (BattleHelper._0024DVb())
		{
			m_xiyouRelicBagBtn.SetActiveSafely(p2: true);
			m_xiyouRelicBagUI = BattleXiYouRelicBagUIController.Create(m_componentRoot);
			m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_xiyouRelicBagBtn.gameObject);
		}
	}

	private void ShowOrHideMoraleUI(bool p1)
	{
		if (!(m_moraleProcessUI == null))
		{
			m_moraleProcessUI.ShowOrHide(p1);
		}
	}

	public void UpdateMoraleInfo(int p1, int p2)
	{
		if (!(m_moraleProcessUI == null))
		{
			int p3 = Singleton<BattleManager>.Instance.mainBattle._0024CFd();
			int p4 = Singleton<BattleManager>.Instance.mainBattle._0024dFd();
			m_moraleProcessUI.RefreshInfo(p1, p3, p4);
		}
	}

	private void ResetMoraleUI()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		ConfigDataBattleSceneMoraleInfo moraleInitConfig = ConfigDataLoader.Instance.GetMoraleInitConfig(mainBattle._0024CEd());
		if (!mainBattle._0024fFd() || moraleInitConfig == null)
		{
			if (m_moraleProcessUI != null)
			{
				m_moraleProcessUI.ChangeInfo(0);
				m_moraleProcessUI.SetActiveSafely(p2: false);
			}
		}
		else if (m_moraleProcessUI == null)
		{
			InitMoraleUI(moraleInitConfig.ID);
		}
		else
		{
			m_moraleProcessUI.SetActiveSafely(p2: true);
			m_moraleProcessUI.ChangeInfo(moraleInitConfig.ID);
			m_moraleProcessUI.RefreshInfo(mainBattle._0024cFd(), mainBattle._0024CFd(), mainBattle._0024dFd());
		}
	}

	public void ChangeMoraleBar(int p1)
	{
		if (p1 == 0)
		{
			if (m_moraleProcessUI != null)
			{
				m_moraleProcessUI.ChangeInfo(p1);
				m_moraleProcessUI.SetActiveSafely(p2: false);
			}
			return;
		}
		if (m_moraleProcessUI == null)
		{
			InitMoraleUI(p1);
		}
		if (!(m_moraleProcessUI == null))
		{
			m_moraleProcessUI.ChangeInfo(p1);
		}
	}

	private void InitMoraleUI(int p1 = 0)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		bool flag = mainBattle._0024fFd();
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = null;
		configDataBattleSceneMoraleInfo = ((p1 != 0) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(p1) : ConfigDataLoader.Instance.GetMoraleInitConfig(mainBattle._0024CEd()));
		if (flag && configDataBattleSceneMoraleInfo != null)
		{
			m_moraleProcessUI = BattleMoraleProcessUICtrl.Create(m_topRoot.transform);
			if (!(m_moraleProcessUI == null))
			{
				m_moraleProcessUI.InitInfo(configDataBattleSceneMoraleInfo);
				int p2 = mainBattle._0024cFd();
				int p3 = mainBattle._0024CFd();
				int p4 = mainBattle._0024dFd();
				m_moraleProcessUI.RefreshInfo(p2, p3, p4);
				m_moraleProcessUI.SetActiveSafely(p2: false);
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

	private void EventOnWeatherSkillChange(BattleActorWeatherBuf p1)
	{
		UpdateWeatherSkillInternal(p1);
	}

	private void UpdateWeatherSkillInternal(BattleActorWeatherBuf p1)
	{
		if (IsImmediatelyReplaying)
		{
			return;
		}
		if (p1 != null)
		{
			m_defaultBG.SetActiveSafely(p2: false);
			if (m_currentWeatherSkillId != p1.WeatherBufLevelInfoId)
			{
				ConfigDataWeatherBufLevelInfo configDataWeatherBufLevelInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufLevelInfo(p1.WeatherBufLevelInfoId);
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
			if (!TeamUtility.IsFriendTeamType(p1._0024BGC()))
			{
				m_weatherSkillEnemySign.SetActiveSafely(p2: true);
				m_weatherSkillIconUIState.SetToUIStateExtra("Enemy");
			}
			else
			{
				m_weatherSkillEnemySign.SetActiveSafely(p2: false);
				m_weatherSkillIconUIState.SetToUIStateExtra("Player");
			}
			m_weatherSkillIconGroup.SetActiveSafely(p2: true);
			m_weatherSkillLifeTime.text = p1.ElapseTurn.ToString();
			m_currentWeatherSkillId = p1.WeatherBufLevelInfoId;
		}
		else
		{
			m_defaultBG.SetActiveSafely(p2: true);
			m_defaultBGUIState.SetToUIStateExtra("Show");
			m_weatherSkillIconGroup.SetActiveSafely(p2: false);
			TryDestroyWeatherSkillEffect();
			m_currentWeatherSkillId = -1;
		}
	}

	private void OnAutoBattleUIStateChange(ControllerId p1, bool p2)
	{
		if (p1 == BattleStaticVar.hostTeamControllerId)
		{
			Debug.Log("OnAutoBattleUIStateChange {0}", p2);
			IsAutoFight = p2;
			if ((BattleStaticVar.mainBattle._0024ied().AutoBattleType == BattleAutoPlayType.BattleAutoPlayType_Disable) & p2)
			{
				Debug.LogError($"开启自动战斗错误 battleSceneId:{BattleStaticVar.mainBattle._0024CEd()}");
			}
			RefreshAutoBattleBtnUI();
		}
		UpdateBattleSkipButtonState();
	}

	private void OnEditEnd(string p1)
	{
		m_danmuInputField.text = CommonUtility.FilterEmoji(p1);
	}

	private void EventOnBattleConditionShow(Action p1)
	{
		Action p2 = () =>
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_Mountain)
			{
				IEnumerable<int> source = GameStaticVar.gamePlayer._0024LZD();
				int p3 = (source.Any() ? source.First() : 0);
				if (m_battleSceneBuffUIController == null)
				{
					GameObject assetInContainer = GetAssetInContainer<GameObject>("BattleSceneBuffPrefab");
					m_battleSceneBuffUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneBuffUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer, m_bottomRoot));
				}
				if (m_battleSceneBuffUIController != null)
				{
					m_battleSceneBuffUIController.ShowBattleCondition(p3, p1);
				}
				else if (p1 != null)
				{
					p1();
				}
			}
			else if ((BattleHelper._0024vvb() || BattleHelper._0024Uvb()) && !Singleton<BattleManager>.Instance.isReportReplay)
			{
				if (m_battlePourUIController == null)
				{
					GameObject assetInContainer2 = GetAssetInContainer<GameObject>("BattlePourUIPrefab");
					m_battlePourUIController = GameObjectUtility.AddControllerToGameObject<BattlePourUIController>(GameObjectInstanteUtil.Instantiate(assetInContainer2, m_componentRoot));
				}
				if (m_battlePourUIController != null)
				{
					m_battlePourUIController.ShowBattleCondition(p1);
				}
				else if (p1 != null)
				{
					p1();
				}
			}
			else if (p1 != null)
			{
				p1();
			}
		};
		m_battleConditionUIController.ShowBattleCondition(p2);
	}

	private void EventOnCampActionStarting(BattleCamp p1, bool p2, bool p3, Action p4)
	{
		if (SuppliesUIController != null)
		{
			SuppliesUIController.RefreshTurnCost();
		}
		UpdateBattleRoundInfo();
		UpdateCurBgm();
	}

	private void EventOnBattleBgmChanged(string p1)
	{
		if (!p1.Contains(','))
		{
			m_overrideAttackBgm = p1;
			m_overrideDefendBgm = p1;
		}
		else
		{
			string[] array = p1.Split(',');
			if (array.Length == 2)
			{
				m_overrideAttackBgm = array[0].Trim();
				m_overrideDefendBgm = array[1].Trim();
			}
			else
			{
				Debug.LogError("播放Bgm错误 " + p1);
			}
		}
		UpdateCurBgm();
	}

	private void EventOnBattleBgmResetted()
	{
		m_overrideAttackBgm = string.Empty;
		m_overrideDefendBgm = string.Empty;
	}

	private void EventOnMoveSectionBegin(int p1)
	{
		m_skillFunctionUIController.EnableOrDisableSkillButtons(p1: false);
	}

	private void EventOnMoveSectionEnd(int p1)
	{
		m_skillFunctionUIController.EnableOrDisableSkillButtons(p1: true);
	}

	private void EventOnSettingChange()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_OldRegionTeam)
		{
			UpdateBattleSpeed(p1: false);
			SetAnimationSwitchButtonState((CombatAniMode)BattleStaticVar.CombatAniMode);
		}
	}

	private void EventOnUnityTimelineBegin()
	{
		if (Singleton<BattleSceneManager>.Instance.CurrentMapType == MapType.E_MAIN && !BattleStaticVar.isPerformanceBattle && BattleStaticVar.isInMainBattleState)
		{
			ShowOrHideBattleUI(p1: false);
		}
	}

	private void EventOnUnityTimelineEnd()
	{
		if (Singleton<BattleSceneManager>.Instance.CurrentMapType == MapType.E_MAIN && !BattleStaticVar.isPerformanceBattle && BattleStaticVar.isInMainBattleState)
		{
			ShowOrHideBattleUI(p1: true);
		}
	}

	private void UpdateCurBgm()
	{
		if (BattleLocalManager.Instance.needSkipPerform)
		{
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		if (configDataBattleSceneInfo != null)
		{
			string p;
			if (TeamUtility.IsTeamCamp(TeamUtility.GetHostTeamType(), BattleStaticVar.activeCamp))
			{
				p = (string.IsNullOrEmpty(m_overrideAttackBgm) ? configDataBattleSceneInfo.AttackTeamBGM : m_overrideAttackBgm);
			}
			else
			{
				p = (string.IsNullOrEmpty(m_overrideDefendBgm) ? configDataBattleSceneInfo.DefendTeamBGM : m_overrideDefendBgm);
			}
			AudioPlayUtility.PlayBackGroundMusic(p);
		}
	}

	private void ShowOrHideArmyRelationUI(bool p1, bool p2 = false, bool p3 = false)
	{
		if (BattleStaticVar.mainBattle._0024OWA() > 0)
		{
			m_armyRelationUIState.SetActiveSafely(p2: false);
		}
		else
		{
			m_armyRelationUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3);
		}
	}

	private void UpdateBattleRoundInfo()
	{
		int num = Singleton<BattleManager>.Instance.mainBattle._0024jad() + 1;
		int num2 = Singleton<BattleManager>.Instance.mainBattle._0024Xfd();
		UpdateBattleSkipButtonState();
		m_roundNumText.text = $"{num}/{num2}";
		m_roundNumRoot.SetActiveSafely(p2: true);
	}

	private void UpdateBattleSkipButtonState()
	{
		bool flag = Singleton<BattleManager>.Instance.mainBattle._0024jad() + 1 >= ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaSkipBattleTurnNum);
		bool flag2 = Singleton<BattleManager>.Instance.mainBattle._0024kDd();
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = BattleHelper._0024pvb(BattleStaticVar.battleType, BattleStaticVar.battleSceneId);
		bool flag3 = configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous;
		IEnumerable<int> source = BattleStaticVar.mainBattle._0024byA();
		IEnumerable<int> source2 = BattleStaticVar.mainBattle._0024ByA();
		bool flag4 = source.Count() == source2.Count();
		if (flag && (flag2 || ((flag3 && IsAutoFight) & flag4)))
		{
			m_skipBattleButton.SetActiveSafely(p2: true);
		}
		else
		{
			m_skipBattleButton.SetActiveSafely(p2: false);
		}
	}

	private void ShowOrHideActorInfo(bool p1)
	{
		if (p1)
		{
			m_skillFunctionUIController.HideAllButton();
			ShowOrHideActorInfoUI(p1: false, null, p3: true);
			RefreshBeastBtnUI(p1: false);
			UpdateAndShowCurrentActorDetailUI(p1: false);
			ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			ShowOrHideCardHandUI(p1: false, p2: false);
			ShowOrHideBossDamageNum(CurrentActiveActor == null);
			ShowOrHideUIByBattleType(p1: false);
			m_chatButton.SetActiveSafely(p2: false);
			m_dangerRangeButton.SetActiveSafely(p2: false);
			m_visionButton.SetActiveSafely(p2: false);
			m_turnFinishButton.SetActiveSafely(p2: false);
			m_smartFocusButton.SetActiveSafely(p2: false);
			TryShowOrHideRemainTime(p1: false);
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

	private void UpdateAndShowCurrentActorDetailUI(bool p1 = true)
	{
		if (CurrentActorIsHuansHou)
		{
			if (p1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
				HideSBSectTrapDetailUI();
			}
			UpdateAndShowHuanShouDetailUI(CurrentActiveActor);
		}
		else if (CurrentActorIsSBSectOrgan)
		{
			if (p1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
				HideHuanShouDetailUI();
			}
			UpdateAndShowSBSectTrapDetailUI(CurrentActiveActor);
		}
		else if (CurrentActorIsMRI)
		{
			if (p1)
			{
				m_battleActorDetailUICtrl.HideActorDetailUI();
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
			}
			UpdateAndShowMRIDetailUI(CurrentActiveActor);
		}
		else if (IsDivineWeaponSkillAccessible || IsSouShenMonsterWithEffect)
		{
			if (p1)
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
			if (p1)
			{
				m_battleActorDetailDivineUICtrl.HideActorDetailUI();
				HideHuanShouDetailUI();
				HideSBSectTrapDetailUI();
				HideMRIDetailUI();
			}
			m_battleActorDetailUICtrl.UpdateAndShowActorDetailUI(CurrentActiveActor);
		}
	}

	private void UpdateAndShowHuanShouDetailUI(BattleActorInfo p1)
	{
		if (m_battleActorHuanShouDetailUICtrl == null)
		{
			m_battleActorHuanShouDetailUICtrl = BattleActorHuanShouDetailUIController.CreateUIController(m_bottomRoot);
		}
		m_battleActorHuanShouDetailUICtrl.UpdateAndShowActorDetailUI(p1);
	}

	private void HideHuanShouDetailUI()
	{
		if (m_battleActorHuanShouDetailUICtrl != null)
		{
			m_battleActorHuanShouDetailUICtrl.HideActorDetailUI();
		}
	}

	private void UpdateAndShowSBSectTrapDetailUI(BattleActorInfo p1)
	{
		if (m_battleActorSbSectTrapDetailUIController == null)
		{
			m_battleActorSbSectTrapDetailUIController = BattleActorSBSectTrapDetailUIController.CreateUIController(m_bottomRoot);
		}
		m_battleActorSbSectTrapDetailUIController.UpdateAndShowActorDetailUI(p1);
	}

	private void HideSBSectTrapDetailUI()
	{
		if (m_battleActorSbSectTrapDetailUIController != null)
		{
			m_battleActorSbSectTrapDetailUIController.HideActorDetailUI();
		}
	}

	private void UpdateAndShowMRIDetailUI(BattleActorInfo p1)
	{
		if (m_battleActorMRIDetailUICtrl == null)
		{
			m_battleActorMRIDetailUICtrl = BattleActorMRIDetailUICtrl.CreateUIController(m_bottomRoot);
		}
		m_battleActorMRIDetailUICtrl.UpdateAndShowActorDetailUI(p1);
	}

	private void HideMRIDetailUI()
	{
		if (m_battleActorMRIDetailUICtrl != null)
		{
			m_battleActorMRIDetailUICtrl.HideActorDetailUI();
		}
	}

	private void EventOnBossSkillWarning(long p1, bool p2, string p3)
	{
		if (p2)
		{
			m_bossSkillWarningUIController.ShowBossSkillWarningTip(p1, p3);
		}
		else
		{
			m_bossSkillWarningUIController.HideBossSkillWarningTip(p1);
		}
	}

	private void UpdateVisionButtonUIState(int p1)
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
		if (BattleHelper._0024fVb())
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
			m_affixInBattleUIController.ShowUI(p1: false, p2: true);
			return;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SealUIPrefab.prefab");
		if (!(gameObject == null))
		{
			GameObject p = UnityEngine.Object.Instantiate(gameObject, transform);
			m_affixInBattleUIController = GameObjectUtility.AddControllerToGameObject<BuddhaAffixInBattleUIController>(p);
			m_affixInBattleUIController.InitByCurrentBattle();
			m_affixInBattleUIController.ShowUI(p1: false, p2: true);
			m_affixInBattleUIController.m_sealButton.OnClick.AddListener(() =>
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2Default();
			});
		}
	}

	private void OnDanmuWriteButtonClick(UIControllerBase p1)
	{
		m_danmuInputGroup.SetActiveSafely(p2: true);
		m_danmuInputField.text = "";
		m_danmuInputField.ActivateInputField();
		ShowOrHideFaBaoSkillFunctionUI(p1: false);
	}

	private void OnDanmuInputFieldCloseButtonClick(UIControllerBase p1)
	{
		m_danmuInputGroup.SetActiveSafely(p2: false);
		m_danmuInputField.text = "";
		ShowOrHideFaBaoSkillFunctionUI(p1: true);
	}

	private void OnVisionButtonClick(UIControllerBase p1)
	{
		if (MonoSingleton<BattleSceneCameraManager>.Instance.IsBlending())
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_FightView, out var _))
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
		RepeatedField<int> cameraVisions = Singleton<BattleManager>.Instance.mainBattle._0024ied().CameraVisions;
		if (m_cameraVisionIndex >= cameraVisions.Count)
		{
			m_cameraVisionIndex = 0;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.SwitchSceneMapCamera(cameraVisions.get_Item(m_cameraVisionIndex));
	}

	private void OnActorHeadButtonClick(UIControllerBase p1)
	{
		m_isShowActorDetailUI = true;
		HideCurrentActorDetailInfo();
		ShowOrHideActorInfo(p1: true);
	}

	private void OnClickGMButton(UIControllerBase p1)
	{
	}

	private void OnWeatherSkillButtonClick(UIControllerBase p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		list.Add(Singleton<BattleManager>.Instance.mainBattle._0024Xed());
		m_facilityUIController.ShowFacilityInfo(list);
	}

	private void InitView4Relic()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_RelicBattle)
		{
			GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LingQiZhanZhanZhongPanel.prefab"), m_relicMissionDummy);
			m_relicMissionUI = GameObjectUtility.AddControllerToGameObject<BattleRelicBattleMissionUICtrl>(p);
			m_relicMissionUI.SetActiveSafely(p2: false);
			UpdateRelicMissionInfo();
		}
	}

	public void UpdateRelicMissionInfo()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RelicBattle)
		{
			return;
		}
		int num = GameStaticVar.gamePlayer._0024iAD();
		if (num != 0)
		{
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num);
			if (configDataRelicBattleLevelInfo != null)
			{
				IEnumerable<int> source = Singleton<BattleManager>.Instance.mainBattle._0024AyA();
				m_relicMissionText.SetTextSafely($"{source.Count()}/{configDataRelicBattleLevelInfo.BattleAchievement.Count}");
			}
		}
	}

	public void ShowOrHideRelicUI(bool p1)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RelicBattle || !(Singleton<BattleManager>.Instance.mainBattle is Battle4Relic battle4Relic))
		{
			return;
		}
		m_relicScoreGroup.SetActiveSafely(p1);
		m_relicMissionBtn.SetActiveSafely(p1);
		if (battle4Relic._0024dGd(out var p2, out var p3))
		{
			m_relicScoreTxt1.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(p2));
			m_relicScoreTxt0.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(p3));
			if (p1)
			{
				UpdateRelicMissionInfo();
			}
		}
	}

	public void ShowRelicMissionUI(int p1, Action p2, bool p3)
	{
		if (!(m_relicMissionUI == null))
		{
			m_relicMissionUI.ShowOrHideUI(p3, p1, p2);
			if (p3)
			{
				UpdateRelicMissionInfo();
			}
		}
	}

	public void ShowOrHideUIByBattleType(bool p1)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_RelicBattle:
			ShowOrHideRelicUI(p1);
			break;
		case BattleType.BattleType_CTriditionalStyle:
			ShowOrHideCtriditionStyleUI(p1);
			break;
		case BattleType.BattleType_GDTribulation:
			m_lingHangSkillUICtrl?.SetActiveSafely(p1);
			break;
		case BattleType.BattleType_SixXuanXu:
			p1 &= BattleUIActiveState;
			NotifySixXuanXuUIShowOrHide(p1, p1 && m_facilityUIController.hasFacilityShow);
			break;
		case BattleType.BattleType_MajorBattleField:
			SuppliesUIController?.SetActiveSafely(p1);
			break;
		}
	}

	private void ShowOrHideActorInfoUI(bool p1, BattleActorInfo p2 = null, bool p3 = false)
	{
		if (p1)
		{
			if (m_battleActorUIController != null)
			{
				m_battleActorUIController.UpdateAndShowActorBaseUI(p2);
			}
			if (m_battleBossUIController != null && m_hasBigBloodActor)
			{
				m_battleBossUIController.SetActiveSafely(p2: true);
			}
		}
		else
		{
			if (m_battleActorUIController != null)
			{
				m_battleActorUIController.HideActorBaseUI();
			}
			if (m_battleBossUIController != null && !p3)
			{
				m_battleBossUIController.SetActiveSafely(p2: false);
			}
		}
	}

	public void PlayCtriditionalExpAni(ActionProcessGetKillExp p1, Action p2)
	{
		if (!(m_ctriditionalStyleUICtrl == null))
		{
			m_ctriditionalStyleUICtrl.PlayExpAni(p1, p2);
			m_ctriditionalStyleUICtrl.PlayScoreAni(p1);
			m_ctriditionalStyleUICtrl.UpdateView();
		}
	}

	private void InitCTriditionalStyleUI()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_CTriditionalStyle)
		{
			m_withdrawBtnPosState.SetToUIStateExtra("Activity", p2: true);
			string text = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SanGuoBattlePanel.prefab";
			GameObject asset = AssetUtility.GetAsset<GameObject>(text);
			if (null == asset)
			{
				Debug.LogError("InitCTriditionalStyleUI, assetPrefab is null, path = " + text);
				return;
			}
			GameObject p = GameObjectInstanteUtil.Instantiate(asset, m_commonDummy);
			m_ctriditionalStyleUICtrl = GameObjectUtility.AddControllerToGameObject<BattleCtriditionalStyleUICtrl>(p);
			m_ctriditionalStyleUICtrl.SetActiveSafely(p2: false);
		}
	}

	private void ShowOrHideCtriditionStyleUI(bool p1)
	{
		if (!(m_ctriditionalStyleUICtrl == null))
		{
			m_ctriditionalStyleUICtrl.SetActiveSafely(p1);
			if (p1)
			{
				m_ctriditionalStyleUICtrl.UpdateView();
			}
		}
	}

	public void UpdateCtriditionStyleTotalScore()
	{
		if (!(m_ctriditionalStyleUICtrl == null))
		{
			m_ctriditionalStyleUICtrl.UpdateView(p1: true);
		}
	}

	public void UpdateEnclosureSkill(BattleActorEnclosureBuf p1)
	{
		EventOnEnclosureSkillChange(p1, p1?.EnclosureLevel ?? 0, p1?.ElapseTurn ?? 0);
	}

	private void EventOnEnclosureSkillChange(BattleActorEnclosureBuf p1, int p2, int p3)
	{
		if (IsImmediatelyReplaying)
		{
			return;
		}
		if (p1 == null)
		{
			ClearEnclosureSkill();
			return;
		}
		LevelInfo levelInfo = p1.Config.LevelInfos.Find((LevelInfo levelInfo2) => levelInfo2.Level == p2);
		ConfigDataEnclosureBufLevelInfo configDataEnclosureBufLevelInfo = ((levelInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataEnclosureBufLevelInfo(levelInfo.LevelConfigId));
		if (configDataEnclosureBufLevelInfo == null)
		{
			ClearEnclosureSkill();
			return;
		}
		if (m_currentEnclosureBuf != p1 || m_currentEnclosureLevelInfo != configDataEnclosureBufLevelInfo)
		{
			m_enclosureSkillIcon.sprite = (string.IsNullOrEmpty(configDataEnclosureBufLevelInfo.Icon) ? null : Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataEnclosureBufLevelInfo.Icon));
			m_enclosureSkillIcon.enabled = m_enclosureSkillIcon.sprite != null;
			TryDestroyEnclosureSkillEffect();
			if (!string.IsNullOrEmpty(configDataEnclosureBufLevelInfo.UIEffectPath))
			{
				GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataEnclosureBufLevelInfo.UIEffectPath);
				if (resource != null)
				{
					Transform screenEffectRoot = BattlePerformUITask.Instance.ScreenEffectRoot;
					m_enclosureSkillUIEffect = GameObjectInstanteUtil.Instantiate(resource, screenEffectRoot);
					CommonUIStateController component = m_enclosureSkillUIEffect.GetComponent<CommonUIStateController>();
					if (component != null && component.GetUIStateDescByName("Show") != null)
					{
						component.SetToUIStateExtra("Show");
					}
				}
			}
		}
		if (m_currentEnclosureBuf != null && m_currentEnclosureBuf != p1 && m_facilityUIController.ShowingEnclosure == m_currentEnclosureBuf)
		{
			m_facilityUIController.HideFacilityInfo();
		}
		bool flag = !TeamUtility.IsFriendTeamType(p1._0024BGC());
		m_enclosureSkillEnemySign.SetActiveSafely(flag);
		m_enclosureSkillIconUIState.SetToUIStateExtra(flag ? "Enemy" : "Player");
		m_enclosureSkillLifeTime.text = ((p3 < 0) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_Forever) : p3.ToString());
		m_enclosureSkillIconGroup.SetActiveSafely(p2: true);
		m_currentEnclosureBuf = p1;
		m_currentEnclosureLevelInfo = configDataEnclosureBufLevelInfo;
		m_currentEnclosureLifeTime = p3;
		if (m_facilityUIController.ShowingEnclosure == p1)
		{
			m_facilityUIController.ShowEnclosureInfo(p1, configDataEnclosureBufLevelInfo, p3);
		}
	}

	private void EventOnEnclosureSkillRetreat(BattleActorEnclosureBuf p1)
	{
		if (!IsImmediatelyReplaying && m_currentEnclosureBuf == p1)
		{
			ClearEnclosureSkill();
		}
	}

	private void OnEnclosureSkillButtonClick(UIControllerBase p1)
	{
		if (m_currentEnclosureBuf != null && m_currentEnclosureLevelInfo != null)
		{
			m_facilityUIController.ShowEnclosureInfo(m_currentEnclosureBuf, m_currentEnclosureLevelInfo, m_currentEnclosureLifeTime);
		}
	}

	internal void ClearEnclosureSkill()
	{
		m_enclosureSkillIconGroup.SetActiveSafely(p2: false);
		m_enclosureSkillEnemySign.SetActiveSafely(p2: false);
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
