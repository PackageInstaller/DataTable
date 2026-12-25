using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomSecondNameInfo : IMessage<ConfigDataRandomSecondNameInfo>, IMessage, IEquatable<ConfigDataRandomSecondNameInfo>, IDeepCloneable<ConfigDataRandomSecondNameInfo>
{
	private static readonly MessageParser<ConfigDataRandomSecondNameInfo> _parser = new MessageParser<ConfigDataRandomSecondNameInfo>(() => new ConfigDataRandomSecondNameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RandomSecondNameInfoStrKeyFieldNumber = 3;

	private string RandomSecondNameInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomSecondNameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomSecondNameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string RandomSecondNameInfoStrKey
	{
		get
		{
			return RandomSecondNameInfoStrKey_;
		}
		set
		{
			RandomSecondNameInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FirstName => ConfigDataUtils._0024Shb(RandomSecondNameInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRandomSecondNameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomSecondNameInfo(ConfigDataRandomSecondNameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RandomSecondNameInfoStrKey_ = p1.RandomSecondNameInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomSecondNameInfo Clone()
	{
		return new ConfigDataRandomSecondNameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomSecondNameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomSecondNameInfo p1)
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
		if (RandomSecondNameInfoStrKey != p1.RandomSecondNameInfoStrKey)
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
		if (RandomSecondNameInfoStrKey.Length != 0)
		{
			num ^= RandomSecondNameInfoStrKey.GetHashCode();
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
		if (RandomSecondNameInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(RandomSecondNameInfoStrKey);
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
		if (RandomSecondNameInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RandomSecondNameInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomSecondNameInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RandomSecondNameInfoStrKey.Length != 0)
			{
				RandomSecondNameInfoStrKey = p1.RandomSecondNameInfoStrKey;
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
				RandomSecondNameInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
