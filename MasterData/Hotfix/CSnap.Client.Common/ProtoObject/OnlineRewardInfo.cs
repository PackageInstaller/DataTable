using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class OnlineRewardInfo : IMessage<OnlineRewardInfo>, IMessage, IEquatable<OnlineRewardInfo>, IDeepCloneable<OnlineRewardInfo>
{
	private static readonly MessageParser<OnlineRewardInfo> _parser = new MessageParser<OnlineRewardInfo>(() => new OnlineRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int AccumulateTimeFieldNumber = 2;

	private long accumulateTime_;

	public const int BeginTimeFieldNumber = 3;

	private long beginTime_;

	public const int ResetTimeFieldNumber = 4;

	private long resetTime_;

	public const int HasGainIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_hasGainId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> hasGainId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<OnlineRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOnlineRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long AccumulateTime
	{
		get
		{
			return accumulateTime_;
		}
		set
		{
			accumulateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ResetTime
	{
		get
		{
			return resetTime_;
		}
		set
		{
			resetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HasGainId => hasGainId_;

	[DebuggerNonUserCode]
	public OnlineRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public OnlineRewardInfo(OnlineRewardInfo other)
		: this()
	{
		activityId_ = other.activityId_;
		accumulateTime_ = other.accumulateTime_;
		beginTime_ = other.beginTime_;
		resetTime_ = other.resetTime_;
		hasGainId_ = other.hasGainId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public OnlineRewardInfo Clone()
	{
		return new OnlineRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(OnlineRewardInfo other)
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
		if (AccumulateTime != other.AccumulateTime)
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (ResetTime != other.ResetTime)
		{
			return false;
		}
		if (!hasGainId_.Equals(other.hasGainId_))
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
		if (AccumulateTime != 0L)
		{
			num ^= AccumulateTime.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (ResetTime != 0L)
		{
			num ^= ResetTime.GetHashCode();
		}
		num ^= hasGainId_.GetHashCode();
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
		if (AccumulateTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(AccumulateTime);
		}
		if (BeginTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(BeginTime);
		}
		if (ResetTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ResetTime);
		}
		hasGainId_.WriteTo(output, _repeated_hasGainId_codec);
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
		if (AccumulateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccumulateTime);
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (ResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ResetTime);
		}
		num += hasGainId_.CalculateSize(_repeated_hasGainId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OnlineRewardInfo other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.AccumulateTime != 0L)
			{
				AccumulateTime = other.AccumulateTime;
			}
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.ResetTime != 0L)
			{
				ResetTime = other.ResetTime;
			}
			hasGainId_.Add(other.hasGainId_);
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
				AccumulateTime = input.ReadInt64();
				break;
			case 24u:
				BeginTime = input.ReadInt64();
				break;
			case 32u:
				ResetTime = input.ReadInt64();
				break;
			case 40u:
			case 42u:
				hasGainId_.AddEntriesFrom(input, _repeated_hasGainId_codec);
				break;
			}
		}
	}
}
