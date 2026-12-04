using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_GetBattlePassTask : IMessage<SC_GetBattlePassTask>, IMessage, IEquatable<SC_GetBattlePassTask>, IDeepCloneable<SC_GetBattlePassTask>
{
	private static readonly MessageParser<SC_GetBattlePassTask> _parser = new MessageParser<SC_GetBattlePassTask>(() => new SC_GetBattlePassTask());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int TaskListFieldNumber = 2;

	private static readonly FieldCodec<Task> _repeated_taskList_codec = FieldCodec.ForMessage(18u, Task.Parser);

	private readonly RepeatedField<Task> taskList_ = new RepeatedField<Task>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetBattlePassTask> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Task> TaskList => taskList_;

	[DebuggerNonUserCode]
	public SC_GetBattlePassTask()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetBattlePassTask(SC_GetBattlePassTask other)
		: this()
	{
		errorCode_ = other.errorCode_;
		taskList_ = other.taskList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetBattlePassTask Clone()
	{
		return new SC_GetBattlePassTask(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetBattlePassTask);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetBattlePassTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!taskList_.Equals(other.taskList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= taskList_.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		taskList_.WriteTo(output, _repeated_taskList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		num += taskList_.CalculateSize(_repeated_taskList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetBattlePassTask other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			taskList_.Add(other.taskList_);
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
				ErrorCode = input.ReadInt32();
				break;
			case 18u:
				taskList_.AddEntriesFrom(input, _repeated_taskList_codec);
				break;
			}
		}
	}
}
