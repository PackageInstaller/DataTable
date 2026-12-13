using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomKickOffReq : IMessage<PVPLobbyRoomKickOffReq>, IMessage, IEquatable<PVPLobbyRoomKickOffReq>, IDeepCloneable<PVPLobbyRoomKickOffReq>
{
	private static readonly MessageParser<PVPLobbyRoomKickOffReq> _parser = new MessageParser<PVPLobbyRoomKickOffReq>(() => new PVPLobbyRoomKickOffReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int KickUserIdFieldNumber = 5;

	private string KickUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomKickOffReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(10);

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
	public string KickUserId
	{
		get
		{
			return KickUserId_;
		}
		set
		{
			KickUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffReq(PVPLobbyRoomKickOffReq _1)
		: this()
	{
		RoomId_ = _1.RoomId_;
		KickUserId_ = _1.KickUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffReq Clone()
	{
		return new PVPLobbyRoomKickOffReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomKickOffReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomKickOffReq _1)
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
		if (KickUserId != _1.KickUserId)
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
		if (KickUserId.Length != 0)
		{
			num ^= KickUserId.GetHashCode();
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
		if (KickUserId.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(KickUserId);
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
		if (KickUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KickUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomKickOffReq _1)
	{
		if (_1 != null)
		{
			if (_1.RoomId != 0)
			{
				RoomId = _1.RoomId;
			}
			if (_1.KickUserId.Length != 0)
			{
				KickUserId = _1.KickUserId;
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
			case 32u:
				RoomId = _1.ReadInt32();
				break;
			case 42u:
				KickUserId = _1.ReadString();
				break;
			}
		}
	}
}
