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
	public PeakArenaPlayOffInfoGetReq(PeakArenaPlayOffInfoGetReq p1)
		: this()
	{
		Season_ = p1.Season_;
		StartMatchIndex_ = p1.StartMatchIndex_;
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffInfoGetReq Clone()
	{
		return new PeakArenaPlayOffInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPlayOffInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffInfoGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Season != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Season);
		}
		if (StartMatchIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StartMatchIndex);
		}
		if (Version != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(Version);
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
	public void MergeFrom(PeakArenaPlayOffInfoGetReq p1)
	{
		if (p1 != null)
		{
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
				Season = p1.ReadInt32();
				break;
			case 16u:
				StartMatchIndex = p1.ReadInt32();
				break;
			case 24u:
				Version = p1.ReadInt64();
				break;
			}
		}
	}
}
