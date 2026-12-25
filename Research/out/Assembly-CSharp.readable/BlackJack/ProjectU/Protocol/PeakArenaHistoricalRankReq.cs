using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaHistoricalRankReq : IMessage<PeakArenaHistoricalRankReq>, IMessage, IEquatable<PeakArenaHistoricalRankReq>, IDeepCloneable<PeakArenaHistoricalRankReq>
{
	private static readonly MessageParser<PeakArenaHistoricalRankReq> _parser = new MessageParser<PeakArenaHistoricalRankReq>(() => new PeakArenaHistoricalRankReq());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaHistoricalRankReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(60);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankReq(PeakArenaHistoricalRankReq p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankReq Clone()
	{
		return new PeakArenaHistoricalRankReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaHistoricalRankReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaHistoricalRankReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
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
		if (SeasonId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SeasonId);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaHistoricalRankReq p1)
	{
		if (p1 != null)
		{
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				SeasonId = p1.ReadInt32();
			}
		}
	}
}
