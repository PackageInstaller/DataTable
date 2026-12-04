using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserFriend : IMessage<UserFriend>, IMessage, IEquatable<UserFriend>, IDeepCloneable<UserFriend>
{
	private static readonly MessageParser<UserFriend> _parser = new MessageParser<UserFriend>(() => new UserFriend());

	private UnknownFieldSet _unknownFields;

	public const int FriendListFieldNumber = 1;

	private static readonly FieldCodec<FriendInfo> _repeated_friendList_codec = FieldCodec.ForMessage(10u, FriendInfo.Parser);

	private readonly RepeatedField<FriendInfo> friendList_ = new RepeatedField<FriendInfo>();

	public const int BlackListFieldNumber = 2;

	private static readonly FieldCodec<FriendInfo> _repeated_blackList_codec = FieldCodec.ForMessage(18u, FriendInfo.Parser);

	private readonly RepeatedField<FriendInfo> blackList_ = new RepeatedField<FriendInfo>();

	public const int ApplyInfosFieldNumber = 3;

	private static readonly FieldCodec<FriendInfo> _repeated_applyInfos_codec = FieldCodec.ForMessage(26u, FriendInfo.Parser);

	private readonly RepeatedField<FriendInfo> applyInfos_ = new RepeatedField<FriendInfo>();

	public const int RecentBattleFieldNumber = 4;

	private static readonly FieldCodec<FriendInfo> _repeated_recentBattle_codec = FieldCodec.ForMessage(34u, FriendInfo.Parser);

	private readonly RepeatedField<FriendInfo> recentBattle_ = new RepeatedField<FriendInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<FriendInfo> FriendList => friendList_;

	[DebuggerNonUserCode]
	public RepeatedField<FriendInfo> BlackList => blackList_;

	[DebuggerNonUserCode]
	public RepeatedField<FriendInfo> ApplyInfos => applyInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<FriendInfo> RecentBattle => recentBattle_;

	[DebuggerNonUserCode]
	public UserFriend()
	{
	}

	[DebuggerNonUserCode]
	public UserFriend(UserFriend other)
		: this()
	{
		friendList_ = other.friendList_.Clone();
		blackList_ = other.blackList_.Clone();
		applyInfos_ = other.applyInfos_.Clone();
		recentBattle_ = other.recentBattle_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserFriend Clone()
	{
		return new UserFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserFriend other)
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
		if (!blackList_.Equals(other.blackList_))
		{
			return false;
		}
		if (!applyInfos_.Equals(other.applyInfos_))
		{
			return false;
		}
		if (!recentBattle_.Equals(other.recentBattle_))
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
		num ^= blackList_.GetHashCode();
		num ^= applyInfos_.GetHashCode();
		num ^= recentBattle_.GetHashCode();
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
		blackList_.WriteTo(output, _repeated_blackList_codec);
		applyInfos_.WriteTo(output, _repeated_applyInfos_codec);
		recentBattle_.WriteTo(output, _repeated_recentBattle_codec);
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
		num += blackList_.CalculateSize(_repeated_blackList_codec);
		num += applyInfos_.CalculateSize(_repeated_applyInfos_codec);
		num += recentBattle_.CalculateSize(_repeated_recentBattle_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserFriend other)
	{
		if (other != null)
		{
			friendList_.Add(other.friendList_);
			blackList_.Add(other.blackList_);
			applyInfos_.Add(other.applyInfos_);
			recentBattle_.Add(other.recentBattle_);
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
				blackList_.AddEntriesFrom(input, _repeated_blackList_codec);
				break;
			case 26u:
				applyInfos_.AddEntriesFrom(input, _repeated_applyInfos_codec);
				break;
			case 34u:
				recentBattle_.AddEntriesFrom(input, _repeated_recentBattle_codec);
				break;
			}
		}
	}
}
