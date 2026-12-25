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
	public ProArenaPlayerInfo(ProArenaPlayerInfo p1)
		: this()
	{
		IsInitialized_ = p1.IsInitialized_;
		Season_ = p1.Season_;
		Level_ = p1.Level_;
		RewardReceivedLevel_ = p1.RewardReceivedLevel_.Clone();
		Exp_ = p1.Exp_;
		OwnBattleIds_ = p1.OwnBattleIds_.Clone();
		BetCoin_ = p1.BetCoin_;
		ArenaLevelId_ = p1.ArenaLevelId_;
		ArenaPoints_ = p1.ArenaPoints_;
		VictoryPoints_ = p1.VictoryPoints_;
		ReceivedVictoryPointsRewardIndexs_ = p1.ReceivedVictoryPointsRewardIndexs_.Clone();
		WeekLastFlushTime_ = p1.WeekLastFlushTime_;
		ArenaTicketCount_ = p1.ArenaTicketCount_;
		ManualFlushOpponentTimes_ = p1.ManualFlushOpponentTimes_;
		BoughtTicketTimes_ = p1.BoughtTicketTimes_;
		ThisWeekTotalBattleTimes_ = p1.ThisWeekTotalBattleTimes_;
		ThisWeekVictoryTimes_ = p1.ThisWeekVictoryTimes_;
		ConsecutiveVictoryTimes_ = p1.ConsecutiveVictoryTimes_;
		NextFlushOpponentTime_ = p1.NextFlushOpponentTime_;
		DefendExp_ = p1.DefendExp_;
		DefensiveInfos_ = p1.DefensiveInfos_.Clone();
		Opponents_ = p1.Opponents_.Clone();
		AttackActionInfos_ = p1.AttackActionInfos_.Clone();
		CompletedAchievementIds_ = p1.CompletedAchievementIds_.Clone();
		DefendAchievementId2SuccessTimes_ = p1.DefendAchievementId2SuccessTimes_.Clone();
		DefendAchievementReceivedIds_ = p1.DefendAchievementReceivedIds_.Clone();
		CurDefensiveBattleMapId_ = p1.CurDefensiveBattleMapId_;
		NextLevelRewardBattleMapIds_ = p1.NextLevelRewardBattleMapIds_.Clone();
		SharedBattleRecordTimes_ = p1.SharedBattleRecordTimes_;
		MineRank_ = p1.MineRank_;
		IsFirstRobotCompleted_ = p1.IsFirstRobotCompleted_;
		IsRoundRobin_ = p1.IsRoundRobin_;
		Round_ = p1.Round_;
		TodaySweepCount_ = p1.TodaySweepCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerInfo Clone()
	{
		return new ProArenaPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaPlayerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsInitialized != p1.IsInitialized)
		{
			return false;
		}
		if (Season != p1.Season)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!RewardReceivedLevel_.Equals(p1.RewardReceivedLevel_))
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (!OwnBattleIds_.Equals(p1.OwnBattleIds_))
		{
			return false;
		}
		if (BetCoin != p1.BetCoin)
		{
			return false;
		}
		if (ArenaLevelId != p1.ArenaLevelId)
		{
			return false;
		}
		if (ArenaPoints != p1.ArenaPoints)
		{
			return false;
		}
		if (VictoryPoints != p1.VictoryPoints)
		{
			return false;
		}
		if (!ReceivedVictoryPointsRewardIndexs_.Equals(p1.ReceivedVictoryPointsRewardIndexs_))
		{
			return false;
		}
		if (WeekLastFlushTime != p1.WeekLastFlushTime)
		{
			return false;
		}
		if (ArenaTicketCount != p1.ArenaTicketCount)
		{
			return false;
		}
		if (ManualFlushOpponentTimes != p1.ManualFlushOpponentTimes)
		{
			return false;
		}
		if (BoughtTicketTimes != p1.BoughtTicketTimes)
		{
			return false;
		}
		if (ThisWeekTotalBattleTimes != p1.ThisWeekTotalBattleTimes)
		{
			return false;
		}
		if (ThisWeekVictoryTimes != p1.ThisWeekVictoryTimes)
		{
			return false;
		}
		if (ConsecutiveVictoryTimes != p1.ConsecutiveVictoryTimes)
		{
			return false;
		}
		if (NextFlushOpponentTime != p1.NextFlushOpponentTime)
		{
			return false;
		}
		if (DefendExp != p1.DefendExp)
		{
			return false;
		}
		if (!DefensiveInfos_.Equals(p1.DefensiveInfos_))
		{
			return false;
		}
		if (!Opponents_.Equals(p1.Opponents_))
		{
			return false;
		}
		if (!AttackActionInfos_.Equals(p1.AttackActionInfos_))
		{
			return false;
		}
		if (!CompletedAchievementIds_.Equals(p1.CompletedAchievementIds_))
		{
			return false;
		}
		if (!DefendAchievementId2SuccessTimes_.Equals(p1.DefendAchievementId2SuccessTimes_))
		{
			return false;
		}
		if (!DefendAchievementReceivedIds_.Equals(p1.DefendAchievementReceivedIds_))
		{
			return false;
		}
		if (CurDefensiveBattleMapId != p1.CurDefensiveBattleMapId)
		{
			return false;
		}
		if (!NextLevelRewardBattleMapIds_.Equals(p1.NextLevelRewardBattleMapIds_))
		{
			return false;
		}
		if (SharedBattleRecordTimes != p1.SharedBattleRecordTimes)
		{
			return false;
		}
		if (MineRank != p1.MineRank)
		{
			return false;
		}
		if (IsFirstRobotCompleted != p1.IsFirstRobotCompleted)
		{
			return false;
		}
		if (IsRoundRobin != p1.IsRoundRobin)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (TodaySweepCount != p1.TodaySweepCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (IsInitialized)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsInitialized);
		}
		if (Season != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Season);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		RewardReceivedLevel_.WriteTo(p1, _repeated_RewardReceivedLevel_codec);
		if (Exp != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Exp);
		}
		OwnBattleIds_.WriteTo(p1, _repeated_OwnBattleIds_codec);
		if (BetCoin != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BetCoin);
		}
		if (ArenaLevelId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ArenaLevelId);
		}
		if (ArenaPoints != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ArenaPoints);
		}
		if (VictoryPoints != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(VictoryPoints);
		}
		ReceivedVictoryPointsRewardIndexs_.WriteTo(p1, _repeated_ReceivedVictoryPointsRewardIndexs_codec);
		if (WeekLastFlushTime != 0L)
		{
			p1.WriteRawTag(96);
			p1.WriteInt64(WeekLastFlushTime);
		}
		if (ArenaTicketCount != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(ArenaTicketCount);
		}
		if (ManualFlushOpponentTimes != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(ManualFlushOpponentTimes);
		}
		if (BoughtTicketTimes != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(BoughtTicketTimes);
		}
		if (ThisWeekTotalBattleTimes != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(ThisWeekTotalBattleTimes);
		}
		if (ThisWeekVictoryTimes != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(ThisWeekVictoryTimes);
		}
		if (ConsecutiveVictoryTimes != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(ConsecutiveVictoryTimes);
		}
		if (NextFlushOpponentTime != 0L)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt64(NextFlushOpponentTime);
		}
		if (DefendExp != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(DefendExp);
		}
		DefensiveInfos_.WriteTo(p1, _repeated_DefensiveInfos_codec);
		Opponents_.WriteTo(p1, _repeated_Opponents_codec);
		AttackActionInfos_.WriteTo(p1, _repeated_AttackActionInfos_codec);
		CompletedAchievementIds_.WriteTo(p1, _repeated_CompletedAchievementIds_codec);
		DefendAchievementId2SuccessTimes_.WriteTo(p1, _repeated_DefendAchievementId2SuccessTimes_codec);
		DefendAchievementReceivedIds_.WriteTo(p1, _repeated_DefendAchievementReceivedIds_codec);
		if (CurDefensiveBattleMapId != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(CurDefensiveBattleMapId);
		}
		NextLevelRewardBattleMapIds_.WriteTo(p1, _repeated_NextLevelRewardBattleMapIds_codec);
		if (SharedBattleRecordTimes != 0)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt32(SharedBattleRecordTimes);
		}
		if (MineRank != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(MineRank);
		}
		if (IsFirstRobotCompleted)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteBool(IsFirstRobotCompleted);
		}
		if (IsRoundRobin)
		{
			p1.WriteRawTag(128, 2);
			p1.WriteBool(IsRoundRobin);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(136, 2);
			p1.WriteInt32(Round);
		}
		if (TodaySweepCount != 0)
		{
			p1.WriteRawTag(144, 2);
			p1.WriteInt32(TodaySweepCount);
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
	public void MergeFrom(ProArenaPlayerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.IsInitialized)
			{
				IsInitialized = p1.IsInitialized;
			}
			if (p1.Season != 0)
			{
				Season = p1.Season;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			RewardReceivedLevel_.Add(p1.RewardReceivedLevel_);
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			OwnBattleIds_.Add(p1.OwnBattleIds_);
			if (p1.BetCoin != 0)
			{
				BetCoin = p1.BetCoin;
			}
			if (p1.ArenaLevelId != 0)
			{
				ArenaLevelId = p1.ArenaLevelId;
			}
			if (p1.ArenaPoints != 0)
			{
				ArenaPoints = p1.ArenaPoints;
			}
			if (p1.VictoryPoints != 0)
			{
				VictoryPoints = p1.VictoryPoints;
			}
			ReceivedVictoryPointsRewardIndexs_.Add(p1.ReceivedVictoryPointsRewardIndexs_);
			if (p1.WeekLastFlushTime != 0L)
			{
				WeekLastFlushTime = p1.WeekLastFlushTime;
			}
			if (p1.ArenaTicketCount != 0)
			{
				ArenaTicketCount = p1.ArenaTicketCount;
			}
			if (p1.ManualFlushOpponentTimes != 0)
			{
				ManualFlushOpponentTimes = p1.ManualFlushOpponentTimes;
			}
			if (p1.BoughtTicketTimes != 0)
			{
				BoughtTicketTimes = p1.BoughtTicketTimes;
			}
			if (p1.ThisWeekTotalBattleTimes != 0)
			{
				ThisWeekTotalBattleTimes = p1.ThisWeekTotalBattleTimes;
			}
			if (p1.ThisWeekVictoryTimes != 0)
			{
				ThisWeekVictoryTimes = p1.ThisWeekVictoryTimes;
			}
			if (p1.ConsecutiveVictoryTimes != 0)
			{
				ConsecutiveVictoryTimes = p1.ConsecutiveVictoryTimes;
			}
			if (p1.NextFlushOpponentTime != 0L)
			{
				NextFlushOpponentTime = p1.NextFlushOpponentTime;
			}
			if (p1.DefendExp != 0)
			{
				DefendExp = p1.DefendExp;
			}
			DefensiveInfos_.Add(p1.DefensiveInfos_);
			Opponents_.Add(p1.Opponents_);
			AttackActionInfos_.Add(p1.AttackActionInfos_);
			CompletedAchievementIds_.Add(p1.CompletedAchievementIds_);
			DefendAchievementId2SuccessTimes_.Add(p1.DefendAchievementId2SuccessTimes_);
			DefendAchievementReceivedIds_.Add(p1.DefendAchievementReceivedIds_);
			if (p1.CurDefensiveBattleMapId != 0)
			{
				CurDefensiveBattleMapId = p1.CurDefensiveBattleMapId;
			}
			NextLevelRewardBattleMapIds_.Add(p1.NextLevelRewardBattleMapIds_);
			if (p1.SharedBattleRecordTimes != 0)
			{
				SharedBattleRecordTimes = p1.SharedBattleRecordTimes;
			}
			if (p1.MineRank != 0)
			{
				MineRank = p1.MineRank;
			}
			if (p1.IsFirstRobotCompleted)
			{
				IsFirstRobotCompleted = p1.IsFirstRobotCompleted;
			}
			if (p1.IsRoundRobin)
			{
				IsRoundRobin = p1.IsRoundRobin;
			}
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			if (p1.TodaySweepCount != 0)
			{
				TodaySweepCount = p1.TodaySweepCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				IsInitialized = p1.ReadBool();
				break;
			case 16u:
				Season = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RewardReceivedLevel_.AddEntriesFrom(p1, _repeated_RewardReceivedLevel_codec);
				break;
			case 40u:
				Exp = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				OwnBattleIds_.AddEntriesFrom(p1, _repeated_OwnBattleIds_codec);
				break;
			case 56u:
				BetCoin = p1.ReadInt32();
				break;
			case 64u:
				ArenaLevelId = p1.ReadInt32();
				break;
			case 72u:
				ArenaPoints = p1.ReadInt32();
				break;
			case 80u:
				VictoryPoints = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				ReceivedVictoryPointsRewardIndexs_.AddEntriesFrom(p1, _repeated_ReceivedVictoryPointsRewardIndexs_codec);
				break;
			case 96u:
				WeekLastFlushTime = p1.ReadInt64();
				break;
			case 104u:
				ArenaTicketCount = p1.ReadInt32();
				break;
			case 112u:
				ManualFlushOpponentTimes = p1.ReadInt32();
				break;
			case 120u:
				BoughtTicketTimes = p1.ReadInt32();
				break;
			case 128u:
				ThisWeekTotalBattleTimes = p1.ReadInt32();
				break;
			case 136u:
				ThisWeekVictoryTimes = p1.ReadInt32();
				break;
			case 144u:
				ConsecutiveVictoryTimes = p1.ReadInt32();
				break;
			case 152u:
				NextFlushOpponentTime = p1.ReadInt64();
				break;
			case 160u:
				DefendExp = p1.ReadInt32();
				break;
			case 170u:
				DefensiveInfos_.AddEntriesFrom(p1, _repeated_DefensiveInfos_codec);
				break;
			case 178u:
				Opponents_.AddEntriesFrom(p1, _repeated_Opponents_codec);
				break;
			case 186u:
				AttackActionInfos_.AddEntriesFrom(p1, _repeated_AttackActionInfos_codec);
				break;
			case 192u:
			case 194u:
				CompletedAchievementIds_.AddEntriesFrom(p1, _repeated_CompletedAchievementIds_codec);
				break;
			case 202u:
				DefendAchievementId2SuccessTimes_.AddEntriesFrom(p1, _repeated_DefendAchievementId2SuccessTimes_codec);
				break;
			case 208u:
			case 210u:
				DefendAchievementReceivedIds_.AddEntriesFrom(p1, _repeated_DefendAchievementReceivedIds_codec);
				break;
			case 216u:
				CurDefensiveBattleMapId = p1.ReadInt32();
				break;
			case 224u:
			case 226u:
				NextLevelRewardBattleMapIds_.AddEntriesFrom(p1, _repeated_NextLevelRewardBattleMapIds_codec);
				break;
			case 232u:
				SharedBattleRecordTimes = p1.ReadInt32();
				break;
			case 240u:
				MineRank = p1.ReadInt32();
				break;
			case 248u:
				IsFirstRobotCompleted = p1.ReadBool();
				break;
			case 256u:
				IsRoundRobin = p1.ReadBool();
				break;
			case 264u:
				Round = p1.ReadInt32();
				break;
			case 272u:
				TodaySweepCount = p1.ReadInt32();
				break;
			}
		}
	}
}
