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

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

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

	public string BossChallengeName => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string TimeDesc => ConfigDataUtils._0024Shb(TimeDescStrKey);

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

	public string RefreshDesc => ConfigDataUtils._0024Shb(RefreshDescStrKey);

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

	public string FuZhuanDesc => ConfigDataUtils._0024Shb(FuZhuanDescStrKey);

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

	public string BossDesc => ConfigDataUtils._0024Shb(BossDescStrKey);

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

	public string AchDesc => ConfigDataUtils._0024Shb(AchDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenConstInfo(ConfigDataSouShenConstInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardGroupNumMax_ = p1.CardGroupNumMax_;
		OriginalCardNumMax_ = p1.OriginalCardNumMax_;
		CardGroupCardNum_ = p1.CardGroupCardNum_;
		CardGroupCharacterCardNum_ = p1.CardGroupCharacterCardNum_;
		CardGroupNameMax_ = p1.CardGroupNameMax_;
		CardGroupCostMax_ = p1.CardGroupCostMax_;
		CardGroupExportTimeout_ = p1.CardGroupExportTimeout_;
		YaoChenItemId_ = p1.YaoChenItemId_;
		CardDecomposeR_ = p1.CardDecomposeR_;
		CardDecomposeSR_ = p1.CardDecomposeSR_;
		CardDecomposeSSR_ = p1.CardDecomposeSSR_;
		RollOnceNeedYaoChen_ = p1.RollOnceNeedYaoChen_;
		RollOnceCardMax_ = p1.RollOnceCardMax_;
		OriginalCardPoolId_ = p1.OriginalCardPoolId_;
		GuildHallMonsterRefinerMax_ = p1.GuildHallMonsterRefinerMax_;
		GuildHallRefreshTime_ = p1.GuildHallRefreshTime_.Clone();
		GuildHallRefreshEventIds_ = p1.GuildHallRefreshEventIds_.Clone();
		DailyItemGrantRefresh_ = p1.DailyItemGrantRefresh_.Clone();
		GuildHallOneCardWeight_ = p1.GuildHallOneCardWeight_;
		MonsterRefinerLeaveWeight_ = p1.MonsterRefinerLeaveWeight_;
		MonsterRefinerLeaveRestore_ = p1.MonsterRefinerLeaveRestore_;
		StoreItem_ = p1.StoreItem_;
		ScenePath_ = p1.ScenePath_;
		StoreId_ = p1.StoreId_;
		BossChallengeCharId_ = p1.BossChallengeCharId_;
		InitCardInfo_ = p1.InitCardInfo_;
		CostFixNum_ = p1.CostFixNum_;
		OneCostFixValue_ = p1.OneCostFixValue_;
		SkillPoint2Cost_ = p1.SkillPoint2Cost_;
		HaveContentUpdate_ = p1.HaveContentUpdate_;
		CardSelectItemId_ = p1.CardSelectItemId_;
		CardSelectTimesLimit_ = p1.CardSelectTimesLimit_.Clone();
		DecomposeItemId_ = p1.DecomposeItemId_;
		ActiveTaskList_ = p1.ActiveTaskList_.Clone();
		ActiveTaskItemId_ = p1.ActiveTaskItemId_;
		ActiveTaskMailId_ = p1.ActiveTaskMailId_;
		ActiveTaskMax_ = p1.ActiveTaskMax_;
		NewChapterStartTimeStr_ = p1.NewChapterStartTimeStr_;
		NewChapterEndTimeStr_ = p1.NewChapterEndTimeStr_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		TimeDescStrKey_ = p1.TimeDescStrKey_;
		RefreshDescStrKey_ = p1.RefreshDescStrKey_;
		FuZhuanDescStrKey_ = p1.FuZhuanDescStrKey_;
		BossDescStrKey_ = p1.BossDescStrKey_;
		AchDescStrKey_ = p1.AchDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenConstInfo Clone()
	{
		return new ConfigDataSouShenConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenConstInfo p1)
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
		if (CardGroupNumMax != p1.CardGroupNumMax)
		{
			return false;
		}
		if (OriginalCardNumMax != p1.OriginalCardNumMax)
		{
			return false;
		}
		if (CardGroupCardNum != p1.CardGroupCardNum)
		{
			return false;
		}
		if (CardGroupCharacterCardNum != p1.CardGroupCharacterCardNum)
		{
			return false;
		}
		if (CardGroupNameMax != p1.CardGroupNameMax)
		{
			return false;
		}
		if (CardGroupCostMax != p1.CardGroupCostMax)
		{
			return false;
		}
		if (CardGroupExportTimeout != p1.CardGroupExportTimeout)
		{
			return false;
		}
		if (YaoChenItemId != p1.YaoChenItemId)
		{
			return false;
		}
		if (CardDecomposeR != p1.CardDecomposeR)
		{
			return false;
		}
		if (CardDecomposeSR != p1.CardDecomposeSR)
		{
			return false;
		}
		if (CardDecomposeSSR != p1.CardDecomposeSSR)
		{
			return false;
		}
		if (RollOnceNeedYaoChen != p1.RollOnceNeedYaoChen)
		{
			return false;
		}
		if (RollOnceCardMax != p1.RollOnceCardMax)
		{
			return false;
		}
		if (OriginalCardPoolId != p1.OriginalCardPoolId)
		{
			return false;
		}
		if (GuildHallMonsterRefinerMax != p1.GuildHallMonsterRefinerMax)
		{
			return false;
		}
		if (!GuildHallRefreshTime_.Equals(p1.GuildHallRefreshTime_))
		{
			return false;
		}
		if (!GuildHallRefreshEventIds_.Equals(p1.GuildHallRefreshEventIds_))
		{
			return false;
		}
		if (!DailyItemGrantRefresh_.Equals(p1.DailyItemGrantRefresh_))
		{
			return false;
		}
		if (GuildHallOneCardWeight != p1.GuildHallOneCardWeight)
		{
			return false;
		}
		if (MonsterRefinerLeaveWeight != p1.MonsterRefinerLeaveWeight)
		{
			return false;
		}
		if (MonsterRefinerLeaveRestore != p1.MonsterRefinerLeaveRestore)
		{
			return false;
		}
		if (StoreItem != p1.StoreItem)
		{
			return false;
		}
		if (ScenePath != p1.ScenePath)
		{
			return false;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (BossChallengeCharId != p1.BossChallengeCharId)
		{
			return false;
		}
		if (InitCardInfo != p1.InitCardInfo)
		{
			return false;
		}
		if (CostFixNum != p1.CostFixNum)
		{
			return false;
		}
		if (OneCostFixValue != p1.OneCostFixValue)
		{
			return false;
		}
		if (SkillPoint2Cost != p1.SkillPoint2Cost)
		{
			return false;
		}
		if (HaveContentUpdate != p1.HaveContentUpdate)
		{
			return false;
		}
		if (CardSelectItemId != p1.CardSelectItemId)
		{
			return false;
		}
		if (!CardSelectTimesLimit_.Equals(p1.CardSelectTimesLimit_))
		{
			return false;
		}
		if (DecomposeItemId != p1.DecomposeItemId)
		{
			return false;
		}
		if (!ActiveTaskList_.Equals(p1.ActiveTaskList_))
		{
			return false;
		}
		if (ActiveTaskItemId != p1.ActiveTaskItemId)
		{
			return false;
		}
		if (ActiveTaskMailId != p1.ActiveTaskMailId)
		{
			return false;
		}
		if (ActiveTaskMax != p1.ActiveTaskMax)
		{
			return false;
		}
		if (NewChapterStartTimeStr != p1.NewChapterStartTimeStr)
		{
			return false;
		}
		if (NewChapterEndTimeStr != p1.NewChapterEndTimeStr)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (TimeDescStrKey != p1.TimeDescStrKey)
		{
			return false;
		}
		if (RefreshDescStrKey != p1.RefreshDescStrKey)
		{
			return false;
		}
		if (FuZhuanDescStrKey != p1.FuZhuanDescStrKey)
		{
			return false;
		}
		if (BossDescStrKey != p1.BossDescStrKey)
		{
			return false;
		}
		if (AchDescStrKey != p1.AchDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CardGroupNumMax != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardGroupNumMax);
		}
		if (OriginalCardNumMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(OriginalCardNumMax);
		}
		if (CardGroupCardNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CardGroupCardNum);
		}
		if (CardGroupCharacterCardNum != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CardGroupCharacterCardNum);
		}
		if (CardGroupNameMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CardGroupNameMax);
		}
		if (CardGroupCostMax != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CardGroupCostMax);
		}
		if (CardGroupExportTimeout != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CardGroupExportTimeout);
		}
		if (YaoChenItemId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(YaoChenItemId);
		}
		if (CardDecomposeR != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CardDecomposeR);
		}
		if (CardDecomposeSR != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CardDecomposeSR);
		}
		if (CardDecomposeSSR != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CardDecomposeSSR);
		}
		if (RollOnceNeedYaoChen != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(RollOnceNeedYaoChen);
		}
		if (RollOnceCardMax != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(RollOnceCardMax);
		}
		if (OriginalCardPoolId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(OriginalCardPoolId);
		}
		if (GuildHallMonsterRefinerMax != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(GuildHallMonsterRefinerMax);
		}
		GuildHallRefreshTime_.WriteTo(p1, _repeated_GuildHallRefreshTime_codec);
		GuildHallRefreshEventIds_.WriteTo(p1, _repeated_GuildHallRefreshEventIds_codec);
		DailyItemGrantRefresh_.WriteTo(p1, _repeated_DailyItemGrantRefresh_codec);
		if (GuildHallOneCardWeight != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(GuildHallOneCardWeight);
		}
		if (MonsterRefinerLeaveWeight != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(MonsterRefinerLeaveWeight);
		}
		if (MonsterRefinerLeaveRestore != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(MonsterRefinerLeaveRestore);
		}
		if (StoreItem != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(StoreItem);
		}
		if (ScenePath.Length != 0)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteString(ScenePath);
		}
		if (StoreId != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(StoreId);
		}
		if (BossChallengeCharId != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(BossChallengeCharId);
		}
		if (InitCardInfo != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(InitCardInfo);
		}
		if (CostFixNum != 0)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt32(CostFixNum);
		}
		if (OneCostFixValue != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(OneCostFixValue);
		}
		if (SkillPoint2Cost != 0)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteInt32(SkillPoint2Cost);
		}
		if (HaveContentUpdate.Length != 0)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteString(HaveContentUpdate);
		}
		if (CardSelectItemId != 0)
		{
			p1.WriteRawTag(136, 2);
			p1.WriteInt32(CardSelectItemId);
		}
		CardSelectTimesLimit_.WriteTo(p1, _repeated_CardSelectTimesLimit_codec);
		if (DecomposeItemId != 0)
		{
			p1.WriteRawTag(152, 2);
			p1.WriteInt32(DecomposeItemId);
		}
		ActiveTaskList_.WriteTo(p1, _repeated_ActiveTaskList_codec);
		if (ActiveTaskItemId != 0)
		{
			p1.WriteRawTag(168, 2);
			p1.WriteInt32(ActiveTaskItemId);
		}
		if (ActiveTaskMailId != 0)
		{
			p1.WriteRawTag(176, 2);
			p1.WriteInt32(ActiveTaskMailId);
		}
		if (ActiveTaskMax != 0)
		{
			p1.WriteRawTag(184, 2);
			p1.WriteInt32(ActiveTaskMax);
		}
		if (NewChapterStartTimeStr.Length != 0)
		{
			p1.WriteRawTag(194, 2);
			p1.WriteString(NewChapterStartTimeStr);
		}
		if (NewChapterEndTimeStr.Length != 0)
		{
			p1.WriteRawTag(202, 2);
			p1.WriteString(NewChapterEndTimeStr);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(210, 2);
			p1.WriteString(DescriptionStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(218, 2);
			p1.WriteString(NameStrKey);
		}
		if (TimeDescStrKey.Length != 0)
		{
			p1.WriteRawTag(226, 2);
			p1.WriteString(TimeDescStrKey);
		}
		if (RefreshDescStrKey.Length != 0)
		{
			p1.WriteRawTag(234, 2);
			p1.WriteString(RefreshDescStrKey);
		}
		if (FuZhuanDescStrKey.Length != 0)
		{
			p1.WriteRawTag(242, 2);
			p1.WriteString(FuZhuanDescStrKey);
		}
		if (BossDescStrKey.Length != 0)
		{
			p1.WriteRawTag(250, 2);
			p1.WriteString(BossDescStrKey);
		}
		if (AchDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 3);
			p1.WriteString(AchDescStrKey);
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
	public void MergeFrom(ConfigDataSouShenConstInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CardGroupNumMax != 0)
		{
			CardGroupNumMax = p1.CardGroupNumMax;
		}
		if (p1.OriginalCardNumMax != 0)
		{
			OriginalCardNumMax = p1.OriginalCardNumMax;
		}
		if (p1.CardGroupCardNum != 0)
		{
			CardGroupCardNum = p1.CardGroupCardNum;
		}
		if (p1.CardGroupCharacterCardNum != 0)
		{
			CardGroupCharacterCardNum = p1.CardGroupCharacterCardNum;
		}
		if (p1.CardGroupNameMax != 0)
		{
			CardGroupNameMax = p1.CardGroupNameMax;
		}
		if (p1.CardGroupCostMax != 0)
		{
			CardGroupCostMax = p1.CardGroupCostMax;
		}
		if (p1.CardGroupExportTimeout != 0)
		{
			CardGroupExportTimeout = p1.CardGroupExportTimeout;
		}
		if (p1.YaoChenItemId != 0)
		{
			YaoChenItemId = p1.YaoChenItemId;
		}
		if (p1.CardDecomposeR != 0)
		{
			CardDecomposeR = p1.CardDecomposeR;
		}
		if (p1.CardDecomposeSR != 0)
		{
			CardDecomposeSR = p1.CardDecomposeSR;
		}
		if (p1.CardDecomposeSSR != 0)
		{
			CardDecomposeSSR = p1.CardDecomposeSSR;
		}
		if (p1.RollOnceNeedYaoChen != 0)
		{
			RollOnceNeedYaoChen = p1.RollOnceNeedYaoChen;
		}
		if (p1.RollOnceCardMax != 0)
		{
			RollOnceCardMax = p1.RollOnceCardMax;
		}
		if (p1.OriginalCardPoolId != 0)
		{
			OriginalCardPoolId = p1.OriginalCardPoolId;
		}
		if (p1.GuildHallMonsterRefinerMax != 0)
		{
			GuildHallMonsterRefinerMax = p1.GuildHallMonsterRefinerMax;
		}
		if (GuildHallRefreshTime_ == CommonFields.DefaultInts)
		{
			GuildHallRefreshTime_ = CommonFields.TempInts;
			GuildHallRefreshTime_.Add(p1.GuildHallRefreshTime_);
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
			GuildHallRefreshTime_.Add(p1.GuildHallRefreshTime_);
		}
		if (GuildHallRefreshEventIds_ == CommonFields.DefaultInts)
		{
			GuildHallRefreshEventIds_ = CommonFields.TempInts;
			GuildHallRefreshEventIds_.Add(p1.GuildHallRefreshEventIds_);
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
			GuildHallRefreshEventIds_.Add(p1.GuildHallRefreshEventIds_);
		}
		if (DailyItemGrantRefresh_ == CommonFields.DefaultDailyItemGrantInfos)
		{
			DailyItemGrantRefresh_ = CommonFields.TempDailyItemGrantInfos;
			DailyItemGrantRefresh_.Add(p1.DailyItemGrantRefresh_);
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
			DailyItemGrantRefresh_.Add(p1.DailyItemGrantRefresh_);
		}
		if (p1.GuildHallOneCardWeight != 0)
		{
			GuildHallOneCardWeight = p1.GuildHallOneCardWeight;
		}
		if (p1.MonsterRefinerLeaveWeight != 0)
		{
			MonsterRefinerLeaveWeight = p1.MonsterRefinerLeaveWeight;
		}
		if (p1.MonsterRefinerLeaveRestore != 0)
		{
			MonsterRefinerLeaveRestore = p1.MonsterRefinerLeaveRestore;
		}
		if (p1.StoreItem != 0)
		{
			StoreItem = p1.StoreItem;
		}
		if (p1.ScenePath.Length != 0)
		{
			ScenePath = p1.ScenePath;
		}
		if (p1.StoreId != 0)
		{
			StoreId = p1.StoreId;
		}
		if (p1.BossChallengeCharId != 0)
		{
			BossChallengeCharId = p1.BossChallengeCharId;
		}
		if (p1.InitCardInfo != 0)
		{
			InitCardInfo = p1.InitCardInfo;
		}
		if (p1.CostFixNum != 0)
		{
			CostFixNum = p1.CostFixNum;
		}
		if (p1.OneCostFixValue != 0)
		{
			OneCostFixValue = p1.OneCostFixValue;
		}
		if (p1.SkillPoint2Cost != 0)
		{
			SkillPoint2Cost = p1.SkillPoint2Cost;
		}
		if (p1.HaveContentUpdate.Length != 0)
		{
			HaveContentUpdate = p1.HaveContentUpdate;
		}
		if (p1.CardSelectItemId != 0)
		{
			CardSelectItemId = p1.CardSelectItemId;
		}
		if (CardSelectTimesLimit_ == CommonFields.DefaultInts)
		{
			CardSelectTimesLimit_ = CommonFields.TempInts;
			CardSelectTimesLimit_.Add(p1.CardSelectTimesLimit_);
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
			CardSelectTimesLimit_.Add(p1.CardSelectTimesLimit_);
		}
		if (p1.DecomposeItemId != 0)
		{
			DecomposeItemId = p1.DecomposeItemId;
		}
		if (ActiveTaskList_ == CommonFields.DefaultInts)
		{
			ActiveTaskList_ = CommonFields.TempInts;
			ActiveTaskList_.Add(p1.ActiveTaskList_);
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
			ActiveTaskList_.Add(p1.ActiveTaskList_);
		}
		if (p1.ActiveTaskItemId != 0)
		{
			ActiveTaskItemId = p1.ActiveTaskItemId;
		}
		if (p1.ActiveTaskMailId != 0)
		{
			ActiveTaskMailId = p1.ActiveTaskMailId;
		}
		if (p1.ActiveTaskMax != 0)
		{
			ActiveTaskMax = p1.ActiveTaskMax;
		}
		if (p1.NewChapterStartTimeStr.Length != 0)
		{
			NewChapterStartTimeStr = p1.NewChapterStartTimeStr;
		}
		if (p1.NewChapterEndTimeStr.Length != 0)
		{
			NewChapterEndTimeStr = p1.NewChapterEndTimeStr;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.TimeDescStrKey.Length != 0)
		{
			TimeDescStrKey = p1.TimeDescStrKey;
		}
		if (p1.RefreshDescStrKey.Length != 0)
		{
			RefreshDescStrKey = p1.RefreshDescStrKey;
		}
		if (p1.FuZhuanDescStrKey.Length != 0)
		{
			FuZhuanDescStrKey = p1.FuZhuanDescStrKey;
		}
		if (p1.BossDescStrKey.Length != 0)
		{
			BossDescStrKey = p1.BossDescStrKey;
		}
		if (p1.AchDescStrKey.Length != 0)
		{
			AchDescStrKey = p1.AchDescStrKey;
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
				CardGroupNumMax = p1.ReadInt32();
				break;
			case 32u:
				OriginalCardNumMax = p1.ReadInt32();
				break;
			case 40u:
				CardGroupCardNum = p1.ReadInt32();
				break;
			case 48u:
				CardGroupCharacterCardNum = p1.ReadInt32();
				break;
			case 56u:
				CardGroupNameMax = p1.ReadInt32();
				break;
			case 64u:
				CardGroupCostMax = p1.ReadInt32();
				break;
			case 72u:
				CardGroupExportTimeout = p1.ReadInt32();
				break;
			case 80u:
				YaoChenItemId = p1.ReadInt32();
				break;
			case 88u:
				CardDecomposeR = p1.ReadInt32();
				break;
			case 96u:
				CardDecomposeSR = p1.ReadInt32();
				break;
			case 104u:
				CardDecomposeSSR = p1.ReadInt32();
				break;
			case 112u:
				RollOnceNeedYaoChen = p1.ReadInt32();
				break;
			case 120u:
				RollOnceCardMax = p1.ReadInt32();
				break;
			case 128u:
				OriginalCardPoolId = p1.ReadInt32();
				break;
			case 136u:
				GuildHallMonsterRefinerMax = p1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (GuildHallRefreshTime_ == CommonFields.DefaultInts)
				{
					GuildHallRefreshTime_ = CommonFields.TempInts;
					GuildHallRefreshTime_.AddEntriesFrom(p1, _repeated_GuildHallRefreshTime_codec);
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
					GuildHallRefreshTime_.AddEntriesFrom(p1, _repeated_GuildHallRefreshTime_codec);
				}
				break;
			case 152u:
			case 154u:
				if (GuildHallRefreshEventIds_ == CommonFields.DefaultInts)
				{
					GuildHallRefreshEventIds_ = CommonFields.TempInts;
					GuildHallRefreshEventIds_.AddEntriesFrom(p1, _repeated_GuildHallRefreshEventIds_codec);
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
					GuildHallRefreshEventIds_.AddEntriesFrom(p1, _repeated_GuildHallRefreshEventIds_codec);
				}
				break;
			case 162u:
				if (DailyItemGrantRefresh_ == CommonFields.DefaultDailyItemGrantInfos)
				{
					DailyItemGrantRefresh_ = CommonFields.TempDailyItemGrantInfos;
					DailyItemGrantRefresh_.AddEntriesFrom(p1, _repeated_DailyItemGrantRefresh_codec);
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
					DailyItemGrantRefresh_.AddEntriesFrom(p1, _repeated_DailyItemGrantRefresh_codec);
				}
				break;
			case 168u:
				GuildHallOneCardWeight = p1.ReadInt32();
				break;
			case 176u:
				MonsterRefinerLeaveWeight = p1.ReadInt32();
				break;
			case 184u:
				MonsterRefinerLeaveRestore = p1.ReadInt32();
				break;
			case 192u:
				StoreItem = p1.ReadInt32();
				break;
			case 202u:
				ScenePath = string.Intern(p1.ReadString());
				break;
			case 208u:
				StoreId = p1.ReadInt32();
				break;
			case 216u:
				BossChallengeCharId = p1.ReadInt32();
				break;
			case 224u:
				InitCardInfo = p1.ReadInt32();
				break;
			case 232u:
				CostFixNum = p1.ReadInt32();
				break;
			case 240u:
				OneCostFixValue = p1.ReadInt32();
				break;
			case 248u:
				SkillPoint2Cost = p1.ReadInt32();
				break;
			case 258u:
				HaveContentUpdate = string.Intern(p1.ReadString());
				break;
			case 264u:
				CardSelectItemId = p1.ReadInt32();
				break;
			case 272u:
			case 274u:
				if (CardSelectTimesLimit_ == CommonFields.DefaultInts)
				{
					CardSelectTimesLimit_ = CommonFields.TempInts;
					CardSelectTimesLimit_.AddEntriesFrom(p1, _repeated_CardSelectTimesLimit_codec);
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
					CardSelectTimesLimit_.AddEntriesFrom(p1, _repeated_CardSelectTimesLimit_codec);
				}
				break;
			case 280u:
				DecomposeItemId = p1.ReadInt32();
				break;
			case 288u:
			case 290u:
				if (ActiveTaskList_ == CommonFields.DefaultInts)
				{
					ActiveTaskList_ = CommonFields.TempInts;
					ActiveTaskList_.AddEntriesFrom(p1, _repeated_ActiveTaskList_codec);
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
					ActiveTaskList_.AddEntriesFrom(p1, _repeated_ActiveTaskList_codec);
				}
				break;
			case 296u:
				ActiveTaskItemId = p1.ReadInt32();
				break;
			case 304u:
				ActiveTaskMailId = p1.ReadInt32();
				break;
			case 312u:
				ActiveTaskMax = p1.ReadInt32();
				break;
			case 322u:
				NewChapterStartTimeStr = string.Intern(p1.ReadString());
				break;
			case 330u:
				NewChapterEndTimeStr = string.Intern(p1.ReadString());
				break;
			case 338u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			case 346u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 354u:
				TimeDescStrKey = string.Intern(p1.ReadString());
				break;
			case 362u:
				RefreshDescStrKey = string.Intern(p1.ReadString());
				break;
			case 370u:
				FuZhuanDescStrKey = string.Intern(p1.ReadString());
				break;
			case 378u:
				BossDescStrKey = string.Intern(p1.ReadString());
				break;
			case 386u:
				AchDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
