using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivityOnlineReward : IMessage<UserActivityOnlineReward>, IMessage, IEquatable<UserActivityOnlineReward>, IDeepCloneable<UserActivityOnlineReward>
{
	private static readonly MessageParser<UserActivityOnlineReward> _parser = new MessageParser<UserActivityOnlineReward>(() => new UserActivityOnlineReward());

	private UnknownFieldSet _unknownFields;

	public const int RewardInfosFieldNumber = 1;

	private static readonly FieldCodec<OnlineRewardInfo> _repeated_rewardInfos_codec = FieldCodec.ForMessage(10u, OnlineRewardInfo.Parser);

	private readonly RepeatedField<OnlineRewardInfo> rewardInfos_ = new RepeatedField<OnlineRewardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityOnlineReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOnlineRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<OnlineRewardInfo> RewardInfos => rewardInfos_;

	[DebuggerNonUserCode]
	public UserActivityOnlineReward()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityOnlineReward(UserActivityOnlineReward other)
		: this()
	{
		rewardInfos_ = other.rewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityOnlineReward Clone()
	{
		return new UserActivityOnlineReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityOnlineReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityOnlineReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rewardInfos_.Equals(other.rewardInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= rewardInfos_.GetHashCode();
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
		rewardInfos_.WriteTo(output, _repeated_rewardInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += rewardInfos_.CalculateSize(_repeated_rewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityOnlineReward other)
	{
		if (other != null)
		{
			rewardInfos_.Add(other.rewardInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				rewardInfos_.AddEntriesFrom(input, _repeated_rewardInfos_codec);
			}
		}
	}
}
