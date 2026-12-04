using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class WeekMonthCardInfo : IMessage<WeekMonthCardInfo>, IMessage, IEquatable<WeekMonthCardInfo>, IDeepCloneable<WeekMonthCardInfo>
{
	private static readonly MessageParser<WeekMonthCardInfo> _parser = new MessageParser<WeekMonthCardInfo>(() => new WeekMonthCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int CarIdFieldNumber = 1;

	private int carId_;

	public const int RechargeIdFieldNumber = 2;

	private int rechargeId_;

	public const int ExpireTimeFieldNumber = 3;

	private long expireTime_;

	public const int RewardTimeFieldNumber = 4;

	private long rewardTime_;

	[DebuggerNonUserCode]
	public static MessageParser<WeekMonthCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WeekMonthCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CarId
	{
		get
		{
			return carId_;
		}
		set
		{
			carId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RechargeId
	{
		get
		{
			return rechargeId_;
		}
		set
		{
			rechargeId_ = value;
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
	public long RewardTime
	{
		get
		{
			return rewardTime_;
		}
		set
		{
			rewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WeekMonthCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public WeekMonthCardInfo(WeekMonthCardInfo other)
		: this()
	{
		carId_ = other.carId_;
		rechargeId_ = other.rechargeId_;
		expireTime_ = other.expireTime_;
		rewardTime_ = other.rewardTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WeekMonthCardInfo Clone()
	{
		return new WeekMonthCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WeekMonthCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(WeekMonthCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CarId != other.CarId)
		{
			return false;
		}
		if (RechargeId != other.RechargeId)
		{
			return false;
		}
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		if (RewardTime != other.RewardTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CarId != 0)
		{
			num ^= CarId.GetHashCode();
		}
		if (RechargeId != 0)
		{
			num ^= RechargeId.GetHashCode();
		}
		if (ExpireTime != 0L)
		{
			num ^= ExpireTime.GetHashCode();
		}
		if (RewardTime != 0L)
		{
			num ^= RewardTime.GetHashCode();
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
		if (CarId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(CarId);
		}
		if (RechargeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RechargeId);
		}
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(ExpireTime);
		}
		if (RewardTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(RewardTime);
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
		if (CarId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarId);
		}
		if (RechargeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeId);
		}
		if (ExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTime);
		}
		if (RewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WeekMonthCardInfo other)
	{
		if (other != null)
		{
			if (other.CarId != 0)
			{
				CarId = other.CarId;
			}
			if (other.RechargeId != 0)
			{
				RechargeId = other.RechargeId;
			}
			if (other.ExpireTime != 0L)
			{
				ExpireTime = other.ExpireTime;
			}
			if (other.RewardTime != 0L)
			{
				RewardTime = other.RewardTime;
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
				CarId = input.ReadInt32();
				break;
			case 16u:
				RechargeId = input.ReadInt32();
				break;
			case 24u:
				ExpireTime = input.ReadInt64();
				break;
			case 32u:
				RewardTime = input.ReadInt64();
				break;
			}
		}
	}
}
