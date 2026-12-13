using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeDataSectionNtf : IMessage<AbysslChallengeDataSectionNtf>, IMessage, IEquatable<AbysslChallengeDataSectionNtf>, IDeepCloneable<AbysslChallengeDataSectionNtf>
{
	private static readonly MessageParser<AbysslChallengeDataSectionNtf> _parser = new MessageParser<AbysslChallengeDataSectionNtf>(() => new AbysslChallengeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProAbysslChallengeLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProAbysslChallengeLevelInfo.Parser);

	private readonly RepeatedField<ProAbysslChallengeLevelInfo> LevelInfos_ = new RepeatedField<ProAbysslChallengeLevelInfo>();

	public const int SweepAvailableCountFieldNumber = 3;

	private int SweepAvailableCount_;

	public const int CurRoundInfoFieldNumber = 4;

	private ProAbyssChallengeCurRoundInfo CurRoundInfo_;

	public const int NewHardSweepStageFieldNumber = 5;

	private int NewHardSweepStage_;

	public const int RankIndexFieldNumber = 6;

	private int RankIndex_;

	public const int IsNewHardFieldNumber = 7;

	private bool IsNewHard_;

	public const int RankLsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_RankLs_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> RankLs_ = new RepeatedField<int>();

	public const int Boss2RankP1FieldNumber = 9;

	private static readonly MapField<int, int>.Codec _map_Boss2RankP1_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<int, int> Boss2RankP1_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProAbysslChallengeLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public int SweepAvailableCount
	{
		get
		{
			return SweepAvailableCount_;
		}
		set
		{
			SweepAvailableCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeCurRoundInfo CurRoundInfo
	{
		get
		{
			return CurRoundInfo_;
		}
		set
		{
			CurRoundInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewHardSweepStage
	{
		get
		{
			return NewHardSweepStage_;
		}
		set
		{
			NewHardSweepStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankIndex
	{
		get
		{
			return RankIndex_;
		}
		set
		{
			RankIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNewHard
	{
		get
		{
			return IsNewHard_;
		}
		set
		{
			IsNewHard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RankLs => RankLs_;

	[DebuggerNonUserCode]
	public MapField<int, int> Boss2RankP1 => Boss2RankP1_;

	[DebuggerNonUserCode]
	public AbysslChallengeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeDataSectionNtf(AbysslChallengeDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LevelInfos_ = _1.LevelInfos_.Clone();
		SweepAvailableCount_ = _1.SweepAvailableCount_;
		CurRoundInfo_ = ((_1.CurRoundInfo_ != null) ? _1.CurRoundInfo_.Clone() : null);
		NewHardSweepStage_ = _1.NewHardSweepStage_;
		RankIndex_ = _1.RankIndex_;
		IsNewHard_ = _1.IsNewHard_;
		RankLs_ = _1.RankLs_.Clone();
		Boss2RankP1_ = _1.Boss2RankP1_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeDataSectionNtf Clone()
	{
		return new AbysslChallengeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (SweepAvailableCount != _1.SweepAvailableCount)
		{
			return false;
		}
		if (!object.Equals(CurRoundInfo, _1.CurRoundInfo))
		{
			return false;
		}
		if (NewHardSweepStage != _1.NewHardSweepStage)
		{
			return false;
		}
		if (RankIndex != _1.RankIndex)
		{
			return false;
		}
		if (IsNewHard != _1.IsNewHard)
		{
			return false;
		}
		if (!RankLs_.Equals(_1.RankLs_))
		{
			return false;
		}
		if (!Boss2RankP1.Equals(_1.Boss2RankP1))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
		if (SweepAvailableCount != 0)
		{
			num ^= SweepAvailableCount.GetHashCode();
		}
		if (CurRoundInfo_ != null)
		{
			num ^= CurRoundInfo.GetHashCode();
		}
		if (NewHardSweepStage != 0)
		{
			num ^= NewHardSweepStage.GetHashCode();
		}
		if (RankIndex != 0)
		{
			num ^= RankIndex.GetHashCode();
		}
		if (IsNewHard)
		{
			num ^= IsNewHard.GetHashCode();
		}
		num ^= RankLs_.GetHashCode();
		num ^= Boss2RankP1.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		if (SweepAvailableCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SweepAvailableCount);
		}
		if (CurRoundInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CurRoundInfo);
		}
		if (NewHardSweepStage != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NewHardSweepStage);
		}
		if (RankIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RankIndex);
		}
		if (IsNewHard)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsNewHard);
		}
		RankLs_.WriteTo(_1, _repeated_RankLs_codec);
		Boss2RankP1_.WriteTo(_1, _map_Boss2RankP1_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (SweepAvailableCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepAvailableCount);
		}
		if (CurRoundInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurRoundInfo);
		}
		if (NewHardSweepStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewHardSweepStage);
		}
		if (RankIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankIndex);
		}
		if (IsNewHard)
		{
			num += 2;
		}
		num += RankLs_.CalculateSize(_repeated_RankLs_codec);
		num += Boss2RankP1_.CalculateSize(_map_Boss2RankP1_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		LevelInfos_.Add(_1.LevelInfos_);
		if (_1.SweepAvailableCount != 0)
		{
			SweepAvailableCount = _1.SweepAvailableCount;
		}
		if (_1.CurRoundInfo_ != null)
		{
			if (CurRoundInfo_ == null)
			{
				CurRoundInfo_ = new ProAbyssChallengeCurRoundInfo();
			}
			CurRoundInfo.MergeFrom(_1.CurRoundInfo);
		}
		if (_1.NewHardSweepStage != 0)
		{
			NewHardSweepStage = _1.NewHardSweepStage;
		}
		if (_1.RankIndex != 0)
		{
			RankIndex = _1.RankIndex;
		}
		if (_1.IsNewHard)
		{
			IsNewHard = _1.IsNewHard;
		}
		RankLs_.Add(_1.RankLs_);
		Boss2RankP1_.Add(_1.Boss2RankP1_);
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			case 24u:
				SweepAvailableCount = _1.ReadInt32();
				break;
			case 34u:
				if (CurRoundInfo_ == null)
				{
					CurRoundInfo_ = new ProAbyssChallengeCurRoundInfo();
				}
				_1.ReadMessage(CurRoundInfo_);
				break;
			case 40u:
				NewHardSweepStage = _1.ReadInt32();
				break;
			case 48u:
				RankIndex = _1.ReadInt32();
				break;
			case 56u:
				IsNewHard = _1.ReadBool();
				break;
			case 64u:
			case 66u:
				RankLs_.AddEntriesFrom(_1, _repeated_RankLs_codec);
				break;
			case 74u:
				Boss2RankP1_.AddEntriesFrom(_1, _map_Boss2RankP1_codec);
				break;
			}
		}
	}
}
