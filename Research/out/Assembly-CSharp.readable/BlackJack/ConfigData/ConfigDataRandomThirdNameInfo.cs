using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomThirdNameInfo : IMessage<ConfigDataRandomThirdNameInfo>, IMessage, IEquatable<ConfigDataRandomThirdNameInfo>, IDeepCloneable<ConfigDataRandomThirdNameInfo>
{
	private static readonly MessageParser<ConfigDataRandomThirdNameInfo> _parser = new MessageParser<ConfigDataRandomThirdNameInfo>(() => new ConfigDataRandomThirdNameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RandomThirdNameInfoStrKeyFieldNumber = 3;

	private string RandomThirdNameInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomThirdNameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomThirdNameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string RandomThirdNameInfoStrKey
	{
		get
		{
			return RandomThirdNameInfoStrKey_;
		}
		set
		{
			RandomThirdNameInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FirstName => ConfigDataUtils._0024Shb(RandomThirdNameInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRandomThirdNameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomThirdNameInfo(ConfigDataRandomThirdNameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RandomThirdNameInfoStrKey_ = p1.RandomThirdNameInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomThirdNameInfo Clone()
	{
		return new ConfigDataRandomThirdNameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomThirdNameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomThirdNameInfo p1)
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
		if (RandomThirdNameInfoStrKey != p1.RandomThirdNameInfoStrKey)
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
		if (RandomThirdNameInfoStrKey.Length != 0)
		{
			num ^= RandomThirdNameInfoStrKey.GetHashCode();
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
		if (RandomThirdNameInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(RandomThirdNameInfoStrKey);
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
		if (RandomThirdNameInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RandomThirdNameInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomThirdNameInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RandomThirdNameInfoStrKey.Length != 0)
			{
				RandomThirdNameInfoStrKey = p1.RandomThirdNameInfoStrKey;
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
				RandomThirdNameInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
