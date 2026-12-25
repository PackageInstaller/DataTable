using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProEntryInfo : IMessage<ConfigDataJiuRuProEntryInfo>, IMessage, IEquatable<ConfigDataJiuRuProEntryInfo>, IDeepCloneable<ConfigDataJiuRuProEntryInfo>
{
	public static int TURNROUND_MAX = 9999;

	public List<ConfigDataJiuRuProLevelInfo> NormalLevelList = new List<ConfigDataJiuRuProLevelInfo>();

	public List<ConfigDataJiuRuProLevelInfo> InfinityLevelLs = new List<ConfigDataJiuRuProLevelInfo>();

	private static readonly MessageParser<ConfigDataJiuRuProEntryInfo> _parser = new MessageParser<ConfigDataJiuRuProEntryInfo>(() => new ConfigDataJiuRuProEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LimitedCareersFieldNumber = 3;

	private static readonly FieldCodec<CareerType> _repeated_LimitedCareers_codec = FieldCodec.ForEnum(26u, (CareerType p1) => (int)p1, (int p1) => (CareerType)p1);

	private RepeatedField<CareerType> LimitedCareers_ = CommonFields.DefaultCareerTypes;

	public const int LimitedSignsFieldNumber = 4;

	private static readonly FieldCodec<ActorSign> _repeated_LimitedSigns_codec = FieldCodec.ForEnum(34u, (ActorSign p1) => (int)p1, (int p1) => (ActorSign)p1);

	private RepeatedField<ActorSign> LimitedSigns_ = CommonFields.DefaultActorSigns;

	public const int GlobalRuleIdFieldNumber = 5;

	private int GlobalRuleId_;

	public const int NormalGroupIdFieldNumber = 6;

	private int NormalGroupId_;

	public const int InfinityGroupIdFieldNumber = 7;

	private int InfinityGroupId_;

	public const int BattleSceneGroupIdFieldNumber = 8;

	private int BattleSceneGroupId_;

	public const int AffixGroupIdFieldNumber = 9;

	private int AffixGroupId_;

	public const int JumpRoundInfosFieldNumber = 10;

	private static readonly FieldCodec<JRProJumpRoundInfo> _repeated_JumpRoundInfos_codec = FieldCodec.ForMessage(82u, JRProJumpRoundInfo.Parser);

	private RepeatedField<JRProJumpRoundInfo> JumpRoundInfos_ = CommonFields.DefaultJRProJumpRoundInfos;

	public const int JumpDiedInfosFieldNumber = 11;

	private static readonly FieldCodec<JRProJumpDiedInfo> _repeated_JumpDiedInfos_codec = FieldCodec.ForMessage(90u, JRProJumpDiedInfo.Parser);

	private RepeatedField<JRProJumpDiedInfo> JumpDiedInfos_ = CommonFields.DefaultJRProJumpDiedInfos;

	public const int JumpRoundHardInfosFieldNumber = 12;

	private static readonly FieldCodec<JRProJumpRoundInfo> _repeated_JumpRoundHardInfos_codec = FieldCodec.ForMessage(98u, JRProJumpRoundInfo.Parser);

	private RepeatedField<JRProJumpRoundInfo> JumpRoundHardInfos_ = CommonFields.DefaultJRProJumpRoundInfos;

	public const int JumpDiedHardInfosFieldNumber = 13;

	private static readonly FieldCodec<JRProJumpDiedInfo> _repeated_JumpDiedHardInfos_codec = FieldCodec.ForMessage(106u, JRProJumpDiedInfo.Parser);

	private RepeatedField<JRProJumpDiedInfo> JumpDiedHardInfos_ = CommonFields.DefaultJRProJumpDiedInfos;

	public const int RankRewardGroupIdFieldNumber = 14;

	private int RankRewardGroupId_;

	public const int ESTypeFieldNumber = 15;

	private EquipSeparatorType ESType_;

	public const int BgMaxLevelCountFieldNumber = 16;

	private int BgMaxLevelCount_;

	public const int LevelDifficultyDescParamFieldNumber = 17;

	private int LevelDifficultyDescParam_;

	public const int NameStrKeyFieldNumber = 18;

	private string NameStrKey_ = "";

	public const int ChallengeDescStrKeyFieldNumber = 19;

	private string ChallengeDescStrKey_ = "";

	public const int LevelDifficultyDescStrKeyFieldNumber = 20;

	private string LevelDifficultyDescStrKey_ = "";

	public int NormalLevelMax { get; set; }

	public int InfinityLevelMax { get; set; }

	public ConfigDataJiuRuProAffixGroupInfo GlobalAffixGroup { get; set; }

	public ConfigDataJiuRuProAffixGroupInfo OptionalAffixGroup { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CareerType> LimitedCareers => LimitedCareers_;

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> LimitedSigns => LimitedSigns_;

	[DebuggerNonUserCode]
	public int GlobalRuleId
	{
		get
		{
			return GlobalRuleId_;
		}
		set
		{
			GlobalRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalGroupId
	{
		get
		{
			return NormalGroupId_;
		}
		set
		{
			NormalGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InfinityGroupId
	{
		get
		{
			return InfinityGroupId_;
		}
		set
		{
			InfinityGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneGroupId
	{
		get
		{
			return BattleSceneGroupId_;
		}
		set
		{
			BattleSceneGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AffixGroupId
	{
		get
		{
			return AffixGroupId_;
		}
		set
		{
			AffixGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<JRProJumpRoundInfo> JumpRoundInfos => JumpRoundInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<JRProJumpDiedInfo> JumpDiedInfos => JumpDiedInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<JRProJumpRoundInfo> JumpRoundHardInfos => JumpRoundHardInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<JRProJumpDiedInfo> JumpDiedHardInfos => JumpDiedHardInfos_;

	[DebuggerNonUserCode]
	public int RankRewardGroupId
	{
		get
		{
			return RankRewardGroupId_;
		}
		set
		{
			RankRewardGroupId_ = value;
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
	public int BgMaxLevelCount
	{
		get
		{
			return BgMaxLevelCount_;
		}
		set
		{
			BgMaxLevelCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelDifficultyDescParam
	{
		get
		{
			return LevelDifficultyDescParam_;
		}
		set
		{
			LevelDifficultyDescParam_ = value;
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
	public string ChallengeDescStrKey
	{
		get
		{
			return ChallengeDescStrKey_;
		}
		set
		{
			ChallengeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChallengeDesc => ConfigDataUtils._0024Shb(ChallengeDescStrKey);

	[DebuggerNonUserCode]
	public string LevelDifficultyDescStrKey
	{
		get
		{
			return LevelDifficultyDescStrKey_;
		}
		set
		{
			LevelDifficultyDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelDifficultyDesc => ConfigDataUtils._0024Shb(LevelDifficultyDescStrKey);

	public ConfigDataJiuRuProLevelInfo GetLevelInfo(int p1)
	{
		if (p1 <= 0)
		{
			return null;
		}
		if (p1 <= NormalLevelMax)
		{
			return NormalLevelList.FindLast((ConfigDataJiuRuProLevelInfo configDataJiuRuProLevelInfo) => configDataJiuRuProLevelInfo.LevelNum == p1);
		}
		if (p1 <= InfinityLevelMax)
		{
			return InfinityLevelLs.FindLast((ConfigDataJiuRuProLevelInfo configDataJiuRuProLevelInfo) => configDataJiuRuProLevelInfo.LevelNum == p1);
		}
		if (InfinityLevelLs.Count == 0)
		{
			return null;
		}
		return InfinityLevelLs.get_Item(InfinityLevelLs.Count - 1);
	}

	public bool IsVirtualLevel(int p1)
	{
		return p1 > InfinityLevelMax;
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProEntryInfo(ConfigDataJiuRuProEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LimitedCareers_ = p1.LimitedCareers_.Clone();
		LimitedSigns_ = p1.LimitedSigns_.Clone();
		GlobalRuleId_ = p1.GlobalRuleId_;
		NormalGroupId_ = p1.NormalGroupId_;
		InfinityGroupId_ = p1.InfinityGroupId_;
		BattleSceneGroupId_ = p1.BattleSceneGroupId_;
		AffixGroupId_ = p1.AffixGroupId_;
		JumpRoundInfos_ = p1.JumpRoundInfos_.Clone();
		JumpDiedInfos_ = p1.JumpDiedInfos_.Clone();
		JumpRoundHardInfos_ = p1.JumpRoundHardInfos_.Clone();
		JumpDiedHardInfos_ = p1.JumpDiedHardInfos_.Clone();
		RankRewardGroupId_ = p1.RankRewardGroupId_;
		ESType_ = p1.ESType_;
		BgMaxLevelCount_ = p1.BgMaxLevelCount_;
		LevelDifficultyDescParam_ = p1.LevelDifficultyDescParam_;
		NameStrKey_ = p1.NameStrKey_;
		ChallengeDescStrKey_ = p1.ChallengeDescStrKey_;
		LevelDifficultyDescStrKey_ = p1.LevelDifficultyDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProEntryInfo Clone()
	{
		return new ConfigDataJiuRuProEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProEntryInfo p1)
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
		if (!LimitedCareers_.Equals(p1.LimitedCareers_))
		{
			return false;
		}
		if (!LimitedSigns_.Equals(p1.LimitedSigns_))
		{
			return false;
		}
		if (GlobalRuleId != p1.GlobalRuleId)
		{
			return false;
		}
		if (NormalGroupId != p1.NormalGroupId)
		{
			return false;
		}
		if (InfinityGroupId != p1.InfinityGroupId)
		{
			return false;
		}
		if (BattleSceneGroupId != p1.BattleSceneGroupId)
		{
			return false;
		}
		if (AffixGroupId != p1.AffixGroupId)
		{
			return false;
		}
		if (!JumpRoundInfos_.Equals(p1.JumpRoundInfos_))
		{
			return false;
		}
		if (!JumpDiedInfos_.Equals(p1.JumpDiedInfos_))
		{
			return false;
		}
		if (!JumpRoundHardInfos_.Equals(p1.JumpRoundHardInfos_))
		{
			return false;
		}
		if (!JumpDiedHardInfos_.Equals(p1.JumpDiedHardInfos_))
		{
			return false;
		}
		if (RankRewardGroupId != p1.RankRewardGroupId)
		{
			return false;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (BgMaxLevelCount != p1.BgMaxLevelCount)
		{
			return false;
		}
		if (LevelDifficultyDescParam != p1.LevelDifficultyDescParam)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ChallengeDescStrKey != p1.ChallengeDescStrKey)
		{
			return false;
		}
		if (LevelDifficultyDescStrKey != p1.LevelDifficultyDescStrKey)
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
		num ^= LimitedCareers_.GetHashCode();
		num ^= LimitedSigns_.GetHashCode();
		if (GlobalRuleId != 0)
		{
			num ^= GlobalRuleId.GetHashCode();
		}
		if (NormalGroupId != 0)
		{
			num ^= NormalGroupId.GetHashCode();
		}
		if (InfinityGroupId != 0)
		{
			num ^= InfinityGroupId.GetHashCode();
		}
		if (BattleSceneGroupId != 0)
		{
			num ^= BattleSceneGroupId.GetHashCode();
		}
		if (AffixGroupId != 0)
		{
			num ^= AffixGroupId.GetHashCode();
		}
		num ^= JumpRoundInfos_.GetHashCode();
		num ^= JumpDiedInfos_.GetHashCode();
		num ^= JumpRoundHardInfos_.GetHashCode();
		num ^= JumpDiedHardInfos_.GetHashCode();
		if (RankRewardGroupId != 0)
		{
			num ^= RankRewardGroupId.GetHashCode();
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		if (BgMaxLevelCount != 0)
		{
			num ^= BgMaxLevelCount.GetHashCode();
		}
		if (LevelDifficultyDescParam != 0)
		{
			num ^= LevelDifficultyDescParam.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ChallengeDescStrKey.Length != 0)
		{
			num ^= ChallengeDescStrKey.GetHashCode();
		}
		if (LevelDifficultyDescStrKey.Length != 0)
		{
			num ^= LevelDifficultyDescStrKey.GetHashCode();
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
		LimitedCareers_.WriteTo(p1, _repeated_LimitedCareers_codec);
		LimitedSigns_.WriteTo(p1, _repeated_LimitedSigns_codec);
		if (GlobalRuleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GlobalRuleId);
		}
		if (NormalGroupId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NormalGroupId);
		}
		if (InfinityGroupId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(InfinityGroupId);
		}
		if (BattleSceneGroupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleSceneGroupId);
		}
		if (AffixGroupId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AffixGroupId);
		}
		JumpRoundInfos_.WriteTo(p1, _repeated_JumpRoundInfos_codec);
		JumpDiedInfos_.WriteTo(p1, _repeated_JumpDiedInfos_codec);
		JumpRoundHardInfos_.WriteTo(p1, _repeated_JumpRoundHardInfos_codec);
		JumpDiedHardInfos_.WriteTo(p1, _repeated_JumpDiedHardInfos_codec);
		if (RankRewardGroupId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(RankRewardGroupId);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(120);
			p1.WriteEnum((int)ESType);
		}
		if (BgMaxLevelCount != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(BgMaxLevelCount);
		}
		if (LevelDifficultyDescParam != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(LevelDifficultyDescParam);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(NameStrKey);
		}
		if (ChallengeDescStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(ChallengeDescStrKey);
		}
		if (LevelDifficultyDescStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(LevelDifficultyDescStrKey);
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
		num += LimitedCareers_.CalculateSize(_repeated_LimitedCareers_codec);
		num += LimitedSigns_.CalculateSize(_repeated_LimitedSigns_codec);
		if (GlobalRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GlobalRuleId);
		}
		if (NormalGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalGroupId);
		}
		if (InfinityGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InfinityGroupId);
		}
		if (BattleSceneGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneGroupId);
		}
		if (AffixGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffixGroupId);
		}
		num += JumpRoundInfos_.CalculateSize(_repeated_JumpRoundInfos_codec);
		num += JumpDiedInfos_.CalculateSize(_repeated_JumpDiedInfos_codec);
		num += JumpRoundHardInfos_.CalculateSize(_repeated_JumpRoundHardInfos_codec);
		num += JumpDiedHardInfos_.CalculateSize(_repeated_JumpDiedHardInfos_codec);
		if (RankRewardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankRewardGroupId);
		}
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		if (BgMaxLevelCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BgMaxLevelCount);
		}
		if (LevelDifficultyDescParam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LevelDifficultyDescParam);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ChallengeDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ChallengeDescStrKey);
		}
		if (LevelDifficultyDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LevelDifficultyDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LimitedCareers_ == CommonFields.DefaultCareerTypes)
		{
			LimitedCareers_ = CommonFields.TempCareerTypes;
			LimitedCareers_.Add(p1.LimitedCareers_);
			if (LimitedCareers_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				LimitedCareers_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			LimitedCareers_.Add(p1.LimitedCareers_);
		}
		if (LimitedSigns_ == CommonFields.DefaultActorSigns)
		{
			LimitedSigns_ = CommonFields.TempActorSigns;
			LimitedSigns_.Add(p1.LimitedSigns_);
			if (LimitedSigns_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				LimitedSigns_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			LimitedSigns_.Add(p1.LimitedSigns_);
		}
		if (p1.GlobalRuleId != 0)
		{
			GlobalRuleId = p1.GlobalRuleId;
		}
		if (p1.NormalGroupId != 0)
		{
			NormalGroupId = p1.NormalGroupId;
		}
		if (p1.InfinityGroupId != 0)
		{
			InfinityGroupId = p1.InfinityGroupId;
		}
		if (p1.BattleSceneGroupId != 0)
		{
			BattleSceneGroupId = p1.BattleSceneGroupId;
		}
		if (p1.AffixGroupId != 0)
		{
			AffixGroupId = p1.AffixGroupId;
		}
		if (JumpRoundInfos_ == CommonFields.DefaultJRProJumpRoundInfos)
		{
			JumpRoundInfos_ = CommonFields.TempJRProJumpRoundInfos;
			JumpRoundInfos_.Add(p1.JumpRoundInfos_);
			if (JumpRoundInfos_.Count != 0)
			{
				CommonFields.TempJRProJumpRoundInfos = new RepeatedField<JRProJumpRoundInfo>();
			}
			else
			{
				JumpRoundInfos_ = CommonFields.DefaultJRProJumpRoundInfos;
			}
		}
		else
		{
			JumpRoundInfos_.Add(p1.JumpRoundInfos_);
		}
		if (JumpDiedInfos_ == CommonFields.DefaultJRProJumpDiedInfos)
		{
			JumpDiedInfos_ = CommonFields.TempJRProJumpDiedInfos;
			JumpDiedInfos_.Add(p1.JumpDiedInfos_);
			if (JumpDiedInfos_.Count != 0)
			{
				CommonFields.TempJRProJumpDiedInfos = new RepeatedField<JRProJumpDiedInfo>();
			}
			else
			{
				JumpDiedInfos_ = CommonFields.DefaultJRProJumpDiedInfos;
			}
		}
		else
		{
			JumpDiedInfos_.Add(p1.JumpDiedInfos_);
		}
		if (JumpRoundHardInfos_ == CommonFields.DefaultJRProJumpRoundInfos)
		{
			JumpRoundHardInfos_ = CommonFields.TempJRProJumpRoundInfos;
			JumpRoundHardInfos_.Add(p1.JumpRoundHardInfos_);
			if (JumpRoundHardInfos_.Count != 0)
			{
				CommonFields.TempJRProJumpRoundInfos = new RepeatedField<JRProJumpRoundInfo>();
			}
			else
			{
				JumpRoundHardInfos_ = CommonFields.DefaultJRProJumpRoundInfos;
			}
		}
		else
		{
			JumpRoundHardInfos_.Add(p1.JumpRoundHardInfos_);
		}
		if (JumpDiedHardInfos_ == CommonFields.DefaultJRProJumpDiedInfos)
		{
			JumpDiedHardInfos_ = CommonFields.TempJRProJumpDiedInfos;
			JumpDiedHardInfos_.Add(p1.JumpDiedHardInfos_);
			if (JumpDiedHardInfos_.Count != 0)
			{
				CommonFields.TempJRProJumpDiedInfos = new RepeatedField<JRProJumpDiedInfo>();
			}
			else
			{
				JumpDiedHardInfos_ = CommonFields.DefaultJRProJumpDiedInfos;
			}
		}
		else
		{
			JumpDiedHardInfos_.Add(p1.JumpDiedHardInfos_);
		}
		if (p1.RankRewardGroupId != 0)
		{
			RankRewardGroupId = p1.RankRewardGroupId;
		}
		if (p1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = p1.ESType;
		}
		if (p1.BgMaxLevelCount != 0)
		{
			BgMaxLevelCount = p1.BgMaxLevelCount;
		}
		if (p1.LevelDifficultyDescParam != 0)
		{
			LevelDifficultyDescParam = p1.LevelDifficultyDescParam;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ChallengeDescStrKey.Length != 0)
		{
			ChallengeDescStrKey = p1.ChallengeDescStrKey;
		}
		if (p1.LevelDifficultyDescStrKey.Length != 0)
		{
			LevelDifficultyDescStrKey = p1.LevelDifficultyDescStrKey;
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
			case 26u:
				if (LimitedCareers_ == CommonFields.DefaultCareerTypes)
				{
					LimitedCareers_ = CommonFields.TempCareerTypes;
					LimitedCareers_.AddEntriesFrom(p1, _repeated_LimitedCareers_codec);
					if (LimitedCareers_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						LimitedCareers_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					LimitedCareers_.AddEntriesFrom(p1, _repeated_LimitedCareers_codec);
				}
				break;
			case 32u:
			case 34u:
				if (LimitedSigns_ == CommonFields.DefaultActorSigns)
				{
					LimitedSigns_ = CommonFields.TempActorSigns;
					LimitedSigns_.AddEntriesFrom(p1, _repeated_LimitedSigns_codec);
					if (LimitedSigns_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						LimitedSigns_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					LimitedSigns_.AddEntriesFrom(p1, _repeated_LimitedSigns_codec);
				}
				break;
			case 40u:
				GlobalRuleId = p1.ReadInt32();
				break;
			case 48u:
				NormalGroupId = p1.ReadInt32();
				break;
			case 56u:
				InfinityGroupId = p1.ReadInt32();
				break;
			case 64u:
				BattleSceneGroupId = p1.ReadInt32();
				break;
			case 72u:
				AffixGroupId = p1.ReadInt32();
				break;
			case 82u:
				if (JumpRoundInfos_ == CommonFields.DefaultJRProJumpRoundInfos)
				{
					JumpRoundInfos_ = CommonFields.TempJRProJumpRoundInfos;
					JumpRoundInfos_.AddEntriesFrom(p1, _repeated_JumpRoundInfos_codec);
					if (JumpRoundInfos_.Count != 0)
					{
						CommonFields.TempJRProJumpRoundInfos = new RepeatedField<JRProJumpRoundInfo>();
					}
					else
					{
						JumpRoundInfos_ = CommonFields.DefaultJRProJumpRoundInfos;
					}
				}
				else
				{
					JumpRoundInfos_.AddEntriesFrom(p1, _repeated_JumpRoundInfos_codec);
				}
				break;
			case 90u:
				if (JumpDiedInfos_ == CommonFields.DefaultJRProJumpDiedInfos)
				{
					JumpDiedInfos_ = CommonFields.TempJRProJumpDiedInfos;
					JumpDiedInfos_.AddEntriesFrom(p1, _repeated_JumpDiedInfos_codec);
					if (JumpDiedInfos_.Count != 0)
					{
						CommonFields.TempJRProJumpDiedInfos = new RepeatedField<JRProJumpDiedInfo>();
					}
					else
					{
						JumpDiedInfos_ = CommonFields.DefaultJRProJumpDiedInfos;
					}
				}
				else
				{
					JumpDiedInfos_.AddEntriesFrom(p1, _repeated_JumpDiedInfos_codec);
				}
				break;
			case 98u:
				if (JumpRoundHardInfos_ == CommonFields.DefaultJRProJumpRoundInfos)
				{
					JumpRoundHardInfos_ = CommonFields.TempJRProJumpRoundInfos;
					JumpRoundHardInfos_.AddEntriesFrom(p1, _repeated_JumpRoundHardInfos_codec);
					if (JumpRoundHardInfos_.Count != 0)
					{
						CommonFields.TempJRProJumpRoundInfos = new RepeatedField<JRProJumpRoundInfo>();
					}
					else
					{
						JumpRoundHardInfos_ = CommonFields.DefaultJRProJumpRoundInfos;
					}
				}
				else
				{
					JumpRoundHardInfos_.AddEntriesFrom(p1, _repeated_JumpRoundHardInfos_codec);
				}
				break;
			case 106u:
				if (JumpDiedHardInfos_ == CommonFields.DefaultJRProJumpDiedInfos)
				{
					JumpDiedHardInfos_ = CommonFields.TempJRProJumpDiedInfos;
					JumpDiedHardInfos_.AddEntriesFrom(p1, _repeated_JumpDiedHardInfos_codec);
					if (JumpDiedHardInfos_.Count != 0)
					{
						CommonFields.TempJRProJumpDiedInfos = new RepeatedField<JRProJumpDiedInfo>();
					}
					else
					{
						JumpDiedHardInfos_ = CommonFields.DefaultJRProJumpDiedInfos;
					}
				}
				else
				{
					JumpDiedHardInfos_.AddEntriesFrom(p1, _repeated_JumpDiedHardInfos_codec);
				}
				break;
			case 112u:
				RankRewardGroupId = p1.ReadInt32();
				break;
			case 120u:
				ESType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 128u:
				BgMaxLevelCount = p1.ReadInt32();
				break;
			case 136u:
				LevelDifficultyDescParam = p1.ReadInt32();
				break;
			case 146u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				ChallengeDescStrKey = string.Intern(p1.ReadString());
				break;
			case 162u:
				LevelDifficultyDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
