using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTreasureCardItemInfo : IMessage<ConfigDataClimbTowerTreasureCardItemInfo>, IMessage, IEquatable<ConfigDataClimbTowerTreasureCardItemInfo>, IDeepCloneable<ConfigDataClimbTowerTreasureCardItemInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	private static readonly MessageParser<ConfigDataClimbTowerTreasureCardItemInfo> _parser = new MessageParser<ConfigDataClimbTowerTreasureCardItemInfo>(() => new ConfigDataClimbTowerTreasureCardItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TreasureCardIdFieldNumber = 3;

	private int TreasureCardId_;

	public const int CurrencyTypeFieldNumber = 4;

	private CurrencyType CurrencyType_;

	public const int NormalPriceFieldNumber = 5;

	private int NormalPrice_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 7;

	private string DescriptionStrKey_ = "";

	public ConfigDataClimbTowerTreasureCardInfo TreasureCardConfig { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTreasureCardItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTreasureCardItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TreasureCardId
	{
		get
		{
			return TreasureCardId_;
		}
		set
		{
			TreasureCardId_ = value;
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
	public int NormalPrice
	{
		get
		{
			return NormalPrice_;
		}
		set
		{
			NormalPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardItemInfo(ConfigDataClimbTowerTreasureCardItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TreasureCardId_ = p1.TreasureCardId_;
		CurrencyType_ = p1.CurrencyType_;
		NormalPrice_ = p1.NormalPrice_;
		NameStrKey_ = p1.NameStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardItemInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerTreasureCardItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardItemInfo p1)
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
		if (TreasureCardId != p1.TreasureCardId)
		{
			return false;
		}
		if (CurrencyType != p1.CurrencyType)
		{
			return false;
		}
		if (NormalPrice != p1.NormalPrice)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (TreasureCardId != 0)
		{
			num ^= TreasureCardId.GetHashCode();
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= CurrencyType.GetHashCode();
		}
		if (NormalPrice != 0)
		{
			num ^= NormalPrice.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (TreasureCardId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TreasureCardId);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)CurrencyType);
		}
		if (NormalPrice != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NormalPrice);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DescriptionStrKey);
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
		if (TreasureCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureCardId);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CurrencyType);
		}
		if (NormalPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalPrice);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerTreasureCardItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TreasureCardId != 0)
			{
				TreasureCardId = p1.TreasureCardId;
			}
			if (p1.CurrencyType != CurrencyType.CurrencyType_Unknow)
			{
				CurrencyType = p1.CurrencyType;
			}
			if (p1.NormalPrice != 0)
			{
				NormalPrice = p1.NormalPrice;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = p1.DescriptionStrKey;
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
				TreasureCardId = p1.ReadInt32();
				break;
			case 32u:
				CurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 40u:
				NormalPrice = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
