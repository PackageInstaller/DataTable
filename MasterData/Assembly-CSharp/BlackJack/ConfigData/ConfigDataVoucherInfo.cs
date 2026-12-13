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
	public ConfigDataVoucherInfo(ConfigDataVoucherInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SDKID_ = _1.SDKID_;
		Amount_ = _1.Amount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataVoucherInfo Clone()
	{
		return new ConfigDataVoucherInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataVoucherInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataVoucherInfo _1)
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
		if (SDKID != _1.SDKID)
		{
			return false;
		}
		if (Amount != _1.Amount)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SDKID.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SDKID);
		}
		if (Amount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Amount);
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
	public void MergeFrom(ConfigDataVoucherInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SDKID.Length != 0)
			{
				SDKID = _1.SDKID;
			}
			if (_1.Amount != 0)
			{
				Amount = _1.Amount;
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
				SDKID = string.Intern(_1.ReadString());
				break;
			case 32u:
				Amount = _1.ReadInt32();
				break;
			}
		}
	}
}
