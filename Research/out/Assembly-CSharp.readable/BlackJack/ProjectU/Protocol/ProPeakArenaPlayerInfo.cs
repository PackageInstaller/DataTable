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
	public ProPeakArenaPlayerInfo(ProPeakArenaPlayerInfo p1)
		: this()
	{
		Score_ = p1.Score_;
		PreRankingScore_ = p1.PreRankingScore_;
		Grade_ = p1.Grade_;
		Hot_ = p1.Hot_;
		Star_ = p1.Star_;
		TodaysQuickLeavingCount_ = p1.TodaysQuickLeavingCount_;
		MatchmakingBannedTime_ = p1.MatchmakingBannedTime_;
		SharedBattleRecordTimes_ = p1.SharedBattleRecordTimes_;
		IsInherit_ = p1.IsInherit_;
		SelectedPublicBoxCharInfos_ = p1.SelectedPublicBoxCharInfos_.Clone();
		SelectedSelfBoxCharInfos_ = p1.SelectedSelfBoxCharInfos_.Clone();
		PublicBoxCharInfos_ = p1.PublicBoxCharInfos_.Clone();
		SelfPreparedCharInfos_ = p1.SelfPreparedCharInfos_.Clone();
		UseProtectItemType_ = p1.UseProtectItemType_;
		SelectedSelfBoxCharInfosOfPlus_ = p1.SelectedSelfBoxCharInfosOfPlus_.Clone();
		ActivityProtectItemCount_ = p1.ActivityProtectItemCount_;
		PublicBoxCharCustomInfos_ = p1.PublicBoxCharCustomInfos_.Clone();
		SelectedReInforceIds_ = p1.SelectedReInforceIds_.Clone();
		SelectedReInforceIdsOfPlus_ = p1.SelectedReInforceIdsOfPlus_.Clone();
		SelectedSelfBoxCharInfosOfOldWorld_ = p1.SelectedSelfBoxCharInfosOfOldWorld_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerInfo Clone()
	{
		return new ProPeakArenaPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (PreRankingScore != p1.PreRankingScore)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (Hot != p1.Hot)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (TodaysQuickLeavingCount != p1.TodaysQuickLeavingCount)
		{
			return false;
		}
		if (MatchmakingBannedTime != p1.MatchmakingBannedTime)
		{
			return false;
		}
		if (SharedBattleRecordTimes != p1.SharedBattleRecordTimes)
		{
			return false;
		}
		if (IsInherit != p1.IsInherit)
		{
			return false;
		}
		if (!SelectedPublicBoxCharInfos_.Equals(p1.SelectedPublicBoxCharInfos_))
		{
			return false;
		}
		if (!SelectedSelfBoxCharInfos_.Equals(p1.SelectedSelfBoxCharInfos_))
		{
			return false;
		}
		if (!PublicBoxCharInfos_.Equals(p1.PublicBoxCharInfos_))
		{
			return false;
		}
		if (!SelfPreparedCharInfos_.Equals(p1.SelfPreparedCharInfos_))
		{
			return false;
		}
		if (UseProtectItemType != p1.UseProtectItemType)
		{
			return false;
		}
		if (!SelectedSelfBoxCharInfosOfPlus_.Equals(p1.SelectedSelfBoxCharInfosOfPlus_))
		{
			return false;
		}
		if (ActivityProtectItemCount != p1.ActivityProtectItemCount)
		{
			return false;
		}
		if (!PublicBoxCharCustomInfos_.Equals(p1.PublicBoxCharCustomInfos_))
		{
			return false;
		}
		if (!SelectedReInforceIds_.Equals(p1.SelectedReInforceIds_))
		{
			return false;
		}
		if (!SelectedReInforceIdsOfPlus_.Equals(p1.SelectedReInforceIdsOfPlus_))
		{
			return false;
		}
		if (!SelectedSelfBoxCharInfosOfOldWorld_.Equals(p1.SelectedSelfBoxCharInfosOfOldWorld_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Score != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Score);
		}
		if (PreRankingScore != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PreRankingScore);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Grade);
		}
		if (Hot != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Hot);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Star);
		}
		if (TodaysQuickLeavingCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TodaysQuickLeavingCount);
		}
		if (MatchmakingBannedTime != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(MatchmakingBannedTime);
		}
		if (SharedBattleRecordTimes != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SharedBattleRecordTimes);
		}
		if (IsInherit)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsInherit);
		}
		SelectedPublicBoxCharInfos_.WriteTo(p1, _repeated_SelectedPublicBoxCharInfos_codec);
		SelectedSelfBoxCharInfos_.WriteTo(p1, _repeated_SelectedSelfBoxCharInfos_codec);
		PublicBoxCharInfos_.WriteTo(p1, _repeated_PublicBoxCharInfos_codec);
		SelfPreparedCharInfos_.WriteTo(p1, _repeated_SelfPreparedCharInfos_codec);
		if (UseProtectItemType != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(UseProtectItemType);
		}
		SelectedSelfBoxCharInfosOfPlus_.WriteTo(p1, _repeated_SelectedSelfBoxCharInfosOfPlus_codec);
		if (ActivityProtectItemCount != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(ActivityProtectItemCount);
		}
		PublicBoxCharCustomInfos_.WriteTo(p1, _repeated_PublicBoxCharCustomInfos_codec);
		SelectedReInforceIds_.WriteTo(p1, _repeated_SelectedReInforceIds_codec);
		SelectedReInforceIdsOfPlus_.WriteTo(p1, _repeated_SelectedReInforceIdsOfPlus_codec);
		SelectedSelfBoxCharInfosOfOldWorld_.WriteTo(p1, _repeated_SelectedSelfBoxCharInfosOfOldWorld_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPeakArenaPlayerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.PreRankingScore != 0)
			{
				PreRankingScore = p1.PreRankingScore;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.Hot != 0)
			{
				Hot = p1.Hot;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
			}
			if (p1.TodaysQuickLeavingCount != 0)
			{
				TodaysQuickLeavingCount = p1.TodaysQuickLeavingCount;
			}
			if (p1.MatchmakingBannedTime != 0L)
			{
				MatchmakingBannedTime = p1.MatchmakingBannedTime;
			}
			if (p1.SharedBattleRecordTimes != 0)
			{
				SharedBattleRecordTimes = p1.SharedBattleRecordTimes;
			}
			if (p1.IsInherit)
			{
				IsInherit = p1.IsInherit;
			}
			SelectedPublicBoxCharInfos_.Add(p1.SelectedPublicBoxCharInfos_);
			SelectedSelfBoxCharInfos_.Add(p1.SelectedSelfBoxCharInfos_);
			PublicBoxCharInfos_.Add(p1.PublicBoxCharInfos_);
			SelfPreparedCharInfos_.Add(p1.SelfPreparedCharInfos_);
			if (p1.UseProtectItemType != 0)
			{
				UseProtectItemType = p1.UseProtectItemType;
			}
			SelectedSelfBoxCharInfosOfPlus_.Add(p1.SelectedSelfBoxCharInfosOfPlus_);
			if (p1.ActivityProtectItemCount != 0)
			{
				ActivityProtectItemCount = p1.ActivityProtectItemCount;
			}
			PublicBoxCharCustomInfos_.Add(p1.PublicBoxCharCustomInfos_);
			SelectedReInforceIds_.Add(p1.SelectedReInforceIds_);
			SelectedReInforceIdsOfPlus_.Add(p1.SelectedReInforceIdsOfPlus_);
			SelectedSelfBoxCharInfosOfOldWorld_.Add(p1.SelectedSelfBoxCharInfosOfOldWorld_);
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
				Score = p1.ReadInt32();
				break;
			case 16u:
				PreRankingScore = p1.ReadInt32();
				break;
			case 24u:
				Grade = p1.ReadInt32();
				break;
			case 32u:
				Hot = p1.ReadInt32();
				break;
			case 40u:
				Star = p1.ReadInt32();
				break;
			case 48u:
				TodaysQuickLeavingCount = p1.ReadInt32();
				break;
			case 56u:
				MatchmakingBannedTime = p1.ReadInt64();
				break;
			case 64u:
				SharedBattleRecordTimes = p1.ReadInt32();
				break;
			case 72u:
				IsInherit = p1.ReadBool();
				break;
			case 80u:
			case 82u:
				SelectedPublicBoxCharInfos_.AddEntriesFrom(p1, _repeated_SelectedPublicBoxCharInfos_codec);
				break;
			case 88u:
			case 90u:
				SelectedSelfBoxCharInfos_.AddEntriesFrom(p1, _repeated_SelectedSelfBoxCharInfos_codec);
				break;
			case 98u:
				PublicBoxCharInfos_.AddEntriesFrom(p1, _repeated_PublicBoxCharInfos_codec);
				break;
			case 104u:
			case 106u:
				SelfPreparedCharInfos_.AddEntriesFrom(p1, _repeated_SelfPreparedCharInfos_codec);
				break;
			case 112u:
				UseProtectItemType = p1.ReadInt32();
				break;
			case 120u:
			case 122u:
				SelectedSelfBoxCharInfosOfPlus_.AddEntriesFrom(p1, _repeated_SelectedSelfBoxCharInfosOfPlus_codec);
				break;
			case 128u:
				ActivityProtectItemCount = p1.ReadInt32();
				break;
			case 138u:
				PublicBoxCharCustomInfos_.AddEntriesFrom(p1, _repeated_PublicBoxCharCustomInfos_codec);
				break;
			case 144u:
			case 146u:
				SelectedReInforceIds_.AddEntriesFrom(p1, _repeated_SelectedReInforceIds_codec);
				break;
			case 152u:
			case 154u:
				SelectedReInforceIdsOfPlus_.AddEntriesFrom(p1, _repeated_SelectedReInforceIdsOfPlus_codec);
				break;
			case 160u:
			case 162u:
				SelectedSelfBoxCharInfosOfOldWorld_.AddEntriesFrom(p1, _repeated_SelectedSelfBoxCharInfosOfOldWorld_codec);
				break;
			}
		}
	}
}
