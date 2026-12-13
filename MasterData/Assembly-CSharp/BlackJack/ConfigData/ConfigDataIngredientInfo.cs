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
	public ConfigDataIngredientInfo(ConfigDataIngredientInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SpinePath_ = _1.SpinePath_;
		SpeedCoefficient_ = _1.SpeedCoefficient_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataIngredientInfo Clone()
	{
		return new ConfigDataIngredientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataIngredientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataIngredientInfo _1)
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
		if (SpinePath != _1.SpinePath)
		{
			return false;
		}
		if (SpeedCoefficient != _1.SpeedCoefficient)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SpinePath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SpinePath);
		}
		if (SpeedCoefficient != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SpeedCoefficient);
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
	public void MergeFrom(ConfigDataIngredientInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SpinePath.Length != 0)
			{
				SpinePath = _1.SpinePath;
			}
			if (_1.SpeedCoefficient != 0)
			{
				SpeedCoefficient = _1.SpeedCoefficient;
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
			case 26u:
				SpinePath = string.Intern(_1.ReadString());
				break;
			case 32u:
				SpeedCoefficient = _1.ReadInt32();
				break;
			}
		}
	}
}
