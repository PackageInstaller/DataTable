using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GetActivityTaskRewardByTaskIdList : IMessage<SC_GetActivityTaskRewardByTaskIdList>, IMessage, IEquatable<SC_GetActivityTaskRewardByTaskIdList>, IDeepCloneable<SC_GetActivityTaskRewardByTaskIdList>
{
	private static readonly MessageParser<SC_GetActivityTaskRewardByTaskIdList> _parser = new MessageParser<SC_GetActivityTaskRewardByTaskIdList>(() => new SC_GetActivityTaskRewardByTaskIdList());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int ActivityIdFieldNumber = 2;

	private int activityId_;

	public const int TaskIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_taskIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> taskIdList_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetActivityTaskRewardByTaskIdList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(3);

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
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public SC_GetActivityTaskRewardByTaskIdList()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetActivityTaskRewardByTaskIdList(SC_GetActivityTaskRewardByTaskIdList other)
		: this()
	{
		errorCode_ = other.errorCode_;
		activityId_ = other.activityId_;
		taskIdList_ = other.taskIdList_.Clone();
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetActivityTaskRewardByTaskIdList Clone()
	{
		return new SC_GetActivityTaskRewardByTaskIdList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetActivityTaskRewardByTaskIdList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetActivityTaskRewardByTaskIdList other)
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
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!taskIdList_.Equals(other.taskIdList_))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= taskIdList_.GetHashCode();
		num ^= ItemMap.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ActivityId);
		}
		taskIdList_.WriteTo(output, _repeated_taskIdList_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += taskIdList_.CalculateSize(_repeated_taskIdList_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetActivityTaskRewardByTaskIdList other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			taskIdList_.Add(other.taskIdList_);
			itemMap_.Add(other.itemMap_);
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
			case 16u:
				ActivityId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				taskIdList_.AddEntriesFrom(input, _repeated_taskIdList_codec);
				break;
			case 34u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			}
		}
	}
}
