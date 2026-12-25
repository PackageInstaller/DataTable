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
	public ConfigDataConfigableConst(ConfigDataConfigableConst p1)
		: this()
	{
		ID_ = p1.ID_;
		Value_ = p1.Value_;
		StringValue_ = p1.StringValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataConfigableConst Clone()
	{
		return new ConfigDataConfigableConst(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataConfigableConst);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataConfigableConst p1)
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
		if (Value != p1.Value)
		{
			return false;
		}
		if (StringValue != p1.StringValue)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Value != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Value);
		}
		if (StringValue.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StringValue);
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
	public void MergeFrom(ConfigDataConfigableConst p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Value != 0)
			{
				Value = p1.Value;
			}
			if (p1.StringValue.Length != 0)
			{
				StringValue = p1.StringValue;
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
				Value = p1.ReadInt32();
				break;
			case 34u:
				StringValue = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
