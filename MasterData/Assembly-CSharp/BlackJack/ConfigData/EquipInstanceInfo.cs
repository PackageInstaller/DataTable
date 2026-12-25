using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class EquipInstanceInfo : IMessage<EquipInstanceInfo>, IMessage, IEquatable<EquipInstanceInfo>, IDeepCloneable<EquipInstanceInfo>
{
	private static readonly MessageParser<EquipInstanceInfo> _parser = new MessageParser<EquipInstanceInfo>(() => new EquipInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private CharacterEquipType Type_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ItemIdFieldNumber = 3;

	private int ItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(86);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public CharacterEquipType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public EquipInstanceInfo(EquipInstanceInfo p1)
		: this()
	{
		Type_ = p1.Type_;
		Level_ = p1.Level_;
		ItemId_ = p1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipInstanceInfo Clone()
	{
		return new EquipInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipInstanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			num ^= Type.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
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
		if (Type != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Type);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ItemId);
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
		if (Type != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EquipInstanceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Type != CharacterEquipType.CharacterEquipType_Cuirass)
			{
				Type = p1.Type;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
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
				Type_ = (CharacterEquipType)p1.ReadEnum();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				ItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
