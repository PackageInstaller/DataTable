using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomQuitReq : IMessage<PeakArenaBattleLiveRoomQuitReq>, IMessage, IEquatable<PeakArenaBattleLiveRoomQuitReq>, IDeepCloneable<PeakArenaBattleLiveRoomQuitReq>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomQuitReq> _parser = new MessageParser<PeakArenaBattleLiveRoomQuitReq>(() => new PeakArenaBattleLiveRoomQuitReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private ulong RoomId_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomQuitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(54);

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
	public PeakArenaBattleLiveRoomQuitReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomQuitReq(PeakArenaBattleLiveRoomQuitReq p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomQuitReq Clone()
	{
		return new PeakArenaBattleLiveRoomQuitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleLiveRoomQuitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomQuitReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomQuitReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoomId != 0L)
			{
				RoomId = p1.RoomId;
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
				RoomId = p1.ReadUInt64();
			}
		}
	}
}
