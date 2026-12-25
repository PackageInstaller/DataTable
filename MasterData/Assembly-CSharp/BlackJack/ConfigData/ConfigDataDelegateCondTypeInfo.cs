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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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

	public string Desc2 => ConfigDataUtils._0024Shb(Desc2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataDelegateCondTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateCondTypeInfo(ConfigDataDelegateCondTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DescStrKey_ = p1.DescStrKey_;
		Desc2StrKey_ = p1.Desc2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateCondTypeInfo Clone()
	{
		return new ConfigDataDelegateCondTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDelegateCondTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDelegateCondTypeInfo p1)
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
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (Desc2StrKey != p1.Desc2StrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(DescStrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Desc2StrKey);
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
	public void MergeFrom(ConfigDataDelegateCondTypeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.Desc2StrKey.Length != 0)
			{
				Desc2StrKey = p1.Desc2StrKey;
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
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 34u:
				Desc2StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
