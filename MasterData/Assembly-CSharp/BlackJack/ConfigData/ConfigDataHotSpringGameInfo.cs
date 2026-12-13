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
	public ConfigDataHotSpringGameInfo(ConfigDataHotSpringGameInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelList_ = _1.LevelList_.Clone();
		MaxFeeling_ = _1.MaxFeeling_;
		LevelScoreLimit_ = _1.LevelScoreLimit_;
		LevelFeelingLimit_ = _1.LevelFeelingLimit_;
		ShowLevelId_ = _1.ShowLevelId_;
		ShowMinScore_ = _1.ShowMinScore_;
		ShowMaxScore_ = _1.ShowMaxScore_;
		ComboDurationSeconds_ = _1.ComboDurationSeconds_;
		ComboEffect_ = _1.ComboEffect_;
		ComboProgressEffectList_ = _1.ComboProgressEffectList_.Clone();
		ScoreToStartSpaTime_ = _1.ScoreToStartSpaTime_;
		SpaTimeMillSconds_ = _1.SpaTimeMillSconds_;
		SpaTimeHeartSpawnLimit_ = _1.SpaTimeHeartSpawnLimit_;
		SpaTimeHeartSpawnTotalLimit_ = _1.SpaTimeHeartSpawnTotalLimit_;
		SpaTimeHeartSpwenWeight_ = _1.SpaTimeHeartSpwenWeight_.Clone();
		SpaTimeSmallHeartLikability_ = _1.SpaTimeSmallHeartLikability_;
		SpaTimeBigHeartLikability_ = _1.SpaTimeBigHeartLikability_;
		SpaTimeSmallHeartScore_ = _1.SpaTimeSmallHeartScore_;
		SpaTimeBigHeartScore_ = _1.SpaTimeBigHeartScore_;
		TeaInfusionMillSeconds_ = _1.TeaInfusionMillSeconds_;
		TotalRoleList_ = _1.TotalRoleList_.Clone();
		LikeBubbleSpawnCirclePosDelta_ = _1.LikeBubbleSpawnCirclePosDelta_;
		LikeBubbleSpawnRadius_ = _1.LikeBubbleSpawnRadius_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringGameInfo Clone()
	{
		return new ConfigDataHotSpringGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHotSpringGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringGameInfo _1)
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
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (MaxFeeling != _1.MaxFeeling)
		{
			return false;
		}
		if (LevelScoreLimit != _1.LevelScoreLimit)
		{
			return false;
		}
		if (LevelFeelingLimit != _1.LevelFeelingLimit)
		{
			return false;
		}
		if (ShowLevelId != _1.ShowLevelId)
		{
			return false;
		}
		if (ShowMinScore != _1.ShowMinScore)
		{
			return false;
		}
		if (ShowMaxScore != _1.ShowMaxScore)
		{
			return false;
		}
		if (ComboDurationSeconds != _1.ComboDurationSeconds)
		{
			return false;
		}
		if (ComboEffect != _1.ComboEffect)
		{
			return false;
		}
		if (!ComboProgressEffectList_.Equals(_1.ComboProgressEffectList_))
		{
			return false;
		}
		if (ScoreToStartSpaTime != _1.ScoreToStartSpaTime)
		{
			return false;
		}
		if (SpaTimeMillSconds != _1.SpaTimeMillSconds)
		{
			return false;
		}
		if (SpaTimeHeartSpawnLimit != _1.SpaTimeHeartSpawnLimit)
		{
			return false;
		}
		if (SpaTimeHeartSpawnTotalLimit != _1.SpaTimeHeartSpawnTotalLimit)
		{
			return false;
		}
		if (!SpaTimeHeartSpwenWeight_.Equals(_1.SpaTimeHeartSpwenWeight_))
		{
			return false;
		}
		if (SpaTimeSmallHeartLikability != _1.SpaTimeSmallHeartLikability)
		{
			return false;
		}
		if (SpaTimeBigHeartLikability != _1.SpaTimeBigHeartLikability)
		{
			return false;
		}
		if (SpaTimeSmallHeartScore != _1.SpaTimeSmallHeartScore)
		{
			return false;
		}
		if (SpaTimeBigHeartScore != _1.SpaTimeBigHeartScore)
		{
			return false;
		}
		if (TeaInfusionMillSeconds != _1.TeaInfusionMillSeconds)
		{
			return false;
		}
		if (!TotalRoleList_.Equals(_1.TotalRoleList_))
		{
			return false;
		}
		if (LikeBubbleSpawnCirclePosDelta != _1.LikeBubbleSpawnCirclePosDelta)
		{
			return false;
		}
		if (LikeBubbleSpawnRadius != _1.LikeBubbleSpawnRadius)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		if (MaxFeeling != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxFeeling);
		}
		if (LevelScoreLimit != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LevelScoreLimit);
		}
		if (LevelFeelingLimit != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LevelFeelingLimit);
		}
		if (ShowLevelId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ShowLevelId);
		}
		if (ShowMinScore != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ShowMinScore);
		}
		if (ShowMaxScore != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ShowMaxScore);
		}
		if (ComboDurationSeconds != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ComboDurationSeconds);
		}
		if (ComboEffect != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ComboEffect);
		}
		ComboProgressEffectList_.WriteTo(_1, _repeated_ComboProgressEffectList_codec);
		if (ScoreToStartSpaTime != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ScoreToStartSpaTime);
		}
		if (SpaTimeMillSconds != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(SpaTimeMillSconds);
		}
		if (SpaTimeHeartSpawnLimit != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(SpaTimeHeartSpawnLimit);
		}
		if (SpaTimeHeartSpawnTotalLimit != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(SpaTimeHeartSpawnTotalLimit);
		}
		SpaTimeHeartSpwenWeight_.WriteTo(_1, _repeated_SpaTimeHeartSpwenWeight_codec);
		if (SpaTimeSmallHeartLikability != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(SpaTimeSmallHeartLikability);
		}
		if (SpaTimeBigHeartLikability != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(SpaTimeBigHeartLikability);
		}
		if (SpaTimeSmallHeartScore != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(SpaTimeSmallHeartScore);
		}
		if (SpaTimeBigHeartScore != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(SpaTimeBigHeartScore);
		}
		if (TeaInfusionMillSeconds != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(TeaInfusionMillSeconds);
		}
		TotalRoleList_.WriteTo(_1, _repeated_TotalRoleList_codec);
		if (LikeBubbleSpawnCirclePosDelta != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(LikeBubbleSpawnCirclePosDelta);
		}
		if (LikeBubbleSpawnRadius != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(LikeBubbleSpawnRadius);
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
	public void MergeFrom(ConfigDataHotSpringGameInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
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
			LevelList_.Add(_1.LevelList_);
		}
		if (_1.MaxFeeling != 0)
		{
			MaxFeeling = _1.MaxFeeling;
		}
		if (_1.LevelScoreLimit != 0)
		{
			LevelScoreLimit = _1.LevelScoreLimit;
		}
		if (_1.LevelFeelingLimit != 0)
		{
			LevelFeelingLimit = _1.LevelFeelingLimit;
		}
		if (_1.ShowLevelId != 0)
		{
			ShowLevelId = _1.ShowLevelId;
		}
		if (_1.ShowMinScore != 0)
		{
			ShowMinScore = _1.ShowMinScore;
		}
		if (_1.ShowMaxScore != 0)
		{
			ShowMaxScore = _1.ShowMaxScore;
		}
		if (_1.ComboDurationSeconds != 0)
		{
			ComboDurationSeconds = _1.ComboDurationSeconds;
		}
		if (_1.ComboEffect != 0)
		{
			ComboEffect = _1.ComboEffect;
		}
		if (ComboProgressEffectList_ == CommonFields.DefaultComboProgressEffects)
		{
			ComboProgressEffectList_ = CommonFields.TempComboProgressEffects;
			ComboProgressEffectList_.Add(_1.ComboProgressEffectList_);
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
			ComboProgressEffectList_.Add(_1.ComboProgressEffectList_);
		}
		if (_1.ScoreToStartSpaTime != 0)
		{
			ScoreToStartSpaTime = _1.ScoreToStartSpaTime;
		}
		if (_1.SpaTimeMillSconds != 0)
		{
			SpaTimeMillSconds = _1.SpaTimeMillSconds;
		}
		if (_1.SpaTimeHeartSpawnLimit != 0)
		{
			SpaTimeHeartSpawnLimit = _1.SpaTimeHeartSpawnLimit;
		}
		if (_1.SpaTimeHeartSpawnTotalLimit != 0)
		{
			SpaTimeHeartSpawnTotalLimit = _1.SpaTimeHeartSpawnTotalLimit;
		}
		if (SpaTimeHeartSpwenWeight_ == CommonFields.DefaultInts)
		{
			SpaTimeHeartSpwenWeight_ = CommonFields.TempInts;
			SpaTimeHeartSpwenWeight_.Add(_1.SpaTimeHeartSpwenWeight_);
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
			SpaTimeHeartSpwenWeight_.Add(_1.SpaTimeHeartSpwenWeight_);
		}
		if (_1.SpaTimeSmallHeartLikability != 0)
		{
			SpaTimeSmallHeartLikability = _1.SpaTimeSmallHeartLikability;
		}
		if (_1.SpaTimeBigHeartLikability != 0)
		{
			SpaTimeBigHeartLikability = _1.SpaTimeBigHeartLikability;
		}
		if (_1.SpaTimeSmallHeartScore != 0)
		{
			SpaTimeSmallHeartScore = _1.SpaTimeSmallHeartScore;
		}
		if (_1.SpaTimeBigHeartScore != 0)
		{
			SpaTimeBigHeartScore = _1.SpaTimeBigHeartScore;
		}
		if (_1.TeaInfusionMillSeconds != 0)
		{
			TeaInfusionMillSeconds = _1.TeaInfusionMillSeconds;
		}
		if (TotalRoleList_ == CommonFields.DefaultInts)
		{
			TotalRoleList_ = CommonFields.TempInts;
			TotalRoleList_.Add(_1.TotalRoleList_);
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
			TotalRoleList_.Add(_1.TotalRoleList_);
		}
		if (_1.LikeBubbleSpawnCirclePosDelta != 0)
		{
			LikeBubbleSpawnCirclePosDelta = _1.LikeBubbleSpawnCirclePosDelta;
		}
		if (_1.LikeBubbleSpawnRadius != 0)
		{
			LikeBubbleSpawnRadius = _1.LikeBubbleSpawnRadius;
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
			case 26u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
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
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 32u:
				MaxFeeling = _1.ReadInt32();
				break;
			case 40u:
				LevelScoreLimit = _1.ReadInt32();
				break;
			case 48u:
				LevelFeelingLimit = _1.ReadInt32();
				break;
			case 56u:
				ShowLevelId = _1.ReadInt32();
				break;
			case 64u:
				ShowMinScore = _1.ReadInt32();
				break;
			case 72u:
				ShowMaxScore = _1.ReadInt32();
				break;
			case 80u:
				ComboDurationSeconds = _1.ReadInt32();
				break;
			case 88u:
				ComboEffect = _1.ReadInt32();
				break;
			case 98u:
				if (ComboProgressEffectList_ == CommonFields.DefaultComboProgressEffects)
				{
					ComboProgressEffectList_ = CommonFields.TempComboProgressEffects;
					ComboProgressEffectList_.AddEntriesFrom(_1, _repeated_ComboProgressEffectList_codec);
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
					ComboProgressEffectList_.AddEntriesFrom(_1, _repeated_ComboProgressEffectList_codec);
				}
				break;
			case 104u:
				ScoreToStartSpaTime = _1.ReadInt32();
				break;
			case 112u:
				SpaTimeMillSconds = _1.ReadInt32();
				break;
			case 120u:
				SpaTimeHeartSpawnLimit = _1.ReadInt32();
				break;
			case 128u:
				SpaTimeHeartSpawnTotalLimit = _1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (SpaTimeHeartSpwenWeight_ == CommonFields.DefaultInts)
				{
					SpaTimeHeartSpwenWeight_ = CommonFields.TempInts;
					SpaTimeHeartSpwenWeight_.AddEntriesFrom(_1, _repeated_SpaTimeHeartSpwenWeight_codec);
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
					SpaTimeHeartSpwenWeight_.AddEntriesFrom(_1, _repeated_SpaTimeHeartSpwenWeight_codec);
				}
				break;
			case 144u:
				SpaTimeSmallHeartLikability = _1.ReadInt32();
				break;
			case 152u:
				SpaTimeBigHeartLikability = _1.ReadInt32();
				break;
			case 160u:
				SpaTimeSmallHeartScore = _1.ReadInt32();
				break;
			case 168u:
				SpaTimeBigHeartScore = _1.ReadInt32();
				break;
			case 176u:
				TeaInfusionMillSeconds = _1.ReadInt32();
				break;
			case 184u:
			case 186u:
				if (TotalRoleList_ == CommonFields.DefaultInts)
				{
					TotalRoleList_ = CommonFields.TempInts;
					TotalRoleList_.AddEntriesFrom(_1, _repeated_TotalRoleList_codec);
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
					TotalRoleList_.AddEntriesFrom(_1, _repeated_TotalRoleList_codec);
				}
				break;
			case 192u:
				LikeBubbleSpawnCirclePosDelta = _1.ReadInt32();
				break;
			case 200u:
				LikeBubbleSpawnRadius = _1.ReadInt32();
				break;
			}
		}
	}
}
