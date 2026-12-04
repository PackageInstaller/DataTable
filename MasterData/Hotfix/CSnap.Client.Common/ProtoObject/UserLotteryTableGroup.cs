using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserLotteryTableGroup : IMessage<UserLotteryTableGroup>, IMessage, IEquatable<UserLotteryTableGroup>, IDeepCloneable<UserLotteryTableGroup>
{
	private static readonly MessageParser<UserLotteryTableGroup> _parser = new MessageParser<UserLotteryTableGroup>(() => new UserLotteryTableGroup());

	private UnknownFieldSet _unknownFields;

	public const int IsCollectRewardFieldNumber = 1;

	private bool isCollectReward_;

	public const int FirstGiftFieldNumber = 2;

	private bool firstGift_;

	[DebuggerNonUserCode]
	public static MessageParser<UserLotteryTableGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsCollectReward
	{
		get
		{
			return isCollectReward_;
		}
		set
		{
			isCollectReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstGift
	{
		get
		{
			return firstGift_;
		}
		set
		{
			firstGift_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserLotteryTableGroup()
	{
	}

	[DebuggerNonUserCode]
	public UserLotteryTableGroup(UserLotteryTableGroup other)
		: this()
	{
		isCollectReward_ = other.isCollectReward_;
		firstGift_ = other.firstGift_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserLotteryTableGroup Clone()
	{
		return new UserLotteryTableGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserLotteryTableGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserLotteryTableGroup other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsCollectReward != other.IsCollectReward)
		{
			return false;
		}
		if (FirstGift != other.FirstGift)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsCollectReward)
		{
			num ^= IsCollectReward.GetHashCode();
		}
		if (FirstGift)
		{
			num ^= FirstGift.GetHashCode();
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
		if (IsCollectReward)
		{
			output.WriteRawTag(8);
			output.WriteBool(IsCollectReward);
		}
		if (FirstGift)
		{
			output.WriteRawTag(16);
			output.WriteBool(FirstGift);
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
		if (IsCollectReward)
		{
			num += 2;
		}
		if (FirstGift)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserLotteryTableGroup other)
	{
		if (other != null)
		{
			if (other.IsCollectReward)
			{
				IsCollectReward = other.IsCollectReward;
			}
			if (other.FirstGift)
			{
				FirstGift = other.FirstGift;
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
				IsCollectReward = input.ReadBool();
				break;
			case 16u:
				FirstGift = input.ReadBool();
				break;
			}
		}
	}
}
