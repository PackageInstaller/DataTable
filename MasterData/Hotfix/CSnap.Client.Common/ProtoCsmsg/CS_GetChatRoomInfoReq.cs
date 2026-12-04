using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetChatRoomInfoReq : IMessage<CS_GetChatRoomInfoReq>, IMessage, IEquatable<CS_GetChatRoomInfoReq>, IDeepCloneable<CS_GetChatRoomInfoReq>
{
	private static readonly MessageParser<CS_GetChatRoomInfoReq> _parser = new MessageParser<CS_GetChatRoomInfoReq>(() => new CS_GetChatRoomInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomTypeFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roomType_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roomType_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetChatRoomInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoomType => roomType_;

	[DebuggerNonUserCode]
	public CS_GetChatRoomInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetChatRoomInfoReq(CS_GetChatRoomInfoReq other)
		: this()
	{
		roomType_ = other.roomType_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetChatRoomInfoReq Clone()
	{
		return new CS_GetChatRoomInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetChatRoomInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetChatRoomInfoReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roomType_.Equals(other.roomType_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roomType_.GetHashCode();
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
		roomType_.WriteTo(output, _repeated_roomType_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roomType_.CalculateSize(_repeated_roomType_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetChatRoomInfoReq other)
	{
		if (other != null)
		{
			roomType_.Add(other.roomType_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				roomType_.AddEntriesFrom(input, _repeated_roomType_codec);
			}
		}
	}
}
