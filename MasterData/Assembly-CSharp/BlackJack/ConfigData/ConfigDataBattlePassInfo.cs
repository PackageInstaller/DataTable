using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattlePassInfo : IMessage<ConfigDataBattlePassInfo>, IMessage, IEquatable<ConfigDataBattlePassInfo>, IDeepCloneable<ConfigDataBattlePassInfo>
{
	public static Dictionary<int, int> MissionId2OperationalActivityIdDic = new Dictionary<int, int>();

	public static Dictionary<int, int> OperationalActivityId2BattlePassIdDic = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataBattlePassInfo> _parser = new MessageParser<ConfigDataBattlePassInfo>(() => new ConfigDataBattlePassInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalActivationFieldNumber = 3;

	private int NormalActivation_;

	public const int AdvanceActivitionFieldNumber = 4;

	private int AdvanceActivition_;

	public const int DiffencePriceActivitionFieldNumber = 5;

	private int DiffencePriceActivition_;

	public const int AdvanceActivitionRewardFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_AdvanceActivitionReward_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> AdvanceActivitionReward_ = CommonFields.DefaultItemInfos;

	public const int CanBuyMaxLevelFieldNumber = 7;

	private int CanBuyMaxLevel_;

	public const int LevelMaxFieldNumber = 8;

	private int LevelMax_;

	public const int ExtraExpFieldNumber = 9;

	private int ExtraExp_;

	public const int ExtraNormalRewardFieldNumber = 10;

	private int ExtraNormalReward_;

	public const int ExtraAdvanceRewardFieldNumber = 11;

	private int ExtraAdvanceReward_;

	public const int ActivityIdFieldNumber = 12;

	private int ActivityId_;

	public const int WeekExpLimitFieldNumber = 13;

	private int WeekExpLimit_;

	public const int MissionListFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	public const int RewardMailIdFieldNumber = 15;

	private int RewardMailId_;

	public const int FreeActivationIconFieldNumber = 16;

	private string FreeActivationIcon_ = "";

	public const int NormalActivationShowIDFieldNumber = 17;

	private int NormalActivationShowID_;

	public const int AdvanceActivationShowIDFieldNumber = 18;

	private int AdvanceActivationShowID_;

	public const int DiffencePriceActivitionShowIDFieldNumber = 19;

	private int DiffencePriceActivitionShowID_;

	public const int RewardQuantShowFieldNumber = 20;

	private int RewardQuantShow_;

	public const int RewardItemIdFieldNumber = 21;

	private int RewardItemId_;

	public const int RewardSkinItemIdsFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_RewardSkinItemIds_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> RewardSkinItemIds_ = CommonFields.DefaultInts;

	public const int RewardSpinePathFieldNumber = 23;

	private string RewardSpinePath_ = "";

	public const int VoiceFieldNumber = 24;

	private string Voice_ = "";

	public const int SpinePosFieldNumber = 25;

	private static readonly FieldCodec<int> _repeated_SpinePos_codec = FieldCodec.ForInt32(202u);

	private RepeatedField<int> SpinePos_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 26;

	private string NameStrKey_ = "";

	public const int RewardNameStrKeyFieldNumber = 27;

	private string RewardNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattlePassInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattlePassInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NormalActivation
	{
		get
		{
			return NormalActivation_;
		}
		set
		{
			NormalActivation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AdvanceActivition
	{
		get
		{
			return AdvanceActivition_;
		}
		set
		{
			AdvanceActivition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiffencePriceActivition
	{
		get
		{
			return DiffencePriceActivition_;
		}
		set
		{
			DiffencePriceActivition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> AdvanceActivitionReward => AdvanceActivitionReward_;

	[DebuggerNonUserCode]
	public int CanBuyMaxLevel
	{
		get
		{
			return CanBuyMaxLevel_;
		}
		set
		{
			CanBuyMaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelMax
	{
		get
		{
			return LevelMax_;
		}
		set
		{
			LevelMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraExp
	{
		get
		{
			return ExtraExp_;
		}
		set
		{
			ExtraExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraNormalReward
	{
		get
		{
			return ExtraNormalReward_;
		}
		set
		{
			ExtraNormalReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraAdvanceReward
	{
		get
		{
			return ExtraAdvanceReward_;
		}
		set
		{
			ExtraAdvanceReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeekExpLimit
	{
		get
		{
			return WeekExpLimit_;
		}
		set
		{
			WeekExpLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public int RewardMailId
	{
		get
		{
			return RewardMailId_;
		}
		set
		{
			RewardMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FreeActivationIcon
	{
		get
		{
			return FreeActivationIcon_;
		}
		set
		{
			FreeActivationIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NormalActivationShowID
	{
		get
		{
			return NormalActivationShowID_;
		}
		set
		{
			NormalActivationShowID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AdvanceActivationShowID
	{
		get
		{
			return AdvanceActivationShowID_;
		}
		set
		{
			AdvanceActivationShowID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiffencePriceActivitionShowID
	{
		get
		{
			return DiffencePriceActivitionShowID_;
		}
		set
		{
			DiffencePriceActivitionShowID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardQuantShow
	{
		get
		{
			return RewardQuantShow_;
		}
		set
		{
			RewardQuantShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardItemId
	{
		get
		{
			return RewardItemId_;
		}
		set
		{
			RewardItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardSkinItemIds => RewardSkinItemIds_;

	[DebuggerNonUserCode]
	public string RewardSpinePath
	{
		get
		{
			return RewardSpinePath_;
		}
		set
		{
			RewardSpinePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Voice
	{
		get
		{
			return Voice_;
		}
		set
		{
			Voice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SpinePos => SpinePos_;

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

	public string FreeActivationName => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string RewardNameStrKey
	{
		get
		{
			return RewardNameStrKey_;
		}
		set
		{
			RewardNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RewardName => ConfigDataUtils._0024kGb(RewardNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattlePassInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassInfo(ConfigDataBattlePassInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalActivation_ = _1.NormalActivation_;
		AdvanceActivition_ = _1.AdvanceActivition_;
		DiffencePriceActivition_ = _1.DiffencePriceActivition_;
		AdvanceActivitionReward_ = _1.AdvanceActivitionReward_.Clone();
		CanBuyMaxLevel_ = _1.CanBuyMaxLevel_;
		LevelMax_ = _1.LevelMax_;
		ExtraExp_ = _1.ExtraExp_;
		ExtraNormalReward_ = _1.ExtraNormalReward_;
		ExtraAdvanceReward_ = _1.ExtraAdvanceReward_;
		ActivityId_ = _1.ActivityId_;
		WeekExpLimit_ = _1.WeekExpLimit_;
		MissionList_ = _1.MissionList_.Clone();
		RewardMailId_ = _1.RewardMailId_;
		FreeActivationIcon_ = _1.FreeActivationIcon_;
		NormalActivationShowID_ = _1.NormalActivationShowID_;
		AdvanceActivationShowID_ = _1.AdvanceActivationShowID_;
		DiffencePriceActivitionShowID_ = _1.DiffencePriceActivitionShowID_;
		RewardQuantShow_ = _1.RewardQuantShow_;
		RewardItemId_ = _1.RewardItemId_;
		RewardSkinItemIds_ = _1.RewardSkinItemIds_.Clone();
		RewardSpinePath_ = _1.RewardSpinePath_;
		Voice_ = _1.Voice_;
		SpinePos_ = _1.SpinePos_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		RewardNameStrKey_ = _1.RewardNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassInfo Clone()
	{
		return new ConfigDataBattlePassInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattlePassInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattlePassInfo _1)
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
		if (NormalActivation != _1.NormalActivation)
		{
			return false;
		}
		if (AdvanceActivition != _1.AdvanceActivition)
		{
			return false;
		}
		if (DiffencePriceActivition != _1.DiffencePriceActivition)
		{
			return false;
		}
		if (!AdvanceActivitionReward_.Equals(_1.AdvanceActivitionReward_))
		{
			return false;
		}
		if (CanBuyMaxLevel != _1.CanBuyMaxLevel)
		{
			return false;
		}
		if (LevelMax != _1.LevelMax)
		{
			return false;
		}
		if (ExtraExp != _1.ExtraExp)
		{
			return false;
		}
		if (ExtraNormalReward != _1.ExtraNormalReward)
		{
			return false;
		}
		if (ExtraAdvanceReward != _1.ExtraAdvanceReward)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (WeekExpLimit != _1.WeekExpLimit)
		{
			return false;
		}
		if (!MissionList_.Equals(_1.MissionList_))
		{
			return false;
		}
		if (RewardMailId != _1.RewardMailId)
		{
			return false;
		}
		if (FreeActivationIcon != _1.FreeActivationIcon)
		{
			return false;
		}
		if (NormalActivationShowID != _1.NormalActivationShowID)
		{
			return false;
		}
		if (AdvanceActivationShowID != _1.AdvanceActivationShowID)
		{
			return false;
		}
		if (DiffencePriceActivitionShowID != _1.DiffencePriceActivitionShowID)
		{
			return false;
		}
		if (RewardQuantShow != _1.RewardQuantShow)
		{
			return false;
		}
		if (RewardItemId != _1.RewardItemId)
		{
			return false;
		}
		if (!RewardSkinItemIds_.Equals(_1.RewardSkinItemIds_))
		{
			return false;
		}
		if (RewardSpinePath != _1.RewardSpinePath)
		{
			return false;
		}
		if (Voice != _1.Voice)
		{
			return false;
		}
		if (!SpinePos_.Equals(_1.SpinePos_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (RewardNameStrKey != _1.RewardNameStrKey)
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
		if (NormalActivation != 0)
		{
			num ^= NormalActivation.GetHashCode();
		}
		if (AdvanceActivition != 0)
		{
			num ^= AdvanceActivition.GetHashCode();
		}
		if (DiffencePriceActivition != 0)
		{
			num ^= DiffencePriceActivition.GetHashCode();
		}
		num ^= AdvanceActivitionReward_.GetHashCode();
		if (CanBuyMaxLevel != 0)
		{
			num ^= CanBuyMaxLevel.GetHashCode();
		}
		if (LevelMax != 0)
		{
			num ^= LevelMax.GetHashCode();
		}
		if (ExtraExp != 0)
		{
			num ^= ExtraExp.GetHashCode();
		}
		if (ExtraNormalReward != 0)
		{
			num ^= ExtraNormalReward.GetHashCode();
		}
		if (ExtraAdvanceReward != 0)
		{
			num ^= ExtraAdvanceReward.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (WeekExpLimit != 0)
		{
			num ^= WeekExpLimit.GetHashCode();
		}
		num ^= MissionList_.GetHashCode();
		if (RewardMailId != 0)
		{
			num ^= RewardMailId.GetHashCode();
		}
		if (FreeActivationIcon.Length != 0)
		{
			num ^= FreeActivationIcon.GetHashCode();
		}
		if (NormalActivationShowID != 0)
		{
			num ^= NormalActivationShowID.GetHashCode();
		}
		if (AdvanceActivationShowID != 0)
		{
			num ^= AdvanceActivationShowID.GetHashCode();
		}
		if (DiffencePriceActivitionShowID != 0)
		{
			num ^= DiffencePriceActivitionShowID.GetHashCode();
		}
		if (RewardQuantShow != 0)
		{
			num ^= RewardQuantShow.GetHashCode();
		}
		if (RewardItemId != 0)
		{
			num ^= RewardItemId.GetHashCode();
		}
		num ^= RewardSkinItemIds_.GetHashCode();
		if (RewardSpinePath.Length != 0)
		{
			num ^= RewardSpinePath.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		num ^= SpinePos_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (RewardNameStrKey.Length != 0)
		{
			num ^= RewardNameStrKey.GetHashCode();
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
		if (NormalActivation != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NormalActivation);
		}
		if (AdvanceActivition != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AdvanceActivition);
		}
		if (DiffencePriceActivition != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DiffencePriceActivition);
		}
		AdvanceActivitionReward_.WriteTo(_1, _repeated_AdvanceActivitionReward_codec);
		if (CanBuyMaxLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CanBuyMaxLevel);
		}
		if (LevelMax != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(LevelMax);
		}
		if (ExtraExp != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ExtraExp);
		}
		if (ExtraNormalReward != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ExtraNormalReward);
		}
		if (ExtraAdvanceReward != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ExtraAdvanceReward);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(ActivityId);
		}
		if (WeekExpLimit != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(WeekExpLimit);
		}
		MissionList_.WriteTo(_1, _repeated_MissionList_codec);
		if (RewardMailId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(RewardMailId);
		}
		if (FreeActivationIcon.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(FreeActivationIcon);
		}
		if (NormalActivationShowID != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(NormalActivationShowID);
		}
		if (AdvanceActivationShowID != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(AdvanceActivationShowID);
		}
		if (DiffencePriceActivitionShowID != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(DiffencePriceActivitionShowID);
		}
		if (RewardQuantShow != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(RewardQuantShow);
		}
		if (RewardItemId != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(RewardItemId);
		}
		RewardSkinItemIds_.WriteTo(_1, _repeated_RewardSkinItemIds_codec);
		if (RewardSpinePath.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(RewardSpinePath);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(Voice);
		}
		SpinePos_.WriteTo(_1, _repeated_SpinePos_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(210, 1);
			_1.WriteString(NameStrKey);
		}
		if (RewardNameStrKey.Length != 0)
		{
			_1.WriteRawTag(218, 1);
			_1.WriteString(RewardNameStrKey);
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
		if (NormalActivation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalActivation);
		}
		if (AdvanceActivition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AdvanceActivition);
		}
		if (DiffencePriceActivition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiffencePriceActivition);
		}
		num += AdvanceActivitionReward_.CalculateSize(_repeated_AdvanceActivitionReward_codec);
		if (CanBuyMaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanBuyMaxLevel);
		}
		if (LevelMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelMax);
		}
		if (ExtraExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraExp);
		}
		if (ExtraNormalReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraNormalReward);
		}
		if (ExtraAdvanceReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraAdvanceReward);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (WeekExpLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekExpLimit);
		}
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		if (RewardMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardMailId);
		}
		if (FreeActivationIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FreeActivationIcon);
		}
		if (NormalActivationShowID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NormalActivationShowID);
		}
		if (AdvanceActivationShowID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AdvanceActivationShowID);
		}
		if (DiffencePriceActivitionShowID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DiffencePriceActivitionShowID);
		}
		if (RewardQuantShow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RewardQuantShow);
		}
		if (RewardItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RewardItemId);
		}
		num += RewardSkinItemIds_.CalculateSize(_repeated_RewardSkinItemIds_codec);
		if (RewardSpinePath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RewardSpinePath);
		}
		if (Voice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Voice);
		}
		num += SpinePos_.CalculateSize(_repeated_SpinePos_codec);
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (RewardNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RewardNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattlePassInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NormalActivation != 0)
		{
			NormalActivation = _1.NormalActivation;
		}
		if (_1.AdvanceActivition != 0)
		{
			AdvanceActivition = _1.AdvanceActivition;
		}
		if (_1.DiffencePriceActivition != 0)
		{
			DiffencePriceActivition = _1.DiffencePriceActivition;
		}
		if (AdvanceActivitionReward_ == CommonFields.DefaultItemInfos)
		{
			AdvanceActivitionReward_ = CommonFields.TempItemInfos;
			AdvanceActivitionReward_.Add(_1.AdvanceActivitionReward_);
			if (AdvanceActivitionReward_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				AdvanceActivitionReward_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			AdvanceActivitionReward_.Add(_1.AdvanceActivitionReward_);
		}
		if (_1.CanBuyMaxLevel != 0)
		{
			CanBuyMaxLevel = _1.CanBuyMaxLevel;
		}
		if (_1.LevelMax != 0)
		{
			LevelMax = _1.LevelMax;
		}
		if (_1.ExtraExp != 0)
		{
			ExtraExp = _1.ExtraExp;
		}
		if (_1.ExtraNormalReward != 0)
		{
			ExtraNormalReward = _1.ExtraNormalReward;
		}
		if (_1.ExtraAdvanceReward != 0)
		{
			ExtraAdvanceReward = _1.ExtraAdvanceReward;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.WeekExpLimit != 0)
		{
			WeekExpLimit = _1.WeekExpLimit;
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(_1.MissionList_);
			if (MissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionList_.Add(_1.MissionList_);
		}
		if (_1.RewardMailId != 0)
		{
			RewardMailId = _1.RewardMailId;
		}
		if (_1.FreeActivationIcon.Length != 0)
		{
			FreeActivationIcon = _1.FreeActivationIcon;
		}
		if (_1.NormalActivationShowID != 0)
		{
			NormalActivationShowID = _1.NormalActivationShowID;
		}
		if (_1.AdvanceActivationShowID != 0)
		{
			AdvanceActivationShowID = _1.AdvanceActivationShowID;
		}
		if (_1.DiffencePriceActivitionShowID != 0)
		{
			DiffencePriceActivitionShowID = _1.DiffencePriceActivitionShowID;
		}
		if (_1.RewardQuantShow != 0)
		{
			RewardQuantShow = _1.RewardQuantShow;
		}
		if (_1.RewardItemId != 0)
		{
			RewardItemId = _1.RewardItemId;
		}
		if (RewardSkinItemIds_ == CommonFields.DefaultInts)
		{
			RewardSkinItemIds_ = CommonFields.TempInts;
			RewardSkinItemIds_.Add(_1.RewardSkinItemIds_);
			if (RewardSkinItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardSkinItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardSkinItemIds_.Add(_1.RewardSkinItemIds_);
		}
		if (_1.RewardSpinePath.Length != 0)
		{
			RewardSpinePath = _1.RewardSpinePath;
		}
		if (_1.Voice.Length != 0)
		{
			Voice = _1.Voice;
		}
		if (SpinePos_ == CommonFields.DefaultInts)
		{
			SpinePos_ = CommonFields.TempInts;
			SpinePos_.Add(_1.SpinePos_);
			if (SpinePos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SpinePos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SpinePos_.Add(_1.SpinePos_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.RewardNameStrKey.Length != 0)
		{
			RewardNameStrKey = _1.RewardNameStrKey;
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
				NormalActivation = _1.ReadInt32();
				break;
			case 32u:
				AdvanceActivition = _1.ReadInt32();
				break;
			case 40u:
				DiffencePriceActivition = _1.ReadInt32();
				break;
			case 50u:
				if (AdvanceActivitionReward_ == CommonFields.DefaultItemInfos)
				{
					AdvanceActivitionReward_ = CommonFields.TempItemInfos;
					AdvanceActivitionReward_.AddEntriesFrom(_1, _repeated_AdvanceActivitionReward_codec);
					if (AdvanceActivitionReward_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						AdvanceActivitionReward_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					AdvanceActivitionReward_.AddEntriesFrom(_1, _repeated_AdvanceActivitionReward_codec);
				}
				break;
			case 56u:
				CanBuyMaxLevel = _1.ReadInt32();
				break;
			case 64u:
				LevelMax = _1.ReadInt32();
				break;
			case 72u:
				ExtraExp = _1.ReadInt32();
				break;
			case 80u:
				ExtraNormalReward = _1.ReadInt32();
				break;
			case 88u:
				ExtraAdvanceReward = _1.ReadInt32();
				break;
			case 96u:
				ActivityId = _1.ReadInt32();
				break;
			case 104u:
				WeekExpLimit = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
					if (MissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
				}
				break;
			case 120u:
				RewardMailId = _1.ReadInt32();
				break;
			case 130u:
				FreeActivationIcon = string.Intern(_1.ReadString());
				break;
			case 136u:
				NormalActivationShowID = _1.ReadInt32();
				break;
			case 144u:
				AdvanceActivationShowID = _1.ReadInt32();
				break;
			case 152u:
				DiffencePriceActivitionShowID = _1.ReadInt32();
				break;
			case 160u:
				RewardQuantShow = _1.ReadInt32();
				break;
			case 168u:
				RewardItemId = _1.ReadInt32();
				break;
			case 176u:
			case 178u:
				if (RewardSkinItemIds_ == CommonFields.DefaultInts)
				{
					RewardSkinItemIds_ = CommonFields.TempInts;
					RewardSkinItemIds_.AddEntriesFrom(_1, _repeated_RewardSkinItemIds_codec);
					if (RewardSkinItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardSkinItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardSkinItemIds_.AddEntriesFrom(_1, _repeated_RewardSkinItemIds_codec);
				}
				break;
			case 186u:
				RewardSpinePath = string.Intern(_1.ReadString());
				break;
			case 194u:
				Voice = string.Intern(_1.ReadString());
				break;
			case 200u:
			case 202u:
				if (SpinePos_ == CommonFields.DefaultInts)
				{
					SpinePos_ = CommonFields.TempInts;
					SpinePos_.AddEntriesFrom(_1, _repeated_SpinePos_codec);
					if (SpinePos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SpinePos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SpinePos_.AddEntriesFrom(_1, _repeated_SpinePos_codec);
				}
				break;
			case 210u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 218u:
				RewardNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
