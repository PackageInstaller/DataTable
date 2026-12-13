using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationEntryInfo : IMessage<ConfigDataGDTribulationEntryInfo>, IMessage, IEquatable<ConfigDataGDTribulationEntryInfo>, IDeepCloneable<ConfigDataGDTribulationEntryInfo>
{
	public Dictionary<int, ConfigDataGDTribulationLevelInfo> EntryLevels = new Dictionary<int, ConfigDataGDTribulationLevelInfo>();

	public List<int> BossBattleLevelIds = new List<int>();

	public List<int> ChallengeBattleLevelIds = new List<int>();

	private static Dictionary<int, ConfigDataGDTribulationEntryInfo> s_activityId2EntryInfos = new Dictionary<int, ConfigDataGDTribulationEntryInfo>();

	private static readonly MessageParser<ConfigDataGDTribulationEntryInfo> _parser = new MessageParser<ConfigDataGDTribulationEntryInfo>(() => new ConfigDataGDTribulationEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsResidentFieldNumber = 3;

	private bool IsResident_;

	public const int KillEffectIdFieldNumber = 4;

	private int KillEffectId_;

	public const int ActivityIDFieldNumber = 5;

	private int ActivityID_;

	public const int LeveldsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Levelds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Levelds_ = CommonFields.DefaultInts;

	public const int FaBaoSetupFieldNumber = 7;

	private int FaBaoSetup_;

	public const int SPItemIDFieldNumber = 8;

	private int SPItemID_;

	public const int SPCharSetupFieldNumber = 9;

	private int SPCharSetup_;

	public const int TreasureIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_TreasureIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> TreasureIds_ = CommonFields.DefaultInts;

	public const int BossCreditGroupIdFieldNumber = 11;

	private int BossCreditGroupId_;

	public const int SeaonRankRewardGroupIDFieldNumber = 12;

	private int SeaonRankRewardGroupID_;

	public const int BossBattleRankTypeFieldNumber = 13;

	private RankingListType BossBattleRankType_;

	public const int ESTypeFieldNumber = 14;

	private EquipSeparatorType ESType_;

	public const int TianDiJourneyIcon1FieldNumber = 15;

	private string TianDiJourneyIcon1_ = "";

	public const int TianDiJourneyIcon2FieldNumber = 16;

	private string TianDiJourneyIcon2_ = "";

	public const int CloudUnlockInfoListFieldNumber = 17;

	private static readonly FieldCodec<GDTCloudUnlockInfo> _repeated_CloudUnlockInfoList_codec = FieldCodec.ForMessage(138u, GDTCloudUnlockInfo.Parser);

	private RepeatedField<GDTCloudUnlockInfo> CloudUnlockInfoList_ = CommonFields.DefaultGDTCloudUnlockInfos;

	public const int MapResPathFieldNumber = 18;

	private string MapResPath_ = "";

	public const int BossMapResPathFieldNumber = 19;

	private string BossMapResPath_ = "";

	public const int TypeFieldNumber = 20;

	private int Type_;

	public const int MapFxGroupIdFieldNumber = 21;

	private int MapFxGroupId_;

	public const int BossChallengeFxGroupIdFieldNumber = 22;

	private int BossChallengeFxGroupId_;

	public const int Scene3DItemGroupIdFieldNumber = 23;

	private int Scene3DItemGroupId_;

	public const int DialogBeforeIdFieldNumber = 24;

	private int DialogBeforeId_;

	public const int LeaderBtnUnlockCondFieldNumber = 25;

	private static readonly FieldCodec<ConditionInfo> _repeated_LeaderBtnUnlockCond_codec = FieldCodec.ForMessage(202u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> LeaderBtnUnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int LeaderIdsFieldNumber = 26;

	private static readonly FieldCodec<int> _repeated_LeaderIds_codec = FieldCodec.ForInt32(210u);

	private RepeatedField<int> LeaderIds_ = CommonFields.DefaultInts;

	public const int DefaultLeaderIdFieldNumber = 27;

	private int DefaultLeaderId_;

	public const int NameStrKeyFieldNumber = 28;

	private string NameStrKey_ = "";

	public ConfigDataGDTribulationSPCharSetupInfo SPCharSetupCfg { get; set; }

	public ConfigDataGDTribulationFaBaoSetupInfo FaBaoSetupCfg { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsResident
	{
		get
		{
			return IsResident_;
		}
		set
		{
			IsResident_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillEffectId
	{
		get
		{
			return KillEffectId_;
		}
		set
		{
			KillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Levelds => Levelds_;

	[DebuggerNonUserCode]
	public int FaBaoSetup
	{
		get
		{
			return FaBaoSetup_;
		}
		set
		{
			FaBaoSetup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SPItemID
	{
		get
		{
			return SPItemID_;
		}
		set
		{
			SPItemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SPCharSetup
	{
		get
		{
			return SPCharSetup_;
		}
		set
		{
			SPCharSetup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureIds => TreasureIds_;

	[DebuggerNonUserCode]
	public int BossCreditGroupId
	{
		get
		{
			return BossCreditGroupId_;
		}
		set
		{
			BossCreditGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeaonRankRewardGroupID
	{
		get
		{
			return SeaonRankRewardGroupID_;
		}
		set
		{
			SeaonRankRewardGroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankingListType BossBattleRankType
	{
		get
		{
			return BossBattleRankType_;
		}
		set
		{
			BossBattleRankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TianDiJourneyIcon1
	{
		get
		{
			return TianDiJourneyIcon1_;
		}
		set
		{
			TianDiJourneyIcon1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TianDiJourneyIcon2
	{
		get
		{
			return TianDiJourneyIcon2_;
		}
		set
		{
			TianDiJourneyIcon2_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GDTCloudUnlockInfo> CloudUnlockInfoList => CloudUnlockInfoList_;

	[DebuggerNonUserCode]
	public string MapResPath
	{
		get
		{
			return MapResPath_;
		}
		set
		{
			MapResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BossMapResPath
	{
		get
		{
			return BossMapResPath_;
		}
		set
		{
			BossMapResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapFxGroupId
	{
		get
		{
			return MapFxGroupId_;
		}
		set
		{
			MapFxGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossChallengeFxGroupId
	{
		get
		{
			return BossChallengeFxGroupId_;
		}
		set
		{
			BossChallengeFxGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Scene3DItemGroupId
	{
		get
		{
			return Scene3DItemGroupId_;
		}
		set
		{
			Scene3DItemGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> LeaderBtnUnlockCond => LeaderBtnUnlockCond_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LeaderIds => LeaderIds_;

	[DebuggerNonUserCode]
	public int DefaultLeaderId
	{
		get
		{
			return DefaultLeaderId_;
		}
		set
		{
			DefaultLeaderId_ = value;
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

	public bool IsSupportLeader()
	{
		if (LeaderIds != null)
		{
			return LeaderIds.Count > 0;
		}
		return false;
	}

	public static void RegistEntryInfo(ConfigDataGDTribulationEntryInfo _1)
	{
		if (_1 != null)
		{
			s_activityId2EntryInfos.set_Item(_1.ActivityID, _1);
		}
	}

	public static ConfigDataGDTribulationEntryInfo GetEntryConfigByActivityId(int _1)
	{
		if (s_activityId2EntryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetMapFxGroupId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1).MapFxGroupId;
	}

	public static int GetBossChallengeFxGroupId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1).BossChallengeFxGroupId;
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationEntryInfo(ConfigDataGDTribulationEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsResident_ = _1.IsResident_;
		KillEffectId_ = _1.KillEffectId_;
		ActivityID_ = _1.ActivityID_;
		Levelds_ = _1.Levelds_.Clone();
		FaBaoSetup_ = _1.FaBaoSetup_;
		SPItemID_ = _1.SPItemID_;
		SPCharSetup_ = _1.SPCharSetup_;
		TreasureIds_ = _1.TreasureIds_.Clone();
		BossCreditGroupId_ = _1.BossCreditGroupId_;
		SeaonRankRewardGroupID_ = _1.SeaonRankRewardGroupID_;
		BossBattleRankType_ = _1.BossBattleRankType_;
		ESType_ = _1.ESType_;
		TianDiJourneyIcon1_ = _1.TianDiJourneyIcon1_;
		TianDiJourneyIcon2_ = _1.TianDiJourneyIcon2_;
		CloudUnlockInfoList_ = _1.CloudUnlockInfoList_.Clone();
		MapResPath_ = _1.MapResPath_;
		BossMapResPath_ = _1.BossMapResPath_;
		Type_ = _1.Type_;
		MapFxGroupId_ = _1.MapFxGroupId_;
		BossChallengeFxGroupId_ = _1.BossChallengeFxGroupId_;
		Scene3DItemGroupId_ = _1.Scene3DItemGroupId_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		LeaderBtnUnlockCond_ = _1.LeaderBtnUnlockCond_.Clone();
		LeaderIds_ = _1.LeaderIds_.Clone();
		DefaultLeaderId_ = _1.DefaultLeaderId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationEntryInfo Clone()
	{
		return new ConfigDataGDTribulationEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationEntryInfo _1)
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
		if (IsResident != _1.IsResident)
		{
			return false;
		}
		if (KillEffectId != _1.KillEffectId)
		{
			return false;
		}
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (!Levelds_.Equals(_1.Levelds_))
		{
			return false;
		}
		if (FaBaoSetup != _1.FaBaoSetup)
		{
			return false;
		}
		if (SPItemID != _1.SPItemID)
		{
			return false;
		}
		if (SPCharSetup != _1.SPCharSetup)
		{
			return false;
		}
		if (!TreasureIds_.Equals(_1.TreasureIds_))
		{
			return false;
		}
		if (BossCreditGroupId != _1.BossCreditGroupId)
		{
			return false;
		}
		if (SeaonRankRewardGroupID != _1.SeaonRankRewardGroupID)
		{
			return false;
		}
		if (BossBattleRankType != _1.BossBattleRankType)
		{
			return false;
		}
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (TianDiJourneyIcon1 != _1.TianDiJourneyIcon1)
		{
			return false;
		}
		if (TianDiJourneyIcon2 != _1.TianDiJourneyIcon2)
		{
			return false;
		}
		if (!CloudUnlockInfoList_.Equals(_1.CloudUnlockInfoList_))
		{
			return false;
		}
		if (MapResPath != _1.MapResPath)
		{
			return false;
		}
		if (BossMapResPath != _1.BossMapResPath)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (MapFxGroupId != _1.MapFxGroupId)
		{
			return false;
		}
		if (BossChallengeFxGroupId != _1.BossChallengeFxGroupId)
		{
			return false;
		}
		if (Scene3DItemGroupId != _1.Scene3DItemGroupId)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (!LeaderBtnUnlockCond_.Equals(_1.LeaderBtnUnlockCond_))
		{
			return false;
		}
		if (!LeaderIds_.Equals(_1.LeaderIds_))
		{
			return false;
		}
		if (DefaultLeaderId != _1.DefaultLeaderId)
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
		if (IsResident)
		{
			num ^= IsResident.GetHashCode();
		}
		if (KillEffectId != 0)
		{
			num ^= KillEffectId.GetHashCode();
		}
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= Levelds_.GetHashCode();
		if (FaBaoSetup != 0)
		{
			num ^= FaBaoSetup.GetHashCode();
		}
		if (SPItemID != 0)
		{
			num ^= SPItemID.GetHashCode();
		}
		if (SPCharSetup != 0)
		{
			num ^= SPCharSetup.GetHashCode();
		}
		num ^= TreasureIds_.GetHashCode();
		if (BossCreditGroupId != 0)
		{
			num ^= BossCreditGroupId.GetHashCode();
		}
		if (SeaonRankRewardGroupID != 0)
		{
			num ^= SeaonRankRewardGroupID.GetHashCode();
		}
		if (BossBattleRankType != RankingListType.RankingListType_None)
		{
			num ^= BossBattleRankType.GetHashCode();
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		if (TianDiJourneyIcon1.Length != 0)
		{
			num ^= TianDiJourneyIcon1.GetHashCode();
		}
		if (TianDiJourneyIcon2.Length != 0)
		{
			num ^= TianDiJourneyIcon2.GetHashCode();
		}
		num ^= CloudUnlockInfoList_.GetHashCode();
		if (MapResPath.Length != 0)
		{
			num ^= MapResPath.GetHashCode();
		}
		if (BossMapResPath.Length != 0)
		{
			num ^= BossMapResPath.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (MapFxGroupId != 0)
		{
			num ^= MapFxGroupId.GetHashCode();
		}
		if (BossChallengeFxGroupId != 0)
		{
			num ^= BossChallengeFxGroupId.GetHashCode();
		}
		if (Scene3DItemGroupId != 0)
		{
			num ^= Scene3DItemGroupId.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		num ^= LeaderBtnUnlockCond_.GetHashCode();
		num ^= LeaderIds_.GetHashCode();
		if (DefaultLeaderId != 0)
		{
			num ^= DefaultLeaderId.GetHashCode();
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
		if (IsResident)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsResident);
		}
		if (KillEffectId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(KillEffectId);
		}
		if (ActivityID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ActivityID);
		}
		Levelds_.WriteTo(_1, _repeated_Levelds_codec);
		if (FaBaoSetup != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FaBaoSetup);
		}
		if (SPItemID != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SPItemID);
		}
		if (SPCharSetup != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SPCharSetup);
		}
		TreasureIds_.WriteTo(_1, _repeated_TreasureIds_codec);
		if (BossCreditGroupId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BossCreditGroupId);
		}
		if (SeaonRankRewardGroupID != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SeaonRankRewardGroupID);
		}
		if (BossBattleRankType != RankingListType.RankingListType_None)
		{
			_1.WriteRawTag(104);
			_1.WriteEnum((int)BossBattleRankType);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(112);
			_1.WriteEnum((int)ESType);
		}
		if (TianDiJourneyIcon1.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(TianDiJourneyIcon1);
		}
		if (TianDiJourneyIcon2.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(TianDiJourneyIcon2);
		}
		CloudUnlockInfoList_.WriteTo(_1, _repeated_CloudUnlockInfoList_codec);
		if (MapResPath.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(MapResPath);
		}
		if (BossMapResPath.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(BossMapResPath);
		}
		if (Type != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(Type);
		}
		if (MapFxGroupId != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(MapFxGroupId);
		}
		if (BossChallengeFxGroupId != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(BossChallengeFxGroupId);
		}
		if (Scene3DItemGroupId != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(Scene3DItemGroupId);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(DialogBeforeId);
		}
		LeaderBtnUnlockCond_.WriteTo(_1, _repeated_LeaderBtnUnlockCond_codec);
		LeaderIds_.WriteTo(_1, _repeated_LeaderIds_codec);
		if (DefaultLeaderId != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(DefaultLeaderId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 1);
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
		if (IsResident)
		{
			num += 2;
		}
		if (KillEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEffectId);
		}
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += Levelds_.CalculateSize(_repeated_Levelds_codec);
		if (FaBaoSetup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoSetup);
		}
		if (SPItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SPItemID);
		}
		if (SPCharSetup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SPCharSetup);
		}
		num += TreasureIds_.CalculateSize(_repeated_TreasureIds_codec);
		if (BossCreditGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossCreditGroupId);
		}
		if (SeaonRankRewardGroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeaonRankRewardGroupID);
		}
		if (BossBattleRankType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BossBattleRankType);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		if (TianDiJourneyIcon1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TianDiJourneyIcon1);
		}
		if (TianDiJourneyIcon2.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TianDiJourneyIcon2);
		}
		num += CloudUnlockInfoList_.CalculateSize(_repeated_CloudUnlockInfoList_codec);
		if (MapResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MapResPath);
		}
		if (BossMapResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossMapResPath);
		}
		if (Type != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (MapFxGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MapFxGroupId);
		}
		if (BossChallengeFxGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BossChallengeFxGroupId);
		}
		if (Scene3DItemGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Scene3DItemGroupId);
		}
		if (DialogBeforeId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		num += LeaderBtnUnlockCond_.CalculateSize(_repeated_LeaderBtnUnlockCond_codec);
		num += LeaderIds_.CalculateSize(_repeated_LeaderIds_codec);
		if (DefaultLeaderId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefaultLeaderId);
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
	public void MergeFrom(ConfigDataGDTribulationEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsResident)
		{
			IsResident = _1.IsResident;
		}
		if (_1.KillEffectId != 0)
		{
			KillEffectId = _1.KillEffectId;
		}
		if (_1.ActivityID != 0)
		{
			ActivityID = _1.ActivityID;
		}
		if (Levelds_ == CommonFields.DefaultInts)
		{
			Levelds_ = CommonFields.TempInts;
			Levelds_.Add(_1.Levelds_);
			if (Levelds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Levelds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Levelds_.Add(_1.Levelds_);
		}
		if (_1.FaBaoSetup != 0)
		{
			FaBaoSetup = _1.FaBaoSetup;
		}
		if (_1.SPItemID != 0)
		{
			SPItemID = _1.SPItemID;
		}
		if (_1.SPCharSetup != 0)
		{
			SPCharSetup = _1.SPCharSetup;
		}
		if (TreasureIds_ == CommonFields.DefaultInts)
		{
			TreasureIds_ = CommonFields.TempInts;
			TreasureIds_.Add(_1.TreasureIds_);
			if (TreasureIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TreasureIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TreasureIds_.Add(_1.TreasureIds_);
		}
		if (_1.BossCreditGroupId != 0)
		{
			BossCreditGroupId = _1.BossCreditGroupId;
		}
		if (_1.SeaonRankRewardGroupID != 0)
		{
			SeaonRankRewardGroupID = _1.SeaonRankRewardGroupID;
		}
		if (_1.BossBattleRankType != RankingListType.RankingListType_None)
		{
			BossBattleRankType = _1.BossBattleRankType;
		}
		if (_1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = _1.ESType;
		}
		if (_1.TianDiJourneyIcon1.Length != 0)
		{
			TianDiJourneyIcon1 = _1.TianDiJourneyIcon1;
		}
		if (_1.TianDiJourneyIcon2.Length != 0)
		{
			TianDiJourneyIcon2 = _1.TianDiJourneyIcon2;
		}
		if (CloudUnlockInfoList_ == CommonFields.DefaultGDTCloudUnlockInfos)
		{
			CloudUnlockInfoList_ = CommonFields.TempGDTCloudUnlockInfos;
			CloudUnlockInfoList_.Add(_1.CloudUnlockInfoList_);
			if (CloudUnlockInfoList_.Count != 0)
			{
				CommonFields.TempGDTCloudUnlockInfos = new RepeatedField<GDTCloudUnlockInfo>();
			}
			else
			{
				CloudUnlockInfoList_ = CommonFields.DefaultGDTCloudUnlockInfos;
			}
		}
		else
		{
			CloudUnlockInfoList_.Add(_1.CloudUnlockInfoList_);
		}
		if (_1.MapResPath.Length != 0)
		{
			MapResPath = _1.MapResPath;
		}
		if (_1.BossMapResPath.Length != 0)
		{
			BossMapResPath = _1.BossMapResPath;
		}
		if (_1.Type != 0)
		{
			Type = _1.Type;
		}
		if (_1.MapFxGroupId != 0)
		{
			MapFxGroupId = _1.MapFxGroupId;
		}
		if (_1.BossChallengeFxGroupId != 0)
		{
			BossChallengeFxGroupId = _1.BossChallengeFxGroupId;
		}
		if (_1.Scene3DItemGroupId != 0)
		{
			Scene3DItemGroupId = _1.Scene3DItemGroupId;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (LeaderBtnUnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			LeaderBtnUnlockCond_ = CommonFields.TempConditionInfos;
			LeaderBtnUnlockCond_.Add(_1.LeaderBtnUnlockCond_);
			if (LeaderBtnUnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				LeaderBtnUnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			LeaderBtnUnlockCond_.Add(_1.LeaderBtnUnlockCond_);
		}
		if (LeaderIds_ == CommonFields.DefaultInts)
		{
			LeaderIds_ = CommonFields.TempInts;
			LeaderIds_.Add(_1.LeaderIds_);
			if (LeaderIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LeaderIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LeaderIds_.Add(_1.LeaderIds_);
		}
		if (_1.DefaultLeaderId != 0)
		{
			DefaultLeaderId = _1.DefaultLeaderId;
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
				IsResident = _1.ReadBool();
				break;
			case 32u:
				KillEffectId = _1.ReadInt32();
				break;
			case 40u:
				ActivityID = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (Levelds_ == CommonFields.DefaultInts)
				{
					Levelds_ = CommonFields.TempInts;
					Levelds_.AddEntriesFrom(_1, _repeated_Levelds_codec);
					if (Levelds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Levelds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Levelds_.AddEntriesFrom(_1, _repeated_Levelds_codec);
				}
				break;
			case 56u:
				FaBaoSetup = _1.ReadInt32();
				break;
			case 64u:
				SPItemID = _1.ReadInt32();
				break;
			case 72u:
				SPCharSetup = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (TreasureIds_ == CommonFields.DefaultInts)
				{
					TreasureIds_ = CommonFields.TempInts;
					TreasureIds_.AddEntriesFrom(_1, _repeated_TreasureIds_codec);
					if (TreasureIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TreasureIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TreasureIds_.AddEntriesFrom(_1, _repeated_TreasureIds_codec);
				}
				break;
			case 88u:
				BossCreditGroupId = _1.ReadInt32();
				break;
			case 96u:
				SeaonRankRewardGroupID = _1.ReadInt32();
				break;
			case 104u:
				BossBattleRankType_ = (RankingListType)_1.ReadEnum();
				break;
			case 112u:
				ESType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 122u:
				TianDiJourneyIcon1 = string.Intern(_1.ReadString());
				break;
			case 130u:
				TianDiJourneyIcon2 = string.Intern(_1.ReadString());
				break;
			case 138u:
				if (CloudUnlockInfoList_ == CommonFields.DefaultGDTCloudUnlockInfos)
				{
					CloudUnlockInfoList_ = CommonFields.TempGDTCloudUnlockInfos;
					CloudUnlockInfoList_.AddEntriesFrom(_1, _repeated_CloudUnlockInfoList_codec);
					if (CloudUnlockInfoList_.Count != 0)
					{
						CommonFields.TempGDTCloudUnlockInfos = new RepeatedField<GDTCloudUnlockInfo>();
					}
					else
					{
						CloudUnlockInfoList_ = CommonFields.DefaultGDTCloudUnlockInfos;
					}
				}
				else
				{
					CloudUnlockInfoList_.AddEntriesFrom(_1, _repeated_CloudUnlockInfoList_codec);
				}
				break;
			case 146u:
				MapResPath = string.Intern(_1.ReadString());
				break;
			case 154u:
				BossMapResPath = string.Intern(_1.ReadString());
				break;
			case 160u:
				Type = _1.ReadInt32();
				break;
			case 168u:
				MapFxGroupId = _1.ReadInt32();
				break;
			case 176u:
				BossChallengeFxGroupId = _1.ReadInt32();
				break;
			case 184u:
				Scene3DItemGroupId = _1.ReadInt32();
				break;
			case 192u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 202u:
				if (LeaderBtnUnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					LeaderBtnUnlockCond_ = CommonFields.TempConditionInfos;
					LeaderBtnUnlockCond_.AddEntriesFrom(_1, _repeated_LeaderBtnUnlockCond_codec);
					if (LeaderBtnUnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						LeaderBtnUnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					LeaderBtnUnlockCond_.AddEntriesFrom(_1, _repeated_LeaderBtnUnlockCond_codec);
				}
				break;
			case 208u:
			case 210u:
				if (LeaderIds_ == CommonFields.DefaultInts)
				{
					LeaderIds_ = CommonFields.TempInts;
					LeaderIds_.AddEntriesFrom(_1, _repeated_LeaderIds_codec);
					if (LeaderIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LeaderIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LeaderIds_.AddEntriesFrom(_1, _repeated_LeaderIds_codec);
				}
				break;
			case 216u:
				DefaultLeaderId = _1.ReadInt32();
				break;
			case 226u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
