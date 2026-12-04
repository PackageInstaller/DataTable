using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyActivityTask : IMessage<SC_NotifyActivityTask>, IMessage, IEquatable<SC_NotifyActivityTask>, IDeepCloneable<SC_NotifyActivityTask>
{
	private static readonly MessageParser<SC_NotifyActivityTask> _parser = new MessageParser<SC_NotifyActivityTask>(() => new SC_NotifyActivityTask());

	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskListFieldNumber = 1;

	private static readonly FieldCodec<ActivityTasks> _repeated_activityTaskList_codec = FieldCodec.ForMessage(10u, ActivityTasks.Parser);

	private readonly RepeatedField<ActivityTasks> activityTaskList_ = new RepeatedField<ActivityTasks>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyActivityTask> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ActivityTasks> ActivityTaskList => activityTaskList_;

	[DebuggerNonUserCode]
	public SC_NotifyActivityTask()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTask(SC_NotifyActivityTask other)
		: this()
	{
		activityTaskList_ = other.activityTaskList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTask Clone()
	{
		return new SC_NotifyActivityTask(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyActivityTask);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyActivityTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		num += activityTaskList_.CalculateSize(_repeated_activityTaskList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyActivityTask other)
	{
		if (other != null)
		{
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				activityTaskList_.AddEntriesFrom(input, _repeated_activityTaskList_codec);
			}
		}
	}
}
