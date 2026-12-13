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
	public PVPLobbyRoomKickOffAck(PVPLobbyRoomKickOffAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RoomId_ = _1.RoomId_;
		KickUserId_ = _1.KickUserId_;
		RoomUpdate_ = ((_1.RoomUpdate_ != null) ? _1.RoomUpdate_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomKickOffAck Clone()
	{
		return new PVPLobbyRoomKickOffAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomKickOffAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomKickOffAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		if (KickUserId != _1.KickUserId)
		{
			return false;
		}
		if (!object.Equals(RoomUpdate, _1.RoomUpdate))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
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
		if (RoomUpdate_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(RoomUpdate);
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
	public void MergeFrom(PVPLobbyRoomKickOffAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.RoomId != 0)
		{
			RoomId = _1.RoomId;
		}
		if (_1.KickUserId.Length != 0)
		{
			KickUserId = _1.KickUserId;
		}
		if (_1.RoomUpdate_ != null)
		{
			if (RoomUpdate_ == null)
			{
				RoomUpdate_ = new ProPVPLobbyRoomUpdateState();
			}
			RoomUpdate.MergeFrom(_1.RoomUpdate);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 32u:
				RoomId = _1.ReadInt32();
				break;
			case 42u:
				KickUserId = _1.ReadString();
				break;
			case 50u:
				if (RoomUpdate_ == null)
				{
					RoomUpdate_ = new ProPVPLobbyRoomUpdateState();
				}
				_1.ReadMessage(RoomUpdate_);
				break;
			}
		}
	}
}
