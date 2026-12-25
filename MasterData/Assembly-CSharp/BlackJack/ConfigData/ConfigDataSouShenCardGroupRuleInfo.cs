using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardGroupRuleInfo : IMessage<ConfigDataSouShenCardGroupRuleInfo>, IMessage, IEquatable<ConfigDataSouShenCardGroupRuleInfo>, IDeepCloneable<ConfigDataSouShenCardGroupRuleInfo>
{
	private static readonly MessageParser<ConfigDataSouShenCardGroupRuleInfo> _parser = new MessageParser<ConfigDataSouShenCardGroupRuleInfo>(() => new ConfigDataSouShenCardGroupRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardTypeFieldNumber = 3;

	private SouShenCardType CardType_;

	public const int TypeMaxCountInGroupFieldNumber = 4;

	private int TypeMaxCountInGroup_;

	public const int SingleMaxCountInGroupFieldNumber = 5;

	private int SingleMaxCountInGroup_;

	public const int OwnMaxLimitFieldNumber = 6;

	private int OwnMaxLimit_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardGroupRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardGroupRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenCardType CardType
	{
		get
		{
			return CardType_;
		}
		set
		{
			CardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TypeMaxCountInGroup
	{
		get
		{
			return TypeMaxCountInGroup_;
		}
		set
		{
			TypeMaxCountInGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingleMaxCountInGroup
	{
		get
		{
			return SingleMaxCountInGroup_;
		}
		set
		{
			SingleMaxCountInGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OwnMaxLimit
	{
		get
		{
			return OwnMaxLimit_;
		}
		set
		{
			OwnMaxLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGroupRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGroupRuleInfo(ConfigDataSouShenCardGroupRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardType_ = p1.CardType_;
		TypeMaxCountInGroup_ = p1.TypeMaxCountInGroup_;
		SingleMaxCountInGroup_ = p1.SingleMaxCountInGroup_;
		OwnMaxLimit_ = p1.OwnMaxLimit_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGroupRuleInfo Clone()
	{
		return new ConfigDataSouShenCardGroupRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCardGroupRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardGroupRuleInfo p1)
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
		if (CardType != p1.CardType)
		{
			return false;
		}
		if (TypeMaxCountInGroup != p1.TypeMaxCountInGroup)
		{
			return false;
		}
		if (SingleMaxCountInGroup != p1.SingleMaxCountInGroup)
		{
			return false;
		}
		if (OwnMaxLimit != p1.OwnMaxLimit)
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			num ^= CardType.GetHashCode();
		}
		if (TypeMaxCountInGroup != 0)
		{
			num ^= TypeMaxCountInGroup.GetHashCode();
		}
		if (SingleMaxCountInGroup != 0)
		{
			num ^= SingleMaxCountInGroup.GetHashCode();
		}
		if (OwnMaxLimit != 0)
		{
			num ^= OwnMaxLimit.GetHashCode();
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CardType);
		}
		if (TypeMaxCountInGroup != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TypeMaxCountInGroup);
		}
		if (SingleMaxCountInGroup != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SingleMaxCountInGroup);
		}
		if (OwnMaxLimit != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(OwnMaxLimit);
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CardType);
		}
		if (TypeMaxCountInGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeMaxCountInGroup);
		}
		if (SingleMaxCountInGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleMaxCountInGroup);
		}
		if (OwnMaxLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnMaxLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCardGroupRuleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CardType != SouShenCardType.SouShenCardType_None)
			{
				CardType = p1.CardType;
			}
			if (p1.TypeMaxCountInGroup != 0)
			{
				TypeMaxCountInGroup = p1.TypeMaxCountInGroup;
			}
			if (p1.SingleMaxCountInGroup != 0)
			{
				SingleMaxCountInGroup = p1.SingleMaxCountInGroup;
			}
			if (p1.OwnMaxLimit != 0)
			{
				OwnMaxLimit = p1.OwnMaxLimit;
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
				CardType_ = (SouShenCardType)p1.ReadEnum();
				break;
			case 32u:
				TypeMaxCountInGroup = p1.ReadInt32();
				break;
			case 40u:
				SingleMaxCountInGroup = p1.ReadInt32();
				break;
			case 48u:
				OwnMaxLimit = p1.ReadInt32();
				break;
			}
		}
	}
}
