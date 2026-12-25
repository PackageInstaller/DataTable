using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectSeasonInfo : IMessage<ProSBSectSeasonInfo>, IMessage, IEquatable<ProSBSectSeasonInfo>, IDeepCloneable<ProSBSectSeasonInfo>
{
	private static readonly MessageParser<ProSBSectSeasonInfo> _parser = new MessageParser<ProSBSectSeasonInfo>(() => new ProSBSectSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int IsJoinSeasonFieldNumber = 2;

	private bool IsJoinSeason_;

	public const int JoinSeasonDateFieldNumber = 3;

	private long JoinSeasonDate_;

	public const int CurChallengeNumFieldNumber = 4;

	private int CurChallengeNum_;

	public const int CityInfosFieldNumber = 5;

	private static readonly FieldCodec<ProSBSectCityInfo> _repeated_CityInfos_codec = FieldCodec.ForMessage(42u, ProSBSectCityInfo.Parser);

	private readonly RepeatedField<ProSBSectCityInfo> CityInfos_ = new RepeatedField<ProSBSectCityInfo>();

	public const int HasGotDefenceRewardFieldNumber = 6;

	private bool HasGotDefenceReward_;

	public const int FormationCharactersFieldNumber = 7;

	private static readonly FieldCodec<ProDictionary> _repeated_FormationCharacters_codec = FieldCodec.ForMessage(58u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> FormationCharacters_ = new RepeatedField<ProDictionary>();

	public const int DefenceInfoFieldNumber = 8;

	private ProSBSectDefenceInfo DefenceInfo_;

	public const int FirstMatchFieldNumber = 9;

	private bool FirstMatch_;

	public const int ForceReachMatchRobotNumFieldNumber = 10;

	private int ForceReachMatchRobotNum_;

	public const int ForceBattleFailRobotNumFieldNumber = 11;

	private int ForceBattleFailRobotNum_;

	public const int BattleFailForceRangeFieldNumber = 12;

	private int BattleFailForceRange_;

	public const int BattleFailNumOfForceRangeFieldNumber = 13;

	private int BattleFailNumOfForceRange_;

	public const int RepeatMatchIgnoreFieldNumber = 14;

	private static readonly FieldCodec<ProStr2IntPair> _repeated_RepeatMatchIgnore_codec = FieldCodec.ForMessage(114u, ProStr2IntPair.Parser);

	private readonly RepeatedField<ProStr2IntPair> RepeatMatchIgnore_ = new RepeatedField<ProStr2IntPair>();

	public const int RepeatBattleIgnoreFieldNumber = 15;

	private static readonly FieldCodec<ProStr2IntPair> _repeated_RepeatBattleIgnore_codec = FieldCodec.ForMessage(122u, ProStr2IntPair.Parser);

	private readonly RepeatedField<ProStr2IntPair> RepeatBattleIgnore_ = new RepeatedField<ProStr2IntPair>();

	public const int ChallengeInfoFieldNumber = 16;

	private ProSBSectChallengeInfo ChallengeInfo_;

	public const int HuanShouSeasonInfoFieldNumber = 17;

	private ProSBSectHuanShouSeasonInfo HuanShouSeasonInfo_;

	public const int GiveUpChallengeNumFieldNumber = 18;

	private int GiveUpChallengeNum_;

	public const int ChallengeCoolDownEndFieldNumber = 19;

	private long ChallengeCoolDownEnd_;

	public const int ChallengeRestoreDayFieldNumber = 20;

	private long ChallengeRestoreDay_;

	public const int ReportIdsFieldNumber = 21;

	private static readonly FieldCodec<ulong> _repeated_ReportIds_codec = FieldCodec.ForUInt64(170u);

	private readonly RepeatedField<ulong> ReportIds_ = new RepeatedField<ulong>();

	public const int LastReportUpdateTimeFieldNumber = 22;

	private long LastReportUpdateTime_;

	public const int ReportTodaySharedNumFieldNumber = 23;

	private int ReportTodaySharedNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsJoinSeason
	{
		get
		{
			return IsJoinSeason_;
		}
		set
		{
			IsJoinSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JoinSeasonDate
	{
		get
		{
			return JoinSeasonDate_;
		}
		set
		{
			JoinSeasonDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurChallengeNum
	{
		get
		{
			return CurChallengeNum_;
		}
		set
		{
			CurChallengeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectCityInfo> CityInfos => CityInfos_;

	[DebuggerNonUserCode]
	public bool HasGotDefenceReward
	{
		get
		{
			return HasGotDefenceReward_;
		}
		set
		{
			HasGotDefenceReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> FormationCharacters => FormationCharacters_;

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo DefenceInfo
	{
		get
		{
			return DefenceInfo_;
		}
		set
		{
			DefenceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstMatch
	{
		get
		{
			return FirstMatch_;
		}
		set
		{
			FirstMatch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ForceReachMatchRobotNum
	{
		get
		{
			return ForceReachMatchRobotNum_;
		}
		set
		{
			ForceReachMatchRobotNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ForceBattleFailRobotNum
	{
		get
		{
			return ForceBattleFailRobotNum_;
		}
		set
		{
			ForceBattleFailRobotNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleFailForceRange
	{
		get
		{
			return BattleFailForceRange_;
		}
		set
		{
			BattleFailForceRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleFailNumOfForceRange
	{
		get
		{
			return BattleFailNumOfForceRange_;
		}
		set
		{
			BattleFailNumOfForceRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProStr2IntPair> RepeatMatchIgnore => RepeatMatchIgnore_;

	[DebuggerNonUserCode]
	public RepeatedField<ProStr2IntPair> RepeatBattleIgnore => RepeatBattleIgnore_;

	[DebuggerNonUserCode]
	public ProSBSectChallengeInfo ChallengeInfo
	{
		get
		{
			return ChallengeInfo_;
		}
		set
		{
			ChallengeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSeasonInfo HuanShouSeasonInfo
	{
		get
		{
			return HuanShouSeasonInfo_;
		}
		set
		{
			HuanShouSeasonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiveUpChallengeNum
	{
		get
		{
			return GiveUpChallengeNum_;
		}
		set
		{
			GiveUpChallengeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ChallengeCoolDownEnd
	{
		get
		{
			return ChallengeCoolDownEnd_;
		}
		set
		{
			ChallengeCoolDownEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ChallengeRestoreDay
	{
		get
		{
			return ChallengeRestoreDay_;
		}
		set
		{
			ChallengeRestoreDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ulong> ReportIds => ReportIds_;

	[DebuggerNonUserCode]
	public long LastReportUpdateTime
	{
		get
		{
			return LastReportUpdateTime_;
		}
		set
		{
			LastReportUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReportTodaySharedNum
	{
		get
		{
			return ReportTodaySharedNum_;
		}
		set
		{
			ReportTodaySharedNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectSeasonInfo(ProSBSectSeasonInfo p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		IsJoinSeason_ = p1.IsJoinSeason_;
		JoinSeasonDate_ = p1.JoinSeasonDate_;
		CurChallengeNum_ = p1.CurChallengeNum_;
		CityInfos_ = p1.CityInfos_.Clone();
		HasGotDefenceReward_ = p1.HasGotDefenceReward_;
		FormationCharacters_ = p1.FormationCharacters_.Clone();
		DefenceInfo_ = ((p1.DefenceInfo_ != null) ? p1.DefenceInfo_.Clone() : null);
		FirstMatch_ = p1.FirstMatch_;
		ForceReachMatchRobotNum_ = p1.ForceReachMatchRobotNum_;
		ForceBattleFailRobotNum_ = p1.ForceBattleFailRobotNum_;
		BattleFailForceRange_ = p1.BattleFailForceRange_;
		BattleFailNumOfForceRange_ = p1.BattleFailNumOfForceRange_;
		RepeatMatchIgnore_ = p1.RepeatMatchIgnore_.Clone();
		RepeatBattleIgnore_ = p1.RepeatBattleIgnore_.Clone();
		ChallengeInfo_ = ((p1.ChallengeInfo_ != null) ? p1.ChallengeInfo_.Clone() : null);
		HuanShouSeasonInfo_ = ((p1.HuanShouSeasonInfo_ != null) ? p1.HuanShouSeasonInfo_.Clone() : null);
		GiveUpChallengeNum_ = p1.GiveUpChallengeNum_;
		ChallengeCoolDownEnd_ = p1.ChallengeCoolDownEnd_;
		ChallengeRestoreDay_ = p1.ChallengeRestoreDay_;
		ReportIds_ = p1.ReportIds_.Clone();
		LastReportUpdateTime_ = p1.LastReportUpdateTime_;
		ReportTodaySharedNum_ = p1.ReportTodaySharedNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectSeasonInfo Clone()
	{
		return new ProSBSectSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectSeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (IsJoinSeason != p1.IsJoinSeason)
		{
			return false;
		}
		if (JoinSeasonDate != p1.JoinSeasonDate)
		{
			return false;
		}
		if (CurChallengeNum != p1.CurChallengeNum)
		{
			return false;
		}
		if (!CityInfos_.Equals(p1.CityInfos_))
		{
			return false;
		}
		if (HasGotDefenceReward != p1.HasGotDefenceReward)
		{
			return false;
		}
		if (!FormationCharacters_.Equals(p1.FormationCharacters_))
		{
			return false;
		}
		if (!object.Equals(DefenceInfo, p1.DefenceInfo))
		{
			return false;
		}
		if (FirstMatch != p1.FirstMatch)
		{
			return false;
		}
		if (ForceReachMatchRobotNum != p1.ForceReachMatchRobotNum)
		{
			return false;
		}
		if (ForceBattleFailRobotNum != p1.ForceBattleFailRobotNum)
		{
			return false;
		}
		if (BattleFailForceRange != p1.BattleFailForceRange)
		{
			return false;
		}
		if (BattleFailNumOfForceRange != p1.BattleFailNumOfForceRange)
		{
			return false;
		}
		if (!RepeatMatchIgnore_.Equals(p1.RepeatMatchIgnore_))
		{
			return false;
		}
		if (!RepeatBattleIgnore_.Equals(p1.RepeatBattleIgnore_))
		{
			return false;
		}
		if (!object.Equals(ChallengeInfo, p1.ChallengeInfo))
		{
			return false;
		}
		if (!object.Equals(HuanShouSeasonInfo, p1.HuanShouSeasonInfo))
		{
			return false;
		}
		if (GiveUpChallengeNum != p1.GiveUpChallengeNum)
		{
			return false;
		}
		if (ChallengeCoolDownEnd != p1.ChallengeCoolDownEnd)
		{
			return false;
		}
		if (ChallengeRestoreDay != p1.ChallengeRestoreDay)
		{
			return false;
		}
		if (!ReportIds_.Equals(p1.ReportIds_))
		{
			return false;
		}
		if (LastReportUpdateTime != p1.LastReportUpdateTime)
		{
			return false;
		}
		if (ReportTodaySharedNum != p1.ReportTodaySharedNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (IsJoinSeason)
		{
			num ^= IsJoinSeason.GetHashCode();
		}
		if (JoinSeasonDate != 0L)
		{
			num ^= JoinSeasonDate.GetHashCode();
		}
		if (CurChallengeNum != 0)
		{
			num ^= CurChallengeNum.GetHashCode();
		}
		num ^= CityInfos_.GetHashCode();
		if (HasGotDefenceReward)
		{
			num ^= HasGotDefenceReward.GetHashCode();
		}
		num ^= FormationCharacters_.GetHashCode();
		if (DefenceInfo_ != null)
		{
			num ^= DefenceInfo.GetHashCode();
		}
		if (FirstMatch)
		{
			num ^= FirstMatch.GetHashCode();
		}
		if (ForceReachMatchRobotNum != 0)
		{
			num ^= ForceReachMatchRobotNum.GetHashCode();
		}
		if (ForceBattleFailRobotNum != 0)
		{
			num ^= ForceBattleFailRobotNum.GetHashCode();
		}
		if (BattleFailForceRange != 0)
		{
			num ^= BattleFailForceRange.GetHashCode();
		}
		if (BattleFailNumOfForceRange != 0)
		{
			num ^= BattleFailNumOfForceRange.GetHashCode();
		}
		num ^= RepeatMatchIgnore_.GetHashCode();
		num ^= RepeatBattleIgnore_.GetHashCode();
		if (ChallengeInfo_ != null)
		{
			num ^= ChallengeInfo.GetHashCode();
		}
		if (HuanShouSeasonInfo_ != null)
		{
			num ^= HuanShouSeasonInfo.GetHashCode();
		}
		if (GiveUpChallengeNum != 0)
		{
			num ^= GiveUpChallengeNum.GetHashCode();
		}
		if (ChallengeCoolDownEnd != 0L)
		{
			num ^= ChallengeCoolDownEnd.GetHashCode();
		}
		if (ChallengeRestoreDay != 0L)
		{
			num ^= ChallengeRestoreDay.GetHashCode();
		}
		num ^= ReportIds_.GetHashCode();
		if (LastReportUpdateTime != 0L)
		{
			num ^= LastReportUpdateTime.GetHashCode();
		}
		if (ReportTodaySharedNum != 0)
		{
			num ^= ReportTodaySharedNum.GetHashCode();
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
		if (SeasonId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SeasonId);
		}
		if (IsJoinSeason)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsJoinSeason);
		}
		if (JoinSeasonDate != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(JoinSeasonDate);
		}
		if (CurChallengeNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CurChallengeNum);
		}
		CityInfos_.WriteTo(p1, _repeated_CityInfos_codec);
		if (HasGotDefenceReward)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(HasGotDefenceReward);
		}
		FormationCharacters_.WriteTo(p1, _repeated_FormationCharacters_codec);
		if (DefenceInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(DefenceInfo);
		}
		if (FirstMatch)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(FirstMatch);
		}
		if (ForceReachMatchRobotNum != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ForceReachMatchRobotNum);
		}
		if (ForceBattleFailRobotNum != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ForceBattleFailRobotNum);
		}
		if (BattleFailForceRange != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(BattleFailForceRange);
		}
		if (BattleFailNumOfForceRange != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BattleFailNumOfForceRange);
		}
		RepeatMatchIgnore_.WriteTo(p1, _repeated_RepeatMatchIgnore_codec);
		RepeatBattleIgnore_.WriteTo(p1, _repeated_RepeatBattleIgnore_codec);
		if (ChallengeInfo_ != null)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteMessage(ChallengeInfo);
		}
		if (HuanShouSeasonInfo_ != null)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteMessage(HuanShouSeasonInfo);
		}
		if (GiveUpChallengeNum != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(GiveUpChallengeNum);
		}
		if (ChallengeCoolDownEnd != 0L)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt64(ChallengeCoolDownEnd);
		}
		if (ChallengeRestoreDay != 0L)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt64(ChallengeRestoreDay);
		}
		ReportIds_.WriteTo(p1, _repeated_ReportIds_codec);
		if (LastReportUpdateTime != 0L)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt64(LastReportUpdateTime);
		}
		if (ReportTodaySharedNum != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(ReportTodaySharedNum);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (IsJoinSeason)
		{
			num += 2;
		}
		if (JoinSeasonDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JoinSeasonDate);
		}
		if (CurChallengeNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurChallengeNum);
		}
		num += CityInfos_.CalculateSize(_repeated_CityInfos_codec);
		if (HasGotDefenceReward)
		{
			num += 2;
		}
		num += FormationCharacters_.CalculateSize(_repeated_FormationCharacters_codec);
		if (DefenceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenceInfo);
		}
		if (FirstMatch)
		{
			num += 2;
		}
		if (ForceReachMatchRobotNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForceReachMatchRobotNum);
		}
		if (ForceBattleFailRobotNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForceBattleFailRobotNum);
		}
		if (BattleFailForceRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleFailForceRange);
		}
		if (BattleFailNumOfForceRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleFailNumOfForceRange);
		}
		num += RepeatMatchIgnore_.CalculateSize(_repeated_RepeatMatchIgnore_codec);
		num += RepeatBattleIgnore_.CalculateSize(_repeated_RepeatBattleIgnore_codec);
		if (ChallengeInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ChallengeInfo);
		}
		if (HuanShouSeasonInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HuanShouSeasonInfo);
		}
		if (GiveUpChallengeNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GiveUpChallengeNum);
		}
		if (ChallengeCoolDownEnd != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ChallengeCoolDownEnd);
		}
		if (ChallengeRestoreDay != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ChallengeRestoreDay);
		}
		num += ReportIds_.CalculateSize(_repeated_ReportIds_codec);
		if (LastReportUpdateTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastReportUpdateTime);
		}
		if (ReportTodaySharedNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReportTodaySharedNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectSeasonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SeasonId != 0)
		{
			SeasonId = p1.SeasonId;
		}
		if (p1.IsJoinSeason)
		{
			IsJoinSeason = p1.IsJoinSeason;
		}
		if (p1.JoinSeasonDate != 0L)
		{
			JoinSeasonDate = p1.JoinSeasonDate;
		}
		if (p1.CurChallengeNum != 0)
		{
			CurChallengeNum = p1.CurChallengeNum;
		}
		CityInfos_.Add(p1.CityInfos_);
		if (p1.HasGotDefenceReward)
		{
			HasGotDefenceReward = p1.HasGotDefenceReward;
		}
		FormationCharacters_.Add(p1.FormationCharacters_);
		if (p1.DefenceInfo_ != null)
		{
			if (DefenceInfo_ == null)
			{
				DefenceInfo_ = new ProSBSectDefenceInfo();
			}
			DefenceInfo.MergeFrom(p1.DefenceInfo);
		}
		if (p1.FirstMatch)
		{
			FirstMatch = p1.FirstMatch;
		}
		if (p1.ForceReachMatchRobotNum != 0)
		{
			ForceReachMatchRobotNum = p1.ForceReachMatchRobotNum;
		}
		if (p1.ForceBattleFailRobotNum != 0)
		{
			ForceBattleFailRobotNum = p1.ForceBattleFailRobotNum;
		}
		if (p1.BattleFailForceRange != 0)
		{
			BattleFailForceRange = p1.BattleFailForceRange;
		}
		if (p1.BattleFailNumOfForceRange != 0)
		{
			BattleFailNumOfForceRange = p1.BattleFailNumOfForceRange;
		}
		RepeatMatchIgnore_.Add(p1.RepeatMatchIgnore_);
		RepeatBattleIgnore_.Add(p1.RepeatBattleIgnore_);
		if (p1.ChallengeInfo_ != null)
		{
			if (ChallengeInfo_ == null)
			{
				ChallengeInfo_ = new ProSBSectChallengeInfo();
			}
			ChallengeInfo.MergeFrom(p1.ChallengeInfo);
		}
		if (p1.HuanShouSeasonInfo_ != null)
		{
			if (HuanShouSeasonInfo_ == null)
			{
				HuanShouSeasonInfo_ = new ProSBSectHuanShouSeasonInfo();
			}
			HuanShouSeasonInfo.MergeFrom(p1.HuanShouSeasonInfo);
		}
		if (p1.GiveUpChallengeNum != 0)
		{
			GiveUpChallengeNum = p1.GiveUpChallengeNum;
		}
		if (p1.ChallengeCoolDownEnd != 0L)
		{
			ChallengeCoolDownEnd = p1.ChallengeCoolDownEnd;
		}
		if (p1.ChallengeRestoreDay != 0L)
		{
			ChallengeRestoreDay = p1.ChallengeRestoreDay;
		}
		ReportIds_.Add(p1.ReportIds_);
		if (p1.LastReportUpdateTime != 0L)
		{
			LastReportUpdateTime = p1.LastReportUpdateTime;
		}
		if (p1.ReportTodaySharedNum != 0)
		{
			ReportTodaySharedNum = p1.ReportTodaySharedNum;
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
			case 8u:
				SeasonId = p1.ReadInt32();
				break;
			case 16u:
				IsJoinSeason = p1.ReadBool();
				break;
			case 24u:
				JoinSeasonDate = p1.ReadInt64();
				break;
			case 32u:
				CurChallengeNum = p1.ReadInt32();
				break;
			case 42u:
				CityInfos_.AddEntriesFrom(p1, _repeated_CityInfos_codec);
				break;
			case 48u:
				HasGotDefenceReward = p1.ReadBool();
				break;
			case 58u:
				FormationCharacters_.AddEntriesFrom(p1, _repeated_FormationCharacters_codec);
				break;
			case 66u:
				if (DefenceInfo_ == null)
				{
					DefenceInfo_ = new ProSBSectDefenceInfo();
				}
				p1.ReadMessage(DefenceInfo_);
				break;
			case 72u:
				FirstMatch = p1.ReadBool();
				break;
			case 80u:
				ForceReachMatchRobotNum = p1.ReadInt32();
				break;
			case 88u:
				ForceBattleFailRobotNum = p1.ReadInt32();
				break;
			case 96u:
				BattleFailForceRange = p1.ReadInt32();
				break;
			case 104u:
				BattleFailNumOfForceRange = p1.ReadInt32();
				break;
			case 114u:
				RepeatMatchIgnore_.AddEntriesFrom(p1, _repeated_RepeatMatchIgnore_codec);
				break;
			case 122u:
				RepeatBattleIgnore_.AddEntriesFrom(p1, _repeated_RepeatBattleIgnore_codec);
				break;
			case 130u:
				if (ChallengeInfo_ == null)
				{
					ChallengeInfo_ = new ProSBSectChallengeInfo();
				}
				p1.ReadMessage(ChallengeInfo_);
				break;
			case 138u:
				if (HuanShouSeasonInfo_ == null)
				{
					HuanShouSeasonInfo_ = new ProSBSectHuanShouSeasonInfo();
				}
				p1.ReadMessage(HuanShouSeasonInfo_);
				break;
			case 144u:
				GiveUpChallengeNum = p1.ReadInt32();
				break;
			case 152u:
				ChallengeCoolDownEnd = p1.ReadInt64();
				break;
			case 160u:
				ChallengeRestoreDay = p1.ReadInt64();
				break;
			case 168u:
			case 170u:
				ReportIds_.AddEntriesFrom(p1, _repeated_ReportIds_codec);
				break;
			case 176u:
				LastReportUpdateTime = p1.ReadInt64();
				break;
			case 184u:
				ReportTodaySharedNum = p1.ReadInt32();
				break;
			}
		}
	}
}
