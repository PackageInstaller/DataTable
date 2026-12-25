using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomJoinReq : IMessage<PeakArenaBattleLiveRoomJoinReq>, IMessage, IEquatable<PeakArenaBattleLiveRoomJoinReq>, IDeepCloneable<PeakArenaBattleLiveRoomJoinReq>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomJoinReq> _parser = new MessageParser<PeakArenaBattleLiveRoomJoinReq>(() => new PeakArenaBattleLiveRoomJoinReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private ulong RoomId_;

	public const int MatchIdFieldNumber = 2;

	private int MatchId_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomJoinReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong RoomId
	{
		get
		{
			return RoomId_;
		}
		set
		{
			RoomId_ = value;
		}
	}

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
	public PeakArenaBattleLiveRoomJoinReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomJoinReq(PeakArenaBattleLiveRoomJoinReq p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		MatchId_ = p1.MatchId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomJoinReq Clone()
	{
		return new PeakArenaBattleLiveRoomJoinReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleLiveRoomJoinReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomJoinReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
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
		if (RoomId != 0L)
		{
			num ^= RoomId.GetHashCode();
		}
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
		if (RoomId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(RoomId);
		}
		if (MatchId != 0)
		{
			p1.WriteRawTag(16);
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
		if (RoomId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(RoomId);
		}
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
	public void MergeFrom(PeakArenaBattleLiveRoomJoinReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoomId != 0L)
			{
				RoomId = p1.RoomId;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				RoomId = p1.ReadUInt64();
				break;
			case 16u:
				MatchId = p1.ReadInt32();
				break;
			}
		}
	}
}
