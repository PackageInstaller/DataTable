using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSecretsCycleInfo : IMessage<ConfigDataSecretsCycleInfo>, IMessage, IEquatable<ConfigDataSecretsCycleInfo>, IDeepCloneable<ConfigDataSecretsCycleInfo>
{
	private static readonly MessageParser<ConfigDataSecretsCycleInfo> _parser = new MessageParser<ConfigDataSecretsCycleInfo>(() => new ConfigDataSecretsCycleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private SecretsCopyType Type_;

	public const int IntervalFieldNumber = 4;

	private int Interval_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSecretsCycleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSecretsCycleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SecretsCopyType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Interval
	{
		get
		{
			return Interval_;
		}
		set
		{
			Interval_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsCycleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsCycleInfo(ConfigDataSecretsCycleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Interval_ = p1.Interval_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsCycleInfo Clone()
	{
		return new ConfigDataSecretsCycleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSecretsCycleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSecretsCycleInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (Interval != p1.Interval)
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
		if (Type != SecretsCopyType.SecretsCopyType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (Interval != 0)
		{
			num ^= Interval.GetHashCode();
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
		if (Type != SecretsCopyType.SecretsCopyType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (Interval != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Interval);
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
		if (Type != SecretsCopyType.SecretsCopyType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Interval != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Interval);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSecretsCycleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != SecretsCopyType.SecretsCopyType_None)
			{
				Type = p1.Type;
			}
			if (p1.Interval != 0)
			{
				Interval = p1.Interval;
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
			case 24u:
				Type_ = (SecretsCopyType)p1.ReadEnum();
				break;
			case 32u:
				Interval = p1.ReadInt32();
				break;
			}
		}
	}
}
