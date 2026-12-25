using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomFirstNameInfo : IMessage<ConfigDataRandomFirstNameInfo>, IMessage, IEquatable<ConfigDataRandomFirstNameInfo>, IDeepCloneable<ConfigDataRandomFirstNameInfo>
{
	private static readonly MessageParser<ConfigDataRandomFirstNameInfo> _parser = new MessageParser<ConfigDataRandomFirstNameInfo>(() => new ConfigDataRandomFirstNameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RandomFirstNameInfoStrKeyFieldNumber = 3;

	private string RandomFirstNameInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomFirstNameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomFirstNameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string RandomFirstNameInfoStrKey
	{
		get
		{
			return RandomFirstNameInfoStrKey_;
		}
		set
		{
			RandomFirstNameInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FirstName => ConfigDataUtils._0024Shb(RandomFirstNameInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRandomFirstNameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomFirstNameInfo(ConfigDataRandomFirstNameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RandomFirstNameInfoStrKey_ = p1.RandomFirstNameInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomFirstNameInfo Clone()
	{
		return new ConfigDataRandomFirstNameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomFirstNameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomFirstNameInfo p1)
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
		if (RandomFirstNameInfoStrKey != p1.RandomFirstNameInfoStrKey)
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
		if (RandomFirstNameInfoStrKey.Length != 0)
		{
			num ^= RandomFirstNameInfoStrKey.GetHashCode();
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
		if (RandomFirstNameInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(RandomFirstNameInfoStrKey);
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
		if (RandomFirstNameInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RandomFirstNameInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomFirstNameInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RandomFirstNameInfoStrKey.Length != 0)
			{
				RandomFirstNameInfoStrKey = p1.RandomFirstNameInfoStrKey;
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
				RandomFirstNameInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
