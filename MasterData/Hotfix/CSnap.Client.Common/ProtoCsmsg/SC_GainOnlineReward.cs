using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainOnlineReward : IMessage<SC_GainOnlineReward>, IMessage, IEquatable<SC_GainOnlineReward>, IDeepCloneable<SC_GainOnlineReward>
{
	private static readonly MessageParser<SC_GainOnlineReward> _parser = new MessageParser<SC_GainOnlineReward>(() => new SC_GainOnlineReward());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int RewardIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardId_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 4;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainOnlineReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOnlineRewardReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<int> RewardId => rewardId_;

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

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
	public SC_GainOnlineReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainOnlineReward(SC_GainOnlineReward other)
		: this()
	{
		activityId_ = other.activityId_;
		rewardId_ = other.rewardId_.Clone();
		itemMap_ = other.itemMap_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainOnlineReward Clone()
	{
		return new SC_GainOnlineReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainOnlineReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainOnlineReward other)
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
		if (!rewardId_.Equals(other.rewardId_))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		num ^= rewardId_.GetHashCode();
		num ^= ItemMap.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ActivityId);
		}
		rewardId_.WriteTo(output, _repeated_rewardId_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ErrorCode);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += rewardId_.CalculateSize(_repeated_rewardId_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GainOnlineReward other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			rewardId_.Add(other.rewardId_);
			itemMap_.Add(other.itemMap_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ActivityId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				rewardId_.AddEntriesFrom(input, _repeated_rewardId_codec);
				break;
			case 26u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 32u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
