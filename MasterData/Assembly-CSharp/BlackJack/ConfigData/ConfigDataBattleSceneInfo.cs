using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneInfo : IMessage<ConfigDataBattleSceneInfo>, IMessage, IEquatable<ConfigDataBattleSceneInfo>, IDeepCloneable<ConfigDataBattleSceneInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public List<ConfActorPose> AllTeamFormationGrids = new List<ConfActorPose>();

	private List<ConfigDataWinCondAndGroupInfo> m_AttackWinCondGroups;

	private List<ConfigDataWinCondAndGroupInfo> m_DefendWinCondGroups;

	private List<ConfigDataBattleSceneActionInfo> m_AllProbablySceneActionInfos;

	private List<ConfigDataBattleAchievementInfo> m_BattleAchievementInfos;

	private List<ConfigDataBattleTreasureBoxInfo> m_BattleTreasureBoxInfos;

	public CondBufFilterType CondBufFilter;

	public List<int> CondBufList = new List<int>();

	private static readonly MessageParser<ConfigDataBattleSceneInfo> _parser = new MessageParser<ConfigDataBattleSceneInfo>(() => new ConfigDataBattleSceneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int StrategyFieldNumber = 4;

	private int Strategy_;

	public const int BattleRuleFieldNumber = 5;

	private BattleRuleType BattleRule_;

	public const int TeamActionPriorityFieldNumber = 6;

	private int TeamActionPriority_;

	public const int TurnMaxFieldNumber = 7;

	private int TurnMax_;

	public const int AttackFormationCondIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_AttackFormationCondIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> AttackFormationCondIds_ = CommonFields.DefaultInts;

	public const int DefendFormationCondIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_DefendFormationCondIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> DefendFormationCondIds_ = CommonFields.DefaultInts;

	public const int AttackWinCondGroupIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_AttackWinCondGroupIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> AttackWinCondGroupIds_ = CommonFields.DefaultInts;

	public const int DefendWinCondGroupIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_DefendWinCondGroupIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> DefendWinCondGroupIds_ = CommonFields.DefaultInts;

	public const int AttackStaticActorPoolIdFieldNumber = 12;

	private int AttackStaticActorPoolId_;

	public const int DefendStaticActorPoolIdFieldNumber = 13;

	private int DefendStaticActorPoolId_;

	public const int AttackBatteAssistIdFieldNumber = 14;

	private int AttackBatteAssistId_;

	public const int DefendBatteAssistIdFieldNumber = 15;

	private int DefendBatteAssistId_;

	public const int AttackTeamFormationMinFieldNumber = 16;

	private int AttackTeamFormationMin_;

	public const int AttackTeamFormationMaxFieldNumber = 17;

	private int AttackTeamFormationMax_;

	public const int DefendTeamFormationMinFieldNumber = 18;

	private int DefendTeamFormationMin_;

	public const int DefendTeamFormationMaxFieldNumber = 19;

	private int DefendTeamFormationMax_;

	public const int AttackTeamFormationGridsFieldNumber = 20;

	private static readonly FieldCodec<ConfActorPose> _repeated_AttackTeamFormationGrids_codec = FieldCodec.ForMessage(162u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> AttackTeamFormationGrids_ = CommonFields.DefaultConfActorPoses;

	public const int DefendTeamFormationGridsFieldNumber = 21;

	private static readonly FieldCodec<ConfActorPose> _repeated_DefendTeamFormationGrids_codec = FieldCodec.ForMessage(170u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> DefendTeamFormationGrids_ = CommonFields.DefaultConfActorPoses;

	public const int AttackTeamBanCharListFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_AttackTeamBanCharList_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> AttackTeamBanCharList_ = CommonFields.DefaultInts;

	public const int DefendTeamBanCharListFieldNumber = 23;

	private static readonly FieldCodec<int> _repeated_DefendTeamBanCharList_codec = FieldCodec.ForInt32(186u);

	private RepeatedField<int> DefendTeamBanCharList_ = CommonFields.DefaultInts;

	public const int CharActorSetupsFieldNumber = 24;

	private static readonly FieldCodec<BattleSceneActorSetupInfo> _repeated_CharActorSetups_codec = FieldCodec.ForMessage(194u, BattleSceneActorSetupInfo.Parser);

	private RepeatedField<BattleSceneActorSetupInfo> CharActorSetups_ = CommonFields.DefaultBattleSceneActorSetupInfos;

	public const int FaciliteActorSetupsFieldNumber = 25;

	private static readonly FieldCodec<BattleSceneFaciliteActorSetupInfo> _repeated_FaciliteActorSetups_codec = FieldCodec.ForMessage(202u, BattleSceneFaciliteActorSetupInfo.Parser);

	private RepeatedField<BattleSceneFaciliteActorSetupInfo> FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;

	public const int GridBuffSetupsFieldNumber = 26;

	private static readonly FieldCodec<BattleSceneGridBuffSetupInfo> _repeated_GridBuffSetups_codec = FieldCodec.ForMessage(210u, BattleSceneGridBuffSetupInfo.Parser);

	private RepeatedField<BattleSceneGridBuffSetupInfo> GridBuffSetups_ = CommonFields.DefaultBattleSceneGridBuffSetupInfos;

	public const int SceneObjectListFieldNumber = 27;

	private static readonly FieldCodec<BattleSceneObjectInfo> _repeated_SceneObjectList_codec = FieldCodec.ForMessage(218u, BattleSceneObjectInfo.Parser);

	private RepeatedField<BattleSceneObjectInfo> SceneObjectList_ = CommonFields.DefaultBattleSceneObjectInfos;

	public const int RefreshGroupFieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_RefreshGroup_codec = FieldCodec.ForInt32(226u);

	private RepeatedField<int> RefreshGroup_ = CommonFields.DefaultInts;

	public const int TriggerActorSetupsFieldNumber = 29;

	private static readonly FieldCodec<BattleSceneTriggerActorSetupInfo> _repeated_TriggerActorSetups_codec = FieldCodec.ForMessage(234u, BattleSceneTriggerActorSetupInfo.Parser);

	private RepeatedField<BattleSceneTriggerActorSetupInfo> TriggerActorSetups_ = CommonFields.DefaultBattleSceneTriggerActorSetupInfos;

	public const int TeamAIInfoFieldNumber = 30;

	private static readonly FieldCodec<TeamAIInfo> _repeated_TeamAIInfo_codec = FieldCodec.ForMessage(242u, BlackJack.ConfigData.TeamAIInfo.Parser);

	private RepeatedField<TeamAIInfo> TeamAIInfo_ = CommonFields.DefaultTeamAIInfos;

	public const int ChangeTeamIdByPositionsFieldNumber = 31;

	private static readonly FieldCodec<ChangeTeamIdByPositionInfo> _repeated_ChangeTeamIdByPositions_codec = FieldCodec.ForMessage(250u, ChangeTeamIdByPositionInfo.Parser);

	private RepeatedField<ChangeTeamIdByPositionInfo> ChangeTeamIdByPositions_ = CommonFields.DefaultChangeTeamIdByPositionInfos;

	public const int BattleMapIdFieldNumber = 32;

	private int BattleMapId_;

	public const int BattleMapZoneIdsFieldNumber = 33;

	private int BattleMapZoneIds_;

	public const int DefaultNpcLevelFieldNumber = 34;

	private int DefaultNpcLevel_;

	public const int BattleMapResPathFieldNumber = 35;

	private string BattleMapResPath_ = "";

	public const int BattleEventTriggerInfosFieldNumber = 36;

	private static readonly FieldCodec<int> _repeated_BattleEventTriggerInfos_codec = FieldCodec.ForInt32(290u);

	private RepeatedField<int> BattleEventTriggerInfos_ = CommonFields.DefaultInts;

	public const int BattleAchievementIdsFieldNumber = 37;

	private static readonly FieldCodec<int> _repeated_BattleAchievementIds_codec = FieldCodec.ForInt32(298u);

	private RepeatedField<int> BattleAchievementIds_ = CommonFields.DefaultInts;

	public const int BattleTreasureBoxIdsFieldNumber = 38;

	private static readonly FieldCodec<int> _repeated_BattleTreasureBoxIds_codec = FieldCodec.ForInt32(306u);

	private RepeatedField<int> BattleTreasureBoxIds_ = CommonFields.DefaultInts;

	public const int IsNeedStarStatFieldNumber = 39;

	private bool IsNeedStarStat_;

	public const int StarTurnMaxFieldNumber = 40;

	private int StarTurnMax_;

	public const int StarDeadMaxFieldNumber = 41;

	private int StarDeadMax_;

	public const int PreBattleSceneIdFieldNumber = 42;

	private int PreBattleSceneId_;

	public const int PostBattleSceneIdFieldNumber = 43;

	private int PostBattleSceneId_;

	public const int SceneActionGroupIdFieldNumber = 44;

	private int SceneActionGroupId_;

	public const int IsCanSkipSceneActionFieldNumber = 45;

	private bool IsCanSkipSceneAction_;

	public const int SkipMessageIDFieldNumber = 46;

	private int SkipMessageID_;

	public const int CameraVisionsFieldNumber = 47;

	private static readonly FieldCodec<int> _repeated_CameraVisions_codec = FieldCodec.ForInt32(378u);

	private RepeatedField<int> CameraVisions_ = CommonFields.DefaultInts;

	public const int CameraDefaultPositionFieldNumber = 48;

	private static readonly FieldCodec<int> _repeated_CameraDefaultPosition_codec = FieldCodec.ForInt32(386u);

	private RepeatedField<int> CameraDefaultPosition_ = CommonFields.DefaultInts;

	public const int IsSkipInitFieldNumber = 49;

	private bool IsSkipInit_;

	public const int IsSkipBattleFieldNumber = 50;

	private bool IsSkipBattle_;

	public const int IsHideAutoBattleFieldNumber = 51;

	private bool IsHideAutoBattle_;

	public const int SceneEclipseFieldNumber = 52;

	private int SceneEclipse_;

	public const int AttackTeamBGMFieldNumber = 53;

	private string AttackTeamBGM_ = "";

	public const int DefendTeamBGMFieldNumber = 54;

	private string DefendTeamBGM_ = "";

	public const int FormationBGMFieldNumber = 55;

	private string FormationBGM_ = "";

	public const int MinMapFieldNumber = 56;

	private string MinMap_ = "";

	public const int SkipSettlementFieldNumber = 57;

	private bool SkipSettlement_;

	public const int CanAutoContinueFieldNumber = 58;

	private bool CanAutoContinue_;

	public const int CustomLoadingUIFieldNumber = 59;

	private static readonly FieldCodec<int> _repeated_CustomLoadingUI_codec = FieldCodec.ForInt32(474u);

	private RepeatedField<int> CustomLoadingUI_ = CommonFields.DefaultInts;

	public const int HasPveWarFogFieldNumber = 60;

	private bool HasPveWarFog_;

	public const int PveWarFogConfigFieldNumber = 61;

	private static readonly FieldCodec<int> _repeated_PveWarFogConfig_codec = FieldCodec.ForInt32(490u);

	private RepeatedField<int> PveWarFogConfig_ = CommonFields.DefaultInts;

	public const int OnlyForwardBackwardFieldNumber = 62;

	private static readonly FieldCodec<int> _repeated_OnlyForwardBackward_codec = FieldCodec.ForInt32(498u);

	private RepeatedField<int> OnlyForwardBackward_ = CommonFields.DefaultInts;

	public const int CrushingBlowFlagFieldNumber = 63;

	private bool CrushingBlowFlag_;

	public const int IsOpenNpcStatisticsFieldNumber = 64;

	private bool IsOpenNpcStatistics_;

	public const int BattleStatCondIdsFieldNumber = 65;

	private static readonly FieldCodec<int> _repeated_BattleStatCondIds_codec = FieldCodec.ForInt32(522u);

	private RepeatedField<int> BattleStatCondIds_ = CommonFields.DefaultInts;

	public const int IsOpenNoviceBuffFieldNumber = 66;

	private bool IsOpenNoviceBuff_;

	public const int IsFaBaoSkillOpenFieldNumber = 67;

	private bool IsFaBaoSkillOpen_;

	public const int FaBaoEnergyRecoverCountFieldNumber = 68;

	private int FaBaoEnergyRecoverCount_;

	public const int IsHuanShouOpenFieldNumber = 69;

	private bool IsHuanShouOpen_;

	public const int AutoBattleTypeFieldNumber = 70;

	private BattleAutoPlayType AutoBattleType_;

	public const int CombatSpeedLimitFieldNumber = 71;

	private int CombatSpeedLimit_;

	public const int CombatAniModeLimitFieldNumber = 72;

	private int CombatAniModeLimit_;

	public const int MapsFieldNumber = 73;

	private static readonly FieldCodec<int> _repeated_Maps_codec = FieldCodec.ForInt32(586u);

	private RepeatedField<int> Maps_ = CommonFields.DefaultInts;

	public const int PostProcessIndexFieldNumber = 74;

	private int PostProcessIndex_;

	public const int BigBloodBossIdFieldNumber = 75;

	private int BigBloodBossId_;

	public const int SceneNameStrKeyFieldNumber = 76;

	private string SceneNameStrKey_ = "";

	public const int AttackWinDescStrKeyFieldNumber = 77;

	private string AttackWinDescStrKey_ = "";

	public const int DefendLoseDescStrKeyFieldNumber = 78;

	private string DefendLoseDescStrKey_ = "";

	public List<ConfigDataWinCondAndGroupInfo> AttackWinCondGroups
	{
		get
		{
			GetAttackWinCondGroupsClient();
			if (m_AttackWinCondGroups == null)
			{
				m_AttackWinCondGroups = new List<ConfigDataWinCondAndGroupInfo>();
			}
			return m_AttackWinCondGroups;
		}
	}

	public List<ConfigDataWinCondAndGroupInfo> DefendWinCondGroups
	{
		get
		{
			GetDefendWinCondGroupsClient();
			if (m_DefendWinCondGroups == null)
			{
				m_DefendWinCondGroups = new List<ConfigDataWinCondAndGroupInfo>();
			}
			return m_DefendWinCondGroups;
		}
	}

	public List<ConfigDataBattleSceneActionInfo> AllProbablySceneActionInfos
	{
		get
		{
			GetAllProbablySceneActionInfosClient();
			if (m_AllProbablySceneActionInfos == null)
			{
				m_AllProbablySceneActionInfos = new List<ConfigDataBattleSceneActionInfo>();
			}
			return m_AllProbablySceneActionInfos;
		}
	}

	public List<ConfigDataBattleAchievementInfo> BattleAchievementInfos
	{
		get
		{
			GetBattleAchievementInfosClient();
			if (m_BattleAchievementInfos == null)
			{
				m_BattleAchievementInfos = new List<ConfigDataBattleAchievementInfo>();
			}
			return m_BattleAchievementInfos;
		}
	}

	public List<ConfigDataBattleTreasureBoxInfo> BattleTreasureBoxInfos
	{
		get
		{
			GetBattleTreasureBoxInfosClient();
			if (m_BattleTreasureBoxInfos == null)
			{
				m_BattleTreasureBoxInfos = new List<ConfigDataBattleTreasureBoxInfo>();
			}
			return m_BattleTreasureBoxInfos;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Strategy
	{
		get
		{
			return Strategy_;
		}
		set
		{
			Strategy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleRuleType BattleRule
	{
		get
		{
			return BattleRule_;
		}
		set
		{
			BattleRule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamActionPriority
	{
		get
		{
			return TeamActionPriority_;
		}
		set
		{
			TeamActionPriority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnMax
	{
		get
		{
			return TurnMax_;
		}
		set
		{
			TurnMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackFormationCondIds => AttackFormationCondIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendFormationCondIds => DefendFormationCondIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackWinCondGroupIds => AttackWinCondGroupIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendWinCondGroupIds => DefendWinCondGroupIds_;

	[DebuggerNonUserCode]
	public int AttackStaticActorPoolId
	{
		get
		{
			return AttackStaticActorPoolId_;
		}
		set
		{
			AttackStaticActorPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendStaticActorPoolId
	{
		get
		{
			return DefendStaticActorPoolId_;
		}
		set
		{
			DefendStaticActorPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackBatteAssistId
	{
		get
		{
			return AttackBatteAssistId_;
		}
		set
		{
			AttackBatteAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendBatteAssistId
	{
		get
		{
			return DefendBatteAssistId_;
		}
		set
		{
			DefendBatteAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackTeamFormationMin
	{
		get
		{
			return AttackTeamFormationMin_;
		}
		set
		{
			AttackTeamFormationMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackTeamFormationMax
	{
		get
		{
			return AttackTeamFormationMax_;
		}
		set
		{
			AttackTeamFormationMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendTeamFormationMin
	{
		get
		{
			return DefendTeamFormationMin_;
		}
		set
		{
			DefendTeamFormationMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendTeamFormationMax
	{
		get
		{
			return DefendTeamFormationMax_;
		}
		set
		{
			DefendTeamFormationMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> AttackTeamFormationGrids => AttackTeamFormationGrids_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> DefendTeamFormationGrids => DefendTeamFormationGrids_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackTeamBanCharList => AttackTeamBanCharList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendTeamBanCharList => DefendTeamBanCharList_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneActorSetupInfo> CharActorSetups => CharActorSetups_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneFaciliteActorSetupInfo> FaciliteActorSetups => FaciliteActorSetups_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneGridBuffSetupInfo> GridBuffSetups => GridBuffSetups_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneObjectInfo> SceneObjectList => SceneObjectList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RefreshGroup => RefreshGroup_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneTriggerActorSetupInfo> TriggerActorSetups => TriggerActorSetups_;

	[DebuggerNonUserCode]
	public RepeatedField<TeamAIInfo> TeamAIInfo => TeamAIInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<ChangeTeamIdByPositionInfo> ChangeTeamIdByPositions => ChangeTeamIdByPositions_;

	[DebuggerNonUserCode]
	public int BattleMapId
	{
		get
		{
			return BattleMapId_;
		}
		set
		{
			BattleMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleMapZoneIds
	{
		get
		{
			return BattleMapZoneIds_;
		}
		set
		{
			BattleMapZoneIds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultNpcLevel
	{
		get
		{
			return DefaultNpcLevel_;
		}
		set
		{
			DefaultNpcLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BattleMapResPath
	{
		get
		{
			return BattleMapResPath_;
		}
		set
		{
			BattleMapResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleEventTriggerInfos => BattleEventTriggerInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleAchievementIds => BattleAchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleTreasureBoxIds => BattleTreasureBoxIds_;

	[DebuggerNonUserCode]
	public bool IsNeedStarStat
	{
		get
		{
			return IsNeedStarStat_;
		}
		set
		{
			IsNeedStarStat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarTurnMax
	{
		get
		{
			return StarTurnMax_;
		}
		set
		{
			StarTurnMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarDeadMax
	{
		get
		{
			return StarDeadMax_;
		}
		set
		{
			StarDeadMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreBattleSceneId
	{
		get
		{
			return PreBattleSceneId_;
		}
		set
		{
			PreBattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PostBattleSceneId
	{
		get
		{
			return PostBattleSceneId_;
		}
		set
		{
			PostBattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SceneActionGroupId
	{
		get
		{
			return SceneActionGroupId_;
		}
		set
		{
			SceneActionGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCanSkipSceneAction
	{
		get
		{
			return IsCanSkipSceneAction_;
		}
		set
		{
			IsCanSkipSceneAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkipMessageID
	{
		get
		{
			return SkipMessageID_;
		}
		set
		{
			SkipMessageID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CameraVisions => CameraVisions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CameraDefaultPosition => CameraDefaultPosition_;

	[DebuggerNonUserCode]
	public bool IsSkipInit
	{
		get
		{
			return IsSkipInit_;
		}
		set
		{
			IsSkipInit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSkipBattle
	{
		get
		{
			return IsSkipBattle_;
		}
		set
		{
			IsSkipBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHideAutoBattle
	{
		get
		{
			return IsHideAutoBattle_;
		}
		set
		{
			IsHideAutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SceneEclipse
	{
		get
		{
			return SceneEclipse_;
		}
		set
		{
			SceneEclipse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AttackTeamBGM
	{
		get
		{
			return AttackTeamBGM_;
		}
		set
		{
			AttackTeamBGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DefendTeamBGM
	{
		get
		{
			return DefendTeamBGM_;
		}
		set
		{
			DefendTeamBGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FormationBGM
	{
		get
		{
			return FormationBGM_;
		}
		set
		{
			FormationBGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MinMap
	{
		get
		{
			return MinMap_;
		}
		set
		{
			MinMap_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool SkipSettlement
	{
		get
		{
			return SkipSettlement_;
		}
		set
		{
			SkipSettlement_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanAutoContinue
	{
		get
		{
			return CanAutoContinue_;
		}
		set
		{
			CanAutoContinue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CustomLoadingUI => CustomLoadingUI_;

	[DebuggerNonUserCode]
	public bool HasPveWarFog
	{
		get
		{
			return HasPveWarFog_;
		}
		set
		{
			HasPveWarFog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PveWarFogConfig => PveWarFogConfig_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OnlyForwardBackward => OnlyForwardBackward_;

	[DebuggerNonUserCode]
	public bool CrushingBlowFlag
	{
		get
		{
			return CrushingBlowFlag_;
		}
		set
		{
			CrushingBlowFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOpenNpcStatistics
	{
		get
		{
			return IsOpenNpcStatistics_;
		}
		set
		{
			IsOpenNpcStatistics_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleStatCondIds => BattleStatCondIds_;

	[DebuggerNonUserCode]
	public bool IsOpenNoviceBuff
	{
		get
		{
			return IsOpenNoviceBuff_;
		}
		set
		{
			IsOpenNoviceBuff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFaBaoSkillOpen
	{
		get
		{
			return IsFaBaoSkillOpen_;
		}
		set
		{
			IsFaBaoSkillOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoEnergyRecoverCount
	{
		get
		{
			return FaBaoEnergyRecoverCount_;
		}
		set
		{
			FaBaoEnergyRecoverCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHuanShouOpen
	{
		get
		{
			return IsHuanShouOpen_;
		}
		set
		{
			IsHuanShouOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleAutoPlayType AutoBattleType
	{
		get
		{
			return AutoBattleType_;
		}
		set
		{
			AutoBattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CombatSpeedLimit
	{
		get
		{
			return CombatSpeedLimit_;
		}
		set
		{
			CombatSpeedLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CombatAniModeLimit
	{
		get
		{
			return CombatAniModeLimit_;
		}
		set
		{
			CombatAniModeLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Maps => Maps_;

	[DebuggerNonUserCode]
	public int PostProcessIndex
	{
		get
		{
			return PostProcessIndex_;
		}
		set
		{
			PostProcessIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BigBloodBossId
	{
		get
		{
			return BigBloodBossId_;
		}
		set
		{
			BigBloodBossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SceneNameStrKey
	{
		get
		{
			return SceneNameStrKey_;
		}
		set
		{
			SceneNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SceneName => ConfigDataUtils._0024MGb(SceneNameStrKey);

	[DebuggerNonUserCode]
	public string AttackWinDescStrKey
	{
		get
		{
			return AttackWinDescStrKey_;
		}
		set
		{
			AttackWinDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AttackWinDesc => ConfigDataUtils._0024MGb(AttackWinDescStrKey);

	[DebuggerNonUserCode]
	public string DefendLoseDescStrKey
	{
		get
		{
			return DefendLoseDescStrKey_;
		}
		set
		{
			DefendLoseDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DefendWinDesc => ConfigDataUtils._0024MGb(DefendLoseDescStrKey);

	private void GetAttackWinCondGroupsClient()
	{
		if (m_AttackWinCondGroups != null)
		{
			return;
		}
		m_AttackWinCondGroups = new List<ConfigDataWinCondAndGroupInfo>();
		foreach (int attackWinCondGroupId in AttackWinCondGroupIds)
		{
			ConfigDataWinCondAndGroupInfo configDataWinCondAndGroupInfo = ConfigDataLoader.Instance.GetConfigDataWinCondAndGroupInfo(attackWinCondGroupId);
			m_AttackWinCondGroups.Add(configDataWinCondAndGroupInfo);
		}
	}

	private void GetDefendWinCondGroupsClient()
	{
		if (m_DefendWinCondGroups != null)
		{
			return;
		}
		m_DefendWinCondGroups = new List<ConfigDataWinCondAndGroupInfo>();
		foreach (int defendWinCondGroupId in DefendWinCondGroupIds)
		{
			ConfigDataWinCondAndGroupInfo configDataWinCondAndGroupInfo = ConfigDataLoader.Instance.GetConfigDataWinCondAndGroupInfo(defendWinCondGroupId);
			m_DefendWinCondGroups.Add(configDataWinCondAndGroupInfo);
		}
	}

	private void GetAllProbablySceneActionInfosClient()
	{
		if (m_AllProbablySceneActionInfos != null)
		{
			return;
		}
		m_AllProbablySceneActionInfos = new List<ConfigDataBattleSceneActionInfo>();
		if (SceneActionGroupId != 0)
		{
			ConfigDataBattleSceneActionGroup configDataBattleSceneActionGroup = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionGroup(SceneActionGroupId);
			if (configDataBattleSceneActionGroup == null)
			{
				Debug.LogError("GetConfigDataBattleSceneActionGroup(info.SceneActionGroupId) null SceneId:{0} SceneActionGroupId:{1}!", ID, SceneActionGroupId);
			}
			foreach (int actionId in configDataBattleSceneActionGroup.ActionIdList)
			{
				ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionInfo(actionId);
				if (configDataBattleSceneActionInfo != null)
				{
					m_AllProbablySceneActionInfos.Add(configDataBattleSceneActionInfo);
				}
			}
		}
		foreach (int battleEventTriggerInfo in BattleEventTriggerInfos)
		{
			ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(battleEventTriggerInfo);
			if (configDataBattleEventTriggerInfo == null)
			{
				continue;
			}
			foreach (ConfigDataSceneActionGroup triggerSceneActionGroup in configDataBattleEventTriggerInfo.TriggerSceneActionGroupList)
			{
				m_AllProbablySceneActionInfos.AddRange(triggerSceneActionGroup.TriggerSceneActionList);
			}
		}
	}

	private void GetBattleAchievementInfosClient()
	{
		if (m_BattleAchievementInfos != null)
		{
			return;
		}
		m_BattleAchievementInfos = new List<ConfigDataBattleAchievementInfo>();
		foreach (int battleAchievementId in BattleAchievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchievementId);
			if (configDataBattleAchievementInfo != null)
			{
				m_BattleAchievementInfos.Add(configDataBattleAchievementInfo);
			}
		}
	}

	private void GetBattleTreasureBoxInfosClient()
	{
		if (m_BattleTreasureBoxInfos != null)
		{
			return;
		}
		m_BattleTreasureBoxInfos = new List<ConfigDataBattleTreasureBoxInfo>();
		foreach (int battleTreasureBoxId in BattleTreasureBoxIds)
		{
			ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(battleTreasureBoxId);
			if (configDataBattleTreasureBoxInfo != null)
			{
				m_BattleTreasureBoxInfos.Add(configDataBattleTreasureBoxInfo);
			}
		}
	}

	public ConfActorPose GetAttackSetupPositionByIndex(int _1)
	{
		if (AttackTeamFormationGrids.Count <= _1)
		{
			return null;
		}
		return AttackTeamFormationGrids.get_Item(_1);
	}

	public ConfActorPose GetDefendSetupPositionByIndex(int _1)
	{
		if (DefendTeamFormationGrids.Count <= _1)
		{
			return null;
		}
		return DefendTeamFormationGrids.get_Item(_1);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneInfo(ConfigDataBattleSceneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		Strategy_ = _1.Strategy_;
		BattleRule_ = _1.BattleRule_;
		TeamActionPriority_ = _1.TeamActionPriority_;
		TurnMax_ = _1.TurnMax_;
		AttackFormationCondIds_ = _1.AttackFormationCondIds_.Clone();
		DefendFormationCondIds_ = _1.DefendFormationCondIds_.Clone();
		AttackWinCondGroupIds_ = _1.AttackWinCondGroupIds_.Clone();
		DefendWinCondGroupIds_ = _1.DefendWinCondGroupIds_.Clone();
		AttackStaticActorPoolId_ = _1.AttackStaticActorPoolId_;
		DefendStaticActorPoolId_ = _1.DefendStaticActorPoolId_;
		AttackBatteAssistId_ = _1.AttackBatteAssistId_;
		DefendBatteAssistId_ = _1.DefendBatteAssistId_;
		AttackTeamFormationMin_ = _1.AttackTeamFormationMin_;
		AttackTeamFormationMax_ = _1.AttackTeamFormationMax_;
		DefendTeamFormationMin_ = _1.DefendTeamFormationMin_;
		DefendTeamFormationMax_ = _1.DefendTeamFormationMax_;
		AttackTeamFormationGrids_ = _1.AttackTeamFormationGrids_.Clone();
		DefendTeamFormationGrids_ = _1.DefendTeamFormationGrids_.Clone();
		AttackTeamBanCharList_ = _1.AttackTeamBanCharList_.Clone();
		DefendTeamBanCharList_ = _1.DefendTeamBanCharList_.Clone();
		CharActorSetups_ = _1.CharActorSetups_.Clone();
		FaciliteActorSetups_ = _1.FaciliteActorSetups_.Clone();
		GridBuffSetups_ = _1.GridBuffSetups_.Clone();
		SceneObjectList_ = _1.SceneObjectList_.Clone();
		RefreshGroup_ = _1.RefreshGroup_.Clone();
		TriggerActorSetups_ = _1.TriggerActorSetups_.Clone();
		TeamAIInfo_ = _1.TeamAIInfo_.Clone();
		ChangeTeamIdByPositions_ = _1.ChangeTeamIdByPositions_.Clone();
		BattleMapId_ = _1.BattleMapId_;
		BattleMapZoneIds_ = _1.BattleMapZoneIds_;
		DefaultNpcLevel_ = _1.DefaultNpcLevel_;
		BattleMapResPath_ = _1.BattleMapResPath_;
		BattleEventTriggerInfos_ = _1.BattleEventTriggerInfos_.Clone();
		BattleAchievementIds_ = _1.BattleAchievementIds_.Clone();
		BattleTreasureBoxIds_ = _1.BattleTreasureBoxIds_.Clone();
		IsNeedStarStat_ = _1.IsNeedStarStat_;
		StarTurnMax_ = _1.StarTurnMax_;
		StarDeadMax_ = _1.StarDeadMax_;
		PreBattleSceneId_ = _1.PreBattleSceneId_;
		PostBattleSceneId_ = _1.PostBattleSceneId_;
		SceneActionGroupId_ = _1.SceneActionGroupId_;
		IsCanSkipSceneAction_ = _1.IsCanSkipSceneAction_;
		SkipMessageID_ = _1.SkipMessageID_;
		CameraVisions_ = _1.CameraVisions_.Clone();
		CameraDefaultPosition_ = _1.CameraDefaultPosition_.Clone();
		IsSkipInit_ = _1.IsSkipInit_;
		IsSkipBattle_ = _1.IsSkipBattle_;
		IsHideAutoBattle_ = _1.IsHideAutoBattle_;
		SceneEclipse_ = _1.SceneEclipse_;
		AttackTeamBGM_ = _1.AttackTeamBGM_;
		DefendTeamBGM_ = _1.DefendTeamBGM_;
		FormationBGM_ = _1.FormationBGM_;
		MinMap_ = _1.MinMap_;
		SkipSettlement_ = _1.SkipSettlement_;
		CanAutoContinue_ = _1.CanAutoContinue_;
		CustomLoadingUI_ = _1.CustomLoadingUI_.Clone();
		HasPveWarFog_ = _1.HasPveWarFog_;
		PveWarFogConfig_ = _1.PveWarFogConfig_.Clone();
		OnlyForwardBackward_ = _1.OnlyForwardBackward_.Clone();
		CrushingBlowFlag_ = _1.CrushingBlowFlag_;
		IsOpenNpcStatistics_ = _1.IsOpenNpcStatistics_;
		BattleStatCondIds_ = _1.BattleStatCondIds_.Clone();
		IsOpenNoviceBuff_ = _1.IsOpenNoviceBuff_;
		IsFaBaoSkillOpen_ = _1.IsFaBaoSkillOpen_;
		FaBaoEnergyRecoverCount_ = _1.FaBaoEnergyRecoverCount_;
		IsHuanShouOpen_ = _1.IsHuanShouOpen_;
		AutoBattleType_ = _1.AutoBattleType_;
		CombatSpeedLimit_ = _1.CombatSpeedLimit_;
		CombatAniModeLimit_ = _1.CombatAniModeLimit_;
		Maps_ = _1.Maps_.Clone();
		PostProcessIndex_ = _1.PostProcessIndex_;
		BigBloodBossId_ = _1.BigBloodBossId_;
		SceneNameStrKey_ = _1.SceneNameStrKey_;
		AttackWinDescStrKey_ = _1.AttackWinDescStrKey_;
		DefendLoseDescStrKey_ = _1.DefendLoseDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneInfo Clone()
	{
		return new ConfigDataBattleSceneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (Strategy != _1.Strategy)
		{
			return false;
		}
		if (BattleRule != _1.BattleRule)
		{
			return false;
		}
		if (TeamActionPriority != _1.TeamActionPriority)
		{
			return false;
		}
		if (TurnMax != _1.TurnMax)
		{
			return false;
		}
		if (!AttackFormationCondIds_.Equals(_1.AttackFormationCondIds_))
		{
			return false;
		}
		if (!DefendFormationCondIds_.Equals(_1.DefendFormationCondIds_))
		{
			return false;
		}
		if (!AttackWinCondGroupIds_.Equals(_1.AttackWinCondGroupIds_))
		{
			return false;
		}
		if (!DefendWinCondGroupIds_.Equals(_1.DefendWinCondGroupIds_))
		{
			return false;
		}
		if (AttackStaticActorPoolId != _1.AttackStaticActorPoolId)
		{
			return false;
		}
		if (DefendStaticActorPoolId != _1.DefendStaticActorPoolId)
		{
			return false;
		}
		if (AttackBatteAssistId != _1.AttackBatteAssistId)
		{
			return false;
		}
		if (DefendBatteAssistId != _1.DefendBatteAssistId)
		{
			return false;
		}
		if (AttackTeamFormationMin != _1.AttackTeamFormationMin)
		{
			return false;
		}
		if (AttackTeamFormationMax != _1.AttackTeamFormationMax)
		{
			return false;
		}
		if (DefendTeamFormationMin != _1.DefendTeamFormationMin)
		{
			return false;
		}
		if (DefendTeamFormationMax != _1.DefendTeamFormationMax)
		{
			return false;
		}
		if (!AttackTeamFormationGrids_.Equals(_1.AttackTeamFormationGrids_))
		{
			return false;
		}
		if (!DefendTeamFormationGrids_.Equals(_1.DefendTeamFormationGrids_))
		{
			return false;
		}
		if (!AttackTeamBanCharList_.Equals(_1.AttackTeamBanCharList_))
		{
			return false;
		}
		if (!DefendTeamBanCharList_.Equals(_1.DefendTeamBanCharList_))
		{
			return false;
		}
		if (!CharActorSetups_.Equals(_1.CharActorSetups_))
		{
			return false;
		}
		if (!FaciliteActorSetups_.Equals(_1.FaciliteActorSetups_))
		{
			return false;
		}
		if (!GridBuffSetups_.Equals(_1.GridBuffSetups_))
		{
			return false;
		}
		if (!SceneObjectList_.Equals(_1.SceneObjectList_))
		{
			return false;
		}
		if (!RefreshGroup_.Equals(_1.RefreshGroup_))
		{
			return false;
		}
		if (!TriggerActorSetups_.Equals(_1.TriggerActorSetups_))
		{
			return false;
		}
		if (!TeamAIInfo_.Equals(_1.TeamAIInfo_))
		{
			return false;
		}
		if (!ChangeTeamIdByPositions_.Equals(_1.ChangeTeamIdByPositions_))
		{
			return false;
		}
		if (BattleMapId != _1.BattleMapId)
		{
			return false;
		}
		if (BattleMapZoneIds != _1.BattleMapZoneIds)
		{
			return false;
		}
		if (DefaultNpcLevel != _1.DefaultNpcLevel)
		{
			return false;
		}
		if (BattleMapResPath != _1.BattleMapResPath)
		{
			return false;
		}
		if (!BattleEventTriggerInfos_.Equals(_1.BattleEventTriggerInfos_))
		{
			return false;
		}
		if (!BattleAchievementIds_.Equals(_1.BattleAchievementIds_))
		{
			return false;
		}
		if (!BattleTreasureBoxIds_.Equals(_1.BattleTreasureBoxIds_))
		{
			return false;
		}
		if (IsNeedStarStat != _1.IsNeedStarStat)
		{
			return false;
		}
		if (StarTurnMax != _1.StarTurnMax)
		{
			return false;
		}
		if (StarDeadMax != _1.StarDeadMax)
		{
			return false;
		}
		if (PreBattleSceneId != _1.PreBattleSceneId)
		{
			return false;
		}
		if (PostBattleSceneId != _1.PostBattleSceneId)
		{
			return false;
		}
		if (SceneActionGroupId != _1.SceneActionGroupId)
		{
			return false;
		}
		if (IsCanSkipSceneAction != _1.IsCanSkipSceneAction)
		{
			return false;
		}
		if (SkipMessageID != _1.SkipMessageID)
		{
			return false;
		}
		if (!CameraVisions_.Equals(_1.CameraVisions_))
		{
			return false;
		}
		if (!CameraDefaultPosition_.Equals(_1.CameraDefaultPosition_))
		{
			return false;
		}
		if (IsSkipInit != _1.IsSkipInit)
		{
			return false;
		}
		if (IsSkipBattle != _1.IsSkipBattle)
		{
			return false;
		}
		if (IsHideAutoBattle != _1.IsHideAutoBattle)
		{
			return false;
		}
		if (SceneEclipse != _1.SceneEclipse)
		{
			return false;
		}
		if (AttackTeamBGM != _1.AttackTeamBGM)
		{
			return false;
		}
		if (DefendTeamBGM != _1.DefendTeamBGM)
		{
			return false;
		}
		if (FormationBGM != _1.FormationBGM)
		{
			return false;
		}
		if (MinMap != _1.MinMap)
		{
			return false;
		}
		if (SkipSettlement != _1.SkipSettlement)
		{
			return false;
		}
		if (CanAutoContinue != _1.CanAutoContinue)
		{
			return false;
		}
		if (!CustomLoadingUI_.Equals(_1.CustomLoadingUI_))
		{
			return false;
		}
		if (HasPveWarFog != _1.HasPveWarFog)
		{
			return false;
		}
		if (!PveWarFogConfig_.Equals(_1.PveWarFogConfig_))
		{
			return false;
		}
		if (!OnlyForwardBackward_.Equals(_1.OnlyForwardBackward_))
		{
			return false;
		}
		if (CrushingBlowFlag != _1.CrushingBlowFlag)
		{
			return false;
		}
		if (IsOpenNpcStatistics != _1.IsOpenNpcStatistics)
		{
			return false;
		}
		if (!BattleStatCondIds_.Equals(_1.BattleStatCondIds_))
		{
			return false;
		}
		if (IsOpenNoviceBuff != _1.IsOpenNoviceBuff)
		{
			return false;
		}
		if (IsFaBaoSkillOpen != _1.IsFaBaoSkillOpen)
		{
			return false;
		}
		if (FaBaoEnergyRecoverCount != _1.FaBaoEnergyRecoverCount)
		{
			return false;
		}
		if (IsHuanShouOpen != _1.IsHuanShouOpen)
		{
			return false;
		}
		if (AutoBattleType != _1.AutoBattleType)
		{
			return false;
		}
		if (CombatSpeedLimit != _1.CombatSpeedLimit)
		{
			return false;
		}
		if (CombatAniModeLimit != _1.CombatAniModeLimit)
		{
			return false;
		}
		if (!Maps_.Equals(_1.Maps_))
		{
			return false;
		}
		if (PostProcessIndex != _1.PostProcessIndex)
		{
			return false;
		}
		if (BigBloodBossId != _1.BigBloodBossId)
		{
			return false;
		}
		if (SceneNameStrKey != _1.SceneNameStrKey)
		{
			return false;
		}
		if (AttackWinDescStrKey != _1.AttackWinDescStrKey)
		{
			return false;
		}
		if (DefendLoseDescStrKey != _1.DefendLoseDescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Strategy != 0)
		{
			num ^= Strategy.GetHashCode();
		}
		if (BattleRule != BattleRuleType.BattleRuleType_Normal)
		{
			num ^= BattleRule.GetHashCode();
		}
		if (TeamActionPriority != 0)
		{
			num ^= TeamActionPriority.GetHashCode();
		}
		if (TurnMax != 0)
		{
			num ^= TurnMax.GetHashCode();
		}
		num ^= AttackFormationCondIds_.GetHashCode();
		num ^= DefendFormationCondIds_.GetHashCode();
		num ^= AttackWinCondGroupIds_.GetHashCode();
		num ^= DefendWinCondGroupIds_.GetHashCode();
		if (AttackStaticActorPoolId != 0)
		{
			num ^= AttackStaticActorPoolId.GetHashCode();
		}
		if (DefendStaticActorPoolId != 0)
		{
			num ^= DefendStaticActorPoolId.GetHashCode();
		}
		if (AttackBatteAssistId != 0)
		{
			num ^= AttackBatteAssistId.GetHashCode();
		}
		if (DefendBatteAssistId != 0)
		{
			num ^= DefendBatteAssistId.GetHashCode();
		}
		if (AttackTeamFormationMin != 0)
		{
			num ^= AttackTeamFormationMin.GetHashCode();
		}
		if (AttackTeamFormationMax != 0)
		{
			num ^= AttackTeamFormationMax.GetHashCode();
		}
		if (DefendTeamFormationMin != 0)
		{
			num ^= DefendTeamFormationMin.GetHashCode();
		}
		if (DefendTeamFormationMax != 0)
		{
			num ^= DefendTeamFormationMax.GetHashCode();
		}
		num ^= AttackTeamFormationGrids_.GetHashCode();
		num ^= DefendTeamFormationGrids_.GetHashCode();
		num ^= AttackTeamBanCharList_.GetHashCode();
		num ^= DefendTeamBanCharList_.GetHashCode();
		num ^= CharActorSetups_.GetHashCode();
		num ^= FaciliteActorSetups_.GetHashCode();
		num ^= GridBuffSetups_.GetHashCode();
		num ^= SceneObjectList_.GetHashCode();
		num ^= RefreshGroup_.GetHashCode();
		num ^= TriggerActorSetups_.GetHashCode();
		num ^= TeamAIInfo_.GetHashCode();
		num ^= ChangeTeamIdByPositions_.GetHashCode();
		if (BattleMapId != 0)
		{
			num ^= BattleMapId.GetHashCode();
		}
		if (BattleMapZoneIds != 0)
		{
			num ^= BattleMapZoneIds.GetHashCode();
		}
		if (DefaultNpcLevel != 0)
		{
			num ^= DefaultNpcLevel.GetHashCode();
		}
		if (BattleMapResPath.Length != 0)
		{
			num ^= BattleMapResPath.GetHashCode();
		}
		num ^= BattleEventTriggerInfos_.GetHashCode();
		num ^= BattleAchievementIds_.GetHashCode();
		num ^= BattleTreasureBoxIds_.GetHashCode();
		if (IsNeedStarStat)
		{
			num ^= IsNeedStarStat.GetHashCode();
		}
		if (StarTurnMax != 0)
		{
			num ^= StarTurnMax.GetHashCode();
		}
		if (StarDeadMax != 0)
		{
			num ^= StarDeadMax.GetHashCode();
		}
		if (PreBattleSceneId != 0)
		{
			num ^= PreBattleSceneId.GetHashCode();
		}
		if (PostBattleSceneId != 0)
		{
			num ^= PostBattleSceneId.GetHashCode();
		}
		if (SceneActionGroupId != 0)
		{
			num ^= SceneActionGroupId.GetHashCode();
		}
		if (IsCanSkipSceneAction)
		{
			num ^= IsCanSkipSceneAction.GetHashCode();
		}
		if (SkipMessageID != 0)
		{
			num ^= SkipMessageID.GetHashCode();
		}
		num ^= CameraVisions_.GetHashCode();
		num ^= CameraDefaultPosition_.GetHashCode();
		if (IsSkipInit)
		{
			num ^= IsSkipInit.GetHashCode();
		}
		if (IsSkipBattle)
		{
			num ^= IsSkipBattle.GetHashCode();
		}
		if (IsHideAutoBattle)
		{
			num ^= IsHideAutoBattle.GetHashCode();
		}
		if (SceneEclipse != 0)
		{
			num ^= SceneEclipse.GetHashCode();
		}
		if (AttackTeamBGM.Length != 0)
		{
			num ^= AttackTeamBGM.GetHashCode();
		}
		if (DefendTeamBGM.Length != 0)
		{
			num ^= DefendTeamBGM.GetHashCode();
		}
		if (FormationBGM.Length != 0)
		{
			num ^= FormationBGM.GetHashCode();
		}
		if (MinMap.Length != 0)
		{
			num ^= MinMap.GetHashCode();
		}
		if (SkipSettlement)
		{
			num ^= SkipSettlement.GetHashCode();
		}
		if (CanAutoContinue)
		{
			num ^= CanAutoContinue.GetHashCode();
		}
		num ^= CustomLoadingUI_.GetHashCode();
		if (HasPveWarFog)
		{
			num ^= HasPveWarFog.GetHashCode();
		}
		num ^= PveWarFogConfig_.GetHashCode();
		num ^= OnlyForwardBackward_.GetHashCode();
		if (CrushingBlowFlag)
		{
			num ^= CrushingBlowFlag.GetHashCode();
		}
		if (IsOpenNpcStatistics)
		{
			num ^= IsOpenNpcStatistics.GetHashCode();
		}
		num ^= BattleStatCondIds_.GetHashCode();
		if (IsOpenNoviceBuff)
		{
			num ^= IsOpenNoviceBuff.GetHashCode();
		}
		if (IsFaBaoSkillOpen)
		{
			num ^= IsFaBaoSkillOpen.GetHashCode();
		}
		if (FaBaoEnergyRecoverCount != 0)
		{
			num ^= FaBaoEnergyRecoverCount.GetHashCode();
		}
		if (IsHuanShouOpen)
		{
			num ^= IsHuanShouOpen.GetHashCode();
		}
		if (AutoBattleType != BattleAutoPlayType.BattleAutoPlayType_Normal)
		{
			num ^= AutoBattleType.GetHashCode();
		}
		if (CombatSpeedLimit != 0)
		{
			num ^= CombatSpeedLimit.GetHashCode();
		}
		if (CombatAniModeLimit != 0)
		{
			num ^= CombatAniModeLimit.GetHashCode();
		}
		num ^= Maps_.GetHashCode();
		if (PostProcessIndex != 0)
		{
			num ^= PostProcessIndex.GetHashCode();
		}
		if (BigBloodBossId != 0)
		{
			num ^= BigBloodBossId.GetHashCode();
		}
		if (SceneNameStrKey.Length != 0)
		{
			num ^= SceneNameStrKey.GetHashCode();
		}
		if (AttackWinDescStrKey.Length != 0)
		{
			num ^= AttackWinDescStrKey.GetHashCode();
		}
		if (DefendLoseDescStrKey.Length != 0)
		{
			num ^= DefendLoseDescStrKey.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (Strategy != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Strategy);
		}
		if (BattleRule != BattleRuleType.BattleRuleType_Normal)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)BattleRule);
		}
		if (TeamActionPriority != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TeamActionPriority);
		}
		if (TurnMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TurnMax);
		}
		AttackFormationCondIds_.WriteTo(_1, _repeated_AttackFormationCondIds_codec);
		DefendFormationCondIds_.WriteTo(_1, _repeated_DefendFormationCondIds_codec);
		AttackWinCondGroupIds_.WriteTo(_1, _repeated_AttackWinCondGroupIds_codec);
		DefendWinCondGroupIds_.WriteTo(_1, _repeated_DefendWinCondGroupIds_codec);
		if (AttackStaticActorPoolId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(AttackStaticActorPoolId);
		}
		if (DefendStaticActorPoolId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DefendStaticActorPoolId);
		}
		if (AttackBatteAssistId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(AttackBatteAssistId);
		}
		if (DefendBatteAssistId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(DefendBatteAssistId);
		}
		if (AttackTeamFormationMin != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(AttackTeamFormationMin);
		}
		if (AttackTeamFormationMax != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(AttackTeamFormationMax);
		}
		if (DefendTeamFormationMin != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(DefendTeamFormationMin);
		}
		if (DefendTeamFormationMax != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(DefendTeamFormationMax);
		}
		AttackTeamFormationGrids_.WriteTo(_1, _repeated_AttackTeamFormationGrids_codec);
		DefendTeamFormationGrids_.WriteTo(_1, _repeated_DefendTeamFormationGrids_codec);
		AttackTeamBanCharList_.WriteTo(_1, _repeated_AttackTeamBanCharList_codec);
		DefendTeamBanCharList_.WriteTo(_1, _repeated_DefendTeamBanCharList_codec);
		CharActorSetups_.WriteTo(_1, _repeated_CharActorSetups_codec);
		FaciliteActorSetups_.WriteTo(_1, _repeated_FaciliteActorSetups_codec);
		GridBuffSetups_.WriteTo(_1, _repeated_GridBuffSetups_codec);
		SceneObjectList_.WriteTo(_1, _repeated_SceneObjectList_codec);
		RefreshGroup_.WriteTo(_1, _repeated_RefreshGroup_codec);
		TriggerActorSetups_.WriteTo(_1, _repeated_TriggerActorSetups_codec);
		TeamAIInfo_.WriteTo(_1, _repeated_TeamAIInfo_codec);
		ChangeTeamIdByPositions_.WriteTo(_1, _repeated_ChangeTeamIdByPositions_codec);
		if (BattleMapId != 0)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteInt32(BattleMapId);
		}
		if (BattleMapZoneIds != 0)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteInt32(BattleMapZoneIds);
		}
		if (DefaultNpcLevel != 0)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteInt32(DefaultNpcLevel);
		}
		if (BattleMapResPath.Length != 0)
		{
			_1.WriteRawTag(154, 2);
			_1.WriteString(BattleMapResPath);
		}
		BattleEventTriggerInfos_.WriteTo(_1, _repeated_BattleEventTriggerInfos_codec);
		BattleAchievementIds_.WriteTo(_1, _repeated_BattleAchievementIds_codec);
		BattleTreasureBoxIds_.WriteTo(_1, _repeated_BattleTreasureBoxIds_codec);
		if (IsNeedStarStat)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteBool(IsNeedStarStat);
		}
		if (StarTurnMax != 0)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteInt32(StarTurnMax);
		}
		if (StarDeadMax != 0)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteInt32(StarDeadMax);
		}
		if (PreBattleSceneId != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(PreBattleSceneId);
		}
		if (PostBattleSceneId != 0)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt32(PostBattleSceneId);
		}
		if (SceneActionGroupId != 0)
		{
			_1.WriteRawTag(224, 2);
			_1.WriteInt32(SceneActionGroupId);
		}
		if (IsCanSkipSceneAction)
		{
			_1.WriteRawTag(232, 2);
			_1.WriteBool(IsCanSkipSceneAction);
		}
		if (SkipMessageID != 0)
		{
			_1.WriteRawTag(240, 2);
			_1.WriteInt32(SkipMessageID);
		}
		CameraVisions_.WriteTo(_1, _repeated_CameraVisions_codec);
		CameraDefaultPosition_.WriteTo(_1, _repeated_CameraDefaultPosition_codec);
		if (IsSkipInit)
		{
			_1.WriteRawTag(136, 3);
			_1.WriteBool(IsSkipInit);
		}
		if (IsSkipBattle)
		{
			_1.WriteRawTag(144, 3);
			_1.WriteBool(IsSkipBattle);
		}
		if (IsHideAutoBattle)
		{
			_1.WriteRawTag(152, 3);
			_1.WriteBool(IsHideAutoBattle);
		}
		if (SceneEclipse != 0)
		{
			_1.WriteRawTag(160, 3);
			_1.WriteInt32(SceneEclipse);
		}
		if (AttackTeamBGM.Length != 0)
		{
			_1.WriteRawTag(170, 3);
			_1.WriteString(AttackTeamBGM);
		}
		if (DefendTeamBGM.Length != 0)
		{
			_1.WriteRawTag(178, 3);
			_1.WriteString(DefendTeamBGM);
		}
		if (FormationBGM.Length != 0)
		{
			_1.WriteRawTag(186, 3);
			_1.WriteString(FormationBGM);
		}
		if (MinMap.Length != 0)
		{
			_1.WriteRawTag(194, 3);
			_1.WriteString(MinMap);
		}
		if (SkipSettlement)
		{
			_1.WriteRawTag(200, 3);
			_1.WriteBool(SkipSettlement);
		}
		if (CanAutoContinue)
		{
			_1.WriteRawTag(208, 3);
			_1.WriteBool(CanAutoContinue);
		}
		CustomLoadingUI_.WriteTo(_1, _repeated_CustomLoadingUI_codec);
		if (HasPveWarFog)
		{
			_1.WriteRawTag(224, 3);
			_1.WriteBool(HasPveWarFog);
		}
		PveWarFogConfig_.WriteTo(_1, _repeated_PveWarFogConfig_codec);
		OnlyForwardBackward_.WriteTo(_1, _repeated_OnlyForwardBackward_codec);
		if (CrushingBlowFlag)
		{
			_1.WriteRawTag(248, 3);
			_1.WriteBool(CrushingBlowFlag);
		}
		if (IsOpenNpcStatistics)
		{
			_1.WriteRawTag(128, 4);
			_1.WriteBool(IsOpenNpcStatistics);
		}
		BattleStatCondIds_.WriteTo(_1, _repeated_BattleStatCondIds_codec);
		if (IsOpenNoviceBuff)
		{
			_1.WriteRawTag(144, 4);
			_1.WriteBool(IsOpenNoviceBuff);
		}
		if (IsFaBaoSkillOpen)
		{
			_1.WriteRawTag(152, 4);
			_1.WriteBool(IsFaBaoSkillOpen);
		}
		if (FaBaoEnergyRecoverCount != 0)
		{
			_1.WriteRawTag(160, 4);
			_1.WriteInt32(FaBaoEnergyRecoverCount);
		}
		if (IsHuanShouOpen)
		{
			_1.WriteRawTag(168, 4);
			_1.WriteBool(IsHuanShouOpen);
		}
		if (AutoBattleType != BattleAutoPlayType.BattleAutoPlayType_Normal)
		{
			_1.WriteRawTag(176, 4);
			_1.WriteEnum((int)AutoBattleType);
		}
		if (CombatSpeedLimit != 0)
		{
			_1.WriteRawTag(184, 4);
			_1.WriteInt32(CombatSpeedLimit);
		}
		if (CombatAniModeLimit != 0)
		{
			_1.WriteRawTag(192, 4);
			_1.WriteInt32(CombatAniModeLimit);
		}
		Maps_.WriteTo(_1, _repeated_Maps_codec);
		if (PostProcessIndex != 0)
		{
			_1.WriteRawTag(208, 4);
			_1.WriteInt32(PostProcessIndex);
		}
		if (BigBloodBossId != 0)
		{
			_1.WriteRawTag(216, 4);
			_1.WriteInt32(BigBloodBossId);
		}
		if (SceneNameStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 4);
			_1.WriteString(SceneNameStrKey);
		}
		if (AttackWinDescStrKey.Length != 0)
		{
			_1.WriteRawTag(234, 4);
			_1.WriteString(AttackWinDescStrKey);
		}
		if (DefendLoseDescStrKey.Length != 0)
		{
			_1.WriteRawTag(242, 4);
			_1.WriteString(DefendLoseDescStrKey);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Strategy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Strategy);
		}
		if (BattleRule != BattleRuleType.BattleRuleType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BattleRule);
		}
		if (TeamActionPriority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamActionPriority);
		}
		if (TurnMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnMax);
		}
		num += AttackFormationCondIds_.CalculateSize(_repeated_AttackFormationCondIds_codec);
		num += DefendFormationCondIds_.CalculateSize(_repeated_DefendFormationCondIds_codec);
		num += AttackWinCondGroupIds_.CalculateSize(_repeated_AttackWinCondGroupIds_codec);
		num += DefendWinCondGroupIds_.CalculateSize(_repeated_DefendWinCondGroupIds_codec);
		if (AttackStaticActorPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackStaticActorPoolId);
		}
		if (DefendStaticActorPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendStaticActorPoolId);
		}
		if (AttackBatteAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackBatteAssistId);
		}
		if (DefendBatteAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendBatteAssistId);
		}
		if (AttackTeamFormationMin != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AttackTeamFormationMin);
		}
		if (AttackTeamFormationMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AttackTeamFormationMax);
		}
		if (DefendTeamFormationMin != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefendTeamFormationMin);
		}
		if (DefendTeamFormationMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefendTeamFormationMax);
		}
		num += AttackTeamFormationGrids_.CalculateSize(_repeated_AttackTeamFormationGrids_codec);
		num += DefendTeamFormationGrids_.CalculateSize(_repeated_DefendTeamFormationGrids_codec);
		num += AttackTeamBanCharList_.CalculateSize(_repeated_AttackTeamBanCharList_codec);
		num += DefendTeamBanCharList_.CalculateSize(_repeated_DefendTeamBanCharList_codec);
		num += CharActorSetups_.CalculateSize(_repeated_CharActorSetups_codec);
		num += FaciliteActorSetups_.CalculateSize(_repeated_FaciliteActorSetups_codec);
		num += GridBuffSetups_.CalculateSize(_repeated_GridBuffSetups_codec);
		num += SceneObjectList_.CalculateSize(_repeated_SceneObjectList_codec);
		num += RefreshGroup_.CalculateSize(_repeated_RefreshGroup_codec);
		num += TriggerActorSetups_.CalculateSize(_repeated_TriggerActorSetups_codec);
		num += TeamAIInfo_.CalculateSize(_repeated_TeamAIInfo_codec);
		num += ChangeTeamIdByPositions_.CalculateSize(_repeated_ChangeTeamIdByPositions_codec);
		if (BattleMapId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleMapId);
		}
		if (BattleMapZoneIds != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleMapZoneIds);
		}
		if (DefaultNpcLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefaultNpcLevel);
		}
		if (BattleMapResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BattleMapResPath);
		}
		num += BattleEventTriggerInfos_.CalculateSize(_repeated_BattleEventTriggerInfos_codec);
		num += BattleAchievementIds_.CalculateSize(_repeated_BattleAchievementIds_codec);
		num += BattleTreasureBoxIds_.CalculateSize(_repeated_BattleTreasureBoxIds_codec);
		if (IsNeedStarStat)
		{
			num += 3;
		}
		if (StarTurnMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StarTurnMax);
		}
		if (StarDeadMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StarDeadMax);
		}
		if (PreBattleSceneId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PreBattleSceneId);
		}
		if (PostBattleSceneId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PostBattleSceneId);
		}
		if (SceneActionGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SceneActionGroupId);
		}
		if (IsCanSkipSceneAction)
		{
			num += 3;
		}
		if (SkipMessageID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkipMessageID);
		}
		num += CameraVisions_.CalculateSize(_repeated_CameraVisions_codec);
		num += CameraDefaultPosition_.CalculateSize(_repeated_CameraDefaultPosition_codec);
		if (IsSkipInit)
		{
			num += 3;
		}
		if (IsSkipBattle)
		{
			num += 3;
		}
		if (IsHideAutoBattle)
		{
			num += 3;
		}
		if (SceneEclipse != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SceneEclipse);
		}
		if (AttackTeamBGM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AttackTeamBGM);
		}
		if (DefendTeamBGM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DefendTeamBGM);
		}
		if (FormationBGM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FormationBGM);
		}
		if (MinMap.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MinMap);
		}
		if (SkipSettlement)
		{
			num += 3;
		}
		if (CanAutoContinue)
		{
			num += 3;
		}
		num += CustomLoadingUI_.CalculateSize(_repeated_CustomLoadingUI_codec);
		if (HasPveWarFog)
		{
			num += 3;
		}
		num += PveWarFogConfig_.CalculateSize(_repeated_PveWarFogConfig_codec);
		num += OnlyForwardBackward_.CalculateSize(_repeated_OnlyForwardBackward_codec);
		if (CrushingBlowFlag)
		{
			num += 3;
		}
		if (IsOpenNpcStatistics)
		{
			num += 3;
		}
		num += BattleStatCondIds_.CalculateSize(_repeated_BattleStatCondIds_codec);
		if (IsOpenNoviceBuff)
		{
			num += 3;
		}
		if (IsFaBaoSkillOpen)
		{
			num += 3;
		}
		if (FaBaoEnergyRecoverCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FaBaoEnergyRecoverCount);
		}
		if (IsHuanShouOpen)
		{
			num += 3;
		}
		if (AutoBattleType != BattleAutoPlayType.BattleAutoPlayType_Normal)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)AutoBattleType);
		}
		if (CombatSpeedLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CombatSpeedLimit);
		}
		if (CombatAniModeLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CombatAniModeLimit);
		}
		num += Maps_.CalculateSize(_repeated_Maps_codec);
		if (PostProcessIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PostProcessIndex);
		}
		if (BigBloodBossId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BigBloodBossId);
		}
		if (SceneNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SceneNameStrKey);
		}
		if (AttackWinDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AttackWinDescStrKey);
		}
		if (DefendLoseDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DefendLoseDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.Strategy != 0)
		{
			Strategy = _1.Strategy;
		}
		if (_1.BattleRule != BattleRuleType.BattleRuleType_Normal)
		{
			BattleRule = _1.BattleRule;
		}
		if (_1.TeamActionPriority != 0)
		{
			TeamActionPriority = _1.TeamActionPriority;
		}
		if (_1.TurnMax != 0)
		{
			TurnMax = _1.TurnMax;
		}
		if (AttackFormationCondIds_ == CommonFields.DefaultInts)
		{
			AttackFormationCondIds_ = CommonFields.TempInts;
			AttackFormationCondIds_.Add(_1.AttackFormationCondIds_);
			if (AttackFormationCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackFormationCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackFormationCondIds_.Add(_1.AttackFormationCondIds_);
		}
		if (DefendFormationCondIds_ == CommonFields.DefaultInts)
		{
			DefendFormationCondIds_ = CommonFields.TempInts;
			DefendFormationCondIds_.Add(_1.DefendFormationCondIds_);
			if (DefendFormationCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendFormationCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendFormationCondIds_.Add(_1.DefendFormationCondIds_);
		}
		if (AttackWinCondGroupIds_ == CommonFields.DefaultInts)
		{
			AttackWinCondGroupIds_ = CommonFields.TempInts;
			AttackWinCondGroupIds_.Add(_1.AttackWinCondGroupIds_);
			if (AttackWinCondGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackWinCondGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackWinCondGroupIds_.Add(_1.AttackWinCondGroupIds_);
		}
		if (DefendWinCondGroupIds_ == CommonFields.DefaultInts)
		{
			DefendWinCondGroupIds_ = CommonFields.TempInts;
			DefendWinCondGroupIds_.Add(_1.DefendWinCondGroupIds_);
			if (DefendWinCondGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendWinCondGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendWinCondGroupIds_.Add(_1.DefendWinCondGroupIds_);
		}
		if (_1.AttackStaticActorPoolId != 0)
		{
			AttackStaticActorPoolId = _1.AttackStaticActorPoolId;
		}
		if (_1.DefendStaticActorPoolId != 0)
		{
			DefendStaticActorPoolId = _1.DefendStaticActorPoolId;
		}
		if (_1.AttackBatteAssistId != 0)
		{
			AttackBatteAssistId = _1.AttackBatteAssistId;
		}
		if (_1.DefendBatteAssistId != 0)
		{
			DefendBatteAssistId = _1.DefendBatteAssistId;
		}
		if (_1.AttackTeamFormationMin != 0)
		{
			AttackTeamFormationMin = _1.AttackTeamFormationMin;
		}
		if (_1.AttackTeamFormationMax != 0)
		{
			AttackTeamFormationMax = _1.AttackTeamFormationMax;
		}
		if (_1.DefendTeamFormationMin != 0)
		{
			DefendTeamFormationMin = _1.DefendTeamFormationMin;
		}
		if (_1.DefendTeamFormationMax != 0)
		{
			DefendTeamFormationMax = _1.DefendTeamFormationMax;
		}
		if (AttackTeamFormationGrids_ == CommonFields.DefaultConfActorPoses)
		{
			AttackTeamFormationGrids_ = CommonFields.TempConfActorPoses;
			AttackTeamFormationGrids_.Add(_1.AttackTeamFormationGrids_);
			if (AttackTeamFormationGrids_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				AttackTeamFormationGrids_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			AttackTeamFormationGrids_.Add(_1.AttackTeamFormationGrids_);
		}
		if (DefendTeamFormationGrids_ == CommonFields.DefaultConfActorPoses)
		{
			DefendTeamFormationGrids_ = CommonFields.TempConfActorPoses;
			DefendTeamFormationGrids_.Add(_1.DefendTeamFormationGrids_);
			if (DefendTeamFormationGrids_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				DefendTeamFormationGrids_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			DefendTeamFormationGrids_.Add(_1.DefendTeamFormationGrids_);
		}
		if (AttackTeamBanCharList_ == CommonFields.DefaultInts)
		{
			AttackTeamBanCharList_ = CommonFields.TempInts;
			AttackTeamBanCharList_.Add(_1.AttackTeamBanCharList_);
			if (AttackTeamBanCharList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackTeamBanCharList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackTeamBanCharList_.Add(_1.AttackTeamBanCharList_);
		}
		if (DefendTeamBanCharList_ == CommonFields.DefaultInts)
		{
			DefendTeamBanCharList_ = CommonFields.TempInts;
			DefendTeamBanCharList_.Add(_1.DefendTeamBanCharList_);
			if (DefendTeamBanCharList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendTeamBanCharList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendTeamBanCharList_.Add(_1.DefendTeamBanCharList_);
		}
		if (CharActorSetups_ == CommonFields.DefaultBattleSceneActorSetupInfos)
		{
			CharActorSetups_ = CommonFields.TempBattleSceneActorSetupInfos;
			CharActorSetups_.Add(_1.CharActorSetups_);
			if (CharActorSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneActorSetupInfos = new RepeatedField<BattleSceneActorSetupInfo>();
			}
			else
			{
				CharActorSetups_ = CommonFields.DefaultBattleSceneActorSetupInfos;
			}
		}
		else
		{
			CharActorSetups_.Add(_1.CharActorSetups_);
		}
		if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
		{
			FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
			FaciliteActorSetups_.Add(_1.FaciliteActorSetups_);
			if (FaciliteActorSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();
			}
			else
			{
				FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;
			}
		}
		else
		{
			FaciliteActorSetups_.Add(_1.FaciliteActorSetups_);
		}
		if (GridBuffSetups_ == CommonFields.DefaultBattleSceneGridBuffSetupInfos)
		{
			GridBuffSetups_ = CommonFields.TempBattleSceneGridBuffSetupInfos;
			GridBuffSetups_.Add(_1.GridBuffSetups_);
			if (GridBuffSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneGridBuffSetupInfos = new RepeatedField<BattleSceneGridBuffSetupInfo>();
			}
			else
			{
				GridBuffSetups_ = CommonFields.DefaultBattleSceneGridBuffSetupInfos;
			}
		}
		else
		{
			GridBuffSetups_.Add(_1.GridBuffSetups_);
		}
		if (SceneObjectList_ == CommonFields.DefaultBattleSceneObjectInfos)
		{
			SceneObjectList_ = CommonFields.TempBattleSceneObjectInfos;
			SceneObjectList_.Add(_1.SceneObjectList_);
			if (SceneObjectList_.Count != 0)
			{
				CommonFields.TempBattleSceneObjectInfos = new RepeatedField<BattleSceneObjectInfo>();
			}
			else
			{
				SceneObjectList_ = CommonFields.DefaultBattleSceneObjectInfos;
			}
		}
		else
		{
			SceneObjectList_.Add(_1.SceneObjectList_);
		}
		if (RefreshGroup_ == CommonFields.DefaultInts)
		{
			RefreshGroup_ = CommonFields.TempInts;
			RefreshGroup_.Add(_1.RefreshGroup_);
			if (RefreshGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RefreshGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RefreshGroup_.Add(_1.RefreshGroup_);
		}
		if (TriggerActorSetups_ == CommonFields.DefaultBattleSceneTriggerActorSetupInfos)
		{
			TriggerActorSetups_ = CommonFields.TempBattleSceneTriggerActorSetupInfos;
			TriggerActorSetups_.Add(_1.TriggerActorSetups_);
			if (TriggerActorSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneTriggerActorSetupInfos = new RepeatedField<BattleSceneTriggerActorSetupInfo>();
			}
			else
			{
				TriggerActorSetups_ = CommonFields.DefaultBattleSceneTriggerActorSetupInfos;
			}
		}
		else
		{
			TriggerActorSetups_.Add(_1.TriggerActorSetups_);
		}
		if (TeamAIInfo_ == CommonFields.DefaultTeamAIInfos)
		{
			TeamAIInfo_ = CommonFields.TempTeamAIInfos;
			TeamAIInfo_.Add(_1.TeamAIInfo_);
			if (TeamAIInfo_.Count != 0)
			{
				CommonFields.TempTeamAIInfos = new RepeatedField<TeamAIInfo>();
			}
			else
			{
				TeamAIInfo_ = CommonFields.DefaultTeamAIInfos;
			}
		}
		else
		{
			TeamAIInfo_.Add(_1.TeamAIInfo_);
		}
		if (ChangeTeamIdByPositions_ == CommonFields.DefaultChangeTeamIdByPositionInfos)
		{
			ChangeTeamIdByPositions_ = CommonFields.TempChangeTeamIdByPositionInfos;
			ChangeTeamIdByPositions_.Add(_1.ChangeTeamIdByPositions_);
			if (ChangeTeamIdByPositions_.Count != 0)
			{
				CommonFields.TempChangeTeamIdByPositionInfos = new RepeatedField<ChangeTeamIdByPositionInfo>();
			}
			else
			{
				ChangeTeamIdByPositions_ = CommonFields.DefaultChangeTeamIdByPositionInfos;
			}
		}
		else
		{
			ChangeTeamIdByPositions_.Add(_1.ChangeTeamIdByPositions_);
		}
		if (_1.BattleMapId != 0)
		{
			BattleMapId = _1.BattleMapId;
		}
		if (_1.BattleMapZoneIds != 0)
		{
			BattleMapZoneIds = _1.BattleMapZoneIds;
		}
		if (_1.DefaultNpcLevel != 0)
		{
			DefaultNpcLevel = _1.DefaultNpcLevel;
		}
		if (_1.BattleMapResPath.Length != 0)
		{
			BattleMapResPath = _1.BattleMapResPath;
		}
		if (BattleEventTriggerInfos_ == CommonFields.DefaultInts)
		{
			BattleEventTriggerInfos_ = CommonFields.TempInts;
			BattleEventTriggerInfos_.Add(_1.BattleEventTriggerInfos_);
			if (BattleEventTriggerInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleEventTriggerInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleEventTriggerInfos_.Add(_1.BattleEventTriggerInfos_);
		}
		if (BattleAchievementIds_ == CommonFields.DefaultInts)
		{
			BattleAchievementIds_ = CommonFields.TempInts;
			BattleAchievementIds_.Add(_1.BattleAchievementIds_);
			if (BattleAchievementIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleAchievementIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleAchievementIds_.Add(_1.BattleAchievementIds_);
		}
		if (BattleTreasureBoxIds_ == CommonFields.DefaultInts)
		{
			BattleTreasureBoxIds_ = CommonFields.TempInts;
			BattleTreasureBoxIds_.Add(_1.BattleTreasureBoxIds_);
			if (BattleTreasureBoxIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleTreasureBoxIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleTreasureBoxIds_.Add(_1.BattleTreasureBoxIds_);
		}
		if (_1.IsNeedStarStat)
		{
			IsNeedStarStat = _1.IsNeedStarStat;
		}
		if (_1.StarTurnMax != 0)
		{
			StarTurnMax = _1.StarTurnMax;
		}
		if (_1.StarDeadMax != 0)
		{
			StarDeadMax = _1.StarDeadMax;
		}
		if (_1.PreBattleSceneId != 0)
		{
			PreBattleSceneId = _1.PreBattleSceneId;
		}
		if (_1.PostBattleSceneId != 0)
		{
			PostBattleSceneId = _1.PostBattleSceneId;
		}
		if (_1.SceneActionGroupId != 0)
		{
			SceneActionGroupId = _1.SceneActionGroupId;
		}
		if (_1.IsCanSkipSceneAction)
		{
			IsCanSkipSceneAction = _1.IsCanSkipSceneAction;
		}
		if (_1.SkipMessageID != 0)
		{
			SkipMessageID = _1.SkipMessageID;
		}
		if (CameraVisions_ == CommonFields.DefaultInts)
		{
			CameraVisions_ = CommonFields.TempInts;
			CameraVisions_.Add(_1.CameraVisions_);
			if (CameraVisions_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CameraVisions_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CameraVisions_.Add(_1.CameraVisions_);
		}
		if (CameraDefaultPosition_ == CommonFields.DefaultInts)
		{
			CameraDefaultPosition_ = CommonFields.TempInts;
			CameraDefaultPosition_.Add(_1.CameraDefaultPosition_);
			if (CameraDefaultPosition_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CameraDefaultPosition_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CameraDefaultPosition_.Add(_1.CameraDefaultPosition_);
		}
		if (_1.IsSkipInit)
		{
			IsSkipInit = _1.IsSkipInit;
		}
		if (_1.IsSkipBattle)
		{
			IsSkipBattle = _1.IsSkipBattle;
		}
		if (_1.IsHideAutoBattle)
		{
			IsHideAutoBattle = _1.IsHideAutoBattle;
		}
		if (_1.SceneEclipse != 0)
		{
			SceneEclipse = _1.SceneEclipse;
		}
		if (_1.AttackTeamBGM.Length != 0)
		{
			AttackTeamBGM = _1.AttackTeamBGM;
		}
		if (_1.DefendTeamBGM.Length != 0)
		{
			DefendTeamBGM = _1.DefendTeamBGM;
		}
		if (_1.FormationBGM.Length != 0)
		{
			FormationBGM = _1.FormationBGM;
		}
		if (_1.MinMap.Length != 0)
		{
			MinMap = _1.MinMap;
		}
		if (_1.SkipSettlement)
		{
			SkipSettlement = _1.SkipSettlement;
		}
		if (_1.CanAutoContinue)
		{
			CanAutoContinue = _1.CanAutoContinue;
		}
		if (CustomLoadingUI_ == CommonFields.DefaultInts)
		{
			CustomLoadingUI_ = CommonFields.TempInts;
			CustomLoadingUI_.Add(_1.CustomLoadingUI_);
			if (CustomLoadingUI_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CustomLoadingUI_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CustomLoadingUI_.Add(_1.CustomLoadingUI_);
		}
		if (_1.HasPveWarFog)
		{
			HasPveWarFog = _1.HasPveWarFog;
		}
		if (PveWarFogConfig_ == CommonFields.DefaultInts)
		{
			PveWarFogConfig_ = CommonFields.TempInts;
			PveWarFogConfig_.Add(_1.PveWarFogConfig_);
			if (PveWarFogConfig_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PveWarFogConfig_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PveWarFogConfig_.Add(_1.PveWarFogConfig_);
		}
		if (OnlyForwardBackward_ == CommonFields.DefaultInts)
		{
			OnlyForwardBackward_ = CommonFields.TempInts;
			OnlyForwardBackward_.Add(_1.OnlyForwardBackward_);
			if (OnlyForwardBackward_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OnlyForwardBackward_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OnlyForwardBackward_.Add(_1.OnlyForwardBackward_);
		}
		if (_1.CrushingBlowFlag)
		{
			CrushingBlowFlag = _1.CrushingBlowFlag;
		}
		if (_1.IsOpenNpcStatistics)
		{
			IsOpenNpcStatistics = _1.IsOpenNpcStatistics;
		}
		if (BattleStatCondIds_ == CommonFields.DefaultInts)
		{
			BattleStatCondIds_ = CommonFields.TempInts;
			BattleStatCondIds_.Add(_1.BattleStatCondIds_);
			if (BattleStatCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleStatCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleStatCondIds_.Add(_1.BattleStatCondIds_);
		}
		if (_1.IsOpenNoviceBuff)
		{
			IsOpenNoviceBuff = _1.IsOpenNoviceBuff;
		}
		if (_1.IsFaBaoSkillOpen)
		{
			IsFaBaoSkillOpen = _1.IsFaBaoSkillOpen;
		}
		if (_1.FaBaoEnergyRecoverCount != 0)
		{
			FaBaoEnergyRecoverCount = _1.FaBaoEnergyRecoverCount;
		}
		if (_1.IsHuanShouOpen)
		{
			IsHuanShouOpen = _1.IsHuanShouOpen;
		}
		if (_1.AutoBattleType != BattleAutoPlayType.BattleAutoPlayType_Normal)
		{
			AutoBattleType = _1.AutoBattleType;
		}
		if (_1.CombatSpeedLimit != 0)
		{
			CombatSpeedLimit = _1.CombatSpeedLimit;
		}
		if (_1.CombatAniModeLimit != 0)
		{
			CombatAniModeLimit = _1.CombatAniModeLimit;
		}
		if (Maps_ == CommonFields.DefaultInts)
		{
			Maps_ = CommonFields.TempInts;
			Maps_.Add(_1.Maps_);
			if (Maps_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Maps_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Maps_.Add(_1.Maps_);
		}
		if (_1.PostProcessIndex != 0)
		{
			PostProcessIndex = _1.PostProcessIndex;
		}
		if (_1.BigBloodBossId != 0)
		{
			BigBloodBossId = _1.BigBloodBossId;
		}
		if (_1.SceneNameStrKey.Length != 0)
		{
			SceneNameStrKey = _1.SceneNameStrKey;
		}
		if (_1.AttackWinDescStrKey.Length != 0)
		{
			AttackWinDescStrKey = _1.AttackWinDescStrKey;
		}
		if (_1.DefendLoseDescStrKey.Length != 0)
		{
			DefendLoseDescStrKey = _1.DefendLoseDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				Strategy = _1.ReadInt32();
				break;
			case 40u:
				BattleRule_ = (BattleRuleType)_1.ReadEnum();
				break;
			case 48u:
				TeamActionPriority = _1.ReadInt32();
				break;
			case 56u:
				TurnMax = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (AttackFormationCondIds_ == CommonFields.DefaultInts)
				{
					AttackFormationCondIds_ = CommonFields.TempInts;
					AttackFormationCondIds_.AddEntriesFrom(_1, _repeated_AttackFormationCondIds_codec);
					if (AttackFormationCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackFormationCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackFormationCondIds_.AddEntriesFrom(_1, _repeated_AttackFormationCondIds_codec);
				}
				break;
			case 72u:
			case 74u:
				if (DefendFormationCondIds_ == CommonFields.DefaultInts)
				{
					DefendFormationCondIds_ = CommonFields.TempInts;
					DefendFormationCondIds_.AddEntriesFrom(_1, _repeated_DefendFormationCondIds_codec);
					if (DefendFormationCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendFormationCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendFormationCondIds_.AddEntriesFrom(_1, _repeated_DefendFormationCondIds_codec);
				}
				break;
			case 80u:
			case 82u:
				if (AttackWinCondGroupIds_ == CommonFields.DefaultInts)
				{
					AttackWinCondGroupIds_ = CommonFields.TempInts;
					AttackWinCondGroupIds_.AddEntriesFrom(_1, _repeated_AttackWinCondGroupIds_codec);
					if (AttackWinCondGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackWinCondGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackWinCondGroupIds_.AddEntriesFrom(_1, _repeated_AttackWinCondGroupIds_codec);
				}
				break;
			case 88u:
			case 90u:
				if (DefendWinCondGroupIds_ == CommonFields.DefaultInts)
				{
					DefendWinCondGroupIds_ = CommonFields.TempInts;
					DefendWinCondGroupIds_.AddEntriesFrom(_1, _repeated_DefendWinCondGroupIds_codec);
					if (DefendWinCondGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendWinCondGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendWinCondGroupIds_.AddEntriesFrom(_1, _repeated_DefendWinCondGroupIds_codec);
				}
				break;
			case 96u:
				AttackStaticActorPoolId = _1.ReadInt32();
				break;
			case 104u:
				DefendStaticActorPoolId = _1.ReadInt32();
				break;
			case 112u:
				AttackBatteAssistId = _1.ReadInt32();
				break;
			case 120u:
				DefendBatteAssistId = _1.ReadInt32();
				break;
			case 128u:
				AttackTeamFormationMin = _1.ReadInt32();
				break;
			case 136u:
				AttackTeamFormationMax = _1.ReadInt32();
				break;
			case 144u:
				DefendTeamFormationMin = _1.ReadInt32();
				break;
			case 152u:
				DefendTeamFormationMax = _1.ReadInt32();
				break;
			case 162u:
				if (AttackTeamFormationGrids_ == CommonFields.DefaultConfActorPoses)
				{
					AttackTeamFormationGrids_ = CommonFields.TempConfActorPoses;
					AttackTeamFormationGrids_.AddEntriesFrom(_1, _repeated_AttackTeamFormationGrids_codec);
					if (AttackTeamFormationGrids_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						AttackTeamFormationGrids_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					AttackTeamFormationGrids_.AddEntriesFrom(_1, _repeated_AttackTeamFormationGrids_codec);
				}
				break;
			case 170u:
				if (DefendTeamFormationGrids_ == CommonFields.DefaultConfActorPoses)
				{
					DefendTeamFormationGrids_ = CommonFields.TempConfActorPoses;
					DefendTeamFormationGrids_.AddEntriesFrom(_1, _repeated_DefendTeamFormationGrids_codec);
					if (DefendTeamFormationGrids_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						DefendTeamFormationGrids_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					DefendTeamFormationGrids_.AddEntriesFrom(_1, _repeated_DefendTeamFormationGrids_codec);
				}
				break;
			case 176u:
			case 178u:
				if (AttackTeamBanCharList_ == CommonFields.DefaultInts)
				{
					AttackTeamBanCharList_ = CommonFields.TempInts;
					AttackTeamBanCharList_.AddEntriesFrom(_1, _repeated_AttackTeamBanCharList_codec);
					if (AttackTeamBanCharList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackTeamBanCharList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackTeamBanCharList_.AddEntriesFrom(_1, _repeated_AttackTeamBanCharList_codec);
				}
				break;
			case 184u:
			case 186u:
				if (DefendTeamBanCharList_ == CommonFields.DefaultInts)
				{
					DefendTeamBanCharList_ = CommonFields.TempInts;
					DefendTeamBanCharList_.AddEntriesFrom(_1, _repeated_DefendTeamBanCharList_codec);
					if (DefendTeamBanCharList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendTeamBanCharList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendTeamBanCharList_.AddEntriesFrom(_1, _repeated_DefendTeamBanCharList_codec);
				}
				break;
			case 194u:
				if (CharActorSetups_ == CommonFields.DefaultBattleSceneActorSetupInfos)
				{
					CharActorSetups_ = CommonFields.TempBattleSceneActorSetupInfos;
					CharActorSetups_.AddEntriesFrom(_1, _repeated_CharActorSetups_codec);
					if (CharActorSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneActorSetupInfos = new RepeatedField<BattleSceneActorSetupInfo>();
					}
					else
					{
						CharActorSetups_ = CommonFields.DefaultBattleSceneActorSetupInfos;
					}
				}
				else
				{
					CharActorSetups_.AddEntriesFrom(_1, _repeated_CharActorSetups_codec);
				}
				break;
			case 202u:
				if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
				{
					FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
					FaciliteActorSetups_.AddEntriesFrom(_1, _repeated_FaciliteActorSetups_codec);
					if (FaciliteActorSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();
					}
					else
					{
						FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;
					}
				}
				else
				{
					FaciliteActorSetups_.AddEntriesFrom(_1, _repeated_FaciliteActorSetups_codec);
				}
				break;
			case 210u:
				if (GridBuffSetups_ == CommonFields.DefaultBattleSceneGridBuffSetupInfos)
				{
					GridBuffSetups_ = CommonFields.TempBattleSceneGridBuffSetupInfos;
					GridBuffSetups_.AddEntriesFrom(_1, _repeated_GridBuffSetups_codec);
					if (GridBuffSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneGridBuffSetupInfos = new RepeatedField<BattleSceneGridBuffSetupInfo>();
					}
					else
					{
						GridBuffSetups_ = CommonFields.DefaultBattleSceneGridBuffSetupInfos;
					}
				}
				else
				{
					GridBuffSetups_.AddEntriesFrom(_1, _repeated_GridBuffSetups_codec);
				}
				break;
			case 218u:
				if (SceneObjectList_ == CommonFields.DefaultBattleSceneObjectInfos)
				{
					SceneObjectList_ = CommonFields.TempBattleSceneObjectInfos;
					SceneObjectList_.AddEntriesFrom(_1, _repeated_SceneObjectList_codec);
					if (SceneObjectList_.Count != 0)
					{
						CommonFields.TempBattleSceneObjectInfos = new RepeatedField<BattleSceneObjectInfo>();
					}
					else
					{
						SceneObjectList_ = CommonFields.DefaultBattleSceneObjectInfos;
					}
				}
				else
				{
					SceneObjectList_.AddEntriesFrom(_1, _repeated_SceneObjectList_codec);
				}
				break;
			case 224u:
			case 226u:
				if (RefreshGroup_ == CommonFields.DefaultInts)
				{
					RefreshGroup_ = CommonFields.TempInts;
					RefreshGroup_.AddEntriesFrom(_1, _repeated_RefreshGroup_codec);
					if (RefreshGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RefreshGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RefreshGroup_.AddEntriesFrom(_1, _repeated_RefreshGroup_codec);
				}
				break;
			case 234u:
				if (TriggerActorSetups_ == CommonFields.DefaultBattleSceneTriggerActorSetupInfos)
				{
					TriggerActorSetups_ = CommonFields.TempBattleSceneTriggerActorSetupInfos;
					TriggerActorSetups_.AddEntriesFrom(_1, _repeated_TriggerActorSetups_codec);
					if (TriggerActorSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneTriggerActorSetupInfos = new RepeatedField<BattleSceneTriggerActorSetupInfo>();
					}
					else
					{
						TriggerActorSetups_ = CommonFields.DefaultBattleSceneTriggerActorSetupInfos;
					}
				}
				else
				{
					TriggerActorSetups_.AddEntriesFrom(_1, _repeated_TriggerActorSetups_codec);
				}
				break;
			case 242u:
				if (TeamAIInfo_ == CommonFields.DefaultTeamAIInfos)
				{
					TeamAIInfo_ = CommonFields.TempTeamAIInfos;
					TeamAIInfo_.AddEntriesFrom(_1, _repeated_TeamAIInfo_codec);
					if (TeamAIInfo_.Count != 0)
					{
						CommonFields.TempTeamAIInfos = new RepeatedField<TeamAIInfo>();
					}
					else
					{
						TeamAIInfo_ = CommonFields.DefaultTeamAIInfos;
					}
				}
				else
				{
					TeamAIInfo_.AddEntriesFrom(_1, _repeated_TeamAIInfo_codec);
				}
				break;
			case 250u:
				if (ChangeTeamIdByPositions_ == CommonFields.DefaultChangeTeamIdByPositionInfos)
				{
					ChangeTeamIdByPositions_ = CommonFields.TempChangeTeamIdByPositionInfos;
					ChangeTeamIdByPositions_.AddEntriesFrom(_1, _repeated_ChangeTeamIdByPositions_codec);
					if (ChangeTeamIdByPositions_.Count != 0)
					{
						CommonFields.TempChangeTeamIdByPositionInfos = new RepeatedField<ChangeTeamIdByPositionInfo>();
					}
					else
					{
						ChangeTeamIdByPositions_ = CommonFields.DefaultChangeTeamIdByPositionInfos;
					}
				}
				else
				{
					ChangeTeamIdByPositions_.AddEntriesFrom(_1, _repeated_ChangeTeamIdByPositions_codec);
				}
				break;
			case 256u:
				BattleMapId = _1.ReadInt32();
				break;
			case 264u:
				BattleMapZoneIds = _1.ReadInt32();
				break;
			case 272u:
				DefaultNpcLevel = _1.ReadInt32();
				break;
			case 282u:
				BattleMapResPath = string.Intern(_1.ReadString());
				break;
			case 288u:
			case 290u:
				if (BattleEventTriggerInfos_ == CommonFields.DefaultInts)
				{
					BattleEventTriggerInfos_ = CommonFields.TempInts;
					BattleEventTriggerInfos_.AddEntriesFrom(_1, _repeated_BattleEventTriggerInfos_codec);
					if (BattleEventTriggerInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleEventTriggerInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleEventTriggerInfos_.AddEntriesFrom(_1, _repeated_BattleEventTriggerInfos_codec);
				}
				break;
			case 296u:
			case 298u:
				if (BattleAchievementIds_ == CommonFields.DefaultInts)
				{
					BattleAchievementIds_ = CommonFields.TempInts;
					BattleAchievementIds_.AddEntriesFrom(_1, _repeated_BattleAchievementIds_codec);
					if (BattleAchievementIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleAchievementIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleAchievementIds_.AddEntriesFrom(_1, _repeated_BattleAchievementIds_codec);
				}
				break;
			case 304u:
			case 306u:
				if (BattleTreasureBoxIds_ == CommonFields.DefaultInts)
				{
					BattleTreasureBoxIds_ = CommonFields.TempInts;
					BattleTreasureBoxIds_.AddEntriesFrom(_1, _repeated_BattleTreasureBoxIds_codec);
					if (BattleTreasureBoxIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleTreasureBoxIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleTreasureBoxIds_.AddEntriesFrom(_1, _repeated_BattleTreasureBoxIds_codec);
				}
				break;
			case 312u:
				IsNeedStarStat = _1.ReadBool();
				break;
			case 320u:
				StarTurnMax = _1.ReadInt32();
				break;
			case 328u:
				StarDeadMax = _1.ReadInt32();
				break;
			case 336u:
				PreBattleSceneId = _1.ReadInt32();
				break;
			case 344u:
				PostBattleSceneId = _1.ReadInt32();
				break;
			case 352u:
				SceneActionGroupId = _1.ReadInt32();
				break;
			case 360u:
				IsCanSkipSceneAction = _1.ReadBool();
				break;
			case 368u:
				SkipMessageID = _1.ReadInt32();
				break;
			case 376u:
			case 378u:
				if (CameraVisions_ == CommonFields.DefaultInts)
				{
					CameraVisions_ = CommonFields.TempInts;
					CameraVisions_.AddEntriesFrom(_1, _repeated_CameraVisions_codec);
					if (CameraVisions_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CameraVisions_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CameraVisions_.AddEntriesFrom(_1, _repeated_CameraVisions_codec);
				}
				break;
			case 384u:
			case 386u:
				if (CameraDefaultPosition_ == CommonFields.DefaultInts)
				{
					CameraDefaultPosition_ = CommonFields.TempInts;
					CameraDefaultPosition_.AddEntriesFrom(_1, _repeated_CameraDefaultPosition_codec);
					if (CameraDefaultPosition_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CameraDefaultPosition_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CameraDefaultPosition_.AddEntriesFrom(_1, _repeated_CameraDefaultPosition_codec);
				}
				break;
			case 392u:
				IsSkipInit = _1.ReadBool();
				break;
			case 400u:
				IsSkipBattle = _1.ReadBool();
				break;
			case 408u:
				IsHideAutoBattle = _1.ReadBool();
				break;
			case 416u:
				SceneEclipse = _1.ReadInt32();
				break;
			case 426u:
				AttackTeamBGM = string.Intern(_1.ReadString());
				break;
			case 434u:
				DefendTeamBGM = string.Intern(_1.ReadString());
				break;
			case 442u:
				FormationBGM = string.Intern(_1.ReadString());
				break;
			case 450u:
				MinMap = string.Intern(_1.ReadString());
				break;
			case 456u:
				SkipSettlement = _1.ReadBool();
				break;
			case 464u:
				CanAutoContinue = _1.ReadBool();
				break;
			case 472u:
			case 474u:
				if (CustomLoadingUI_ == CommonFields.DefaultInts)
				{
					CustomLoadingUI_ = CommonFields.TempInts;
					CustomLoadingUI_.AddEntriesFrom(_1, _repeated_CustomLoadingUI_codec);
					if (CustomLoadingUI_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CustomLoadingUI_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CustomLoadingUI_.AddEntriesFrom(_1, _repeated_CustomLoadingUI_codec);
				}
				break;
			case 480u:
				HasPveWarFog = _1.ReadBool();
				break;
			case 488u:
			case 490u:
				if (PveWarFogConfig_ == CommonFields.DefaultInts)
				{
					PveWarFogConfig_ = CommonFields.TempInts;
					PveWarFogConfig_.AddEntriesFrom(_1, _repeated_PveWarFogConfig_codec);
					if (PveWarFogConfig_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PveWarFogConfig_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PveWarFogConfig_.AddEntriesFrom(_1, _repeated_PveWarFogConfig_codec);
				}
				break;
			case 496u:
			case 498u:
				if (OnlyForwardBackward_ == CommonFields.DefaultInts)
				{
					OnlyForwardBackward_ = CommonFields.TempInts;
					OnlyForwardBackward_.AddEntriesFrom(_1, _repeated_OnlyForwardBackward_codec);
					if (OnlyForwardBackward_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OnlyForwardBackward_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OnlyForwardBackward_.AddEntriesFrom(_1, _repeated_OnlyForwardBackward_codec);
				}
				break;
			case 504u:
				CrushingBlowFlag = _1.ReadBool();
				break;
			case 512u:
				IsOpenNpcStatistics = _1.ReadBool();
				break;
			case 520u:
			case 522u:
				if (BattleStatCondIds_ == CommonFields.DefaultInts)
				{
					BattleStatCondIds_ = CommonFields.TempInts;
					BattleStatCondIds_.AddEntriesFrom(_1, _repeated_BattleStatCondIds_codec);
					if (BattleStatCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleStatCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleStatCondIds_.AddEntriesFrom(_1, _repeated_BattleStatCondIds_codec);
				}
				break;
			case 528u:
				IsOpenNoviceBuff = _1.ReadBool();
				break;
			case 536u:
				IsFaBaoSkillOpen = _1.ReadBool();
				break;
			case 544u:
				FaBaoEnergyRecoverCount = _1.ReadInt32();
				break;
			case 552u:
				IsHuanShouOpen = _1.ReadBool();
				break;
			case 560u:
				AutoBattleType_ = (BattleAutoPlayType)_1.ReadEnum();
				break;
			case 568u:
				CombatSpeedLimit = _1.ReadInt32();
				break;
			case 576u:
				CombatAniModeLimit = _1.ReadInt32();
				break;
			case 584u:
			case 586u:
				if (Maps_ == CommonFields.DefaultInts)
				{
					Maps_ = CommonFields.TempInts;
					Maps_.AddEntriesFrom(_1, _repeated_Maps_codec);
					if (Maps_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Maps_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Maps_.AddEntriesFrom(_1, _repeated_Maps_codec);
				}
				break;
			case 592u:
				PostProcessIndex = _1.ReadInt32();
				break;
			case 600u:
				BigBloodBossId = _1.ReadInt32();
				break;
			case 610u:
				SceneNameStrKey = string.Intern(_1.ReadString());
				break;
			case 618u:
				AttackWinDescStrKey = string.Intern(_1.ReadString());
				break;
			case 626u:
				DefendLoseDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}

	public Grid2D GetAttackBattleCampCameraDefaultPos()
	{
		Grid2D result;
		if (CameraDefaultPosition.Count >= 2)
		{
			result = new Grid2D(CameraDefaultPosition.get_Item(0), CameraDefaultPosition.get_Item(1));
		}
		else
		{
			if (AttackTeamFormationGrids.Count <= 0)
			{
				return Grid2D.Null;
			}
			ConfActorPose attackSetupPositionByIndex = GetAttackSetupPositionByIndex(0);
			result = new Grid2D(attackSetupPositionByIndex.X, attackSetupPositionByIndex.Y);
		}
		return result;
	}

	public Grid2D GetDefendBattleCampCameraDefaultPos()
	{
		Grid2D result;
		if (CameraDefaultPosition.Count >= 4)
		{
			result = new Grid2D(CameraDefaultPosition.get_Item(2), CameraDefaultPosition.get_Item(3));
		}
		else
		{
			if (DefendTeamFormationGrids.Count <= 0)
			{
				return GetAttackBattleCampCameraDefaultPos();
			}
			ConfActorPose defendSetupPositionByIndex = GetDefendSetupPositionByIndex(0);
			result = new Grid2D(defendSetupPositionByIndex.X, defendSetupPositionByIndex.Y);
		}
		return result;
	}
}
