using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExchangeStoreItemInfo : IMessage<ConfigDataExchangeStoreItemInfo>, IMessage, IEquatable<ConfigDataExchangeStoreItemInfo>, IDeepCloneable<ConfigDataExchangeStoreItemInfo>
{
	private static readonly MessageParser<ConfigDataExchangeStoreItemInfo> _parser = new MessageParser<ConfigDataExchangeStoreItemInfo>(() => new ConfigDataExchangeStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StoreInstanceIDFieldNumber = 3;

	private int StoreInstanceID_;

	public const int ItemTypeFieldNumber = 4;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 5;

	private int ItemId_;

	public const int CountFieldNumber = 6;

	private int Count_;

	public const int SellNumMaxFieldNumber = 7;

	private int SellNumMax_;

	public const int BatchSellMaxFieldNumber = 8;

	private int BatchSellMax_;

	public const int NeedItemsFieldNumber = 9;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(74u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int StoreItemUnlockTypeFieldNumber = 10;

	private StoreItemUnlockType StoreItemUnlockType_;

	public const int StoreItemUnlockParam1FieldNumber = 11;

	private int StoreItemUnlockParam1_;

	public const int StoreItemUnlockParam2FieldNumber = 12;

	private int StoreItemUnlockParam2_;

	public const int StoreItemUnlockTipFieldNumber = 13;

	private string StoreItemUnlockTip_ = "";

	public const int SoldOutShowFieldNumber = 14;

	private bool SoldOutShow_;

	public const int PlayerBuyMinLevelFieldNumber = 15;

	private int PlayerBuyMinLevel_;

	public const int StoreItemShowTypeFieldNumber = 16;

	private StoreItemShowType StoreItemShowType_;

	public const int StoreItemShowParam1FieldNumber = 17;

	private int StoreItemShowParam1_;

	public const int StoreItemShowParam2FieldNumber = 18;

	private int StoreItemShowParam2_;

	public const int NameStrKeyFieldNumber = 19;

	private string NameStrKey_ = "";

	public const int StoreItemTipStrKeyFieldNumber = 20;

	private string StoreItemTipStrKey_ = "";

	public ItemInfo ItemInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExchangeStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExchangeStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StoreInstanceID
	{
		get
		{
			return StoreInstanceID_;
		}
		set
		{
			StoreInstanceID_ = value;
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
	public int SellNumMax
	{
		get
		{
			return SellNumMax_;
		}
		set
		{
			SellNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BatchSellMax
	{
		get
		{
			return BatchSellMax_;
		}
		set
		{
			BatchSellMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public StoreItemUnlockType StoreItemUnlockType
	{
		get
		{
			return StoreItemUnlockType_;
		}
		set
		{
			StoreItemUnlockType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemUnlockParam1
	{
		get
		{
			return StoreItemUnlockParam1_;
		}
		set
		{
			StoreItemUnlockParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemUnlockParam2
	{
		get
		{
			return StoreItemUnlockParam2_;
		}
		set
		{
			StoreItemUnlockParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StoreItemUnlockTip
	{
		get
		{
			return StoreItemUnlockTip_;
		}
		set
		{
			StoreItemUnlockTip_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool SoldOutShow
	{
		get
		{
			return SoldOutShow_;
		}
		set
		{
			SoldOutShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerBuyMinLevel
	{
		get
		{
			return PlayerBuyMinLevel_;
		}
		set
		{
			PlayerBuyMinLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StoreItemShowType StoreItemShowType
	{
		get
		{
			return StoreItemShowType_;
		}
		set
		{
			StoreItemShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemShowParam1
	{
		get
		{
			return StoreItemShowParam1_;
		}
		set
		{
			StoreItemShowParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemShowParam2
	{
		get
		{
			return StoreItemShowParam2_;
		}
		set
		{
			StoreItemShowParam2_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string StoreItemTipStrKey
	{
		get
		{
			return StoreItemTipStrKey_;
		}
		set
		{
			StoreItemTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StoreItemTip => ConfigDataUtils._0024MGb(StoreItemTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataExchangeStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExchangeStoreItemInfo(ConfigDataExchangeStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StoreInstanceID_ = _1.StoreInstanceID_;
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		Count_ = _1.Count_;
		SellNumMax_ = _1.SellNumMax_;
		BatchSellMax_ = _1.BatchSellMax_;
		NeedItems_ = _1.NeedItems_.Clone();
		StoreItemUnlockType_ = _1.StoreItemUnlockType_;
		StoreItemUnlockParam1_ = _1.StoreItemUnlockParam1_;
		StoreItemUnlockParam2_ = _1.StoreItemUnlockParam2_;
		StoreItemUnlockTip_ = _1.StoreItemUnlockTip_;
		SoldOutShow_ = _1.SoldOutShow_;
		PlayerBuyMinLevel_ = _1.PlayerBuyMinLevel_;
		StoreItemShowType_ = _1.StoreItemShowType_;
		StoreItemShowParam1_ = _1.StoreItemShowParam1_;
		StoreItemShowParam2_ = _1.StoreItemShowParam2_;
		NameStrKey_ = _1.NameStrKey_;
		StoreItemTipStrKey_ = _1.StoreItemTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExchangeStoreItemInfo Clone()
	{
		return new ConfigDataExchangeStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataExchangeStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExchangeStoreItemInfo _1)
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
		if (StoreInstanceID != _1.StoreInstanceID)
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
		if (SellNumMax != _1.SellNumMax)
		{
			return false;
		}
		if (BatchSellMax != _1.BatchSellMax)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (StoreItemUnlockType != _1.StoreItemUnlockType)
		{
			return false;
		}
		if (StoreItemUnlockParam1 != _1.StoreItemUnlockParam1)
		{
			return false;
		}
		if (StoreItemUnlockParam2 != _1.StoreItemUnlockParam2)
		{
			return false;
		}
		if (StoreItemUnlockTip != _1.StoreItemUnlockTip)
		{
			return false;
		}
		if (SoldOutShow != _1.SoldOutShow)
		{
			return false;
		}
		if (PlayerBuyMinLevel != _1.PlayerBuyMinLevel)
		{
			return false;
		}
		if (StoreItemShowType != _1.StoreItemShowType)
		{
			return false;
		}
		if (StoreItemShowParam1 != _1.StoreItemShowParam1)
		{
			return false;
		}
		if (StoreItemShowParam2 != _1.StoreItemShowParam2)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (StoreItemTipStrKey != _1.StoreItemTipStrKey)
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
		if (StoreInstanceID != 0)
		{
			num ^= StoreInstanceID.GetHashCode();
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
		if (SellNumMax != 0)
		{
			num ^= SellNumMax.GetHashCode();
		}
		if (BatchSellMax != 0)
		{
			num ^= BatchSellMax.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			num ^= StoreItemUnlockType.GetHashCode();
		}
		if (StoreItemUnlockParam1 != 0)
		{
			num ^= StoreItemUnlockParam1.GetHashCode();
		}
		if (StoreItemUnlockParam2 != 0)
		{
			num ^= StoreItemUnlockParam2.GetHashCode();
		}
		if (StoreItemUnlockTip.Length != 0)
		{
			num ^= StoreItemUnlockTip.GetHashCode();
		}
		if (SoldOutShow)
		{
			num ^= SoldOutShow.GetHashCode();
		}
		if (PlayerBuyMinLevel != 0)
		{
			num ^= PlayerBuyMinLevel.GetHashCode();
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			num ^= StoreItemShowType.GetHashCode();
		}
		if (StoreItemShowParam1 != 0)
		{
			num ^= StoreItemShowParam1.GetHashCode();
		}
		if (StoreItemShowParam2 != 0)
		{
			num ^= StoreItemShowParam2.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (StoreItemTipStrKey.Length != 0)
		{
			num ^= StoreItemTipStrKey.GetHashCode();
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
		if (StoreInstanceID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StoreInstanceID);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Count);
		}
		if (SellNumMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SellNumMax);
		}
		if (BatchSellMax != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BatchSellMax);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(StoreItemUnlockParam2);
		}
		if (StoreItemUnlockTip.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(StoreItemUnlockTip);
		}
		if (SoldOutShow)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(SoldOutShow);
		}
		if (PlayerBuyMinLevel != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(PlayerBuyMinLevel);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteEnum((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(StoreItemShowParam2);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(NameStrKey);
		}
		if (StoreItemTipStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(StoreItemTipStrKey);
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
		if (StoreInstanceID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreInstanceID);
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
		if (SellNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellNumMax);
		}
		if (BatchSellMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BatchSellMax);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemUnlockParam2);
		}
		if (StoreItemUnlockTip.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StoreItemUnlockTip);
		}
		if (SoldOutShow)
		{
			num += 2;
		}
		if (PlayerBuyMinLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerBuyMinLevel);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreItemShowParam2);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (StoreItemTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StoreItemTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExchangeStoreItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StoreInstanceID != 0)
		{
			StoreInstanceID = _1.StoreInstanceID;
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
		if (_1.SellNumMax != 0)
		{
			SellNumMax = _1.SellNumMax;
		}
		if (_1.BatchSellMax != 0)
		{
			BatchSellMax = _1.BatchSellMax;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(_1.NeedItems_);
		}
		if (_1.StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			StoreItemUnlockType = _1.StoreItemUnlockType;
		}
		if (_1.StoreItemUnlockParam1 != 0)
		{
			StoreItemUnlockParam1 = _1.StoreItemUnlockParam1;
		}
		if (_1.StoreItemUnlockParam2 != 0)
		{
			StoreItemUnlockParam2 = _1.StoreItemUnlockParam2;
		}
		if (_1.StoreItemUnlockTip.Length != 0)
		{
			StoreItemUnlockTip = _1.StoreItemUnlockTip;
		}
		if (_1.SoldOutShow)
		{
			SoldOutShow = _1.SoldOutShow;
		}
		if (_1.PlayerBuyMinLevel != 0)
		{
			PlayerBuyMinLevel = _1.PlayerBuyMinLevel;
		}
		if (_1.StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			StoreItemShowType = _1.StoreItemShowType;
		}
		if (_1.StoreItemShowParam1 != 0)
		{
			StoreItemShowParam1 = _1.StoreItemShowParam1;
		}
		if (_1.StoreItemShowParam2 != 0)
		{
			StoreItemShowParam2 = _1.StoreItemShowParam2;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.StoreItemTipStrKey.Length != 0)
		{
			StoreItemTipStrKey = _1.StoreItemTipStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				StoreInstanceID = _1.ReadInt32();
				break;
			case 32u:
				ItemType_ = (ItemType)_1.ReadEnum();
				break;
			case 40u:
				ItemId = _1.ReadInt32();
				break;
			case 48u:
				Count = _1.ReadInt32();
				break;
			case 56u:
				SellNumMax = _1.ReadInt32();
				break;
			case 64u:
				BatchSellMax = _1.ReadInt32();
				break;
			case 74u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 80u:
				StoreItemUnlockType_ = (StoreItemUnlockType)_1.ReadEnum();
				break;
			case 88u:
				StoreItemUnlockParam1 = _1.ReadInt32();
				break;
			case 96u:
				StoreItemUnlockParam2 = _1.ReadInt32();
				break;
			case 106u:
				StoreItemUnlockTip = string.Intern(_1.ReadString());
				break;
			case 112u:
				SoldOutShow = _1.ReadBool();
				break;
			case 120u:
				PlayerBuyMinLevel = _1.ReadInt32();
				break;
			case 128u:
				StoreItemShowType_ = (StoreItemShowType)_1.ReadEnum();
				break;
			case 136u:
				StoreItemShowParam1 = _1.ReadInt32();
				break;
			case 144u:
				StoreItemShowParam2 = _1.ReadInt32();
				break;
			case 154u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 162u:
				StoreItemTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
