using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V.Task;

public sealed class TaskInfo : IMessage<TaskInfo>, IMessage, IEquatable<TaskInfo>, IDeepCloneable<TaskInfo>
{
	private static readonly MessageParser<TaskInfo> _parser = new MessageParser<TaskInfo>(() => new TaskInfo());

	private UnknownFieldSet _unknownFields;

	public const int TaskIdFieldNumber = 1;

	private long taskId_;

	public const int StatusFieldNumber = 2;

	private int status_;

	public const int CondListFieldNumber = 3;

	private static readonly FieldCodec<TaskCond> _repeated_condList_codec = FieldCodec.ForMessage(26u, TaskCond.Parser);

	private readonly RepeatedField<TaskCond> condList_ = new RepeatedField<TaskCond>();

	[DebuggerNonUserCode]
	public static MessageParser<TaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long TaskId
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
	public int Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TaskCond> CondList => condList_;

	[DebuggerNonUserCode]
	public TaskInfo()
	{
	}

	[DebuggerNonUserCode]
	public TaskInfo(TaskInfo other)
		: this()
	{
		taskId_ = other.taskId_;
		status_ = other.status_;
		condList_ = other.condList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaskInfo Clone()
	{
		return new TaskInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TaskInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaskInfo other)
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
		if (Status != other.Status)
		{
			return false;
		}
		if (!condList_.Equals(other.condList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TaskId != 0L)
		{
			num ^= TaskId.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		num ^= condList_.GetHashCode();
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
		if (TaskId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(TaskId);
		}
		if (Status != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Status);
		}
		condList_.WriteTo(output, _repeated_condList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TaskId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TaskId);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		num += condList_.CalculateSize(_repeated_condList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaskInfo other)
	{
		if (other != null)
		{
			if (other.TaskId != 0L)
			{
				TaskId = other.TaskId;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			condList_.Add(other.condList_);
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
				TaskId = input.ReadInt64();
				break;
			case 16u:
				Status = input.ReadInt32();
				break;
			case 26u:
				condList_.AddEntriesFrom(input, _repeated_condList_codec);
				break;
			}
		}
	}
}
