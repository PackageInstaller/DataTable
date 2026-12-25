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
	public ConfigDataRandomStoreItemInfo(ConfigDataRandomStoreItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StoreID_ = p1.StoreID_;
		LevelZoneId_ = p1.LevelZoneId_;
		Name_ = p1.Name_;
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		Count_ = p1.Count_;
		CurrencyType_ = p1.CurrencyType_;
		Price_ = p1.Price_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomStoreItemInfo Clone()
	{
		return new ConfigDataRandomStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomStoreItemInfo p1)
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
		if (StoreID != p1.StoreID)
		{
			return false;
		}
		if (LevelZoneId != p1.LevelZoneId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (CurrencyType != p1.CurrencyType)
		{
			return false;
		}
		if (Price != p1.Price)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StoreID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StoreID);
		}
		if (LevelZoneId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelZoneId);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Name);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Count);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)CurrencyType);
		}
		if (Price != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Price);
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
	public void MergeFrom(ConfigDataRandomStoreItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StoreID != 0)
			{
				StoreID = p1.StoreID;
			}
			if (p1.LevelZoneId != 0)
			{
				LevelZoneId = p1.LevelZoneId;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = p1.ItemType;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.CurrencyType != CurrencyType.CurrencyType_Unknow)
			{
				CurrencyType = p1.CurrencyType;
			}
			if (p1.Price != 0)
			{
				Price = p1.Price;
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
				StoreID = p1.ReadInt32();
				break;
			case 32u:
				LevelZoneId = p1.ReadInt32();
				break;
			case 42u:
				Name = string.Intern(p1.ReadString());
				break;
			case 48u:
				ItemType_ = (ItemType)p1.ReadEnum();
				break;
			case 56u:
				ItemId = p1.ReadInt32();
				break;
			case 64u:
				Count = p1.ReadInt32();
				break;
			case 72u:
				CurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 80u:
				Price = p1.ReadInt32();
				break;
			}
		}
	}
}
