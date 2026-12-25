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
	public AbysslChallengeDataSectionNtf(AbysslChallengeDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		LevelInfos_ = p1.LevelInfos_.Clone();
		SweepAvailableCount_ = p1.SweepAvailableCount_;
		CurRoundInfo_ = ((p1.CurRoundInfo_ != null) ? p1.CurRoundInfo_.Clone() : null);
		NewHardSweepStage_ = p1.NewHardSweepStage_;
		RankIndex_ = p1.RankIndex_;
		IsNewHard_ = p1.IsNewHard_;
		RankLs_ = p1.RankLs_.Clone();
		Boss2RankP1_ = p1.Boss2RankP1_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeDataSectionNtf Clone()
	{
		return new AbysslChallengeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!LevelInfos_.Equals(p1.LevelInfos_))
		{
			return false;
		}
		if (SweepAvailableCount != p1.SweepAvailableCount)
		{
			return false;
		}
		if (!object.Equals(CurRoundInfo, p1.CurRoundInfo))
		{
			return false;
		}
		if (NewHardSweepStage != p1.NewHardSweepStage)
		{
			return false;
		}
		if (RankIndex != p1.RankIndex)
		{
			return false;
		}
		if (IsNewHard != p1.IsNewHard)
		{
			return false;
		}
		if (!RankLs_.Equals(p1.RankLs_))
		{
			return false;
		}
		if (!Boss2RankP1.Equals(p1.Boss2RankP1))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		LevelInfos_.WriteTo(p1, _repeated_LevelInfos_codec);
		if (SweepAvailableCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SweepAvailableCount);
		}
		if (CurRoundInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CurRoundInfo);
		}
		if (NewHardSweepStage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NewHardSweepStage);
		}
		if (RankIndex != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RankIndex);
		}
		if (IsNewHard)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsNewHard);
		}
		RankLs_.WriteTo(p1, _repeated_RankLs_codec);
		Boss2RankP1_.WriteTo(p1, _map_Boss2RankP1_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(AbysslChallengeDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		LevelInfos_.Add(p1.LevelInfos_);
		if (p1.SweepAvailableCount != 0)
		{
			SweepAvailableCount = p1.SweepAvailableCount;
		}
		if (p1.CurRoundInfo_ != null)
		{
			if (CurRoundInfo_ == null)
			{
				CurRoundInfo_ = new ProAbyssChallengeCurRoundInfo();
			}
			CurRoundInfo.MergeFrom(p1.CurRoundInfo);
		}
		if (p1.NewHardSweepStage != 0)
		{
			NewHardSweepStage = p1.NewHardSweepStage;
		}
		if (p1.RankIndex != 0)
		{
			RankIndex = p1.RankIndex;
		}
		if (p1.IsNewHard)
		{
			IsNewHard = p1.IsNewHard;
		}
		RankLs_.Add(p1.RankLs_);
		Boss2RankP1_.Add(p1.Boss2RankP1_);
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			case 24u:
				SweepAvailableCount = p1.ReadInt32();
				break;
			case 34u:
				if (CurRoundInfo_ == null)
				{
					CurRoundInfo_ = new ProAbyssChallengeCurRoundInfo();
				}
				p1.ReadMessage(CurRoundInfo_);
				break;
			case 40u:
				NewHardSweepStage = p1.ReadInt32();
				break;
			case 48u:
				RankIndex = p1.ReadInt32();
				break;
			case 56u:
				IsNewHard = p1.ReadBool();
				break;
			case 64u:
			case 66u:
				RankLs_.AddEntriesFrom(p1, _repeated_RankLs_codec);
				break;
			case 74u:
				Boss2RankP1_.AddEntriesFrom(p1, _map_Boss2RankP1_codec);
				break;
			}
		}
	}
}
