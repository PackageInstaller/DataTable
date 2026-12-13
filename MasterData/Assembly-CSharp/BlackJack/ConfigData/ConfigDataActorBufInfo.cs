using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Newtonsoft.Json;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorBufInfo : IMessage<ConfigDataActorBufInfo>, IMessage, IEquatable<ConfigDataActorBufInfo>, IDeepCloneable<ConfigDataActorBufInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public BitArray FightLogicFlags;

	public BitArray PropIdFlags;

	public bool CanChangeMovePointMax;

	public bool CanChangeFogVisualField;

	public int ParentBufId = -1;

	private static readonly MessageParser<ConfigDataActorBufInfo> _parser = new MessageParser<ConfigDataActorBufInfo>(() => new ConfigDataActorBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsChildBufFieldNumber = 3;

	private bool IsChildBuf_;

	public const int LifeTimeFieldNumber = 4;

	private int LifeTime_;

	public const int FuncTypeFieldNumber = 5;

	private BufFuncType FuncType_;

	public const int FuncParamsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_FuncParams_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> FuncParams_ = CommonFields.DefaultInts;

	public const int ActiveBattleStageTypeFieldNumber = 7;

	private BattleStageType ActiveBattleStageType_;

	public const int ActiveCondIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ActiveCondIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> ActiveCondIds_ = CommonFields.DefaultInts;

	public const int PropertiesListFieldNumber = 9;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(74u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int _FightLogicFlagsFieldNumber = 10;

	private static readonly FieldCodec<FightLogicFlag> _repeated__FightLogicFlags_codec = FieldCodec.ForEnum(82u, (FightLogicFlag result) => (int)result, (int result) => (FightLogicFlag)result);

	private RepeatedField<FightLogicFlag> _FightLogicFlags_ = CommonFields.DefaultFightLogicFlags;

	public const int FightLogicFlagParamsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_FightLogicFlagParams_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> FightLogicFlagParams_ = CommonFields.DefaultInts;

	public const int AttachChildBuffsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_AttachChildBuffs_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> AttachChildBuffs_ = CommonFields.DefaultInts;

	public const int IgnoreDeadFieldNumber = 13;

	private bool IgnoreDead_;

	public const int GroundBufIDFieldNumber = 14;

	private int GroundBufID_;

	public const int GroundBufGenerateRuleFieldNumber = 15;

	private bool GroundBufGenerateRule_;

	public const int ReplaceRuleFieldNumber = 16;

	private ReplaceRule ReplaceRule_;

	public const int SubTypeFieldNumber = 17;

	private int SubType_;

	public const int PriorityFieldNumber = 18;

	private int Priority_;

	public const int NextRankBuffIdFieldNumber = 19;

	private int NextRankBuffId_;

	public const int OverlapMaxFieldNumber = 20;

	private int OverlapMax_;

	public const int LevelMaxFieldNumber = 21;

	private int LevelMax_;

	public const int LevelPropertiesMultiFieldNumber = 22;

	private int LevelPropertiesMulti_;

	public const int CategoriesFieldNumber = 23;

	private static readonly FieldCodec<BufCategory> _repeated_Categories_codec = FieldCodec.ForEnum(186u, (BufCategory result) => (int)result, (int result) => (BufCategory)result);

	private RepeatedField<BufCategory> Categories_ = CommonFields.DefaultBufCategorys;

	public const int OtherBuffFlagFieldNumber = 24;

	private bool OtherBuffFlag_;

	public const int CanBeDispersedFieldNumber = 25;

	private bool CanBeDispersed_;

	public const int CanStealFieldNumber = 26;

	private bool CanSteal_;

	public const int CanSpreadFieldNumber = 27;

	private bool CanSpread_;

	public const int CanBeDisableByNoSensationFieldNumber = 28;

	private bool CanBeDisableByNoSensation_;

	public const int CanBePreventDisperseFieldNumber = 29;

	private bool CanBePreventDisperse_;

	public const int DetachPeriodFieldNumber = 30;

	private BufDetachPeriod DetachPeriod_;

	public const int DetachActionFieldNumber = 31;

	private BufLifeReachAction DetachAction_;

	public const int DetachActionParamFieldNumber = 32;

	private static readonly FieldCodec<int> _repeated_DetachActionParam_codec = FieldCodec.ForInt32(258u);

	private RepeatedField<int> DetachActionParam_ = CommonFields.DefaultInts;

	public const int AllDetachActionFieldNumber = 33;

	private BufLifeReachAction AllDetachAction_;

	public const int AllDetachActionParamFieldNumber = 34;

	private static readonly FieldCodec<int> _repeated_AllDetachActionParam_codec = FieldCodec.ForInt32(274u);

	private RepeatedField<int> AllDetachActionParam_ = CommonFields.DefaultInts;

	public const int TrigerCDFieldNumber = 35;

	private int TrigerCD_;

	public const int TriggerTimesFieldNumber = 36;

	private int TriggerTimes_;

	public const int TriggerTimesMaxEachTurnFieldNumber = 37;

	private int TriggerTimesMaxEachTurn_;

	public const int TriggerTimesMaxEachActionFieldNumber = 38;

	private int TriggerTimesMaxEachAction_;

	public const int TriggerNextTurnFieldNumber = 39;

	private bool TriggerNextTurn_;

	public const int AddEffectFieldNumber = 40;

	private int AddEffect_;

	public const int LoopEffectFieldNumber = 41;

	private int LoopEffect_;

	public const int RemoveEffectFieldNumber = 42;

	private int RemoveEffect_;

	public const int ChainEffectFieldNumber = 43;

	private int ChainEffect_;

	public const int LevelLoopEffectListFieldNumber = 44;

	private static readonly FieldCodec<int> _repeated_LevelLoopEffectList_codec = FieldCodec.ForInt32(354u);

	private RepeatedField<int> LevelLoopEffectList_ = CommonFields.DefaultInts;

	public const int AddSoundFieldNumber = 45;

	private string AddSound_ = "";

	public const int RemoveSoundFieldNumber = 46;

	private string RemoveSound_ = "";

	public const int DisplayEffectInShowFieldNumber = 47;

	private bool DisplayEffectInShow_;

	public const int TriggerBehaviorIdFieldNumber = 48;

	private int TriggerBehaviorId_;

	public const int TriggerBehaviorTypeFieldNumber = 49;

	private TriggerBehaviorType TriggerBehaviorType_;

	public const int SkillPipelineFieldNumber = 50;

	private bool SkillPipeline_;

	public const int VisibleFieldNumber = 51;

	private BuffShowType Visible_;

	public const int IconBackgroundTypeFieldNumber = 52;

	private IconBackgroundType IconBackgroundType_;

	public const int IconFieldNumber = 53;

	private string Icon_ = "";

	public const int CanDetachByInnerSkillHealOrDamageByTriggerTimesFieldNumber = 54;

	private bool CanDetachByInnerSkillHealOrDamageByTriggerTimes_;

	public const int IsBatchAttachBufFieldNumber = 55;

	private int IsBatchAttachBuf_;

	public const int IgnoreTargetCategoriesFieldNumber = 56;

	private static readonly FieldCodec<BufCategory> _repeated_IgnoreTargetCategories_codec = FieldCodec.ForEnum(450u, (BufCategory result) => (int)result, (int result) => (BufCategory)result);

	private RepeatedField<BufCategory> IgnoreTargetCategories_ = CommonFields.DefaultBufCategorys;

	public const int NameDescStrKeyFieldNumber = 57;

	private string NameDescStrKey_ = "";

	public const int BuffDescStrKeyFieldNumber = 58;

	private string BuffDescStrKey_ = "";

	public const int BuffDynamicDescStrKeyFieldNumber = 59;

	private string BuffDynamicDescStrKey_ = "";

	[JsonIgnore]
	public Dictionary<int, bool> BufCategorySetMatchCache { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsChildBuf
	{
		get
		{
			return IsChildBuf_;
		}
		set
		{
			IsChildBuf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LifeTime
	{
		get
		{
			return LifeTime_;
		}
		set
		{
			LifeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BufFuncType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FuncParams => FuncParams_;

	[DebuggerNonUserCode]
	public BattleStageType ActiveBattleStageType
	{
		get
		{
			return ActiveBattleStageType_;
		}
		set
		{
			ActiveBattleStageType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveCondIds => ActiveCondIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<FightLogicFlag> _FightLogicFlags => _FightLogicFlags_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FightLogicFlagParams => FightLogicFlagParams_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttachChildBuffs => AttachChildBuffs_;

	[DebuggerNonUserCode]
	public bool IgnoreDead
	{
		get
		{
			return IgnoreDead_;
		}
		set
		{
			IgnoreDead_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroundBufID
	{
		get
		{
			return GroundBufID_;
		}
		set
		{
			GroundBufID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GroundBufGenerateRule
	{
		get
		{
			return GroundBufGenerateRule_;
		}
		set
		{
			GroundBufGenerateRule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReplaceRule ReplaceRule
	{
		get
		{
			return ReplaceRule_;
		}
		set
		{
			ReplaceRule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubType
	{
		get
		{
			return SubType_;
		}
		set
		{
			SubType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextRankBuffId
	{
		get
		{
			return NextRankBuffId_;
		}
		set
		{
			NextRankBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OverlapMax
	{
		get
		{
			return OverlapMax_;
		}
		set
		{
			OverlapMax_ = value;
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
	public int LevelPropertiesMulti
	{
		get
		{
			return LevelPropertiesMulti_;
		}
		set
		{
			LevelPropertiesMulti_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BufCategory> Categories => Categories_;

	[DebuggerNonUserCode]
	public bool OtherBuffFlag
	{
		get
		{
			return OtherBuffFlag_;
		}
		set
		{
			OtherBuffFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanBeDispersed
	{
		get
		{
			return CanBeDispersed_;
		}
		set
		{
			CanBeDispersed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanSteal
	{
		get
		{
			return CanSteal_;
		}
		set
		{
			CanSteal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanSpread
	{
		get
		{
			return CanSpread_;
		}
		set
		{
			CanSpread_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanBeDisableByNoSensation
	{
		get
		{
			return CanBeDisableByNoSensation_;
		}
		set
		{
			CanBeDisableByNoSensation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanBePreventDisperse
	{
		get
		{
			return CanBePreventDisperse_;
		}
		set
		{
			CanBePreventDisperse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BufDetachPeriod DetachPeriod
	{
		get
		{
			return DetachPeriod_;
		}
		set
		{
			DetachPeriod_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BufLifeReachAction DetachAction
	{
		get
		{
			return DetachAction_;
		}
		set
		{
			DetachAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DetachActionParam => DetachActionParam_;

	[DebuggerNonUserCode]
	public BufLifeReachAction AllDetachAction
	{
		get
		{
			return AllDetachAction_;
		}
		set
		{
			AllDetachAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AllDetachActionParam => AllDetachActionParam_;

	[DebuggerNonUserCode]
	public int TrigerCD
	{
		get
		{
			return TrigerCD_;
		}
		set
		{
			TrigerCD_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerTimes
	{
		get
		{
			return TriggerTimes_;
		}
		set
		{
			TriggerTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerTimesMaxEachTurn
	{
		get
		{
			return TriggerTimesMaxEachTurn_;
		}
		set
		{
			TriggerTimesMaxEachTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerTimesMaxEachAction
	{
		get
		{
			return TriggerTimesMaxEachAction_;
		}
		set
		{
			TriggerTimesMaxEachAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TriggerNextTurn
	{
		get
		{
			return TriggerNextTurn_;
		}
		set
		{
			TriggerNextTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddEffect
	{
		get
		{
			return AddEffect_;
		}
		set
		{
			AddEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoopEffect
	{
		get
		{
			return LoopEffect_;
		}
		set
		{
			LoopEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RemoveEffect
	{
		get
		{
			return RemoveEffect_;
		}
		set
		{
			RemoveEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChainEffect
	{
		get
		{
			return ChainEffect_;
		}
		set
		{
			ChainEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelLoopEffectList => LevelLoopEffectList_;

	[DebuggerNonUserCode]
	public string AddSound
	{
		get
		{
			return AddSound_;
		}
		set
		{
			AddSound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RemoveSound
	{
		get
		{
			return RemoveSound_;
		}
		set
		{
			RemoveSound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool DisplayEffectInShow
	{
		get
		{
			return DisplayEffectInShow_;
		}
		set
		{
			DisplayEffectInShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerBehaviorId
	{
		get
		{
			return TriggerBehaviorId_;
		}
		set
		{
			TriggerBehaviorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TriggerBehaviorType TriggerBehaviorType
	{
		get
		{
			return TriggerBehaviorType_;
		}
		set
		{
			TriggerBehaviorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool SkillPipeline
	{
		get
		{
			return SkillPipeline_;
		}
		set
		{
			SkillPipeline_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuffShowType Visible
	{
		get
		{
			return Visible_;
		}
		set
		{
			Visible_ = value;
		}
	}

	[DebuggerNonUserCode]
	public IconBackgroundType IconBackgroundType
	{
		get
		{
			return IconBackgroundType_;
		}
		set
		{
			IconBackgroundType_ = value;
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
	public bool CanDetachByInnerSkillHealOrDamageByTriggerTimes
	{
		get
		{
			return CanDetachByInnerSkillHealOrDamageByTriggerTimes_;
		}
		set
		{
			CanDetachByInnerSkillHealOrDamageByTriggerTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsBatchAttachBuf
	{
		get
		{
			return IsBatchAttachBuf_;
		}
		set
		{
			IsBatchAttachBuf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BufCategory> IgnoreTargetCategories => IgnoreTargetCategories_;

	[DebuggerNonUserCode]
	public string NameDescStrKey
	{
		get
		{
			return NameDescStrKey_;
		}
		set
		{
			NameDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NameDesc => ConfigDataUtils._0024kGb(NameDescStrKey);

	[DebuggerNonUserCode]
	public string BuffDescStrKey
	{
		get
		{
			return BuffDescStrKey_;
		}
		set
		{
			BuffDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffDesc => ConfigDataUtils._0024kGb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public string BuffDynamicDescStrKey
	{
		get
		{
			return BuffDynamicDescStrKey_;
		}
		set
		{
			BuffDynamicDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffDynamicDesc => ConfigDataUtils._0024kGb(BuffDynamicDescStrKey);

	public bool HasFightLogicFlag(FightLogicFlag _1)
	{
		if (FightLogicFlags == null || FightLogicFlags.Length <= (int)_1)
		{
			return false;
		}
		return FightLogicFlags.Get((int)_1);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufInfo(ConfigDataActorBufInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsChildBuf_ = _1.IsChildBuf_;
		LifeTime_ = _1.LifeTime_;
		FuncType_ = _1.FuncType_;
		FuncParams_ = _1.FuncParams_.Clone();
		ActiveBattleStageType_ = _1.ActiveBattleStageType_;
		ActiveCondIds_ = _1.ActiveCondIds_.Clone();
		PropertiesList_ = _1.PropertiesList_.Clone();
		_FightLogicFlags_ = _1._FightLogicFlags_.Clone();
		FightLogicFlagParams_ = _1.FightLogicFlagParams_.Clone();
		AttachChildBuffs_ = _1.AttachChildBuffs_.Clone();
		IgnoreDead_ = _1.IgnoreDead_;
		GroundBufID_ = _1.GroundBufID_;
		GroundBufGenerateRule_ = _1.GroundBufGenerateRule_;
		ReplaceRule_ = _1.ReplaceRule_;
		SubType_ = _1.SubType_;
		Priority_ = _1.Priority_;
		NextRankBuffId_ = _1.NextRankBuffId_;
		OverlapMax_ = _1.OverlapMax_;
		LevelMax_ = _1.LevelMax_;
		LevelPropertiesMulti_ = _1.LevelPropertiesMulti_;
		Categories_ = _1.Categories_.Clone();
		OtherBuffFlag_ = _1.OtherBuffFlag_;
		CanBeDispersed_ = _1.CanBeDispersed_;
		CanSteal_ = _1.CanSteal_;
		CanSpread_ = _1.CanSpread_;
		CanBeDisableByNoSensation_ = _1.CanBeDisableByNoSensation_;
		CanBePreventDisperse_ = _1.CanBePreventDisperse_;
		DetachPeriod_ = _1.DetachPeriod_;
		DetachAction_ = _1.DetachAction_;
		DetachActionParam_ = _1.DetachActionParam_.Clone();
		AllDetachAction_ = _1.AllDetachAction_;
		AllDetachActionParam_ = _1.AllDetachActionParam_.Clone();
		TrigerCD_ = _1.TrigerCD_;
		TriggerTimes_ = _1.TriggerTimes_;
		TriggerTimesMaxEachTurn_ = _1.TriggerTimesMaxEachTurn_;
		TriggerTimesMaxEachAction_ = _1.TriggerTimesMaxEachAction_;
		TriggerNextTurn_ = _1.TriggerNextTurn_;
		AddEffect_ = _1.AddEffect_;
		LoopEffect_ = _1.LoopEffect_;
		RemoveEffect_ = _1.RemoveEffect_;
		ChainEffect_ = _1.ChainEffect_;
		LevelLoopEffectList_ = _1.LevelLoopEffectList_.Clone();
		AddSound_ = _1.AddSound_;
		RemoveSound_ = _1.RemoveSound_;
		DisplayEffectInShow_ = _1.DisplayEffectInShow_;
		TriggerBehaviorId_ = _1.TriggerBehaviorId_;
		TriggerBehaviorType_ = _1.TriggerBehaviorType_;
		SkillPipeline_ = _1.SkillPipeline_;
		Visible_ = _1.Visible_;
		IconBackgroundType_ = _1.IconBackgroundType_;
		Icon_ = _1.Icon_;
		CanDetachByInnerSkillHealOrDamageByTriggerTimes_ = _1.CanDetachByInnerSkillHealOrDamageByTriggerTimes_;
		IsBatchAttachBuf_ = _1.IsBatchAttachBuf_;
		IgnoreTargetCategories_ = _1.IgnoreTargetCategories_.Clone();
		NameDescStrKey_ = _1.NameDescStrKey_;
		BuffDescStrKey_ = _1.BuffDescStrKey_;
		BuffDynamicDescStrKey_ = _1.BuffDynamicDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufInfo Clone()
	{
		return new ConfigDataActorBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorBufInfo _1)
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
		if (IsChildBuf != _1.IsChildBuf)
		{
			return false;
		}
		if (LifeTime != _1.LifeTime)
		{
			return false;
		}
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (!FuncParams_.Equals(_1.FuncParams_))
		{
			return false;
		}
		if (ActiveBattleStageType != _1.ActiveBattleStageType)
		{
			return false;
		}
		if (!ActiveCondIds_.Equals(_1.ActiveCondIds_))
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (!_FightLogicFlags_.Equals(_1._FightLogicFlags_))
		{
			return false;
		}
		if (!FightLogicFlagParams_.Equals(_1.FightLogicFlagParams_))
		{
			return false;
		}
		if (!AttachChildBuffs_.Equals(_1.AttachChildBuffs_))
		{
			return false;
		}
		if (IgnoreDead != _1.IgnoreDead)
		{
			return false;
		}
		if (GroundBufID != _1.GroundBufID)
		{
			return false;
		}
		if (GroundBufGenerateRule != _1.GroundBufGenerateRule)
		{
			return false;
		}
		if (ReplaceRule != _1.ReplaceRule)
		{
			return false;
		}
		if (SubType != _1.SubType)
		{
			return false;
		}
		if (Priority != _1.Priority)
		{
			return false;
		}
		if (NextRankBuffId != _1.NextRankBuffId)
		{
			return false;
		}
		if (OverlapMax != _1.OverlapMax)
		{
			return false;
		}
		if (LevelMax != _1.LevelMax)
		{
			return false;
		}
		if (LevelPropertiesMulti != _1.LevelPropertiesMulti)
		{
			return false;
		}
		if (!Categories_.Equals(_1.Categories_))
		{
			return false;
		}
		if (OtherBuffFlag != _1.OtherBuffFlag)
		{
			return false;
		}
		if (CanBeDispersed != _1.CanBeDispersed)
		{
			return false;
		}
		if (CanSteal != _1.CanSteal)
		{
			return false;
		}
		if (CanSpread != _1.CanSpread)
		{
			return false;
		}
		if (CanBeDisableByNoSensation != _1.CanBeDisableByNoSensation)
		{
			return false;
		}
		if (CanBePreventDisperse != _1.CanBePreventDisperse)
		{
			return false;
		}
		if (DetachPeriod != _1.DetachPeriod)
		{
			return false;
		}
		if (DetachAction != _1.DetachAction)
		{
			return false;
		}
		if (!DetachActionParam_.Equals(_1.DetachActionParam_))
		{
			return false;
		}
		if (AllDetachAction != _1.AllDetachAction)
		{
			return false;
		}
		if (!AllDetachActionParam_.Equals(_1.AllDetachActionParam_))
		{
			return false;
		}
		if (TrigerCD != _1.TrigerCD)
		{
			return false;
		}
		if (TriggerTimes != _1.TriggerTimes)
		{
			return false;
		}
		if (TriggerTimesMaxEachTurn != _1.TriggerTimesMaxEachTurn)
		{
			return false;
		}
		if (TriggerTimesMaxEachAction != _1.TriggerTimesMaxEachAction)
		{
			return false;
		}
		if (TriggerNextTurn != _1.TriggerNextTurn)
		{
			return false;
		}
		if (AddEffect != _1.AddEffect)
		{
			return false;
		}
		if (LoopEffect != _1.LoopEffect)
		{
			return false;
		}
		if (RemoveEffect != _1.RemoveEffect)
		{
			return false;
		}
		if (ChainEffect != _1.ChainEffect)
		{
			return false;
		}
		if (!LevelLoopEffectList_.Equals(_1.LevelLoopEffectList_))
		{
			return false;
		}
		if (AddSound != _1.AddSound)
		{
			return false;
		}
		if (RemoveSound != _1.RemoveSound)
		{
			return false;
		}
		if (DisplayEffectInShow != _1.DisplayEffectInShow)
		{
			return false;
		}
		if (TriggerBehaviorId != _1.TriggerBehaviorId)
		{
			return false;
		}
		if (TriggerBehaviorType != _1.TriggerBehaviorType)
		{
			return false;
		}
		if (SkillPipeline != _1.SkillPipeline)
		{
			return false;
		}
		if (Visible != _1.Visible)
		{
			return false;
		}
		if (IconBackgroundType != _1.IconBackgroundType)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (CanDetachByInnerSkillHealOrDamageByTriggerTimes != _1.CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			return false;
		}
		if (IsBatchAttachBuf != _1.IsBatchAttachBuf)
		{
			return false;
		}
		if (!IgnoreTargetCategories_.Equals(_1.IgnoreTargetCategories_))
		{
			return false;
		}
		if (NameDescStrKey != _1.NameDescStrKey)
		{
			return false;
		}
		if (BuffDescStrKey != _1.BuffDescStrKey)
		{
			return false;
		}
		if (BuffDynamicDescStrKey != _1.BuffDynamicDescStrKey)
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
		if (IsChildBuf)
		{
			num ^= IsChildBuf.GetHashCode();
		}
		if (LifeTime != 0)
		{
			num ^= LifeTime.GetHashCode();
		}
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			num ^= FuncType.GetHashCode();
		}
		num ^= FuncParams_.GetHashCode();
		if (ActiveBattleStageType != BattleStageType.BattleStageType_Unknow)
		{
			num ^= ActiveBattleStageType.GetHashCode();
		}
		num ^= ActiveCondIds_.GetHashCode();
		num ^= PropertiesList_.GetHashCode();
		num ^= _FightLogicFlags_.GetHashCode();
		num ^= FightLogicFlagParams_.GetHashCode();
		num ^= AttachChildBuffs_.GetHashCode();
		if (IgnoreDead)
		{
			num ^= IgnoreDead.GetHashCode();
		}
		if (GroundBufID != 0)
		{
			num ^= GroundBufID.GetHashCode();
		}
		if (GroundBufGenerateRule)
		{
			num ^= GroundBufGenerateRule.GetHashCode();
		}
		if (ReplaceRule != ReplaceRule.ReplaceRule_Priority)
		{
			num ^= ReplaceRule.GetHashCode();
		}
		if (SubType != 0)
		{
			num ^= SubType.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		if (NextRankBuffId != 0)
		{
			num ^= NextRankBuffId.GetHashCode();
		}
		if (OverlapMax != 0)
		{
			num ^= OverlapMax.GetHashCode();
		}
		if (LevelMax != 0)
		{
			num ^= LevelMax.GetHashCode();
		}
		if (LevelPropertiesMulti != 0)
		{
			num ^= LevelPropertiesMulti.GetHashCode();
		}
		num ^= Categories_.GetHashCode();
		if (OtherBuffFlag)
		{
			num ^= OtherBuffFlag.GetHashCode();
		}
		if (CanBeDispersed)
		{
			num ^= CanBeDispersed.GetHashCode();
		}
		if (CanSteal)
		{
			num ^= CanSteal.GetHashCode();
		}
		if (CanSpread)
		{
			num ^= CanSpread.GetHashCode();
		}
		if (CanBeDisableByNoSensation)
		{
			num ^= CanBeDisableByNoSensation.GetHashCode();
		}
		if (CanBePreventDisperse)
		{
			num ^= CanBePreventDisperse.GetHashCode();
		}
		if (DetachPeriod != BufDetachPeriod.BufDetachPeriod_Never)
		{
			num ^= DetachPeriod.GetHashCode();
		}
		if (DetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			num ^= DetachAction.GetHashCode();
		}
		num ^= DetachActionParam_.GetHashCode();
		if (AllDetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			num ^= AllDetachAction.GetHashCode();
		}
		num ^= AllDetachActionParam_.GetHashCode();
		if (TrigerCD != 0)
		{
			num ^= TrigerCD.GetHashCode();
		}
		if (TriggerTimes != 0)
		{
			num ^= TriggerTimes.GetHashCode();
		}
		if (TriggerTimesMaxEachTurn != 0)
		{
			num ^= TriggerTimesMaxEachTurn.GetHashCode();
		}
		if (TriggerTimesMaxEachAction != 0)
		{
			num ^= TriggerTimesMaxEachAction.GetHashCode();
		}
		if (TriggerNextTurn)
		{
			num ^= TriggerNextTurn.GetHashCode();
		}
		if (AddEffect != 0)
		{
			num ^= AddEffect.GetHashCode();
		}
		if (LoopEffect != 0)
		{
			num ^= LoopEffect.GetHashCode();
		}
		if (RemoveEffect != 0)
		{
			num ^= RemoveEffect.GetHashCode();
		}
		if (ChainEffect != 0)
		{
			num ^= ChainEffect.GetHashCode();
		}
		num ^= LevelLoopEffectList_.GetHashCode();
		if (AddSound.Length != 0)
		{
			num ^= AddSound.GetHashCode();
		}
		if (RemoveSound.Length != 0)
		{
			num ^= RemoveSound.GetHashCode();
		}
		if (DisplayEffectInShow)
		{
			num ^= DisplayEffectInShow.GetHashCode();
		}
		if (TriggerBehaviorId != 0)
		{
			num ^= TriggerBehaviorId.GetHashCode();
		}
		if (TriggerBehaviorType != TriggerBehaviorType.TriggerBehaviorType_Talent)
		{
			num ^= TriggerBehaviorType.GetHashCode();
		}
		if (SkillPipeline)
		{
			num ^= SkillPipeline.GetHashCode();
		}
		if (Visible != BuffShowType.BuffShowType_Hide)
		{
			num ^= Visible.GetHashCode();
		}
		if (IconBackgroundType != IconBackgroundType.IconBackgroundType_Good)
		{
			num ^= IconBackgroundType.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			num ^= CanDetachByInnerSkillHealOrDamageByTriggerTimes.GetHashCode();
		}
		if (IsBatchAttachBuf != 0)
		{
			num ^= IsBatchAttachBuf.GetHashCode();
		}
		num ^= IgnoreTargetCategories_.GetHashCode();
		if (NameDescStrKey.Length != 0)
		{
			num ^= NameDescStrKey.GetHashCode();
		}
		if (BuffDescStrKey.Length != 0)
		{
			num ^= BuffDescStrKey.GetHashCode();
		}
		if (BuffDynamicDescStrKey.Length != 0)
		{
			num ^= BuffDynamicDescStrKey.GetHashCode();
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
		if (IsChildBuf)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsChildBuf);
		}
		if (LifeTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LifeTime);
		}
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)FuncType);
		}
		FuncParams_.WriteTo(_1, _repeated_FuncParams_codec);
		if (ActiveBattleStageType != BattleStageType.BattleStageType_Unknow)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)ActiveBattleStageType);
		}
		ActiveCondIds_.WriteTo(_1, _repeated_ActiveCondIds_codec);
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		_FightLogicFlags_.WriteTo(_1, _repeated__FightLogicFlags_codec);
		FightLogicFlagParams_.WriteTo(_1, _repeated_FightLogicFlagParams_codec);
		AttachChildBuffs_.WriteTo(_1, _repeated_AttachChildBuffs_codec);
		if (IgnoreDead)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(IgnoreDead);
		}
		if (GroundBufID != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(GroundBufID);
		}
		if (GroundBufGenerateRule)
		{
			_1.WriteRawTag(120);
			_1.WriteBool(GroundBufGenerateRule);
		}
		if (ReplaceRule != ReplaceRule.ReplaceRule_Priority)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteEnum((int)ReplaceRule);
		}
		if (SubType != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(SubType);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(Priority);
		}
		if (NextRankBuffId != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(NextRankBuffId);
		}
		if (OverlapMax != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(OverlapMax);
		}
		if (LevelMax != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(LevelMax);
		}
		if (LevelPropertiesMulti != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(LevelPropertiesMulti);
		}
		Categories_.WriteTo(_1, _repeated_Categories_codec);
		if (OtherBuffFlag)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteBool(OtherBuffFlag);
		}
		if (CanBeDispersed)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteBool(CanBeDispersed);
		}
		if (CanSteal)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteBool(CanSteal);
		}
		if (CanSpread)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteBool(CanSpread);
		}
		if (CanBeDisableByNoSensation)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteBool(CanBeDisableByNoSensation);
		}
		if (CanBePreventDisperse)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteBool(CanBePreventDisperse);
		}
		if (DetachPeriod != BufDetachPeriod.BufDetachPeriod_Never)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteEnum((int)DetachPeriod);
		}
		if (DetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteEnum((int)DetachAction);
		}
		DetachActionParam_.WriteTo(_1, _repeated_DetachActionParam_codec);
		if (AllDetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteEnum((int)AllDetachAction);
		}
		AllDetachActionParam_.WriteTo(_1, _repeated_AllDetachActionParam_codec);
		if (TrigerCD != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(TrigerCD);
		}
		if (TriggerTimes != 0)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt32(TriggerTimes);
		}
		if (TriggerTimesMaxEachTurn != 0)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteInt32(TriggerTimesMaxEachTurn);
		}
		if (TriggerTimesMaxEachAction != 0)
		{
			_1.WriteRawTag(176, 2);
			_1.WriteInt32(TriggerTimesMaxEachAction);
		}
		if (TriggerNextTurn)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteBool(TriggerNextTurn);
		}
		if (AddEffect != 0)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteInt32(AddEffect);
		}
		if (LoopEffect != 0)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteInt32(LoopEffect);
		}
		if (RemoveEffect != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(RemoveEffect);
		}
		if (ChainEffect != 0)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt32(ChainEffect);
		}
		LevelLoopEffectList_.WriteTo(_1, _repeated_LevelLoopEffectList_codec);
		if (AddSound.Length != 0)
		{
			_1.WriteRawTag(234, 2);
			_1.WriteString(AddSound);
		}
		if (RemoveSound.Length != 0)
		{
			_1.WriteRawTag(242, 2);
			_1.WriteString(RemoveSound);
		}
		if (DisplayEffectInShow)
		{
			_1.WriteRawTag(248, 2);
			_1.WriteBool(DisplayEffectInShow);
		}
		if (TriggerBehaviorId != 0)
		{
			_1.WriteRawTag(128, 3);
			_1.WriteInt32(TriggerBehaviorId);
		}
		if (TriggerBehaviorType != TriggerBehaviorType.TriggerBehaviorType_Talent)
		{
			_1.WriteRawTag(136, 3);
			_1.WriteEnum((int)TriggerBehaviorType);
		}
		if (SkillPipeline)
		{
			_1.WriteRawTag(144, 3);
			_1.WriteBool(SkillPipeline);
		}
		if (Visible != BuffShowType.BuffShowType_Hide)
		{
			_1.WriteRawTag(152, 3);
			_1.WriteEnum((int)Visible);
		}
		if (IconBackgroundType != IconBackgroundType.IconBackgroundType_Good)
		{
			_1.WriteRawTag(160, 3);
			_1.WriteEnum((int)IconBackgroundType);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(170, 3);
			_1.WriteString(Icon);
		}
		if (CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			_1.WriteRawTag(176, 3);
			_1.WriteBool(CanDetachByInnerSkillHealOrDamageByTriggerTimes);
		}
		if (IsBatchAttachBuf != 0)
		{
			_1.WriteRawTag(184, 3);
			_1.WriteInt32(IsBatchAttachBuf);
		}
		IgnoreTargetCategories_.WriteTo(_1, _repeated_IgnoreTargetCategories_codec);
		if (NameDescStrKey.Length != 0)
		{
			_1.WriteRawTag(202, 3);
			_1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			_1.WriteRawTag(210, 3);
			_1.WriteString(BuffDescStrKey);
		}
		if (BuffDynamicDescStrKey.Length != 0)
		{
			_1.WriteRawTag(218, 3);
			_1.WriteString(BuffDynamicDescStrKey);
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
		if (IsChildBuf)
		{
			num += 2;
		}
		if (LifeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifeTime);
		}
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		num += FuncParams_.CalculateSize(_repeated_FuncParams_codec);
		if (ActiveBattleStageType != BattleStageType.BattleStageType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActiveBattleStageType);
		}
		num += ActiveCondIds_.CalculateSize(_repeated_ActiveCondIds_codec);
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += _FightLogicFlags_.CalculateSize(_repeated__FightLogicFlags_codec);
		num += FightLogicFlagParams_.CalculateSize(_repeated_FightLogicFlagParams_codec);
		num += AttachChildBuffs_.CalculateSize(_repeated_AttachChildBuffs_codec);
		if (IgnoreDead)
		{
			num += 2;
		}
		if (GroundBufID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroundBufID);
		}
		if (GroundBufGenerateRule)
		{
			num += 2;
		}
		if (ReplaceRule != ReplaceRule.ReplaceRule_Priority)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ReplaceRule);
		}
		if (SubType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SubType);
		}
		if (Priority != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (NextRankBuffId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NextRankBuffId);
		}
		if (OverlapMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OverlapMax);
		}
		if (LevelMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LevelMax);
		}
		if (LevelPropertiesMulti != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LevelPropertiesMulti);
		}
		num += Categories_.CalculateSize(_repeated_Categories_codec);
		if (OtherBuffFlag)
		{
			num += 3;
		}
		if (CanBeDispersed)
		{
			num += 3;
		}
		if (CanSteal)
		{
			num += 3;
		}
		if (CanSpread)
		{
			num += 3;
		}
		if (CanBeDisableByNoSensation)
		{
			num += 3;
		}
		if (CanBePreventDisperse)
		{
			num += 3;
		}
		if (DetachPeriod != BufDetachPeriod.BufDetachPeriod_Never)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DetachPeriod);
		}
		if (DetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DetachAction);
		}
		num += DetachActionParam_.CalculateSize(_repeated_DetachActionParam_codec);
		if (AllDetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)AllDetachAction);
		}
		num += AllDetachActionParam_.CalculateSize(_repeated_AllDetachActionParam_codec);
		if (TrigerCD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TrigerCD);
		}
		if (TriggerTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerTimes);
		}
		if (TriggerTimesMaxEachTurn != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerTimesMaxEachTurn);
		}
		if (TriggerTimesMaxEachAction != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerTimesMaxEachAction);
		}
		if (TriggerNextTurn)
		{
			num += 3;
		}
		if (AddEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AddEffect);
		}
		if (LoopEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LoopEffect);
		}
		if (RemoveEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RemoveEffect);
		}
		if (ChainEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ChainEffect);
		}
		num += LevelLoopEffectList_.CalculateSize(_repeated_LevelLoopEffectList_codec);
		if (AddSound.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AddSound);
		}
		if (RemoveSound.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RemoveSound);
		}
		if (DisplayEffectInShow)
		{
			num += 3;
		}
		if (TriggerBehaviorId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerBehaviorId);
		}
		if (TriggerBehaviorType != TriggerBehaviorType.TriggerBehaviorType_Talent)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)TriggerBehaviorType);
		}
		if (SkillPipeline)
		{
			num += 3;
		}
		if (Visible != BuffShowType.BuffShowType_Hide)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)Visible);
		}
		if (IconBackgroundType != IconBackgroundType.IconBackgroundType_Good)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)IconBackgroundType);
		}
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			num += 3;
		}
		if (IsBatchAttachBuf != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IsBatchAttachBuf);
		}
		num += IgnoreTargetCategories_.CalculateSize(_repeated_IgnoreTargetCategories_codec);
		if (NameDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffDescStrKey);
		}
		if (BuffDynamicDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffDynamicDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorBufInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsChildBuf)
		{
			IsChildBuf = _1.IsChildBuf;
		}
		if (_1.LifeTime != 0)
		{
			LifeTime = _1.LifeTime;
		}
		if (_1.FuncType != BufFuncType.BufFuncType_Common)
		{
			FuncType = _1.FuncType;
		}
		if (FuncParams_ == CommonFields.DefaultInts)
		{
			FuncParams_ = CommonFields.TempInts;
			FuncParams_.Add(_1.FuncParams_);
			if (FuncParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FuncParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FuncParams_.Add(_1.FuncParams_);
		}
		if (_1.ActiveBattleStageType != BattleStageType.BattleStageType_Unknow)
		{
			ActiveBattleStageType = _1.ActiveBattleStageType;
		}
		if (ActiveCondIds_ == CommonFields.DefaultInts)
		{
			ActiveCondIds_ = CommonFields.TempInts;
			ActiveCondIds_.Add(_1.ActiveCondIds_);
			if (ActiveCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActiveCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActiveCondIds_.Add(_1.ActiveCondIds_);
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (_FightLogicFlags_ == CommonFields.DefaultFightLogicFlags)
		{
			_FightLogicFlags_ = CommonFields.TempFightLogicFlags;
			_FightLogicFlags_.Add(_1._FightLogicFlags_);
			if (_FightLogicFlags_.Count != 0)
			{
				CommonFields.TempFightLogicFlags = new RepeatedField<FightLogicFlag>();
			}
			else
			{
				_FightLogicFlags_ = CommonFields.DefaultFightLogicFlags;
			}
		}
		else
		{
			_FightLogicFlags_.Add(_1._FightLogicFlags_);
		}
		if (FightLogicFlagParams_ == CommonFields.DefaultInts)
		{
			FightLogicFlagParams_ = CommonFields.TempInts;
			FightLogicFlagParams_.Add(_1.FightLogicFlagParams_);
			if (FightLogicFlagParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FightLogicFlagParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FightLogicFlagParams_.Add(_1.FightLogicFlagParams_);
		}
		if (AttachChildBuffs_ == CommonFields.DefaultInts)
		{
			AttachChildBuffs_ = CommonFields.TempInts;
			AttachChildBuffs_.Add(_1.AttachChildBuffs_);
			if (AttachChildBuffs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttachChildBuffs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttachChildBuffs_.Add(_1.AttachChildBuffs_);
		}
		if (_1.IgnoreDead)
		{
			IgnoreDead = _1.IgnoreDead;
		}
		if (_1.GroundBufID != 0)
		{
			GroundBufID = _1.GroundBufID;
		}
		if (_1.GroundBufGenerateRule)
		{
			GroundBufGenerateRule = _1.GroundBufGenerateRule;
		}
		if (_1.ReplaceRule != ReplaceRule.ReplaceRule_Priority)
		{
			ReplaceRule = _1.ReplaceRule;
		}
		if (_1.SubType != 0)
		{
			SubType = _1.SubType;
		}
		if (_1.Priority != 0)
		{
			Priority = _1.Priority;
		}
		if (_1.NextRankBuffId != 0)
		{
			NextRankBuffId = _1.NextRankBuffId;
		}
		if (_1.OverlapMax != 0)
		{
			OverlapMax = _1.OverlapMax;
		}
		if (_1.LevelMax != 0)
		{
			LevelMax = _1.LevelMax;
		}
		if (_1.LevelPropertiesMulti != 0)
		{
			LevelPropertiesMulti = _1.LevelPropertiesMulti;
		}
		if (Categories_ == CommonFields.DefaultBufCategorys)
		{
			Categories_ = CommonFields.TempBufCategorys;
			Categories_.Add(_1.Categories_);
			if (Categories_.Count != 0)
			{
				CommonFields.TempBufCategorys = new RepeatedField<BufCategory>();
			}
			else
			{
				Categories_ = CommonFields.DefaultBufCategorys;
			}
		}
		else
		{
			Categories_.Add(_1.Categories_);
		}
		if (_1.OtherBuffFlag)
		{
			OtherBuffFlag = _1.OtherBuffFlag;
		}
		if (_1.CanBeDispersed)
		{
			CanBeDispersed = _1.CanBeDispersed;
		}
		if (_1.CanSteal)
		{
			CanSteal = _1.CanSteal;
		}
		if (_1.CanSpread)
		{
			CanSpread = _1.CanSpread;
		}
		if (_1.CanBeDisableByNoSensation)
		{
			CanBeDisableByNoSensation = _1.CanBeDisableByNoSensation;
		}
		if (_1.CanBePreventDisperse)
		{
			CanBePreventDisperse = _1.CanBePreventDisperse;
		}
		if (_1.DetachPeriod != BufDetachPeriod.BufDetachPeriod_Never)
		{
			DetachPeriod = _1.DetachPeriod;
		}
		if (_1.DetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			DetachAction = _1.DetachAction;
		}
		if (DetachActionParam_ == CommonFields.DefaultInts)
		{
			DetachActionParam_ = CommonFields.TempInts;
			DetachActionParam_.Add(_1.DetachActionParam_);
			if (DetachActionParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DetachActionParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DetachActionParam_.Add(_1.DetachActionParam_);
		}
		if (_1.AllDetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			AllDetachAction = _1.AllDetachAction;
		}
		if (AllDetachActionParam_ == CommonFields.DefaultInts)
		{
			AllDetachActionParam_ = CommonFields.TempInts;
			AllDetachActionParam_.Add(_1.AllDetachActionParam_);
			if (AllDetachActionParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AllDetachActionParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AllDetachActionParam_.Add(_1.AllDetachActionParam_);
		}
		if (_1.TrigerCD != 0)
		{
			TrigerCD = _1.TrigerCD;
		}
		if (_1.TriggerTimes != 0)
		{
			TriggerTimes = _1.TriggerTimes;
		}
		if (_1.TriggerTimesMaxEachTurn != 0)
		{
			TriggerTimesMaxEachTurn = _1.TriggerTimesMaxEachTurn;
		}
		if (_1.TriggerTimesMaxEachAction != 0)
		{
			TriggerTimesMaxEachAction = _1.TriggerTimesMaxEachAction;
		}
		if (_1.TriggerNextTurn)
		{
			TriggerNextTurn = _1.TriggerNextTurn;
		}
		if (_1.AddEffect != 0)
		{
			AddEffect = _1.AddEffect;
		}
		if (_1.LoopEffect != 0)
		{
			LoopEffect = _1.LoopEffect;
		}
		if (_1.RemoveEffect != 0)
		{
			RemoveEffect = _1.RemoveEffect;
		}
		if (_1.ChainEffect != 0)
		{
			ChainEffect = _1.ChainEffect;
		}
		if (LevelLoopEffectList_ == CommonFields.DefaultInts)
		{
			LevelLoopEffectList_ = CommonFields.TempInts;
			LevelLoopEffectList_.Add(_1.LevelLoopEffectList_);
			if (LevelLoopEffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelLoopEffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelLoopEffectList_.Add(_1.LevelLoopEffectList_);
		}
		if (_1.AddSound.Length != 0)
		{
			AddSound = _1.AddSound;
		}
		if (_1.RemoveSound.Length != 0)
		{
			RemoveSound = _1.RemoveSound;
		}
		if (_1.DisplayEffectInShow)
		{
			DisplayEffectInShow = _1.DisplayEffectInShow;
		}
		if (_1.TriggerBehaviorId != 0)
		{
			TriggerBehaviorId = _1.TriggerBehaviorId;
		}
		if (_1.TriggerBehaviorType != TriggerBehaviorType.TriggerBehaviorType_Talent)
		{
			TriggerBehaviorType = _1.TriggerBehaviorType;
		}
		if (_1.SkillPipeline)
		{
			SkillPipeline = _1.SkillPipeline;
		}
		if (_1.Visible != BuffShowType.BuffShowType_Hide)
		{
			Visible = _1.Visible;
		}
		if (_1.IconBackgroundType != IconBackgroundType.IconBackgroundType_Good)
		{
			IconBackgroundType = _1.IconBackgroundType;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			CanDetachByInnerSkillHealOrDamageByTriggerTimes = _1.CanDetachByInnerSkillHealOrDamageByTriggerTimes;
		}
		if (_1.IsBatchAttachBuf != 0)
		{
			IsBatchAttachBuf = _1.IsBatchAttachBuf;
		}
		if (IgnoreTargetCategories_ == CommonFields.DefaultBufCategorys)
		{
			IgnoreTargetCategories_ = CommonFields.TempBufCategorys;
			IgnoreTargetCategories_.Add(_1.IgnoreTargetCategories_);
			if (IgnoreTargetCategories_.Count != 0)
			{
				CommonFields.TempBufCategorys = new RepeatedField<BufCategory>();
			}
			else
			{
				IgnoreTargetCategories_ = CommonFields.DefaultBufCategorys;
			}
		}
		else
		{
			IgnoreTargetCategories_.Add(_1.IgnoreTargetCategories_);
		}
		if (_1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = _1.NameDescStrKey;
		}
		if (_1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = _1.BuffDescStrKey;
		}
		if (_1.BuffDynamicDescStrKey.Length != 0)
		{
			BuffDynamicDescStrKey = _1.BuffDynamicDescStrKey;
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
				IsChildBuf = _1.ReadBool();
				break;
			case 32u:
				LifeTime = _1.ReadInt32();
				break;
			case 40u:
				FuncType_ = (BufFuncType)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (FuncParams_ == CommonFields.DefaultInts)
				{
					FuncParams_ = CommonFields.TempInts;
					FuncParams_.AddEntriesFrom(_1, _repeated_FuncParams_codec);
					if (FuncParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FuncParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FuncParams_.AddEntriesFrom(_1, _repeated_FuncParams_codec);
				}
				break;
			case 56u:
				ActiveBattleStageType_ = (BattleStageType)_1.ReadEnum();
				break;
			case 64u:
			case 66u:
				if (ActiveCondIds_ == CommonFields.DefaultInts)
				{
					ActiveCondIds_ = CommonFields.TempInts;
					ActiveCondIds_.AddEntriesFrom(_1, _repeated_ActiveCondIds_codec);
					if (ActiveCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActiveCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActiveCondIds_.AddEntriesFrom(_1, _repeated_ActiveCondIds_codec);
				}
				break;
			case 74u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 80u:
			case 82u:
				if (_FightLogicFlags_ == CommonFields.DefaultFightLogicFlags)
				{
					_FightLogicFlags_ = CommonFields.TempFightLogicFlags;
					_FightLogicFlags_.AddEntriesFrom(_1, _repeated__FightLogicFlags_codec);
					if (_FightLogicFlags_.Count != 0)
					{
						CommonFields.TempFightLogicFlags = new RepeatedField<FightLogicFlag>();
					}
					else
					{
						_FightLogicFlags_ = CommonFields.DefaultFightLogicFlags;
					}
				}
				else
				{
					_FightLogicFlags_.AddEntriesFrom(_1, _repeated__FightLogicFlags_codec);
				}
				break;
			case 88u:
			case 90u:
				if (FightLogicFlagParams_ == CommonFields.DefaultInts)
				{
					FightLogicFlagParams_ = CommonFields.TempInts;
					FightLogicFlagParams_.AddEntriesFrom(_1, _repeated_FightLogicFlagParams_codec);
					if (FightLogicFlagParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FightLogicFlagParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FightLogicFlagParams_.AddEntriesFrom(_1, _repeated_FightLogicFlagParams_codec);
				}
				break;
			case 96u:
			case 98u:
				if (AttachChildBuffs_ == CommonFields.DefaultInts)
				{
					AttachChildBuffs_ = CommonFields.TempInts;
					AttachChildBuffs_.AddEntriesFrom(_1, _repeated_AttachChildBuffs_codec);
					if (AttachChildBuffs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttachChildBuffs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttachChildBuffs_.AddEntriesFrom(_1, _repeated_AttachChildBuffs_codec);
				}
				break;
			case 104u:
				IgnoreDead = _1.ReadBool();
				break;
			case 112u:
				GroundBufID = _1.ReadInt32();
				break;
			case 120u:
				GroundBufGenerateRule = _1.ReadBool();
				break;
			case 128u:
				ReplaceRule_ = (ReplaceRule)_1.ReadEnum();
				break;
			case 136u:
				SubType = _1.ReadInt32();
				break;
			case 144u:
				Priority = _1.ReadInt32();
				break;
			case 152u:
				NextRankBuffId = _1.ReadInt32();
				break;
			case 160u:
				OverlapMax = _1.ReadInt32();
				break;
			case 168u:
				LevelMax = _1.ReadInt32();
				break;
			case 176u:
				LevelPropertiesMulti = _1.ReadInt32();
				break;
			case 184u:
			case 186u:
				if (Categories_ == CommonFields.DefaultBufCategorys)
				{
					Categories_ = CommonFields.TempBufCategorys;
					Categories_.AddEntriesFrom(_1, _repeated_Categories_codec);
					if (Categories_.Count != 0)
					{
						CommonFields.TempBufCategorys = new RepeatedField<BufCategory>();
					}
					else
					{
						Categories_ = CommonFields.DefaultBufCategorys;
					}
				}
				else
				{
					Categories_.AddEntriesFrom(_1, _repeated_Categories_codec);
				}
				break;
			case 192u:
				OtherBuffFlag = _1.ReadBool();
				break;
			case 200u:
				CanBeDispersed = _1.ReadBool();
				break;
			case 208u:
				CanSteal = _1.ReadBool();
				break;
			case 216u:
				CanSpread = _1.ReadBool();
				break;
			case 224u:
				CanBeDisableByNoSensation = _1.ReadBool();
				break;
			case 232u:
				CanBePreventDisperse = _1.ReadBool();
				break;
			case 240u:
				DetachPeriod_ = (BufDetachPeriod)_1.ReadEnum();
				break;
			case 248u:
				DetachAction_ = (BufLifeReachAction)_1.ReadEnum();
				break;
			case 256u:
			case 258u:
				if (DetachActionParam_ == CommonFields.DefaultInts)
				{
					DetachActionParam_ = CommonFields.TempInts;
					DetachActionParam_.AddEntriesFrom(_1, _repeated_DetachActionParam_codec);
					if (DetachActionParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DetachActionParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DetachActionParam_.AddEntriesFrom(_1, _repeated_DetachActionParam_codec);
				}
				break;
			case 264u:
				AllDetachAction_ = (BufLifeReachAction)_1.ReadEnum();
				break;
			case 272u:
			case 274u:
				if (AllDetachActionParam_ == CommonFields.DefaultInts)
				{
					AllDetachActionParam_ = CommonFields.TempInts;
					AllDetachActionParam_.AddEntriesFrom(_1, _repeated_AllDetachActionParam_codec);
					if (AllDetachActionParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AllDetachActionParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AllDetachActionParam_.AddEntriesFrom(_1, _repeated_AllDetachActionParam_codec);
				}
				break;
			case 280u:
				TrigerCD = _1.ReadInt32();
				break;
			case 288u:
				TriggerTimes = _1.ReadInt32();
				break;
			case 296u:
				TriggerTimesMaxEachTurn = _1.ReadInt32();
				break;
			case 304u:
				TriggerTimesMaxEachAction = _1.ReadInt32();
				break;
			case 312u:
				TriggerNextTurn = _1.ReadBool();
				break;
			case 320u:
				AddEffect = _1.ReadInt32();
				break;
			case 328u:
				LoopEffect = _1.ReadInt32();
				break;
			case 336u:
				RemoveEffect = _1.ReadInt32();
				break;
			case 344u:
				ChainEffect = _1.ReadInt32();
				break;
			case 352u:
			case 354u:
				if (LevelLoopEffectList_ == CommonFields.DefaultInts)
				{
					LevelLoopEffectList_ = CommonFields.TempInts;
					LevelLoopEffectList_.AddEntriesFrom(_1, _repeated_LevelLoopEffectList_codec);
					if (LevelLoopEffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelLoopEffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelLoopEffectList_.AddEntriesFrom(_1, _repeated_LevelLoopEffectList_codec);
				}
				break;
			case 362u:
				AddSound = string.Intern(_1.ReadString());
				break;
			case 370u:
				RemoveSound = string.Intern(_1.ReadString());
				break;
			case 376u:
				DisplayEffectInShow = _1.ReadBool();
				break;
			case 384u:
				TriggerBehaviorId = _1.ReadInt32();
				break;
			case 392u:
				TriggerBehaviorType_ = (TriggerBehaviorType)_1.ReadEnum();
				break;
			case 400u:
				SkillPipeline = _1.ReadBool();
				break;
			case 408u:
				Visible_ = (BuffShowType)_1.ReadEnum();
				break;
			case 416u:
				IconBackgroundType_ = (IconBackgroundType)_1.ReadEnum();
				break;
			case 426u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 432u:
				CanDetachByInnerSkillHealOrDamageByTriggerTimes = _1.ReadBool();
				break;
			case 440u:
				IsBatchAttachBuf = _1.ReadInt32();
				break;
			case 448u:
			case 450u:
				if (IgnoreTargetCategories_ == CommonFields.DefaultBufCategorys)
				{
					IgnoreTargetCategories_ = CommonFields.TempBufCategorys;
					IgnoreTargetCategories_.AddEntriesFrom(_1, _repeated_IgnoreTargetCategories_codec);
					if (IgnoreTargetCategories_.Count != 0)
					{
						CommonFields.TempBufCategorys = new RepeatedField<BufCategory>();
					}
					else
					{
						IgnoreTargetCategories_ = CommonFields.DefaultBufCategorys;
					}
				}
				else
				{
					IgnoreTargetCategories_.AddEntriesFrom(_1, _repeated_IgnoreTargetCategories_codec);
				}
				break;
			case 458u:
				NameDescStrKey = string.Intern(_1.ReadString());
				break;
			case 466u:
				BuffDescStrKey = string.Intern(_1.ReadString());
				break;
			case 474u:
				BuffDynamicDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
