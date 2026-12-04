using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class CS_RoomChatSendMsgReq : IMessage<CS_RoomChatSendMsgReq>, IMessage, IEquatable<CS_RoomChatSendMsgReq>, IDeepCloneable<CS_RoomChatSendMsgReq>
{
	private static readonly MessageParser<CS_RoomChatSendMsgReq> _parser = new MessageParser<CS_RoomChatSendMsgReq>(() => new CS_RoomChatSendMsgReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private int roomId_;

	public const int RoomTypeFieldNumber = 2;

	private int roomType_;

	public const int MsgFieldNumber = 3;

	private RoomChatMsg msg_;

	public const int InvalidParseCodeFieldNumber = 4;

	private ErrorCode invalidParseCode_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_RoomChatSendMsgReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomType
	{
		get
		{
			return roomType_;
		}
		set
		{
			roomType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RoomChatMsg Msg
	{
		get
		{
			return msg_;
		}
		set
		{
			msg_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ErrorCode InvalidParseCode
	{
		get
		{
			return invalidParseCode_;
		}
		set
		{
			invalidParseCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_RoomChatSendMsgReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_RoomChatSendMsgReq(CS_RoomChatSendMsgReq other)
		: this()
	{
		roomId_ = other.roomId_;
		roomType_ = other.roomType_;
		msg_ = ((other.msg_ != null) ? other.msg_.Clone() : null);
		invalidParseCode_ = other.invalidParseCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_RoomChatSendMsgReq Clone()
	{
		return new CS_RoomChatSendMsgReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_RoomChatSendMsgReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_RoomChatSendMsgReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (!object.Equals(Msg, other.Msg))
		{
			return false;
		}
		if (InvalidParseCode != other.InvalidParseCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (msg_ != null)
		{
			num ^= Msg.GetHashCode();
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num ^= InvalidParseCode.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (RoomId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoomId);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoomType);
		}
		if (msg_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Msg);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			output.WriteRawTag(32);
			output.WriteEnum((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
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
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (msg_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Msg);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_RoomChatSendMsgReq other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoomId != 0)
		{
			RoomId = other.RoomId;
		}
		if (other.RoomType != 0)
		{
			RoomType = other.RoomType;
		}
		if (other.msg_ != null)
		{
			if (msg_ == null)
			{
				Msg = new RoomChatMsg();
			}
			Msg.MergeFrom(other.Msg);
		}
		if (other.InvalidParseCode != ErrorCode.Success)
		{
			InvalidParseCode = other.InvalidParseCode;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				RoomId = input.ReadInt32();
				break;
			case 16u:
				RoomType = input.ReadInt32();
				break;
			case 26u:
				if (msg_ == null)
				{
					Msg = new RoomChatMsg();
				}
				input.ReadMessage(Msg);
				break;
			case 32u:
				InvalidParseCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
