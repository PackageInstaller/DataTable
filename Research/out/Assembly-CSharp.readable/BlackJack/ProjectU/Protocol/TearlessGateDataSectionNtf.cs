using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateDataSectionNtf : IMessage<TearlessGateDataSectionNtf>, IMessage, IEquatable<TearlessGateDataSectionNtf>, IDeepCloneable<TearlessGateDataSectionNtf>
{
	private static readonly MessageParser<TearlessGateDataSectionNtf> _parser = new MessageParser<TearlessGateDataSectionNtf>(() => new TearlessGateDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int GameInfoFieldNumber = 2;

	private ProTearlessGateGameInfo GameInfo_;

	public const int WeeklyCompleteTimesFieldNumber = 3;

	private int WeeklyCompleteTimes_;

	public const int WeeklyRewardIdxSetFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_WeeklyRewardIdxSet_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> WeeklyRewardIdxSet_ = new RepeatedField<int>();

	public const int FacultyLevelDictFieldNumber = 5;

	private static readonly MapField<int, int>.Codec _map_FacultyLevelDict_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 42u);

	private readonly MapField<int, int> FacultyLevelDict_ = new MapField<int, int>();

	public const int HandbookCollectedItemsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_HandbookCollectedItems_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> HandbookCollectedItems_ = new RepeatedField<int>();

	public const int HandbookReceivedItemsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_HandbookReceivedItems_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> HandbookReceivedItems_ = new RepeatedField<int>();

	public const int HandbookReceivedSeriesesFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_HandbookReceivedSerieses_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> HandbookReceivedSerieses_ = new RepeatedField<int>();

	public const int HandbookReceivedChaptersFieldNumber = 9;

	private static readonly MapField<int, ProInt32List>.Codec _map_HandbookReceivedChapters_codec = new MapField<int, ProInt32List>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 74u);

	private readonly MapField<int, ProInt32List> HandbookReceivedChapters_ = new MapField<int, ProInt32List>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(61);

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
	public ProTearlessGateGameInfo GameInfo
	{
		get
		{
			return GameInfo_;
		}
		set
		{
			GameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeeklyCompleteTimes
	{
		get
		{
			return WeeklyCompleteTimes_;
		}
		set
		{
			WeeklyCompleteTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WeeklyRewardIdxSet => WeeklyRewardIdxSet_;

	[DebuggerNonUserCode]
	public MapField<int, int> FacultyLevelDict => FacultyLevelDict_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HandbookCollectedItems => HandbookCollectedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HandbookReceivedItems => HandbookReceivedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HandbookReceivedSerieses => HandbookReceivedSerieses_;

	[DebuggerNonUserCode]
	public MapField<int, ProInt32List> HandbookReceivedChapters => HandbookReceivedChapters_;

	[DebuggerNonUserCode]
	public TearlessGateDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateDataSectionNtf(TearlessGateDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		GameInfo_ = ((p1.GameInfo_ != null) ? p1.GameInfo_.Clone() : null);
		WeeklyCompleteTimes_ = p1.WeeklyCompleteTimes_;
		WeeklyRewardIdxSet_ = p1.WeeklyRewardIdxSet_.Clone();
		FacultyLevelDict_ = p1.FacultyLevelDict_.Clone();
		HandbookCollectedItems_ = p1.HandbookCollectedItems_.Clone();
		HandbookReceivedItems_ = p1.HandbookReceivedItems_.Clone();
		HandbookReceivedSerieses_ = p1.HandbookReceivedSerieses_.Clone();
		HandbookReceivedChapters_ = p1.HandbookReceivedChapters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateDataSectionNtf Clone()
	{
		return new TearlessGateDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateDataSectionNtf p1)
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
		if (!object.Equals(GameInfo, p1.GameInfo))
		{
			return false;
		}
		if (WeeklyCompleteTimes != p1.WeeklyCompleteTimes)
		{
			return false;
		}
		if (!WeeklyRewardIdxSet_.Equals(p1.WeeklyRewardIdxSet_))
		{
			return false;
		}
		if (!FacultyLevelDict.Equals(p1.FacultyLevelDict))
		{
			return false;
		}
		if (!HandbookCollectedItems_.Equals(p1.HandbookCollectedItems_))
		{
			return false;
		}
		if (!HandbookReceivedItems_.Equals(p1.HandbookReceivedItems_))
		{
			return false;
		}
		if (!HandbookReceivedSerieses_.Equals(p1.HandbookReceivedSerieses_))
		{
			return false;
		}
		if (!HandbookReceivedChapters.Equals(p1.HandbookReceivedChapters))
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
		if (GameInfo_ != null)
		{
			num ^= GameInfo.GetHashCode();
		}
		if (WeeklyCompleteTimes != 0)
		{
			num ^= WeeklyCompleteTimes.GetHashCode();
		}
		num ^= WeeklyRewardIdxSet_.GetHashCode();
		num ^= FacultyLevelDict.GetHashCode();
		num ^= HandbookCollectedItems_.GetHashCode();
		num ^= HandbookReceivedItems_.GetHashCode();
		num ^= HandbookReceivedSerieses_.GetHashCode();
		num ^= HandbookReceivedChapters.GetHashCode();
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
		if (GameInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(GameInfo);
		}
		if (WeeklyCompleteTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WeeklyCompleteTimes);
		}
		WeeklyRewardIdxSet_.WriteTo(p1, _repeated_WeeklyRewardIdxSet_codec);
		FacultyLevelDict_.WriteTo(p1, _map_FacultyLevelDict_codec);
		HandbookCollectedItems_.WriteTo(p1, _repeated_HandbookCollectedItems_codec);
		HandbookReceivedItems_.WriteTo(p1, _repeated_HandbookReceivedItems_codec);
		HandbookReceivedSerieses_.WriteTo(p1, _repeated_HandbookReceivedSerieses_codec);
		HandbookReceivedChapters_.WriteTo(p1, _map_HandbookReceivedChapters_codec);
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
		if (GameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameInfo);
		}
		if (WeeklyCompleteTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeeklyCompleteTimes);
		}
		num += WeeklyRewardIdxSet_.CalculateSize(_repeated_WeeklyRewardIdxSet_codec);
		num += FacultyLevelDict_.CalculateSize(_map_FacultyLevelDict_codec);
		num += HandbookCollectedItems_.CalculateSize(_repeated_HandbookCollectedItems_codec);
		num += HandbookReceivedItems_.CalculateSize(_repeated_HandbookReceivedItems_codec);
		num += HandbookReceivedSerieses_.CalculateSize(_repeated_HandbookReceivedSerieses_codec);
		num += HandbookReceivedChapters_.CalculateSize(_map_HandbookReceivedChapters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProTearlessGateGameInfo();
			}
			GameInfo.MergeFrom(p1.GameInfo);
		}
		if (p1.WeeklyCompleteTimes != 0)
		{
			WeeklyCompleteTimes = p1.WeeklyCompleteTimes;
		}
		WeeklyRewardIdxSet_.Add(p1.WeeklyRewardIdxSet_);
		FacultyLevelDict_.Add(p1.FacultyLevelDict_);
		HandbookCollectedItems_.Add(p1.HandbookCollectedItems_);
		HandbookReceivedItems_.Add(p1.HandbookReceivedItems_);
		HandbookReceivedSerieses_.Add(p1.HandbookReceivedSerieses_);
		HandbookReceivedChapters_.Add(p1.HandbookReceivedChapters_);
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
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProTearlessGateGameInfo();
				}
				p1.ReadMessage(GameInfo_);
				break;
			case 24u:
				WeeklyCompleteTimes = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				WeeklyRewardIdxSet_.AddEntriesFrom(p1, _repeated_WeeklyRewardIdxSet_codec);
				break;
			case 42u:
				FacultyLevelDict_.AddEntriesFrom(p1, _map_FacultyLevelDict_codec);
				break;
			case 48u:
			case 50u:
				HandbookCollectedItems_.AddEntriesFrom(p1, _repeated_HandbookCollectedItems_codec);
				break;
			case 56u:
			case 58u:
				HandbookReceivedItems_.AddEntriesFrom(p1, _repeated_HandbookReceivedItems_codec);
				break;
			case 64u:
			case 66u:
				HandbookReceivedSerieses_.AddEntriesFrom(p1, _repeated_HandbookReceivedSerieses_codec);
				break;
			case 74u:
				HandbookReceivedChapters_.AddEntriesFrom(p1, _map_HandbookReceivedChapters_codec);
				break;
			}
		}
	}
}
