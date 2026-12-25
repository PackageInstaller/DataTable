using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattlePowerCoefficientInfo : IMessage<ConfigDataBattlePowerCoefficientInfo>, IMessage, IEquatable<ConfigDataBattlePowerCoefficientInfo>, IDeepCloneable<ConfigDataBattlePowerCoefficientInfo>
{
	private static readonly MessageParser<ConfigDataBattlePowerCoefficientInfo> _parser = new MessageParser<ConfigDataBattlePowerCoefficientInfo>(() => new ConfigDataBattlePowerCoefficientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PropertyFieldNumber = 3;

	private PropertiesId Property_;

	public const int PlusFieldNumber = 4;

	private int Plus_;

	public const int MultiplyFieldNumber = 5;

	private int Multiply_;

	public const int DivideFieldNumber = 6;

	private int Divide_;

	public const int TypeFieldNumber = 7;

	private int Type_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattlePowerCoefficientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattlePowerCoefficientInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertiesId Property
	{
		get
		{
			return Property_;
		}
		set
		{
			Property_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Plus
	{
		get
		{
			return Plus_;
		}
		set
		{
			Plus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Multiply
	{
		get
		{
			return Multiply_;
		}
		set
		{
			Multiply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Divide
	{
		get
		{
			return Divide_;
		}
		set
		{
			Divide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Type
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
	public ConfigDataBattlePowerCoefficientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePowerCoefficientInfo(ConfigDataBattlePowerCoefficientInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Property_ = p1.Property_;
		Plus_ = p1.Plus_;
		Multiply_ = p1.Multiply_;
		Divide_ = p1.Divide_;
		Type_ = p1.Type_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePowerCoefficientInfo Clone()
	{
		return new ConfigDataBattlePowerCoefficientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattlePowerCoefficientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattlePowerCoefficientInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Property != p1.Property)
		{
			return false;
		}
		if (Plus != p1.Plus)
		{
			return false;
		}
		if (Multiply != p1.Multiply)
		{
			return false;
		}
		if (Divide != p1.Divide)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Property != PropertiesId.PropertiesId_Level)
		{
			num ^= Property.GetHashCode();
		}
		if (Plus != 0)
		{
			num ^= Plus.GetHashCode();
		}
		if (Multiply != 0)
		{
			num ^= Multiply.GetHashCode();
		}
		if (Divide != 0)
		{
			num ^= Divide.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Property != PropertiesId.PropertiesId_Level)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Property);
		}
		if (Plus != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Plus);
		}
		if (Multiply != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Multiply);
		}
		if (Divide != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Divide);
		}
		if (Type != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Type);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Property != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Property);
		}
		if (Plus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Plus);
		}
		if (Multiply != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Multiply);
		}
		if (Divide != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Divide);
		}
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattlePowerCoefficientInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Property != PropertiesId.PropertiesId_Level)
			{
				Property = p1.Property;
			}
			if (p1.Plus != 0)
			{
				Plus = p1.Plus;
			}
			if (p1.Multiply != 0)
			{
				Multiply = p1.Multiply;
			}
			if (p1.Divide != 0)
			{
				Divide = p1.Divide;
			}
			if (p1.Type != 0)
			{
				Type = p1.Type;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Property_ = (PropertiesId)p1.ReadEnum();
				break;
			case 32u:
				Plus = p1.ReadInt32();
				break;
			case 40u:
				Multiply = p1.ReadInt32();
				break;
			case 48u:
				Divide = p1.ReadInt32();
				break;
			case 56u:
				Type = p1.ReadInt32();
				break;
			}
		}
	}
}
