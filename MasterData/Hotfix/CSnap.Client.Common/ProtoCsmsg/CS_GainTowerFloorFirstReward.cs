using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GainTowerFloorFirstReward : IMessage<CS_GainTowerFloorFirstReward>, IMessage, IEquatable<CS_GainTowerFloorFirstReward>, IDeepCloneable<CS_GainTowerFloorFirstReward>
{
	private static readonly MessageParser<CS_GainTowerFloorFirstReward> _parser = new MessageParser<CS_GainTowerFloorFirstReward>(() => new CS_GainTowerFloorFirstReward());

	private UnknownFieldSet _unknownFields;

	public const int TowerFloorIdFieldNumber = 1;

	private int towerFloorId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GainTowerFloorFirstReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(5);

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
	public CS_GainTowerFloorFirstReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GainTowerFloorFirstReward(CS_GainTowerFloorFirstReward other)
		: this()
	{
		towerFloorId_ = other.towerFloorId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GainTowerFloorFirstReward Clone()
	{
		return new CS_GainTowerFloorFirstReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GainTowerFloorFirstReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GainTowerFloorFirstReward other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GainTowerFloorFirstReward other)
	{
		if (other != null)
		{
			if (other.TowerFloorId != 0)
			{
				TowerFloorId = other.TowerFloorId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				TowerFloorId = input.ReadInt32();
			}
		}
	}
}
