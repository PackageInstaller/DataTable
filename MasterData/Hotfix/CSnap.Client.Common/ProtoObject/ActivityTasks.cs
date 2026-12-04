using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityTasks : IMessage<ActivityTasks>, IMessage, IEquatable<ActivityTasks>, IDeepCloneable<ActivityTasks>
{
	private static readonly MessageParser<ActivityTasks> _parser = new MessageParser<ActivityTasks>(() => new ActivityTasks());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int ActivityTaskListFieldNumber = 2;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTaskList_codec = FieldCodec.ForMessage(18u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTaskList_ = new RepeatedField<ActivityTask>();

	[DebuggerNonUserCode]
	public static MessageParser<ActivityTasks> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<ActivityTask> ActivityTaskList => activityTaskList_;

	[DebuggerNonUserCode]
	public ActivityTasks()
	{
	}

	[DebuggerNonUserCode]
	public ActivityTasks(ActivityTasks other)
		: this()
	{
		activityId_ = other.activityId_;
		activityTaskList_ = other.activityTaskList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityTasks Clone()
	{
		return new ActivityTasks(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityTasks);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityTasks other)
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
		if (!activityTaskList_.Equals(other.activityTaskList_))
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
		num ^= activityTaskList_.GetHashCode();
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
		activityTaskList_.WriteTo(output, _repeated_activityTaskList_codec);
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
		num += activityTaskList_.CalculateSize(_repeated_activityTaskList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityTasks other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			activityTaskList_.Add(other.activityTaskList_);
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
			case 18u:
				activityTaskList_.AddEntriesFrom(input, _repeated_activityTaskList_codec);
				break;
			}
		}
	}
}
