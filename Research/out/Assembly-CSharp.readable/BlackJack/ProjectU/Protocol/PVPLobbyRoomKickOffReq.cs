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
	public PVPLobbyRoomKickOffReq(PVPLobbyRoomKickOffReq p1)
		: this()
	{
		RoomId_ = p1.RoomId_;
		KickUserId_ = p1.KickUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffReq Clone()
	{
		return new PVPLobbyRoomKickOffReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomKickOffReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomKickOffReq p1)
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
		if (KickUserId != p1.KickUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RoomId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoomId);
		}
		if (KickUserId.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(KickUserId);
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
	public void MergeFrom(PVPLobbyRoomKickOffReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoomId != 0)
			{
				RoomId = p1.RoomId;
			}
			if (p1.KickUserId.Length != 0)
			{
				KickUserId = p1.KickUserId;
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
			case 32u:
				RoomId = p1.ReadInt32();
				break;
			case 42u:
				KickUserId = p1.ReadString();
				break;
			}
		}
	}
}
