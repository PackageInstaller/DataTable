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
	public PeakArenaBattleLiveRoomQuitReq(PeakArenaBattleLiveRoomQuitReq _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomQuitReq Clone()
	{
		return new PeakArenaBattleLiveRoomQuitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBattleLiveRoomQuitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomQuitReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RoomId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(RoomId);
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
	public void MergeFrom(PeakArenaBattleLiveRoomQuitReq _1)
	{
		if (_1 != null)
		{
			if (_1.RoomId != 0L)
			{
				RoomId = _1.RoomId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				RoomId = _1.ReadUInt64();
			}
		}
	}
}
