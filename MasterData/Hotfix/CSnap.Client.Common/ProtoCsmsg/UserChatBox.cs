using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class UserChatBox : IMessage<UserChatBox>, IMessage, IEquatable<UserChatBox>, IDeepCloneable<UserChatBox>
{
	private static readonly MessageParser<UserChatBox> _parser = new MessageParser<UserChatBox>(() => new UserChatBox());

	private UnknownFieldSet _unknownFields;

	public const int FromUidFieldNumber = 1;

	private uint fromUid_;

	public const int MsgsFieldNumber = 2;

	private static readonly FieldCodec<FriendChatMsg> _repeated_msgs_codec = FieldCodec.ForMessage(18u, FriendChatMsg.Parser);

	private readonly RepeatedField<FriendChatMsg> msgs_ = new RepeatedField<FriendChatMsg>();

	[DebuggerNonUserCode]
	public static MessageParser<UserChatBox> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint FromUid
	{
		get
		{
			return fromUid_;
		}
		set
		{
			fromUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FriendChatMsg> Msgs => msgs_;

	[DebuggerNonUserCode]
	public UserChatBox()
	{
	}

	[DebuggerNonUserCode]
	public UserChatBox(UserChatBox other)
		: this()
	{
		fromUid_ = other.fromUid_;
		msgs_ = other.msgs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserChatBox Clone()
	{
		return new UserChatBox(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserChatBox);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserChatBox other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FromUid != other.FromUid)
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
		if (FromUid != 0)
		{
			num ^= FromUid.GetHashCode();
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
		if (FromUid != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(FromUid);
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
		if (FromUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FromUid);
		}
		num += msgs_.CalculateSize(_repeated_msgs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserChatBox other)
	{
		if (other != null)
		{
			if (other.FromUid != 0)
			{
				FromUid = other.FromUid;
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
				FromUid = input.ReadUInt32();
				break;
			case 18u:
				msgs_.AddEntriesFrom(input, _repeated_msgs_codec);
				break;
			}
		}
	}
}
