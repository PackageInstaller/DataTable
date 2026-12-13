using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleString : IMessage<ConfigDataBattleString>, IMessage, IEquatable<ConfigDataBattleString>, IDeepCloneable<ConfigDataBattleString>
{
	private static readonly MessageParser<ConfigDataBattleString> _parser = new MessageParser<ConfigDataBattleString>(() => new ConfigDataBattleString());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StringStrKeyFieldNumber = 3;

	private string StringStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleString> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleStringReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string StringStrKey
	{
		get
		{
			return StringStrKey_;
		}
		set
		{
			StringStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string String => ConfigDataUtils._0024MGb(StringStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleString()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleString(ConfigDataBattleString _1)
		: this()
	{
		ID_ = _1.ID_;
		StringStrKey_ = _1.StringStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleString Clone()
	{
		return new ConfigDataBattleString(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleString);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleString _1)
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
		if (StringStrKey != _1.StringStrKey)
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
		if (StringStrKey.Length != 0)
		{
			num ^= StringStrKey.GetHashCode();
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
		if (StringStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StringStrKey);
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
		if (StringStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleString _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StringStrKey.Length != 0)
			{
				StringStrKey = _1.StringStrKey;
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
				StringStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
