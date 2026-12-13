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

	public const int NameStrKeyFieldNumber = 37;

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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	public bool IsOldWorld()
	{
		return GameModeType == BotGameGameModeType.BotGameGameModeType_OldWorld;
	}

	public bool IsCharAllowed(int _1)
	{
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_OldWorld)
		{
			return true;
		}
		if (AllowedCharIds == null || AllowedCharIds.Count == 0)
		{
			return false;
		}
		return AllowedCharIds.Contains(_1);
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

	public BotBattleRewardInfo GetBattleRewardByScore(int _1)
	{
		foreach (BotBattleRewardInfo item in BattleRewardInfo)
		{
			if (item.Score == _1)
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
	public ConfigDataBotGameEntryInfo(ConfigDataBotGameEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DisplaySeasonId_ = _1.DisplaySeasonId_;
		GameModeType_ = _1.GameModeType_;
		StartTime_ = _1.StartTime_;
		StartExchangeTime_ = _1.StartExchangeTime_;
		EndTime_ = _1.EndTime_;
		BotPointId_ = _1.BotPointId_;
		InitBotPoints_ = _1.InitBotPoints_;
		DemoLevelID_ = _1.DemoLevelID_;
		BattleSceneId_ = _1.BattleSceneId_;
		RewardBattleSceneId_ = _1.RewardBattleSceneId_;
		ScoreCalc_ = _1.ScoreCalc_;
		BattleRewardInfo_ = _1.BattleRewardInfo_.Clone();
		MatchStageDays_ = _1.MatchStageDays_;
		JoinConditions_ = _1.JoinConditions_.Clone();
		AttackFomationNum_ = _1.AttackFomationNum_;
		JoinModes_ = _1.JoinModes_.Clone();
		MissionIds_ = _1.MissionIds_.Clone();
		BattleStageDays_ = _1.BattleStageDays_;
		BattleMissionIds_ = _1.BattleMissionIds_.Clone();
		BotDistributeGroupId_ = _1.BotDistributeGroupId_;
		RankRewardGroupId_ = _1.RankRewardGroupId_;
		DistributeType_ = _1.DistributeType_;
		ESType_ = _1.ESType_;
		BossId_ = _1.BossId_;
		TianDiJourneyZhanJiResPath_ = _1.TianDiJourneyZhanJiResPath_;
		TianDiJourneyFenJinResPath_ = _1.TianDiJourneyFenJinResPath_;
		BossIconPath_ = _1.BossIconPath_;
		KillEffectId_ = _1.KillEffectId_;
		ResidentRewardInfo_ = _1.ResidentRewardInfo_.Clone();
		AllowedCharIds_ = _1.AllowedCharIds_.Clone();
		BattleFaBaoIds_ = _1.BattleFaBaoIds_.Clone();
		BattleFaBaoRuleId_ = _1.BattleFaBaoRuleId_;
		BattleFaBaoCarryId_ = _1.BattleFaBaoCarryId_;
		OutBattleBossId_ = _1.OutBattleBossId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameEntryInfo Clone()
	{
		return new ConfigDataBotGameEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameEntryInfo _1)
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
		if (DisplaySeasonId != _1.DisplaySeasonId)
		{
			return false;
		}
		if (GameModeType != _1.GameModeType)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (StartExchangeTime != _1.StartExchangeTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (BotPointId != _1.BotPointId)
		{
			return false;
		}
		if (InitBotPoints != _1.InitBotPoints)
		{
			return false;
		}
		if (DemoLevelID != _1.DemoLevelID)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (RewardBattleSceneId != _1.RewardBattleSceneId)
		{
			return false;
		}
		if (ScoreCalc != _1.ScoreCalc)
		{
			return false;
		}
		if (!BattleRewardInfo_.Equals(_1.BattleRewardInfo_))
		{
			return false;
		}
		if (MatchStageDays != _1.MatchStageDays)
		{
			return false;
		}
		if (!JoinConditions_.Equals(_1.JoinConditions_))
		{
			return false;
		}
		if (AttackFomationNum != _1.AttackFomationNum)
		{
			return false;
		}
		if (!JoinModes_.Equals(_1.JoinModes_))
		{
			return false;
		}
		if (!MissionIds_.Equals(_1.MissionIds_))
		{
			return false;
		}
		if (BattleStageDays != _1.BattleStageDays)
		{
			return false;
		}
		if (!BattleMissionIds_.Equals(_1.BattleMissionIds_))
		{
			return false;
		}
		if (BotDistributeGroupId != _1.BotDistributeGroupId)
		{
			return false;
		}
		if (RankRewardGroupId != _1.RankRewardGroupId)
		{
			return false;
		}
		if (DistributeType != _1.DistributeType)
		{
			return false;
		}
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (BossId != _1.BossId)
		{
			return false;
		}
		if (TianDiJourneyZhanJiResPath != _1.TianDiJourneyZhanJiResPath)
		{
			return false;
		}
		if (TianDiJourneyFenJinResPath != _1.TianDiJourneyFenJinResPath)
		{
			return false;
		}
		if (BossIconPath != _1.BossIconPath)
		{
			return false;
		}
		if (KillEffectId != _1.KillEffectId)
		{
			return false;
		}
		if (!ResidentRewardInfo_.Equals(_1.ResidentRewardInfo_))
		{
			return false;
		}
		if (!AllowedCharIds_.Equals(_1.AllowedCharIds_))
		{
			return false;
		}
		if (!BattleFaBaoIds_.Equals(_1.BattleFaBaoIds_))
		{
			return false;
		}
		if (BattleFaBaoRuleId != _1.BattleFaBaoRuleId)
		{
			return false;
		}
		if (BattleFaBaoCarryId != _1.BattleFaBaoCarryId)
		{
			return false;
		}
		if (OutBattleBossId != _1.OutBattleBossId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (DisplaySeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DisplaySeasonId);
		}
		if (GameModeType != BotGameGameModeType.BotGameGameModeType_Normal)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)GameModeType);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(StartTime);
		}
		if (StartExchangeTime.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(StartExchangeTime);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(EndTime);
		}
		if (BotPointId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BotPointId);
		}
		if (InitBotPoints != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(InitBotPoints);
		}
		if (DemoLevelID != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DemoLevelID);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BattleSceneId);
		}
		if (RewardBattleSceneId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(RewardBattleSceneId);
		}
		if (ScoreCalc != BotGameBattleScoreFunType.BotGameBattleScoreFunType_Default)
		{
			_1.WriteRawTag(104);
			_1.WriteEnum((int)ScoreCalc);
		}
		BattleRewardInfo_.WriteTo(_1, _repeated_BattleRewardInfo_codec);
		if (MatchStageDays != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(MatchStageDays);
		}
		JoinConditions_.WriteTo(_1, _repeated_JoinConditions_codec);
		if (AttackFomationNum != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(AttackFomationNum);
		}
		JoinModes_.WriteTo(_1, _repeated_JoinModes_codec);
		MissionIds_.WriteTo(_1, _repeated_MissionIds_codec);
		if (BattleStageDays != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(BattleStageDays);
		}
		BattleMissionIds_.WriteTo(_1, _repeated_BattleMissionIds_codec);
		if (BotDistributeGroupId != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(BotDistributeGroupId);
		}
		if (RankRewardGroupId != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(RankRewardGroupId);
		}
		if (DistributeType != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(DistributeType);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteEnum((int)ESType);
		}
		if (BossId != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(BossId);
		}
		if (TianDiJourneyZhanJiResPath.Length != 0)
		{
			_1.WriteRawTag(218, 1);
			_1.WriteString(TianDiJourneyZhanJiResPath);
		}
		if (TianDiJourneyFenJinResPath.Length != 0)
		{
			_1.WriteRawTag(226, 1);
			_1.WriteString(TianDiJourneyFenJinResPath);
		}
		if (BossIconPath.Length != 0)
		{
			_1.WriteRawTag(234, 1);
			_1.WriteString(BossIconPath);
		}
		if (KillEffectId != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(KillEffectId);
		}
		ResidentRewardInfo_.WriteTo(_1, _repeated_ResidentRewardInfo_codec);
		AllowedCharIds_.WriteTo(_1, _repeated_AllowedCharIds_codec);
		BattleFaBaoIds_.WriteTo(_1, _repeated_BattleFaBaoIds_codec);
		if (BattleFaBaoRuleId != 0)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteInt32(BattleFaBaoRuleId);
		}
		if (BattleFaBaoCarryId != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(BattleFaBaoCarryId);
		}
		if (OutBattleBossId != 0)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt32(OutBattleBossId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 2);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataBotGameEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DisplaySeasonId != 0)
		{
			DisplaySeasonId = _1.DisplaySeasonId;
		}
		if (_1.GameModeType != BotGameGameModeType.BotGameGameModeType_Normal)
		{
			GameModeType = _1.GameModeType;
		}
		if (_1.StartTime.Length != 0)
		{
			StartTime = _1.StartTime;
		}
		if (_1.StartExchangeTime.Length != 0)
		{
			StartExchangeTime = _1.StartExchangeTime;
		}
		if (_1.EndTime.Length != 0)
		{
			EndTime = _1.EndTime;
		}
		if (_1.BotPointId != 0)
		{
			BotPointId = _1.BotPointId;
		}
		if (_1.InitBotPoints != 0)
		{
			InitBotPoints = _1.InitBotPoints;
		}
		if (_1.DemoLevelID != 0)
		{
			DemoLevelID = _1.DemoLevelID;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.RewardBattleSceneId != 0)
		{
			RewardBattleSceneId = _1.RewardBattleSceneId;
		}
		if (_1.ScoreCalc != BotGameBattleScoreFunType.BotGameBattleScoreFunType_Default)
		{
			ScoreCalc = _1.ScoreCalc;
		}
		if (BattleRewardInfo_ == CommonFields.DefaultBotBattleRewardInfos)
		{
			BattleRewardInfo_ = CommonFields.TempBotBattleRewardInfos;
			BattleRewardInfo_.Add(_1.BattleRewardInfo_);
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
			BattleRewardInfo_.Add(_1.BattleRewardInfo_);
		}
		if (_1.MatchStageDays != 0)
		{
			MatchStageDays = _1.MatchStageDays;
		}
		if (JoinConditions_ == CommonFields.DefaultConditionInfos)
		{
			JoinConditions_ = CommonFields.TempConditionInfos;
			JoinConditions_.Add(_1.JoinConditions_);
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
			JoinConditions_.Add(_1.JoinConditions_);
		}
		if (_1.AttackFomationNum != 0)
		{
			AttackFomationNum = _1.AttackFomationNum;
		}
		if (JoinModes_ == CommonFields.DefaultInts)
		{
			JoinModes_ = CommonFields.TempInts;
			JoinModes_.Add(_1.JoinModes_);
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
			JoinModes_.Add(_1.JoinModes_);
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(_1.MissionIds_);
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
			MissionIds_.Add(_1.MissionIds_);
		}
		if (_1.BattleStageDays != 0)
		{
			BattleStageDays = _1.BattleStageDays;
		}
		if (BattleMissionIds_ == CommonFields.DefaultInts)
		{
			BattleMissionIds_ = CommonFields.TempInts;
			BattleMissionIds_.Add(_1.BattleMissionIds_);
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
			BattleMissionIds_.Add(_1.BattleMissionIds_);
		}
		if (_1.BotDistributeGroupId != 0)
		{
			BotDistributeGroupId = _1.BotDistributeGroupId;
		}
		if (_1.RankRewardGroupId != 0)
		{
			RankRewardGroupId = _1.RankRewardGroupId;
		}
		if (_1.DistributeType != 0)
		{
			DistributeType = _1.DistributeType;
		}
		if (_1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = _1.ESType;
		}
		if (_1.BossId != 0)
		{
			BossId = _1.BossId;
		}
		if (_1.TianDiJourneyZhanJiResPath.Length != 0)
		{
			TianDiJourneyZhanJiResPath = _1.TianDiJourneyZhanJiResPath;
		}
		if (_1.TianDiJourneyFenJinResPath.Length != 0)
		{
			TianDiJourneyFenJinResPath = _1.TianDiJourneyFenJinResPath;
		}
		if (_1.BossIconPath.Length != 0)
		{
			BossIconPath = _1.BossIconPath;
		}
		if (_1.KillEffectId != 0)
		{
			KillEffectId = _1.KillEffectId;
		}
		if (ResidentRewardInfo_ == CommonFields.DefaultInts)
		{
			ResidentRewardInfo_ = CommonFields.TempInts;
			ResidentRewardInfo_.Add(_1.ResidentRewardInfo_);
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
			ResidentRewardInfo_.Add(_1.ResidentRewardInfo_);
		}
		if (AllowedCharIds_ == CommonFields.DefaultInts)
		{
			AllowedCharIds_ = CommonFields.TempInts;
			AllowedCharIds_.Add(_1.AllowedCharIds_);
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
			AllowedCharIds_.Add(_1.AllowedCharIds_);
		}
		if (BattleFaBaoIds_ == CommonFields.DefaultInts)
		{
			BattleFaBaoIds_ = CommonFields.TempInts;
			BattleFaBaoIds_.Add(_1.BattleFaBaoIds_);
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
			BattleFaBaoIds_.Add(_1.BattleFaBaoIds_);
		}
		if (_1.BattleFaBaoRuleId != 0)
		{
			BattleFaBaoRuleId = _1.BattleFaBaoRuleId;
		}
		if (_1.BattleFaBaoCarryId != 0)
		{
			BattleFaBaoCarryId = _1.BattleFaBaoCarryId;
		}
		if (_1.OutBattleBossId != 0)
		{
			OutBattleBossId = _1.OutBattleBossId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				DisplaySeasonId = _1.ReadInt32();
				break;
			case 32u:
				GameModeType_ = (BotGameGameModeType)_1.ReadEnum();
				break;
			case 42u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 50u:
				StartExchangeTime = string.Intern(_1.ReadString());
				break;
			case 58u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 64u:
				BotPointId = _1.ReadInt32();
				break;
			case 72u:
				InitBotPoints = _1.ReadInt32();
				break;
			case 80u:
				DemoLevelID = _1.ReadInt32();
				break;
			case 88u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 96u:
				RewardBattleSceneId = _1.ReadInt32();
				break;
			case 104u:
				ScoreCalc_ = (BotGameBattleScoreFunType)_1.ReadEnum();
				break;
			case 114u:
				if (BattleRewardInfo_ == CommonFields.DefaultBotBattleRewardInfos)
				{
					BattleRewardInfo_ = CommonFields.TempBotBattleRewardInfos;
					BattleRewardInfo_.AddEntriesFrom(_1, _repeated_BattleRewardInfo_codec);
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
					BattleRewardInfo_.AddEntriesFrom(_1, _repeated_BattleRewardInfo_codec);
				}
				break;
			case 120u:
				MatchStageDays = _1.ReadInt32();
				break;
			case 130u:
				if (JoinConditions_ == CommonFields.DefaultConditionInfos)
				{
					JoinConditions_ = CommonFields.TempConditionInfos;
					JoinConditions_.AddEntriesFrom(_1, _repeated_JoinConditions_codec);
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
					JoinConditions_.AddEntriesFrom(_1, _repeated_JoinConditions_codec);
				}
				break;
			case 136u:
				AttackFomationNum = _1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (JoinModes_ == CommonFields.DefaultInts)
				{
					JoinModes_ = CommonFields.TempInts;
					JoinModes_.AddEntriesFrom(_1, _repeated_JoinModes_codec);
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
					JoinModes_.AddEntriesFrom(_1, _repeated_JoinModes_codec);
				}
				break;
			case 152u:
			case 154u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(_1, _repeated_MissionIds_codec);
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
					MissionIds_.AddEntriesFrom(_1, _repeated_MissionIds_codec);
				}
				break;
			case 160u:
				BattleStageDays = _1.ReadInt32();
				break;
			case 168u:
			case 170u:
				if (BattleMissionIds_ == CommonFields.DefaultInts)
				{
					BattleMissionIds_ = CommonFields.TempInts;
					BattleMissionIds_.AddEntriesFrom(_1, _repeated_BattleMissionIds_codec);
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
					BattleMissionIds_.AddEntriesFrom(_1, _repeated_BattleMissionIds_codec);
				}
				break;
			case 176u:
				BotDistributeGroupId = _1.ReadInt32();
				break;
			case 184u:
				RankRewardGroupId = _1.ReadInt32();
				break;
			case 192u:
				DistributeType = _1.ReadInt32();
				break;
			case 200u:
				ESType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 208u:
				BossId = _1.ReadInt32();
				break;
			case 218u:
				TianDiJourneyZhanJiResPath = string.Intern(_1.ReadString());
				break;
			case 226u:
				TianDiJourneyFenJinResPath = string.Intern(_1.ReadString());
				break;
			case 234u:
				BossIconPath = string.Intern(_1.ReadString());
				break;
			case 240u:
				KillEffectId = _1.ReadInt32();
				break;
			case 248u:
			case 250u:
				if (ResidentRewardInfo_ == CommonFields.DefaultInts)
				{
					ResidentRewardInfo_ = CommonFields.TempInts;
					ResidentRewardInfo_.AddEntriesFrom(_1, _repeated_ResidentRewardInfo_codec);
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
					ResidentRewardInfo_.AddEntriesFrom(_1, _repeated_ResidentRewardInfo_codec);
				}
				break;
			case 256u:
			case 258u:
				if (AllowedCharIds_ == CommonFields.DefaultInts)
				{
					AllowedCharIds_ = CommonFields.TempInts;
					AllowedCharIds_.AddEntriesFrom(_1, _repeated_AllowedCharIds_codec);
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
					AllowedCharIds_.AddEntriesFrom(_1, _repeated_AllowedCharIds_codec);
				}
				break;
			case 264u:
			case 266u:
				if (BattleFaBaoIds_ == CommonFields.DefaultInts)
				{
					BattleFaBaoIds_ = CommonFields.TempInts;
					BattleFaBaoIds_.AddEntriesFrom(_1, _repeated_BattleFaBaoIds_codec);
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
					BattleFaBaoIds_.AddEntriesFrom(_1, _repeated_BattleFaBaoIds_codec);
				}
				break;
			case 272u:
				BattleFaBaoRuleId = _1.ReadInt32();
				break;
			case 280u:
				BattleFaBaoCarryId = _1.ReadInt32();
				break;
			case 288u:
				OutBattleBossId = _1.ReadInt32();
				break;
			case 298u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
