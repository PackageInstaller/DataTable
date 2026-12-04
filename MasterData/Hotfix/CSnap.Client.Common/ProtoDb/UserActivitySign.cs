using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivitySign : IMessage<UserActivitySign>, IMessage, IEquatable<UserActivitySign>, IDeepCloneable<UserActivitySign>
{
	private static readonly MessageParser<UserActivitySign> _parser = new MessageParser<UserActivitySign>(() => new UserActivitySign());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int RewardSignDaysFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardSignDays_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardSignDays_ = new RepeatedField<int>();

	public const int InitCumulativeLoginDaysFieldNumber = 3;

	private int initCumulativeLoginDays_;

	public const int RechargeIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_rechargeIdList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> rechargeIdList_ = new RepeatedField<int>();

	public const int DayCountFieldNumber = 5;

	private int dayCount_;

	public const int LastSignTimeFieldNumber = 6;

	private long lastSignTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserActivitySign> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySignReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardSignDays => rewardSignDays_;

	[DebuggerNonUserCode]
	public int InitCumulativeLoginDays
	{
		get
		{
			return initCumulativeLoginDays_;
		}
		set
		{
			initCumulativeLoginDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RechargeIdList => rechargeIdList_;

	[DebuggerNonUserCode]
	public int DayCount
	{
		get
		{
			return dayCount_;
		}
		set
		{
			dayCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSignTime
	{
		get
		{
			return lastSignTime_;
		}
		set
		{
			lastSignTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivitySign()
	{
	}

	[DebuggerNonUserCode]
	public UserActivitySign(UserActivitySign other)
		: this()
	{
		activityId_ = other.activityId_;
		rewardSignDays_ = other.rewardSignDays_.Clone();
		initCumulativeLoginDays_ = other.initCumulativeLoginDays_;
		rechargeIdList_ = other.rechargeIdList_.Clone();
		dayCount_ = other.dayCount_;
		lastSignTime_ = other.lastSignTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivitySign Clone()
	{
		return new UserActivitySign(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivitySign);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivitySign other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!rewardSignDays_.Equals(other.rewardSignDays_))
		{
			return false;
		}
		if (InitCumulativeLoginDays != other.InitCumulativeLoginDays)
		{
			return false;
		}
		if (!rechargeIdList_.Equals(other.rechargeIdList_))
		{
			return false;
		}
		if (DayCount != other.DayCount)
		{
			return false;
		}
		if (LastSignTime != other.LastSignTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= rewardSignDays_.GetHashCode();
		if (InitCumulativeLoginDays != 0)
		{
			num ^= InitCumulativeLoginDays.GetHashCode();
		}
		num ^= rechargeIdList_.GetHashCode();
		if (DayCount != 0)
		{
			num ^= DayCount.GetHashCode();
		}
		if (LastSignTime != 0L)
		{
			num ^= LastSignTime.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ActivityId);
		}
		rewardSignDays_.WriteTo(output, _repeated_rewardSignDays_codec);
		if (InitCumulativeLoginDays != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(InitCumulativeLoginDays);
		}
		rechargeIdList_.WriteTo(output, _repeated_rechargeIdList_codec);
		if (DayCount != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(DayCount);
		}
		if (LastSignTime != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(LastSignTime);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += rewardSignDays_.CalculateSize(_repeated_rewardSignDays_codec);
		if (InitCumulativeLoginDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitCumulativeLoginDays);
		}
		num += rechargeIdList_.CalculateSize(_repeated_rechargeIdList_codec);
		if (DayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DayCount);
		}
		if (LastSignTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSignTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivitySign other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			rewardSignDays_.Add(other.rewardSignDays_);
			if (other.InitCumulativeLoginDays != 0)
			{
				InitCumulativeLoginDays = other.InitCumulativeLoginDays;
			}
			rechargeIdList_.Add(other.rechargeIdList_);
			if (other.DayCount != 0)
			{
				DayCount = other.DayCount;
			}
			if (other.LastSignTime != 0L)
			{
				LastSignTime = other.LastSignTime;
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
				ActivityId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				rewardSignDays_.AddEntriesFrom(input, _repeated_rewardSignDays_codec);
				break;
			case 24u:
				InitCumulativeLoginDays = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				rechargeIdList_.AddEntriesFrom(input, _repeated_rechargeIdList_codec);
				break;
			case 40u:
				DayCount = input.ReadInt32();
				break;
			case 48u:
				LastSignTime = input.ReadInt64();
				break;
			}
		}
	}
}
