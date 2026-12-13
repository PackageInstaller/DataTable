using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffInfoGetAck : IMessage<PeakArenaPlayOffInfoGetAck>, IMessage, IEquatable<PeakArenaPlayOffInfoGetAck>, IDeepCloneable<PeakArenaPlayOffInfoGetAck>
{
	private static readonly MessageParser<PeakArenaPlayOffInfoGetAck> _parser = new MessageParser<PeakArenaPlayOffInfoGetAck>(() => new PeakArenaPlayOffInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SeasonFieldNumber = 2;

	private int Season_;

	public const int StartMatchIndexFieldNumber = 3;

	private int StartMatchIndex_;

	public const int VersionFieldNumber = 4;

	private long Version_;

	public const int InfoFieldNumber = 5;

	private ProPeakArenaGlobalSeasonInfo Info_;

	public const int NextMatchIndexFieldNumber = 6;

	private int NextMatchIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public int StartMatchIndex
	{
		get
		{
			return StartMatchIndex_;
		}
		set
		{
			StartMatchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Version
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
	public ProPeakArenaGlobalSeasonInfo Info
	{
		get
		{
			return Info_;
		}
		set
		{
			Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextMatchIndex
	{
		get
		{
			return NextMatchIndex_;
		}
		set
		{
			NextMatchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetAck(PeakArenaPlayOffInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Season_ = _1.Season_;
		StartMatchIndex_ = _1.StartMatchIndex_;
		Version_ = _1.Version_;
		Info_ = ((_1.Info_ != null) ? _1.Info_.Clone() : null);
		NextMatchIndex_ = _1.NextMatchIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetAck Clone()
	{
		return new PeakArenaPlayOffInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayOffInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffInfoGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (Season != _1.Season)
		{
			return false;
		}
		if (StartMatchIndex != _1.StartMatchIndex)
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!object.Equals(Info, _1.Info))
		{
			return false;
		}
		if (NextMatchIndex != _1.NextMatchIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Season != 0)
		{
			num ^= Season.GetHashCode();
		}
		if (StartMatchIndex != 0)
		{
			num ^= StartMatchIndex.GetHashCode();
		}
		if (Version != 0L)
		{
			num ^= Version.GetHashCode();
		}
		if (Info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (NextMatchIndex != 0)
		{
			num ^= NextMatchIndex.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Season != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Season);
		}
		if (StartMatchIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StartMatchIndex);
		}
		if (Version != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(Version);
		}
		if (Info_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(Info);
		}
		if (NextMatchIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NextMatchIndex);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Season != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Season);
		}
		if (StartMatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartMatchIndex);
		}
		if (Version != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Version);
		}
		if (Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (NextMatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextMatchIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayOffInfoGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Season != 0)
		{
			Season = _1.Season;
		}
		if (_1.StartMatchIndex != 0)
		{
			StartMatchIndex = _1.StartMatchIndex;
		}
		if (_1.Version != 0L)
		{
			Version = _1.Version;
		}
		if (_1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProPeakArenaGlobalSeasonInfo();
			}
			Info.MergeFrom(_1.Info);
		}
		if (_1.NextMatchIndex != 0)
		{
			NextMatchIndex = _1.NextMatchIndex;
		}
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				Season = _1.ReadInt32();
				break;
			case 24u:
				StartMatchIndex = _1.ReadInt32();
				break;
			case 32u:
				Version = _1.ReadInt64();
				break;
			case 42u:
				if (Info_ == null)
				{
					Info_ = new ProPeakArenaGlobalSeasonInfo();
				}
				_1.ReadMessage(Info_);
				break;
			case 48u:
				NextMatchIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
