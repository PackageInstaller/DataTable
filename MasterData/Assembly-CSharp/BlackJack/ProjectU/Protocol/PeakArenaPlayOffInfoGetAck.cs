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
	public PeakArenaPlayOffInfoGetAck(PeakArenaPlayOffInfoGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Season_ = p1.Season_;
		StartMatchIndex_ = p1.StartMatchIndex_;
		Version_ = p1.Version_;
		Info_ = ((p1.Info_ != null) ? p1.Info_.Clone() : null);
		NextMatchIndex_ = p1.NextMatchIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetAck Clone()
	{
		return new PeakArenaPlayOffInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPlayOffInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffInfoGetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Season != p1.Season)
		{
			return false;
		}
		if (StartMatchIndex != p1.StartMatchIndex)
		{
			return false;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!object.Equals(Info, p1.Info))
		{
			return false;
		}
		if (NextMatchIndex != p1.NextMatchIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Season != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Season);
		}
		if (StartMatchIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartMatchIndex);
		}
		if (Version != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(Version);
		}
		if (Info_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(Info);
		}
		if (NextMatchIndex != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NextMatchIndex);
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
	public void MergeFrom(PeakArenaPlayOffInfoGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Season != 0)
		{
			Season = p1.Season;
		}
		if (p1.StartMatchIndex != 0)
		{
			StartMatchIndex = p1.StartMatchIndex;
		}
		if (p1.Version != 0L)
		{
			Version = p1.Version;
		}
		if (p1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProPeakArenaGlobalSeasonInfo();
			}
			Info.MergeFrom(p1.Info);
		}
		if (p1.NextMatchIndex != 0)
		{
			NextMatchIndex = p1.NextMatchIndex;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Season = p1.ReadInt32();
				break;
			case 24u:
				StartMatchIndex = p1.ReadInt32();
				break;
			case 32u:
				Version = p1.ReadInt64();
				break;
			case 42u:
				if (Info_ == null)
				{
					Info_ = new ProPeakArenaGlobalSeasonInfo();
				}
				p1.ReadMessage(Info_);
				break;
			case 48u:
				NextMatchIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
