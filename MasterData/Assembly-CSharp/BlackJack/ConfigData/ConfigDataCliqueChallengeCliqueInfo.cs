using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeCliqueInfo : IMessage<ConfigDataCliqueChallengeCliqueInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeCliqueInfo>, IDeepCloneable<ConfigDataCliqueChallengeCliqueInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeCliqueInfo> _parser = new MessageParser<ConfigDataCliqueChallengeCliqueInfo>(() => new ConfigDataCliqueChallengeCliqueInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CanPassFirstLevelFieldNumber = 3;

	private bool CanPassFirstLevel_;

	public const int IsAccumulateTimesFieldNumber = 4;

	private bool IsAccumulateTimes_;

	public const int NeedSendNormalFirstRewardsFieldNumber = 5;

	private bool NeedSendNormalFirstRewards_;

	public const int SendFirstRewardsLevelFieldNumber = 6;

	private int SendFirstRewardsLevel_;

	public const int MailIdFieldNumber = 7;

	private int MailId_;

	public const int MapPathFieldNumber = 8;

	private string MapPath_ = "";

	public const int BgResPathFieldNumber = 9;

	private string BgResPath_ = "";

	public const int ChallengeBgResPathFieldNumber = 10;

	private string ChallengeBgResPath_ = "";

	public const int UIPrefabPathFieldNumber = 11;

	private string UIPrefabPath_ = "";

	public const int UIIndexFieldNumber = 12;

	private int UIIndex_;

	public const int DefaultEnterFieldNumber = 13;

	private int DefaultEnter_;

	public const int SortWeightFieldNumber = 14;

	private int SortWeight_;

	public const int ChallengeModeUnlockLevelIdFieldNumber = 15;

	private int ChallengeModeUnlockLevelId_;

	public const int JourneyIconPathFieldNumber = 16;

	private string JourneyIconPath_ = "";

	public const int SweepTypeFieldNumber = 17;

	private int SweepType_;

	public const int ShowItemsFieldNumber = 18;

	private static readonly FieldCodec<ItemInfo> _repeated_ShowItems_codec = FieldCodec.ForMessage(146u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ShowItems_ = CommonFields.DefaultItemInfos;

	public const int RankTypeFieldNumber = 19;

	private RankingListType RankType_;

	public const int UnlockFuncTypeFieldNumber = 20;

	private GameFunctionType UnlockFuncType_;

	public const int HideCondFieldNumber = 21;

	private static readonly FieldCodec<ConditionInfo> _repeated_HideCond_codec = FieldCodec.ForMessage(170u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> HideCond_ = CommonFields.DefaultConditionInfos;

	public const int EquipSeparatorTypeFieldNumber = 22;

	private EquipSeparatorType EquipSeparatorType_;

	public const int NameStrKeyFieldNumber = 23;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 24;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeCliqueInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeCliqueInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool CanPassFirstLevel
	{
		get
		{
			return CanPassFirstLevel_;
		}
		set
		{
			CanPassFirstLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAccumulateTimes
	{
		get
		{
			return IsAccumulateTimes_;
		}
		set
		{
			IsAccumulateTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NeedSendNormalFirstRewards
	{
		get
		{
			return NeedSendNormalFirstRewards_;
		}
		set
		{
			NeedSendNormalFirstRewards_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SendFirstRewardsLevel
	{
		get
		{
			return SendFirstRewardsLevel_;
		}
		set
		{
			SendFirstRewardsLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MailId
	{
		get
		{
			return MailId_;
		}
		set
		{
			MailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MapPath
	{
		get
		{
			return MapPath_;
		}
		set
		{
			MapPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BgResPath
	{
		get
		{
			return BgResPath_;
		}
		set
		{
			BgResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChallengeBgResPath
	{
		get
		{
			return ChallengeBgResPath_;
		}
		set
		{
			ChallengeBgResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string UIPrefabPath
	{
		get
		{
			return UIPrefabPath_;
		}
		set
		{
			UIPrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int UIIndex
	{
		get
		{
			return UIIndex_;
		}
		set
		{
			UIIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultEnter
	{
		get
		{
			return DefaultEnter_;
		}
		set
		{
			DefaultEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortWeight
	{
		get
		{
			return SortWeight_;
		}
		set
		{
			SortWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChallengeModeUnlockLevelId
	{
		get
		{
			return ChallengeModeUnlockLevelId_;
		}
		set
		{
			ChallengeModeUnlockLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JourneyIconPath
	{
		get
		{
			return JourneyIconPath_;
		}
		set
		{
			JourneyIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SweepType
	{
		get
		{
			return SweepType_;
		}
		set
		{
			SweepType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ShowItems => ShowItems_;

	[DebuggerNonUserCode]
	public RankingListType RankType
	{
		get
		{
			return RankType_;
		}
		set
		{
			RankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType UnlockFuncType
	{
		get
		{
			return UnlockFuncType_;
		}
		set
		{
			UnlockFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> HideCond => HideCond_;

	[DebuggerNonUserCode]
	public EquipSeparatorType EquipSeparatorType
	{
		get
		{
			return EquipSeparatorType_;
		}
		set
		{
			EquipSeparatorType_ = value;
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
	public ConfigDataCliqueChallengeCliqueInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCliqueInfo(ConfigDataCliqueChallengeCliqueInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CanPassFirstLevel_ = _1.CanPassFirstLevel_;
		IsAccumulateTimes_ = _1.IsAccumulateTimes_;
		NeedSendNormalFirstRewards_ = _1.NeedSendNormalFirstRewards_;
		SendFirstRewardsLevel_ = _1.SendFirstRewardsLevel_;
		MailId_ = _1.MailId_;
		MapPath_ = _1.MapPath_;
		BgResPath_ = _1.BgResPath_;
		ChallengeBgResPath_ = _1.ChallengeBgResPath_;
		UIPrefabPath_ = _1.UIPrefabPath_;
		UIIndex_ = _1.UIIndex_;
		DefaultEnter_ = _1.DefaultEnter_;
		SortWeight_ = _1.SortWeight_;
		ChallengeModeUnlockLevelId_ = _1.ChallengeModeUnlockLevelId_;
		JourneyIconPath_ = _1.JourneyIconPath_;
		SweepType_ = _1.SweepType_;
		ShowItems_ = _1.ShowItems_.Clone();
		RankType_ = _1.RankType_;
		UnlockFuncType_ = _1.UnlockFuncType_;
		HideCond_ = _1.HideCond_.Clone();
		EquipSeparatorType_ = _1.EquipSeparatorType_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCliqueInfo Clone()
	{
		return new ConfigDataCliqueChallengeCliqueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeCliqueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeCliqueInfo _1)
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
		if (CanPassFirstLevel != _1.CanPassFirstLevel)
		{
			return false;
		}
		if (IsAccumulateTimes != _1.IsAccumulateTimes)
		{
			return false;
		}
		if (NeedSendNormalFirstRewards != _1.NeedSendNormalFirstRewards)
		{
			return false;
		}
		if (SendFirstRewardsLevel != _1.SendFirstRewardsLevel)
		{
			return false;
		}
		if (MailId != _1.MailId)
		{
			return false;
		}
		if (MapPath != _1.MapPath)
		{
			return false;
		}
		if (BgResPath != _1.BgResPath)
		{
			return false;
		}
		if (ChallengeBgResPath != _1.ChallengeBgResPath)
		{
			return false;
		}
		if (UIPrefabPath != _1.UIPrefabPath)
		{
			return false;
		}
		if (UIIndex != _1.UIIndex)
		{
			return false;
		}
		if (DefaultEnter != _1.DefaultEnter)
		{
			return false;
		}
		if (SortWeight != _1.SortWeight)
		{
			return false;
		}
		if (ChallengeModeUnlockLevelId != _1.ChallengeModeUnlockLevelId)
		{
			return false;
		}
		if (JourneyIconPath != _1.JourneyIconPath)
		{
			return false;
		}
		if (SweepType != _1.SweepType)
		{
			return false;
		}
		if (!ShowItems_.Equals(_1.ShowItems_))
		{
			return false;
		}
		if (RankType != _1.RankType)
		{
			return false;
		}
		if (UnlockFuncType != _1.UnlockFuncType)
		{
			return false;
		}
		if (!HideCond_.Equals(_1.HideCond_))
		{
			return false;
		}
		if (EquipSeparatorType != _1.EquipSeparatorType)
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
		if (CanPassFirstLevel)
		{
			num ^= CanPassFirstLevel.GetHashCode();
		}
		if (IsAccumulateTimes)
		{
			num ^= IsAccumulateTimes.GetHashCode();
		}
		if (NeedSendNormalFirstRewards)
		{
			num ^= NeedSendNormalFirstRewards.GetHashCode();
		}
		if (SendFirstRewardsLevel != 0)
		{
			num ^= SendFirstRewardsLevel.GetHashCode();
		}
		if (MailId != 0)
		{
			num ^= MailId.GetHashCode();
		}
		if (MapPath.Length != 0)
		{
			num ^= MapPath.GetHashCode();
		}
		if (BgResPath.Length != 0)
		{
			num ^= BgResPath.GetHashCode();
		}
		if (ChallengeBgResPath.Length != 0)
		{
			num ^= ChallengeBgResPath.GetHashCode();
		}
		if (UIPrefabPath.Length != 0)
		{
			num ^= UIPrefabPath.GetHashCode();
		}
		if (UIIndex != 0)
		{
			num ^= UIIndex.GetHashCode();
		}
		if (DefaultEnter != 0)
		{
			num ^= DefaultEnter.GetHashCode();
		}
		if (SortWeight != 0)
		{
			num ^= SortWeight.GetHashCode();
		}
		if (ChallengeModeUnlockLevelId != 0)
		{
			num ^= ChallengeModeUnlockLevelId.GetHashCode();
		}
		if (JourneyIconPath.Length != 0)
		{
			num ^= JourneyIconPath.GetHashCode();
		}
		if (SweepType != 0)
		{
			num ^= SweepType.GetHashCode();
		}
		num ^= ShowItems_.GetHashCode();
		if (RankType != RankingListType.RankingListType_None)
		{
			num ^= RankType.GetHashCode();
		}
		if (UnlockFuncType != GameFunctionType.GameFunctionType_None)
		{
			num ^= UnlockFuncType.GetHashCode();
		}
		num ^= HideCond_.GetHashCode();
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= EquipSeparatorType.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (CanPassFirstLevel)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(CanPassFirstLevel);
		}
		if (IsAccumulateTimes)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsAccumulateTimes);
		}
		if (NeedSendNormalFirstRewards)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(NeedSendNormalFirstRewards);
		}
		if (SendFirstRewardsLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SendFirstRewardsLevel);
		}
		if (MailId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MailId);
		}
		if (MapPath.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(MapPath);
		}
		if (BgResPath.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(BgResPath);
		}
		if (ChallengeBgResPath.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(ChallengeBgResPath);
		}
		if (UIPrefabPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(UIPrefabPath);
		}
		if (UIIndex != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(UIIndex);
		}
		if (DefaultEnter != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DefaultEnter);
		}
		if (SortWeight != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(SortWeight);
		}
		if (ChallengeModeUnlockLevelId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(ChallengeModeUnlockLevelId);
		}
		if (JourneyIconPath.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(JourneyIconPath);
		}
		if (SweepType != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(SweepType);
		}
		ShowItems_.WriteTo(_1, _repeated_ShowItems_codec);
		if (RankType != RankingListType.RankingListType_None)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteEnum((int)RankType);
		}
		if (UnlockFuncType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteEnum((int)UnlockFuncType);
		}
		HideCond_.WriteTo(_1, _repeated_HideCond_codec);
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteEnum((int)EquipSeparatorType);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(DescStrKey);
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
		if (CanPassFirstLevel)
		{
			num += 2;
		}
		if (IsAccumulateTimes)
		{
			num += 2;
		}
		if (NeedSendNormalFirstRewards)
		{
			num += 2;
		}
		if (SendFirstRewardsLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SendFirstRewardsLevel);
		}
		if (MailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MailId);
		}
		if (MapPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapPath);
		}
		if (BgResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BgResPath);
		}
		if (ChallengeBgResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChallengeBgResPath);
		}
		if (UIPrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UIPrefabPath);
		}
		if (UIIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UIIndex);
		}
		if (DefaultEnter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultEnter);
		}
		if (SortWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortWeight);
		}
		if (ChallengeModeUnlockLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeModeUnlockLevelId);
		}
		if (JourneyIconPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JourneyIconPath);
		}
		if (SweepType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepType);
		}
		num += ShowItems_.CalculateSize(_repeated_ShowItems_codec);
		if (RankType != RankingListType.RankingListType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)RankType);
		}
		if (UnlockFuncType != GameFunctionType.GameFunctionType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)UnlockFuncType);
		}
		num += HideCond_.CalculateSize(_repeated_HideCond_codec);
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)EquipSeparatorType);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeCliqueInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CanPassFirstLevel)
		{
			CanPassFirstLevel = _1.CanPassFirstLevel;
		}
		if (_1.IsAccumulateTimes)
		{
			IsAccumulateTimes = _1.IsAccumulateTimes;
		}
		if (_1.NeedSendNormalFirstRewards)
		{
			NeedSendNormalFirstRewards = _1.NeedSendNormalFirstRewards;
		}
		if (_1.SendFirstRewardsLevel != 0)
		{
			SendFirstRewardsLevel = _1.SendFirstRewardsLevel;
		}
		if (_1.MailId != 0)
		{
			MailId = _1.MailId;
		}
		if (_1.MapPath.Length != 0)
		{
			MapPath = _1.MapPath;
		}
		if (_1.BgResPath.Length != 0)
		{
			BgResPath = _1.BgResPath;
		}
		if (_1.ChallengeBgResPath.Length != 0)
		{
			ChallengeBgResPath = _1.ChallengeBgResPath;
		}
		if (_1.UIPrefabPath.Length != 0)
		{
			UIPrefabPath = _1.UIPrefabPath;
		}
		if (_1.UIIndex != 0)
		{
			UIIndex = _1.UIIndex;
		}
		if (_1.DefaultEnter != 0)
		{
			DefaultEnter = _1.DefaultEnter;
		}
		if (_1.SortWeight != 0)
		{
			SortWeight = _1.SortWeight;
		}
		if (_1.ChallengeModeUnlockLevelId != 0)
		{
			ChallengeModeUnlockLevelId = _1.ChallengeModeUnlockLevelId;
		}
		if (_1.JourneyIconPath.Length != 0)
		{
			JourneyIconPath = _1.JourneyIconPath;
		}
		if (_1.SweepType != 0)
		{
			SweepType = _1.SweepType;
		}
		if (ShowItems_ == CommonFields.DefaultItemInfos)
		{
			ShowItems_ = CommonFields.TempItemInfos;
			ShowItems_.Add(_1.ShowItems_);
			if (ShowItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ShowItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ShowItems_.Add(_1.ShowItems_);
		}
		if (_1.RankType != RankingListType.RankingListType_None)
		{
			RankType = _1.RankType;
		}
		if (_1.UnlockFuncType != GameFunctionType.GameFunctionType_None)
		{
			UnlockFuncType = _1.UnlockFuncType;
		}
		if (HideCond_ == CommonFields.DefaultConditionInfos)
		{
			HideCond_ = CommonFields.TempConditionInfos;
			HideCond_.Add(_1.HideCond_);
			if (HideCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				HideCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			HideCond_.Add(_1.HideCond_);
		}
		if (_1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorType = _1.EquipSeparatorType;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				CanPassFirstLevel = _1.ReadBool();
				break;
			case 32u:
				IsAccumulateTimes = _1.ReadBool();
				break;
			case 40u:
				NeedSendNormalFirstRewards = _1.ReadBool();
				break;
			case 48u:
				SendFirstRewardsLevel = _1.ReadInt32();
				break;
			case 56u:
				MailId = _1.ReadInt32();
				break;
			case 66u:
				MapPath = string.Intern(_1.ReadString());
				break;
			case 74u:
				BgResPath = string.Intern(_1.ReadString());
				break;
			case 82u:
				ChallengeBgResPath = string.Intern(_1.ReadString());
				break;
			case 90u:
				UIPrefabPath = string.Intern(_1.ReadString());
				break;
			case 96u:
				UIIndex = _1.ReadInt32();
				break;
			case 104u:
				DefaultEnter = _1.ReadInt32();
				break;
			case 112u:
				SortWeight = _1.ReadInt32();
				break;
			case 120u:
				ChallengeModeUnlockLevelId = _1.ReadInt32();
				break;
			case 130u:
				JourneyIconPath = string.Intern(_1.ReadString());
				break;
			case 136u:
				SweepType = _1.ReadInt32();
				break;
			case 146u:
				if (ShowItems_ == CommonFields.DefaultItemInfos)
				{
					ShowItems_ = CommonFields.TempItemInfos;
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
					if (ShowItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ShowItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
				}
				break;
			case 152u:
				RankType_ = (RankingListType)_1.ReadEnum();
				break;
			case 160u:
				UnlockFuncType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 170u:
				if (HideCond_ == CommonFields.DefaultConditionInfos)
				{
					HideCond_ = CommonFields.TempConditionInfos;
					HideCond_.AddEntriesFrom(_1, _repeated_HideCond_codec);
					if (HideCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						HideCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					HideCond_.AddEntriesFrom(_1, _repeated_HideCond_codec);
				}
				break;
			case 176u:
				EquipSeparatorType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 186u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 194u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
