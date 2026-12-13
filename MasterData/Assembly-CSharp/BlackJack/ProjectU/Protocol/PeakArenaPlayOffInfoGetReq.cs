using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffInfoGetReq : IMessage<PeakArenaPlayOffInfoGetReq>, IMessage, IEquatable<PeakArenaPlayOffInfoGetReq>, IDeepCloneable<PeakArenaPlayOffInfoGetReq>
{
	private static readonly MessageParser<PeakArenaPlayOffInfoGetReq> _parser = new MessageParser<PeakArenaPlayOffInfoGetReq>(() => new PeakArenaPlayOffInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int SeasonFieldNumber = 1;

	private int Season_;

	public const int StartMatchIndexFieldNumber = 2;

	private int StartMatchIndex_;

	public const int VersionFieldNumber = 3;

	private long Version_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public PeakArenaPlayOffInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetReq(PeakArenaPlayOffInfoGetReq _1)
		: this()
	{
		Season_ = _1.Season_;
		StartMatchIndex_ = _1.StartMatchIndex_;
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetReq Clone()
	{
		return new PeakArenaPlayOffInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayOffInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffInfoGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (Season != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Season);
		}
		if (StartMatchIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StartMatchIndex);
		}
		if (Version != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(Version);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayOffInfoGetReq _1)
	{
		if (_1 != null)
		{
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
				Season = _1.ReadInt32();
				break;
			case 16u:
				StartMatchIndex = _1.ReadInt32();
				break;
			case 24u:
				Version = _1.ReadInt64();
				break;
			}
		}
	}
}
