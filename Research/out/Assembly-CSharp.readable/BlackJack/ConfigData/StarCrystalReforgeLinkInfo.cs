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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(205);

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
	public StarCrystalReforgeLinkInfo(StarCrystalReforgeLinkInfo p1)
		: this()
	{
		SlotType_ = p1.SlotType_;
		PoolId_ = p1.PoolId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StarCrystalReforgeLinkInfo Clone()
	{
		return new StarCrystalReforgeLinkInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StarCrystalReforgeLinkInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(StarCrystalReforgeLinkInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotType != p1.SlotType)
		{
			return false;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)SlotType);
		}
		if (PoolId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PoolId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(StarCrystalReforgeLinkInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
			{
				SlotType = p1.SlotType;
			}
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				SlotType_ = (StarCrystalSlotType)p1.ReadEnum();
				break;
			case 16u:
				PoolId = p1.ReadInt32();
				break;
			}
		}
	}
}
