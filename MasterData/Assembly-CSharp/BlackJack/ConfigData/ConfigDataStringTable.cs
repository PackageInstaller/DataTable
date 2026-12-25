using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStringTable : IMessage<ConfigDataStringTable>, IMessage, IEquatable<ConfigDataStringTable>, IDeepCloneable<ConfigDataStringTable>
{
	private static readonly MessageParser<ConfigDataStringTable> _parser = new MessageParser<ConfigDataStringTable>(() => new ConfigDataStringTable());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StringTableIdFieldNumber = 3;

	private StringTableId StringTableId_;

	public const int ValueStrKeyFieldNumber = 4;

	private string ValueStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStringTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStringTableReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StringTableId StringTableId
	{
		get
		{
			return StringTableId_;
		}
		set
		{
			StringTableId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ValueStrKey
	{
		get
		{
			return ValueStrKey_;
		}
		set
		{
			ValueStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataStringTable()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStringTable(ConfigDataStringTable p1)
		: this()
	{
		ID_ = p1.ID_;
		StringTableId_ = p1.StringTableId_;
		ValueStrKey_ = p1.ValueStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStringTable Clone()
	{
		return new ConfigDataStringTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStringTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStringTable p1)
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
		if (StringTableId != p1.StringTableId)
		{
			return false;
		}
		if (ValueStrKey != p1.ValueStrKey)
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
		if (StringTableId != StringTableId.StringTableId_Unknow)
		{
			num ^= StringTableId.GetHashCode();
		}
		if (ValueStrKey.Length != 0)
		{
			num ^= ValueStrKey.GetHashCode();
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
		if (StringTableId != StringTableId.StringTableId_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)StringTableId);
		}
		if (ValueStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ValueStrKey);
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
		if (StringTableId != StringTableId.StringTableId_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StringTableId);
		}
		if (ValueStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ValueStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStringTable p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StringTableId != StringTableId.StringTableId_Unknow)
			{
				StringTableId = p1.StringTableId;
			}
			if (p1.ValueStrKey.Length != 0)
			{
				ValueStrKey = p1.ValueStrKey;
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
				StringTableId_ = (StringTableId)p1.ReadEnum();
				break;
			case 34u:
				ValueStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
