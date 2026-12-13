using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomStoreItemInfo : IMessage<ConfigDataRandomStoreItemInfo>, IMessage, IEquatable<ConfigDataRandomStoreItemInfo>, IDeepCloneable<ConfigDataRandomStoreItemInfo>
{
	private static readonly MessageParser<ConfigDataRandomStoreItemInfo> _parser = new MessageParser<ConfigDataRandomStoreItemInfo>(() => new ConfigDataRandomStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StoreIDFieldNumber = 3;

	private int StoreID_;

	public const int LevelZoneIdFieldNumber = 4;

	private int LevelZoneId_;

	public const int NameFieldNumber = 5;

	private string Name_ = "";

	public const int ItemTypeFieldNumber = 6;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 7;

	private int ItemId_;

	public const int CountFieldNumber = 8;

	private int Count_;

	public const int CurrencyTypeFieldNumber = 9;

	private CurrencyType CurrencyType_;

	public const int PriceFieldNumber = 10;

	private int Price_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelZoneId
	{
		get
		{
			return LevelZoneId_;
		}
		set
		{
			LevelZoneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ItemType ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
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
	public int Price
	{
		get
		{
			return Price_;
		}
		set
		{
			Price_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomStoreItemInfo(ConfigDataRandomStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StoreID_ = _1.StoreID_;
		LevelZoneId_ = _1.LevelZoneId_;
		Name_ = _1.Name_;
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		Count_ = _1.Count_;
		CurrencyType_ = _1.CurrencyType_;
		Price_ = _1.Price_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomStoreItemInfo Clone()
	{
		return new ConfigDataRandomStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRandomStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomStoreItemInfo _1)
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
		if (StoreID != _1.StoreID)
		{
			return false;
		}
		if (LevelZoneId != _1.LevelZoneId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (CurrencyType != _1.CurrencyType)
		{
			return false;
		}
		if (Price != _1.Price)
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
		if (StoreID != 0)
		{
			num ^= StoreID.GetHashCode();
		}
		if (LevelZoneId != 0)
		{
			num ^= LevelZoneId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= CurrencyType.GetHashCode();
		}
		if (Price != 0)
		{
			num ^= Price.GetHashCode();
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
		if (StoreID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StoreID);
		}
		if (LevelZoneId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelZoneId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Name);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Count);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)CurrencyType);
		}
		if (Price != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Price);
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
		if (StoreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreID);
		}
		if (LevelZoneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelZoneId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CurrencyType);
		}
		if (Price != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Price);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomStoreItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StoreID != 0)
			{
				StoreID = _1.StoreID;
			}
			if (_1.LevelZoneId != 0)
			{
				LevelZoneId = _1.LevelZoneId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = _1.ItemType;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.CurrencyType != CurrencyType.CurrencyType_Unknow)
			{
				CurrencyType = _1.CurrencyType;
			}
			if (_1.Price != 0)
			{
				Price = _1.Price;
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
				StoreID = _1.ReadInt32();
				break;
			case 32u:
				LevelZoneId = _1.ReadInt32();
				break;
			case 42u:
				Name = string.Intern(_1.ReadString());
				break;
			case 48u:
				ItemType_ = (ItemType)_1.ReadEnum();
				break;
			case 56u:
				ItemId = _1.ReadInt32();
				break;
			case 64u:
				Count = _1.ReadInt32();
				break;
			case 72u:
				CurrencyType_ = (CurrencyType)_1.ReadEnum();
				break;
			case 80u:
				Price = _1.ReadInt32();
				break;
			}
		}
	}
}
