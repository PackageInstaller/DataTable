using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenConstInfo : IMessage<ConfigDataSouShenConstInfo>, IMessage, IEquatable<ConfigDataSouShenConstInfo>, IDeepCloneable<ConfigDataSouShenConstInfo>
{
	private static readonly MessageParser<ConfigDataSouShenConstInfo> _parser = new MessageParser<ConfigDataSouShenConstInfo>(() => new ConfigDataSouShenConstInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardGroupNumMaxFieldNumber = 3;

	private int CardGroupNumMax_;

	public const int OriginalCardNumMaxFieldNumber = 4;

	private int OriginalCardNumMax_;

	public const int CardGroupCardNumFieldNumber = 5;

	private int CardGroupCardNum_;

	public const int CardGroupCharacterCardNumFieldNumber = 6;

	private int CardGroupCharacterCardNum_;

	public const int CardGroupNameMaxFieldNumber = 7;

	private int CardGroupNameMax_;

	public const int CardGroupCostMaxFieldNumber = 8;

	private int CardGroupCostMax_;

	public const int CardGroupExportTimeoutFieldNumber = 9;

	private int CardGroupExportTimeout_;

	public const int YaoChenItemIdFieldNumber = 10;

	private int YaoChenItemId_;

	public const int CardDecomposeRFieldNumber = 11;

	private int CardDecomposeR_;

	public const int CardDecomposeSRFieldNumber = 12;

	private int CardDecomposeSR_;

	public const int CardDecomposeSSRFieldNumber = 13;

	private int CardDecomposeSSR_;

	public const int RollOnceNeedYaoChenFieldNumber = 14;

	private int RollOnceNeedYaoChen_;

	public const int RollOnceCardMaxFieldNumber = 15;

	private int RollOnceCardMax_;

	public const int OriginalCardPoolIdFieldNumber = 16;

	private int OriginalCardPoolId_;

	public const int GuildHallMonsterRefinerMaxFieldNumber = 17;

	private int GuildHallMonsterRefinerMax_;

	public const int GuildHallRefreshTimeFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_GuildHallRefreshTime_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> GuildHallRefreshTime_ = CommonFields.DefaultInts;

	public const int GuildHallRefreshEventIdsFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_GuildHallRefreshEventIds_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> GuildHallRefreshEventIds_ = CommonFields.DefaultInts;

	public const int DailyItemGrantRefreshFieldNumber = 20;

	private static readonly FieldCodec<DailyItemGrantInfo> _repeated_DailyItemGrantRefresh_codec = FieldCodec.ForMessage(162u, DailyItemGrantInfo.Parser);

	private RepeatedField<DailyItemGrantInfo> DailyItemGrantRefresh_ = CommonFields.DefaultDailyItemGrantInfos;

	public const int GuildHallOneCardWeightFieldNumber = 21;

	private int GuildHallOneCardWeight_;

	public const int MonsterRefinerLeaveWeightFieldNumber = 22;

	private int MonsterRefinerLeaveWeight_;

	public const int MonsterRefinerLeaveRestoreFieldNumber = 23;

	private int MonsterRefinerLeaveRestore_;

	public const int StoreItemFieldNumber = 24;

	private int StoreItem_;

	public const int ScenePathFieldNumber = 25;

	private string ScenePath_ = "";

	public const int StoreIdFieldNumber = 26;

	private int StoreId_;

	public const int BossChallengeCharIdFieldNumber = 27;

	private int BossChallengeCharId_;

	public const int InitCardInfoFieldNumber = 28;

	private int InitCardInfo_;

	public const int CostFixNumFieldNumber = 29;

	private int CostFixNum_;

	public const int OneCostFixValueFieldNumber = 30;

	private int OneCostFixValue_;

	public const int SkillPoint2CostFieldNumber = 31;

	private int SkillPoint2Cost_;

	public const int HaveContentUpdateFieldNumber = 32;

	private string HaveContentUpdate_ = "";

	public const int CardSelectItemIdFieldNumber = 33;

	private int CardSelectItemId_;

	public const int CardSelectTimesLimitFieldNumber = 34;

	private static readonly FieldCodec<int> _repeated_CardSelectTimesLimit_codec = FieldCodec.ForInt32(274u);

	private RepeatedField<int> CardSelectTimesLimit_ = CommonFields.DefaultInts;

	public const int DecomposeItemIdFieldNumber = 35;

	private int DecomposeItemId_;

	public const int ActiveTaskListFieldNumber = 36;

	private static readonly FieldCodec<int> _repeated_ActiveTaskList_codec = FieldCodec.ForInt32(290u);

	private RepeatedField<int> ActiveTaskList_ = CommonFields.DefaultInts;

	public const int ActiveTaskItemIdFieldNumber = 37;

	private int ActiveTaskItemId_;

	public const int ActiveTaskMailIdFieldNumber = 38;

	private int ActiveTaskMailId_;

	public const int ActiveTaskMaxFieldNumber = 39;

	private int ActiveTaskMax_;

	public const int NewChapterStartTimeStrFieldNumber = 40;

	private string NewChapterStartTimeStr_ = "";

	public const int NewChapterEndTimeStrFieldNumber = 41;

	private string NewChapterEndTimeStr_ = "";

	public const int DescriptionStrKeyFieldNumber = 42;

	private string DescriptionStrKey_ = "";

	public const int NameStrKeyFieldNumber = 43;

	private string NameStrKey_ = "";

	public const int TimeDescStrKeyFieldNumber = 44;

	private string TimeDescStrKey_ = "";

	public const int RefreshDescStrKeyFieldNumber = 45;

	private string RefreshDescStrKey_ = "";

	public const int FuZhuanDescStrKeyFieldNumber = 46;

	private string FuZhuanDescStrKey_ = "";

	public const int BossDescStrKeyFieldNumber = 47;

	private string BossDescStrKey_ = "";

	public const int AchDescStrKeyFieldNumber = 48;

	private string AchDescStrKey_ = "";

	public static ConfigDataSouShenConstInfo ConstValue { get; set; }

	public ConfigDataItemInfo ActiveTaskItemConf { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenConstInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenConstInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardGroupNumMax
	{
		get
		{
			return CardGroupNumMax_;
		}
		set
		{
			CardGroupNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginalCardNumMax
	{
		get
		{
			return OriginalCardNumMax_;
		}
		set
		{
			OriginalCardNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupCardNum
	{
		get
		{
			return CardGroupCardNum_;
		}
		set
		{
			CardGroupCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupCharacterCardNum
	{
		get
		{
			return CardGroupCharacterCardNum_;
		}
		set
		{
			CardGroupCharacterCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupNameMax
	{
		get
		{
			return CardGroupNameMax_;
		}
		set
		{
			CardGroupNameMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupCostMax
	{
		get
		{
			return CardGroupCostMax_;
		}
		set
		{
			CardGroupCostMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupExportTimeout
	{
		get
		{
			return CardGroupExportTimeout_;
		}
		set
		{
			CardGroupExportTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int YaoChenItemId
	{
		get
		{
			return YaoChenItemId_;
		}
		set
		{
			YaoChenItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardDecomposeR
	{
		get
		{
			return CardDecomposeR_;
		}
		set
		{
			CardDecomposeR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardDecomposeSR
	{
		get
		{
			return CardDecomposeSR_;
		}
		set
		{
			CardDecomposeSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardDecomposeSSR
	{
		get
		{
			return CardDecomposeSSR_;
		}
		set
		{
			CardDecomposeSSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RollOnceNeedYaoChen
	{
		get
		{
			return RollOnceNeedYaoChen_;
		}
		set
		{
			RollOnceNeedYaoChen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RollOnceCardMax
	{
		get
		{
			return RollOnceCardMax_;
		}
		set
		{
			RollOnceCardMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginalCardPoolId
	{
		get
		{
			return OriginalCardPoolId_;
		}
		set
		{
			OriginalCardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildHallMonsterRefinerMax
	{
		get
		{
			return GuildHallMonsterRefinerMax_;
		}
		set
		{
			GuildHallMonsterRefinerMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GuildHallRefreshTime => GuildHallRefreshTime_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GuildHallRefreshEventIds => GuildHallRefreshEventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<DailyItemGrantInfo> DailyItemGrantRefresh => DailyItemGrantRefresh_;

	[DebuggerNonUserCode]
	public int GuildHallOneCardWeight
	{
		get
		{
			return GuildHallOneCardWeight_;
		}
		set
		{
			GuildHallOneCardWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerLeaveWeight
	{
		get
		{
			return MonsterRefinerLeaveWeight_;
		}
		set
		{
			MonsterRefinerLeaveWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerLeaveRestore
	{
		get
		{
			return MonsterRefinerLeaveRestore_;
		}
		set
		{
			MonsterRefinerLeaveRestore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItem
	{
		get
		{
			return StoreItem_;
		}
		set
		{
			StoreItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ScenePath
	{
		get
		{
			return ScenePath_;
		}
		set
		{
			ScenePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int StoreId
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
	public int BossChallengeCharId
	{
		get
		{
			return BossChallengeCharId_;
		}
		set
		{
			BossChallengeCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitCardInfo
	{
		get
		{
			return InitCardInfo_;
		}
		set
		{
			InitCardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostFixNum
	{
		get
		{
			return CostFixNum_;
		}
		set
		{
			CostFixNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OneCostFixValue
	{
		get
		{
			return OneCostFixValue_;
		}
		set
		{
			OneCostFixValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillPoint2Cost
	{
		get
		{
			return SkillPoint2Cost_;
		}
		set
		{
			SkillPoint2Cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HaveContentUpdate
	{
		get
		{
			return HaveContentUpdate_;
		}
		set
		{
			HaveContentUpdate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CardSelectItemId
	{
		get
		{
			return CardSelectItemId_;
		}
		set
		{
			CardSelectItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CardSelectTimesLimit => CardSelectTimesLimit_;

	[DebuggerNonUserCode]
	public int DecomposeItemId
	{
		get
		{
			return DecomposeItemId_;
		}
		set
		{
			DecomposeItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveTaskList => ActiveTaskList_;

	[DebuggerNonUserCode]
	public int ActiveTaskItemId
	{
		get
		{
			return ActiveTaskItemId_;
		}
		set
		{
			ActiveTaskItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActiveTaskMailId
	{
		get
		{
			return ActiveTaskMailId_;
		}
		set
		{
			ActiveTaskMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActiveTaskMax
	{
		get
		{
			return ActiveTaskMax_;
		}
		set
		{
			ActiveTaskMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NewChapterStartTimeStr
	{
		get
		{
			return NewChapterStartTimeStr_;
		}
		set
		{
			NewChapterStartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NewChapterEndTimeStr
	{
		get
		{
			return NewChapterEndTimeStr_;
		}
		set
		{
			NewChapterEndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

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

	public string BossChallengeName => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string TimeDescStrKey
	{
		get
		{
			return TimeDescStrKey_;
		}
		set
		{
			TimeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TimeDesc => ConfigDataUtils._0024MGb(TimeDescStrKey);

	[DebuggerNonUserCode]
	public string RefreshDescStrKey
	{
		get
		{
			return RefreshDescStrKey_;
		}
		set
		{
			RefreshDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RefreshDesc => ConfigDataUtils._0024MGb(RefreshDescStrKey);

	[DebuggerNonUserCode]
	public string FuZhuanDescStrKey
	{
		get
		{
			return FuZhuanDescStrKey_;
		}
		set
		{
			FuZhuanDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FuZhuanDesc => ConfigDataUtils._0024MGb(FuZhuanDescStrKey);

	[DebuggerNonUserCode]
	public string BossDescStrKey
	{
		get
		{
			return BossDescStrKey_;
		}
		set
		{
			BossDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BossDesc => ConfigDataUtils._0024MGb(BossDescStrKey);

	[DebuggerNonUserCode]
	public string AchDescStrKey
	{
		get
		{
			return AchDescStrKey_;
		}
		set
		{
			AchDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AchDesc => ConfigDataUtils._0024MGb(AchDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenConstInfo(ConfigDataSouShenConstInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardGroupNumMax_ = _1.CardGroupNumMax_;
		OriginalCardNumMax_ = _1.OriginalCardNumMax_;
		CardGroupCardNum_ = _1.CardGroupCardNum_;
		CardGroupCharacterCardNum_ = _1.CardGroupCharacterCardNum_;
		CardGroupNameMax_ = _1.CardGroupNameMax_;
		CardGroupCostMax_ = _1.CardGroupCostMax_;
		CardGroupExportTimeout_ = _1.CardGroupExportTimeout_;
		YaoChenItemId_ = _1.YaoChenItemId_;
		CardDecomposeR_ = _1.CardDecomposeR_;
		CardDecomposeSR_ = _1.CardDecomposeSR_;
		CardDecomposeSSR_ = _1.CardDecomposeSSR_;
		RollOnceNeedYaoChen_ = _1.RollOnceNeedYaoChen_;
		RollOnceCardMax_ = _1.RollOnceCardMax_;
		OriginalCardPoolId_ = _1.OriginalCardPoolId_;
		GuildHallMonsterRefinerMax_ = _1.GuildHallMonsterRefinerMax_;
		GuildHallRefreshTime_ = _1.GuildHallRefreshTime_.Clone();
		GuildHallRefreshEventIds_ = _1.GuildHallRefreshEventIds_.Clone();
		DailyItemGrantRefresh_ = _1.DailyItemGrantRefresh_.Clone();
		GuildHallOneCardWeight_ = _1.GuildHallOneCardWeight_;
		MonsterRefinerLeaveWeight_ = _1.MonsterRefinerLeaveWeight_;
		MonsterRefinerLeaveRestore_ = _1.MonsterRefinerLeaveRestore_;
		StoreItem_ = _1.StoreItem_;
		ScenePath_ = _1.ScenePath_;
		StoreId_ = _1.StoreId_;
		BossChallengeCharId_ = _1.BossChallengeCharId_;
		InitCardInfo_ = _1.InitCardInfo_;
		CostFixNum_ = _1.CostFixNum_;
		OneCostFixValue_ = _1.OneCostFixValue_;
		SkillPoint2Cost_ = _1.SkillPoint2Cost_;
		HaveContentUpdate_ = _1.HaveContentUpdate_;
		CardSelectItemId_ = _1.CardSelectItemId_;
		CardSelectTimesLimit_ = _1.CardSelectTimesLimit_.Clone();
		DecomposeItemId_ = _1.DecomposeItemId_;
		ActiveTaskList_ = _1.ActiveTaskList_.Clone();
		ActiveTaskItemId_ = _1.ActiveTaskItemId_;
		ActiveTaskMailId_ = _1.ActiveTaskMailId_;
		ActiveTaskMax_ = _1.ActiveTaskMax_;
		NewChapterStartTimeStr_ = _1.NewChapterStartTimeStr_;
		NewChapterEndTimeStr_ = _1.NewChapterEndTimeStr_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		TimeDescStrKey_ = _1.TimeDescStrKey_;
		RefreshDescStrKey_ = _1.RefreshDescStrKey_;
		FuZhuanDescStrKey_ = _1.FuZhuanDescStrKey_;
		BossDescStrKey_ = _1.BossDescStrKey_;
		AchDescStrKey_ = _1.AchDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenConstInfo Clone()
	{
		return new ConfigDataSouShenConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenConstInfo _1)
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
		if (CardGroupNumMax != _1.CardGroupNumMax)
		{
			return false;
		}
		if (OriginalCardNumMax != _1.OriginalCardNumMax)
		{
			return false;
		}
		if (CardGroupCardNum != _1.CardGroupCardNum)
		{
			return false;
		}
		if (CardGroupCharacterCardNum != _1.CardGroupCharacterCardNum)
		{
			return false;
		}
		if (CardGroupNameMax != _1.CardGroupNameMax)
		{
			return false;
		}
		if (CardGroupCostMax != _1.CardGroupCostMax)
		{
			return false;
		}
		if (CardGroupExportTimeout != _1.CardGroupExportTimeout)
		{
			return false;
		}
		if (YaoChenItemId != _1.YaoChenItemId)
		{
			return false;
		}
		if (CardDecomposeR != _1.CardDecomposeR)
		{
			return false;
		}
		if (CardDecomposeSR != _1.CardDecomposeSR)
		{
			return false;
		}
		if (CardDecomposeSSR != _1.CardDecomposeSSR)
		{
			return false;
		}
		if (RollOnceNeedYaoChen != _1.RollOnceNeedYaoChen)
		{
			return false;
		}
		if (RollOnceCardMax != _1.RollOnceCardMax)
		{
			return false;
		}
		if (OriginalCardPoolId != _1.OriginalCardPoolId)
		{
			return false;
		}
		if (GuildHallMonsterRefinerMax != _1.GuildHallMonsterRefinerMax)
		{
			return false;
		}
		if (!GuildHallRefreshTime_.Equals(_1.GuildHallRefreshTime_))
		{
			return false;
		}
		if (!GuildHallRefreshEventIds_.Equals(_1.GuildHallRefreshEventIds_))
		{
			return false;
		}
		if (!DailyItemGrantRefresh_.Equals(_1.DailyItemGrantRefresh_))
		{
			return false;
		}
		if (GuildHallOneCardWeight != _1.GuildHallOneCardWeight)
		{
			return false;
		}
		if (MonsterRefinerLeaveWeight != _1.MonsterRefinerLeaveWeight)
		{
			return false;
		}
		if (MonsterRefinerLeaveRestore != _1.MonsterRefinerLeaveRestore)
		{
			return false;
		}
		if (StoreItem != _1.StoreItem)
		{
			return false;
		}
		if (ScenePath != _1.ScenePath)
		{
			return false;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (BossChallengeCharId != _1.BossChallengeCharId)
		{
			return false;
		}
		if (InitCardInfo != _1.InitCardInfo)
		{
			return false;
		}
		if (CostFixNum != _1.CostFixNum)
		{
			return false;
		}
		if (OneCostFixValue != _1.OneCostFixValue)
		{
			return false;
		}
		if (SkillPoint2Cost != _1.SkillPoint2Cost)
		{
			return false;
		}
		if (HaveContentUpdate != _1.HaveContentUpdate)
		{
			return false;
		}
		if (CardSelectItemId != _1.CardSelectItemId)
		{
			return false;
		}
		if (!CardSelectTimesLimit_.Equals(_1.CardSelectTimesLimit_))
		{
			return false;
		}
		if (DecomposeItemId != _1.DecomposeItemId)
		{
			return false;
		}
		if (!ActiveTaskList_.Equals(_1.ActiveTaskList_))
		{
			return false;
		}
		if (ActiveTaskItemId != _1.ActiveTaskItemId)
		{
			return false;
		}
		if (ActiveTaskMailId != _1.ActiveTaskMailId)
		{
			return false;
		}
		if (ActiveTaskMax != _1.ActiveTaskMax)
		{
			return false;
		}
		if (NewChapterStartTimeStr != _1.NewChapterStartTimeStr)
		{
			return false;
		}
		if (NewChapterEndTimeStr != _1.NewChapterEndTimeStr)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (TimeDescStrKey != _1.TimeDescStrKey)
		{
			return false;
		}
		if (RefreshDescStrKey != _1.RefreshDescStrKey)
		{
			return false;
		}
		if (FuZhuanDescStrKey != _1.FuZhuanDescStrKey)
		{
			return false;
		}
		if (BossDescStrKey != _1.BossDescStrKey)
		{
			return false;
		}
		if (AchDescStrKey != _1.AchDescStrKey)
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
		if (CardGroupNumMax != 0)
		{
			num ^= CardGroupNumMax.GetHashCode();
		}
		if (OriginalCardNumMax != 0)
		{
			num ^= OriginalCardNumMax.GetHashCode();
		}
		if (CardGroupCardNum != 0)
		{
			num ^= CardGroupCardNum.GetHashCode();
		}
		if (CardGroupCharacterCardNum != 0)
		{
			num ^= CardGroupCharacterCardNum.GetHashCode();
		}
		if (CardGroupNameMax != 0)
		{
			num ^= CardGroupNameMax.GetHashCode();
		}
		if (CardGroupCostMax != 0)
		{
			num ^= CardGroupCostMax.GetHashCode();
		}
		if (CardGroupExportTimeout != 0)
		{
			num ^= CardGroupExportTimeout.GetHashCode();
		}
		if (YaoChenItemId != 0)
		{
			num ^= YaoChenItemId.GetHashCode();
		}
		if (CardDecomposeR != 0)
		{
			num ^= CardDecomposeR.GetHashCode();
		}
		if (CardDecomposeSR != 0)
		{
			num ^= CardDecomposeSR.GetHashCode();
		}
		if (CardDecomposeSSR != 0)
		{
			num ^= CardDecomposeSSR.GetHashCode();
		}
		if (RollOnceNeedYaoChen != 0)
		{
			num ^= RollOnceNeedYaoChen.GetHashCode();
		}
		if (RollOnceCardMax != 0)
		{
			num ^= RollOnceCardMax.GetHashCode();
		}
		if (OriginalCardPoolId != 0)
		{
			num ^= OriginalCardPoolId.GetHashCode();
		}
		if (GuildHallMonsterRefinerMax != 0)
		{
			num ^= GuildHallMonsterRefinerMax.GetHashCode();
		}
		num ^= GuildHallRefreshTime_.GetHashCode();
		num ^= GuildHallRefreshEventIds_.GetHashCode();
		num ^= DailyItemGrantRefresh_.GetHashCode();
		if (GuildHallOneCardWeight != 0)
		{
			num ^= GuildHallOneCardWeight.GetHashCode();
		}
		if (MonsterRefinerLeaveWeight != 0)
		{
			num ^= MonsterRefinerLeaveWeight.GetHashCode();
		}
		if (MonsterRefinerLeaveRestore != 0)
		{
			num ^= MonsterRefinerLeaveRestore.GetHashCode();
		}
		if (StoreItem != 0)
		{
			num ^= StoreItem.GetHashCode();
		}
		if (ScenePath.Length != 0)
		{
			num ^= ScenePath.GetHashCode();
		}
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		if (BossChallengeCharId != 0)
		{
			num ^= BossChallengeCharId.GetHashCode();
		}
		if (InitCardInfo != 0)
		{
			num ^= InitCardInfo.GetHashCode();
		}
		if (CostFixNum != 0)
		{
			num ^= CostFixNum.GetHashCode();
		}
		if (OneCostFixValue != 0)
		{
			num ^= OneCostFixValue.GetHashCode();
		}
		if (SkillPoint2Cost != 0)
		{
			num ^= SkillPoint2Cost.GetHashCode();
		}
		if (HaveContentUpdate.Length != 0)
		{
			num ^= HaveContentUpdate.GetHashCode();
		}
		if (CardSelectItemId != 0)
		{
			num ^= CardSelectItemId.GetHashCode();
		}
		num ^= CardSelectTimesLimit_.GetHashCode();
		if (DecomposeItemId != 0)
		{
			num ^= DecomposeItemId.GetHashCode();
		}
		num ^= ActiveTaskList_.GetHashCode();
		if (ActiveTaskItemId != 0)
		{
			num ^= ActiveTaskItemId.GetHashCode();
		}
		if (ActiveTaskMailId != 0)
		{
			num ^= ActiveTaskMailId.GetHashCode();
		}
		if (ActiveTaskMax != 0)
		{
			num ^= ActiveTaskMax.GetHashCode();
		}
		if (NewChapterStartTimeStr.Length != 0)
		{
			num ^= NewChapterStartTimeStr.GetHashCode();
		}
		if (NewChapterEndTimeStr.Length != 0)
		{
			num ^= NewChapterEndTimeStr.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (TimeDescStrKey.Length != 0)
		{
			num ^= TimeDescStrKey.GetHashCode();
		}
		if (RefreshDescStrKey.Length != 0)
		{
			num ^= RefreshDescStrKey.GetHashCode();
		}
		if (FuZhuanDescStrKey.Length != 0)
		{
			num ^= FuZhuanDescStrKey.GetHashCode();
		}
		if (BossDescStrKey.Length != 0)
		{
			num ^= BossDescStrKey.GetHashCode();
		}
		if (AchDescStrKey.Length != 0)
		{
			num ^= AchDescStrKey.GetHashCode();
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
		if (CardGroupNumMax != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardGroupNumMax);
		}
		if (OriginalCardNumMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(OriginalCardNumMax);
		}
		if (CardGroupCardNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CardGroupCardNum);
		}
		if (CardGroupCharacterCardNum != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CardGroupCharacterCardNum);
		}
		if (CardGroupNameMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CardGroupNameMax);
		}
		if (CardGroupCostMax != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CardGroupCostMax);
		}
		if (CardGroupExportTimeout != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CardGroupExportTimeout);
		}
		if (YaoChenItemId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(YaoChenItemId);
		}
		if (CardDecomposeR != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CardDecomposeR);
		}
		if (CardDecomposeSR != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CardDecomposeSR);
		}
		if (CardDecomposeSSR != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(CardDecomposeSSR);
		}
		if (RollOnceNeedYaoChen != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(RollOnceNeedYaoChen);
		}
		if (RollOnceCardMax != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(RollOnceCardMax);
		}
		if (OriginalCardPoolId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(OriginalCardPoolId);
		}
		if (GuildHallMonsterRefinerMax != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(GuildHallMonsterRefinerMax);
		}
		GuildHallRefreshTime_.WriteTo(_1, _repeated_GuildHallRefreshTime_codec);
		GuildHallRefreshEventIds_.WriteTo(_1, _repeated_GuildHallRefreshEventIds_codec);
		DailyItemGrantRefresh_.WriteTo(_1, _repeated_DailyItemGrantRefresh_codec);
		if (GuildHallOneCardWeight != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(GuildHallOneCardWeight);
		}
		if (MonsterRefinerLeaveWeight != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(MonsterRefinerLeaveWeight);
		}
		if (MonsterRefinerLeaveRestore != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(MonsterRefinerLeaveRestore);
		}
		if (StoreItem != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(StoreItem);
		}
		if (ScenePath.Length != 0)
		{
			_1.WriteRawTag(202, 1);
			_1.WriteString(ScenePath);
		}
		if (StoreId != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(StoreId);
		}
		if (BossChallengeCharId != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(BossChallengeCharId);
		}
		if (InitCardInfo != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(InitCardInfo);
		}
		if (CostFixNum != 0)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt32(CostFixNum);
		}
		if (OneCostFixValue != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(OneCostFixValue);
		}
		if (SkillPoint2Cost != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(SkillPoint2Cost);
		}
		if (HaveContentUpdate.Length != 0)
		{
			_1.WriteRawTag(130, 2);
			_1.WriteString(HaveContentUpdate);
		}
		if (CardSelectItemId != 0)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteInt32(CardSelectItemId);
		}
		CardSelectTimesLimit_.WriteTo(_1, _repeated_CardSelectTimesLimit_codec);
		if (DecomposeItemId != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(DecomposeItemId);
		}
		ActiveTaskList_.WriteTo(_1, _repeated_ActiveTaskList_codec);
		if (ActiveTaskItemId != 0)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteInt32(ActiveTaskItemId);
		}
		if (ActiveTaskMailId != 0)
		{
			_1.WriteRawTag(176, 2);
			_1.WriteInt32(ActiveTaskMailId);
		}
		if (ActiveTaskMax != 0)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteInt32(ActiveTaskMax);
		}
		if (NewChapterStartTimeStr.Length != 0)
		{
			_1.WriteRawTag(194, 2);
			_1.WriteString(NewChapterStartTimeStr);
		}
		if (NewChapterEndTimeStr.Length != 0)
		{
			_1.WriteRawTag(202, 2);
			_1.WriteString(NewChapterEndTimeStr);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(210, 2);
			_1.WriteString(DescriptionStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(218, 2);
			_1.WriteString(NameStrKey);
		}
		if (TimeDescStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 2);
			_1.WriteString(TimeDescStrKey);
		}
		if (RefreshDescStrKey.Length != 0)
		{
			_1.WriteRawTag(234, 2);
			_1.WriteString(RefreshDescStrKey);
		}
		if (FuZhuanDescStrKey.Length != 0)
		{
			_1.WriteRawTag(242, 2);
			_1.WriteString(FuZhuanDescStrKey);
		}
		if (BossDescStrKey.Length != 0)
		{
			_1.WriteRawTag(250, 2);
			_1.WriteString(BossDescStrKey);
		}
		if (AchDescStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 3);
			_1.WriteString(AchDescStrKey);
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
		if (CardGroupNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupNumMax);
		}
		if (OriginalCardNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginalCardNumMax);
		}
		if (CardGroupCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupCardNum);
		}
		if (CardGroupCharacterCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupCharacterCardNum);
		}
		if (CardGroupNameMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupNameMax);
		}
		if (CardGroupCostMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupCostMax);
		}
		if (CardGroupExportTimeout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupExportTimeout);
		}
		if (YaoChenItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YaoChenItemId);
		}
		if (CardDecomposeR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardDecomposeR);
		}
		if (CardDecomposeSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardDecomposeSR);
		}
		if (CardDecomposeSSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardDecomposeSSR);
		}
		if (RollOnceNeedYaoChen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RollOnceNeedYaoChen);
		}
		if (RollOnceCardMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RollOnceCardMax);
		}
		if (OriginalCardPoolId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OriginalCardPoolId);
		}
		if (GuildHallMonsterRefinerMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuildHallMonsterRefinerMax);
		}
		num += GuildHallRefreshTime_.CalculateSize(_repeated_GuildHallRefreshTime_codec);
		num += GuildHallRefreshEventIds_.CalculateSize(_repeated_GuildHallRefreshEventIds_codec);
		num += DailyItemGrantRefresh_.CalculateSize(_repeated_DailyItemGrantRefresh_codec);
		if (GuildHallOneCardWeight != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuildHallOneCardWeight);
		}
		if (MonsterRefinerLeaveWeight != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MonsterRefinerLeaveWeight);
		}
		if (MonsterRefinerLeaveRestore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MonsterRefinerLeaveRestore);
		}
		if (StoreItem != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreItem);
		}
		if (ScenePath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ScenePath);
		}
		if (StoreId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		if (BossChallengeCharId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BossChallengeCharId);
		}
		if (InitCardInfo != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InitCardInfo);
		}
		if (CostFixNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CostFixNum);
		}
		if (OneCostFixValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OneCostFixValue);
		}
		if (SkillPoint2Cost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillPoint2Cost);
		}
		if (HaveContentUpdate.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HaveContentUpdate);
		}
		if (CardSelectItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CardSelectItemId);
		}
		num += CardSelectTimesLimit_.CalculateSize(_repeated_CardSelectTimesLimit_codec);
		if (DecomposeItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DecomposeItemId);
		}
		num += ActiveTaskList_.CalculateSize(_repeated_ActiveTaskList_codec);
		if (ActiveTaskItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActiveTaskItemId);
		}
		if (ActiveTaskMailId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActiveTaskMailId);
		}
		if (ActiveTaskMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActiveTaskMax);
		}
		if (NewChapterStartTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NewChapterStartTimeStr);
		}
		if (NewChapterEndTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NewChapterEndTimeStr);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (TimeDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TimeDescStrKey);
		}
		if (RefreshDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RefreshDescStrKey);
		}
		if (FuZhuanDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FuZhuanDescStrKey);
		}
		if (BossDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossDescStrKey);
		}
		if (AchDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AchDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenConstInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CardGroupNumMax != 0)
		{
			CardGroupNumMax = _1.CardGroupNumMax;
		}
		if (_1.OriginalCardNumMax != 0)
		{
			OriginalCardNumMax = _1.OriginalCardNumMax;
		}
		if (_1.CardGroupCardNum != 0)
		{
			CardGroupCardNum = _1.CardGroupCardNum;
		}
		if (_1.CardGroupCharacterCardNum != 0)
		{
			CardGroupCharacterCardNum = _1.CardGroupCharacterCardNum;
		}
		if (_1.CardGroupNameMax != 0)
		{
			CardGroupNameMax = _1.CardGroupNameMax;
		}
		if (_1.CardGroupCostMax != 0)
		{
			CardGroupCostMax = _1.CardGroupCostMax;
		}
		if (_1.CardGroupExportTimeout != 0)
		{
			CardGroupExportTimeout = _1.CardGroupExportTimeout;
		}
		if (_1.YaoChenItemId != 0)
		{
			YaoChenItemId = _1.YaoChenItemId;
		}
		if (_1.CardDecomposeR != 0)
		{
			CardDecomposeR = _1.CardDecomposeR;
		}
		if (_1.CardDecomposeSR != 0)
		{
			CardDecomposeSR = _1.CardDecomposeSR;
		}
		if (_1.CardDecomposeSSR != 0)
		{
			CardDecomposeSSR = _1.CardDecomposeSSR;
		}
		if (_1.RollOnceNeedYaoChen != 0)
		{
			RollOnceNeedYaoChen = _1.RollOnceNeedYaoChen;
		}
		if (_1.RollOnceCardMax != 0)
		{
			RollOnceCardMax = _1.RollOnceCardMax;
		}
		if (_1.OriginalCardPoolId != 0)
		{
			OriginalCardPoolId = _1.OriginalCardPoolId;
		}
		if (_1.GuildHallMonsterRefinerMax != 0)
		{
			GuildHallMonsterRefinerMax = _1.GuildHallMonsterRefinerMax;
		}
		if (GuildHallRefreshTime_ == CommonFields.DefaultInts)
		{
			GuildHallRefreshTime_ = CommonFields.TempInts;
			GuildHallRefreshTime_.Add(_1.GuildHallRefreshTime_);
			if (GuildHallRefreshTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GuildHallRefreshTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GuildHallRefreshTime_.Add(_1.GuildHallRefreshTime_);
		}
		if (GuildHallRefreshEventIds_ == CommonFields.DefaultInts)
		{
			GuildHallRefreshEventIds_ = CommonFields.TempInts;
			GuildHallRefreshEventIds_.Add(_1.GuildHallRefreshEventIds_);
			if (GuildHallRefreshEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GuildHallRefreshEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GuildHallRefreshEventIds_.Add(_1.GuildHallRefreshEventIds_);
		}
		if (DailyItemGrantRefresh_ == CommonFields.DefaultDailyItemGrantInfos)
		{
			DailyItemGrantRefresh_ = CommonFields.TempDailyItemGrantInfos;
			DailyItemGrantRefresh_.Add(_1.DailyItemGrantRefresh_);
			if (DailyItemGrantRefresh_.Count != 0)
			{
				CommonFields.TempDailyItemGrantInfos = new RepeatedField<DailyItemGrantInfo>();
			}
			else
			{
				DailyItemGrantRefresh_ = CommonFields.DefaultDailyItemGrantInfos;
			}
		}
		else
		{
			DailyItemGrantRefresh_.Add(_1.DailyItemGrantRefresh_);
		}
		if (_1.GuildHallOneCardWeight != 0)
		{
			GuildHallOneCardWeight = _1.GuildHallOneCardWeight;
		}
		if (_1.MonsterRefinerLeaveWeight != 0)
		{
			MonsterRefinerLeaveWeight = _1.MonsterRefinerLeaveWeight;
		}
		if (_1.MonsterRefinerLeaveRestore != 0)
		{
			MonsterRefinerLeaveRestore = _1.MonsterRefinerLeaveRestore;
		}
		if (_1.StoreItem != 0)
		{
			StoreItem = _1.StoreItem;
		}
		if (_1.ScenePath.Length != 0)
		{
			ScenePath = _1.ScenePath;
		}
		if (_1.StoreId != 0)
		{
			StoreId = _1.StoreId;
		}
		if (_1.BossChallengeCharId != 0)
		{
			BossChallengeCharId = _1.BossChallengeCharId;
		}
		if (_1.InitCardInfo != 0)
		{
			InitCardInfo = _1.InitCardInfo;
		}
		if (_1.CostFixNum != 0)
		{
			CostFixNum = _1.CostFixNum;
		}
		if (_1.OneCostFixValue != 0)
		{
			OneCostFixValue = _1.OneCostFixValue;
		}
		if (_1.SkillPoint2Cost != 0)
		{
			SkillPoint2Cost = _1.SkillPoint2Cost;
		}
		if (_1.HaveContentUpdate.Length != 0)
		{
			HaveContentUpdate = _1.HaveContentUpdate;
		}
		if (_1.CardSelectItemId != 0)
		{
			CardSelectItemId = _1.CardSelectItemId;
		}
		if (CardSelectTimesLimit_ == CommonFields.DefaultInts)
		{
			CardSelectTimesLimit_ = CommonFields.TempInts;
			CardSelectTimesLimit_.Add(_1.CardSelectTimesLimit_);
			if (CardSelectTimesLimit_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardSelectTimesLimit_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardSelectTimesLimit_.Add(_1.CardSelectTimesLimit_);
		}
		if (_1.DecomposeItemId != 0)
		{
			DecomposeItemId = _1.DecomposeItemId;
		}
		if (ActiveTaskList_ == CommonFields.DefaultInts)
		{
			ActiveTaskList_ = CommonFields.TempInts;
			ActiveTaskList_.Add(_1.ActiveTaskList_);
			if (ActiveTaskList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActiveTaskList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActiveTaskList_.Add(_1.ActiveTaskList_);
		}
		if (_1.ActiveTaskItemId != 0)
		{
			ActiveTaskItemId = _1.ActiveTaskItemId;
		}
		if (_1.ActiveTaskMailId != 0)
		{
			ActiveTaskMailId = _1.ActiveTaskMailId;
		}
		if (_1.ActiveTaskMax != 0)
		{
			ActiveTaskMax = _1.ActiveTaskMax;
		}
		if (_1.NewChapterStartTimeStr.Length != 0)
		{
			NewChapterStartTimeStr = _1.NewChapterStartTimeStr;
		}
		if (_1.NewChapterEndTimeStr.Length != 0)
		{
			NewChapterEndTimeStr = _1.NewChapterEndTimeStr;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.TimeDescStrKey.Length != 0)
		{
			TimeDescStrKey = _1.TimeDescStrKey;
		}
		if (_1.RefreshDescStrKey.Length != 0)
		{
			RefreshDescStrKey = _1.RefreshDescStrKey;
		}
		if (_1.FuZhuanDescStrKey.Length != 0)
		{
			FuZhuanDescStrKey = _1.FuZhuanDescStrKey;
		}
		if (_1.BossDescStrKey.Length != 0)
		{
			BossDescStrKey = _1.BossDescStrKey;
		}
		if (_1.AchDescStrKey.Length != 0)
		{
			AchDescStrKey = _1.AchDescStrKey;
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
				CardGroupNumMax = _1.ReadInt32();
				break;
			case 32u:
				OriginalCardNumMax = _1.ReadInt32();
				break;
			case 40u:
				CardGroupCardNum = _1.ReadInt32();
				break;
			case 48u:
				CardGroupCharacterCardNum = _1.ReadInt32();
				break;
			case 56u:
				CardGroupNameMax = _1.ReadInt32();
				break;
			case 64u:
				CardGroupCostMax = _1.ReadInt32();
				break;
			case 72u:
				CardGroupExportTimeout = _1.ReadInt32();
				break;
			case 80u:
				YaoChenItemId = _1.ReadInt32();
				break;
			case 88u:
				CardDecomposeR = _1.ReadInt32();
				break;
			case 96u:
				CardDecomposeSR = _1.ReadInt32();
				break;
			case 104u:
				CardDecomposeSSR = _1.ReadInt32();
				break;
			case 112u:
				RollOnceNeedYaoChen = _1.ReadInt32();
				break;
			case 120u:
				RollOnceCardMax = _1.ReadInt32();
				break;
			case 128u:
				OriginalCardPoolId = _1.ReadInt32();
				break;
			case 136u:
				GuildHallMonsterRefinerMax = _1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (GuildHallRefreshTime_ == CommonFields.DefaultInts)
				{
					GuildHallRefreshTime_ = CommonFields.TempInts;
					GuildHallRefreshTime_.AddEntriesFrom(_1, _repeated_GuildHallRefreshTime_codec);
					if (GuildHallRefreshTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GuildHallRefreshTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GuildHallRefreshTime_.AddEntriesFrom(_1, _repeated_GuildHallRefreshTime_codec);
				}
				break;
			case 152u:
			case 154u:
				if (GuildHallRefreshEventIds_ == CommonFields.DefaultInts)
				{
					GuildHallRefreshEventIds_ = CommonFields.TempInts;
					GuildHallRefreshEventIds_.AddEntriesFrom(_1, _repeated_GuildHallRefreshEventIds_codec);
					if (GuildHallRefreshEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GuildHallRefreshEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GuildHallRefreshEventIds_.AddEntriesFrom(_1, _repeated_GuildHallRefreshEventIds_codec);
				}
				break;
			case 162u:
				if (DailyItemGrantRefresh_ == CommonFields.DefaultDailyItemGrantInfos)
				{
					DailyItemGrantRefresh_ = CommonFields.TempDailyItemGrantInfos;
					DailyItemGrantRefresh_.AddEntriesFrom(_1, _repeated_DailyItemGrantRefresh_codec);
					if (DailyItemGrantRefresh_.Count != 0)
					{
						CommonFields.TempDailyItemGrantInfos = new RepeatedField<DailyItemGrantInfo>();
					}
					else
					{
						DailyItemGrantRefresh_ = CommonFields.DefaultDailyItemGrantInfos;
					}
				}
				else
				{
					DailyItemGrantRefresh_.AddEntriesFrom(_1, _repeated_DailyItemGrantRefresh_codec);
				}
				break;
			case 168u:
				GuildHallOneCardWeight = _1.ReadInt32();
				break;
			case 176u:
				MonsterRefinerLeaveWeight = _1.ReadInt32();
				break;
			case 184u:
				MonsterRefinerLeaveRestore = _1.ReadInt32();
				break;
			case 192u:
				StoreItem = _1.ReadInt32();
				break;
			case 202u:
				ScenePath = string.Intern(_1.ReadString());
				break;
			case 208u:
				StoreId = _1.ReadInt32();
				break;
			case 216u:
				BossChallengeCharId = _1.ReadInt32();
				break;
			case 224u:
				InitCardInfo = _1.ReadInt32();
				break;
			case 232u:
				CostFixNum = _1.ReadInt32();
				break;
			case 240u:
				OneCostFixValue = _1.ReadInt32();
				break;
			case 248u:
				SkillPoint2Cost = _1.ReadInt32();
				break;
			case 258u:
				HaveContentUpdate = string.Intern(_1.ReadString());
				break;
			case 264u:
				CardSelectItemId = _1.ReadInt32();
				break;
			case 272u:
			case 274u:
				if (CardSelectTimesLimit_ == CommonFields.DefaultInts)
				{
					CardSelectTimesLimit_ = CommonFields.TempInts;
					CardSelectTimesLimit_.AddEntriesFrom(_1, _repeated_CardSelectTimesLimit_codec);
					if (CardSelectTimesLimit_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardSelectTimesLimit_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardSelectTimesLimit_.AddEntriesFrom(_1, _repeated_CardSelectTimesLimit_codec);
				}
				break;
			case 280u:
				DecomposeItemId = _1.ReadInt32();
				break;
			case 288u:
			case 290u:
				if (ActiveTaskList_ == CommonFields.DefaultInts)
				{
					ActiveTaskList_ = CommonFields.TempInts;
					ActiveTaskList_.AddEntriesFrom(_1, _repeated_ActiveTaskList_codec);
					if (ActiveTaskList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActiveTaskList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActiveTaskList_.AddEntriesFrom(_1, _repeated_ActiveTaskList_codec);
				}
				break;
			case 296u:
				ActiveTaskItemId = _1.ReadInt32();
				break;
			case 304u:
				ActiveTaskMailId = _1.ReadInt32();
				break;
			case 312u:
				ActiveTaskMax = _1.ReadInt32();
				break;
			case 322u:
				NewChapterStartTimeStr = string.Intern(_1.ReadString());
				break;
			case 330u:
				NewChapterEndTimeStr = string.Intern(_1.ReadString());
				break;
			case 338u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			case 346u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 354u:
				TimeDescStrKey = string.Intern(_1.ReadString());
				break;
			case 362u:
				RefreshDescStrKey = string.Intern(_1.ReadString());
				break;
			case 370u:
				FuZhuanDescStrKey = string.Intern(_1.ReadString());
				break;
			case 378u:
				BossDescStrKey = string.Intern(_1.ReadString());
				break;
			case 386u:
				AchDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
