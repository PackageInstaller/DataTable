using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyActivityTaskStatus : IMessage<SC_NotifyActivityTaskStatus>, IMessage, IEquatable<SC_NotifyActivityTaskStatus>, IDeepCloneable<SC_NotifyActivityTaskStatus>
{
	private static readonly MessageParser<SC_NotifyActivityTaskStatus> _parser = new MessageParser<SC_NotifyActivityTaskStatus>(() => new SC_NotifyActivityTaskStatus());

	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskFieldNumber = 1;

	private ActivityTasks activityTask_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyActivityTaskStatus> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ActivityTasks ActivityTask
	{
		get
		{
			return activityTask_;
		}
		set
		{
			activityTask_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTaskStatus()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTaskStatus(SC_NotifyActivityTaskStatus other)
		: this()
	{
		activityTask_ = ((other.activityTask_ != null) ? other.activityTask_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTaskStatus Clone()
	{
		return new SC_NotifyActivityTaskStatus(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyActivityTaskStatus);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyActivityTaskStatus other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityTask, other.ActivityTask))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (activityTask_ != null)
		{
			num ^= ActivityTask.GetHashCode();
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
		if (activityTask_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(ActivityTask);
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
		if (activityTask_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ActivityTask);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyActivityTaskStatus other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityTask_ != null)
		{
			if (activityTask_ == null)
			{
				ActivityTask = new ActivityTasks();
			}
			ActivityTask.MergeFrom(other.ActivityTask);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				continue;
			}
			if (activityTask_ == null)
			{
				ActivityTask = new ActivityTasks();
			}
			input.ReadMessage(ActivityTask);
		}
	}
}
