using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class StarCrystalReforgeLinkInfo : IMessage<StarCrystalReforgeLinkInfo>, IMessage, IEquatable<StarCrystalReforgeLinkInfo>, IDeepCloneable<StarCrystalReforgeLinkInfo>
{
	private static readonly MessageParser<StarCrystalReforgeLinkInfo> _parser = new MessageParser<StarCrystalReforgeLinkInfo>(() => new StarCrystalReforgeLinkInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotTypeFieldNumber = 1;

	private StarCrystalSlotType SlotType_;

	public const int PoolIdFieldNumber = 2;

	private int PoolId_;

	[DebuggerNonUserCode]
	public static MessageParser<StarCrystalReforgeLinkInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(202);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public StarCrystalSlotType SlotType
	{
		get
		{
			return SlotType_;
		}
		set
		{
			SlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StarCrystalReforgeLinkInfo()
	{
	}

	[DebuggerNonUserCode]
	public StarCrystalReforgeLinkInfo(StarCrystalReforgeLinkInfo _1)
		: this()
	{
		SlotType_ = _1.SlotType_;
		PoolId_ = _1.PoolId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StarCrystalReforgeLinkInfo Clone()
	{
		return new StarCrystalReforgeLinkInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as StarCrystalReforgeLinkInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(StarCrystalReforgeLinkInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SlotType != _1.SlotType)
		{
			return false;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			num ^= SlotType.GetHashCode();
		}
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)SlotType);
		}
		if (PoolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PoolId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SlotType);
		}
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StarCrystalReforgeLinkInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
			{
				SlotType = _1.SlotType;
			}
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				SlotType_ = (StarCrystalSlotType)_1.ReadEnum();
				break;
			case 16u:
				PoolId = _1.ReadInt32();
				break;
			}
		}
	}
}
