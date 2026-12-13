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
	public ConfigDataBattlePowerCoefficientInfo(ConfigDataBattlePowerCoefficientInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Property_ = _1.Property_;
		Plus_ = _1.Plus_;
		Multiply_ = _1.Multiply_;
		Divide_ = _1.Divide_;
		Type_ = _1.Type_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePowerCoefficientInfo Clone()
	{
		return new ConfigDataBattlePowerCoefficientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattlePowerCoefficientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattlePowerCoefficientInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Property != _1.Property)
		{
			return false;
		}
		if (Plus != _1.Plus)
		{
			return false;
		}
		if (Multiply != _1.Multiply)
		{
			return false;
		}
		if (Divide != _1.Divide)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Property != PropertiesId.PropertiesId_Level)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Property);
		}
		if (Plus != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Plus);
		}
		if (Multiply != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Multiply);
		}
		if (Divide != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Divide);
		}
		if (Type != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Type);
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
	public void MergeFrom(ConfigDataBattlePowerCoefficientInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Property != PropertiesId.PropertiesId_Level)
			{
				Property = _1.Property;
			}
			if (_1.Plus != 0)
			{
				Plus = _1.Plus;
			}
			if (_1.Multiply != 0)
			{
				Multiply = _1.Multiply;
			}
			if (_1.Divide != 0)
			{
				Divide = _1.Divide;
			}
			if (_1.Type != 0)
			{
				Type = _1.Type;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Property_ = (PropertiesId)_1.ReadEnum();
				break;
			case 32u:
				Plus = _1.ReadInt32();
				break;
			case 40u:
				Multiply = _1.ReadInt32();
				break;
			case 48u:
				Divide = _1.ReadInt32();
				break;
			case 56u:
				Type = _1.ReadInt32();
				break;
			}
		}
	}
}
