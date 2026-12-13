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

	public string FirstName => ConfigDataUtils._0024kGb(RandomFirstNameInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRandomFirstNameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomFirstNameInfo(ConfigDataRandomFirstNameInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RandomFirstNameInfoStrKey_ = _1.RandomFirstNameInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomFirstNameInfo Clone()
	{
		return new ConfigDataRandomFirstNameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRandomFirstNameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomFirstNameInfo _1)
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
		if (RandomFirstNameInfoStrKey != _1.RandomFirstNameInfoStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (RandomFirstNameInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(RandomFirstNameInfoStrKey);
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
	public void MergeFrom(ConfigDataRandomFirstNameInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.RandomFirstNameInfoStrKey.Length != 0)
			{
				RandomFirstNameInfoStrKey = _1.RandomFirstNameInfoStrKey;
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
				RandomFirstNameInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
