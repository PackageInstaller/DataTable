using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityTask : IMessage<ActivityTask>, IMessage, IEquatable<ActivityTask>, IDeepCloneable<ActivityTask>
{
	private static readonly MessageParser<ActivityTask> _parser = new MessageParser<ActivityTask>(() => new ActivityTask());

	private UnknownFieldSet _unknownFields;

	public const int TaskIdFieldNumber = 1;

	private int taskId_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int LastRefreshTimeFieldNumber = 3;

	private long lastRefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityTask> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TaskId
	{
		get
		{
			return taskId_;
		}
		set
		{
			taskId_ = value;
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
	public long LastRefreshTime
	{
		get
		{
			return lastRefreshTime_;
		}
		set
		{
			lastRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityTask()
	{
	}

	[DebuggerNonUserCode]
	public ActivityTask(ActivityTask other)
		: this()
	{
		taskId_ = other.taskId_;
		state_ = other.state_;
		lastRefreshTime_ = other.lastRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityTask Clone()
	{
		return new ActivityTask(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityTask);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskId != other.TaskId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (LastRefreshTime != other.LastRefreshTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TaskId != 0)
		{
			num ^= TaskId.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (LastRefreshTime != 0L)
		{
			num ^= LastRefreshTime.GetHashCode();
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
		if (TaskId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TaskId);
		}
		if (State != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(State);
		}
		if (LastRefreshTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(LastRefreshTime);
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
		if (TaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskId);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (LastRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityTask other)
	{
		if (other != null)
		{
			if (other.TaskId != 0)
			{
				TaskId = other.TaskId;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.LastRefreshTime != 0L)
			{
				LastRefreshTime = other.LastRefreshTime;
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
				TaskId = input.ReadInt32();
				break;
			case 16u:
				State = input.ReadInt32();
				break;
			case 24u:
				LastRefreshTime = input.ReadInt64();
				break;
			}
		}
	}
}
