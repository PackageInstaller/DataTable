using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHotSpringGameInfo : IMessage<ConfigDataHotSpringGameInfo>, IMessage, IEquatable<ConfigDataHotSpringGameInfo>, IDeepCloneable<ConfigDataHotSpringGameInfo>
{
	private static readonly MessageParser<ConfigDataHotSpringGameInfo> _parser = new MessageParser<ConfigDataHotSpringGameInfo>(() => new ConfigDataHotSpringGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int MaxFeelingFieldNumber = 4;

	private int MaxFeeling_;

	public const int LevelScoreLimitFieldNumber = 5;

	private int LevelScoreLimit_;

	public const int LevelFeelingLimitFieldNumber = 6;

	private int LevelFeelingLimit_;

	public const int ShowLevelIdFieldNumber = 7;

	private int ShowLevelId_;

	public const int ShowMinScoreFieldNumber = 8;

	private int ShowMinScore_;

	public const int ShowMaxScoreFieldNumber = 9;

	private int ShowMaxScore_;

	public const int ComboDurationSecondsFieldNumber = 10;

	private int ComboDurationSeconds_;

	public const int ComboEffectFieldNumber = 11;

	private int ComboEffect_;

	public const int ComboProgressEffectListFieldNumber = 12;

	private static readonly FieldCodec<ComboProgressEffect> _repeated_ComboProgressEffectList_codec = FieldCodec.ForMessage(98u, ComboProgressEffect.Parser);

	private RepeatedField<ComboProgressEffect> ComboProgressEffectList_ = CommonFields.DefaultComboProgressEffects;

	public const int ScoreToStartSpaTimeFieldNumber = 13;

	private int ScoreToStartSpaTime_;

	public const int SpaTimeMillScondsFieldNumber = 14;

	private int SpaTimeMillSconds_;

	public const int SpaTimeHeartSpawnLimitFieldNumber = 15;

	private int SpaTimeHeartSpawnLimit_;

	public const int SpaTimeHeartSpawnTotalLimitFieldNumber = 16;

	private int SpaTimeHeartSpawnTotalLimit_;

	public const int SpaTimeHeartSpwenWeightFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_SpaTimeHeartSpwenWeight_codec = FieldCodec.ForInt32(138u);

	private RepeatedField<int> SpaTimeHeartSpwenWeight_ = CommonFields.DefaultInts;

	public const int SpaTimeSmallHeartLikabilityFieldNumber = 18;

	private int SpaTimeSmallHeartLikability_;

	public const int SpaTimeBigHeartLikabilityFieldNumber = 19;

	private int SpaTimeBigHeartLikability_;

	public const int SpaTimeSmallHeartScoreFieldNumber = 20;

	private int SpaTimeSmallHeartScore_;

	public const int SpaTimeBigHeartScoreFieldNumber = 21;

	private int SpaTimeBigHeartScore_;

	public const int TeaInfusionMillSecondsFieldNumber = 22;

	private int TeaInfusionMillSeconds_;

	public const int TotalRoleListFieldNumber = 23;

	private static readonly FieldCodec<int> _repeated_TotalRoleList_codec = FieldCodec.ForInt32(186u);

	private RepeatedField<int> TotalRoleList_ = CommonFields.DefaultInts;

	public const int LikeBubbleSpawnCirclePosDeltaFieldNumber = 24;

	private int LikeBubbleSpawnCirclePosDelta_;

	public const int LikeBubbleSpawnRadiusFieldNumber = 25;

	private int LikeBubbleSpawnRadius_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHotSpringGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHotSpringGameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public int MaxFeeling
	{
		get
		{
			return MaxFeeling_;
		}
		set
		{
			MaxFeeling_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelScoreLimit
	{
		get
		{
			return LevelScoreLimit_;
		}
		set
		{
			LevelScoreLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelFeelingLimit
	{
		get
		{
			return LevelFeelingLimit_;
		}
		set
		{
			LevelFeelingLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowLevelId
	{
		get
		{
			return ShowLevelId_;
		}
		set
		{
			ShowLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowMinScore
	{
		get
		{
			return ShowMinScore_;
		}
		set
		{
			ShowMinScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowMaxScore
	{
		get
		{
			return ShowMaxScore_;
		}
		set
		{
			ShowMaxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ComboDurationSeconds
	{
		get
		{
			return ComboDurationSeconds_;
		}
		set
		{
			ComboDurationSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ComboEffect
	{
		get
		{
			return ComboEffect_;
		}
		set
		{
			ComboEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ComboProgressEffect> ComboProgressEffectList => ComboProgressEffectList_;

	[DebuggerNonUserCode]
	public int ScoreToStartSpaTime
	{
		get
		{
			return ScoreToStartSpaTime_;
		}
		set
		{
			ScoreToStartSpaTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpaTimeMillSconds
	{
		get
		{
			return SpaTimeMillSconds_;
		}
		set
		{
			SpaTimeMillSconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpaTimeHeartSpawnLimit
	{
		get
		{
			return SpaTimeHeartSpawnLimit_;
		}
		set
		{
			SpaTimeHeartSpawnLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpaTimeHeartSpawnTotalLimit
	{
		get
		{
			return SpaTimeHeartSpawnTotalLimit_;
		}
		set
		{
			SpaTimeHeartSpawnTotalLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SpaTimeHeartSpwenWeight => SpaTimeHeartSpwenWeight_;

	[DebuggerNonUserCode]
	public int SpaTimeSmallHeartLikability
	{
		get
		{
			return SpaTimeSmallHeartLikability_;
		}
		set
		{
			SpaTimeSmallHeartLikability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpaTimeBigHeartLikability
	{
		get
		{
			return SpaTimeBigHeartLikability_;
		}
		set
		{
			SpaTimeBigHeartLikability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpaTimeSmallHeartScore
	{
		get
		{
			return SpaTimeSmallHeartScore_;
		}
		set
		{
			SpaTimeSmallHeartScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpaTimeBigHeartScore
	{
		get
		{
			return SpaTimeBigHeartScore_;
		}
		set
		{
			SpaTimeBigHeartScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeaInfusionMillSeconds
	{
		get
		{
			return TeaInfusionMillSeconds_;
		}
		set
		{
			TeaInfusionMillSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TotalRoleList => TotalRoleList_;

	[DebuggerNonUserCode]
	public int LikeBubbleSpawnCirclePosDelta
	{
		get
		{
			return LikeBubbleSpawnCirclePosDelta_;
		}
		set
		{
			LikeBubbleSpawnCirclePosDelta_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikeBubbleSpawnRadius
	{
		get
		{
			return LikeBubbleSpawnRadius_;
		}
		set
		{
			LikeBubbleSpawnRadius_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringGameInfo(ConfigDataHotSpringGameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelList_ = p1.LevelList_.Clone();
		MaxFeeling_ = p1.MaxFeeling_;
		LevelScoreLimit_ = p1.LevelScoreLimit_;
		LevelFeelingLimit_ = p1.LevelFeelingLimit_;
		ShowLevelId_ = p1.ShowLevelId_;
		ShowMinScore_ = p1.ShowMinScore_;
		ShowMaxScore_ = p1.ShowMaxScore_;
		ComboDurationSeconds_ = p1.ComboDurationSeconds_;
		ComboEffect_ = p1.ComboEffect_;
		ComboProgressEffectList_ = p1.ComboProgressEffectList_.Clone();
		ScoreToStartSpaTime_ = p1.ScoreToStartSpaTime_;
		SpaTimeMillSconds_ = p1.SpaTimeMillSconds_;
		SpaTimeHeartSpawnLimit_ = p1.SpaTimeHeartSpawnLimit_;
		SpaTimeHeartSpawnTotalLimit_ = p1.SpaTimeHeartSpawnTotalLimit_;
		SpaTimeHeartSpwenWeight_ = p1.SpaTimeHeartSpwenWeight_.Clone();
		SpaTimeSmallHeartLikability_ = p1.SpaTimeSmallHeartLikability_;
		SpaTimeBigHeartLikability_ = p1.SpaTimeBigHeartLikability_;
		SpaTimeSmallHeartScore_ = p1.SpaTimeSmallHeartScore_;
		SpaTimeBigHeartScore_ = p1.SpaTimeBigHeartScore_;
		TeaInfusionMillSeconds_ = p1.TeaInfusionMillSeconds_;
		TotalRoleList_ = p1.TotalRoleList_.Clone();
		LikeBubbleSpawnCirclePosDelta_ = p1.LikeBubbleSpawnCirclePosDelta_;
		LikeBubbleSpawnRadius_ = p1.LikeBubbleSpawnRadius_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringGameInfo Clone()
	{
		return new ConfigDataHotSpringGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHotSpringGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringGameInfo p1)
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
		if (!LevelList_.Equals(p1.LevelList_))
		{
			return false;
		}
		if (MaxFeeling != p1.MaxFeeling)
		{
			return false;
		}
		if (LevelScoreLimit != p1.LevelScoreLimit)
		{
			return false;
		}
		if (LevelFeelingLimit != p1.LevelFeelingLimit)
		{
			return false;
		}
		if (ShowLevelId != p1.ShowLevelId)
		{
			return false;
		}
		if (ShowMinScore != p1.ShowMinScore)
		{
			return false;
		}
		if (ShowMaxScore != p1.ShowMaxScore)
		{
			return false;
		}
		if (ComboDurationSeconds != p1.ComboDurationSeconds)
		{
			return false;
		}
		if (ComboEffect != p1.ComboEffect)
		{
			return false;
		}
		if (!ComboProgressEffectList_.Equals(p1.ComboProgressEffectList_))
		{
			return false;
		}
		if (ScoreToStartSpaTime != p1.ScoreToStartSpaTime)
		{
			return false;
		}
		if (SpaTimeMillSconds != p1.SpaTimeMillSconds)
		{
			return false;
		}
		if (SpaTimeHeartSpawnLimit != p1.SpaTimeHeartSpawnLimit)
		{
			return false;
		}
		if (SpaTimeHeartSpawnTotalLimit != p1.SpaTimeHeartSpawnTotalLimit)
		{
			return false;
		}
		if (!SpaTimeHeartSpwenWeight_.Equals(p1.SpaTimeHeartSpwenWeight_))
		{
			return false;
		}
		if (SpaTimeSmallHeartLikability != p1.SpaTimeSmallHeartLikability)
		{
			return false;
		}
		if (SpaTimeBigHeartLikability != p1.SpaTimeBigHeartLikability)
		{
			return false;
		}
		if (SpaTimeSmallHeartScore != p1.SpaTimeSmallHeartScore)
		{
			return false;
		}
		if (SpaTimeBigHeartScore != p1.SpaTimeBigHeartScore)
		{
			return false;
		}
		if (TeaInfusionMillSeconds != p1.TeaInfusionMillSeconds)
		{
			return false;
		}
		if (!TotalRoleList_.Equals(p1.TotalRoleList_))
		{
			return false;
		}
		if (LikeBubbleSpawnCirclePosDelta != p1.LikeBubbleSpawnCirclePosDelta)
		{
			return false;
		}
		if (LikeBubbleSpawnRadius != p1.LikeBubbleSpawnRadius)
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
		num ^= LevelList_.GetHashCode();
		if (MaxFeeling != 0)
		{
			num ^= MaxFeeling.GetHashCode();
		}
		if (LevelScoreLimit != 0)
		{
			num ^= LevelScoreLimit.GetHashCode();
		}
		if (LevelFeelingLimit != 0)
		{
			num ^= LevelFeelingLimit.GetHashCode();
		}
		if (ShowLevelId != 0)
		{
			num ^= ShowLevelId.GetHashCode();
		}
		if (ShowMinScore != 0)
		{
			num ^= ShowMinScore.GetHashCode();
		}
		if (ShowMaxScore != 0)
		{
			num ^= ShowMaxScore.GetHashCode();
		}
		if (ComboDurationSeconds != 0)
		{
			num ^= ComboDurationSeconds.GetHashCode();
		}
		if (ComboEffect != 0)
		{
			num ^= ComboEffect.GetHashCode();
		}
		num ^= ComboProgressEffectList_.GetHashCode();
		if (ScoreToStartSpaTime != 0)
		{
			num ^= ScoreToStartSpaTime.GetHashCode();
		}
		if (SpaTimeMillSconds != 0)
		{
			num ^= SpaTimeMillSconds.GetHashCode();
		}
		if (SpaTimeHeartSpawnLimit != 0)
		{
			num ^= SpaTimeHeartSpawnLimit.GetHashCode();
		}
		if (SpaTimeHeartSpawnTotalLimit != 0)
		{
			num ^= SpaTimeHeartSpawnTotalLimit.GetHashCode();
		}
		num ^= SpaTimeHeartSpwenWeight_.GetHashCode();
		if (SpaTimeSmallHeartLikability != 0)
		{
			num ^= SpaTimeSmallHeartLikability.GetHashCode();
		}
		if (SpaTimeBigHeartLikability != 0)
		{
			num ^= SpaTimeBigHeartLikability.GetHashCode();
		}
		if (SpaTimeSmallHeartScore != 0)
		{
			num ^= SpaTimeSmallHeartScore.GetHashCode();
		}
		if (SpaTimeBigHeartScore != 0)
		{
			num ^= SpaTimeBigHeartScore.GetHashCode();
		}
		if (TeaInfusionMillSeconds != 0)
		{
			num ^= TeaInfusionMillSeconds.GetHashCode();
		}
		num ^= TotalRoleList_.GetHashCode();
		if (LikeBubbleSpawnCirclePosDelta != 0)
		{
			num ^= LikeBubbleSpawnCirclePosDelta.GetHashCode();
		}
		if (LikeBubbleSpawnRadius != 0)
		{
			num ^= LikeBubbleSpawnRadius.GetHashCode();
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
		LevelList_.WriteTo(p1, _repeated_LevelList_codec);
		if (MaxFeeling != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxFeeling);
		}
		if (LevelScoreLimit != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LevelScoreLimit);
		}
		if (LevelFeelingLimit != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LevelFeelingLimit);
		}
		if (ShowLevelId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ShowLevelId);
		}
		if (ShowMinScore != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ShowMinScore);
		}
		if (ShowMaxScore != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ShowMaxScore);
		}
		if (ComboDurationSeconds != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ComboDurationSeconds);
		}
		if (ComboEffect != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ComboEffect);
		}
		ComboProgressEffectList_.WriteTo(p1, _repeated_ComboProgressEffectList_codec);
		if (ScoreToStartSpaTime != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(ScoreToStartSpaTime);
		}
		if (SpaTimeMillSconds != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(SpaTimeMillSconds);
		}
		if (SpaTimeHeartSpawnLimit != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SpaTimeHeartSpawnLimit);
		}
		if (SpaTimeHeartSpawnTotalLimit != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(SpaTimeHeartSpawnTotalLimit);
		}
		SpaTimeHeartSpwenWeight_.WriteTo(p1, _repeated_SpaTimeHeartSpwenWeight_codec);
		if (SpaTimeSmallHeartLikability != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(SpaTimeSmallHeartLikability);
		}
		if (SpaTimeBigHeartLikability != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(SpaTimeBigHeartLikability);
		}
		if (SpaTimeSmallHeartScore != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(SpaTimeSmallHeartScore);
		}
		if (SpaTimeBigHeartScore != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(SpaTimeBigHeartScore);
		}
		if (TeaInfusionMillSeconds != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(TeaInfusionMillSeconds);
		}
		TotalRoleList_.WriteTo(p1, _repeated_TotalRoleList_codec);
		if (LikeBubbleSpawnCirclePosDelta != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(LikeBubbleSpawnCirclePosDelta);
		}
		if (LikeBubbleSpawnRadius != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(LikeBubbleSpawnRadius);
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
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		if (MaxFeeling != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFeeling);
		}
		if (LevelScoreLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelScoreLimit);
		}
		if (LevelFeelingLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelFeelingLimit);
		}
		if (ShowLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowLevelId);
		}
		if (ShowMinScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowMinScore);
		}
		if (ShowMaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowMaxScore);
		}
		if (ComboDurationSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComboDurationSeconds);
		}
		if (ComboEffect != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComboEffect);
		}
		num += ComboProgressEffectList_.CalculateSize(_repeated_ComboProgressEffectList_codec);
		if (ScoreToStartSpaTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreToStartSpaTime);
		}
		if (SpaTimeMillSconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpaTimeMillSconds);
		}
		if (SpaTimeHeartSpawnLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpaTimeHeartSpawnLimit);
		}
		if (SpaTimeHeartSpawnTotalLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpaTimeHeartSpawnTotalLimit);
		}
		num += SpaTimeHeartSpwenWeight_.CalculateSize(_repeated_SpaTimeHeartSpwenWeight_codec);
		if (SpaTimeSmallHeartLikability != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpaTimeSmallHeartLikability);
		}
		if (SpaTimeBigHeartLikability != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpaTimeBigHeartLikability);
		}
		if (SpaTimeSmallHeartScore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpaTimeSmallHeartScore);
		}
		if (SpaTimeBigHeartScore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpaTimeBigHeartScore);
		}
		if (TeaInfusionMillSeconds != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeaInfusionMillSeconds);
		}
		num += TotalRoleList_.CalculateSize(_repeated_TotalRoleList_codec);
		if (LikeBubbleSpawnCirclePosDelta != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LikeBubbleSpawnCirclePosDelta);
		}
		if (LikeBubbleSpawnRadius != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LikeBubbleSpawnRadius);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHotSpringGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(p1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(p1.LevelList_);
		}
		if (p1.MaxFeeling != 0)
		{
			MaxFeeling = p1.MaxFeeling;
		}
		if (p1.LevelScoreLimit != 0)
		{
			LevelScoreLimit = p1.LevelScoreLimit;
		}
		if (p1.LevelFeelingLimit != 0)
		{
			LevelFeelingLimit = p1.LevelFeelingLimit;
		}
		if (p1.ShowLevelId != 0)
		{
			ShowLevelId = p1.ShowLevelId;
		}
		if (p1.ShowMinScore != 0)
		{
			ShowMinScore = p1.ShowMinScore;
		}
		if (p1.ShowMaxScore != 0)
		{
			ShowMaxScore = p1.ShowMaxScore;
		}
		if (p1.ComboDurationSeconds != 0)
		{
			ComboDurationSeconds = p1.ComboDurationSeconds;
		}
		if (p1.ComboEffect != 0)
		{
			ComboEffect = p1.ComboEffect;
		}
		if (ComboProgressEffectList_ == CommonFields.DefaultComboProgressEffects)
		{
			ComboProgressEffectList_ = CommonFields.TempComboProgressEffects;
			ComboProgressEffectList_.Add(p1.ComboProgressEffectList_);
			if (ComboProgressEffectList_.Count != 0)
			{
				CommonFields.TempComboProgressEffects = new RepeatedField<ComboProgressEffect>();
			}
			else
			{
				ComboProgressEffectList_ = CommonFields.DefaultComboProgressEffects;
			}
		}
		else
		{
			ComboProgressEffectList_.Add(p1.ComboProgressEffectList_);
		}
		if (p1.ScoreToStartSpaTime != 0)
		{
			ScoreToStartSpaTime = p1.ScoreToStartSpaTime;
		}
		if (p1.SpaTimeMillSconds != 0)
		{
			SpaTimeMillSconds = p1.SpaTimeMillSconds;
		}
		if (p1.SpaTimeHeartSpawnLimit != 0)
		{
			SpaTimeHeartSpawnLimit = p1.SpaTimeHeartSpawnLimit;
		}
		if (p1.SpaTimeHeartSpawnTotalLimit != 0)
		{
			SpaTimeHeartSpawnTotalLimit = p1.SpaTimeHeartSpawnTotalLimit;
		}
		if (SpaTimeHeartSpwenWeight_ == CommonFields.DefaultInts)
		{
			SpaTimeHeartSpwenWeight_ = CommonFields.TempInts;
			SpaTimeHeartSpwenWeight_.Add(p1.SpaTimeHeartSpwenWeight_);
			if (SpaTimeHeartSpwenWeight_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SpaTimeHeartSpwenWeight_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SpaTimeHeartSpwenWeight_.Add(p1.SpaTimeHeartSpwenWeight_);
		}
		if (p1.SpaTimeSmallHeartLikability != 0)
		{
			SpaTimeSmallHeartLikability = p1.SpaTimeSmallHeartLikability;
		}
		if (p1.SpaTimeBigHeartLikability != 0)
		{
			SpaTimeBigHeartLikability = p1.SpaTimeBigHeartLikability;
		}
		if (p1.SpaTimeSmallHeartScore != 0)
		{
			SpaTimeSmallHeartScore = p1.SpaTimeSmallHeartScore;
		}
		if (p1.SpaTimeBigHeartScore != 0)
		{
			SpaTimeBigHeartScore = p1.SpaTimeBigHeartScore;
		}
		if (p1.TeaInfusionMillSeconds != 0)
		{
			TeaInfusionMillSeconds = p1.TeaInfusionMillSeconds;
		}
		if (TotalRoleList_ == CommonFields.DefaultInts)
		{
			TotalRoleList_ = CommonFields.TempInts;
			TotalRoleList_.Add(p1.TotalRoleList_);
			if (TotalRoleList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TotalRoleList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TotalRoleList_.Add(p1.TotalRoleList_);
		}
		if (p1.LikeBubbleSpawnCirclePosDelta != 0)
		{
			LikeBubbleSpawnCirclePosDelta = p1.LikeBubbleSpawnCirclePosDelta;
		}
		if (p1.LikeBubbleSpawnRadius != 0)
		{
			LikeBubbleSpawnRadius = p1.LikeBubbleSpawnRadius;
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
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
				}
				break;
			case 32u:
				MaxFeeling = p1.ReadInt32();
				break;
			case 40u:
				LevelScoreLimit = p1.ReadInt32();
				break;
			case 48u:
				LevelFeelingLimit = p1.ReadInt32();
				break;
			case 56u:
				ShowLevelId = p1.ReadInt32();
				break;
			case 64u:
				ShowMinScore = p1.ReadInt32();
				break;
			case 72u:
				ShowMaxScore = p1.ReadInt32();
				break;
			case 80u:
				ComboDurationSeconds = p1.ReadInt32();
				break;
			case 88u:
				ComboEffect = p1.ReadInt32();
				break;
			case 98u:
				if (ComboProgressEffectList_ == CommonFields.DefaultComboProgressEffects)
				{
					ComboProgressEffectList_ = CommonFields.TempComboProgressEffects;
					ComboProgressEffectList_.AddEntriesFrom(p1, _repeated_ComboProgressEffectList_codec);
					if (ComboProgressEffectList_.Count != 0)
					{
						CommonFields.TempComboProgressEffects = new RepeatedField<ComboProgressEffect>();
					}
					else
					{
						ComboProgressEffectList_ = CommonFields.DefaultComboProgressEffects;
					}
				}
				else
				{
					ComboProgressEffectList_.AddEntriesFrom(p1, _repeated_ComboProgressEffectList_codec);
				}
				break;
			case 104u:
				ScoreToStartSpaTime = p1.ReadInt32();
				break;
			case 112u:
				SpaTimeMillSconds = p1.ReadInt32();
				break;
			case 120u:
				SpaTimeHeartSpawnLimit = p1.ReadInt32();
				break;
			case 128u:
				SpaTimeHeartSpawnTotalLimit = p1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (SpaTimeHeartSpwenWeight_ == CommonFields.DefaultInts)
				{
					SpaTimeHeartSpwenWeight_ = CommonFields.TempInts;
					SpaTimeHeartSpwenWeight_.AddEntriesFrom(p1, _repeated_SpaTimeHeartSpwenWeight_codec);
					if (SpaTimeHeartSpwenWeight_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SpaTimeHeartSpwenWeight_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SpaTimeHeartSpwenWeight_.AddEntriesFrom(p1, _repeated_SpaTimeHeartSpwenWeight_codec);
				}
				break;
			case 144u:
				SpaTimeSmallHeartLikability = p1.ReadInt32();
				break;
			case 152u:
				SpaTimeBigHeartLikability = p1.ReadInt32();
				break;
			case 160u:
				SpaTimeSmallHeartScore = p1.ReadInt32();
				break;
			case 168u:
				SpaTimeBigHeartScore = p1.ReadInt32();
				break;
			case 176u:
				TeaInfusionMillSeconds = p1.ReadInt32();
				break;
			case 184u:
			case 186u:
				if (TotalRoleList_ == CommonFields.DefaultInts)
				{
					TotalRoleList_ = CommonFields.TempInts;
					TotalRoleList_.AddEntriesFrom(p1, _repeated_TotalRoleList_codec);
					if (TotalRoleList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TotalRoleList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TotalRoleList_.AddEntriesFrom(p1, _repeated_TotalRoleList_codec);
				}
				break;
			case 192u:
				LikeBubbleSpawnCirclePosDelta = p1.ReadInt32();
				break;
			case 200u:
				LikeBubbleSpawnRadius = p1.ReadInt32();
				break;
			}
		}
	}
}
