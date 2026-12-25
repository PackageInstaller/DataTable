using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataIngredientInfo : IMessage<ConfigDataIngredientInfo>, IMessage, IEquatable<ConfigDataIngredientInfo>, IDeepCloneable<ConfigDataIngredientInfo>
{
	private static readonly MessageParser<ConfigDataIngredientInfo> _parser = new MessageParser<ConfigDataIngredientInfo>(() => new ConfigDataIngredientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SpinePathFieldNumber = 3;

	private string SpinePath_ = "";

	public const int SpeedCoefficientFieldNumber = 4;

	private int SpeedCoefficient_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataIngredientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataIngredientInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SpinePath
	{
		get
		{
			return SpinePath_;
		}
		set
		{
			SpinePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SpeedCoefficient
	{
		get
		{
			return SpeedCoefficient_;
		}
		set
		{
			SpeedCoefficient_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataIngredientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataIngredientInfo(ConfigDataIngredientInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SpinePath_ = p1.SpinePath_;
		SpeedCoefficient_ = p1.SpeedCoefficient_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataIngredientInfo Clone()
	{
		return new ConfigDataIngredientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataIngredientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataIngredientInfo p1)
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
		if (SpinePath != p1.SpinePath)
		{
			return false;
		}
		if (SpeedCoefficient != p1.SpeedCoefficient)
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
		if (SpinePath.Length != 0)
		{
			num ^= SpinePath.GetHashCode();
		}
		if (SpeedCoefficient != 0)
		{
			num ^= SpeedCoefficient.GetHashCode();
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
		if (SpinePath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SpinePath);
		}
		if (SpeedCoefficient != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpeedCoefficient);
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
		if (SpinePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpinePath);
		}
		if (SpeedCoefficient != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpeedCoefficient);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataIngredientInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SpinePath.Length != 0)
			{
				SpinePath = p1.SpinePath;
			}
			if (p1.SpeedCoefficient != 0)
			{
				SpeedCoefficient = p1.SpeedCoefficient;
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
			case 26u:
				SpinePath = string.Intern(p1.ReadString());
				break;
			case 32u:
				SpeedCoefficient = p1.ReadInt32();
				break;
			}
		}
	}
}
