using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomKickOffAck : IMessage<PVPLobbyRoomKickOffAck>, IMessage, IEquatable<PVPLobbyRoomKickOffAck>, IDeepCloneable<PVPLobbyRoomKickOffAck>
{
	private static readonly MessageParser<PVPLobbyRoomKickOffAck> _parser = new MessageParser<PVPLobbyRoomKickOffAck>(() => new PVPLobbyRoomKickOffAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int KickUserIdFieldNumber = 5;

	private string KickUserId_ = "";

	public const int RoomUpdateFieldNumber = 6;

	private ProPVPLobbyRoomUpdateState RoomUpdate_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomKickOffAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProPVPLobbyRoomUpdateState RoomUpdate
	{
		get
		{
			return RoomUpdate_;
		}
		set
		{
			RoomUpdate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffAck()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffAck(PVPLobbyRoomKickOffAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RoomId_ = p1.RoomId_;
		KickUserId_ = p1.KickUserId_;
		RoomUpdate_ = ((p1.RoomUpdate_ != null) ? p1.RoomUpdate_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffAck Clone()
	{
		return new PVPLobbyRoomKickOffAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomKickOffAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomKickOffAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
		}
		if (KickUserId != p1.KickUserId)
		{
			return false;
		}
		if (!object.Equals(RoomUpdate, p1.RoomUpdate))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (KickUserId.Length != 0)
		{
			num ^= KickUserId.GetHashCode();
		}
		if (RoomUpdate_ != null)
		{
			num ^= RoomUpdate.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		if (RoomUpdate_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(RoomUpdate);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (KickUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KickUserId);
		}
		if (RoomUpdate_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoomUpdate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomKickOffAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.RoomId != 0)
		{
			RoomId = p1.RoomId;
		}
		if (p1.KickUserId.Length != 0)
		{
			KickUserId = p1.KickUserId;
		}
		if (p1.RoomUpdate_ != null)
		{
			if (RoomUpdate_ == null)
			{
				RoomUpdate_ = new ProPVPLobbyRoomUpdateState();
			}
			RoomUpdate.MergeFrom(p1.RoomUpdate);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 32u:
				RoomId = p1.ReadInt32();
				break;
			case 42u:
				KickUserId = p1.ReadString();
				break;
			case 50u:
				if (RoomUpdate_ == null)
				{
					RoomUpdate_ = new ProPVPLobbyRoomUpdateState();
				}
				p1.ReadMessage(RoomUpdate_);
				break;
			}
		}
	}
}
