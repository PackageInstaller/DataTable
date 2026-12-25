using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomMatchInfoGetReq : IMessage<PeakArenaBattleLiveRoomMatchInfoGetReq>, IMessage, IEquatable<PeakArenaBattleLiveRoomMatchInfoGetReq>, IDeepCloneable<PeakArenaBattleLiveRoomMatchInfoGetReq>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomMatchInfoGetReq> _parser = new MessageParser<PeakArenaBattleLiveRoomMatchInfoGetReq>(() => new PeakArenaBattleLiveRoomMatchInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 1;

	private int MatchId_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomMatchInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(56);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MatchId
	{
		get
		{
			return MatchId_;
		}
		set
		{
			MatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetReq(PeakArenaBattleLiveRoomMatchInfoGetReq p1)
		: this()
	{
		MatchId_ = p1.MatchId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetReq Clone()
	{
		return new PeakArenaBattleLiveRoomMatchInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleLiveRoomMatchInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomMatchInfoGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MatchId != p1.MatchId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MatchId != 0)
		{
			num ^= MatchId.GetHashCode();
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
		if (MatchId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MatchId);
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
		if (MatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomMatchInfoGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.MatchId != 0)
			{
				MatchId = p1.MatchId;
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
				MatchId = p1.ReadInt32();
			}
		}
	}
}
