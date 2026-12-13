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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFixedStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFixedStoreItemInfo(ConfigDataFixedStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StoreID_ = _1.StoreID_;
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		Count_ = _1.Count_;
		ShowStartTimeStr_ = _1.ShowStartTimeStr_;
		ShowEndTimeStr_ = _1.ShowEndTimeStr_;
		NewStateEndTimeStr_ = _1.NewStateEndTimeStr_;
		StoreItemRefreshType_ = _1.StoreItemRefreshType_;
		StoreItemResetParam_ = _1.StoreItemResetParam_;
		SellNumMax_ = _1.SellNumMax_;
		BatchSellMax_ = _1.BatchSellMax_;
		FirstReward_ = _1.FirstReward_.Clone();
		CurrencyType_ = _1.CurrencyType_;
		FirstPrice_ = _1.FirstPrice_;
		DiscountPrice_ = _1.DiscountPrice_;
		NormalPrice_ = _1.NormalPrice_;
		IncrementalPrices_ = _1.IncrementalPrices_.Clone();
		DiscountStartTimeStr_ = _1.DiscountStartTimeStr_;
		DiscountEndTimeStr_ = _1.DiscountEndTimeStr_;
		NeedItems_ = _1.NeedItems_.Clone();
		StoreItemLabelType_ = _1.StoreItemLabelType_;
		IsFirstOnSale_ = _1.IsFirstOnSale_;
		UISort_ = _1.UISort_;
		PlayerBuyMinLevel_ = _1.PlayerBuyMinLevel_;
		StoreItemShowType_ = _1.StoreItemShowType_;
		StoreItemShowParam1_ = _1.StoreItemShowParam1_;
		StoreItemShowParam2_ = _1.StoreItemShowParam2_;
		StoreItemUnlockType_ = _1.StoreItemUnlockType_;
		StoreItemUnlockParam1_ = _1.StoreItemUnlockParam1_;
		StoreItemUnlockParam2_ = _1.StoreItemUnlockParam2_;
		SoldOutShow_ = _1.SoldOutShow_;
		RedMark_ = _1.RedMark_;
		CanExceedLimit_ = _1.CanExceedLimit_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFixedStoreItemInfo Clone()
	{
		return new ConfigDataFixedStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFixedStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFixedStoreItemInfo _1)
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
		if (ShowStartTimeStr != _1.ShowStartTimeStr)
		{
			return false;
		}
		if (ShowEndTimeStr != _1.ShowEndTimeStr)
		{
			return false;
		}
		if (NewStateEndTimeStr != _1.NewStateEndTimeStr)
		{
			return false;
		}
		if (StoreItemRefreshType != _1.StoreItemRefreshType)
		{
			return false;
		}
		if (StoreItemResetParam != _1.StoreItemResetParam)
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
		if (!FirstReward_.Equals(_1.FirstReward_))
		{
			return false;
		}
		if (CurrencyType != _1.CurrencyType)
		{
			return false;
		}
		if (FirstPrice != _1.FirstPrice)
		{
			return false;
		}
		if (DiscountPrice != _1.DiscountPrice)
		{
			return false;
		}
		if (NormalPrice != _1.NormalPrice)
		{
			return false;
		}
		if (!IncrementalPrices_.Equals(_1.IncrementalPrices_))
		{
			return false;
		}
		if (DiscountStartTimeStr != _1.DiscountStartTimeStr)
		{
			return false;
		}
		if (DiscountEndTimeStr != _1.DiscountEndTimeStr)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (StoreItemLabelType != _1.StoreItemLabelType)
		{
			return false;
		}
		if (IsFirstOnSale != _1.IsFirstOnSale)
		{
			return false;
		}
		if (UISort != _1.UISort)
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
		if (SoldOutShow != _1.SoldOutShow)
		{
			return false;
		}
		if (RedMark != _1.RedMark)
		{
			return false;
		}
		if (CanExceedLimit != _1.CanExceedLimit)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StoreID != StoreId.StoreId_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)StoreID);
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
		if (ShowStartTimeStr.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ShowStartTimeStr);
		}
		if (ShowEndTimeStr.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ShowEndTimeStr);
		}
		if (NewStateEndTimeStr.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NewStateEndTimeStr);
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)StoreItemRefreshType);
		}
		if (StoreItemResetParam != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(StoreItemResetParam);
		}
		if (SellNumMax != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SellNumMax);
		}
		if (BatchSellMax != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(BatchSellMax);
		}
		FirstReward_.WriteTo(_1, _repeated_FirstReward_codec);
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			_1.WriteRawTag(120);
			_1.WriteEnum((int)CurrencyType);
		}
		if (FirstPrice != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(FirstPrice);
		}
		if (DiscountPrice != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(DiscountPrice);
		}
		if (NormalPrice != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(NormalPrice);
		}
		IncrementalPrices_.WriteTo(_1, _repeated_IncrementalPrices_codec);
		if (DiscountStartTimeStr.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(DiscountStartTimeStr);
		}
		if (DiscountEndTimeStr.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(DiscountEndTimeStr);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (StoreItemLabelType != StoreItemLabelType.StoreItemLabelType_None)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteEnum((int)StoreItemLabelType);
		}
		if (IsFirstOnSale)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteBool(IsFirstOnSale);
		}
		if (UISort != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(UISort);
		}
		if (PlayerBuyMinLevel != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(PlayerBuyMinLevel);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteEnum((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt32(StoreItemShowParam2);
		}
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteEnum((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteInt32(StoreItemUnlockParam2);
		}
		if (SoldOutShow)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteBool(SoldOutShow);
		}
		if (RedMark != StoreRedMarkType.StoreRedMarkType_None)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteEnum((int)RedMark);
		}
		if (CanExceedLimit)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteBool(CanExceedLimit);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 2);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataFixedStoreItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StoreID != StoreId.StoreId_None)
		{
			StoreID = _1.StoreID;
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
		if (_1.ShowStartTimeStr.Length != 0)
		{
			ShowStartTimeStr = _1.ShowStartTimeStr;
		}
		if (_1.ShowEndTimeStr.Length != 0)
		{
			ShowEndTimeStr = _1.ShowEndTimeStr;
		}
		if (_1.NewStateEndTimeStr.Length != 0)
		{
			NewStateEndTimeStr = _1.NewStateEndTimeStr;
		}
		if (_1.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			StoreItemRefreshType = _1.StoreItemRefreshType;
		}
		if (_1.StoreItemResetParam != 0)
		{
			StoreItemResetParam = _1.StoreItemResetParam;
		}
		if (_1.SellNumMax != 0)
		{
			SellNumMax = _1.SellNumMax;
		}
		if (_1.BatchSellMax != 0)
		{
			BatchSellMax = _1.BatchSellMax;
		}
		if (FirstReward_ == CommonFields.DefaultItemInfos)
		{
			FirstReward_ = CommonFields.TempItemInfos;
			FirstReward_.Add(_1.FirstReward_);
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
			FirstReward_.Add(_1.FirstReward_);
		}
		if (_1.CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			CurrencyType = _1.CurrencyType;
		}
		if (_1.FirstPrice != 0)
		{
			FirstPrice = _1.FirstPrice;
		}
		if (_1.DiscountPrice != 0)
		{
			DiscountPrice = _1.DiscountPrice;
		}
		if (_1.NormalPrice != 0)
		{
			NormalPrice = _1.NormalPrice;
		}
		if (IncrementalPrices_ == CommonFields.DefaultInts)
		{
			IncrementalPrices_ = CommonFields.TempInts;
			IncrementalPrices_.Add(_1.IncrementalPrices_);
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
			IncrementalPrices_.Add(_1.IncrementalPrices_);
		}
		if (_1.DiscountStartTimeStr.Length != 0)
		{
			DiscountStartTimeStr = _1.DiscountStartTimeStr;
		}
		if (_1.DiscountEndTimeStr.Length != 0)
		{
			DiscountEndTimeStr = _1.DiscountEndTimeStr;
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
		if (_1.StoreItemLabelType != StoreItemLabelType.StoreItemLabelType_None)
		{
			StoreItemLabelType = _1.StoreItemLabelType;
		}
		if (_1.IsFirstOnSale)
		{
			IsFirstOnSale = _1.IsFirstOnSale;
		}
		if (_1.UISort != 0)
		{
			UISort = _1.UISort;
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
		if (_1.SoldOutShow)
		{
			SoldOutShow = _1.SoldOutShow;
		}
		if (_1.RedMark != StoreRedMarkType.StoreRedMarkType_None)
		{
			RedMark = _1.RedMark;
		}
		if (_1.CanExceedLimit)
		{
			CanExceedLimit = _1.CanExceedLimit;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				StoreID_ = (StoreId)_1.ReadEnum();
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
			case 58u:
				ShowStartTimeStr = string.Intern(_1.ReadString());
				break;
			case 66u:
				ShowEndTimeStr = string.Intern(_1.ReadString());
				break;
			case 74u:
				NewStateEndTimeStr = string.Intern(_1.ReadString());
				break;
			case 80u:
				StoreItemRefreshType_ = (StoreItemRefreshType)_1.ReadEnum();
				break;
			case 88u:
				StoreItemResetParam = _1.ReadInt32();
				break;
			case 96u:
				SellNumMax = _1.ReadInt32();
				break;
			case 104u:
				BatchSellMax = _1.ReadInt32();
				break;
			case 114u:
				if (FirstReward_ == CommonFields.DefaultItemInfos)
				{
					FirstReward_ = CommonFields.TempItemInfos;
					FirstReward_.AddEntriesFrom(_1, _repeated_FirstReward_codec);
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
					FirstReward_.AddEntriesFrom(_1, _repeated_FirstReward_codec);
				}
				break;
			case 120u:
				CurrencyType_ = (CurrencyType)_1.ReadEnum();
				break;
			case 128u:
				FirstPrice = _1.ReadInt32();
				break;
			case 136u:
				DiscountPrice = _1.ReadInt32();
				break;
			case 144u:
				NormalPrice = _1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (IncrementalPrices_ == CommonFields.DefaultInts)
				{
					IncrementalPrices_ = CommonFields.TempInts;
					IncrementalPrices_.AddEntriesFrom(_1, _repeated_IncrementalPrices_codec);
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
					IncrementalPrices_.AddEntriesFrom(_1, _repeated_IncrementalPrices_codec);
				}
				break;
			case 162u:
				DiscountStartTimeStr = string.Intern(_1.ReadString());
				break;
			case 170u:
				DiscountEndTimeStr = string.Intern(_1.ReadString());
				break;
			case 178u:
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
			case 184u:
				StoreItemLabelType_ = (StoreItemLabelType)_1.ReadEnum();
				break;
			case 192u:
				IsFirstOnSale = _1.ReadBool();
				break;
			case 200u:
				UISort = _1.ReadInt32();
				break;
			case 208u:
				PlayerBuyMinLevel = _1.ReadInt32();
				break;
			case 216u:
				StoreItemShowType_ = (StoreItemShowType)_1.ReadEnum();
				break;
			case 224u:
				StoreItemShowParam1 = _1.ReadInt32();
				break;
			case 232u:
				StoreItemShowParam2 = _1.ReadInt32();
				break;
			case 240u:
				StoreItemUnlockType_ = (StoreItemUnlockType)_1.ReadEnum();
				break;
			case 248u:
				StoreItemUnlockParam1 = _1.ReadInt32();
				break;
			case 256u:
				StoreItemUnlockParam2 = _1.ReadInt32();
				break;
			case 264u:
				SoldOutShow = _1.ReadBool();
				break;
			case 272u:
				RedMark_ = (StoreRedMarkType)_1.ReadEnum();
				break;
			case 280u:
				CanExceedLimit = _1.ReadBool();
				break;
			case 290u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
