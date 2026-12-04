using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetActivityTaskRewardByGroupIdList : IMessage<CS_GetActivityTaskRewardByGroupIdList>, IMessage, IEquatable<CS_GetActivityTaskRewardByGroupIdList>, IDeepCloneable<CS_GetActivityTaskRewardByGroupIdList>
{
	private static readonly MessageParser<CS_GetActivityTaskRewardByGroupIdList> _parser = new MessageParser<CS_GetActivityTaskRewardByGroupIdList>(() => new CS_GetActivityTaskRewardByGroupIdList());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int GroupIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_groupIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> groupIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetActivityTaskRewardByGroupIdList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<int> GroupIdList => groupIdList_;

	[DebuggerNonUserCode]
	public CS_GetActivityTaskRewardByGroupIdList()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetActivityTaskRewardByGroupIdList(CS_GetActivityTaskRewardByGroupIdList other)
		: this()
	{
		activityId_ = other.activityId_;
		groupIdList_ = other.groupIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetActivityTaskRewardByGroupIdList Clone()
	{
		return new CS_GetActivityTaskRewardByGroupIdList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetActivityTaskRewardByGroupIdList);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetActivityTaskRewardByGroupIdList other)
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
		if (!groupIdList_.Equals(other.groupIdList_))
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
		num ^= groupIdList_.GetHashCode();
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
		groupIdList_.WriteTo(output, _repeated_groupIdList_codec);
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
		num += groupIdList_.CalculateSize(_repeated_groupIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetActivityTaskRewardByGroupIdList other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			groupIdList_.Add(other.groupIdList_);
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
				groupIdList_.AddEntriesFrom(input, _repeated_groupIdList_codec);
				break;
			}
		}
	}
}
