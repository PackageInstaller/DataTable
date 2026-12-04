using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetActivityTaskRewardByTaskIdList : IMessage<CS_GetActivityTaskRewardByTaskIdList>, IMessage, IEquatable<CS_GetActivityTaskRewardByTaskIdList>, IDeepCloneable<CS_GetActivityTaskRewardByTaskIdList>
{
	private static readonly MessageParser<CS_GetActivityTaskRewardByTaskIdList> _parser = new MessageParser<CS_GetActivityTaskRewardByTaskIdList>(() => new CS_GetActivityTaskRewardByTaskIdList());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int TaskIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_taskIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> taskIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetActivityTaskRewardByTaskIdList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<int> TaskIdList => taskIdList_;

	[DebuggerNonUserCode]
	public CS_GetActivityTaskRewardByTaskIdList()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetActivityTaskRewardByTaskIdList(CS_GetActivityTaskRewardByTaskIdList other)
		: this()
	{
		activityId_ = other.activityId_;
		taskIdList_ = other.taskIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetActivityTaskRewardByTaskIdList Clone()
	{
		return new CS_GetActivityTaskRewardByTaskIdList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetActivityTaskRewardByTaskIdList);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetActivityTaskRewardByTaskIdList other)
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
		if (!taskIdList_.Equals(other.taskIdList_))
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
		num ^= taskIdList_.GetHashCode();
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
		taskIdList_.WriteTo(output, _repeated_taskIdList_codec);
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
		num += taskIdList_.CalculateSize(_repeated_taskIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetActivityTaskRewardByTaskIdList other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			taskIdList_.Add(other.taskIdList_);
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
			case 18u:
				taskIdList_.AddEntriesFrom(input, _repeated_taskIdList_codec);
				break;
			}
		}
	}
}
