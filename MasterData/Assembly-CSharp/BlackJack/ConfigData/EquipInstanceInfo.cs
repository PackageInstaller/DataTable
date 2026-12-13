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
	public EquipInstanceInfo(EquipInstanceInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		Level_ = _1.Level_;
		ItemId_ = _1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipInstanceInfo Clone()
	{
		return new EquipInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EquipInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipInstanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Type != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Type);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ItemId);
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
	public void MergeFrom(EquipInstanceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != CharacterEquipType.CharacterEquipType_Cuirass)
			{
				Type = _1.Type;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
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
				Type_ = (CharacterEquipType)_1.ReadEnum();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				ItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
