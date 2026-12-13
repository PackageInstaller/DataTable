using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomQuitReq : IMessage<PVPLobbyRoomQuitReq>, IMessage, IEquatable<PVPLobbyRoomQuitReq>, IDeepCloneable<PVPLobbyRoomQuitReq>
{
	private static readonly MessageParser<PVPLobbyRoomQuitReq> _parser = new MessageParser<PVPLobbyRoomQuitReq>(() => new PVPLobbyRoomQuitReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomQuitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoomId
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
	public PVPLobbyRoomQuitReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomQuitReq(PVPLobbyRoomQuitReq _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomQuitReq Clone()
	{
		return new PVPLobbyRoomQuitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomQuitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomQuitReq _1)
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
		if (RoomId != 0)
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
		if (RoomId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoomId);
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
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomQuitReq _1)
	{
		if (_1 != null)
		{
			if (_1.RoomId != 0)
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
			if (num != 32)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				RoomId = _1.ReadInt32();
			}
		}
	}
}
