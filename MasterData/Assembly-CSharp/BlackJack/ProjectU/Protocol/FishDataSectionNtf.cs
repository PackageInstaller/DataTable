using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FishDataSectionNtf : IMessage<FishDataSectionNtf>, IMessage, IEquatable<FishDataSectionNtf>, IDeepCloneable<FishDataSectionNtf>
{
	private static readonly MessageParser<FishDataSectionNtf> _parser = new MessageParser<FishDataSectionNtf>(() => new FishDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LevelId2HighestScoreFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_LevelId2HighestScore_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> LevelId2HighestScore_ = new MapField<int, int>();

	public const int FishId2CatchCountFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_FishId2CatchCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> FishId2CatchCount_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<FishDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(63);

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
	public MapField<int, int> LevelId2HighestScore => LevelId2HighestScore_;

	[DebuggerNonUserCode]
	public MapField<int, int> FishId2CatchCount => FishId2CatchCount_;

	[DebuggerNonUserCode]
	public FishDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FishDataSectionNtf(FishDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		LevelId2HighestScore_ = p1.LevelId2HighestScore_.Clone();
		FishId2CatchCount_ = p1.FishId2CatchCount_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FishDataSectionNtf Clone()
	{
		return new FishDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FishDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FishDataSectionNtf p1)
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
		if (!LevelId2HighestScore.Equals(p1.LevelId2HighestScore))
		{
			return false;
		}
		if (!FishId2CatchCount.Equals(p1.FishId2CatchCount))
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
		num ^= LevelId2HighestScore.GetHashCode();
		num ^= FishId2CatchCount.GetHashCode();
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
		LevelId2HighestScore_.WriteTo(p1, _map_LevelId2HighestScore_codec);
		FishId2CatchCount_.WriteTo(p1, _map_FishId2CatchCount_codec);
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
		num += LevelId2HighestScore_.CalculateSize(_map_LevelId2HighestScore_codec);
		num += FishId2CatchCount_.CalculateSize(_map_FishId2CatchCount_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FishDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			LevelId2HighestScore_.Add(p1.LevelId2HighestScore_);
			FishId2CatchCount_.Add(p1.FishId2CatchCount_);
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				LevelId2HighestScore_.AddEntriesFrom(p1, _map_LevelId2HighestScore_codec);
				break;
			case 26u:
				FishId2CatchCount_.AddEntriesFrom(p1, _map_FishId2CatchCount_codec);
				break;
			}
		}
	}
}
