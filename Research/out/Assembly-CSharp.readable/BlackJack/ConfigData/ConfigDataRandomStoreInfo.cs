using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomStoreInfo : IMessage<ConfigDataRandomStoreInfo>, IMessage, IEquatable<ConfigDataRandomStoreInfo>, IDeepCloneable<ConfigDataRandomStoreInfo>
{
	private static readonly MessageParser<ConfigDataRandomStoreInfo> _parser = new MessageParser<ConfigDataRandomStoreInfo>(() => new ConfigDataRandomStoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemCountFieldNumber = 3;

	private int ItemCount_;

	public const int RefreshTypeFieldNumber = 4;

	private RandomStoreRefreshType RefreshType_;

	public const int ParamFieldNumber = 5;

	private int Param_;

	public const int CurrencyTypeFieldNumber = 6;

	private CurrencyType CurrencyType_;

	public const int PriceFieldNumber = 7;

	private int Price_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomStoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomStoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ItemCount
	{
		get
		{
			return ItemCount_;
		}
		set
		{
			ItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RandomStoreRefreshType RefreshType
	{
		get
		{
			return RefreshType_;
		}
		set
		{
			RefreshType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param
	{
		get
		{
			return Param_;
		}
		set
		{
			Param_ = value;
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
	public ConfigDataRandomStoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomStoreInfo(ConfigDataRandomStoreInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemCount_ = p1.ItemCount_;
		RefreshType_ = p1.RefreshType_;
		Param_ = p1.Param_;
		CurrencyType_ = p1.CurrencyType_;
		Price_ = p1.Price_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomStoreInfo Clone()
	{
		return new ConfigDataRandomStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomStoreInfo p1)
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
		if (ItemCount != p1.ItemCount)
		{
			return false;
		}
		if (RefreshType != p1.RefreshType)
		{
			return false;
		}
		if (Param != p1.Param)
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
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		if (RefreshType != RandomStoreRefreshType.RandomStoreRefreshType_None)
		{
			num ^= RefreshType.GetHashCode();
		}
		if (Param != 0)
		{
			num ^= Param.GetHashCode();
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
		if (ItemCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ItemCount);
		}
		if (RefreshType != RandomStoreRefreshType.RandomStoreRefreshType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)RefreshType);
		}
		if (Param != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Param);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)CurrencyType);
		}
		if (Price != 0)
		{
			p1.WriteRawTag(56);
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
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (RefreshType != RandomStoreRefreshType.RandomStoreRefreshType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RefreshType);
		}
		if (Param != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param);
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
	public void MergeFrom(ConfigDataRandomStoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ItemCount != 0)
			{
				ItemCount = p1.ItemCount;
			}
			if (p1.RefreshType != RandomStoreRefreshType.RandomStoreRefreshType_None)
			{
				RefreshType = p1.RefreshType;
			}
			if (p1.Param != 0)
			{
				Param = p1.Param;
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
				ItemCount = p1.ReadInt32();
				break;
			case 32u:
				RefreshType_ = (RandomStoreRefreshType)p1.ReadEnum();
				break;
			case 40u:
				Param = p1.ReadInt32();
				break;
			case 48u:
				CurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 56u:
				Price = p1.ReadInt32();
				break;
			}
		}
	}
}
