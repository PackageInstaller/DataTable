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

	public const int DisplayGradeFieldNumber = 32;

	private int DisplayGrade_;

	public const int NameStrKeyFieldNumber = 33;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 34;

	private string DescStrKey_ = "";

	public const int NameDescStrKeyFieldNumber = 35;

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
	public int DisplayGrade
	{
		get
		{
			return DisplayGrade_;
		}
		set
		{
			DisplayGrade_ = value;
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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

	public string OOAP => ConfigDataUtils._0024Shb(NameDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGiftStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftStoreItemInfo(ConfigDataGiftStoreItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CommodityID_ = p1.CommodityID_;
		GoodsRegisterId_ = p1.GoodsRegisterId_;
		StoreId_ = p1.StoreId_;
		Price_ = p1.Price_;
		Discount_ = p1.Discount_;
		GiftType_ = p1.GiftType_;
		GiftParams1_ = p1.GiftParams1_;
		GiftParams2_ = p1.GiftParams2_;
		Count_ = p1.Count_;
		MaxCount_ = p1.MaxCount_;
		Reward_ = p1.Reward_.Clone();
		CollectionParam_ = p1.CollectionParam_;
		StoreItemRefreshType_ = p1.StoreItemRefreshType_;
		StoreItemRefreshParam_ = p1.StoreItemRefreshParam_;
		PlayerBuyMinLevel_ = p1.PlayerBuyMinLevel_;
		SpecialRedPoint_ = p1.SpecialRedPoint_;
		StoreItemShowType_ = p1.StoreItemShowType_;
		StoreItemShowParam1_ = p1.StoreItemShowParam1_;
		StoreItemShowParam2_ = p1.StoreItemShowParam2_;
		StoreItemUnlockType_ = p1.StoreItemUnlockType_;
		StoreItemUnlockParam1_ = p1.StoreItemUnlockParam1_;
		StoreItemUnlockParam2_ = p1.StoreItemUnlockParam2_;
		Group_ = p1.Group_;
		Sort_ = p1.Sort_;
		Lable_ = p1.Lable_;
		ShowStartTime_ = p1.ShowStartTime_;
		ShowEndTime_ = p1.ShowEndTime_;
		ShowPreview_ = p1.ShowPreview_;
		BigAdvertisingImage_ = p1.BigAdvertisingImage_;
		DisplayGrade_ = p1.DisplayGrade_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		NameDescStrKey_ = p1.NameDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftStoreItemInfo Clone()
	{
		return new ConfigDataGiftStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGiftStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGiftStoreItemInfo p1)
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
		if (CommodityID != p1.CommodityID)
		{
			return false;
		}
		if (GoodsRegisterId != p1.GoodsRegisterId)
		{
			return false;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Price, p1.Price))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Discount, p1.Discount))
		{
			return false;
		}
		if (GiftType != p1.GiftType)
		{
			return false;
		}
		if (GiftParams1 != p1.GiftParams1)
		{
			return false;
		}
		if (GiftParams2 != p1.GiftParams2)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (MaxCount != p1.MaxCount)
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
		{
			return false;
		}
		if (CollectionParam != p1.CollectionParam)
		{
			return false;
		}
		if (StoreItemRefreshType != p1.StoreItemRefreshType)
		{
			return false;
		}
		if (StoreItemRefreshParam != p1.StoreItemRefreshParam)
		{
			return false;
		}
		if (PlayerBuyMinLevel != p1.PlayerBuyMinLevel)
		{
			return false;
		}
		if (SpecialRedPoint != p1.SpecialRedPoint)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (Sort != p1.Sort)
		{
			return false;
		}
		if (Lable != p1.Lable)
		{
			return false;
		}
		if (ShowStartTime != p1.ShowStartTime)
		{
			return false;
		}
		if (ShowEndTime != p1.ShowEndTime)
		{
			return false;
		}
		if (ShowPreview != p1.ShowPreview)
		{
			return false;
		}
		if (BigAdvertisingImage != p1.BigAdvertisingImage)
		{
			return false;
		}
		if (DisplayGrade != p1.DisplayGrade)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (NameDescStrKey != p1.NameDescStrKey)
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
		if (DisplayGrade != 0)
		{
			num ^= DisplayGrade.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CommodityID.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(CommodityID);
		}
		if (GoodsRegisterId.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(GoodsRegisterId);
		}
		if (StoreId != StoreId.StoreId_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)StoreId);
		}
		if (Price != 0.0)
		{
			p1.WriteRawTag(49);
			p1.WriteDouble(Price);
		}
		if (Discount != 0.0)
		{
			p1.WriteRawTag(57);
			p1.WriteDouble(Discount);
		}
		if (GiftType != GiftType.GiftType_Unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)GiftType);
		}
		if (GiftParams1 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(GiftParams1);
		}
		if (GiftParams2 != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(GiftParams2);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Count);
		}
		if (MaxCount != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(MaxCount);
		}
		Reward_.WriteTo(p1, _repeated_Reward_codec);
		if (CollectionParam != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(CollectionParam);
		}
		if (StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			p1.WriteRawTag(120);
			p1.WriteEnum((int)StoreItemRefreshType);
		}
		if (StoreItemRefreshParam != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(StoreItemRefreshParam);
		}
		if (PlayerBuyMinLevel != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(PlayerBuyMinLevel);
		}
		if (SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_Unknow)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteEnum((int)SpecialRedPoint);
		}
		if (StoreItemShowType != StoreItemShowType.StoreItemShowType_None)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteEnum((int)StoreItemShowType);
		}
		if (StoreItemShowParam1 != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(StoreItemShowParam1);
		}
		if (StoreItemShowParam2 != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(StoreItemShowParam2);
		}
		if (StoreItemUnlockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteEnum((int)StoreItemUnlockType);
		}
		if (StoreItemUnlockParam1 != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(StoreItemUnlockParam1);
		}
		if (StoreItemUnlockParam2 != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(StoreItemUnlockParam2);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(Group);
		}
		if (Sort != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(Sort);
		}
		if (Lable != LabelType.LabelType_None)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteEnum((int)Lable);
		}
		if (ShowStartTime.Length != 0)
		{
			p1.WriteRawTag(226, 1);
			p1.WriteString(ShowStartTime);
		}
		if (ShowEndTime.Length != 0)
		{
			p1.WriteRawTag(234, 1);
			p1.WriteString(ShowEndTime);
		}
		if (ShowPreview != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(ShowPreview);
		}
		if (BigAdvertisingImage.Length != 0)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteString(BigAdvertisingImage);
		}
		if (DisplayGrade != 0)
		{
			p1.WriteRawTag(128, 2);
			p1.WriteInt32(DisplayGrade);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 2);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 2);
			p1.WriteString(DescStrKey);
		}
		if (NameDescStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 2);
			p1.WriteString(NameDescStrKey);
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
		if (DisplayGrade != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DisplayGrade);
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
	public void MergeFrom(ConfigDataGiftStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CommodityID.Length != 0)
		{
			CommodityID = p1.CommodityID;
		}
		if (p1.GoodsRegisterId.Length != 0)
		{
			GoodsRegisterId = p1.GoodsRegisterId;
		}
		if (p1.StoreId != StoreId.StoreId_None)
		{
			StoreId = p1.StoreId;
		}
		if (p1.Price != 0.0)
		{
			Price = p1.Price;
		}
		if (p1.Discount != 0.0)
		{
			Discount = p1.Discount;
		}
		if (p1.GiftType != GiftType.GiftType_Unknow)
		{
			GiftType = p1.GiftType;
		}
		if (p1.GiftParams1 != 0)
		{
			GiftParams1 = p1.GiftParams1;
		}
		if (p1.GiftParams2 != 0)
		{
			GiftParams2 = p1.GiftParams2;
		}
		if (p1.Count != 0)
		{
			Count = p1.Count;
		}
		if (p1.MaxCount != 0)
		{
			MaxCount = p1.MaxCount;
		}
		if (Reward_ == CommonFields.DefaultItemInfos)
		{
			Reward_ = CommonFields.TempItemInfos;
			Reward_.Add(p1.Reward_);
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
			Reward_.Add(p1.Reward_);
		}
		if (p1.CollectionParam != 0)
		{
			CollectionParam = p1.CollectionParam;
		}
		if (p1.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Unknow)
		{
			StoreItemRefreshType = p1.StoreItemRefreshType;
		}
		if (p1.StoreItemRefreshParam != 0)
		{
			StoreItemRefreshParam = p1.StoreItemRefreshParam;
		}
		if (p1.PlayerBuyMinLevel != 0)
		{
			PlayerBuyMinLevel = p1.PlayerBuyMinLevel;
		}
		if (p1.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_Unknow)
		{
			SpecialRedPoint = p1.SpecialRedPoint;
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
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.Sort != 0)
		{
			Sort = p1.Sort;
		}
		if (p1.Lable != LabelType.LabelType_None)
		{
			Lable = p1.Lable;
		}
		if (p1.ShowStartTime.Length != 0)
		{
			ShowStartTime = p1.ShowStartTime;
		}
		if (p1.ShowEndTime.Length != 0)
		{
			ShowEndTime = p1.ShowEndTime;
		}
		if (p1.ShowPreview != 0)
		{
			ShowPreview = p1.ShowPreview;
		}
		if (p1.BigAdvertisingImage.Length != 0)
		{
			BigAdvertisingImage = p1.BigAdvertisingImage;
		}
		if (p1.DisplayGrade != 0)
		{
			DisplayGrade = p1.DisplayGrade;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = p1.NameDescStrKey;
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
			case 26u:
				CommodityID = string.Intern(p1.ReadString());
				break;
			case 34u:
				GoodsRegisterId = string.Intern(p1.ReadString());
				break;
			case 40u:
				StoreId_ = (StoreId)p1.ReadEnum();
				break;
			case 49u:
				Price = p1.ReadDouble();
				break;
			case 57u:
				Discount = p1.ReadDouble();
				break;
			case 64u:
				GiftType_ = (GiftType)p1.ReadEnum();
				break;
			case 72u:
				GiftParams1 = p1.ReadInt32();
				break;
			case 80u:
				GiftParams2 = p1.ReadInt32();
				break;
			case 88u:
				Count = p1.ReadInt32();
				break;
			case 96u:
				MaxCount = p1.ReadInt32();
				break;
			case 106u:
				if (Reward_ == CommonFields.DefaultItemInfos)
				{
					Reward_ = CommonFields.TempItemInfos;
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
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
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				}
				break;
			case 112u:
				CollectionParam = p1.ReadInt32();
				break;
			case 120u:
				StoreItemRefreshType_ = (StoreItemRefreshType)p1.ReadEnum();
				break;
			case 128u:
				StoreItemRefreshParam = p1.ReadInt32();
				break;
			case 136u:
				PlayerBuyMinLevel = p1.ReadInt32();
				break;
			case 144u:
				SpecialRedPoint_ = (SpecialRedPointType)p1.ReadEnum();
				break;
			case 152u:
				StoreItemShowType_ = (StoreItemShowType)p1.ReadEnum();
				break;
			case 160u:
				StoreItemShowParam1 = p1.ReadInt32();
				break;
			case 168u:
				StoreItemShowParam2 = p1.ReadInt32();
				break;
			case 176u:
				StoreItemUnlockType_ = (StoreItemUnlockType)p1.ReadEnum();
				break;
			case 184u:
				StoreItemUnlockParam1 = p1.ReadInt32();
				break;
			case 192u:
				StoreItemUnlockParam2 = p1.ReadInt32();
				break;
			case 200u:
				Group = p1.ReadInt32();
				break;
			case 208u:
				Sort = p1.ReadInt32();
				break;
			case 216u:
				Lable_ = (LabelType)p1.ReadEnum();
				break;
			case 226u:
				ShowStartTime = string.Intern(p1.ReadString());
				break;
			case 234u:
				ShowEndTime = string.Intern(p1.ReadString());
				break;
			case 240u:
				ShowPreview = p1.ReadInt32();
				break;
			case 250u:
				BigAdvertisingImage = string.Intern(p1.ReadString());
				break;
			case 256u:
				DisplayGrade = p1.ReadInt32();
				break;
			case 266u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 274u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 282u:
				NameDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
