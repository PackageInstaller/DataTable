using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainTowerFloorFirstReward : IMessage<SC_GainTowerFloorFirstReward>, IMessage, IEquatable<SC_GainTowerFloorFirstReward>, IDeepCloneable<SC_GainTowerFloorFirstReward>
{
	private static readonly MessageParser<SC_GainTowerFloorFirstReward> _parser = new MessageParser<SC_GainTowerFloorFirstReward>(() => new SC_GainTowerFloorFirstReward());

	private UnknownFieldSet _unknownFields;

	public const int TowerFloorIdFieldNumber = 1;

	private int towerFloorId_;

	public const int ItemMapFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainTowerFloorFirstReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TowerFloorId
	{
		get
		{
			return towerFloorId_;
		}
		set
		{
			towerFloorId_ = value;
		}
	}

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
	public SC_GainTowerFloorFirstReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainTowerFloorFirstReward(SC_GainTowerFloorFirstReward other)
		: this()
	{
		towerFloorId_ = other.towerFloorId_;
		itemMap_ = other.itemMap_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainTowerFloorFirstReward Clone()
	{
		return new SC_GainTowerFloorFirstReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainTowerFloorFirstReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainTowerFloorFirstReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TowerFloorId != other.TowerFloorId)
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
		if (TowerFloorId != 0)
		{
			num ^= TowerFloorId.GetHashCode();
		}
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
		if (TowerFloorId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TowerFloorId);
		}
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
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
		if (TowerFloorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerFloorId);
		}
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
	public void MergeFrom(SC_GainTowerFloorFirstReward other)
	{
		if (other != null)
		{
			if (other.TowerFloorId != 0)
			{
				TowerFloorId = other.TowerFloorId;
			}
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
				TowerFloorId = input.ReadInt32();
				break;
			case 18u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
