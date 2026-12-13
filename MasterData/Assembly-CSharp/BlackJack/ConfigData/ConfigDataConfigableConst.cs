using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataConfigableConst : IMessage<ConfigDataConfigableConst>, IMessage, IEquatable<ConfigDataConfigableConst>, IDeepCloneable<ConfigDataConfigableConst>
{
	private static readonly MessageParser<ConfigDataConfigableConst> _parser = new MessageParser<ConfigDataConfigableConst>(() => new ConfigDataConfigableConst());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ValueFieldNumber = 3;

	private int Value_;

	public const int StringValueFieldNumber = 4;

	private string StringValue_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataConfigableConst> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataConfigableConstReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Value
	{
		get
		{
			return Value_;
		}
		set
		{
			Value_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StringValue
	{
		get
		{
			return StringValue_;
		}
		set
		{
			StringValue_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataConfigableConst()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataConfigableConst(ConfigDataConfigableConst _1)
		: this()
	{
		ID_ = _1.ID_;
		Value_ = _1.Value_;
		StringValue_ = _1.StringValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataConfigableConst Clone()
	{
		return new ConfigDataConfigableConst(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataConfigableConst);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataConfigableConst _1)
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
		if (Value != _1.Value)
		{
			return false;
		}
		if (StringValue != _1.StringValue)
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
		if (Value != 0)
		{
			num ^= Value.GetHashCode();
		}
		if (StringValue.Length != 0)
		{
			num ^= StringValue.GetHashCode();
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
		if (Value != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Value);
		}
		if (StringValue.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StringValue);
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
		if (Value != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value);
		}
		if (StringValue.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataConfigableConst _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Value != 0)
			{
				Value = _1.Value;
			}
			if (_1.StringValue.Length != 0)
			{
				StringValue = _1.StringValue;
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
				Value = _1.ReadInt32();
				break;
			case 34u:
				StringValue = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
