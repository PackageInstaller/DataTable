using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaPlayerInfo : IMessage<ProArenaPlayerInfo>, IMessage, IEquatable<ProArenaPlayerInfo>, IDeepCloneable<ProArenaPlayerInfo>
{
	private static readonly MessageParser<ProArenaPlayerInfo> _parser = new MessageParser<ProArenaPlayerInfo>(() => new ProArenaPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IsInitializedFieldNumber = 1;

	private bool IsInitialized_;

	public const int SeasonFieldNumber = 2;

	private int Season_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int RewardReceivedLevelFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RewardReceivedLevel_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> RewardReceivedLevel_ = new RepeatedField<int>();

	public const int ExpFieldNumber = 5;

	private int Exp_;

	public const int OwnBattleIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_OwnBattleIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> OwnBattleIds_ = new RepeatedField<int>();

	public const int BetCoinFieldNumber = 7;

	private int BetCoin_;

	public const int ArenaLevelIdFieldNumber = 8;

	private int ArenaLevelId_;

	public const int ArenaPointsFieldNumber = 9;

	private int ArenaPoints_;

	public const int VictoryPointsFieldNumber = 10;

	private int VictoryPoints_;

	public const int ReceivedVictoryPointsRewardIndexsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_ReceivedVictoryPointsRewardIndexs_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> ReceivedVictoryPointsRewardIndexs_ = new RepeatedField<int>();

	public const int WeekLastFlushTimeFieldNumber = 12;

	private long WeekLastFlushTime_;

	public const int ArenaTicketCountFieldNumber = 13;

	private int ArenaTicketCount_;

	public const int ManualFlushOpponentTimesFieldNumber = 14;

	private int ManualFlushOpponentTimes_;

	public const int BoughtTicketTimesFieldNumber = 15;

	private int BoughtTicketTimes_;

	public const int ThisWeekTotalBattleTimesFieldNumber = 16;

	private int ThisWeekTotalBattleTimes_;

	public const int ThisWeekVictoryTimesFieldNumber = 17;

	private int ThisWeekVictoryTimes_;

	public const int ConsecutiveVictoryTimesFieldNumber = 18;

	private int ConsecutiveVictoryTimes_;

	public const int NextFlushOpponentTimeFieldNumber = 19;

	private long NextFlushOpponentTime_;

	public const int DefendExpFieldNumber = 20;

	private int DefendExp_;

	public const int DefensiveInfosFieldNumber = 21;

	private static readonly FieldCodec<ProArenaDefensiveInfo> _repeated_DefensiveInfos_codec = FieldCodec.ForMessage(170u, ProArenaDefensiveInfo.Parser);

	private readonly RepeatedField<ProArenaDefensiveInfo> DefensiveInfos_ = new RepeatedField<ProArenaDefensiveInfo>();

	public const int OpponentsFieldNumber = 22;

	private static readonly FieldCodec<ProArenaPlayerSimpleInfo> _repeated_Opponents_codec = FieldCodec.ForMessage(178u, ProArenaPlayerSimpleInfo.Parser);

	private readonly RepeatedField<ProArenaPlayerSimpleInfo> Opponents_ = new RepeatedField<ProArenaPlayerSimpleInfo>();

	public const int AttackActionInfosFieldNumber = 23;

	private static readonly FieldCodec<ProArenaCharActionInfo> _repeated_AttackActionInfos_codec = FieldCodec.ForMessage(186u, ProArenaCharActionInfo.Parser);

	private readonly RepeatedField<ProArenaCharActionInfo> AttackActionInfos_ = new RepeatedField<ProArenaCharActionInfo>();

	public const int CompletedAchievementIdsFieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_CompletedAchievementIds_codec = FieldCodec.ForInt32(194u);

	private readonly RepeatedField<int> CompletedAchievementIds_ = new RepeatedField<int>();

	public const int DefendAchievementId2SuccessTimesFieldNumber = 25;

	private static readonly FieldCodec<ProDictionary> _repeated_DefendAchievementId2SuccessTimes_codec = FieldCodec.ForMessage(202u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> DefendAchievementId2SuccessTimes_ = new RepeatedField<ProDictionary>();

	public const int DefendAchievementReceivedIdsFieldNumber = 26;

	private static readonly FieldCodec<int> _repeated_DefendAchievementReceivedIds_codec = FieldCodec.ForInt32(210u);

	private readonly RepeatedField<int> DefendAchievementReceivedIds_ = new RepeatedField<int>();

	public const int CurDefensiveBattleMapIdFieldNumber = 27;

	private int CurDefensiveBattleMapId_;

	public const int NextLevelRewardBattleMapIdsFieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_NextLevelRewardBattleMapIds_codec = FieldCodec.ForInt32(226u);

	private readonly RepeatedField<int> NextLevelRewardBattleMapIds_ = new RepeatedField<int>();

	public const int SharedBattleRecordTimesFieldNumber = 29;

	private int SharedBattleRecordTimes_;

	public const int MineRankFieldNumber = 30;

	private int MineRank_;

	public const int IsFirstRobotCompletedFieldNumber = 31;

	private bool IsFirstRobotCompleted_;

	public const int IsRoundRobinFieldNumber = 32;

	private bool IsRoundRobin_;

	public const int RoundFieldNumber = 33;

	private int Round_;

	public const int TodaySweepCountFieldNumber = 34;

	private int TodaySweepCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsInitialized
	{
		get
		{
			return IsInitialized_;
		}
		set
		{
			IsInitialized_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Season
	{
		get
		{
			return Season_;
		}
		set
		{
			Season_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardReceivedLevel => RewardReceivedLevel_;

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OwnBattleIds => OwnBattleIds_;

	[DebuggerNonUserCode]
	public int BetCoin
	{
		get
		{
			return BetCoin_;
		}
		set
		{
			BetCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaLevelId
	{
		get
		{
			return ArenaLevelId_;
		}
		set
		{
			ArenaLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaPoints
	{
		get
		{
			return ArenaPoints_;
		}
		set
		{
			ArenaPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VictoryPoints
	{
		get
		{
			return VictoryPoints_;
		}
		set
		{
			VictoryPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedVictoryPointsRewardIndexs => ReceivedVictoryPointsRewardIndexs_;

	[DebuggerNonUserCode]
	public long WeekLastFlushTime
	{
		get
		{
			return WeekLastFlushTime_;
		}
		set
		{
			WeekLastFlushTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaTicketCount
	{
		get
		{
			return ArenaTicketCount_;
		}
		set
		{
			ArenaTicketCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ManualFlushOpponentTimes
	{
		get
		{
			return ManualFlushOpponentTimes_;
		}
		set
		{
			ManualFlushOpponentTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BoughtTicketTimes
	{
		get
		{
			return BoughtTicketTimes_;
		}
		set
		{
			BoughtTicketTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ThisWeekTotalBattleTimes
	{
		get
		{
			return ThisWeekTotalBattleTimes_;
		}
		set
		{
			ThisWeekTotalBattleTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ThisWeekVictoryTimes
	{
		get
		{
			return ThisWeekVictoryTimes_;
		}
		set
		{
			ThisWeekVictoryTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ConsecutiveVictoryTimes
	{
		get
		{
			return ConsecutiveVictoryTimes_;
		}
		set
		{
			ConsecutiveVictoryTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextFlushOpponentTime
	{
		get
		{
			return NextFlushOpponentTime_;
		}
		set
		{
			NextFlushOpponentTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendExp
	{
		get
		{
			return DefendExp_;
		}
		set
		{
			DefendExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaDefensiveInfo> DefensiveInfos => DefensiveInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaPlayerSimpleInfo> Opponents => Opponents_;

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaCharActionInfo> AttackActionInfos => AttackActionInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedAchievementIds => CompletedAchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> DefendAchievementId2SuccessTimes => DefendAchievementId2SuccessTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendAchievementReceivedIds => DefendAchievementReceivedIds_;

	[DebuggerNonUserCode]
	public int CurDefensiveBattleMapId
	{
		get
		{
			return CurDefensiveBattleMapId_;
		}
		set
		{
			CurDefensiveBattleMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NextLevelRewardBattleMapIds => NextLevelRewardBattleMapIds_;

	[DebuggerNonUserCode]
	public int SharedBattleRecordTimes
	{
		get
		{
			return SharedBattleRecordTimes_;
		}
		set
		{
			SharedBattleRecordTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MineRank
	{
		get
		{
			return MineRank_;
		}
		set
		{
			MineRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFirstRobotCompleted
	{
		get
		{
			return IsFirstRobotCompleted_;
		}
		set
		{
			IsFirstRobotCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRoundRobin
	{
		get
		{
			return IsRoundRobin_;
		}
		set
		{
			IsRoundRobin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TodaySweepCount
	{
		get
		{
			return TodaySweepCount_;
		}
		set
		{
			TodaySweepCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerInfo(ProArenaPlayerInfo _1)
		: this()
	{
		IsInitialized_ = _1.IsInitialized_;
		Season_ = _1.Season_;
		Level_ = _1.Level_;
		RewardReceivedLevel_ = _1.RewardReceivedLevel_.Clone();
		Exp_ = _1.Exp_;
		OwnBattleIds_ = _1.OwnBattleIds_.Clone();
		BetCoin_ = _1.BetCoin_;
		ArenaLevelId_ = _1.ArenaLevelId_;
		ArenaPoints_ = _1.ArenaPoints_;
		VictoryPoints_ = _1.VictoryPoints_;
		ReceivedVictoryPointsRewardIndexs_ = _1.ReceivedVictoryPointsRewardIndexs_.Clone();
		WeekLastFlushTime_ = _1.WeekLastFlushTime_;
		ArenaTicketCount_ = _1.ArenaTicketCount_;
		ManualFlushOpponentTimes_ = _1.ManualFlushOpponentTimes_;
		BoughtTicketTimes_ = _1.BoughtTicketTimes_;
		ThisWeekTotalBattleTimes_ = _1.ThisWeekTotalBattleTimes_;
		ThisWeekVictoryTimes_ = _1.ThisWeekVictoryTimes_;
		ConsecutiveVictoryTimes_ = _1.ConsecutiveVictoryTimes_;
		NextFlushOpponentTime_ = _1.NextFlushOpponentTime_;
		DefendExp_ = _1.DefendExp_;
		DefensiveInfos_ = _1.DefensiveInfos_.Clone();
		Opponents_ = _1.Opponents_.Clone();
		AttackActionInfos_ = _1.AttackActionInfos_.Clone();
		CompletedAchievementIds_ = _1.CompletedAchievementIds_.Clone();
		DefendAchievementId2SuccessTimes_ = _1.DefendAchievementId2SuccessTimes_.Clone();
		DefendAchievementReceivedIds_ = _1.DefendAchievementReceivedIds_.Clone();
		CurDefensiveBattleMapId_ = _1.CurDefensiveBattleMapId_;
		NextLevelRewardBattleMapIds_ = _1.NextLevelRewardBattleMapIds_.Clone();
		SharedBattleRecordTimes_ = _1.SharedBattleRecordTimes_;
		MineRank_ = _1.MineRank_;
		IsFirstRobotCompleted_ = _1.IsFirstRobotCompleted_;
		IsRoundRobin_ = _1.IsRoundRobin_;
		Round_ = _1.Round_;
		TodaySweepCount_ = _1.TodaySweepCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerInfo Clone()
	{
		return new ProArenaPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProArenaPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsInitialized != _1.IsInitialized)
		{
			return false;
		}
		if (Season != _1.Season)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!RewardReceivedLevel_.Equals(_1.RewardReceivedLevel_))
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (!OwnBattleIds_.Equals(_1.OwnBattleIds_))
		{
			return false;
		}
		if (BetCoin != _1.BetCoin)
		{
			return false;
		}
		if (ArenaLevelId != _1.ArenaLevelId)
		{
			return false;
		}
		if (ArenaPoints != _1.ArenaPoints)
		{
			return false;
		}
		if (VictoryPoints != _1.VictoryPoints)
		{
			return false;
		}
		if (!ReceivedVictoryPointsRewardIndexs_.Equals(_1.ReceivedVictoryPointsRewardIndexs_))
		{
			return false;
		}
		if (WeekLastFlushTime != _1.WeekLastFlushTime)
		{
			return false;
		}
		if (ArenaTicketCount != _1.ArenaTicketCount)
		{
			return false;
		}
		if (ManualFlushOpponentTimes != _1.ManualFlushOpponentTimes)
		{
			return false;
		}
		if (BoughtTicketTimes != _1.BoughtTicketTimes)
		{
			return false;
		}
		if (ThisWeekTotalBattleTimes != _1.ThisWeekTotalBattleTimes)
		{
			return false;
		}
		if (ThisWeekVictoryTimes != _1.ThisWeekVictoryTimes)
		{
			return false;
		}
		if (ConsecutiveVictoryTimes != _1.ConsecutiveVictoryTimes)
		{
			return false;
		}
		if (NextFlushOpponentTime != _1.NextFlushOpponentTime)
		{
			return false;
		}
		if (DefendExp != _1.DefendExp)
		{
			return false;
		}
		if (!DefensiveInfos_.Equals(_1.DefensiveInfos_))
		{
			return false;
		}
		if (!Opponents_.Equals(_1.Opponents_))
		{
			return false;
		}
		if (!AttackActionInfos_.Equals(_1.AttackActionInfos_))
		{
			return false;
		}
		if (!CompletedAchievementIds_.Equals(_1.CompletedAchievementIds_))
		{
			return false;
		}
		if (!DefendAchievementId2SuccessTimes_.Equals(_1.DefendAchievementId2SuccessTimes_))
		{
			return false;
		}
		if (!DefendAchievementReceivedIds_.Equals(_1.DefendAchievementReceivedIds_))
		{
			return false;
		}
		if (CurDefensiveBattleMapId != _1.CurDefensiveBattleMapId)
		{
			return false;
		}
		if (!NextLevelRewardBattleMapIds_.Equals(_1.NextLevelRewardBattleMapIds_))
		{
			return false;
		}
		if (SharedBattleRecordTimes != _1.SharedBattleRecordTimes)
		{
			return false;
		}
		if (MineRank != _1.MineRank)
		{
			return false;
		}
		if (IsFirstRobotCompleted != _1.IsFirstRobotCompleted)
		{
			return false;
		}
		if (IsRoundRobin != _1.IsRoundRobin)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (TodaySweepCount != _1.TodaySweepCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsInitialized)
		{
			num ^= IsInitialized.GetHashCode();
		}
		if (Season != 0)
		{
			num ^= Season.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= RewardReceivedLevel_.GetHashCode();
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= OwnBattleIds_.GetHashCode();
		if (BetCoin != 0)
		{
			num ^= BetCoin.GetHashCode();
		}
		if (ArenaLevelId != 0)
		{
			num ^= ArenaLevelId.GetHashCode();
		}
		if (ArenaPoints != 0)
		{
			num ^= ArenaPoints.GetHashCode();
		}
		if (VictoryPoints != 0)
		{
			num ^= VictoryPoints.GetHashCode();
		}
		num ^= ReceivedVictoryPointsRewardIndexs_.GetHashCode();
		if (WeekLastFlushTime != 0L)
		{
			num ^= WeekLastFlushTime.GetHashCode();
		}
		if (ArenaTicketCount != 0)
		{
			num ^= ArenaTicketCount.GetHashCode();
		}
		if (ManualFlushOpponentTimes != 0)
		{
			num ^= ManualFlushOpponentTimes.GetHashCode();
		}
		if (BoughtTicketTimes != 0)
		{
			num ^= BoughtTicketTimes.GetHashCode();
		}
		if (ThisWeekTotalBattleTimes != 0)
		{
			num ^= ThisWeekTotalBattleTimes.GetHashCode();
		}
		if (ThisWeekVictoryTimes != 0)
		{
			num ^= ThisWeekVictoryTimes.GetHashCode();
		}
		if (ConsecutiveVictoryTimes != 0)
		{
			num ^= ConsecutiveVictoryTimes.GetHashCode();
		}
		if (NextFlushOpponentTime != 0L)
		{
			num ^= NextFlushOpponentTime.GetHashCode();
		}
		if (DefendExp != 0)
		{
			num ^= DefendExp.GetHashCode();
		}
		num ^= DefensiveInfos_.GetHashCode();
		num ^= Opponents_.GetHashCode();
		num ^= AttackActionInfos_.GetHashCode();
		num ^= CompletedAchievementIds_.GetHashCode();
		num ^= DefendAchievementId2SuccessTimes_.GetHashCode();
		num ^= DefendAchievementReceivedIds_.GetHashCode();
		if (CurDefensiveBattleMapId != 0)
		{
			num ^= CurDefensiveBattleMapId.GetHashCode();
		}
		num ^= NextLevelRewardBattleMapIds_.GetHashCode();
		if (SharedBattleRecordTimes != 0)
		{
			num ^= SharedBattleRecordTimes.GetHashCode();
		}
		if (MineRank != 0)
		{
			num ^= MineRank.GetHashCode();
		}
		if (IsFirstRobotCompleted)
		{
			num ^= IsFirstRobotCompleted.GetHashCode();
		}
		if (IsRoundRobin)
		{
			num ^= IsRoundRobin.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (TodaySweepCount != 0)
		{
			num ^= TodaySweepCount.GetHashCode();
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
		if (IsInitialized)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsInitialized);
		}
		if (Season != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Season);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		RewardReceivedLevel_.WriteTo(_1, _repeated_RewardReceivedLevel_codec);
		if (Exp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Exp);
		}
		OwnBattleIds_.WriteTo(_1, _repeated_OwnBattleIds_codec);
		if (BetCoin != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BetCoin);
		}
		if (ArenaLevelId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ArenaLevelId);
		}
		if (ArenaPoints != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ArenaPoints);
		}
		if (VictoryPoints != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(VictoryPoints);
		}
		ReceivedVictoryPointsRewardIndexs_.WriteTo(_1, _repeated_ReceivedVictoryPointsRewardIndexs_codec);
		if (WeekLastFlushTime != 0L)
		{
			_1.WriteRawTag(96);
			_1.WriteInt64(WeekLastFlushTime);
		}
		if (ArenaTicketCount != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ArenaTicketCount);
		}
		if (ManualFlushOpponentTimes != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(ManualFlushOpponentTimes);
		}
		if (BoughtTicketTimes != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(BoughtTicketTimes);
		}
		if (ThisWeekTotalBattleTimes != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(ThisWeekTotalBattleTimes);
		}
		if (ThisWeekVictoryTimes != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(ThisWeekVictoryTimes);
		}
		if (ConsecutiveVictoryTimes != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(ConsecutiveVictoryTimes);
		}
		if (NextFlushOpponentTime != 0L)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt64(NextFlushOpponentTime);
		}
		if (DefendExp != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(DefendExp);
		}
		DefensiveInfos_.WriteTo(_1, _repeated_DefensiveInfos_codec);
		Opponents_.WriteTo(_1, _repeated_Opponents_codec);
		AttackActionInfos_.WriteTo(_1, _repeated_AttackActionInfos_codec);
		CompletedAchievementIds_.WriteTo(_1, _repeated_CompletedAchievementIds_codec);
		DefendAchievementId2SuccessTimes_.WriteTo(_1, _repeated_DefendAchievementId2SuccessTimes_codec);
		DefendAchievementReceivedIds_.WriteTo(_1, _repeated_DefendAchievementReceivedIds_codec);
		if (CurDefensiveBattleMapId != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(CurDefensiveBattleMapId);
		}
		NextLevelRewardBattleMapIds_.WriteTo(_1, _repeated_NextLevelRewardBattleMapIds_codec);
		if (SharedBattleRecordTimes != 0)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt32(SharedBattleRecordTimes);
		}
		if (MineRank != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(MineRank);
		}
		if (IsFirstRobotCompleted)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteBool(IsFirstRobotCompleted);
		}
		if (IsRoundRobin)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteBool(IsRoundRobin);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteInt32(Round);
		}
		if (TodaySweepCount != 0)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteInt32(TodaySweepCount);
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
		if (IsInitialized)
		{
			num += 2;
		}
		if (Season != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Season);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += RewardReceivedLevel_.CalculateSize(_repeated_RewardReceivedLevel_codec);
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += OwnBattleIds_.CalculateSize(_repeated_OwnBattleIds_codec);
		if (BetCoin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BetCoin);
		}
		if (ArenaLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaLevelId);
		}
		if (ArenaPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaPoints);
		}
		if (VictoryPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VictoryPoints);
		}
		num += ReceivedVictoryPointsRewardIndexs_.CalculateSize(_repeated_ReceivedVictoryPointsRewardIndexs_codec);
		if (WeekLastFlushTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeekLastFlushTime);
		}
		if (ArenaTicketCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaTicketCount);
		}
		if (ManualFlushOpponentTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualFlushOpponentTimes);
		}
		if (BoughtTicketTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoughtTicketTimes);
		}
		if (ThisWeekTotalBattleTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ThisWeekTotalBattleTimes);
		}
		if (ThisWeekVictoryTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ThisWeekVictoryTimes);
		}
		if (ConsecutiveVictoryTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ConsecutiveVictoryTimes);
		}
		if (NextFlushOpponentTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(NextFlushOpponentTime);
		}
		if (DefendExp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefendExp);
		}
		num += DefensiveInfos_.CalculateSize(_repeated_DefensiveInfos_codec);
		num += Opponents_.CalculateSize(_repeated_Opponents_codec);
		num += AttackActionInfos_.CalculateSize(_repeated_AttackActionInfos_codec);
		num += CompletedAchievementIds_.CalculateSize(_repeated_CompletedAchievementIds_codec);
		num += DefendAchievementId2SuccessTimes_.CalculateSize(_repeated_DefendAchievementId2SuccessTimes_codec);
		num += DefendAchievementReceivedIds_.CalculateSize(_repeated_DefendAchievementReceivedIds_codec);
		if (CurDefensiveBattleMapId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurDefensiveBattleMapId);
		}
		num += NextLevelRewardBattleMapIds_.CalculateSize(_repeated_NextLevelRewardBattleMapIds_codec);
		if (SharedBattleRecordTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SharedBattleRecordTimes);
		}
		if (MineRank != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MineRank);
		}
		if (IsFirstRobotCompleted)
		{
			num += 3;
		}
		if (IsRoundRobin)
		{
			num += 3;
		}
		if (Round != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (TodaySweepCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TodaySweepCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaPlayerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.IsInitialized)
			{
				IsInitialized = _1.IsInitialized;
			}
			if (_1.Season != 0)
			{
				Season = _1.Season;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			RewardReceivedLevel_.Add(_1.RewardReceivedLevel_);
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			OwnBattleIds_.Add(_1.OwnBattleIds_);
			if (_1.BetCoin != 0)
			{
				BetCoin = _1.BetCoin;
			}
			if (_1.ArenaLevelId != 0)
			{
				ArenaLevelId = _1.ArenaLevelId;
			}
			if (_1.ArenaPoints != 0)
			{
				ArenaPoints = _1.ArenaPoints;
			}
			if (_1.VictoryPoints != 0)
			{
				VictoryPoints = _1.VictoryPoints;
			}
			ReceivedVictoryPointsRewardIndexs_.Add(_1.ReceivedVictoryPointsRewardIndexs_);
			if (_1.WeekLastFlushTime != 0L)
			{
				WeekLastFlushTime = _1.WeekLastFlushTime;
			}
			if (_1.ArenaTicketCount != 0)
			{
				ArenaTicketCount = _1.ArenaTicketCount;
			}
			if (_1.ManualFlushOpponentTimes != 0)
			{
				ManualFlushOpponentTimes = _1.ManualFlushOpponentTimes;
			}
			if (_1.BoughtTicketTimes != 0)
			{
				BoughtTicketTimes = _1.BoughtTicketTimes;
			}
			if (_1.ThisWeekTotalBattleTimes != 0)
			{
				ThisWeekTotalBattleTimes = _1.ThisWeekTotalBattleTimes;
			}
			if (_1.ThisWeekVictoryTimes != 0)
			{
				ThisWeekVictoryTimes = _1.ThisWeekVictoryTimes;
			}
			if (_1.ConsecutiveVictoryTimes != 0)
			{
				ConsecutiveVictoryTimes = _1.ConsecutiveVictoryTimes;
			}
			if (_1.NextFlushOpponentTime != 0L)
			{
				NextFlushOpponentTime = _1.NextFlushOpponentTime;
			}
			if (_1.DefendExp != 0)
			{
				DefendExp = _1.DefendExp;
			}
			DefensiveInfos_.Add(_1.DefensiveInfos_);
			Opponents_.Add(_1.Opponents_);
			AttackActionInfos_.Add(_1.AttackActionInfos_);
			CompletedAchievementIds_.Add(_1.CompletedAchievementIds_);
			DefendAchievementId2SuccessTimes_.Add(_1.DefendAchievementId2SuccessTimes_);
			DefendAchievementReceivedIds_.Add(_1.DefendAchievementReceivedIds_);
			if (_1.CurDefensiveBattleMapId != 0)
			{
				CurDefensiveBattleMapId = _1.CurDefensiveBattleMapId;
			}
			NextLevelRewardBattleMapIds_.Add(_1.NextLevelRewardBattleMapIds_);
			if (_1.SharedBattleRecordTimes != 0)
			{
				SharedBattleRecordTimes = _1.SharedBattleRecordTimes;
			}
			if (_1.MineRank != 0)
			{
				MineRank = _1.MineRank;
			}
			if (_1.IsFirstRobotCompleted)
			{
				IsFirstRobotCompleted = _1.IsFirstRobotCompleted;
			}
			if (_1.IsRoundRobin)
			{
				IsRoundRobin = _1.IsRoundRobin;
			}
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.TodaySweepCount != 0)
			{
				TodaySweepCount = _1.TodaySweepCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				IsInitialized = _1.ReadBool();
				break;
			case 16u:
				Season = _1.ReadInt32();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RewardReceivedLevel_.AddEntriesFrom(_1, _repeated_RewardReceivedLevel_codec);
				break;
			case 40u:
				Exp = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				OwnBattleIds_.AddEntriesFrom(_1, _repeated_OwnBattleIds_codec);
				break;
			case 56u:
				BetCoin = _1.ReadInt32();
				break;
			case 64u:
				ArenaLevelId = _1.ReadInt32();
				break;
			case 72u:
				ArenaPoints = _1.ReadInt32();
				break;
			case 80u:
				VictoryPoints = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
				ReceivedVictoryPointsRewardIndexs_.AddEntriesFrom(_1, _repeated_ReceivedVictoryPointsRewardIndexs_codec);
				break;
			case 96u:
				WeekLastFlushTime = _1.ReadInt64();
				break;
			case 104u:
				ArenaTicketCount = _1.ReadInt32();
				break;
			case 112u:
				ManualFlushOpponentTimes = _1.ReadInt32();
				break;
			case 120u:
				BoughtTicketTimes = _1.ReadInt32();
				break;
			case 128u:
				ThisWeekTotalBattleTimes = _1.ReadInt32();
				break;
			case 136u:
				ThisWeekVictoryTimes = _1.ReadInt32();
				break;
			case 144u:
				ConsecutiveVictoryTimes = _1.ReadInt32();
				break;
			case 152u:
				NextFlushOpponentTime = _1.ReadInt64();
				break;
			case 160u:
				DefendExp = _1.ReadInt32();
				break;
			case 170u:
				DefensiveInfos_.AddEntriesFrom(_1, _repeated_DefensiveInfos_codec);
				break;
			case 178u:
				Opponents_.AddEntriesFrom(_1, _repeated_Opponents_codec);
				break;
			case 186u:
				AttackActionInfos_.AddEntriesFrom(_1, _repeated_AttackActionInfos_codec);
				break;
			case 192u:
			case 194u:
				CompletedAchievementIds_.AddEntriesFrom(_1, _repeated_CompletedAchievementIds_codec);
				break;
			case 202u:
				DefendAchievementId2SuccessTimes_.AddEntriesFrom(_1, _repeated_DefendAchievementId2SuccessTimes_codec);
				break;
			case 208u:
			case 210u:
				DefendAchievementReceivedIds_.AddEntriesFrom(_1, _repeated_DefendAchievementReceivedIds_codec);
				break;
			case 216u:
				CurDefensiveBattleMapId = _1.ReadInt32();
				break;
			case 224u:
			case 226u:
				NextLevelRewardBattleMapIds_.AddEntriesFrom(_1, _repeated_NextLevelRewardBattleMapIds_codec);
				break;
			case 232u:
				SharedBattleRecordTimes = _1.ReadInt32();
				break;
			case 240u:
				MineRank = _1.ReadInt32();
				break;
			case 248u:
				IsFirstRobotCompleted = _1.ReadBool();
				break;
			case 256u:
				IsRoundRobin = _1.ReadBool();
				break;
			case 264u:
				Round = _1.ReadInt32();
				break;
			case 272u:
				TodaySweepCount = _1.ReadInt32();
				break;
			}
		}
	}
}
