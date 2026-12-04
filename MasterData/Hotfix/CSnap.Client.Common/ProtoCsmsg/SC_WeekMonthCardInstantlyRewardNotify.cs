using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_WeekMonthCardInstantlyRewardNotify : IMessage<SC_WeekMonthCardInstantlyRewardNotify>, IMessage, IEquatable<SC_WeekMonthCardInstantlyRewardNotify>, IDeepCloneable<SC_WeekMonthCardInstantlyRewardNotify>
{
	private static readonly MessageParser<SC_WeekMonthCardInstantlyRewardNotify> _parser = new MessageParser<SC_WeekMonthCardInstantlyRewardNotify>(() => new SC_WeekMonthCardInstantlyRewardNotify());

	private UnknownFieldSet _unknownFields;

	public const int RewardInfoFieldNumber = 1;

	private WeekMonthCardReward rewardInfo_;

	public const int ExpireTimeFieldNumber = 2;

	private long expireTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_WeekMonthCardInstantlyRewardNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WeekMonthCardReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public WeekMonthCardReward RewardInfo
	{
		get
		{
			return rewardInfo_;
		}
		set
		{
			rewardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpireTime
	{
		get
		{
			return expireTime_;
		}
		set
		{
			expireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardInstantlyRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardInstantlyRewardNotify(SC_WeekMonthCardInstantlyRewardNotify other)
		: this()
	{
		rewardInfo_ = ((other.rewardInfo_ != null) ? other.rewardInfo_.Clone() : null);
		expireTime_ = other.expireTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardInstantlyRewardNotify Clone()
	{
		return new SC_WeekMonthCardInstantlyRewardNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_WeekMonthCardInstantlyRewardNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_WeekMonthCardInstantlyRewardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RewardInfo, other.RewardInfo))
		{
			return false;
		}
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (rewardInfo_ != null)
		{
			num ^= RewardInfo.GetHashCode();
		}
		if (ExpireTime != 0L)
		{
			num ^= ExpireTime.GetHashCode();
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
		if (rewardInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(RewardInfo);
		}
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ExpireTime);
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
		if (rewardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RewardInfo);
		}
		if (ExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_WeekMonthCardInstantlyRewardNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rewardInfo_ != null)
		{
			if (rewardInfo_ == null)
			{
				RewardInfo = new WeekMonthCardReward();
			}
			RewardInfo.MergeFrom(other.RewardInfo);
		}
		if (other.ExpireTime != 0L)
		{
			ExpireTime = other.ExpireTime;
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
			case 10u:
				if (rewardInfo_ == null)
				{
					RewardInfo = new WeekMonthCardReward();
				}
				input.ReadMessage(RewardInfo);
				break;
			case 16u:
				ExpireTime = input.ReadInt64();
				break;
			}
		}
	}
}
