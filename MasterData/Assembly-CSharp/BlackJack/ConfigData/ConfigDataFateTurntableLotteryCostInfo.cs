using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFateTurntableLotteryCostInfo : IMessage<ConfigDataFateTurntableLotteryCostInfo>, IMessage, IEquatable<ConfigDataFateTurntableLotteryCostInfo>, IDeepCloneable<ConfigDataFateTurntableLotteryCostInfo>
{
	private static readonly MessageParser<ConfigDataFateTurntableLotteryCostInfo> _parser = new MessageParser<ConfigDataFateTurntableLotteryCostInfo>(() => new ConfigDataFateTurntableLotteryCostInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LotteryFieldNumber = 3;

	private string Lottery_ = "";

	public const int CurrencyTypeFieldNumber = 4;

	private CurrencyType CurrencyType_;

	public const int CostFieldNumber = 5;

	private int Cost_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFateTurntableLotteryCostInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFateTurntableLotteryCostInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Lottery
	{
		get
		{
			return Lottery_;
		}
		set
		{
			Lottery_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CurrencyType CurrencyType
	{
		get
		{
			return CurrencyType_;
		}
		set
		{
			CurrencyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Cost
	{
		get
		{
			return Cost_;
		}
		set
		{
			Cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntableLotteryCostInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntableLotteryCostInfo(ConfigDataFateTurntableLotteryCostInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Lottery_ = p1.Lottery_;
		CurrencyType_ = p1.CurrencyType_;
		Cost_ = p1.Cost_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntableLotteryCostInfo Clone()
	{
		return new ConfigDataFateTurntableLotteryCostInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFateTurntableLotteryCostInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFateTurntableLotteryCostInfo p1)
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
		if (Lottery != p1.Lottery)
		{
			return false;
		}
		if (CurrencyType != p1.CurrencyType)
		{
			return false;
		}
		if (Cost != p1.Cost)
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
		if (Lottery.Length != 0)
		{
			num ^= Lottery.GetHashCode();
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= CurrencyType.GetHashCode();
		}
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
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
		if (Lottery.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Lottery);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)CurrencyType);
		}
		if (Cost != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Cost);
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
		if (Lottery.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Lottery);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CurrencyType);
		}
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFateTurntableLotteryCostInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Lottery.Length != 0)
			{
				Lottery = p1.Lottery;
			}
			if (p1.CurrencyType != CurrencyType.CurrencyType_Unknow)
			{
				CurrencyType = p1.CurrencyType;
			}
			if (p1.Cost != 0)
			{
				Cost = p1.Cost;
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
				Lottery = string.Intern(p1.ReadString());
				break;
			case 32u:
				CurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 40u:
				Cost = p1.ReadInt32();
				break;
			}
		}
	}
}
