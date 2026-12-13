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
	public ConfigDataStringTable(ConfigDataStringTable _1)
		: this()
	{
		ID_ = _1.ID_;
		StringTableId_ = _1.StringTableId_;
		ValueStrKey_ = _1.ValueStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStringTable Clone()
	{
		return new ConfigDataStringTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStringTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStringTable _1)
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
		if (StringTableId != _1.StringTableId)
		{
			return false;
		}
		if (ValueStrKey != _1.ValueStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StringTableId != StringTableId.StringTableId_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)StringTableId);
		}
		if (ValueStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ValueStrKey);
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
	public void MergeFrom(ConfigDataStringTable _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StringTableId != StringTableId.StringTableId_Unknow)
			{
				StringTableId = _1.StringTableId;
			}
			if (_1.ValueStrKey.Length != 0)
			{
				ValueStrKey = _1.ValueStrKey;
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
				StringTableId_ = (StringTableId)_1.ReadEnum();
				break;
			case 34u:
				ValueStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
