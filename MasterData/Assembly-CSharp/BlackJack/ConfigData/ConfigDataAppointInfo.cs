using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAppointInfo : IMessage<ConfigDataAppointInfo>, IMessage, IEquatable<ConfigDataAppointInfo>, IDeepCloneable<ConfigDataAppointInfo>
{
	private static readonly MessageParser<ConfigDataAppointInfo> _parser = new MessageParser<ConfigDataAppointInfo>(() => new ConfigDataAppointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int AppointTypeFieldNumber = 4;

	private AppointType AppointType_;

	public const int FunctionTypeFieldNumber = 5;

	private GameFunctionType FunctionType_;

	public const int RelatedLevelIdListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RelatedLevelIdList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RelatedLevelIdList_ = CommonFields.DefaultInts;

	public const int UnlockCondFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int ItemIConFieldNumber = 8;

	private string ItemICon_ = "";

	public const int IconFieldNumber = 9;

	private string Icon_ = "";

	public const int EnergyCostFieldNumber = 10;

	private int EnergyCost_;

	public const int PlayerExpFieldNumber = 11;

	private int PlayerExp_;

	public const int NormalDropIdFieldNumber = 12;

	private int NormalDropId_;

	public const int NormalDailyRewardDropIdFieldNumber = 13;

	private int NormalDailyRewardDropId_;

	public const int SpecialDropIdListFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_SpecialDropIdList_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> SpecialDropIdList_ = CommonFields.DefaultInts;

	public const int SpecialDailyRewardDropIdListFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_SpecialDailyRewardDropIdList_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> SpecialDailyRewardDropIdList_ = CommonFields.DefaultInts;

	public const int DefaultTimeFieldNumber = 16;

	private int DefaultTime_;

	public const int BattleTurnTimeFieldNumber = 17;

	private int BattleTurnTime_;

	public const int CharCountFieldNumber = 18;

	private int CharCount_;

	public const int HeroRarityFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_HeroRarity_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> HeroRarity_ = CommonFields.DefaultInts;

	public const int ForbidDailyRewardFieldNumber = 20;

	private bool ForbidDailyReward_;

	public const int PropertyTypeFieldNumber = 21;

	private AppointActorPropertyType PropertyType_;

	public const int NoviceSpeedRewardFieldNumber = 22;

	private int NoviceSpeedReward_;

	public const int DescriptionStrKeyFieldNumber = 23;

	private string DescriptionStrKey_ = "";

	public const int NameStrKeyFieldNumber = 24;

	private string NameStrKey_ = "";

	public const int GoTOStrStrKeyFieldNumber = 25;

	private string GoTOStrStrKey_ = "";

	public const int SourceStrKeyFieldNumber = 26;

	private string SourceStrKey_ = "";

	public const int UnlockStrKeyFieldNumber = 27;

	private string UnlockStrKey_ = "";

	public const int RewardTipStrKeyFieldNumber = 28;

	private string RewardTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAppointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAppointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointType AppointType
	{
		get
		{
			return AppointType_;
		}
		set
		{
			AppointType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType FunctionType
	{
		get
		{
			return FunctionType_;
		}
		set
		{
			FunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RelatedLevelIdList => RelatedLevelIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public string ItemICon
	{
		get
		{
			return ItemICon_;
		}
		set
		{
			ItemICon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EnergyCost
	{
		get
		{
			return EnergyCost_;
		}
		set
		{
			EnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalDropId
	{
		get
		{
			return NormalDropId_;
		}
		set
		{
			NormalDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalDailyRewardDropId
	{
		get
		{
			return NormalDailyRewardDropId_;
		}
		set
		{
			NormalDailyRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SpecialDropIdList => SpecialDropIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SpecialDailyRewardDropIdList => SpecialDailyRewardDropIdList_;

	[DebuggerNonUserCode]
	public int DefaultTime
	{
		get
		{
			return DefaultTime_;
		}
		set
		{
			DefaultTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleTurnTime
	{
		get
		{
			return BattleTurnTime_;
		}
		set
		{
			BattleTurnTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharCount
	{
		get
		{
			return CharCount_;
		}
		set
		{
			CharCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HeroRarity => HeroRarity_;

	[DebuggerNonUserCode]
	public bool ForbidDailyReward
	{
		get
		{
			return ForbidDailyReward_;
		}
		set
		{
			ForbidDailyReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointActorPropertyType PropertyType
	{
		get
		{
			return PropertyType_;
		}
		set
		{
			PropertyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoviceSpeedReward
	{
		get
		{
			return NoviceSpeedReward_;
		}
		set
		{
			NoviceSpeedReward_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string GoTOStrStrKey
	{
		get
		{
			return GoTOStrStrKey_;
		}
		set
		{
			GoTOStrStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GoTOStr => ConfigDataUtils._0024MGb(GoTOStrStrKey);

	[DebuggerNonUserCode]
	public string SourceStrKey
	{
		get
		{
			return SourceStrKey_;
		}
		set
		{
			SourceStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SourceStr => ConfigDataUtils._0024MGb(SourceStrKey);

	[DebuggerNonUserCode]
	public string UnlockStrKey
	{
		get
		{
			return UnlockStrKey_;
		}
		set
		{
			UnlockStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockStr => ConfigDataUtils._0024MGb(UnlockStrKey);

	[DebuggerNonUserCode]
	public string RewardTipStrKey
	{
		get
		{
			return RewardTipStrKey_;
		}
		set
		{
			RewardTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RewardTipStr => ConfigDataUtils._0024MGb(RewardTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAppointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointInfo(ConfigDataAppointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		AppointType_ = _1.AppointType_;
		FunctionType_ = _1.FunctionType_;
		RelatedLevelIdList_ = _1.RelatedLevelIdList_.Clone();
		UnlockCond_ = _1.UnlockCond_.Clone();
		ItemICon_ = _1.ItemICon_;
		Icon_ = _1.Icon_;
		EnergyCost_ = _1.EnergyCost_;
		PlayerExp_ = _1.PlayerExp_;
		NormalDropId_ = _1.NormalDropId_;
		NormalDailyRewardDropId_ = _1.NormalDailyRewardDropId_;
		SpecialDropIdList_ = _1.SpecialDropIdList_.Clone();
		SpecialDailyRewardDropIdList_ = _1.SpecialDailyRewardDropIdList_.Clone();
		DefaultTime_ = _1.DefaultTime_;
		BattleTurnTime_ = _1.BattleTurnTime_;
		CharCount_ = _1.CharCount_;
		HeroRarity_ = _1.HeroRarity_.Clone();
		ForbidDailyReward_ = _1.ForbidDailyReward_;
		PropertyType_ = _1.PropertyType_;
		NoviceSpeedReward_ = _1.NoviceSpeedReward_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		GoTOStrStrKey_ = _1.GoTOStrStrKey_;
		SourceStrKey_ = _1.SourceStrKey_;
		UnlockStrKey_ = _1.UnlockStrKey_;
		RewardTipStrKey_ = _1.RewardTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointInfo Clone()
	{
		return new ConfigDataAppointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAppointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAppointInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (AppointType != _1.AppointType)
		{
			return false;
		}
		if (FunctionType != _1.FunctionType)
		{
			return false;
		}
		if (!RelatedLevelIdList_.Equals(_1.RelatedLevelIdList_))
		{
			return false;
		}
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (ItemICon != _1.ItemICon)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (EnergyCost != _1.EnergyCost)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (NormalDropId != _1.NormalDropId)
		{
			return false;
		}
		if (NormalDailyRewardDropId != _1.NormalDailyRewardDropId)
		{
			return false;
		}
		if (!SpecialDropIdList_.Equals(_1.SpecialDropIdList_))
		{
			return false;
		}
		if (!SpecialDailyRewardDropIdList_.Equals(_1.SpecialDailyRewardDropIdList_))
		{
			return false;
		}
		if (DefaultTime != _1.DefaultTime)
		{
			return false;
		}
		if (BattleTurnTime != _1.BattleTurnTime)
		{
			return false;
		}
		if (CharCount != _1.CharCount)
		{
			return false;
		}
		if (!HeroRarity_.Equals(_1.HeroRarity_))
		{
			return false;
		}
		if (ForbidDailyReward != _1.ForbidDailyReward)
		{
			return false;
		}
		if (PropertyType != _1.PropertyType)
		{
			return false;
		}
		if (NoviceSpeedReward != _1.NoviceSpeedReward)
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
		if (GoTOStrStrKey != _1.GoTOStrStrKey)
		{
			return false;
		}
		if (SourceStrKey != _1.SourceStrKey)
		{
			return false;
		}
		if (UnlockStrKey != _1.UnlockStrKey)
		{
			return false;
		}
		if (RewardTipStrKey != _1.RewardTipStrKey)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (AppointType != AppointType.AppointType_Unknow)
		{
			num ^= AppointType.GetHashCode();
		}
		if (FunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= FunctionType.GetHashCode();
		}
		num ^= RelatedLevelIdList_.GetHashCode();
		num ^= UnlockCond_.GetHashCode();
		if (ItemICon.Length != 0)
		{
			num ^= ItemICon.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (NormalDropId != 0)
		{
			num ^= NormalDropId.GetHashCode();
		}
		if (NormalDailyRewardDropId != 0)
		{
			num ^= NormalDailyRewardDropId.GetHashCode();
		}
		num ^= SpecialDropIdList_.GetHashCode();
		num ^= SpecialDailyRewardDropIdList_.GetHashCode();
		if (DefaultTime != 0)
		{
			num ^= DefaultTime.GetHashCode();
		}
		if (BattleTurnTime != 0)
		{
			num ^= BattleTurnTime.GetHashCode();
		}
		if (CharCount != 0)
		{
			num ^= CharCount.GetHashCode();
		}
		num ^= HeroRarity_.GetHashCode();
		if (ForbidDailyReward)
		{
			num ^= ForbidDailyReward.GetHashCode();
		}
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			num ^= PropertyType.GetHashCode();
		}
		if (NoviceSpeedReward != 0)
		{
			num ^= NoviceSpeedReward.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (GoTOStrStrKey.Length != 0)
		{
			num ^= GoTOStrStrKey.GetHashCode();
		}
		if (SourceStrKey.Length != 0)
		{
			num ^= SourceStrKey.GetHashCode();
		}
		if (UnlockStrKey.Length != 0)
		{
			num ^= UnlockStrKey.GetHashCode();
		}
		if (RewardTipStrKey.Length != 0)
		{
			num ^= RewardTipStrKey.GetHashCode();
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
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (AppointType != AppointType.AppointType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)AppointType);
		}
		if (FunctionType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)FunctionType);
		}
		RelatedLevelIdList_.WriteTo(_1, _repeated_RelatedLevelIdList_codec);
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (ItemICon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ItemICon);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Icon);
		}
		if (EnergyCost != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(PlayerExp);
		}
		if (NormalDropId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(NormalDropId);
		}
		if (NormalDailyRewardDropId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(NormalDailyRewardDropId);
		}
		SpecialDropIdList_.WriteTo(_1, _repeated_SpecialDropIdList_codec);
		SpecialDailyRewardDropIdList_.WriteTo(_1, _repeated_SpecialDailyRewardDropIdList_codec);
		if (DefaultTime != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DefaultTime);
		}
		if (BattleTurnTime != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(BattleTurnTime);
		}
		if (CharCount != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(CharCount);
		}
		HeroRarity_.WriteTo(_1, _repeated_HeroRarity_codec);
		if (ForbidDailyReward)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteBool(ForbidDailyReward);
		}
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteEnum((int)PropertyType);
		}
		if (NoviceSpeedReward != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(NoviceSpeedReward);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(DescriptionStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(NameStrKey);
		}
		if (GoTOStrStrKey.Length != 0)
		{
			_1.WriteRawTag(202, 1);
			_1.WriteString(GoTOStrStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			_1.WriteRawTag(210, 1);
			_1.WriteString(SourceStrKey);
		}
		if (UnlockStrKey.Length != 0)
		{
			_1.WriteRawTag(218, 1);
			_1.WriteString(UnlockStrKey);
		}
		if (RewardTipStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 1);
			_1.WriteString(RewardTipStrKey);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (AppointType != AppointType.AppointType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AppointType);
		}
		if (FunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FunctionType);
		}
		num += RelatedLevelIdList_.CalculateSize(_repeated_RelatedLevelIdList_codec);
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (ItemICon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemICon);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (NormalDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalDropId);
		}
		if (NormalDailyRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalDailyRewardDropId);
		}
		num += SpecialDropIdList_.CalculateSize(_repeated_SpecialDropIdList_codec);
		num += SpecialDailyRewardDropIdList_.CalculateSize(_repeated_SpecialDailyRewardDropIdList_codec);
		if (DefaultTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefaultTime);
		}
		if (BattleTurnTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleTurnTime);
		}
		if (CharCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharCount);
		}
		num += HeroRarity_.CalculateSize(_repeated_HeroRarity_codec);
		if (ForbidDailyReward)
		{
			num += 3;
		}
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)PropertyType);
		}
		if (NoviceSpeedReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NoviceSpeedReward);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (GoTOStrStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GoTOStrStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SourceStrKey);
		}
		if (UnlockStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(UnlockStrKey);
		}
		if (RewardTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RewardTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAppointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.AppointType != AppointType.AppointType_Unknow)
		{
			AppointType = _1.AppointType;
		}
		if (_1.FunctionType != GameFunctionType.GameFunctionType_None)
		{
			FunctionType = _1.FunctionType;
		}
		if (RelatedLevelIdList_ == CommonFields.DefaultInts)
		{
			RelatedLevelIdList_ = CommonFields.TempInts;
			RelatedLevelIdList_.Add(_1.RelatedLevelIdList_);
			if (RelatedLevelIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RelatedLevelIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RelatedLevelIdList_.Add(_1.RelatedLevelIdList_);
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (_1.ItemICon.Length != 0)
		{
			ItemICon = _1.ItemICon;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.EnergyCost != 0)
		{
			EnergyCost = _1.EnergyCost;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.NormalDropId != 0)
		{
			NormalDropId = _1.NormalDropId;
		}
		if (_1.NormalDailyRewardDropId != 0)
		{
			NormalDailyRewardDropId = _1.NormalDailyRewardDropId;
		}
		if (SpecialDropIdList_ == CommonFields.DefaultInts)
		{
			SpecialDropIdList_ = CommonFields.TempInts;
			SpecialDropIdList_.Add(_1.SpecialDropIdList_);
			if (SpecialDropIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SpecialDropIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SpecialDropIdList_.Add(_1.SpecialDropIdList_);
		}
		if (SpecialDailyRewardDropIdList_ == CommonFields.DefaultInts)
		{
			SpecialDailyRewardDropIdList_ = CommonFields.TempInts;
			SpecialDailyRewardDropIdList_.Add(_1.SpecialDailyRewardDropIdList_);
			if (SpecialDailyRewardDropIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SpecialDailyRewardDropIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SpecialDailyRewardDropIdList_.Add(_1.SpecialDailyRewardDropIdList_);
		}
		if (_1.DefaultTime != 0)
		{
			DefaultTime = _1.DefaultTime;
		}
		if (_1.BattleTurnTime != 0)
		{
			BattleTurnTime = _1.BattleTurnTime;
		}
		if (_1.CharCount != 0)
		{
			CharCount = _1.CharCount;
		}
		if (HeroRarity_ == CommonFields.DefaultInts)
		{
			HeroRarity_ = CommonFields.TempInts;
			HeroRarity_.Add(_1.HeroRarity_);
			if (HeroRarity_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HeroRarity_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HeroRarity_.Add(_1.HeroRarity_);
		}
		if (_1.ForbidDailyReward)
		{
			ForbidDailyReward = _1.ForbidDailyReward;
		}
		if (_1.PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			PropertyType = _1.PropertyType;
		}
		if (_1.NoviceSpeedReward != 0)
		{
			NoviceSpeedReward = _1.NoviceSpeedReward;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.GoTOStrStrKey.Length != 0)
		{
			GoTOStrStrKey = _1.GoTOStrStrKey;
		}
		if (_1.SourceStrKey.Length != 0)
		{
			SourceStrKey = _1.SourceStrKey;
		}
		if (_1.UnlockStrKey.Length != 0)
		{
			UnlockStrKey = _1.UnlockStrKey;
		}
		if (_1.RewardTipStrKey.Length != 0)
		{
			RewardTipStrKey = _1.RewardTipStrKey;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				AppointType_ = (AppointType)_1.ReadEnum();
				break;
			case 40u:
				FunctionType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (RelatedLevelIdList_ == CommonFields.DefaultInts)
				{
					RelatedLevelIdList_ = CommonFields.TempInts;
					RelatedLevelIdList_.AddEntriesFrom(_1, _repeated_RelatedLevelIdList_codec);
					if (RelatedLevelIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RelatedLevelIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RelatedLevelIdList_.AddEntriesFrom(_1, _repeated_RelatedLevelIdList_codec);
				}
				break;
			case 58u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 66u:
				ItemICon = string.Intern(_1.ReadString());
				break;
			case 74u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 80u:
				EnergyCost = _1.ReadInt32();
				break;
			case 88u:
				PlayerExp = _1.ReadInt32();
				break;
			case 96u:
				NormalDropId = _1.ReadInt32();
				break;
			case 104u:
				NormalDailyRewardDropId = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (SpecialDropIdList_ == CommonFields.DefaultInts)
				{
					SpecialDropIdList_ = CommonFields.TempInts;
					SpecialDropIdList_.AddEntriesFrom(_1, _repeated_SpecialDropIdList_codec);
					if (SpecialDropIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SpecialDropIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SpecialDropIdList_.AddEntriesFrom(_1, _repeated_SpecialDropIdList_codec);
				}
				break;
			case 120u:
			case 122u:
				if (SpecialDailyRewardDropIdList_ == CommonFields.DefaultInts)
				{
					SpecialDailyRewardDropIdList_ = CommonFields.TempInts;
					SpecialDailyRewardDropIdList_.AddEntriesFrom(_1, _repeated_SpecialDailyRewardDropIdList_codec);
					if (SpecialDailyRewardDropIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SpecialDailyRewardDropIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SpecialDailyRewardDropIdList_.AddEntriesFrom(_1, _repeated_SpecialDailyRewardDropIdList_codec);
				}
				break;
			case 128u:
				DefaultTime = _1.ReadInt32();
				break;
			case 136u:
				BattleTurnTime = _1.ReadInt32();
				break;
			case 144u:
				CharCount = _1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (HeroRarity_ == CommonFields.DefaultInts)
				{
					HeroRarity_ = CommonFields.TempInts;
					HeroRarity_.AddEntriesFrom(_1, _repeated_HeroRarity_codec);
					if (HeroRarity_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HeroRarity_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HeroRarity_.AddEntriesFrom(_1, _repeated_HeroRarity_codec);
				}
				break;
			case 160u:
				ForbidDailyReward = _1.ReadBool();
				break;
			case 168u:
				PropertyType_ = (AppointActorPropertyType)_1.ReadEnum();
				break;
			case 176u:
				NoviceSpeedReward = _1.ReadInt32();
				break;
			case 186u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			case 194u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 202u:
				GoTOStrStrKey = string.Intern(_1.ReadString());
				break;
			case 210u:
				SourceStrKey = string.Intern(_1.ReadString());
				break;
			case 218u:
				UnlockStrKey = string.Intern(_1.ReadString());
				break;
			case 226u:
				RewardTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
