using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataVoucherInfo : IMessage<ConfigDataVoucherInfo>, IMessage, IEquatable<ConfigDataVoucherInfo>, IDeepCloneable<ConfigDataVoucherInfo>
{
	private static readonly MessageParser<ConfigDataVoucherInfo> _parser = new MessageParser<ConfigDataVoucherInfo>(() => new ConfigDataVoucherInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SDKIDFieldNumber = 3;

	private string SDKID_ = "";

	public const int AmountFieldNumber = 4;

	private int Amount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataVoucherInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataVoucherInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SDKID
	{
		get
		{
			return SDKID_;
		}
		set
		{
			SDKID_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Amount
	{
		get
		{
			return Amount_;
		}
		set
		{
			Amount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataVoucherInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataVoucherInfo(ConfigDataVoucherInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SDKID_ = p1.SDKID_;
		Amount_ = p1.Amount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataVoucherInfo Clone()
	{
		return new ConfigDataVoucherInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataVoucherInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataVoucherInfo p1)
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
		if (SDKID != p1.SDKID)
		{
			return false;
		}
		if (Amount != p1.Amount)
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
		if (SDKID.Length != 0)
		{
			num ^= SDKID.GetHashCode();
		}
		if (Amount != 0)
		{
			num ^= Amount.GetHashCode();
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
		if (SDKID.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SDKID);
		}
		if (Amount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Amount);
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
		if (SDKID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SDKID);
		}
		if (Amount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Amount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataVoucherInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SDKID.Length != 0)
			{
				SDKID = p1.SDKID;
			}
			if (p1.Amount != 0)
			{
				Amount = p1.Amount;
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
				SDKID = string.Intern(p1.ReadString());
				break;
			case 32u:
				Amount = p1.ReadInt32();
				break;
			}
		}
	}
}
