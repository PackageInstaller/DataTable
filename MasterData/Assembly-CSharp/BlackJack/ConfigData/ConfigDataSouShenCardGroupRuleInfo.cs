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
	public ConfigDataSouShenCardGroupRuleInfo(ConfigDataSouShenCardGroupRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardType_ = _1.CardType_;
		TypeMaxCountInGroup_ = _1.TypeMaxCountInGroup_;
		SingleMaxCountInGroup_ = _1.SingleMaxCountInGroup_;
		OwnMaxLimit_ = _1.OwnMaxLimit_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardGroupRuleInfo Clone()
	{
		return new ConfigDataSouShenCardGroupRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenCardGroupRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardGroupRuleInfo _1)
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
		if (CardType != _1.CardType)
		{
			return false;
		}
		if (TypeMaxCountInGroup != _1.TypeMaxCountInGroup)
		{
			return false;
		}
		if (SingleMaxCountInGroup != _1.SingleMaxCountInGroup)
		{
			return false;
		}
		if (OwnMaxLimit != _1.OwnMaxLimit)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CardType);
		}
		if (TypeMaxCountInGroup != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TypeMaxCountInGroup);
		}
		if (SingleMaxCountInGroup != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SingleMaxCountInGroup);
		}
		if (OwnMaxLimit != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(OwnMaxLimit);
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
	public void MergeFrom(ConfigDataSouShenCardGroupRuleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CardType != SouShenCardType.SouShenCardType_None)
			{
				CardType = _1.CardType;
			}
			if (_1.TypeMaxCountInGroup != 0)
			{
				TypeMaxCountInGroup = _1.TypeMaxCountInGroup;
			}
			if (_1.SingleMaxCountInGroup != 0)
			{
				SingleMaxCountInGroup = _1.SingleMaxCountInGroup;
			}
			if (_1.OwnMaxLimit != 0)
			{
				OwnMaxLimit = _1.OwnMaxLimit;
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
			case 24u:
				CardType_ = (SouShenCardType)_1.ReadEnum();
				break;
			case 32u:
				TypeMaxCountInGroup = _1.ReadInt32();
				break;
			case 40u:
				SingleMaxCountInGroup = _1.ReadInt32();
				break;
			case 48u:
				OwnMaxLimit = _1.ReadInt32();
				break;
			}
		}
	}
}
