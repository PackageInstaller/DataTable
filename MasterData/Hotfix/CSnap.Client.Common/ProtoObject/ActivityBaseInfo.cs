using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityBaseInfo : IMessage<ActivityBaseInfo>, IMessage, IEquatable<ActivityBaseInfo>, IDeepCloneable<ActivityBaseInfo>
{
	private static readonly MessageParser<ActivityBaseInfo> _parser = new MessageParser<ActivityBaseInfo>(() => new ActivityBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int StartTimeFieldNumber = 2;

	private long startTime_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	public const int DelayEndTimeFieldNumber = 4;

	private long delayEndTime_;

	public const int IsCloseFieldNumber = 5;

	private bool isClose_;

	public const int StateFieldNumber = 6;

	private int state_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(3);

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
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long DelayEndTime
	{
		get
		{
			return delayEndTime_;
		}
		set
		{
			delayEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsClose
	{
		get
		{
			return isClose_;
		}
		set
		{
			isClose_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ActivityBaseInfo(ActivityBaseInfo other)
		: this()
	{
		activityId_ = other.activityId_;
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		delayEndTime_ = other.delayEndTime_;
		isClose_ = other.isClose_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityBaseInfo Clone()
	{
		return new ActivityBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityBaseInfo other)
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
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (DelayEndTime != other.DelayEndTime)
		{
			return false;
		}
		if (IsClose != other.IsClose)
		{
			return false;
		}
		if (State != other.State)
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
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (DelayEndTime != 0L)
		{
			num ^= DelayEndTime.GetHashCode();
		}
		if (IsClose)
		{
			num ^= IsClose.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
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
		if (StartTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(EndTime);
		}
		if (DelayEndTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(DelayEndTime);
		}
		if (IsClose)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsClose);
		}
		if (State != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(State);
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
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (DelayEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DelayEndTime);
		}
		if (IsClose)
		{
			num += 2;
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityBaseInfo other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.DelayEndTime != 0L)
			{
				DelayEndTime = other.DelayEndTime;
			}
			if (other.IsClose)
			{
				IsClose = other.IsClose;
			}
			if (other.State != 0)
			{
				State = other.State;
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
				StartTime = input.ReadInt64();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			case 32u:
				DelayEndTime = input.ReadInt64();
				break;
			case 40u:
				IsClose = input.ReadBool();
				break;
			case 48u:
				State = input.ReadInt32();
				break;
			}
		}
	}
}
