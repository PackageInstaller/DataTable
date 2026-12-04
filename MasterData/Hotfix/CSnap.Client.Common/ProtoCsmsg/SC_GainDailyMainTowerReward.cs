using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainDailyMainTowerReward : IMessage<SC_GainDailyMainTowerReward>, IMessage, IEquatable<SC_GainDailyMainTowerReward>, IDeepCloneable<SC_GainDailyMainTowerReward>
{
	private static readonly MessageParser<SC_GainDailyMainTowerReward> _parser = new MessageParser<SC_GainDailyMainTowerReward>(() => new SC_GainDailyMainTowerReward());

	private UnknownFieldSet _unknownFields;

	public const int ItemMapFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	public const int RewardTimeFieldNumber = 4;

	private long rewardTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainDailyMainTowerReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long RewardTime
	{
		get
		{
			return rewardTime_;
		}
		set
		{
			rewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_GainDailyMainTowerReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainDailyMainTowerReward(SC_GainDailyMainTowerReward other)
		: this()
	{
		itemMap_ = other.itemMap_.Clone();
		errorCode_ = other.errorCode_;
		rewardTime_ = other.rewardTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainDailyMainTowerReward Clone()
	{
		return new SC_GainDailyMainTowerReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainDailyMainTowerReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainDailyMainTowerReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (RewardTime != other.RewardTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ItemMap.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (RewardTime != 0L)
		{
			num ^= RewardTime.GetHashCode();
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
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
		}
		if (RewardTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(RewardTime);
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
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (RewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GainDailyMainTowerReward other)
	{
		if (other != null)
		{
			itemMap_.Add(other.itemMap_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.RewardTime != 0L)
			{
				RewardTime = other.RewardTime;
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
			case 18u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			case 32u:
				RewardTime = input.ReadInt64();
				break;
			}
		}
	}
}
