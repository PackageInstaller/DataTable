using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDelegateCondTypeInfo : IMessage<ConfigDataDelegateCondTypeInfo>, IMessage, IEquatable<ConfigDataDelegateCondTypeInfo>, IDeepCloneable<ConfigDataDelegateCondTypeInfo>
{
	private static readonly MessageParser<ConfigDataDelegateCondTypeInfo> _parser = new MessageParser<ConfigDataDelegateCondTypeInfo>(() => new ConfigDataDelegateCondTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescStrKeyFieldNumber = 3;

	private string DescStrKey_ = "";

	public const int Desc2StrKeyFieldNumber = 4;

	private string Desc2StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDelegateCondTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDelegateCondTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public string Desc2StrKey
	{
		get
		{
			return Desc2StrKey_;
		}
		set
		{
			Desc2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc2 => ConfigDataUtils._0024MGb(Desc2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataDelegateCondTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateCondTypeInfo(ConfigDataDelegateCondTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DescStrKey_ = _1.DescStrKey_;
		Desc2StrKey_ = _1.Desc2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateCondTypeInfo Clone()
	{
		return new ConfigDataDelegateCondTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDelegateCondTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDelegateCondTypeInfo _1)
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
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (Desc2StrKey != _1.Desc2StrKey)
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
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (Desc2StrKey.Length != 0)
		{
			num ^= Desc2StrKey.GetHashCode();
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
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(DescStrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Desc2StrKey);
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
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDelegateCondTypeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.Desc2StrKey.Length != 0)
			{
				Desc2StrKey = _1.Desc2StrKey;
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
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 34u:
				Desc2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
