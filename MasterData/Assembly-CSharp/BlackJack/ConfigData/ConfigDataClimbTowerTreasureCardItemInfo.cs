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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardItemInfo(ConfigDataClimbTowerTreasureCardItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TreasureCardId_ = _1.TreasureCardId_;
		CurrencyType_ = _1.CurrencyType_;
		NormalPrice_ = _1.NormalPrice_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardItemInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTreasureCardItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardItemInfo _1)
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
		if (TreasureCardId != _1.TreasureCardId)
		{
			return false;
		}
		if (CurrencyType != _1.CurrencyType)
		{
			return false;
		}
		if (NormalPrice != _1.NormalPrice)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (TreasureCardId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TreasureCardId);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)CurrencyType);
		}
		if (NormalPrice != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NormalPrice);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataClimbTowerTreasureCardItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.TreasureCardId != 0)
			{
				TreasureCardId = _1.TreasureCardId;
			}
			if (_1.CurrencyType != CurrencyType.CurrencyType_Unknow)
			{
				CurrencyType = _1.CurrencyType;
			}
			if (_1.NormalPrice != 0)
			{
				NormalPrice = _1.NormalPrice;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = _1.DescriptionStrKey;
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
				TreasureCardId = _1.ReadInt32();
				break;
			case 32u:
				CurrencyType_ = (CurrencyType)_1.ReadEnum();
				break;
			case 40u:
				NormalPrice = _1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
