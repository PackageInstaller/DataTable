using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPlayerInfo : IMessage<ProPeakArenaPlayerInfo>, IMessage, IEquatable<ProPeakArenaPlayerInfo>, IDeepCloneable<ProPeakArenaPlayerInfo>
{
	private static readonly MessageParser<ProPeakArenaPlayerInfo> _parser = new MessageParser<ProPeakArenaPlayerInfo>(() => new ProPeakArenaPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int Score_;

	public const int PreRankingScoreFieldNumber = 2;

	private int PreRankingScore_;

	public const int GradeFieldNumber = 3;

	private int Grade_;

	public const int HotFieldNumber = 4;

	private int Hot_;

	public const int StarFieldNumber = 5;

	private int Star_;

	public const int TodaysQuickLeavingCountFieldNumber = 6;

	private int TodaysQuickLeavingCount_;

	public const int MatchmakingBannedTimeFieldNumber = 7;

	private long MatchmakingBannedTime_;

	public const int SharedBattleRecordTimesFieldNumber = 8;

	private int SharedBattleRecordTimes_;

	public const int IsInheritFieldNumber = 9;

	private bool IsInherit_;

	public const int SelectedPublicBoxCharInfosFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_SelectedPublicBoxCharInfos_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> SelectedPublicBoxCharInfos_ = new RepeatedField<int>();

	public const int SelectedSelfBoxCharInfosFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_SelectedSelfBoxCharInfos_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> SelectedSelfBoxCharInfos_ = new RepeatedField<int>();

	public const int PublicBoxCharInfosFieldNumber = 12;

	private static readonly FieldCodec<ProPeakArenaSelectedPublicBoxCharacterInfo> _repeated_PublicBoxCharInfos_codec = FieldCodec.ForMessage(98u, ProPeakArenaSelectedPublicBoxCharacterInfo.Parser);

	private readonly RepeatedField<ProPeakArenaSelectedPublicBoxCharacterInfo> PublicBoxCharInfos_ = new RepeatedField<ProPeakArenaSelectedPublicBoxCharacterInfo>();

	public const int SelfPreparedCharInfosFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_SelfPreparedCharInfos_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> SelfPreparedCharInfos_ = new RepeatedField<int>();

	public const int UseProtectItemTypeFieldNumber = 14;

	private int UseProtectItemType_;

	public const int SelectedSelfBoxCharInfosOfPlusFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_SelectedSelfBoxCharInfosOfPlus_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> SelectedSelfBoxCharInfosOfPlus_ = new RepeatedField<int>();

	public const int ActivityProtectItemCountFieldNumber = 16;

	private int ActivityProtectItemCount_;

	public const int PublicBoxCharCustomInfosFieldNumber = 17;

	private static readonly FieldCodec<ProPeakArenaPublicBoxCharacterCustomInfo> _repeated_PublicBoxCharCustomInfos_codec = FieldCodec.ForMessage(138u, ProPeakArenaPublicBoxCharacterCustomInfo.Parser);

	private readonly RepeatedField<ProPeakArenaPublicBoxCharacterCustomInfo> PublicBoxCharCustomInfos_ = new RepeatedField<ProPeakArenaPublicBoxCharacterCustomInfo>();

	public const int SelectedReInforceIdsFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_SelectedReInforceIds_codec = FieldCodec.ForInt32(146u);

	private readonly RepeatedField<int> SelectedReInforceIds_ = new RepeatedField<int>();

	public const int SelectedReInforceIdsOfPlusFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_SelectedReInforceIdsOfPlus_codec = FieldCodec.ForInt32(154u);

	private readonly RepeatedField<int> SelectedReInforceIdsOfPlus_ = new RepeatedField<int>();

	public const int SelectedSelfBoxCharInfosOfOldWorldFieldNumber = 20;

	private static readonly FieldCodec<int> _repeated_SelectedSelfBoxCharInfosOfOldWorld_codec = FieldCodec.ForInt32(162u);

	private readonly RepeatedField<int> SelectedSelfBoxCharInfosOfOldWorld_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreRankingScore
	{
		get
		{
			return PreRankingScore_;
		}
		set
		{
			PreRankingScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Hot
	{
		get
		{
			return Hot_;
		}
		set
		{
			Hot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TodaysQuickLeavingCount
	{
		get
		{
			return TodaysQuickLeavingCount_;
		}
		set
		{
			TodaysQuickLeavingCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long MatchmakingBannedTime
	{
		get
		{
			return MatchmakingBannedTime_;
		}
		set
		{
			MatchmakingBannedTime_ = value;
		}
	}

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
	public bool IsInherit
	{
		get
		{
			return IsInherit_;
		}
		set
		{
			IsInherit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPublicBoxCharInfos => SelectedPublicBoxCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedSelfBoxCharInfos => SelectedSelfBoxCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaSelectedPublicBoxCharacterInfo> PublicBoxCharInfos => PublicBoxCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelfPreparedCharInfos => SelfPreparedCharInfos_;

	[DebuggerNonUserCode]
	public int UseProtectItemType
	{
		get
		{
			return UseProtectItemType_;
		}
		set
		{
			UseProtectItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedSelfBoxCharInfosOfPlus => SelectedSelfBoxCharInfosOfPlus_;

	[DebuggerNonUserCode]
	public int ActivityProtectItemCount
	{
		get
		{
			return ActivityProtectItemCount_;
		}
		set
		{
			ActivityProtectItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaPublicBoxCharacterCustomInfo> PublicBoxCharCustomInfos => PublicBoxCharCustomInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedReInforceIds => SelectedReInforceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedReInforceIdsOfPlus => SelectedReInforceIdsOfPlus_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedSelfBoxCharInfosOfOldWorld => SelectedSelfBoxCharInfosOfOldWorld_;

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerInfo(ProPeakArenaPlayerInfo _1)
		: this()
	{
		Score_ = _1.Score_;
		PreRankingScore_ = _1.PreRankingScore_;
		Grade_ = _1.Grade_;
		Hot_ = _1.Hot_;
		Star_ = _1.Star_;
		TodaysQuickLeavingCount_ = _1.TodaysQuickLeavingCount_;
		MatchmakingBannedTime_ = _1.MatchmakingBannedTime_;
		SharedBattleRecordTimes_ = _1.SharedBattleRecordTimes_;
		IsInherit_ = _1.IsInherit_;
		SelectedPublicBoxCharInfos_ = _1.SelectedPublicBoxCharInfos_.Clone();
		SelectedSelfBoxCharInfos_ = _1.SelectedSelfBoxCharInfos_.Clone();
		PublicBoxCharInfos_ = _1.PublicBoxCharInfos_.Clone();
		SelfPreparedCharInfos_ = _1.SelfPreparedCharInfos_.Clone();
		UseProtectItemType_ = _1.UseProtectItemType_;
		SelectedSelfBoxCharInfosOfPlus_ = _1.SelectedSelfBoxCharInfosOfPlus_.Clone();
		ActivityProtectItemCount_ = _1.ActivityProtectItemCount_;
		PublicBoxCharCustomInfos_ = _1.PublicBoxCharCustomInfos_.Clone();
		SelectedReInforceIds_ = _1.SelectedReInforceIds_.Clone();
		SelectedReInforceIdsOfPlus_ = _1.SelectedReInforceIdsOfPlus_.Clone();
		SelectedSelfBoxCharInfosOfOldWorld_ = _1.SelectedSelfBoxCharInfosOfOldWorld_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerInfo Clone()
	{
		return new ProPeakArenaPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (PreRankingScore != _1.PreRankingScore)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (Hot != _1.Hot)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (TodaysQuickLeavingCount != _1.TodaysQuickLeavingCount)
		{
			return false;
		}
		if (MatchmakingBannedTime != _1.MatchmakingBannedTime)
		{
			return false;
		}
		if (SharedBattleRecordTimes != _1.SharedBattleRecordTimes)
		{
			return false;
		}
		if (IsInherit != _1.IsInherit)
		{
			return false;
		}
		if (!SelectedPublicBoxCharInfos_.Equals(_1.SelectedPublicBoxCharInfos_))
		{
			return false;
		}
		if (!SelectedSelfBoxCharInfos_.Equals(_1.SelectedSelfBoxCharInfos_))
		{
			return false;
		}
		if (!PublicBoxCharInfos_.Equals(_1.PublicBoxCharInfos_))
		{
			return false;
		}
		if (!SelfPreparedCharInfos_.Equals(_1.SelfPreparedCharInfos_))
		{
			return false;
		}
		if (UseProtectItemType != _1.UseProtectItemType)
		{
			return false;
		}
		if (!SelectedSelfBoxCharInfosOfPlus_.Equals(_1.SelectedSelfBoxCharInfosOfPlus_))
		{
			return false;
		}
		if (ActivityProtectItemCount != _1.ActivityProtectItemCount)
		{
			return false;
		}
		if (!PublicBoxCharCustomInfos_.Equals(_1.PublicBoxCharCustomInfos_))
		{
			return false;
		}
		if (!SelectedReInforceIds_.Equals(_1.SelectedReInforceIds_))
		{
			return false;
		}
		if (!SelectedReInforceIdsOfPlus_.Equals(_1.SelectedReInforceIdsOfPlus_))
		{
			return false;
		}
		if (!SelectedSelfBoxCharInfosOfOldWorld_.Equals(_1.SelectedSelfBoxCharInfosOfOldWorld_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (PreRankingScore != 0)
		{
			num ^= PreRankingScore.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Hot != 0)
		{
			num ^= Hot.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (TodaysQuickLeavingCount != 0)
		{
			num ^= TodaysQuickLeavingCount.GetHashCode();
		}
		if (MatchmakingBannedTime != 0L)
		{
			num ^= MatchmakingBannedTime.GetHashCode();
		}
		if (SharedBattleRecordTimes != 0)
		{
			num ^= SharedBattleRecordTimes.GetHashCode();
		}
		if (IsInherit)
		{
			num ^= IsInherit.GetHashCode();
		}
		num ^= SelectedPublicBoxCharInfos_.GetHashCode();
		num ^= SelectedSelfBoxCharInfos_.GetHashCode();
		num ^= PublicBoxCharInfos_.GetHashCode();
		num ^= SelfPreparedCharInfos_.GetHashCode();
		if (UseProtectItemType != 0)
		{
			num ^= UseProtectItemType.GetHashCode();
		}
		num ^= SelectedSelfBoxCharInfosOfPlus_.GetHashCode();
		if (ActivityProtectItemCount != 0)
		{
			num ^= ActivityProtectItemCount.GetHashCode();
		}
		num ^= PublicBoxCharCustomInfos_.GetHashCode();
		num ^= SelectedReInforceIds_.GetHashCode();
		num ^= SelectedReInforceIdsOfPlus_.GetHashCode();
		num ^= SelectedSelfBoxCharInfosOfOldWorld_.GetHashCode();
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
		if (Score != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Score);
		}
		if (PreRankingScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PreRankingScore);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Grade);
		}
		if (Hot != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Hot);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Star);
		}
		if (TodaysQuickLeavingCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TodaysQuickLeavingCount);
		}
		if (MatchmakingBannedTime != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(MatchmakingBannedTime);
		}
		if (SharedBattleRecordTimes != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SharedBattleRecordTimes);
		}
		if (IsInherit)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsInherit);
		}
		SelectedPublicBoxCharInfos_.WriteTo(_1, _repeated_SelectedPublicBoxCharInfos_codec);
		SelectedSelfBoxCharInfos_.WriteTo(_1, _repeated_SelectedSelfBoxCharInfos_codec);
		PublicBoxCharInfos_.WriteTo(_1, _repeated_PublicBoxCharInfos_codec);
		SelfPreparedCharInfos_.WriteTo(_1, _repeated_SelfPreparedCharInfos_codec);
		if (UseProtectItemType != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(UseProtectItemType);
		}
		SelectedSelfBoxCharInfosOfPlus_.WriteTo(_1, _repeated_SelectedSelfBoxCharInfosOfPlus_codec);
		if (ActivityProtectItemCount != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(ActivityProtectItemCount);
		}
		PublicBoxCharCustomInfos_.WriteTo(_1, _repeated_PublicBoxCharCustomInfos_codec);
		SelectedReInforceIds_.WriteTo(_1, _repeated_SelectedReInforceIds_codec);
		SelectedReInforceIdsOfPlus_.WriteTo(_1, _repeated_SelectedReInforceIdsOfPlus_codec);
		SelectedSelfBoxCharInfosOfOldWorld_.WriteTo(_1, _repeated_SelectedSelfBoxCharInfosOfOldWorld_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (PreRankingScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreRankingScore);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Hot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hot);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (TodaysQuickLeavingCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodaysQuickLeavingCount);
		}
		if (MatchmakingBannedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MatchmakingBannedTime);
		}
		if (SharedBattleRecordTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SharedBattleRecordTimes);
		}
		if (IsInherit)
		{
			num += 2;
		}
		num += SelectedPublicBoxCharInfos_.CalculateSize(_repeated_SelectedPublicBoxCharInfos_codec);
		num += SelectedSelfBoxCharInfos_.CalculateSize(_repeated_SelectedSelfBoxCharInfos_codec);
		num += PublicBoxCharInfos_.CalculateSize(_repeated_PublicBoxCharInfos_codec);
		num += SelfPreparedCharInfos_.CalculateSize(_repeated_SelfPreparedCharInfos_codec);
		if (UseProtectItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseProtectItemType);
		}
		num += SelectedSelfBoxCharInfosOfPlus_.CalculateSize(_repeated_SelectedSelfBoxCharInfosOfPlus_codec);
		if (ActivityProtectItemCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActivityProtectItemCount);
		}
		num += PublicBoxCharCustomInfos_.CalculateSize(_repeated_PublicBoxCharCustomInfos_codec);
		num += SelectedReInforceIds_.CalculateSize(_repeated_SelectedReInforceIds_codec);
		num += SelectedReInforceIdsOfPlus_.CalculateSize(_repeated_SelectedReInforceIdsOfPlus_codec);
		num += SelectedSelfBoxCharInfosOfOldWorld_.CalculateSize(_repeated_SelectedSelfBoxCharInfosOfOldWorld_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPlayerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.PreRankingScore != 0)
			{
				PreRankingScore = _1.PreRankingScore;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.Hot != 0)
			{
				Hot = _1.Hot;
			}
			if (_1.Star != 0)
			{
				Star = _1.Star;
			}
			if (_1.TodaysQuickLeavingCount != 0)
			{
				TodaysQuickLeavingCount = _1.TodaysQuickLeavingCount;
			}
			if (_1.MatchmakingBannedTime != 0L)
			{
				MatchmakingBannedTime = _1.MatchmakingBannedTime;
			}
			if (_1.SharedBattleRecordTimes != 0)
			{
				SharedBattleRecordTimes = _1.SharedBattleRecordTimes;
			}
			if (_1.IsInherit)
			{
				IsInherit = _1.IsInherit;
			}
			SelectedPublicBoxCharInfos_.Add(_1.SelectedPublicBoxCharInfos_);
			SelectedSelfBoxCharInfos_.Add(_1.SelectedSelfBoxCharInfos_);
			PublicBoxCharInfos_.Add(_1.PublicBoxCharInfos_);
			SelfPreparedCharInfos_.Add(_1.SelfPreparedCharInfos_);
			if (_1.UseProtectItemType != 0)
			{
				UseProtectItemType = _1.UseProtectItemType;
			}
			SelectedSelfBoxCharInfosOfPlus_.Add(_1.SelectedSelfBoxCharInfosOfPlus_);
			if (_1.ActivityProtectItemCount != 0)
			{
				ActivityProtectItemCount = _1.ActivityProtectItemCount;
			}
			PublicBoxCharCustomInfos_.Add(_1.PublicBoxCharCustomInfos_);
			SelectedReInforceIds_.Add(_1.SelectedReInforceIds_);
			SelectedReInforceIdsOfPlus_.Add(_1.SelectedReInforceIdsOfPlus_);
			SelectedSelfBoxCharInfosOfOldWorld_.Add(_1.SelectedSelfBoxCharInfosOfOldWorld_);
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
				Score = _1.ReadInt32();
				break;
			case 16u:
				PreRankingScore = _1.ReadInt32();
				break;
			case 24u:
				Grade = _1.ReadInt32();
				break;
			case 32u:
				Hot = _1.ReadInt32();
				break;
			case 40u:
				Star = _1.ReadInt32();
				break;
			case 48u:
				TodaysQuickLeavingCount = _1.ReadInt32();
				break;
			case 56u:
				MatchmakingBannedTime = _1.ReadInt64();
				break;
			case 64u:
				SharedBattleRecordTimes = _1.ReadInt32();
				break;
			case 72u:
				IsInherit = _1.ReadBool();
				break;
			case 80u:
			case 82u:
				SelectedPublicBoxCharInfos_.AddEntriesFrom(_1, _repeated_SelectedPublicBoxCharInfos_codec);
				break;
			case 88u:
			case 90u:
				SelectedSelfBoxCharInfos_.AddEntriesFrom(_1, _repeated_SelectedSelfBoxCharInfos_codec);
				break;
			case 98u:
				PublicBoxCharInfos_.AddEntriesFrom(_1, _repeated_PublicBoxCharInfos_codec);
				break;
			case 104u:
			case 106u:
				SelfPreparedCharInfos_.AddEntriesFrom(_1, _repeated_SelfPreparedCharInfos_codec);
				break;
			case 112u:
				UseProtectItemType = _1.ReadInt32();
				break;
			case 120u:
			case 122u:
				SelectedSelfBoxCharInfosOfPlus_.AddEntriesFrom(_1, _repeated_SelectedSelfBoxCharInfosOfPlus_codec);
				break;
			case 128u:
				ActivityProtectItemCount = _1.ReadInt32();
				break;
			case 138u:
				PublicBoxCharCustomInfos_.AddEntriesFrom(_1, _repeated_PublicBoxCharCustomInfos_codec);
				break;
			case 144u:
			case 146u:
				SelectedReInforceIds_.AddEntriesFrom(_1, _repeated_SelectedReInforceIds_codec);
				break;
			case 152u:
			case 154u:
				SelectedReInforceIdsOfPlus_.AddEntriesFrom(_1, _repeated_SelectedReInforceIdsOfPlus_codec);
				break;
			case 160u:
			case 162u:
				SelectedSelfBoxCharInfosOfOldWorld_.AddEntriesFrom(_1, _repeated_SelectedSelfBoxCharInfosOfOldWorld_codec);
				break;
			}
		}
	}
}
