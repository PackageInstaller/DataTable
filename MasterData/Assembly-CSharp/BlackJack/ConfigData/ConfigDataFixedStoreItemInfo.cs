using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFixedStoreItemInfo : IMessage<ConfigDataFixedStoreItemInfo>, IMessage, IEquatable<ConfigDataFixedStoreItemInfo>, IDeepCloneable<ConfigDataFixedStoreItemInfo>
{
	private static readonly MessageParser<ConfigDataFixedStoreItemInfo> _parser = new MessageParser<ConfigDataFixedStoreItemInfo>(() => new ConfigDataFixedStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StoreIDFieldNumber = 3;

	private StoreId StoreID_;

	public const int ItemTypeFieldNumber = 4;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 5;

	private int ItemId_;

	public const int CountFieldNumber = 6;

	private int Count_;

	public const int ShowStartTimeStrFieldNumber = 7;

	private string ShowStartTimeStr_ = "";

	public const int ShowEndTimeStrFieldNumber = 8;

	private string ShowEndTimeStr_ = "";

	public const int NewStateEndTimeStrFieldNumber = 9;

	private string NewStateEndTimeStr_ = "";

	public const int StoreItemRefreshTypeFieldNumber = 10;

	private StoreItemRefreshType StoreItemRefreshType_;

	public const int StoreItemResetParamFieldNumber = 11;

	private int StoreItemResetParam_;

	public const int SellNumMaxFieldNumber = 12;

	private int SellNumMax_;

	public const int BatchSellMaxFieldNumber = 13;

	private int BatchSellMax_;

	public const int FirstRewardFieldNumber = 14;

	private static readonly FieldCodec<ItemInfo> _repeated_FirstReward_codec = FieldCodec.ForMessage(114u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> FirstReward_ = CommonFields.DefaultItemInfos;

	public const int CurrencyTypeFieldNumber = 15;

	private CurrencyType CurrencyType_;

	public const int FirstPriceFieldNumber = 16;

	private int FirstPrice_;

	public const int DiscountPriceFieldNumber = 17;

	private int DiscountPrice_;

	public const int NormalPriceFieldNumber = 18;

	private int NormalPrice_;

	public const int IncrementalPricesFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_IncrementalPrices_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> IncrementalPrices_ = CommonFields.DefaultInts;

	public const int DiscountStartTimeStrFieldNumber = 20;

	private string DiscountStartTimeStr_ = "";

	public const int DiscountEndTimeStrFieldNumber = 21;

	private string DiscountEndTimeStr_ = "";

	public const int NeedItemsFieldNumber = 22;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(178u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int StoreItemLabelTypeFieldNumber = 23;

	private StoreItemLabelType StoreItemLabelType_;

	public const int IsFirstOnSaleFieldNumber = 24;

	private bool IsFirstOnSale_;

	public const int UISortFieldNumber = 25;

	private int UISort_;

	public const int PlayerBuyMinLevelFieldNumber = 26;

	private int PlayerBuyMinLevel_;

	public const int StoreItemShowTypeFieldNumber = 27;

	private StoreItemShowType StoreItemShowType_;

	public const int StoreItemShowParam1FieldNumber = 28;

	private int StoreItemShowParam1_;

	public const int StoreItemShowParam2FieldNumber = 29;

	private int StoreItemShowParam2_;

	public const int StoreItemUnlockTypeFieldNumber = 30;

	private StoreItemUnlockType StoreItemUnlockType_;

	public const int StoreItemUnlockParam1FieldNumber = 31;

	private int StoreItemUnlockParam1_;

	public const int StoreItemUnlockParam2FieldNumber = 32;

	private int StoreItemUnlockParam2_;

	public const int SoldOutShowFieldNumber = 33;

	private bool SoldOutShow_;

	public const int RedMarkFieldNumber = 34;

	private StoreRedMarkType RedMark_;

	public const int CanExceedLimitFieldNumber = 35;

	private bool CanExceedLimit_;

	public const int NameStrKeyFieldNumber = 36;

	private string NameStrKey_ = "";

	public ItemInfo ItemInfo { get; set; }

	public DateTime DiscountStartTime { get; set; }

	public DateTime DiscountEndTime { get; set; }

	public DateTime ShowEndTime { get; set; }

	public DateTime ShowStartTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFixedStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFixedStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StoreId StoreID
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
	public string ShowStartTimeStr
	{
		get
		{
			return ShowStartTimeStr_;
		}
		set
		{
			ShowStartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ShowEndTimeStr
	{
		get
		{
			return ShowEndTimeStr_;
		}
		set
		{
			ShowEndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NewStateEndTimeStr
	{
		get
		{
			return NewStateEndTimeStr_;
		}
		set
		{
			NewStateEndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public StoreItemRefreshType StoreItemRefreshType
	{
		get
		{
			return StoreItemRefreshType_;
		}
		set
		{
			StoreItemRefreshType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemResetParam
	{
		get
		{
			return StoreItemResetParam_;
		}
		set
		{
			StoreItemResetParam_ = value;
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
	public RepeatedField<ItemInfo> FirstReward => FirstReward_;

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
	public int FirstPrice
	{
		get
		{
			return FirstPrice_;
		}
		set
		{
			FirstPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiscountPrice
	{
		get
		{
			return DiscountPrice_;
		}
		set
		{
			DiscountPrice_ = value;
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
	public RepeatedField<int> IncrementalPrices => IncrementalPrices_;

	[DebuggerNonUserCode]
	public string DiscountStartTimeStr
	{
		get
		{
			return DiscountStartTimeStr_;
		}
		set
		{
			DiscountStartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DiscountEndTimeStr
	{
		get
		{
			return DiscountEndTimeStr_;
		}
		set
		{
			DiscountEndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public StoreItemLabelType StoreItemLabelType
	{
		get
		{
			return StoreItemLabelType_;
		}
		set
		{
			StoreItemLabelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFirstOnSale
	{
		get
		{
			return IsFirstOnSale_;
		}
		set
		{
			IsFirstOnSale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UISort
	{
		get
		{
			return UISort_;
		}
		set
		{
			UISort_ = value;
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
	public StoreRedMarkType RedMark
	{
		get
		{
			return RedMark_;
		}
		set
		{
			RedMark_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanExceedLimit
	{
		get
		{
			return CanExceedLimit_;
		}
		set
		{
			CanExceedLimit_ = value;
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
	public ConfigDataFixedStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFixedStoreItemInfo(ConfigDataFixedStoreItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StoreID_ = p1.StoreID_;
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		Count_ = p1.Count_;
		ShowStartTimeStr_ = p1.ShowStartTimeStr_;
		ShowEndTimeStr_ = p1.ShowEndTimeStr_;
		NewStateEndTimeStr_ = p1.NewStateEndTimeStr_;
		StoreItemRefreshType_ = p1.StoreItemRefreshType_;
		StoreItemResetParam_ = p1.StoreItemResetParam_;
		SellNumMax_ = p1.SellNumMax_;
		BatchSellMax_ = p1.BatchSellMax_;
		FirstReward_ = p1.FirstReward_.Clone();
		CurrencyType_ = p1.CurrencyType_;
		FirstPrice_ = p1.FirstPrice_;
		DiscountPrice_ = p1.DiscountPrice_;
		NormalPrice_ = p1.NormalPrice_;
		IncrementalPrices_ = p1.IncrementalPrices_.Clone();
		DiscountStartTimeStr_ = p1.DiscountStartTimeStr_;
		DiscountEndTimeStr_ = p1.DiscountEndTimeStr_;
		NeedItems_ = p1.NeedItems_.Clone();
		StoreItemLabelType_ = p1.StoreItemLabelType_;
		IsFirstOnSale_ = p1.IsFirstOnSale_;
		UISort_ = p1.UISort_;
		PlayerBuyMinLevel_ = p1.PlayerBuyMinLevel_;
		StoreItemShowType_ = p1.StoreItemShowType_;
		StoreItemShowParam1_ = p1.StoreItemShowParam1_;
		StoreItemShowParam2_ = p1.StoreItemShowParam2_;
		StoreItemUnlockType_ = p1.StoreItemUnlockType_;
		StoreItemUnlockParam1_ = p1.StoreItemUnlockParam1_;
		StoreItemUnlockParam2_ = p1.StoreItemUnlockParam2_;
		SoldOutShow_ = p1.SoldOutShow_;
		RedMark_ = p1.RedMark_;
		CanExceedLimit_ = p1.CanExceedLimit_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFixedStoreItemInfo Clone()
	{
		return new ConfigDataFixedStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFixedStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFixedStoreItemInfo p1)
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
		if (ShowStartTimeStr != p1.ShowStartTimeStr)
		{
			return false;
		}
		if (ShowEndTimeStr != p1.ShowEndTimeStr)
		{
			return false;
		}
		if (NewStateEndTimeStr != p1.NewStateEndTimeStr)
		{
			return false;
		}
		if (StoreItemRefreshType != p1.StoreItemRefreshType)
		{
			return false;
		}
		if (StoreItemResetParam != p1.StoreItemResetParam)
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
		if (!FirstReward_.Equals(p1.FirstReward_))
		{
			return false;
		}
		if (CurrencyType != p1.CurrencyType)
		{
			return false;
		}
		if (FirstPrice != p1.FirstPrice)
		{
			return false;
		}
		if (DiscountPrice != p1.DiscountPrice)
		{
			return false;
		}
		if (NormalPrice != p1.NormalPrice)
		{
			return false;
		}
		if (!IncrementalPrices_.Equals(p1.IncrementalPrices_))
		{
			return false;
		}
		if (DiscountStartTimeStr != p1.DiscountStartTimeStr)
		{
			return false;
		}
		if (DiscountEndTimeStr != p1.DiscountEndTimeStr)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (StoreItemLabelType != p1.StoreItemLabelType)
		{
			return false;
		}
		if (IsFirstOnSale != p1.IsFirstOnSale)
		{
			return false;
		}
		if (UISort != p1.UISort)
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
		if (SoldOutShow != p1.SoldOutShow)
		{
			return false;
		}
		if (RedMark != p1.RedMark)
		{
			return false;
		}
		if (CanExceedLimit != p1.CanExceedLimit)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (StoreID != StoreId.StoreId_None)
		{
			num ^= StoreID.GetHashCode();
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
		if (ShowStartTimeStr.Length != 0)
		{
			num ^= ShowStartTimeStr.GetHashCode();
		}
		if (ShowEndTimeStr.Length != 0)
		{
			num ^= ShowEndTimeStr.GetHashCode();
		}
		if (NewStateEndTimeStr.Length != 0)
		{
			num ^= NewStateEndTimeStr.GetHashCode();
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			num ^= StoreItemRefreshType.GetHashCode();
		}
		if (StoreItemResetParam != 0)
		{
			num ^= StoreItemResetParam.GetHashCode();
		}
		if (SellNumMax != 0)
		{
			num ^= SellNumMax.GetHashCode();
		}
		if (BatchSellMax != 0)
		{
			num ^= BatchSellMax.GetHashCode();
		}
		num ^= FirstReward_.GetHashCode();
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= CurrencyType.GetHashCode();
		}
		if (FirstPrice != 0)
		{
			num ^= FirstPrice.GetHashCode();
		}
		if (DiscountPrice != 0)
		{
			num ^= DiscountPrice.GetHashCode();
		}
		if (NormalPrice != 0)
		{
			num ^= NormalPrice.GetHashCode();
		}
		num ^= IncrementalPrices_.GetHashCode();
		if (DiscountStartTimeStr.Length != 0)
		{
			num ^= DiscountStartTimeStr.GetHashCode();
		}
		if (DiscountEndTimeStr.Length != 0)
		{
			num ^= DiscountEndTimeStr.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (StoreItemLabelType != StoreItemLabelType.StoreItemLabelType_None)
		{
			num ^= StoreItemLabelType.GetHashCode();
		}
		if (IsFirstOnSale)
		{
			num ^= IsFirstOnSale.GetHashCode();
		}
		if (UISort != 0)
		{
			num ^= UISort.GetHashCode();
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
		if (SoldOutShow)
		{
			num ^= SoldOutShow.GetHashCode();
		}
		if (RedMark != StoreRedMarkType.StoreRedMarkType_None)
		{
			num ^= RedMark.GetHashCode();
		}
		if (CanExceedLimit)
		{
			num ^= CanExceedLimit.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (StoreID != StoreId.StoreId_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)StoreID);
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
		if (ShowStartTimeStr.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ShowStartTimeStr);
		}
		if (ShowEndTimeStr.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ShowEndTimeStr);
		}
		if (NewStateEndTimeStr.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NewStateEndTimeStr);
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)StoreItemRefreshType);
		}
		if (StoreItemResetParam != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(StoreItemResetParam);
		}
		if (SellNumMax != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SellNumMax);
		}
		if (BatchSellMax != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BatchSellMax);
		}
		FirstReward_.WriteTo(p1, _repeated_FirstReward_codec);
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(120);
			p1.WriteEnum((int)CurrencyType);
		}
		if (FirstPrice != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(FirstPrice);
		}
		if (DiscountPrice != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(DiscountPrice);
		}
		if (NormalPrice != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(NormalPrice);
		}
		IncrementalPrices_.WriteTo(p1, _repeated_IncrementalPrices_codec);
		if (DiscountStartTimeStr.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(DiscountStartTimeStr);
		}
		if (DiscountEndTimeStr.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(DiscountEndTimeStr);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (StoreItemLabelType != StoreItemLabelType.StoreItemLabelType_None)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteEnum((int)StoreItemLabelType);
		}
		if (IsFirstOnSale)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteBool(IsFirstOnSale);
		}
		if (UISort != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(UISort);
		}
		if (PlayerBuyMinLevel != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(PlayerBuyMinLevel);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteEnum((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt32(StoreItemShowParam2);
		}
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteEnum((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteInt32(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			p1.WriteRawTag(128, 2);
			p1.WriteInt32(StoreItemUnlockParam2);
		}
		if (SoldOutShow)
		{
			p1.WriteRawTag(136, 2);
			p1.WriteBool(SoldOutShow);
		}
		if (RedMark != StoreRedMarkType.StoreRedMarkType_None)
		{
			p1.WriteRawTag(144, 2);
			p1.WriteEnum((int)RedMark);
		}
		if (CanExceedLimit)
		{
			p1.WriteRawTag(152, 2);
			p1.WriteBool(CanExceedLimit);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 2);
			p1.WriteString(NameStrKey);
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
		if (StoreID != StoreId.StoreId_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreID);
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
		if (ShowStartTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowStartTimeStr);
		}
		if (ShowEndTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowEndTimeStr);
		}
		if (NewStateEndTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NewStateEndTimeStr);
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreItemRefreshType);
		}
		if (StoreItemResetParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemResetParam);
		}
		if (SellNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellNumMax);
		}
		if (BatchSellMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BatchSellMax);
		}
		num += FirstReward_.CalculateSize(_repeated_FirstReward_codec);
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CurrencyType);
		}
		if (FirstPrice != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstPrice);
		}
		if (DiscountPrice != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DiscountPrice);
		}
		if (NormalPrice != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NormalPrice);
		}
		num += IncrementalPrices_.CalculateSize(_repeated_IncrementalPrices_codec);
		if (DiscountStartTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DiscountStartTimeStr);
		}
		if (DiscountEndTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DiscountEndTimeStr);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (StoreItemLabelType != StoreItemLabelType.StoreItemLabelType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)StoreItemLabelType);
		}
		if (IsFirstOnSale)
		{
			num += 3;
		}
		if (UISort != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UISort);
		}
		if (PlayerBuyMinLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayerBuyMinLevel);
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
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreItemUnlockParam2);
		}
		if (SoldOutShow)
		{
			num += 3;
		}
		if (RedMark != StoreRedMarkType.StoreRedMarkType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)RedMark);
		}
		if (CanExceedLimit)
		{
			num += 3;
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFixedStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StoreID != StoreId.StoreId_None)
		{
			StoreID = p1.StoreID;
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
		if (p1.ShowStartTimeStr.Length != 0)
		{
			ShowStartTimeStr = p1.ShowStartTimeStr;
		}
		if (p1.ShowEndTimeStr.Length != 0)
		{
			ShowEndTimeStr = p1.ShowEndTimeStr;
		}
		if (p1.NewStateEndTimeStr.Length != 0)
		{
			NewStateEndTimeStr = p1.NewStateEndTimeStr;
		}
		if (p1.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			StoreItemRefreshType = p1.StoreItemRefreshType;
		}
		if (p1.StoreItemResetParam != 0)
		{
			StoreItemResetParam = p1.StoreItemResetParam;
		}
		if (p1.SellNumMax != 0)
		{
			SellNumMax = p1.SellNumMax;
		}
		if (p1.BatchSellMax != 0)
		{
			BatchSellMax = p1.BatchSellMax;
		}
		if (FirstReward_ == CommonFields.DefaultItemInfos)
		{
			FirstReward_ = CommonFields.TempItemInfos;
			FirstReward_.Add(p1.FirstReward_);
			if (FirstReward_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				FirstReward_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			FirstReward_.Add(p1.FirstReward_);
		}
		if (p1.CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			CurrencyType = p1.CurrencyType;
		}
		if (p1.FirstPrice != 0)
		{
			FirstPrice = p1.FirstPrice;
		}
		if (p1.DiscountPrice != 0)
		{
			DiscountPrice = p1.DiscountPrice;
		}
		if (p1.NormalPrice != 0)
		{
			NormalPrice = p1.NormalPrice;
		}
		if (IncrementalPrices_ == CommonFields.DefaultInts)
		{
			IncrementalPrices_ = CommonFields.TempInts;
			IncrementalPrices_.Add(p1.IncrementalPrices_);
			if (IncrementalPrices_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				IncrementalPrices_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			IncrementalPrices_.Add(p1.IncrementalPrices_);
		}
		if (p1.DiscountStartTimeStr.Length != 0)
		{
			DiscountStartTimeStr = p1.DiscountStartTimeStr;
		}
		if (p1.DiscountEndTimeStr.Length != 0)
		{
			DiscountEndTimeStr = p1.DiscountEndTimeStr;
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
		if (p1.StoreItemLabelType != StoreItemLabelType.StoreItemLabelType_None)
		{
			StoreItemLabelType = p1.StoreItemLabelType;
		}
		if (p1.IsFirstOnSale)
		{
			IsFirstOnSale = p1.IsFirstOnSale;
		}
		if (p1.UISort != 0)
		{
			UISort = p1.UISort;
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
		if (p1.SoldOutShow)
		{
			SoldOutShow = p1.SoldOutShow;
		}
		if (p1.RedMark != StoreRedMarkType.StoreRedMarkType_None)
		{
			RedMark = p1.RedMark;
		}
		if (p1.CanExceedLimit)
		{
			CanExceedLimit = p1.CanExceedLimit;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				StoreID_ = (StoreId)p1.ReadEnum();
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
			case 58u:
				ShowStartTimeStr = string.Intern(p1.ReadString());
				break;
			case 66u:
				ShowEndTimeStr = string.Intern(p1.ReadString());
				break;
			case 74u:
				NewStateEndTimeStr = string.Intern(p1.ReadString());
				break;
			case 80u:
				StoreItemRefreshType_ = (StoreItemRefreshType)p1.ReadEnum();
				break;
			case 88u:
				StoreItemResetParam = p1.ReadInt32();
				break;
			case 96u:
				SellNumMax = p1.ReadInt32();
				break;
			case 104u:
				BatchSellMax = p1.ReadInt32();
				break;
			case 114u:
				if (FirstReward_ == CommonFields.DefaultItemInfos)
				{
					FirstReward_ = CommonFields.TempItemInfos;
					FirstReward_.AddEntriesFrom(p1, _repeated_FirstReward_codec);
					if (FirstReward_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						FirstReward_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					FirstReward_.AddEntriesFrom(p1, _repeated_FirstReward_codec);
				}
				break;
			case 120u:
				CurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 128u:
				FirstPrice = p1.ReadInt32();
				break;
			case 136u:
				DiscountPrice = p1.ReadInt32();
				break;
			case 144u:
				NormalPrice = p1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (IncrementalPrices_ == CommonFields.DefaultInts)
				{
					IncrementalPrices_ = CommonFields.TempInts;
					IncrementalPrices_.AddEntriesFrom(p1, _repeated_IncrementalPrices_codec);
					if (IncrementalPrices_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						IncrementalPrices_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					IncrementalPrices_.AddEntriesFrom(p1, _repeated_IncrementalPrices_codec);
				}
				break;
			case 162u:
				DiscountStartTimeStr = string.Intern(p1.ReadString());
				break;
			case 170u:
				DiscountEndTimeStr = string.Intern(p1.ReadString());
				break;
			case 178u:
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
			case 184u:
				StoreItemLabelType_ = (StoreItemLabelType)p1.ReadEnum();
				break;
			case 192u:
				IsFirstOnSale = p1.ReadBool();
				break;
			case 200u:
				UISort = p1.ReadInt32();
				break;
			case 208u:
				PlayerBuyMinLevel = p1.ReadInt32();
				break;
			case 216u:
				StoreItemShowType_ = (StoreItemShowType)p1.ReadEnum();
				break;
			case 224u:
				StoreItemShowParam1 = p1.ReadInt32();
				break;
			case 232u:
				StoreItemShowParam2 = p1.ReadInt32();
				break;
			case 240u:
				StoreItemUnlockType_ = (StoreItemUnlockType)p1.ReadEnum();
				break;
			case 248u:
				StoreItemUnlockParam1 = p1.ReadInt32();
				break;
			case 256u:
				StoreItemUnlockParam2 = p1.ReadInt32();
				break;
			case 264u:
				SoldOutShow = p1.ReadBool();
				break;
			case 272u:
				RedMark_ = (StoreRedMarkType)p1.ReadEnum();
				break;
			case 280u:
				CanExceedLimit = p1.ReadBool();
				break;
			case 290u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
