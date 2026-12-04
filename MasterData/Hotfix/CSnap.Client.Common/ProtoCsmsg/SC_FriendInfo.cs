using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_FriendInfo : IMessage<SC_FriendInfo>, IMessage, IEquatable<SC_FriendInfo>, IDeepCloneable<SC_FriendInfo>
{
	private static readonly MessageParser<SC_FriendInfo> _parser = new MessageParser<SC_FriendInfo>(() => new SC_FriendInfo());

	private UnknownFieldSet _unknownFields;

	public const int FriendListFieldNumber = 1;

	private static readonly FieldCodec<FriendBaseInfo> _repeated_friendList_codec = FieldCodec.ForMessage(10u, FriendBaseInfo.Parser);

	private readonly RepeatedField<FriendBaseInfo> friendList_ = new RepeatedField<FriendBaseInfo>();

	public const int BlackFriendListFieldNumber = 2;

	private static readonly FieldCodec<FriendBaseInfo> _repeated_blackFriendList_codec = FieldCodec.ForMessage(18u, FriendBaseInfo.Parser);

	private readonly RepeatedField<FriendBaseInfo> blackFriendList_ = new RepeatedField<FriendBaseInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_FriendInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<FriendBaseInfo> FriendList => friendList_;

	[DebuggerNonUserCode]
	public RepeatedField<FriendBaseInfo> BlackFriendList => blackFriendList_;

	[DebuggerNonUserCode]
	public SC_FriendInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_FriendInfo(SC_FriendInfo other)
		: this()
	{
		friendList_ = other.friendList_.Clone();
		blackFriendList_ = other.blackFriendList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_FriendInfo Clone()
	{
		return new SC_FriendInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_FriendInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_FriendInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!friendList_.Equals(other.friendList_))
		{
			return false;
		}
		if (!blackFriendList_.Equals(other.blackFriendList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= friendList_.GetHashCode();
		num ^= blackFriendList_.GetHashCode();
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
		friendList_.WriteTo(output, _repeated_friendList_codec);
		blackFriendList_.WriteTo(output, _repeated_blackFriendList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += friendList_.CalculateSize(_repeated_friendList_codec);
		num += blackFriendList_.CalculateSize(_repeated_blackFriendList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_FriendInfo other)
	{
		if (other != null)
		{
			friendList_.Add(other.friendList_);
			blackFriendList_.Add(other.blackFriendList_);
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
			case 10u:
				friendList_.AddEntriesFrom(input, _repeated_friendList_codec);
				break;
			case 18u:
				blackFriendList_.AddEntriesFrom(input, _repeated_blackFriendList_codec);
				break;
			}
		}
	}
}
