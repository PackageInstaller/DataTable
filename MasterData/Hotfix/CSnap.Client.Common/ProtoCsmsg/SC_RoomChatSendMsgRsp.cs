using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RoomChatSendMsgRsp : IMessage<SC_RoomChatSendMsgRsp>, IMessage, IEquatable<SC_RoomChatSendMsgRsp>, IDeepCloneable<SC_RoomChatSendMsgRsp>
{
	private static readonly MessageParser<SC_RoomChatSendMsgRsp> _parser = new MessageParser<SC_RoomChatSendMsgRsp>(() => new SC_RoomChatSendMsgRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int RoomIdFieldNumber = 2;

	private int roomId_;

	public const int RoomTypeFieldNumber = 3;

	private int roomType_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_RoomChatSendMsgRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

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
	public SC_RoomChatSendMsgRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_RoomChatSendMsgRsp(SC_RoomChatSendMsgRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		roomId_ = other.roomId_;
		roomType_ = other.roomType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RoomChatSendMsgRsp Clone()
	{
		return new SC_RoomChatSendMsgRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RoomChatSendMsgRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RoomChatSendMsgRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoomId);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(RoomType);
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
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RoomChatSendMsgRsp other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				ErrCode = input.ReadInt32();
				break;
			case 16u:
				RoomId = input.ReadInt32();
				break;
			case 24u:
				RoomType = input.ReadInt32();
				break;
			}
		}
	}
}
