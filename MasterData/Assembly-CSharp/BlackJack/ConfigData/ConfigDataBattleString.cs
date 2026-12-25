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

	public string String => ConfigDataUtils._0024Shb(StringStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleString()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleString(ConfigDataBattleString p1)
		: this()
	{
		ID_ = p1.ID_;
		StringStrKey_ = p1.StringStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleString Clone()
	{
		return new ConfigDataBattleString(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleString);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleString p1)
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
		if (StringStrKey != p1.StringStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StringStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(StringStrKey);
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
	public void MergeFrom(ConfigDataBattleString p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StringStrKey.Length != 0)
			{
				StringStrKey = p1.StringStrKey;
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
				StringStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
