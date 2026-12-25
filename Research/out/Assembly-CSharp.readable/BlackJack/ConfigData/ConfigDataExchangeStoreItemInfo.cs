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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string StoreItemTip => ConfigDataUtils._0024Shb(StoreItemTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataExchangeStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExchangeStoreItemInfo(ConfigDataExchangeStoreItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StoreInstanceID_ = p1.StoreInstanceID_;
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		Count_ = p1.Count_;
		SellNumMax_ = p1.SellNumMax_;
		BatchSellMax_ = p1.BatchSellMax_;
		NeedItems_ = p1.NeedItems_.Clone();
		StoreItemUnlockType_ = p1.StoreItemUnlockType_;
		StoreItemUnlockParam1_ = p1.StoreItemUnlockParam1_;
		StoreItemUnlockParam2_ = p1.StoreItemUnlockParam2_;
		StoreItemUnlockTip_ = p1.StoreItemUnlockTip_;
		SoldOutShow_ = p1.SoldOutShow_;
		PlayerBuyMinLevel_ = p1.PlayerBuyMinLevel_;
		StoreItemShowType_ = p1.StoreItemShowType_;
		StoreItemShowParam1_ = p1.StoreItemShowParam1_;
		StoreItemShowParam2_ = p1.StoreItemShowParam2_;
		NameStrKey_ = p1.NameStrKey_;
		StoreItemTipStrKey_ = p1.StoreItemTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExchangeStoreItemInfo Clone()
	{
		return new ConfigDataExchangeStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExchangeStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExchangeStoreItemInfo p1)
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
		if (StoreInstanceID != p1.StoreInstanceID)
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
		if (SellNumMax != p1.SellNumMax)
		{
			return false;
		}
		if (BatchSellMax != p1.BatchSellMax)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (StoreItemUnlockType != p1.StoreItemUnlockType)
		{
			return false;
		}
		if (StoreItemUnlockParam1 != p1.StoreItemUnlockParam1)
		{
			return false;
		}
		if (StoreItemUnlockParam2 != p1.StoreItemUnlockParam2)
		{
			return false;
		}
		if (StoreItemUnlockTip != p1.StoreItemUnlockTip)
		{
			return false;
		}
		if (SoldOutShow != p1.SoldOutShow)
		{
			return false;
		}
		if (PlayerBuyMinLevel != p1.PlayerBuyMinLevel)
		{
			return false;
		}
		if (StoreItemShowType != p1.StoreItemShowType)
		{
			return false;
		}
		if (StoreItemShowParam1 != p1.StoreItemShowParam1)
		{
			return false;
		}
		if (StoreItemShowParam2 != p1.StoreItemShowParam2)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (StoreItemTipStrKey != p1.StoreItemTipStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StoreInstanceID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StoreInstanceID);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Count);
		}
		if (SellNumMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SellNumMax);
		}
		if (BatchSellMax != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BatchSellMax);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(StoreItemUnlockParam2);
		}
		if (StoreItemUnlockTip.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(StoreItemUnlockTip);
		}
		if (SoldOutShow)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(SoldOutShow);
		}
		if (PlayerBuyMinLevel != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(PlayerBuyMinLevel);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteEnum((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(StoreItemShowParam2);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(NameStrKey);
		}
		if (StoreItemTipStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(StoreItemTipStrKey);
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
	public void MergeFrom(ConfigDataExchangeStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StoreInstanceID != 0)
		{
			StoreInstanceID = p1.StoreInstanceID;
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
		if (p1.SellNumMax != 0)
		{
			SellNumMax = p1.SellNumMax;
		}
		if (p1.BatchSellMax != 0)
		{
			BatchSellMax = p1.BatchSellMax;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(p1.NeedItems_);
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
			NeedItems_.Add(p1.NeedItems_);
		}
		if (p1.StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			StoreItemUnlockType = p1.StoreItemUnlockType;
		}
		if (p1.StoreItemUnlockParam1 != 0)
		{
			StoreItemUnlockParam1 = p1.StoreItemUnlockParam1;
		}
		if (p1.StoreItemUnlockParam2 != 0)
		{
			StoreItemUnlockParam2 = p1.StoreItemUnlockParam2;
		}
		if (p1.StoreItemUnlockTip.Length != 0)
		{
			StoreItemUnlockTip = p1.StoreItemUnlockTip;
		}
		if (p1.SoldOutShow)
		{
			SoldOutShow = p1.SoldOutShow;
		}
		if (p1.PlayerBuyMinLevel != 0)
		{
			PlayerBuyMinLevel = p1.PlayerBuyMinLevel;
		}
		if (p1.StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			StoreItemShowType = p1.StoreItemShowType;
		}
		if (p1.StoreItemShowParam1 != 0)
		{
			StoreItemShowParam1 = p1.StoreItemShowParam1;
		}
		if (p1.StoreItemShowParam2 != 0)
		{
			StoreItemShowParam2 = p1.StoreItemShowParam2;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.StoreItemTipStrKey.Length != 0)
		{
			StoreItemTipStrKey = p1.StoreItemTipStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				StoreInstanceID = p1.ReadInt32();
				break;
			case 32u:
				ItemType_ = (ItemType)p1.ReadEnum();
				break;
			case 40u:
				ItemId = p1.ReadInt32();
				break;
			case 48u:
				Count = p1.ReadInt32();
				break;
			case 56u:
				SellNumMax = p1.ReadInt32();
				break;
			case 64u:
				BatchSellMax = p1.ReadInt32();
				break;
			case 74u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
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
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
				}
				break;
			case 80u:
				StoreItemUnlockType_ = (StoreItemUnlockType)p1.ReadEnum();
				break;
			case 88u:
				StoreItemUnlockParam1 = p1.ReadInt32();
				break;
			case 96u:
				StoreItemUnlockParam2 = p1.ReadInt32();
				break;
			case 106u:
				StoreItemUnlockTip = string.Intern(p1.ReadString());
				break;
			case 112u:
				SoldOutShow = p1.ReadBool();
				break;
			case 120u:
				PlayerBuyMinLevel = p1.ReadInt32();
				break;
			case 128u:
				StoreItemShowType_ = (StoreItemShowType)p1.ReadEnum();
				break;
			case 136u:
				StoreItemShowParam1 = p1.ReadInt32();
				break;
			case 144u:
				StoreItemShowParam2 = p1.ReadInt32();
				break;
			case 154u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 162u:
				StoreItemTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
