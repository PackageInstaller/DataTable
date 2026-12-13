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
	public FishDataSectionNtf(FishDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LevelId2HighestScore_ = _1.LevelId2HighestScore_.Clone();
		FishId2CatchCount_ = _1.FishId2CatchCount_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FishDataSectionNtf Clone()
	{
		return new FishDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FishDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FishDataSectionNtf _1)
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
		if (!LevelId2HighestScore.Equals(_1.LevelId2HighestScore))
		{
			return false;
		}
		if (!FishId2CatchCount.Equals(_1.FishId2CatchCount))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		LevelId2HighestScore_.WriteTo(_1, _map_LevelId2HighestScore_codec);
		FishId2CatchCount_.WriteTo(_1, _map_FishId2CatchCount_codec);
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
		num += LevelId2HighestScore_.CalculateSize(_map_LevelId2HighestScore_codec);
		num += FishId2CatchCount_.CalculateSize(_map_FishId2CatchCount_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FishDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			LevelId2HighestScore_.Add(_1.LevelId2HighestScore_);
			FishId2CatchCount_.Add(_1.FishId2CatchCount_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				LevelId2HighestScore_.AddEntriesFrom(_1, _map_LevelId2HighestScore_codec);
				break;
			case 26u:
				FishId2CatchCount_.AddEntriesFrom(_1, _map_FishId2CatchCount_codec);
				break;
			}
		}
	}
}
