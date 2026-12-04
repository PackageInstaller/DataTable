using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityInfo : IMessage<ActivityInfo>, IMessage, IEquatable<ActivityInfo>, IDeepCloneable<ActivityInfo>
{
	private static readonly MessageParser<ActivityInfo> _parser = new MessageParser<ActivityInfo>(() => new ActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int StartTimeFieldNumber = 3;

	private long startTime_;

	public const int EndTimeFieldNumber = 4;

	private long endTime_;

	public const int DelayEndTimeFieldNumber = 5;

	private long delayEndTime_;

	public const int IsNewFieldNumber = 6;

	private bool isNew_;

	public const int IsShowFieldNumber = 7;

	private bool isShow_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(2);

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
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsShow
	{
		get
		{
			return isShow_;
		}
		set
		{
			isShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ActivityInfo(ActivityInfo other)
		: this()
	{
		activityId_ = other.activityId_;
		state_ = other.state_;
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		delayEndTime_ = other.delayEndTime_;
		isNew_ = other.isNew_;
		isShow_ = other.isShow_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityInfo Clone()
	{
		return new ActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityInfo other)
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
		if (State != other.State)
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
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (IsShow != other.IsShow)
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
		if (State != 0)
		{
			num ^= State.GetHashCode();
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
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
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
		if (State != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(State);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(EndTime);
		}
		if (DelayEndTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(DelayEndTime);
		}
		if (IsNew)
		{
			output.WriteRawTag(48);
			output.WriteBool(IsNew);
		}
		if (IsShow)
		{
			output.WriteRawTag(56);
			output.WriteBool(IsShow);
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
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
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
		if (IsNew)
		{
			num += 2;
		}
		if (IsShow)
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
	public void MergeFrom(ActivityInfo other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.State != 0)
			{
				State = other.State;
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
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.IsShow)
			{
				IsShow = other.IsShow;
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
				State = input.ReadInt32();
				break;
			case 24u:
				StartTime = input.ReadInt64();
				break;
			case 32u:
				EndTime = input.ReadInt64();
				break;
			case 40u:
				DelayEndTime = input.ReadInt64();
				break;
			case 48u:
				IsNew = input.ReadBool();
				break;
			case 56u:
				IsShow = input.ReadBool();
				break;
			}
		}
	}
}
