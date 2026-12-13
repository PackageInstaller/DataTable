using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomIgnoreCharAck : IMessage<PVPLobbyRoomIgnoreCharAck>, IMessage, IEquatable<PVPLobbyRoomIgnoreCharAck>, IDeepCloneable<PVPLobbyRoomIgnoreCharAck>
{
	private static readonly MessageParser<PVPLobbyRoomIgnoreCharAck> _parser = new MessageParser<PVPLobbyRoomIgnoreCharAck>(() => new PVPLobbyRoomIgnoreCharAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoomIdFieldNumber = 4;

	private int RoomId_;

	public const int RoomUpdateFieldNumber = 5;

	private ProPVPLobbyRoomUpdateState RoomUpdate_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomIgnoreCharAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(5);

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
	public PVPLobbyRoomIgnoreCharAck()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomIgnoreCharAck(PVPLobbyRoomIgnoreCharAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RoomId_ = _1.RoomId_;
		RoomUpdate_ = ((_1.RoomUpdate_ != null) ? _1.RoomUpdate_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomIgnoreCharAck Clone()
	{
		return new PVPLobbyRoomIgnoreCharAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomIgnoreCharAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomIgnoreCharAck _1)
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
		if (RoomUpdate_ != null)
		{
			_1.WriteRawTag(42);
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
	public void MergeFrom(PVPLobbyRoomIgnoreCharAck _1)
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
