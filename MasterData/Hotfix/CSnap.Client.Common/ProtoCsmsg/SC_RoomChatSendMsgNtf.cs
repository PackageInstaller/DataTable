using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_RoomChatSendMsgNtf : IMessage<SC_RoomChatSendMsgNtf>, IMessage, IEquatable<SC_RoomChatSendMsgNtf>, IDeepCloneable<SC_RoomChatSendMsgNtf>
{
	private static readonly MessageParser<SC_RoomChatSendMsgNtf> _parser = new MessageParser<SC_RoomChatSendMsgNtf>(() => new SC_RoomChatSendMsgNtf());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private int roomId_;

	public const int RoomTypeFieldNumber = 2;

	private int roomType_;

	public const int MsgsFieldNumber = 3;

	private static readonly FieldCodec<RoomChatMsg> _repeated_msgs_codec = FieldCodec.ForMessage(26u, RoomChatMsg.Parser);

	private readonly RepeatedField<RoomChatMsg> msgs_ = new RepeatedField<RoomChatMsg>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_RoomChatSendMsgNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(11);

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
	public RepeatedField<RoomChatMsg> Msgs => msgs_;

	[DebuggerNonUserCode]
	public SC_RoomChatSendMsgNtf()
	{
	}

	[DebuggerNonUserCode]
	public SC_RoomChatSendMsgNtf(SC_RoomChatSendMsgNtf other)
		: this()
	{
		roomId_ = other.roomId_;
		roomType_ = other.roomType_;
		msgs_ = other.msgs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RoomChatSendMsgNtf Clone()
	{
		return new SC_RoomChatSendMsgNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RoomChatSendMsgNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RoomChatSendMsgNtf other)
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
		if (!msgs_.Equals(other.msgs_))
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
		num ^= msgs_.GetHashCode();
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
		msgs_.WriteTo(output, _repeated_msgs_codec);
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
		num += msgs_.CalculateSize(_repeated_msgs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RoomChatSendMsgNtf other)
	{
		if (other != null)
		{
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			msgs_.Add(other.msgs_);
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
				RoomId = input.ReadInt32();
				break;
			case 16u:
				RoomType = input.ReadInt32();
				break;
			case 26u:
				msgs_.AddEntriesFrom(input, _repeated_msgs_codec);
				break;
			}
		}
	}
}
