using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardPoolInfo : IMessage<ConfigDataCardPoolInfo>, IMessage, IEquatable<ConfigDataCardPoolInfo>, IDeepCloneable<ConfigDataCardPoolInfo>
{
	public static readonly int s_guaranteeSpCardGuaranteeTimesId = 9999;

	public static readonly int s_guaranteeSpGuaranteeTimes = 100;

	public static bool AllHasInit = false;

	public bool HasInit;

	public List<ConfigDataSelectTimesExchangeInfo> ExchangeDataList = new List<ConfigDataSelectTimesExchangeInfo>();

	public List<ConfigDataCardPoolExchangeInfo> ExchangeCfgList = new List<ConfigDataCardPoolExchangeInfo>();

	public Dictionary<int, ConfigDataCardPoolGroupInfo> GroupInfos = new Dictionary<int, ConfigDataCardPoolGroupInfo>();

	public List<ConfigDataCardPoolExchangeNewInfo> ExchangeCfgNew = new List<ConfigDataCardPoolExchangeNewInfo>();

	public ConfigDataCardPoolInfo CustomActiveSourcePoolConfig;

	private static readonly MessageParser<ConfigDataCardPoolInfo> _parser = new MessageParser<ConfigDataCardPoolInfo>(() => new ConfigDataCardPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PoolTypeFieldNumber = 3;

	private CardPoolType PoolType_;

	public const int PoolUpTypeFieldNumber = 4;

	private CardPoolUpType PoolUpType_;

	public const int SpecialTagStateFieldNumber = 5;

	private string SpecialTagState_ = "";

	public const int IsCustomFieldNumber = 6;

	private bool IsCustom_;

	public const int CustomCountFieldNumber = 7;

	private int CustomCount_;

	public const int CustomResetTimesFieldNumber = 8;

	private int CustomResetTimes_;

	public const int CustomCandidateCardIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_CustomCandidateCardIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> CustomCandidateCardIds_ = CommonFields.DefaultInts;

	public const int CustomSelectCountForActivePoolFieldNumber = 10;

	private int CustomSelectCountForActivePool_;

	public const int CustomActivePoolFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_CustomActivePool_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> CustomActivePool_ = CommonFields.DefaultInts;

	public const int GuaranteeRateGroupIdFieldNumber = 12;

	private int GuaranteeRateGroupId_;

	public const int IsGuaranteeFieldNumber = 13;

	private bool IsGuarantee_;

	public const int TicketFieldNumber = 14;

	private int Ticket_;

	public const int TicketPriceFieldNumber = 15;

	private int TicketPrice_;

	public const int GroupsFieldNumber = 16;

	private static readonly FieldCodec<IntPair> _repeated_Groups_codec = FieldCodec.ForMessage(130u, IntPair.Parser);

	private RepeatedField<IntPair> Groups_ = CommonFields.DefaultIntPairs;

	public const int SortIdFieldNumber = 17;

	private int SortId_;

	public const int StartTimeStrFieldNumber = 18;

	private string StartTimeStr_ = "";

	public const int EndTimeStrFieldNumber = 19;

	private string EndTimeStr_ = "";

	public const int DailyFirstFreeFieldNumber = 20;

	private bool DailyFirstFree_;

	public const int SingleSelectTimesMaxFieldNumber = 21;

	private int SingleSelectTimesMax_;

	public const int TenSelectTimesMaxFieldNumber = 22;

	private int TenSelectTimesMax_;

	public const int GuaranteeGroupIDFieldNumber = 23;

	private int GuaranteeGroupID_;

	public const int CardGuaranteeTimesIdFieldNumber = 24;

	private int CardGuaranteeTimesId_;

	public const int AdsImageFieldNumber = 25;

	private string AdsImage_ = "";

	public const int AdsVideoFieldNumber = 26;

	private string AdsVideo_ = "";

	public const int HeroPreviewFieldNumber = 27;

	private static readonly FieldCodec<int> _repeated_HeroPreview_codec = FieldCodec.ForInt32(218u);

	private RepeatedField<int> HeroPreview_ = CommonFields.DefaultInts;

	public const int SelectCardPreviewFieldNumber = 28;

	private static readonly FieldCodec<ItemInfo> _repeated_SelectCardPreview_codec = FieldCodec.ForMessage(226u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> SelectCardPreview_ = CommonFields.DefaultItemInfos;

	public const int AdsPreviewFieldNumber = 29;

	private static readonly FieldCodec<int> _repeated_AdsPreview_codec = FieldCodec.ForInt32(234u);

	private RepeatedField<int> AdsPreview_ = CommonFields.DefaultInts;

	public const int ToggleClickImageFieldNumber = 30;

	private string ToggleClickImage_ = "";

	public const int ToggleUnClickImageFieldNumber = 31;

	private string ToggleUnClickImage_ = "";

	public const int StateDescFieldNumber = 32;

	private string StateDesc_ = "";

	public const int ChooseTitleStateFieldNumber = 33;

	private string ChooseTitleState_ = "";

	public const int WishPoolTitleFieldNumber = 34;

	private string WishPoolTitle_ = "";

	public const int WishPoolBGImgFieldNumber = 35;

	private string WishPoolBGImg_ = "";

	public const int BannerPrefabFieldNumber = 36;

	private string BannerPrefab_ = "";

	public const int WishSelectPanelPrefabFieldNumber = 37;

	private string WishSelectPanelPrefab_ = "";

	public const int BannerVideoPrefabFieldNumber = 38;

	private string BannerVideoPrefab_ = "";

	public const int BannerImageLeftFieldNumber = 39;

	private string BannerImageLeft_ = "";

	public const int BannerImageRightFieldNumber = 40;

	private string BannerImageRight_ = "";

	public const int IsOnceFieldNumber = 41;

	private bool IsOnce_;

	public const int SelectMaxStarUpCharacterExtraDropIdFieldNumber = 42;

	private int SelectMaxStarUpCharacterExtraDropId_;

	public const int PresentDropIdFieldNumber = 43;

	private int PresentDropId_;

	public const int PresentShareGroupIdFieldNumber = 44;

	private int PresentShareGroupId_;

	public const int UpHeroExtraDropIdFieldNumber = 45;

	private int UpHeroExtraDropId_;

	public const int ComHeroExtraDropIdFieldNumber = 46;

	private int ComHeroExtraDropId_;

	public const int UnLockConditionFieldNumber = 47;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnLockCondition_codec = FieldCodec.ForMessage(378u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnLockCondition_ = CommonFields.DefaultConditionInfos;

	public const int DurationFieldNumber = 48;

	private int Duration_;

	public const int SpecialTicketsFieldNumber = 49;

	private static readonly FieldCodec<SpecialTicketInfo> _repeated_SpecialTickets_codec = FieldCodec.ForMessage(394u, SpecialTicketInfo.Parser);

	private RepeatedField<SpecialTicketInfo> SpecialTickets_ = CommonFields.DefaultSpecialTicketInfos;

	public const int DisableRecommendCombineFieldNumber = 50;

	private bool DisableRecommendCombine_;

	public const int NeedManualUnlockFieldNumber = 51;

	private bool NeedManualUnlock_;

	public const int CollectionFieldNumber = 52;

	private int Collection_;

	public const int TeXuanFengLiGroupIdFieldNumber = 53;

	private int TeXuanFengLiGroupId_;

	public const int TeXuanFengLiTriggerTimesFieldNumber = 54;

	private int TeXuanFengLiTriggerTimes_;

	public const int TeXuanFengLiIdFieldNumber = 55;

	private int TeXuanFengLiId_;

	public const int NameStrKeyFieldNumber = 56;

	private string NameStrKey_ = "";

	public const int DetailDescStrKeyFieldNumber = 57;

	private string DetailDescStrKey_ = "";

	public const int CardPoolDescExtraTipStrKeyFieldNumber = 58;

	private string CardPoolDescExtraTipStrKey_ = "";

	public const int CollectionDescTIpStrKeyFieldNumber = 59;

	private string CollectionDescTIpStrKey_ = "";

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CardPoolType PoolType
	{
		get
		{
			return PoolType_;
		}
		set
		{
			PoolType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CardPoolUpType PoolUpType
	{
		get
		{
			return PoolUpType_;
		}
		set
		{
			PoolUpType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SpecialTagState
	{
		get
		{
			return SpecialTagState_;
		}
		set
		{
			SpecialTagState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsCustom
	{
		get
		{
			return IsCustom_;
		}
		set
		{
			IsCustom_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CustomCount
	{
		get
		{
			return CustomCount_;
		}
		set
		{
			CustomCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CustomResetTimes
	{
		get
		{
			return CustomResetTimes_;
		}
		set
		{
			CustomResetTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CustomCandidateCardIds => CustomCandidateCardIds_;

	[DebuggerNonUserCode]
	public int CustomSelectCountForActivePool
	{
		get
		{
			return CustomSelectCountForActivePool_;
		}
		set
		{
			CustomSelectCountForActivePool_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CustomActivePool => CustomActivePool_;

	[DebuggerNonUserCode]
	public int GuaranteeRateGroupId
	{
		get
		{
			return GuaranteeRateGroupId_;
		}
		set
		{
			GuaranteeRateGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGuarantee
	{
		get
		{
			return IsGuarantee_;
		}
		set
		{
			IsGuarantee_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Ticket
	{
		get
		{
			return Ticket_;
		}
		set
		{
			Ticket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TicketPrice
	{
		get
		{
			return TicketPrice_;
		}
		set
		{
			TicketPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> Groups => Groups_;

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTimeStr
	{
		get
		{
			return StartTimeStr_;
		}
		set
		{
			StartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTimeStr
	{
		get
		{
			return EndTimeStr_;
		}
		set
		{
			EndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool DailyFirstFree
	{
		get
		{
			return DailyFirstFree_;
		}
		set
		{
			DailyFirstFree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingleSelectTimesMax
	{
		get
		{
			return SingleSelectTimesMax_;
		}
		set
		{
			SingleSelectTimesMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TenSelectTimesMax
	{
		get
		{
			return TenSelectTimesMax_;
		}
		set
		{
			TenSelectTimesMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuaranteeGroupID
	{
		get
		{
			return GuaranteeGroupID_;
		}
		set
		{
			GuaranteeGroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGuaranteeTimesId
	{
		get
		{
			return CardGuaranteeTimesId_;
		}
		set
		{
			CardGuaranteeTimesId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AdsImage
	{
		get
		{
			return AdsImage_;
		}
		set
		{
			AdsImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AdsVideo
	{
		get
		{
			return AdsVideo_;
		}
		set
		{
			AdsVideo_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HeroPreview => HeroPreview_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> SelectCardPreview => SelectCardPreview_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AdsPreview => AdsPreview_;

	[DebuggerNonUserCode]
	public string ToggleClickImage
	{
		get
		{
			return ToggleClickImage_;
		}
		set
		{
			ToggleClickImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ToggleUnClickImage
	{
		get
		{
			return ToggleUnClickImage_;
		}
		set
		{
			ToggleUnClickImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string StateDesc
	{
		get
		{
			return StateDesc_;
		}
		set
		{
			StateDesc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChooseTitleState
	{
		get
		{
			return ChooseTitleState_;
		}
		set
		{
			ChooseTitleState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string WishPoolTitle
	{
		get
		{
			return WishPoolTitle_;
		}
		set
		{
			WishPoolTitle_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string WishPoolBGImg
	{
		get
		{
			return WishPoolBGImg_;
		}
		set
		{
			WishPoolBGImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BannerPrefab
	{
		get
		{
			return BannerPrefab_;
		}
		set
		{
			BannerPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string WishSelectPanelPrefab
	{
		get
		{
			return WishSelectPanelPrefab_;
		}
		set
		{
			WishSelectPanelPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BannerVideoPrefab
	{
		get
		{
			return BannerVideoPrefab_;
		}
		set
		{
			BannerVideoPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BannerImageLeft
	{
		get
		{
			return BannerImageLeft_;
		}
		set
		{
			BannerImageLeft_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BannerImageRight
	{
		get
		{
			return BannerImageRight_;
		}
		set
		{
			BannerImageRight_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsOnce
	{
		get
		{
			return IsOnce_;
		}
		set
		{
			IsOnce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectMaxStarUpCharacterExtraDropId
	{
		get
		{
			return SelectMaxStarUpCharacterExtraDropId_;
		}
		set
		{
			SelectMaxStarUpCharacterExtraDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PresentDropId
	{
		get
		{
			return PresentDropId_;
		}
		set
		{
			PresentDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PresentShareGroupId
	{
		get
		{
			return PresentShareGroupId_;
		}
		set
		{
			PresentShareGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UpHeroExtraDropId
	{
		get
		{
			return UpHeroExtraDropId_;
		}
		set
		{
			UpHeroExtraDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ComHeroExtraDropId
	{
		get
		{
			return ComHeroExtraDropId_;
		}
		set
		{
			ComHeroExtraDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnLockCondition => UnLockCondition_;

	[DebuggerNonUserCode]
	public int Duration
	{
		get
		{
			return Duration_;
		}
		set
		{
			Duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SpecialTicketInfo> SpecialTickets => SpecialTickets_;

	[DebuggerNonUserCode]
	public bool DisableRecommendCombine
	{
		get
		{
			return DisableRecommendCombine_;
		}
		set
		{
			DisableRecommendCombine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NeedManualUnlock
	{
		get
		{
			return NeedManualUnlock_;
		}
		set
		{
			NeedManualUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Collection
	{
		get
		{
			return Collection_;
		}
		set
		{
			Collection_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeXuanFengLiGroupId
	{
		get
		{
			return TeXuanFengLiGroupId_;
		}
		set
		{
			TeXuanFengLiGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeXuanFengLiTriggerTimes
	{
		get
		{
			return TeXuanFengLiTriggerTimes_;
		}
		set
		{
			TeXuanFengLiTriggerTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeXuanFengLiId
	{
		get
		{
			return TeXuanFengLiId_;
		}
		set
		{
			TeXuanFengLiId_ = value;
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
	public string DetailDescStrKey
	{
		get
		{
			return DetailDescStrKey_;
		}
		set
		{
			DetailDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DetailDesc => ConfigDataUtils._0024Shb(DetailDescStrKey);

	[DebuggerNonUserCode]
	public string CardPoolDescExtraTipStrKey
	{
		get
		{
			return CardPoolDescExtraTipStrKey_;
		}
		set
		{
			CardPoolDescExtraTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CardPoolDescExtraTip => ConfigDataUtils._0024Shb(CardPoolDescExtraTipStrKey);

	[DebuggerNonUserCode]
	public string CollectionDescTIpStrKey
	{
		get
		{
			return CollectionDescTIpStrKey_;
		}
		set
		{
			CollectionDescTIpStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CollectionDescTIp => ConfigDataUtils._0024Shb(CollectionDescTIpStrKey);

	public bool CanExchange()
	{
		if (ExchangeCfgList.Count <= 0)
		{
			return ExchangeCfgNew.Count > 0;
		}
		return true;
	}

	public bool CanExchangeNew()
	{
		return ExchangeCfgNew.Count > 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolInfo(ConfigDataCardPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PoolType_ = p1.PoolType_;
		PoolUpType_ = p1.PoolUpType_;
		SpecialTagState_ = p1.SpecialTagState_;
		IsCustom_ = p1.IsCustom_;
		CustomCount_ = p1.CustomCount_;
		CustomResetTimes_ = p1.CustomResetTimes_;
		CustomCandidateCardIds_ = p1.CustomCandidateCardIds_.Clone();
		CustomSelectCountForActivePool_ = p1.CustomSelectCountForActivePool_;
		CustomActivePool_ = p1.CustomActivePool_.Clone();
		GuaranteeRateGroupId_ = p1.GuaranteeRateGroupId_;
		IsGuarantee_ = p1.IsGuarantee_;
		Ticket_ = p1.Ticket_;
		TicketPrice_ = p1.TicketPrice_;
		Groups_ = p1.Groups_.Clone();
		SortId_ = p1.SortId_;
		StartTimeStr_ = p1.StartTimeStr_;
		EndTimeStr_ = p1.EndTimeStr_;
		DailyFirstFree_ = p1.DailyFirstFree_;
		SingleSelectTimesMax_ = p1.SingleSelectTimesMax_;
		TenSelectTimesMax_ = p1.TenSelectTimesMax_;
		GuaranteeGroupID_ = p1.GuaranteeGroupID_;
		CardGuaranteeTimesId_ = p1.CardGuaranteeTimesId_;
		AdsImage_ = p1.AdsImage_;
		AdsVideo_ = p1.AdsVideo_;
		HeroPreview_ = p1.HeroPreview_.Clone();
		SelectCardPreview_ = p1.SelectCardPreview_.Clone();
		AdsPreview_ = p1.AdsPreview_.Clone();
		ToggleClickImage_ = p1.ToggleClickImage_;
		ToggleUnClickImage_ = p1.ToggleUnClickImage_;
		StateDesc_ = p1.StateDesc_;
		ChooseTitleState_ = p1.ChooseTitleState_;
		WishPoolTitle_ = p1.WishPoolTitle_;
		WishPoolBGImg_ = p1.WishPoolBGImg_;
		BannerPrefab_ = p1.BannerPrefab_;
		WishSelectPanelPrefab_ = p1.WishSelectPanelPrefab_;
		BannerVideoPrefab_ = p1.BannerVideoPrefab_;
		BannerImageLeft_ = p1.BannerImageLeft_;
		BannerImageRight_ = p1.BannerImageRight_;
		IsOnce_ = p1.IsOnce_;
		SelectMaxStarUpCharacterExtraDropId_ = p1.SelectMaxStarUpCharacterExtraDropId_;
		PresentDropId_ = p1.PresentDropId_;
		PresentShareGroupId_ = p1.PresentShareGroupId_;
		UpHeroExtraDropId_ = p1.UpHeroExtraDropId_;
		ComHeroExtraDropId_ = p1.ComHeroExtraDropId_;
		UnLockCondition_ = p1.UnLockCondition_.Clone();
		Duration_ = p1.Duration_;
		SpecialTickets_ = p1.SpecialTickets_.Clone();
		DisableRecommendCombine_ = p1.DisableRecommendCombine_;
		NeedManualUnlock_ = p1.NeedManualUnlock_;
		Collection_ = p1.Collection_;
		TeXuanFengLiGroupId_ = p1.TeXuanFengLiGroupId_;
		TeXuanFengLiTriggerTimes_ = p1.TeXuanFengLiTriggerTimes_;
		TeXuanFengLiId_ = p1.TeXuanFengLiId_;
		NameStrKey_ = p1.NameStrKey_;
		DetailDescStrKey_ = p1.DetailDescStrKey_;
		CardPoolDescExtraTipStrKey_ = p1.CardPoolDescExtraTipStrKey_;
		CollectionDescTIpStrKey_ = p1.CollectionDescTIpStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolInfo Clone()
	{
		return new ConfigDataCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardPoolInfo p1)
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
		if (PoolType != p1.PoolType)
		{
			return false;
		}
		if (PoolUpType != p1.PoolUpType)
		{
			return false;
		}
		if (SpecialTagState != p1.SpecialTagState)
		{
			return false;
		}
		if (IsCustom != p1.IsCustom)
		{
			return false;
		}
		if (CustomCount != p1.CustomCount)
		{
			return false;
		}
		if (CustomResetTimes != p1.CustomResetTimes)
		{
			return false;
		}
		if (!CustomCandidateCardIds_.Equals(p1.CustomCandidateCardIds_))
		{
			return false;
		}
		if (CustomSelectCountForActivePool != p1.CustomSelectCountForActivePool)
		{
			return false;
		}
		if (!CustomActivePool_.Equals(p1.CustomActivePool_))
		{
			return false;
		}
		if (GuaranteeRateGroupId != p1.GuaranteeRateGroupId)
		{
			return false;
		}
		if (IsGuarantee != p1.IsGuarantee)
		{
			return false;
		}
		if (Ticket != p1.Ticket)
		{
			return false;
		}
		if (TicketPrice != p1.TicketPrice)
		{
			return false;
		}
		if (!Groups_.Equals(p1.Groups_))
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (StartTimeStr != p1.StartTimeStr)
		{
			return false;
		}
		if (EndTimeStr != p1.EndTimeStr)
		{
			return false;
		}
		if (DailyFirstFree != p1.DailyFirstFree)
		{
			return false;
		}
		if (SingleSelectTimesMax != p1.SingleSelectTimesMax)
		{
			return false;
		}
		if (TenSelectTimesMax != p1.TenSelectTimesMax)
		{
			return false;
		}
		if (GuaranteeGroupID != p1.GuaranteeGroupID)
		{
			return false;
		}
		if (CardGuaranteeTimesId != p1.CardGuaranteeTimesId)
		{
			return false;
		}
		if (AdsImage != p1.AdsImage)
		{
			return false;
		}
		if (AdsVideo != p1.AdsVideo)
		{
			return false;
		}
		if (!HeroPreview_.Equals(p1.HeroPreview_))
		{
			return false;
		}
		if (!SelectCardPreview_.Equals(p1.SelectCardPreview_))
		{
			return false;
		}
		if (!AdsPreview_.Equals(p1.AdsPreview_))
		{
			return false;
		}
		if (ToggleClickImage != p1.ToggleClickImage)
		{
			return false;
		}
		if (ToggleUnClickImage != p1.ToggleUnClickImage)
		{
			return false;
		}
		if (StateDesc != p1.StateDesc)
		{
			return false;
		}
		if (ChooseTitleState != p1.ChooseTitleState)
		{
			return false;
		}
		if (WishPoolTitle != p1.WishPoolTitle)
		{
			return false;
		}
		if (WishPoolBGImg != p1.WishPoolBGImg)
		{
			return false;
		}
		if (BannerPrefab != p1.BannerPrefab)
		{
			return false;
		}
		if (WishSelectPanelPrefab != p1.WishSelectPanelPrefab)
		{
			return false;
		}
		if (BannerVideoPrefab != p1.BannerVideoPrefab)
		{
			return false;
		}
		if (BannerImageLeft != p1.BannerImageLeft)
		{
			return false;
		}
		if (BannerImageRight != p1.BannerImageRight)
		{
			return false;
		}
		if (IsOnce != p1.IsOnce)
		{
			return false;
		}
		if (SelectMaxStarUpCharacterExtraDropId != p1.SelectMaxStarUpCharacterExtraDropId)
		{
			return false;
		}
		if (PresentDropId != p1.PresentDropId)
		{
			return false;
		}
		if (PresentShareGroupId != p1.PresentShareGroupId)
		{
			return false;
		}
		if (UpHeroExtraDropId != p1.UpHeroExtraDropId)
		{
			return false;
		}
		if (ComHeroExtraDropId != p1.ComHeroExtraDropId)
		{
			return false;
		}
		if (!UnLockCondition_.Equals(p1.UnLockCondition_))
		{
			return false;
		}
		if (Duration != p1.Duration)
		{
			return false;
		}
		if (!SpecialTickets_.Equals(p1.SpecialTickets_))
		{
			return false;
		}
		if (DisableRecommendCombine != p1.DisableRecommendCombine)
		{
			return false;
		}
		if (NeedManualUnlock != p1.NeedManualUnlock)
		{
			return false;
		}
		if (Collection != p1.Collection)
		{
			return false;
		}
		if (TeXuanFengLiGroupId != p1.TeXuanFengLiGroupId)
		{
			return false;
		}
		if (TeXuanFengLiTriggerTimes != p1.TeXuanFengLiTriggerTimes)
		{
			return false;
		}
		if (TeXuanFengLiId != p1.TeXuanFengLiId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DetailDescStrKey != p1.DetailDescStrKey)
		{
			return false;
		}
		if (CardPoolDescExtraTipStrKey != p1.CardPoolDescExtraTipStrKey)
		{
			return false;
		}
		if (CollectionDescTIpStrKey != p1.CollectionDescTIpStrKey)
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
		if (PoolType != CardPoolType.CardPoolType_Unknow)
		{
			num ^= PoolType.GetHashCode();
		}
		if (PoolUpType != CardPoolUpType.CardPoolUpType_Normal)
		{
			num ^= PoolUpType.GetHashCode();
		}
		if (SpecialTagState.Length != 0)
		{
			num ^= SpecialTagState.GetHashCode();
		}
		if (IsCustom)
		{
			num ^= IsCustom.GetHashCode();
		}
		if (CustomCount != 0)
		{
			num ^= CustomCount.GetHashCode();
		}
		if (CustomResetTimes != 0)
		{
			num ^= CustomResetTimes.GetHashCode();
		}
		num ^= CustomCandidateCardIds_.GetHashCode();
		if (CustomSelectCountForActivePool != 0)
		{
			num ^= CustomSelectCountForActivePool.GetHashCode();
		}
		num ^= CustomActivePool_.GetHashCode();
		if (GuaranteeRateGroupId != 0)
		{
			num ^= GuaranteeRateGroupId.GetHashCode();
		}
		if (IsGuarantee)
		{
			num ^= IsGuarantee.GetHashCode();
		}
		if (Ticket != 0)
		{
			num ^= Ticket.GetHashCode();
		}
		if (TicketPrice != 0)
		{
			num ^= TicketPrice.GetHashCode();
		}
		num ^= Groups_.GetHashCode();
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (StartTimeStr.Length != 0)
		{
			num ^= StartTimeStr.GetHashCode();
		}
		if (EndTimeStr.Length != 0)
		{
			num ^= EndTimeStr.GetHashCode();
		}
		if (DailyFirstFree)
		{
			num ^= DailyFirstFree.GetHashCode();
		}
		if (SingleSelectTimesMax != 0)
		{
			num ^= SingleSelectTimesMax.GetHashCode();
		}
		if (TenSelectTimesMax != 0)
		{
			num ^= TenSelectTimesMax.GetHashCode();
		}
		if (GuaranteeGroupID != 0)
		{
			num ^= GuaranteeGroupID.GetHashCode();
		}
		if (CardGuaranteeTimesId != 0)
		{
			num ^= CardGuaranteeTimesId.GetHashCode();
		}
		if (AdsImage.Length != 0)
		{
			num ^= AdsImage.GetHashCode();
		}
		if (AdsVideo.Length != 0)
		{
			num ^= AdsVideo.GetHashCode();
		}
		num ^= HeroPreview_.GetHashCode();
		num ^= SelectCardPreview_.GetHashCode();
		num ^= AdsPreview_.GetHashCode();
		if (ToggleClickImage.Length != 0)
		{
			num ^= ToggleClickImage.GetHashCode();
		}
		if (ToggleUnClickImage.Length != 0)
		{
			num ^= ToggleUnClickImage.GetHashCode();
		}
		if (StateDesc.Length != 0)
		{
			num ^= StateDesc.GetHashCode();
		}
		if (ChooseTitleState.Length != 0)
		{
			num ^= ChooseTitleState.GetHashCode();
		}
		if (WishPoolTitle.Length != 0)
		{
			num ^= WishPoolTitle.GetHashCode();
		}
		if (WishPoolBGImg.Length != 0)
		{
			num ^= WishPoolBGImg.GetHashCode();
		}
		if (BannerPrefab.Length != 0)
		{
			num ^= BannerPrefab.GetHashCode();
		}
		if (WishSelectPanelPrefab.Length != 0)
		{
			num ^= WishSelectPanelPrefab.GetHashCode();
		}
		if (BannerVideoPrefab.Length != 0)
		{
			num ^= BannerVideoPrefab.GetHashCode();
		}
		if (BannerImageLeft.Length != 0)
		{
			num ^= BannerImageLeft.GetHashCode();
		}
		if (BannerImageRight.Length != 0)
		{
			num ^= BannerImageRight.GetHashCode();
		}
		if (IsOnce)
		{
			num ^= IsOnce.GetHashCode();
		}
		if (SelectMaxStarUpCharacterExtraDropId != 0)
		{
			num ^= SelectMaxStarUpCharacterExtraDropId.GetHashCode();
		}
		if (PresentDropId != 0)
		{
			num ^= PresentDropId.GetHashCode();
		}
		if (PresentShareGroupId != 0)
		{
			num ^= PresentShareGroupId.GetHashCode();
		}
		if (UpHeroExtraDropId != 0)
		{
			num ^= UpHeroExtraDropId.GetHashCode();
		}
		if (ComHeroExtraDropId != 0)
		{
			num ^= ComHeroExtraDropId.GetHashCode();
		}
		num ^= UnLockCondition_.GetHashCode();
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
		}
		num ^= SpecialTickets_.GetHashCode();
		if (DisableRecommendCombine)
		{
			num ^= DisableRecommendCombine.GetHashCode();
		}
		if (NeedManualUnlock)
		{
			num ^= NeedManualUnlock.GetHashCode();
		}
		if (Collection != 0)
		{
			num ^= Collection.GetHashCode();
		}
		if (TeXuanFengLiGroupId != 0)
		{
			num ^= TeXuanFengLiGroupId.GetHashCode();
		}
		if (TeXuanFengLiTriggerTimes != 0)
		{
			num ^= TeXuanFengLiTriggerTimes.GetHashCode();
		}
		if (TeXuanFengLiId != 0)
		{
			num ^= TeXuanFengLiId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DetailDescStrKey.Length != 0)
		{
			num ^= DetailDescStrKey.GetHashCode();
		}
		if (CardPoolDescExtraTipStrKey.Length != 0)
		{
			num ^= CardPoolDescExtraTipStrKey.GetHashCode();
		}
		if (CollectionDescTIpStrKey.Length != 0)
		{
			num ^= CollectionDescTIpStrKey.GetHashCode();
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
		if (PoolType != CardPoolType.CardPoolType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)PoolType);
		}
		if (PoolUpType != CardPoolUpType.CardPoolUpType_Normal)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)PoolUpType);
		}
		if (SpecialTagState.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(SpecialTagState);
		}
		if (IsCustom)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsCustom);
		}
		if (CustomCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CustomCount);
		}
		if (CustomResetTimes != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CustomResetTimes);
		}
		CustomCandidateCardIds_.WriteTo(p1, _repeated_CustomCandidateCardIds_codec);
		if (CustomSelectCountForActivePool != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CustomSelectCountForActivePool);
		}
		CustomActivePool_.WriteTo(p1, _repeated_CustomActivePool_codec);
		if (GuaranteeRateGroupId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(GuaranteeRateGroupId);
		}
		if (IsGuarantee)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsGuarantee);
		}
		if (Ticket != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(Ticket);
		}
		if (TicketPrice != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(TicketPrice);
		}
		Groups_.WriteTo(p1, _repeated_Groups_codec);
		if (SortId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(SortId);
		}
		if (StartTimeStr.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(EndTimeStr);
		}
		if (DailyFirstFree)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteBool(DailyFirstFree);
		}
		if (SingleSelectTimesMax != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(SingleSelectTimesMax);
		}
		if (TenSelectTimesMax != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(TenSelectTimesMax);
		}
		if (GuaranteeGroupID != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(GuaranteeGroupID);
		}
		if (CardGuaranteeTimesId != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(CardGuaranteeTimesId);
		}
		if (AdsImage.Length != 0)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteString(AdsImage);
		}
		if (AdsVideo.Length != 0)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteString(AdsVideo);
		}
		HeroPreview_.WriteTo(p1, _repeated_HeroPreview_codec);
		SelectCardPreview_.WriteTo(p1, _repeated_SelectCardPreview_codec);
		AdsPreview_.WriteTo(p1, _repeated_AdsPreview_codec);
		if (ToggleClickImage.Length != 0)
		{
			p1.WriteRawTag(242, 1);
			p1.WriteString(ToggleClickImage);
		}
		if (ToggleUnClickImage.Length != 0)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteString(ToggleUnClickImage);
		}
		if (StateDesc.Length != 0)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteString(StateDesc);
		}
		if (ChooseTitleState.Length != 0)
		{
			p1.WriteRawTag(138, 2);
			p1.WriteString(ChooseTitleState);
		}
		if (WishPoolTitle.Length != 0)
		{
			p1.WriteRawTag(146, 2);
			p1.WriteString(WishPoolTitle);
		}
		if (WishPoolBGImg.Length != 0)
		{
			p1.WriteRawTag(154, 2);
			p1.WriteString(WishPoolBGImg);
		}
		if (BannerPrefab.Length != 0)
		{
			p1.WriteRawTag(162, 2);
			p1.WriteString(BannerPrefab);
		}
		if (WishSelectPanelPrefab.Length != 0)
		{
			p1.WriteRawTag(170, 2);
			p1.WriteString(WishSelectPanelPrefab);
		}
		if (BannerVideoPrefab.Length != 0)
		{
			p1.WriteRawTag(178, 2);
			p1.WriteString(BannerVideoPrefab);
		}
		if (BannerImageLeft.Length != 0)
		{
			p1.WriteRawTag(186, 2);
			p1.WriteString(BannerImageLeft);
		}
		if (BannerImageRight.Length != 0)
		{
			p1.WriteRawTag(194, 2);
			p1.WriteString(BannerImageRight);
		}
		if (IsOnce)
		{
			p1.WriteRawTag(200, 2);
			p1.WriteBool(IsOnce);
		}
		if (SelectMaxStarUpCharacterExtraDropId != 0)
		{
			p1.WriteRawTag(208, 2);
			p1.WriteInt32(SelectMaxStarUpCharacterExtraDropId);
		}
		if (PresentDropId != 0)
		{
			p1.WriteRawTag(216, 2);
			p1.WriteInt32(PresentDropId);
		}
		if (PresentShareGroupId != 0)
		{
			p1.WriteRawTag(224, 2);
			p1.WriteInt32(PresentShareGroupId);
		}
		if (UpHeroExtraDropId != 0)
		{
			p1.WriteRawTag(232, 2);
			p1.WriteInt32(UpHeroExtraDropId);
		}
		if (ComHeroExtraDropId != 0)
		{
			p1.WriteRawTag(240, 2);
			p1.WriteInt32(ComHeroExtraDropId);
		}
		UnLockCondition_.WriteTo(p1, _repeated_UnLockCondition_codec);
		if (Duration != 0)
		{
			p1.WriteRawTag(128, 3);
			p1.WriteInt32(Duration);
		}
		SpecialTickets_.WriteTo(p1, _repeated_SpecialTickets_codec);
		if (DisableRecommendCombine)
		{
			p1.WriteRawTag(144, 3);
			p1.WriteBool(DisableRecommendCombine);
		}
		if (NeedManualUnlock)
		{
			p1.WriteRawTag(152, 3);
			p1.WriteBool(NeedManualUnlock);
		}
		if (Collection != 0)
		{
			p1.WriteRawTag(160, 3);
			p1.WriteInt32(Collection);
		}
		if (TeXuanFengLiGroupId != 0)
		{
			p1.WriteRawTag(168, 3);
			p1.WriteInt32(TeXuanFengLiGroupId);
		}
		if (TeXuanFengLiTriggerTimes != 0)
		{
			p1.WriteRawTag(176, 3);
			p1.WriteInt32(TeXuanFengLiTriggerTimes);
		}
		if (TeXuanFengLiId != 0)
		{
			p1.WriteRawTag(184, 3);
			p1.WriteInt32(TeXuanFengLiId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(194, 3);
			p1.WriteString(NameStrKey);
		}
		if (DetailDescStrKey.Length != 0)
		{
			p1.WriteRawTag(202, 3);
			p1.WriteString(DetailDescStrKey);
		}
		if (CardPoolDescExtraTipStrKey.Length != 0)
		{
			p1.WriteRawTag(210, 3);
			p1.WriteString(CardPoolDescExtraTipStrKey);
		}
		if (CollectionDescTIpStrKey.Length != 0)
		{
			p1.WriteRawTag(218, 3);
			p1.WriteString(CollectionDescTIpStrKey);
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
		if (PoolType != CardPoolType.CardPoolType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PoolType);
		}
		if (PoolUpType != CardPoolUpType.CardPoolUpType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PoolUpType);
		}
		if (SpecialTagState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpecialTagState);
		}
		if (IsCustom)
		{
			num += 2;
		}
		if (CustomCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomCount);
		}
		if (CustomResetTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomResetTimes);
		}
		num += CustomCandidateCardIds_.CalculateSize(_repeated_CustomCandidateCardIds_codec);
		if (CustomSelectCountForActivePool != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomSelectCountForActivePool);
		}
		num += CustomActivePool_.CalculateSize(_repeated_CustomActivePool_codec);
		if (GuaranteeRateGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuaranteeRateGroupId);
		}
		if (IsGuarantee)
		{
			num += 2;
		}
		if (Ticket != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ticket);
		}
		if (TicketPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TicketPrice);
		}
		num += Groups_.CalculateSize(_repeated_Groups_codec);
		if (SortId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (StartTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EndTimeStr);
		}
		if (DailyFirstFree)
		{
			num += 3;
		}
		if (SingleSelectTimesMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SingleSelectTimesMax);
		}
		if (TenSelectTimesMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TenSelectTimesMax);
		}
		if (GuaranteeGroupID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuaranteeGroupID);
		}
		if (CardGuaranteeTimesId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CardGuaranteeTimesId);
		}
		if (AdsImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AdsImage);
		}
		if (AdsVideo.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AdsVideo);
		}
		num += HeroPreview_.CalculateSize(_repeated_HeroPreview_codec);
		num += SelectCardPreview_.CalculateSize(_repeated_SelectCardPreview_codec);
		num += AdsPreview_.CalculateSize(_repeated_AdsPreview_codec);
		if (ToggleClickImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ToggleClickImage);
		}
		if (ToggleUnClickImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ToggleUnClickImage);
		}
		if (StateDesc.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StateDesc);
		}
		if (ChooseTitleState.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ChooseTitleState);
		}
		if (WishPoolTitle.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(WishPoolTitle);
		}
		if (WishPoolBGImg.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(WishPoolBGImg);
		}
		if (BannerPrefab.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BannerPrefab);
		}
		if (WishSelectPanelPrefab.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(WishSelectPanelPrefab);
		}
		if (BannerVideoPrefab.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BannerVideoPrefab);
		}
		if (BannerImageLeft.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BannerImageLeft);
		}
		if (BannerImageRight.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BannerImageRight);
		}
		if (IsOnce)
		{
			num += 3;
		}
		if (SelectMaxStarUpCharacterExtraDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SelectMaxStarUpCharacterExtraDropId);
		}
		if (PresentDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PresentDropId);
		}
		if (PresentShareGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PresentShareGroupId);
		}
		if (UpHeroExtraDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UpHeroExtraDropId);
		}
		if (ComHeroExtraDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ComHeroExtraDropId);
		}
		num += UnLockCondition_.CalculateSize(_repeated_UnLockCondition_codec);
		if (Duration != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		num += SpecialTickets_.CalculateSize(_repeated_SpecialTickets_codec);
		if (DisableRecommendCombine)
		{
			num += 3;
		}
		if (NeedManualUnlock)
		{
			num += 3;
		}
		if (Collection != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Collection);
		}
		if (TeXuanFengLiGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeXuanFengLiGroupId);
		}
		if (TeXuanFengLiTriggerTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeXuanFengLiTriggerTimes);
		}
		if (TeXuanFengLiId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeXuanFengLiId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DetailDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DetailDescStrKey);
		}
		if (CardPoolDescExtraTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CardPoolDescExtraTipStrKey);
		}
		if (CollectionDescTIpStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CollectionDescTIpStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PoolType != CardPoolType.CardPoolType_Unknow)
		{
			PoolType = p1.PoolType;
		}
		if (p1.PoolUpType != CardPoolUpType.CardPoolUpType_Normal)
		{
			PoolUpType = p1.PoolUpType;
		}
		if (p1.SpecialTagState.Length != 0)
		{
			SpecialTagState = p1.SpecialTagState;
		}
		if (p1.IsCustom)
		{
			IsCustom = p1.IsCustom;
		}
		if (p1.CustomCount != 0)
		{
			CustomCount = p1.CustomCount;
		}
		if (p1.CustomResetTimes != 0)
		{
			CustomResetTimes = p1.CustomResetTimes;
		}
		if (CustomCandidateCardIds_ == CommonFields.DefaultInts)
		{
			CustomCandidateCardIds_ = CommonFields.TempInts;
			CustomCandidateCardIds_.Add(p1.CustomCandidateCardIds_);
			if (CustomCandidateCardIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CustomCandidateCardIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CustomCandidateCardIds_.Add(p1.CustomCandidateCardIds_);
		}
		if (p1.CustomSelectCountForActivePool != 0)
		{
			CustomSelectCountForActivePool = p1.CustomSelectCountForActivePool;
		}
		if (CustomActivePool_ == CommonFields.DefaultInts)
		{
			CustomActivePool_ = CommonFields.TempInts;
			CustomActivePool_.Add(p1.CustomActivePool_);
			if (CustomActivePool_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CustomActivePool_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CustomActivePool_.Add(p1.CustomActivePool_);
		}
		if (p1.GuaranteeRateGroupId != 0)
		{
			GuaranteeRateGroupId = p1.GuaranteeRateGroupId;
		}
		if (p1.IsGuarantee)
		{
			IsGuarantee = p1.IsGuarantee;
		}
		if (p1.Ticket != 0)
		{
			Ticket = p1.Ticket;
		}
		if (p1.TicketPrice != 0)
		{
			TicketPrice = p1.TicketPrice;
		}
		if (Groups_ == CommonFields.DefaultIntPairs)
		{
			Groups_ = CommonFields.TempIntPairs;
			Groups_.Add(p1.Groups_);
			if (Groups_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				Groups_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			Groups_.Add(p1.Groups_);
		}
		if (p1.SortId != 0)
		{
			SortId = p1.SortId;
		}
		if (p1.StartTimeStr.Length != 0)
		{
			StartTimeStr = p1.StartTimeStr;
		}
		if (p1.EndTimeStr.Length != 0)
		{
			EndTimeStr = p1.EndTimeStr;
		}
		if (p1.DailyFirstFree)
		{
			DailyFirstFree = p1.DailyFirstFree;
		}
		if (p1.SingleSelectTimesMax != 0)
		{
			SingleSelectTimesMax = p1.SingleSelectTimesMax;
		}
		if (p1.TenSelectTimesMax != 0)
		{
			TenSelectTimesMax = p1.TenSelectTimesMax;
		}
		if (p1.GuaranteeGroupID != 0)
		{
			GuaranteeGroupID = p1.GuaranteeGroupID;
		}
		if (p1.CardGuaranteeTimesId != 0)
		{
			CardGuaranteeTimesId = p1.CardGuaranteeTimesId;
		}
		if (p1.AdsImage.Length != 0)
		{
			AdsImage = p1.AdsImage;
		}
		if (p1.AdsVideo.Length != 0)
		{
			AdsVideo = p1.AdsVideo;
		}
		if (HeroPreview_ == CommonFields.DefaultInts)
		{
			HeroPreview_ = CommonFields.TempInts;
			HeroPreview_.Add(p1.HeroPreview_);
			if (HeroPreview_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HeroPreview_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HeroPreview_.Add(p1.HeroPreview_);
		}
		if (SelectCardPreview_ == CommonFields.DefaultItemInfos)
		{
			SelectCardPreview_ = CommonFields.TempItemInfos;
			SelectCardPreview_.Add(p1.SelectCardPreview_);
			if (SelectCardPreview_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				SelectCardPreview_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			SelectCardPreview_.Add(p1.SelectCardPreview_);
		}
		if (AdsPreview_ == CommonFields.DefaultInts)
		{
			AdsPreview_ = CommonFields.TempInts;
			AdsPreview_.Add(p1.AdsPreview_);
			if (AdsPreview_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AdsPreview_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AdsPreview_.Add(p1.AdsPreview_);
		}
		if (p1.ToggleClickImage.Length != 0)
		{
			ToggleClickImage = p1.ToggleClickImage;
		}
		if (p1.ToggleUnClickImage.Length != 0)
		{
			ToggleUnClickImage = p1.ToggleUnClickImage;
		}
		if (p1.StateDesc.Length != 0)
		{
			StateDesc = p1.StateDesc;
		}
		if (p1.ChooseTitleState.Length != 0)
		{
			ChooseTitleState = p1.ChooseTitleState;
		}
		if (p1.WishPoolTitle.Length != 0)
		{
			WishPoolTitle = p1.WishPoolTitle;
		}
		if (p1.WishPoolBGImg.Length != 0)
		{
			WishPoolBGImg = p1.WishPoolBGImg;
		}
		if (p1.BannerPrefab.Length != 0)
		{
			BannerPrefab = p1.BannerPrefab;
		}
		if (p1.WishSelectPanelPrefab.Length != 0)
		{
			WishSelectPanelPrefab = p1.WishSelectPanelPrefab;
		}
		if (p1.BannerVideoPrefab.Length != 0)
		{
			BannerVideoPrefab = p1.BannerVideoPrefab;
		}
		if (p1.BannerImageLeft.Length != 0)
		{
			BannerImageLeft = p1.BannerImageLeft;
		}
		if (p1.BannerImageRight.Length != 0)
		{
			BannerImageRight = p1.BannerImageRight;
		}
		if (p1.IsOnce)
		{
			IsOnce = p1.IsOnce;
		}
		if (p1.SelectMaxStarUpCharacterExtraDropId != 0)
		{
			SelectMaxStarUpCharacterExtraDropId = p1.SelectMaxStarUpCharacterExtraDropId;
		}
		if (p1.PresentDropId != 0)
		{
			PresentDropId = p1.PresentDropId;
		}
		if (p1.PresentShareGroupId != 0)
		{
			PresentShareGroupId = p1.PresentShareGroupId;
		}
		if (p1.UpHeroExtraDropId != 0)
		{
			UpHeroExtraDropId = p1.UpHeroExtraDropId;
		}
		if (p1.ComHeroExtraDropId != 0)
		{
			ComHeroExtraDropId = p1.ComHeroExtraDropId;
		}
		if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnLockCondition_ = CommonFields.TempConditionInfos;
			UnLockCondition_.Add(p1.UnLockCondition_);
			if (UnLockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnLockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnLockCondition_.Add(p1.UnLockCondition_);
		}
		if (p1.Duration != 0)
		{
			Duration = p1.Duration;
		}
		if (SpecialTickets_ == CommonFields.DefaultSpecialTicketInfos)
		{
			SpecialTickets_ = CommonFields.TempSpecialTicketInfos;
			SpecialTickets_.Add(p1.SpecialTickets_);
			if (SpecialTickets_.Count != 0)
			{
				CommonFields.TempSpecialTicketInfos = new RepeatedField<SpecialTicketInfo>();
			}
			else
			{
				SpecialTickets_ = CommonFields.DefaultSpecialTicketInfos;
			}
		}
		else
		{
			SpecialTickets_.Add(p1.SpecialTickets_);
		}
		if (p1.DisableRecommendCombine)
		{
			DisableRecommendCombine = p1.DisableRecommendCombine;
		}
		if (p1.NeedManualUnlock)
		{
			NeedManualUnlock = p1.NeedManualUnlock;
		}
		if (p1.Collection != 0)
		{
			Collection = p1.Collection;
		}
		if (p1.TeXuanFengLiGroupId != 0)
		{
			TeXuanFengLiGroupId = p1.TeXuanFengLiGroupId;
		}
		if (p1.TeXuanFengLiTriggerTimes != 0)
		{
			TeXuanFengLiTriggerTimes = p1.TeXuanFengLiTriggerTimes;
		}
		if (p1.TeXuanFengLiId != 0)
		{
			TeXuanFengLiId = p1.TeXuanFengLiId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DetailDescStrKey.Length != 0)
		{
			DetailDescStrKey = p1.DetailDescStrKey;
		}
		if (p1.CardPoolDescExtraTipStrKey.Length != 0)
		{
			CardPoolDescExtraTipStrKey = p1.CardPoolDescExtraTipStrKey;
		}
		if (p1.CollectionDescTIpStrKey.Length != 0)
		{
			CollectionDescTIpStrKey = p1.CollectionDescTIpStrKey;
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
				PoolType_ = (CardPoolType)p1.ReadEnum();
				break;
			case 32u:
				PoolUpType_ = (CardPoolUpType)p1.ReadEnum();
				break;
			case 42u:
				SpecialTagState = string.Intern(p1.ReadString());
				break;
			case 48u:
				IsCustom = p1.ReadBool();
				break;
			case 56u:
				CustomCount = p1.ReadInt32();
				break;
			case 64u:
				CustomResetTimes = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (CustomCandidateCardIds_ == CommonFields.DefaultInts)
				{
					CustomCandidateCardIds_ = CommonFields.TempInts;
					CustomCandidateCardIds_.AddEntriesFrom(p1, _repeated_CustomCandidateCardIds_codec);
					if (CustomCandidateCardIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CustomCandidateCardIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CustomCandidateCardIds_.AddEntriesFrom(p1, _repeated_CustomCandidateCardIds_codec);
				}
				break;
			case 80u:
				CustomSelectCountForActivePool = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (CustomActivePool_ == CommonFields.DefaultInts)
				{
					CustomActivePool_ = CommonFields.TempInts;
					CustomActivePool_.AddEntriesFrom(p1, _repeated_CustomActivePool_codec);
					if (CustomActivePool_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CustomActivePool_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CustomActivePool_.AddEntriesFrom(p1, _repeated_CustomActivePool_codec);
				}
				break;
			case 96u:
				GuaranteeRateGroupId = p1.ReadInt32();
				break;
			case 104u:
				IsGuarantee = p1.ReadBool();
				break;
			case 112u:
				Ticket = p1.ReadInt32();
				break;
			case 120u:
				TicketPrice = p1.ReadInt32();
				break;
			case 130u:
				if (Groups_ == CommonFields.DefaultIntPairs)
				{
					Groups_ = CommonFields.TempIntPairs;
					Groups_.AddEntriesFrom(p1, _repeated_Groups_codec);
					if (Groups_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						Groups_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					Groups_.AddEntriesFrom(p1, _repeated_Groups_codec);
				}
				break;
			case 136u:
				SortId = p1.ReadInt32();
				break;
			case 146u:
				StartTimeStr = string.Intern(p1.ReadString());
				break;
			case 154u:
				EndTimeStr = string.Intern(p1.ReadString());
				break;
			case 160u:
				DailyFirstFree = p1.ReadBool();
				break;
			case 168u:
				SingleSelectTimesMax = p1.ReadInt32();
				break;
			case 176u:
				TenSelectTimesMax = p1.ReadInt32();
				break;
			case 184u:
				GuaranteeGroupID = p1.ReadInt32();
				break;
			case 192u:
				CardGuaranteeTimesId = p1.ReadInt32();
				break;
			case 202u:
				AdsImage = string.Intern(p1.ReadString());
				break;
			case 210u:
				AdsVideo = string.Intern(p1.ReadString());
				break;
			case 216u:
			case 218u:
				if (HeroPreview_ == CommonFields.DefaultInts)
				{
					HeroPreview_ = CommonFields.TempInts;
					HeroPreview_.AddEntriesFrom(p1, _repeated_HeroPreview_codec);
					if (HeroPreview_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HeroPreview_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HeroPreview_.AddEntriesFrom(p1, _repeated_HeroPreview_codec);
				}
				break;
			case 226u:
				if (SelectCardPreview_ == CommonFields.DefaultItemInfos)
				{
					SelectCardPreview_ = CommonFields.TempItemInfos;
					SelectCardPreview_.AddEntriesFrom(p1, _repeated_SelectCardPreview_codec);
					if (SelectCardPreview_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						SelectCardPreview_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					SelectCardPreview_.AddEntriesFrom(p1, _repeated_SelectCardPreview_codec);
				}
				break;
			case 232u:
			case 234u:
				if (AdsPreview_ == CommonFields.DefaultInts)
				{
					AdsPreview_ = CommonFields.TempInts;
					AdsPreview_.AddEntriesFrom(p1, _repeated_AdsPreview_codec);
					if (AdsPreview_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AdsPreview_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AdsPreview_.AddEntriesFrom(p1, _repeated_AdsPreview_codec);
				}
				break;
			case 242u:
				ToggleClickImage = string.Intern(p1.ReadString());
				break;
			case 250u:
				ToggleUnClickImage = string.Intern(p1.ReadString());
				break;
			case 258u:
				StateDesc = string.Intern(p1.ReadString());
				break;
			case 266u:
				ChooseTitleState = string.Intern(p1.ReadString());
				break;
			case 274u:
				WishPoolTitle = string.Intern(p1.ReadString());
				break;
			case 282u:
				WishPoolBGImg = string.Intern(p1.ReadString());
				break;
			case 290u:
				BannerPrefab = string.Intern(p1.ReadString());
				break;
			case 298u:
				WishSelectPanelPrefab = string.Intern(p1.ReadString());
				break;
			case 306u:
				BannerVideoPrefab = string.Intern(p1.ReadString());
				break;
			case 314u:
				BannerImageLeft = string.Intern(p1.ReadString());
				break;
			case 322u:
				BannerImageRight = string.Intern(p1.ReadString());
				break;
			case 328u:
				IsOnce = p1.ReadBool();
				break;
			case 336u:
				SelectMaxStarUpCharacterExtraDropId = p1.ReadInt32();
				break;
			case 344u:
				PresentDropId = p1.ReadInt32();
				break;
			case 352u:
				PresentShareGroupId = p1.ReadInt32();
				break;
			case 360u:
				UpHeroExtraDropId = p1.ReadInt32();
				break;
			case 368u:
				ComHeroExtraDropId = p1.ReadInt32();
				break;
			case 378u:
				if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnLockCondition_ = CommonFields.TempConditionInfos;
					UnLockCondition_.AddEntriesFrom(p1, _repeated_UnLockCondition_codec);
					if (UnLockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnLockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnLockCondition_.AddEntriesFrom(p1, _repeated_UnLockCondition_codec);
				}
				break;
			case 384u:
				Duration = p1.ReadInt32();
				break;
			case 394u:
				if (SpecialTickets_ == CommonFields.DefaultSpecialTicketInfos)
				{
					SpecialTickets_ = CommonFields.TempSpecialTicketInfos;
					SpecialTickets_.AddEntriesFrom(p1, _repeated_SpecialTickets_codec);
					if (SpecialTickets_.Count != 0)
					{
						CommonFields.TempSpecialTicketInfos = new RepeatedField<SpecialTicketInfo>();
					}
					else
					{
						SpecialTickets_ = CommonFields.DefaultSpecialTicketInfos;
					}
				}
				else
				{
					SpecialTickets_.AddEntriesFrom(p1, _repeated_SpecialTickets_codec);
				}
				break;
			case 400u:
				DisableRecommendCombine = p1.ReadBool();
				break;
			case 408u:
				NeedManualUnlock = p1.ReadBool();
				break;
			case 416u:
				Collection = p1.ReadInt32();
				break;
			case 424u:
				TeXuanFengLiGroupId = p1.ReadInt32();
				break;
			case 432u:
				TeXuanFengLiTriggerTimes = p1.ReadInt32();
				break;
			case 440u:
				TeXuanFengLiId = p1.ReadInt32();
				break;
			case 450u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 458u:
				DetailDescStrKey = string.Intern(p1.ReadString());
				break;
			case 466u:
				CardPoolDescExtraTipStrKey = string.Intern(p1.ReadString());
				break;
			case 474u:
				CollectionDescTIpStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
