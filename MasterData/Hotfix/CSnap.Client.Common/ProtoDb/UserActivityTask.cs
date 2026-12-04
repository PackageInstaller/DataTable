using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class UserActivityTask : IMessage<UserActivityTask>, IMessage, IEquatable<UserActivityTask>, IDeepCloneable<UserActivityTask>
{
	private static readonly MessageParser<UserActivityTask> _parser = new MessageParser<UserActivityTask>(() => new UserActivityTask());

	private UnknownFieldSet _unknownFields;

	public const int ActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ActivityTasks> _repeated_activityTasks_codec = FieldCodec.ForMessage(10u, ProtoObject.ActivityTasks.Parser);

	private readonly RepeatedField<ActivityTasks> activityTasks_ = new RepeatedField<ActivityTasks>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityTask> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ActivityTasks> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	public UserActivityTask()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityTask(UserActivityTask other)
		: this()
	{
		activityTasks_ = other.activityTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityTask Clone()
	{
		return new UserActivityTask(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityTask);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityTasks_.Equals(other.activityTasks_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= activityTasks_.GetHashCode();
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
		activityTasks_.WriteTo(output, _repeated_activityTasks_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityTask other)
	{
		if (other != null)
		{
			activityTasks_.Add(other.activityTasks_);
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
				activityTasks_.AddEntriesFrom(input, _repeated_activityTasks_codec);
			}
		}
	}
}
