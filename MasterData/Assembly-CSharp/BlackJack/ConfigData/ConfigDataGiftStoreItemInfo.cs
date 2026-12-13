using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGiftStoreItemInfo : IMessage<ConfigDataGiftStoreItemInfo>, IMessage, IEquatable<ConfigDataGiftStoreItemInfo>, IDeepCloneable<ConfigDataGiftStoreItemInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public DateTime ShowStartDateTime;

	public DateTime ShowEndDateTime;

	public int SubGroup;

	private static readonly MessageParser<ConfigDataGiftStoreItemInfo> _parser = new MessageParser<ConfigDataGiftStoreItemInfo>(() => new ConfigDataGiftStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CommodityIDFieldNumber = 3;

	private string CommodityID_ = "";

	public const int GoodsRegisterIdFieldNumber = 4;

	private string GoodsRegisterId_ = "";

	public const int StoreIdFieldNumber = 5;

	private StoreId StoreId_;

	public const int PriceFieldNumber = 6;

	private double Price_;

	public const int DiscountFieldNumber = 7;

	private double Discount_;

	public const int GiftTypeFieldNumber = 8;

	private GiftType GiftType_;

	public const int GiftParams1FieldNumber = 9;

	private int GiftParams1_;

	public const int GiftParams2FieldNumber = 10;

	private int GiftParams2_;

	public const int CountFieldNumber = 11;

	private int Count_;

	public const int MaxCountFieldNumber = 12;

	private int MaxCount_;

	public const int RewardFieldNumber = 13;

	private static readonly FieldCodec<ItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(106u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Reward_ = CommonFields.DefaultItemInfos;

	public const int CollectionParamFieldNumber = 14;

	private int CollectionParam_;

	public const int StoreItemRefreshTypeFieldNumber = 15;

	private StoreItemRefreshType StoreItemRefreshType_;

	public const int StoreItemRefreshParamFieldNumber = 16;

	private int StoreItemRefreshParam_;

	public const int PlayerBuyMinLevelFieldNumber = 17;

	private int PlayerBuyMinLevel_;

	public const int SpecialRedPointFieldNumber = 18;

	private SpecialRedPointType SpecialRedPoint_;

	public const int StoreItemShowTypeFieldNumber = 19;

	private StoreItemShowType StoreItemShowType_;

	public const int StoreItemShowParam1FieldNumber = 20;

	private int StoreItemShowParam1_;

	public const int StoreItemShowParam2FieldNumber = 21;

	private int StoreItemShowParam2_;

	public const int StoreItemUnlockTypeFieldNumber = 22;

	private StoreItemUnlockType StoreItemUnlockType_;

	public const int StoreItemUnlockParam1FieldNumber = 23;

	private int StoreItemUnlockParam1_;

	public const int StoreItemUnlockParam2FieldNumber = 24;

	private int StoreItemUnlockParam2_;

	public const int GroupFieldNumber = 25;

	private int Group_;

	public const int SortFieldNumber = 26;

	private int Sort_;

	public const int LableFieldNumber = 27;

	private LabelType Lable_;

	public const int ShowStartTimeFieldNumber = 28;

	private string ShowStartTime_ = "";

	public const int ShowEndTimeFieldNumber = 29;

	private string ShowEndTime_ = "";

	public const int ShowPreviewFieldNumber = 30;

	private int ShowPreview_;

	public const int BigAdvertisingImageFieldNumber = 31;

	private string BigAdvertisingImage_ = "";

	public const int NameStrKeyFieldNumber = 32;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 33;

	private string DescStrKey_ = "";

	public const int NameDescStrKeyFieldNumber = 34;

	private string NameDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGiftStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGiftStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CommodityID
	{
		get
		{
			return CommodityID_;
		}
		set
		{
			CommodityID_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GoodsRegisterId
	{
		get
		{
			return GoodsRegisterId_;
		}
		set
		{
			GoodsRegisterId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public StoreId StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public double Price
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
	public double Discount
	{
		get
		{
			return Discount_;
		}
		set
		{
			Discount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftType GiftType
	{
		get
		{
			return GiftType_;
		}
		set
		{
			GiftType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftParams1
	{
		get
		{
			return GiftParams1_;
		}
		set
		{
			GiftParams1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftParams2
	{
		get
		{
			return GiftParams2_;
		}
		set
		{
			GiftParams2_ = value;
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
	public int MaxCount
	{
		get
		{
			return MaxCount_;
		}
		set
		{
			MaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public int CollectionParam
	{
		get
		{
			return CollectionParam_;
		}
		set
		{
			CollectionParam_ = value;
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
	public int StoreItemRefreshParam
	{
		get
		{
			return StoreItemRefreshParam_;
		}
		set
		{
			StoreItemRefreshParam_ = value;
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
	public SpecialRedPointType SpecialRedPoint
	{
		get
		{
			return SpecialRedPoint_;
		}
		set
		{
			SpecialRedPoint_ = value;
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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LabelType Lable
	{
		get
		{
			return Lable_;
		}
		set
		{
			Lable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ShowStartTime
	{
		get
		{
			return ShowStartTime_;
		}
		set
		{
			ShowStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ShowEndTime
	{
		get
		{
			return ShowEndTime_;
		}
		set
		{
			ShowEndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ShowPreview
	{
		get
		{
			return ShowPreview_;
		}
		set
		{
			ShowPreview_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BigAdvertisingImage
	{
		get
		{
			return BigAdvertisingImage_;
		}
		set
		{
			BigAdvertisingImage_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public string NameDescStrKey
	{
		get
		{
			return NameDescStrKey_;
		}
		set
		{
			NameDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string OOAP => ConfigDataUtils._0024MGb(NameDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGiftStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftStoreItemInfo(ConfigDataGiftStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CommodityID_ = _1.CommodityID_;
		GoodsRegisterId_ = _1.GoodsRegisterId_;
		StoreId_ = _1.StoreId_;
		Price_ = _1.Price_;
		Discount_ = _1.Discount_;
		GiftType_ = _1.GiftType_;
		GiftParams1_ = _1.GiftParams1_;
		GiftParams2_ = _1.GiftParams2_;
		Count_ = _1.Count_;
		MaxCount_ = _1.MaxCount_;
		Reward_ = _1.Reward_.Clone();
		CollectionParam_ = _1.CollectionParam_;
		StoreItemRefreshType_ = _1.StoreItemRefreshType_;
		StoreItemRefreshParam_ = _1.StoreItemRefreshParam_;
		PlayerBuyMinLevel_ = _1.PlayerBuyMinLevel_;
		SpecialRedPoint_ = _1.SpecialRedPoint_;
		StoreItemShowType_ = _1.StoreItemShowType_;
		StoreItemShowParam1_ = _1.StoreItemShowParam1_;
		StoreItemShowParam2_ = _1.StoreItemShowParam2_;
		StoreItemUnlockType_ = _1.StoreItemUnlockType_;
		StoreItemUnlockParam1_ = _1.StoreItemUnlockParam1_;
		StoreItemUnlockParam2_ = _1.StoreItemUnlockParam2_;
		Group_ = _1.Group_;
		Sort_ = _1.Sort_;
		Lable_ = _1.Lable_;
		ShowStartTime_ = _1.ShowStartTime_;
		ShowEndTime_ = _1.ShowEndTime_;
		ShowPreview_ = _1.ShowPreview_;
		BigAdvertisingImage_ = _1.BigAdvertisingImage_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		NameDescStrKey_ = _1.NameDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftStoreItemInfo Clone()
	{
		return new ConfigDataGiftStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGiftStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGiftStoreItemInfo _1)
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
		if (CommodityID != _1.CommodityID)
		{
			return false;
		}
		if (GoodsRegisterId != _1.GoodsRegisterId)
		{
			return false;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Price, _1.Price))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Discount, _1.Discount))
		{
			return false;
		}
		if (GiftType != _1.GiftType)
		{
			return false;
		}
		if (GiftParams1 != _1.GiftParams1)
		{
			return false;
		}
		if (GiftParams2 != _1.GiftParams2)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (MaxCount != _1.MaxCount)
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (CollectionParam != _1.CollectionParam)
		{
			return false;
		}
		if (StoreItemRefreshType != _1.StoreItemRefreshType)
		{
			return false;
		}
		if (StoreItemRefreshParam != _1.StoreItemRefreshParam)
		{
			return false;
		}
		if (PlayerBuyMinLevel != _1.PlayerBuyMinLevel)
		{
			return false;
		}
		if (SpecialRedPoint != _1.SpecialRedPoint)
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
		if (Group != _1.Group)
		{
			return false;
		}
		if (Sort != _1.Sort)
		{
			return false;
		}
		if (Lable != _1.Lable)
		{
			return false;
		}
		if (ShowStartTime != _1.ShowStartTime)
		{
			return false;
		}
		if (ShowEndTime != _1.ShowEndTime)
		{
			return false;
		}
		if (ShowPreview != _1.ShowPreview)
		{
			return false;
		}
		if (BigAdvertisingImage != _1.BigAdvertisingImage)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (NameDescStrKey != _1.NameDescStrKey)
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
		if (CommodityID.Length != 0)
		{
			num ^= CommodityID.GetHashCode();
		}
		if (GoodsRegisterId.Length != 0)
		{
			num ^= GoodsRegisterId.GetHashCode();
		}
		if (StoreId != StoreId.StoreId_None)
		{
			num ^= StoreId.GetHashCode();
		}
		if (Price != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Price);
		}
		if (Discount != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Discount);
		}
		if (GiftType != GiftType.GiftType_Unknow)
		{
			num ^= GiftType.GetHashCode();
		}
		if (GiftParams1 != 0)
		{
			num ^= GiftParams1.GetHashCode();
		}
		if (GiftParams2 != 0)
		{
			num ^= GiftParams2.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
		if (CollectionParam != 0)
		{
			num ^= CollectionParam.GetHashCode();
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			num ^= StoreItemRefreshType.GetHashCode();
		}
		if (StoreItemRefreshParam != 0)
		{
			num ^= StoreItemRefreshParam.GetHashCode();
		}
		if (PlayerBuyMinLevel != 0)
		{
			num ^= PlayerBuyMinLevel.GetHashCode();
		}
		if (SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_Unknow)
		{
			num ^= SpecialRedPoint.GetHashCode();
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (Lable != LabelType.LabelType_None)
		{
			num ^= Lable.GetHashCode();
		}
		if (ShowStartTime.Length != 0)
		{
			num ^= ShowStartTime.GetHashCode();
		}
		if (ShowEndTime.Length != 0)
		{
			num ^= ShowEndTime.GetHashCode();
		}
		if (ShowPreview != 0)
		{
			num ^= ShowPreview.GetHashCode();
		}
		if (BigAdvertisingImage.Length != 0)
		{
			num ^= BigAdvertisingImage.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (NameDescStrKey.Length != 0)
		{
			num ^= NameDescStrKey.GetHashCode();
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
		if (CommodityID.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(CommodityID);
		}
		if (GoodsRegisterId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(GoodsRegisterId);
		}
		if (StoreId != StoreId.StoreId_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)StoreId);
		}
		if (Price != 0.0)
		{
			_1.WriteRawTag(49);
			_1.WriteDouble(Price);
		}
		if (Discount != 0.0)
		{
			_1.WriteRawTag(57);
			_1.WriteDouble(Discount);
		}
		if (GiftType != GiftType.GiftType_Unknow)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)GiftType);
		}
		if (GiftParams1 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(GiftParams1);
		}
		if (GiftParams2 != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(GiftParams2);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Count);
		}
		if (MaxCount != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(MaxCount);
		}
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		if (CollectionParam != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CollectionParam);
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			_1.WriteRawTag(120);
			_1.WriteEnum((int)StoreItemRefreshType);
		}
		if (StoreItemRefreshParam != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(StoreItemRefreshParam);
		}
		if (PlayerBuyMinLevel != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(PlayerBuyMinLevel);
		}
		if (SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_Unknow)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteEnum((int)SpecialRedPoint);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteEnum((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(StoreItemShowParam2);
		}
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteEnum((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(StoreItemUnlockParam2);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(Group);
		}
		if (Sort != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(Sort);
		}
		if (Lable != LabelType.LabelType_None)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteEnum((int)Lable);
		}
		if (ShowStartTime.Length != 0)
		{
			_1.WriteRawTag(226, 1);
			_1.WriteString(ShowStartTime);
		}
		if (ShowEndTime.Length != 0)
		{
			_1.WriteRawTag(234, 1);
			_1.WriteString(ShowEndTime);
		}
		if (ShowPreview != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(ShowPreview);
		}
		if (BigAdvertisingImage.Length != 0)
		{
			_1.WriteRawTag(250, 1);
			_1.WriteString(BigAdvertisingImage);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 2);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 2);
			_1.WriteString(DescStrKey);
		}
		if (NameDescStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 2);
			_1.WriteString(NameDescStrKey);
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
		if (CommodityID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CommodityID);
		}
		if (GoodsRegisterId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GoodsRegisterId);
		}
		if (StoreId != StoreId.StoreId_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreId);
		}
		if (Price != 0.0)
		{
			num += 9;
		}
		if (Discount != 0.0)
		{
			num += 9;
		}
		if (GiftType != GiftType.GiftType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiftType);
		}
		if (GiftParams1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftParams1);
		}
		if (GiftParams2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftParams2);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (CollectionParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CollectionParam);
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreItemRefreshType);
		}
		if (StoreItemRefreshParam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreItemRefreshParam);
		}
		if (PlayerBuyMinLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayerBuyMinLevel);
		}
		if (SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)SpecialRedPoint);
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
		if (Group != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (Sort != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (Lable != LabelType.LabelType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)Lable);
		}
		if (ShowStartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ShowStartTime);
		}
		if (ShowEndTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ShowEndTime);
		}
		if (ShowPreview != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShowPreview);
		}
		if (BigAdvertisingImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BigAdvertisingImage);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (NameDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGiftStoreItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CommodityID.Length != 0)
		{
			CommodityID = _1.CommodityID;
		}
		if (_1.GoodsRegisterId.Length != 0)
		{
			GoodsRegisterId = _1.GoodsRegisterId;
		}
		if (_1.StoreId != StoreId.StoreId_None)
		{
			StoreId = _1.StoreId;
		}
		if (_1.Price != 0.0)
		{
			Price = _1.Price;
		}
		if (_1.Discount != 0.0)
		{
			Discount = _1.Discount;
		}
		if (_1.GiftType != GiftType.GiftType_Unknow)
		{
			GiftType = _1.GiftType;
		}
		if (_1.GiftParams1 != 0)
		{
			GiftParams1 = _1.GiftParams1;
		}
		if (_1.GiftParams2 != 0)
		{
			GiftParams2 = _1.GiftParams2;
		}
		if (_1.Count != 0)
		{
			Count = _1.Count;
		}
		if (_1.MaxCount != 0)
		{
			MaxCount = _1.MaxCount;
		}
		if (Reward_ == CommonFields.DefaultItemInfos)
		{
			Reward_ = CommonFields.TempItemInfos;
			Reward_.Add(_1.Reward_);
			if (Reward_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Reward_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Reward_.Add(_1.Reward_);
		}
		if (_1.CollectionParam != 0)
		{
			CollectionParam = _1.CollectionParam;
		}
		if (_1.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			StoreItemRefreshType = _1.StoreItemRefreshType;
		}
		if (_1.StoreItemRefreshParam != 0)
		{
			StoreItemRefreshParam = _1.StoreItemRefreshParam;
		}
		if (_1.PlayerBuyMinLevel != 0)
		{
			PlayerBuyMinLevel = _1.PlayerBuyMinLevel;
		}
		if (_1.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_Unknow)
		{
			SpecialRedPoint = _1.SpecialRedPoint;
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
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (_1.Sort != 0)
		{
			Sort = _1.Sort;
		}
		if (_1.Lable != LabelType.LabelType_None)
		{
			Lable = _1.Lable;
		}
		if (_1.ShowStartTime.Length != 0)
		{
			ShowStartTime = _1.ShowStartTime;
		}
		if (_1.ShowEndTime.Length != 0)
		{
			ShowEndTime = _1.ShowEndTime;
		}
		if (_1.ShowPreview != 0)
		{
			ShowPreview = _1.ShowPreview;
		}
		if (_1.BigAdvertisingImage.Length != 0)
		{
			BigAdvertisingImage = _1.BigAdvertisingImage;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = _1.NameDescStrKey;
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
			case 26u:
				CommodityID = string.Intern(_1.ReadString());
				break;
			case 34u:
				GoodsRegisterId = string.Intern(_1.ReadString());
				break;
			case 40u:
				StoreId_ = (StoreId)_1.ReadEnum();
				break;
			case 49u:
				Price = _1.ReadDouble();
				break;
			case 57u:
				Discount = _1.ReadDouble();
				break;
			case 64u:
				GiftType_ = (GiftType)_1.ReadEnum();
				break;
			case 72u:
				GiftParams1 = _1.ReadInt32();
				break;
			case 80u:
				GiftParams2 = _1.ReadInt32();
				break;
			case 88u:
				Count = _1.ReadInt32();
				break;
			case 96u:
				MaxCount = _1.ReadInt32();
				break;
			case 106u:
				if (Reward_ == CommonFields.DefaultItemInfos)
				{
					Reward_ = CommonFields.TempItemInfos;
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
					if (Reward_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Reward_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				}
				break;
			case 112u:
				CollectionParam = _1.ReadInt32();
				break;
			case 120u:
				StoreItemRefreshType_ = (StoreItemRefreshType)_1.ReadEnum();
				break;
			case 128u:
				StoreItemRefreshParam = _1.ReadInt32();
				break;
			case 136u:
				PlayerBuyMinLevel = _1.ReadInt32();
				break;
			case 144u:
				SpecialRedPoint_ = (SpecialRedPointType)_1.ReadEnum();
				break;
			case 152u:
				StoreItemShowType_ = (StoreItemShowType)_1.ReadEnum();
				break;
			case 160u:
				StoreItemShowParam1 = _1.ReadInt32();
				break;
			case 168u:
				StoreItemShowParam2 = _1.ReadInt32();
				break;
			case 176u:
				StoreItemUnlockType_ = (StoreItemUnlockType)_1.ReadEnum();
				break;
			case 184u:
				StoreItemUnlockParam1 = _1.ReadInt32();
				break;
			case 192u:
				StoreItemUnlockParam2 = _1.ReadInt32();
				break;
			case 200u:
				Group = _1.ReadInt32();
				break;
			case 208u:
				Sort = _1.ReadInt32();
				break;
			case 216u:
				Lable_ = (LabelType)_1.ReadEnum();
				break;
			case 226u:
				ShowStartTime = string.Intern(_1.ReadString());
				break;
			case 234u:
				ShowEndTime = string.Intern(_1.ReadString());
				break;
			case 240u:
				ShowPreview = _1.ReadInt32();
				break;
			case 250u:
				BigAdvertisingImage = string.Intern(_1.ReadString());
				break;
			case 258u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 266u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 274u:
				NameDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
