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

	public string FirstName => ConfigDataUtils._0024MGb(RandomThirdNameInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRandomThirdNameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomThirdNameInfo(ConfigDataRandomThirdNameInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RandomThirdNameInfoStrKey_ = _1.RandomThirdNameInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomThirdNameInfo Clone()
	{
		return new ConfigDataRandomThirdNameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRandomThirdNameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomThirdNameInfo _1)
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
		if (RandomThirdNameInfoStrKey != _1.RandomThirdNameInfoStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (RandomThirdNameInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(RandomThirdNameInfoStrKey);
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
	public void MergeFrom(ConfigDataRandomThirdNameInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.RandomThirdNameInfoStrKey.Length != 0)
			{
				RandomThirdNameInfoStrKey = _1.RandomThirdNameInfoStrKey;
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
				RandomThirdNameInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
