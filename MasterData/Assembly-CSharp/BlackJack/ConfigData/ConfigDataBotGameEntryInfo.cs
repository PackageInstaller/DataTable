using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameEntryInfo : IMessage<ConfigDataBotGameEntryInfo>, IMessage, IEquatable<ConfigDataBotGameEntryInfo>, IDeepCloneable<ConfigDataBotGameEntryInfo>
{
	private static readonly MessageParser<ConfigDataBotGameEntryInfo> _parser = new MessageParser<ConfigDataBotGameEntryInfo>(() => new ConfigDataBotGameEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DisplaySeasonIdFieldNumber = 3;

	private int DisplaySeasonId_;

	public const int GameModeTypeFieldNumber = 4;

	private BotGameGameModeType GameModeType_;

	public const int StartTimeFieldNumber = 5;

	private string StartTime_ = "";

	public const int StartExchangeTimeFieldNumber = 6;

	private string StartExchangeTime_ = "";

	public const int EndTimeFieldNumber = 7;

	private string EndTime_ = "";

	public const int BotPointIdFieldNumber = 8;

	private int BotPointId_;

	public const int InitBotPointsFieldNumber = 9;

	private int InitBotPoints_;

	public const int DemoLevelIDFieldNumber = 10;

	private int DemoLevelID_;

	public const int BattleSceneIdFieldNumber = 11;

	private int BattleSceneId_;

	public const int RewardBattleSceneIdFieldNumber = 12;

	private int RewardBattleSceneId_;

	public const int ScoreCalcFieldNumber = 13;

	private BotGameBattleScoreFunType ScoreCalc_;

	public const int BattleRewardInfoFieldNumber = 14;

	private static readonly FieldCodec<BotBattleRewardInfo> _repeated_BattleRewardInfo_codec = FieldCodec.ForMessage(114u, BotBattleRewardInfo.Parser);

	private RepeatedField<BotBattleRewardInfo> BattleRewardInfo_ = CommonFields.DefaultBotBattleRewardInfos;

	public const int MatchStageDaysFieldNumber = 15;

	private int MatchStageDays_;

	public const int JoinConditionsFieldNumber = 16;

	private static readonly FieldCodec<ConditionInfo> _repeated_JoinConditions_codec = FieldCodec.ForMessage(130u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> JoinConditions_ = CommonFields.DefaultConditionInfos;

	public const int AttackFomationNumFieldNumber = 17;

	private int AttackFomationNum_;

	public const int JoinModesFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_JoinModes_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> JoinModes_ = CommonFields.DefaultInts;

	public const int MissionIdsFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_MissionIds_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> MissionIds_ = CommonFields.DefaultInts;

	public const int BattleStageDaysFieldNumber = 20;

	private int BattleStageDays_;

	public const int BattleMissionIdsFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_BattleMissionIds_codec = FieldCodec.ForInt32(170u);

	private RepeatedField<int> BattleMissionIds_ = CommonFields.DefaultInts;

	public const int BotDistributeGroupIdFieldNumber = 22;

	private int BotDistributeGroupId_;

	public const int RankRewardGroupIdFieldNumber = 23;

	private int RankRewardGroupId_;

	public const int DistributeTypeFieldNumber = 24;

	private int DistributeType_;

	public const int ESTypeFieldNumber = 25;

	private EquipSeparatorType ESType_;

	public const int BossIdFieldNumber = 26;

	private int BossId_;

	public const int TianDiJourneyZhanJiResPathFieldNumber = 27;

	private string TianDiJourneyZhanJiResPath_ = "";

	public const int TianDiJourneyFenJinResPathFieldNumber = 28;

	private string TianDiJourneyFenJinResPath_ = "";

	public const int BossIconPathFieldNumber = 29;

	private string BossIconPath_ = "";

	public const int KillEffectIdFieldNumber = 30;

	private int KillEffectId_;

	public const int ResidentRewardInfoFieldNumber = 31;

	private static readonly FieldCodec<int> _repeated_ResidentRewardInfo_codec = FieldCodec.ForInt32(250u);

	private RepeatedField<int> ResidentRewardInfo_ = CommonFields.DefaultInts;

	public const int AllowedCharIdsFieldNumber = 32;

	private static readonly FieldCodec<int> _repeated_AllowedCharIds_codec = FieldCodec.ForInt32(258u);

	private RepeatedField<int> AllowedCharIds_ = CommonFields.DefaultInts;

	public const int BattleFaBaoIdsFieldNumber = 33;

	private static readonly FieldCodec<int> _repeated_BattleFaBaoIds_codec = FieldCodec.ForInt32(266u);

	private RepeatedField<int> BattleFaBaoIds_ = CommonFields.DefaultInts;

	public const int BattleFaBaoRuleIdFieldNumber = 34;

	private int BattleFaBaoRuleId_;

	public const int BattleFaBaoCarryIdFieldNumber = 35;

	private int BattleFaBaoCarryId_;

	public const int OutBattleBossIdFieldNumber = 36;

	private int OutBattleBossId_;

	public const int PopularityRewardMailTemplateIdFieldNumber = 37;

	private int PopularityRewardMailTemplateId_;

	public const int NameStrKeyFieldNumber = 38;

	private string NameStrKey_ = "";

	public DateTime SeasonStartTime { get; set; }

	public DateTime SeasonEndTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DisplaySeasonId
	{
		get
		{
			return DisplaySeasonId_;
		}
		set
		{
			DisplaySeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameGameModeType GameModeType
	{
		get
		{
			return GameModeType_;
		}
		set
		{
			GameModeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string StartExchangeTime
	{
		get
		{
			return StartExchangeTime_;
		}
		set
		{
			StartExchangeTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BotPointId
	{
		get
		{
			return BotPointId_;
		}
		set
		{
			BotPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitBotPoints
	{
		get
		{
			return InitBotPoints_;
		}
		set
		{
			InitBotPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DemoLevelID
	{
		get
		{
			return DemoLevelID_;
		}
		set
		{
			DemoLevelID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardBattleSceneId
	{
		get
		{
			return RewardBattleSceneId_;
		}
		set
		{
			RewardBattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameBattleScoreFunType ScoreCalc
	{
		get
		{
			return ScoreCalc_;
		}
		set
		{
			ScoreCalc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BotBattleRewardInfo> BattleRewardInfo => BattleRewardInfo_;

	[DebuggerNonUserCode]
	public int MatchStageDays
	{
		get
		{
			return MatchStageDays_;
		}
		set
		{
			MatchStageDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> JoinConditions => JoinConditions_;

	[DebuggerNonUserCode]
	public int AttackFomationNum
	{
		get
		{
			return AttackFomationNum_;
		}
		set
		{
			AttackFomationNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JoinModes => JoinModes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIds => MissionIds_;

	[DebuggerNonUserCode]
	public int BattleStageDays
	{
		get
		{
			return BattleStageDays_;
		}
		set
		{
			BattleStageDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleMissionIds => BattleMissionIds_;

	[DebuggerNonUserCode]
	public int BotDistributeGroupId
	{
		get
		{
			return BotDistributeGroupId_;
		}
		set
		{
			BotDistributeGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankRewardGroupId
	{
		get
		{
			return RankRewardGroupId_;
		}
		set
		{
			RankRewardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DistributeType
	{
		get
		{
			return DistributeType_;
		}
		set
		{
			DistributeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossId
	{
		get
		{
			return BossId_;
		}
		set
		{
			BossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TianDiJourneyZhanJiResPath
	{
		get
		{
			return TianDiJourneyZhanJiResPath_;
		}
		set
		{
			TianDiJourneyZhanJiResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TianDiJourneyFenJinResPath
	{
		get
		{
			return TianDiJourneyFenJinResPath_;
		}
		set
		{
			TianDiJourneyFenJinResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BossIconPath
	{
		get
		{
			return BossIconPath_;
		}
		set
		{
			BossIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int KillEffectId
	{
		get
		{
			return KillEffectId_;
		}
		set
		{
			KillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ResidentRewardInfo => ResidentRewardInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AllowedCharIds => AllowedCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleFaBaoIds => BattleFaBaoIds_;

	[DebuggerNonUserCode]
	public int BattleFaBaoRuleId
	{
		get
		{
			return BattleFaBaoRuleId_;
		}
		set
		{
			BattleFaBaoRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleFaBaoCarryId
	{
		get
		{
			return BattleFaBaoCarryId_;
		}
		set
		{
			BattleFaBaoCarryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OutBattleBossId
	{
		get
		{
			return OutBattleBossId_;
		}
		set
		{
			OutBattleBossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PopularityRewardMailTemplateId
	{
		get
		{
			return PopularityRewardMailTemplateId_;
		}
		set
		{
			PopularityRewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public bool IsOldWorld()
	{
		return GameModeType == BotGameGameModeType.BotGameGameModeType_OldWorld;
	}

	public bool IsCharAllowed(int p1)
	{
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_OldWorld)
		{
			return true;
		}
		if (AllowedCharIds == null || AllowedCharIds.Count == 0)
		{
			return false;
		}
		return AllowedCharIds.Contains(p1);
	}

	public BattleType GetBotGameBattleType()
	{
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_OldWorld)
		{
			return BattleType.BattleType_BotGame;
		}
		return BattleType.BattleType_BotGameOldWorld;
	}

	public BattleType GetBotGameRewardBattleType()
	{
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_OldWorld)
		{
			return BattleType.BattleType_BotGameReward;
		}
		return BattleType.BattleType_BotGameRewardOldWorld;
	}

	public BotBattleRewardInfo GetBattleRewardByScore(int p1)
	{
		foreach (BotBattleRewardInfo item in BattleRewardInfo)
		{
			if (item.Score == p1)
			{
				return item;
			}
		}
		return null;
	}

	public List<ConfigDataBotGameBotDistributeInfo> GetDistributeByGroup()
	{
		return ConfigDataBotGameBotDistributeInfo.GetDistributeByGroup(BotDistributeGroupId);
	}

	public List<ConfigDataBotGameRankRewardInfo> GetRankRewardByGroup()
	{
		return ConfigDataBotGameRankRewardInfo.GetRankRewardByGroup(RankRewardGroupId);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameEntryInfo(ConfigDataBotGameEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DisplaySeasonId_ = p1.DisplaySeasonId_;
		GameModeType_ = p1.GameModeType_;
		StartTime_ = p1.StartTime_;
		StartExchangeTime_ = p1.StartExchangeTime_;
		EndTime_ = p1.EndTime_;
		BotPointId_ = p1.BotPointId_;
		InitBotPoints_ = p1.InitBotPoints_;
		DemoLevelID_ = p1.DemoLevelID_;
		BattleSceneId_ = p1.BattleSceneId_;
		RewardBattleSceneId_ = p1.RewardBattleSceneId_;
		ScoreCalc_ = p1.ScoreCalc_;
		BattleRewardInfo_ = p1.BattleRewardInfo_.Clone();
		MatchStageDays_ = p1.MatchStageDays_;
		JoinConditions_ = p1.JoinConditions_.Clone();
		AttackFomationNum_ = p1.AttackFomationNum_;
		JoinModes_ = p1.JoinModes_.Clone();
		MissionIds_ = p1.MissionIds_.Clone();
		BattleStageDays_ = p1.BattleStageDays_;
		BattleMissionIds_ = p1.BattleMissionIds_.Clone();
		BotDistributeGroupId_ = p1.BotDistributeGroupId_;
		RankRewardGroupId_ = p1.RankRewardGroupId_;
		DistributeType_ = p1.DistributeType_;
		ESType_ = p1.ESType_;
		BossId_ = p1.BossId_;
		TianDiJourneyZhanJiResPath_ = p1.TianDiJourneyZhanJiResPath_;
		TianDiJourneyFenJinResPath_ = p1.TianDiJourneyFenJinResPath_;
		BossIconPath_ = p1.BossIconPath_;
		KillEffectId_ = p1.KillEffectId_;
		ResidentRewardInfo_ = p1.ResidentRewardInfo_.Clone();
		AllowedCharIds_ = p1.AllowedCharIds_.Clone();
		BattleFaBaoIds_ = p1.BattleFaBaoIds_.Clone();
		BattleFaBaoRuleId_ = p1.BattleFaBaoRuleId_;
		BattleFaBaoCarryId_ = p1.BattleFaBaoCarryId_;
		OutBattleBossId_ = p1.OutBattleBossId_;
		PopularityRewardMailTemplateId_ = p1.PopularityRewardMailTemplateId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameEntryInfo Clone()
	{
		return new ConfigDataBotGameEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBotGameEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (DisplaySeasonId != p1.DisplaySeasonId)
		{
			return false;
		}
		if (GameModeType != p1.GameModeType)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (StartExchangeTime != p1.StartExchangeTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (BotPointId != p1.BotPointId)
		{
			return false;
		}
		if (InitBotPoints != p1.InitBotPoints)
		{
			return false;
		}
		if (DemoLevelID != p1.DemoLevelID)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (RewardBattleSceneId != p1.RewardBattleSceneId)
		{
			return false;
		}
		if (ScoreCalc != p1.ScoreCalc)
		{
			return false;
		}
		if (!BattleRewardInfo_.Equals(p1.BattleRewardInfo_))
		{
			return false;
		}
		if (MatchStageDays != p1.MatchStageDays)
		{
			return false;
		}
		if (!JoinConditions_.Equals(p1.JoinConditions_))
		{
			return false;
		}
		if (AttackFomationNum != p1.AttackFomationNum)
		{
			return false;
		}
		if (!JoinModes_.Equals(p1.JoinModes_))
		{
			return false;
		}
		if (!MissionIds_.Equals(p1.MissionIds_))
		{
			return false;
		}
		if (BattleStageDays != p1.BattleStageDays)
		{
			return false;
		}
		if (!BattleMissionIds_.Equals(p1.BattleMissionIds_))
		{
			return false;
		}
		if (BotDistributeGroupId != p1.BotDistributeGroupId)
		{
			return false;
		}
		if (RankRewardGroupId != p1.RankRewardGroupId)
		{
			return false;
		}
		if (DistributeType != p1.DistributeType)
		{
			return false;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (BossId != p1.BossId)
		{
			return false;
		}
		if (TianDiJourneyZhanJiResPath != p1.TianDiJourneyZhanJiResPath)
		{
			return false;
		}
		if (TianDiJourneyFenJinResPath != p1.TianDiJourneyFenJinResPath)
		{
			return false;
		}
		if (BossIconPath != p1.BossIconPath)
		{
			return false;
		}
		if (KillEffectId != p1.KillEffectId)
		{
			return false;
		}
		if (!ResidentRewardInfo_.Equals(p1.ResidentRewardInfo_))
		{
			return false;
		}
		if (!AllowedCharIds_.Equals(p1.AllowedCharIds_))
		{
			return false;
		}
		if (!BattleFaBaoIds_.Equals(p1.BattleFaBaoIds_))
		{
			return false;
		}
		if (BattleFaBaoRuleId != p1.BattleFaBaoRuleId)
		{
			return false;
		}
		if (BattleFaBaoCarryId != p1.BattleFaBaoCarryId)
		{
			return false;
		}
		if (OutBattleBossId != p1.OutBattleBossId)
		{
			return false;
		}
		if (PopularityRewardMailTemplateId != p1.PopularityRewardMailTemplateId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (DisplaySeasonId != 0)
		{
			num ^= DisplaySeasonId.GetHashCode();
		}
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_Normal)
		{
			num ^= GameModeType.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (StartExchangeTime.Length != 0)
		{
			num ^= StartExchangeTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (BotPointId != 0)
		{
			num ^= BotPointId.GetHashCode();
		}
		if (InitBotPoints != 0)
		{
			num ^= InitBotPoints.GetHashCode();
		}
		if (DemoLevelID != 0)
		{
			num ^= DemoLevelID.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (RewardBattleSceneId != 0)
		{
			num ^= RewardBattleSceneId.GetHashCode();
		}
		if (ScoreCalc != BotGameBattleScoreFunType.BotGameBattleScoreFunType_Default)
		{
			num ^= ScoreCalc.GetHashCode();
		}
		num ^= BattleRewardInfo_.GetHashCode();
		if (MatchStageDays != 0)
		{
			num ^= MatchStageDays.GetHashCode();
		}
		num ^= JoinConditions_.GetHashCode();
		if (AttackFomationNum != 0)
		{
			num ^= AttackFomationNum.GetHashCode();
		}
		num ^= JoinModes_.GetHashCode();
		num ^= MissionIds_.GetHashCode();
		if (BattleStageDays != 0)
		{
			num ^= BattleStageDays.GetHashCode();
		}
		num ^= BattleMissionIds_.GetHashCode();
		if (BotDistributeGroupId != 0)
		{
			num ^= BotDistributeGroupId.GetHashCode();
		}
		if (RankRewardGroupId != 0)
		{
			num ^= RankRewardGroupId.GetHashCode();
		}
		if (DistributeType != 0)
		{
			num ^= DistributeType.GetHashCode();
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		if (TianDiJourneyZhanJiResPath.Length != 0)
		{
			num ^= TianDiJourneyZhanJiResPath.GetHashCode();
		}
		if (TianDiJourneyFenJinResPath.Length != 0)
		{
			num ^= TianDiJourneyFenJinResPath.GetHashCode();
		}
		if (BossIconPath.Length != 0)
		{
			num ^= BossIconPath.GetHashCode();
		}
		if (KillEffectId != 0)
		{
			num ^= KillEffectId.GetHashCode();
		}
		num ^= ResidentRewardInfo_.GetHashCode();
		num ^= AllowedCharIds_.GetHashCode();
		num ^= BattleFaBaoIds_.GetHashCode();
		if (BattleFaBaoRuleId != 0)
		{
			num ^= BattleFaBaoRuleId.GetHashCode();
		}
		if (BattleFaBaoCarryId != 0)
		{
			num ^= BattleFaBaoCarryId.GetHashCode();
		}
		if (OutBattleBossId != 0)
		{
			num ^= OutBattleBossId.GetHashCode();
		}
		if (PopularityRewardMailTemplateId != 0)
		{
			num ^= PopularityRewardMailTemplateId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DisplaySeasonId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DisplaySeasonId);
		}
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_Normal)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)GameModeType);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(StartTime);
		}
		if (StartExchangeTime.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(StartExchangeTime);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(EndTime);
		}
		if (BotPointId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BotPointId);
		}
		if (InitBotPoints != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(InitBotPoints);
		}
		if (DemoLevelID != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DemoLevelID);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(BattleSceneId);
		}
		if (RewardBattleSceneId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(RewardBattleSceneId);
		}
		if (ScoreCalc != BotGameBattleScoreFunType.BotGameBattleScoreFunType_Default)
		{
			p1.WriteRawTag(104);
			p1.WriteEnum((int)ScoreCalc);
		}
		BattleRewardInfo_.WriteTo(p1, _repeated_BattleRewardInfo_codec);
		if (MatchStageDays != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(MatchStageDays);
		}
		JoinConditions_.WriteTo(p1, _repeated_JoinConditions_codec);
		if (AttackFomationNum != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(AttackFomationNum);
		}
		JoinModes_.WriteTo(p1, _repeated_JoinModes_codec);
		MissionIds_.WriteTo(p1, _repeated_MissionIds_codec);
		if (BattleStageDays != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(BattleStageDays);
		}
		BattleMissionIds_.WriteTo(p1, _repeated_BattleMissionIds_codec);
		if (BotDistributeGroupId != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(BotDistributeGroupId);
		}
		if (RankRewardGroupId != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(RankRewardGroupId);
		}
		if (DistributeType != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(DistributeType);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteEnum((int)ESType);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(BossId);
		}
		if (TianDiJourneyZhanJiResPath.Length != 0)
		{
			p1.WriteRawTag(218, 1);
			p1.WriteString(TianDiJourneyZhanJiResPath);
		}
		if (TianDiJourneyFenJinResPath.Length != 0)
		{
			p1.WriteRawTag(226, 1);
			p1.WriteString(TianDiJourneyFenJinResPath);
		}
		if (BossIconPath.Length != 0)
		{
			p1.WriteRawTag(234, 1);
			p1.WriteString(BossIconPath);
		}
		if (KillEffectId != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(KillEffectId);
		}
		ResidentRewardInfo_.WriteTo(p1, _repeated_ResidentRewardInfo_codec);
		AllowedCharIds_.WriteTo(p1, _repeated_AllowedCharIds_codec);
		BattleFaBaoIds_.WriteTo(p1, _repeated_BattleFaBaoIds_codec);
		if (BattleFaBaoRuleId != 0)
		{
			p1.WriteRawTag(144, 2);
			p1.WriteInt32(BattleFaBaoRuleId);
		}
		if (BattleFaBaoCarryId != 0)
		{
			p1.WriteRawTag(152, 2);
			p1.WriteInt32(BattleFaBaoCarryId);
		}
		if (OutBattleBossId != 0)
		{
			p1.WriteRawTag(160, 2);
			p1.WriteInt32(OutBattleBossId);
		}
		if (PopularityRewardMailTemplateId != 0)
		{
			p1.WriteRawTag(168, 2);
			p1.WriteInt32(PopularityRewardMailTemplateId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 2);
			p1.WriteString(NameStrKey);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (DisplaySeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisplaySeasonId);
		}
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameModeType);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (StartExchangeTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartExchangeTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (BotPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BotPointId);
		}
		if (InitBotPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitBotPoints);
		}
		if (DemoLevelID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DemoLevelID);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (RewardBattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardBattleSceneId);
		}
		if (ScoreCalc != BotGameBattleScoreFunType.BotGameBattleScoreFunType_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ScoreCalc);
		}
		num += BattleRewardInfo_.CalculateSize(_repeated_BattleRewardInfo_codec);
		if (MatchStageDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchStageDays);
		}
		num += JoinConditions_.CalculateSize(_repeated_JoinConditions_codec);
		if (AttackFomationNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AttackFomationNum);
		}
		num += JoinModes_.CalculateSize(_repeated_JoinModes_codec);
		num += MissionIds_.CalculateSize(_repeated_MissionIds_codec);
		if (BattleStageDays != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleStageDays);
		}
		num += BattleMissionIds_.CalculateSize(_repeated_BattleMissionIds_codec);
		if (BotDistributeGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BotDistributeGroupId);
		}
		if (RankRewardGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RankRewardGroupId);
		}
		if (DistributeType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DistributeType);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		if (BossId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		if (TianDiJourneyZhanJiResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TianDiJourneyZhanJiResPath);
		}
		if (TianDiJourneyFenJinResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TianDiJourneyFenJinResPath);
		}
		if (BossIconPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossIconPath);
		}
		if (KillEffectId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KillEffectId);
		}
		num += ResidentRewardInfo_.CalculateSize(_repeated_ResidentRewardInfo_codec);
		num += AllowedCharIds_.CalculateSize(_repeated_AllowedCharIds_codec);
		num += BattleFaBaoIds_.CalculateSize(_repeated_BattleFaBaoIds_codec);
		if (BattleFaBaoRuleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleFaBaoRuleId);
		}
		if (BattleFaBaoCarryId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleFaBaoCarryId);
		}
		if (OutBattleBossId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OutBattleBossId);
		}
		if (PopularityRewardMailTemplateId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PopularityRewardMailTemplateId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBotGameEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.DisplaySeasonId != 0)
		{
			DisplaySeasonId = p1.DisplaySeasonId;
		}
		if (p1.GameModeType != BotGameGameModeType.BotGameGameModeType_Normal)
		{
			GameModeType = p1.GameModeType;
		}
		if (p1.StartTime.Length != 0)
		{
			StartTime = p1.StartTime;
		}
		if (p1.StartExchangeTime.Length != 0)
		{
			StartExchangeTime = p1.StartExchangeTime;
		}
		if (p1.EndTime.Length != 0)
		{
			EndTime = p1.EndTime;
		}
		if (p1.BotPointId != 0)
		{
			BotPointId = p1.BotPointId;
		}
		if (p1.InitBotPoints != 0)
		{
			InitBotPoints = p1.InitBotPoints;
		}
		if (p1.DemoLevelID != 0)
		{
			DemoLevelID = p1.DemoLevelID;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.RewardBattleSceneId != 0)
		{
			RewardBattleSceneId = p1.RewardBattleSceneId;
		}
		if (p1.ScoreCalc != BotGameBattleScoreFunType.BotGameBattleScoreFunType_Default)
		{
			ScoreCalc = p1.ScoreCalc;
		}
		if (BattleRewardInfo_ == CommonFields.DefaultBotBattleRewardInfos)
		{
			BattleRewardInfo_ = CommonFields.TempBotBattleRewardInfos;
			BattleRewardInfo_.Add(p1.BattleRewardInfo_);
			if (BattleRewardInfo_.Count != 0)
			{
				CommonFields.TempBotBattleRewardInfos = new RepeatedField<BotBattleRewardInfo>();
			}
			else
			{
				BattleRewardInfo_ = CommonFields.DefaultBotBattleRewardInfos;
			}
		}
		else
		{
			BattleRewardInfo_.Add(p1.BattleRewardInfo_);
		}
		if (p1.MatchStageDays != 0)
		{
			MatchStageDays = p1.MatchStageDays;
		}
		if (JoinConditions_ == CommonFields.DefaultConditionInfos)
		{
			JoinConditions_ = CommonFields.TempConditionInfos;
			JoinConditions_.Add(p1.JoinConditions_);
			if (JoinConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				JoinConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			JoinConditions_.Add(p1.JoinConditions_);
		}
		if (p1.AttackFomationNum != 0)
		{
			AttackFomationNum = p1.AttackFomationNum;
		}
		if (JoinModes_ == CommonFields.DefaultInts)
		{
			JoinModes_ = CommonFields.TempInts;
			JoinModes_.Add(p1.JoinModes_);
			if (JoinModes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				JoinModes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			JoinModes_.Add(p1.JoinModes_);
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(p1.MissionIds_);
			if (MissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIds_.Add(p1.MissionIds_);
		}
		if (p1.BattleStageDays != 0)
		{
			BattleStageDays = p1.BattleStageDays;
		}
		if (BattleMissionIds_ == CommonFields.DefaultInts)
		{
			BattleMissionIds_ = CommonFields.TempInts;
			BattleMissionIds_.Add(p1.BattleMissionIds_);
			if (BattleMissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleMissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleMissionIds_.Add(p1.BattleMissionIds_);
		}
		if (p1.BotDistributeGroupId != 0)
		{
			BotDistributeGroupId = p1.BotDistributeGroupId;
		}
		if (p1.RankRewardGroupId != 0)
		{
			RankRewardGroupId = p1.RankRewardGroupId;
		}
		if (p1.DistributeType != 0)
		{
			DistributeType = p1.DistributeType;
		}
		if (p1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = p1.ESType;
		}
		if (p1.BossId != 0)
		{
			BossId = p1.BossId;
		}
		if (p1.TianDiJourneyZhanJiResPath.Length != 0)
		{
			TianDiJourneyZhanJiResPath = p1.TianDiJourneyZhanJiResPath;
		}
		if (p1.TianDiJourneyFenJinResPath.Length != 0)
		{
			TianDiJourneyFenJinResPath = p1.TianDiJourneyFenJinResPath;
		}
		if (p1.BossIconPath.Length != 0)
		{
			BossIconPath = p1.BossIconPath;
		}
		if (p1.KillEffectId != 0)
		{
			KillEffectId = p1.KillEffectId;
		}
		if (ResidentRewardInfo_ == CommonFields.DefaultInts)
		{
			ResidentRewardInfo_ = CommonFields.TempInts;
			ResidentRewardInfo_.Add(p1.ResidentRewardInfo_);
			if (ResidentRewardInfo_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ResidentRewardInfo_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ResidentRewardInfo_.Add(p1.ResidentRewardInfo_);
		}
		if (AllowedCharIds_ == CommonFields.DefaultInts)
		{
			AllowedCharIds_ = CommonFields.TempInts;
			AllowedCharIds_.Add(p1.AllowedCharIds_);
			if (AllowedCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AllowedCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AllowedCharIds_.Add(p1.AllowedCharIds_);
		}
		if (BattleFaBaoIds_ == CommonFields.DefaultInts)
		{
			BattleFaBaoIds_ = CommonFields.TempInts;
			BattleFaBaoIds_.Add(p1.BattleFaBaoIds_);
			if (BattleFaBaoIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleFaBaoIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleFaBaoIds_.Add(p1.BattleFaBaoIds_);
		}
		if (p1.BattleFaBaoRuleId != 0)
		{
			BattleFaBaoRuleId = p1.BattleFaBaoRuleId;
		}
		if (p1.BattleFaBaoCarryId != 0)
		{
			BattleFaBaoCarryId = p1.BattleFaBaoCarryId;
		}
		if (p1.OutBattleBossId != 0)
		{
			OutBattleBossId = p1.OutBattleBossId;
		}
		if (p1.PopularityRewardMailTemplateId != 0)
		{
			PopularityRewardMailTemplateId = p1.PopularityRewardMailTemplateId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				DisplaySeasonId = p1.ReadInt32();
				break;
			case 32u:
				GameModeType_ = (BotGameGameModeType)p1.ReadEnum();
				break;
			case 42u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 50u:
				StartExchangeTime = string.Intern(p1.ReadString());
				break;
			case 58u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 64u:
				BotPointId = p1.ReadInt32();
				break;
			case 72u:
				InitBotPoints = p1.ReadInt32();
				break;
			case 80u:
				DemoLevelID = p1.ReadInt32();
				break;
			case 88u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 96u:
				RewardBattleSceneId = p1.ReadInt32();
				break;
			case 104u:
				ScoreCalc_ = (BotGameBattleScoreFunType)p1.ReadEnum();
				break;
			case 114u:
				if (BattleRewardInfo_ == CommonFields.DefaultBotBattleRewardInfos)
				{
					BattleRewardInfo_ = CommonFields.TempBotBattleRewardInfos;
					BattleRewardInfo_.AddEntriesFrom(p1, _repeated_BattleRewardInfo_codec);
					if (BattleRewardInfo_.Count != 0)
					{
						CommonFields.TempBotBattleRewardInfos = new RepeatedField<BotBattleRewardInfo>();
					}
					else
					{
						BattleRewardInfo_ = CommonFields.DefaultBotBattleRewardInfos;
					}
				}
				else
				{
					BattleRewardInfo_.AddEntriesFrom(p1, _repeated_BattleRewardInfo_codec);
				}
				break;
			case 120u:
				MatchStageDays = p1.ReadInt32();
				break;
			case 130u:
				if (JoinConditions_ == CommonFields.DefaultConditionInfos)
				{
					JoinConditions_ = CommonFields.TempConditionInfos;
					JoinConditions_.AddEntriesFrom(p1, _repeated_JoinConditions_codec);
					if (JoinConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						JoinConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					JoinConditions_.AddEntriesFrom(p1, _repeated_JoinConditions_codec);
				}
				break;
			case 136u:
				AttackFomationNum = p1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (JoinModes_ == CommonFields.DefaultInts)
				{
					JoinModes_ = CommonFields.TempInts;
					JoinModes_.AddEntriesFrom(p1, _repeated_JoinModes_codec);
					if (JoinModes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						JoinModes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					JoinModes_.AddEntriesFrom(p1, _repeated_JoinModes_codec);
				}
				break;
			case 152u:
			case 154u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
					if (MissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
				}
				break;
			case 160u:
				BattleStageDays = p1.ReadInt32();
				break;
			case 168u:
			case 170u:
				if (BattleMissionIds_ == CommonFields.DefaultInts)
				{
					BattleMissionIds_ = CommonFields.TempInts;
					BattleMissionIds_.AddEntriesFrom(p1, _repeated_BattleMissionIds_codec);
					if (BattleMissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleMissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleMissionIds_.AddEntriesFrom(p1, _repeated_BattleMissionIds_codec);
				}
				break;
			case 176u:
				BotDistributeGroupId = p1.ReadInt32();
				break;
			case 184u:
				RankRewardGroupId = p1.ReadInt32();
				break;
			case 192u:
				DistributeType = p1.ReadInt32();
				break;
			case 200u:
				ESType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 208u:
				BossId = p1.ReadInt32();
				break;
			case 218u:
				TianDiJourneyZhanJiResPath = string.Intern(p1.ReadString());
				break;
			case 226u:
				TianDiJourneyFenJinResPath = string.Intern(p1.ReadString());
				break;
			case 234u:
				BossIconPath = string.Intern(p1.ReadString());
				break;
			case 240u:
				KillEffectId = p1.ReadInt32();
				break;
			case 248u:
			case 250u:
				if (ResidentRewardInfo_ == CommonFields.DefaultInts)
				{
					ResidentRewardInfo_ = CommonFields.TempInts;
					ResidentRewardInfo_.AddEntriesFrom(p1, _repeated_ResidentRewardInfo_codec);
					if (ResidentRewardInfo_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ResidentRewardInfo_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ResidentRewardInfo_.AddEntriesFrom(p1, _repeated_ResidentRewardInfo_codec);
				}
				break;
			case 256u:
			case 258u:
				if (AllowedCharIds_ == CommonFields.DefaultInts)
				{
					AllowedCharIds_ = CommonFields.TempInts;
					AllowedCharIds_.AddEntriesFrom(p1, _repeated_AllowedCharIds_codec);
					if (AllowedCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AllowedCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AllowedCharIds_.AddEntriesFrom(p1, _repeated_AllowedCharIds_codec);
				}
				break;
			case 264u:
			case 266u:
				if (BattleFaBaoIds_ == CommonFields.DefaultInts)
				{
					BattleFaBaoIds_ = CommonFields.TempInts;
					BattleFaBaoIds_.AddEntriesFrom(p1, _repeated_BattleFaBaoIds_codec);
					if (BattleFaBaoIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleFaBaoIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleFaBaoIds_.AddEntriesFrom(p1, _repeated_BattleFaBaoIds_codec);
				}
				break;
			case 272u:
				BattleFaBaoRuleId = p1.ReadInt32();
				break;
			case 280u:
				BattleFaBaoCarryId = p1.ReadInt32();
				break;
			case 288u:
				OutBattleBossId = p1.ReadInt32();
				break;
			case 296u:
				PopularityRewardMailTemplateId = p1.ReadInt32();
				break;
			case 306u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
