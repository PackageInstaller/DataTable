using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_JoinChatRoomInfoReq : IMessage<CS_JoinChatRoomInfoReq>, IMessage, IEquatable<CS_JoinChatRoomInfoReq>, IDeepCloneable<CS_JoinChatRoomInfoReq>
{
	private static readonly MessageParser<CS_JoinChatRoomInfoReq> _parser = new MessageParser<CS_JoinChatRoomInfoReq>(() => new CS_JoinChatRoomInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomTypeFieldNumber = 1;

	private int roomType_;

	public const int RoomIdFieldNumber = 2;

	private int roomId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_JoinChatRoomInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_JoinChatRoomInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_JoinChatRoomInfoReq(CS_JoinChatRoomInfoReq other)
		: this()
	{
		roomType_ = other.roomType_;
		roomId_ = other.roomId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_JoinChatRoomInfoReq Clone()
	{
		return new CS_JoinChatRoomInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_JoinChatRoomInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_JoinChatRoomInfoReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream output)
	{
		if (RoomType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoomType);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoomId);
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
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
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
	public void MergeFrom(CS_JoinChatRoomInfoReq other)
	{
		if (other != null)
		{
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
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
				RoomType = input.ReadInt32();
				break;
			case 16u:
				RoomId = input.ReadInt32();
				break;
			}
		}
	}
}
