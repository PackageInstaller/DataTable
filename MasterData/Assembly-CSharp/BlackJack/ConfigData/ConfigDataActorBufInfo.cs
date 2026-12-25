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

	private static readonly FieldCodec<FightLogicFlag> _repeated__FightLogicFlags_codec = FieldCodec.ForEnum(82u, (FightLogicFlag p1) => (int)p1, (int p1) => (FightLogicFlag)p1);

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

	private static readonly FieldCodec<BufCategory> _repeated_Categories_codec = FieldCodec.ForEnum(186u, (BufCategory p1) => (int)p1, (int p1) => (BufCategory)p1);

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

	private static readonly FieldCodec<BufCategory> _repeated_IgnoreTargetCategories_codec = FieldCodec.ForEnum(450u, (BufCategory p1) => (int)p1, (int p1) => (BufCategory)p1);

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

	public string NameDesc => ConfigDataUtils._0024Shb(NameDescStrKey);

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

	public string BuffDesc => ConfigDataUtils._0024Shb(BuffDescStrKey);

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

	public string BuffDynamicDesc => ConfigDataUtils._0024Shb(BuffDynamicDescStrKey);

	public bool HasFightLogicFlag(FightLogicFlag p1)
	{
		if (FightLogicFlags == null || FightLogicFlags.Length <= (int)p1)
		{
			return false;
		}
		return FightLogicFlags.Get((int)p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufInfo(ConfigDataActorBufInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IsChildBuf_ = p1.IsChildBuf_;
		LifeTime_ = p1.LifeTime_;
		FuncType_ = p1.FuncType_;
		FuncParams_ = p1.FuncParams_.Clone();
		ActiveBattleStageType_ = p1.ActiveBattleStageType_;
		ActiveCondIds_ = p1.ActiveCondIds_.Clone();
		PropertiesList_ = p1.PropertiesList_.Clone();
		_FightLogicFlags_ = p1._FightLogicFlags_.Clone();
		FightLogicFlagParams_ = p1.FightLogicFlagParams_.Clone();
		AttachChildBuffs_ = p1.AttachChildBuffs_.Clone();
		IgnoreDead_ = p1.IgnoreDead_;
		GroundBufID_ = p1.GroundBufID_;
		GroundBufGenerateRule_ = p1.GroundBufGenerateRule_;
		ReplaceRule_ = p1.ReplaceRule_;
		SubType_ = p1.SubType_;
		Priority_ = p1.Priority_;
		NextRankBuffId_ = p1.NextRankBuffId_;
		OverlapMax_ = p1.OverlapMax_;
		LevelMax_ = p1.LevelMax_;
		LevelPropertiesMulti_ = p1.LevelPropertiesMulti_;
		Categories_ = p1.Categories_.Clone();
		OtherBuffFlag_ = p1.OtherBuffFlag_;
		CanBeDispersed_ = p1.CanBeDispersed_;
		CanSteal_ = p1.CanSteal_;
		CanSpread_ = p1.CanSpread_;
		CanBeDisableByNoSensation_ = p1.CanBeDisableByNoSensation_;
		CanBePreventDisperse_ = p1.CanBePreventDisperse_;
		DetachPeriod_ = p1.DetachPeriod_;
		DetachAction_ = p1.DetachAction_;
		DetachActionParam_ = p1.DetachActionParam_.Clone();
		AllDetachAction_ = p1.AllDetachAction_;
		AllDetachActionParam_ = p1.AllDetachActionParam_.Clone();
		TrigerCD_ = p1.TrigerCD_;
		TriggerTimes_ = p1.TriggerTimes_;
		TriggerTimesMaxEachTurn_ = p1.TriggerTimesMaxEachTurn_;
		TriggerTimesMaxEachAction_ = p1.TriggerTimesMaxEachAction_;
		TriggerNextTurn_ = p1.TriggerNextTurn_;
		AddEffect_ = p1.AddEffect_;
		LoopEffect_ = p1.LoopEffect_;
		RemoveEffect_ = p1.RemoveEffect_;
		ChainEffect_ = p1.ChainEffect_;
		LevelLoopEffectList_ = p1.LevelLoopEffectList_.Clone();
		AddSound_ = p1.AddSound_;
		RemoveSound_ = p1.RemoveSound_;
		DisplayEffectInShow_ = p1.DisplayEffectInShow_;
		TriggerBehaviorId_ = p1.TriggerBehaviorId_;
		TriggerBehaviorType_ = p1.TriggerBehaviorType_;
		SkillPipeline_ = p1.SkillPipeline_;
		Visible_ = p1.Visible_;
		IconBackgroundType_ = p1.IconBackgroundType_;
		Icon_ = p1.Icon_;
		CanDetachByInnerSkillHealOrDamageByTriggerTimes_ = p1.CanDetachByInnerSkillHealOrDamageByTriggerTimes_;
		IsBatchAttachBuf_ = p1.IsBatchAttachBuf_;
		IgnoreTargetCategories_ = p1.IgnoreTargetCategories_.Clone();
		NameDescStrKey_ = p1.NameDescStrKey_;
		BuffDescStrKey_ = p1.BuffDescStrKey_;
		BuffDynamicDescStrKey_ = p1.BuffDynamicDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufInfo Clone()
	{
		return new ConfigDataActorBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActorBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorBufInfo p1)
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
		if (IsChildBuf != p1.IsChildBuf)
		{
			return false;
		}
		if (LifeTime != p1.LifeTime)
		{
			return false;
		}
		if (FuncType != p1.FuncType)
		{
			return false;
		}
		if (!FuncParams_.Equals(p1.FuncParams_))
		{
			return false;
		}
		if (ActiveBattleStageType != p1.ActiveBattleStageType)
		{
			return false;
		}
		if (!ActiveCondIds_.Equals(p1.ActiveCondIds_))
		{
			return false;
		}
		if (!PropertiesList_.Equals(p1.PropertiesList_))
		{
			return false;
		}
		if (!_FightLogicFlags_.Equals(p1._FightLogicFlags_))
		{
			return false;
		}
		if (!FightLogicFlagParams_.Equals(p1.FightLogicFlagParams_))
		{
			return false;
		}
		if (!AttachChildBuffs_.Equals(p1.AttachChildBuffs_))
		{
			return false;
		}
		if (IgnoreDead != p1.IgnoreDead)
		{
			return false;
		}
		if (GroundBufID != p1.GroundBufID)
		{
			return false;
		}
		if (GroundBufGenerateRule != p1.GroundBufGenerateRule)
		{
			return false;
		}
		if (ReplaceRule != p1.ReplaceRule)
		{
			return false;
		}
		if (SubType != p1.SubType)
		{
			return false;
		}
		if (Priority != p1.Priority)
		{
			return false;
		}
		if (NextRankBuffId != p1.NextRankBuffId)
		{
			return false;
		}
		if (OverlapMax != p1.OverlapMax)
		{
			return false;
		}
		if (LevelMax != p1.LevelMax)
		{
			return false;
		}
		if (LevelPropertiesMulti != p1.LevelPropertiesMulti)
		{
			return false;
		}
		if (!Categories_.Equals(p1.Categories_))
		{
			return false;
		}
		if (OtherBuffFlag != p1.OtherBuffFlag)
		{
			return false;
		}
		if (CanBeDispersed != p1.CanBeDispersed)
		{
			return false;
		}
		if (CanSteal != p1.CanSteal)
		{
			return false;
		}
		if (CanSpread != p1.CanSpread)
		{
			return false;
		}
		if (CanBeDisableByNoSensation != p1.CanBeDisableByNoSensation)
		{
			return false;
		}
		if (CanBePreventDisperse != p1.CanBePreventDisperse)
		{
			return false;
		}
		if (DetachPeriod != p1.DetachPeriod)
		{
			return false;
		}
		if (DetachAction != p1.DetachAction)
		{
			return false;
		}
		if (!DetachActionParam_.Equals(p1.DetachActionParam_))
		{
			return false;
		}
		if (AllDetachAction != p1.AllDetachAction)
		{
			return false;
		}
		if (!AllDetachActionParam_.Equals(p1.AllDetachActionParam_))
		{
			return false;
		}
		if (TrigerCD != p1.TrigerCD)
		{
			return false;
		}
		if (TriggerTimes != p1.TriggerTimes)
		{
			return false;
		}
		if (TriggerTimesMaxEachTurn != p1.TriggerTimesMaxEachTurn)
		{
			return false;
		}
		if (TriggerTimesMaxEachAction != p1.TriggerTimesMaxEachAction)
		{
			return false;
		}
		if (TriggerNextTurn != p1.TriggerNextTurn)
		{
			return false;
		}
		if (AddEffect != p1.AddEffect)
		{
			return false;
		}
		if (LoopEffect != p1.LoopEffect)
		{
			return false;
		}
		if (RemoveEffect != p1.RemoveEffect)
		{
			return false;
		}
		if (ChainEffect != p1.ChainEffect)
		{
			return false;
		}
		if (!LevelLoopEffectList_.Equals(p1.LevelLoopEffectList_))
		{
			return false;
		}
		if (AddSound != p1.AddSound)
		{
			return false;
		}
		if (RemoveSound != p1.RemoveSound)
		{
			return false;
		}
		if (DisplayEffectInShow != p1.DisplayEffectInShow)
		{
			return false;
		}
		if (TriggerBehaviorId != p1.TriggerBehaviorId)
		{
			return false;
		}
		if (TriggerBehaviorType != p1.TriggerBehaviorType)
		{
			return false;
		}
		if (SkillPipeline != p1.SkillPipeline)
		{
			return false;
		}
		if (Visible != p1.Visible)
		{
			return false;
		}
		if (IconBackgroundType != p1.IconBackgroundType)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (CanDetachByInnerSkillHealOrDamageByTriggerTimes != p1.CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			return false;
		}
		if (IsBatchAttachBuf != p1.IsBatchAttachBuf)
		{
			return false;
		}
		if (!IgnoreTargetCategories_.Equals(p1.IgnoreTargetCategories_))
		{
			return false;
		}
		if (NameDescStrKey != p1.NameDescStrKey)
		{
			return false;
		}
		if (BuffDescStrKey != p1.BuffDescStrKey)
		{
			return false;
		}
		if (BuffDynamicDescStrKey != p1.BuffDynamicDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (IsChildBuf)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsChildBuf);
		}
		if (LifeTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LifeTime);
		}
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)FuncType);
		}
		FuncParams_.WriteTo(p1, _repeated_FuncParams_codec);
		if (ActiveBattleStageType != BattleStageType.BattleStageType_Unknow)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)ActiveBattleStageType);
		}
		ActiveCondIds_.WriteTo(p1, _repeated_ActiveCondIds_codec);
		PropertiesList_.WriteTo(p1, _repeated_PropertiesList_codec);
		_FightLogicFlags_.WriteTo(p1, _repeated__FightLogicFlags_codec);
		FightLogicFlagParams_.WriteTo(p1, _repeated_FightLogicFlagParams_codec);
		AttachChildBuffs_.WriteTo(p1, _repeated_AttachChildBuffs_codec);
		if (IgnoreDead)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IgnoreDead);
		}
		if (GroundBufID != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(GroundBufID);
		}
		if (GroundBufGenerateRule)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(GroundBufGenerateRule);
		}
		if (ReplaceRule != ReplaceRule.ReplaceRule_Priority)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteEnum((int)ReplaceRule);
		}
		if (SubType != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(SubType);
		}
		if (Priority != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(Priority);
		}
		if (NextRankBuffId != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(NextRankBuffId);
		}
		if (OverlapMax != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(OverlapMax);
		}
		if (LevelMax != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(LevelMax);
		}
		if (LevelPropertiesMulti != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(LevelPropertiesMulti);
		}
		Categories_.WriteTo(p1, _repeated_Categories_codec);
		if (OtherBuffFlag)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteBool(OtherBuffFlag);
		}
		if (CanBeDispersed)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteBool(CanBeDispersed);
		}
		if (CanSteal)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteBool(CanSteal);
		}
		if (CanSpread)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteBool(CanSpread);
		}
		if (CanBeDisableByNoSensation)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteBool(CanBeDisableByNoSensation);
		}
		if (CanBePreventDisperse)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteBool(CanBePreventDisperse);
		}
		if (DetachPeriod != BufDetachPeriod.BufDetachPeriod_Never)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteEnum((int)DetachPeriod);
		}
		if (DetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteEnum((int)DetachAction);
		}
		DetachActionParam_.WriteTo(p1, _repeated_DetachActionParam_codec);
		if (AllDetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			p1.WriteRawTag(136, 2);
			p1.WriteEnum((int)AllDetachAction);
		}
		AllDetachActionParam_.WriteTo(p1, _repeated_AllDetachActionParam_codec);
		if (TrigerCD != 0)
		{
			p1.WriteRawTag(152, 2);
			p1.WriteInt32(TrigerCD);
		}
		if (TriggerTimes != 0)
		{
			p1.WriteRawTag(160, 2);
			p1.WriteInt32(TriggerTimes);
		}
		if (TriggerTimesMaxEachTurn != 0)
		{
			p1.WriteRawTag(168, 2);
			p1.WriteInt32(TriggerTimesMaxEachTurn);
		}
		if (TriggerTimesMaxEachAction != 0)
		{
			p1.WriteRawTag(176, 2);
			p1.WriteInt32(TriggerTimesMaxEachAction);
		}
		if (TriggerNextTurn)
		{
			p1.WriteRawTag(184, 2);
			p1.WriteBool(TriggerNextTurn);
		}
		if (AddEffect != 0)
		{
			p1.WriteRawTag(192, 2);
			p1.WriteInt32(AddEffect);
		}
		if (LoopEffect != 0)
		{
			p1.WriteRawTag(200, 2);
			p1.WriteInt32(LoopEffect);
		}
		if (RemoveEffect != 0)
		{
			p1.WriteRawTag(208, 2);
			p1.WriteInt32(RemoveEffect);
		}
		if (ChainEffect != 0)
		{
			p1.WriteRawTag(216, 2);
			p1.WriteInt32(ChainEffect);
		}
		LevelLoopEffectList_.WriteTo(p1, _repeated_LevelLoopEffectList_codec);
		if (AddSound.Length != 0)
		{
			p1.WriteRawTag(234, 2);
			p1.WriteString(AddSound);
		}
		if (RemoveSound.Length != 0)
		{
			p1.WriteRawTag(242, 2);
			p1.WriteString(RemoveSound);
		}
		if (DisplayEffectInShow)
		{
			p1.WriteRawTag(248, 2);
			p1.WriteBool(DisplayEffectInShow);
		}
		if (TriggerBehaviorId != 0)
		{
			p1.WriteRawTag(128, 3);
			p1.WriteInt32(TriggerBehaviorId);
		}
		if (TriggerBehaviorType != TriggerBehaviorType.TriggerBehaviorType_Talent)
		{
			p1.WriteRawTag(136, 3);
			p1.WriteEnum((int)TriggerBehaviorType);
		}
		if (SkillPipeline)
		{
			p1.WriteRawTag(144, 3);
			p1.WriteBool(SkillPipeline);
		}
		if (Visible != BuffShowType.BuffShowType_Hide)
		{
			p1.WriteRawTag(152, 3);
			p1.WriteEnum((int)Visible);
		}
		if (IconBackgroundType != IconBackgroundType.IconBackgroundType_Good)
		{
			p1.WriteRawTag(160, 3);
			p1.WriteEnum((int)IconBackgroundType);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(170, 3);
			p1.WriteString(Icon);
		}
		if (CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			p1.WriteRawTag(176, 3);
			p1.WriteBool(CanDetachByInnerSkillHealOrDamageByTriggerTimes);
		}
		if (IsBatchAttachBuf != 0)
		{
			p1.WriteRawTag(184, 3);
			p1.WriteInt32(IsBatchAttachBuf);
		}
		IgnoreTargetCategories_.WriteTo(p1, _repeated_IgnoreTargetCategories_codec);
		if (NameDescStrKey.Length != 0)
		{
			p1.WriteRawTag(202, 3);
			p1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			p1.WriteRawTag(210, 3);
			p1.WriteString(BuffDescStrKey);
		}
		if (BuffDynamicDescStrKey.Length != 0)
		{
			p1.WriteRawTag(218, 3);
			p1.WriteString(BuffDynamicDescStrKey);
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
	public void MergeFrom(ConfigDataActorBufInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsChildBuf)
		{
			IsChildBuf = p1.IsChildBuf;
		}
		if (p1.LifeTime != 0)
		{
			LifeTime = p1.LifeTime;
		}
		if (p1.FuncType != BufFuncType.BufFuncType_Common)
		{
			FuncType = p1.FuncType;
		}
		if (FuncParams_ == CommonFields.DefaultInts)
		{
			FuncParams_ = CommonFields.TempInts;
			FuncParams_.Add(p1.FuncParams_);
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
			FuncParams_.Add(p1.FuncParams_);
		}
		if (p1.ActiveBattleStageType != BattleStageType.BattleStageType_Unknow)
		{
			ActiveBattleStageType = p1.ActiveBattleStageType;
		}
		if (ActiveCondIds_ == CommonFields.DefaultInts)
		{
			ActiveCondIds_ = CommonFields.TempInts;
			ActiveCondIds_.Add(p1.ActiveCondIds_);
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
			ActiveCondIds_.Add(p1.ActiveCondIds_);
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(p1.PropertiesList_);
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
			PropertiesList_.Add(p1.PropertiesList_);
		}
		if (_FightLogicFlags_ == CommonFields.DefaultFightLogicFlags)
		{
			_FightLogicFlags_ = CommonFields.TempFightLogicFlags;
			_FightLogicFlags_.Add(p1._FightLogicFlags_);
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
			_FightLogicFlags_.Add(p1._FightLogicFlags_);
		}
		if (FightLogicFlagParams_ == CommonFields.DefaultInts)
		{
			FightLogicFlagParams_ = CommonFields.TempInts;
			FightLogicFlagParams_.Add(p1.FightLogicFlagParams_);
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
			FightLogicFlagParams_.Add(p1.FightLogicFlagParams_);
		}
		if (AttachChildBuffs_ == CommonFields.DefaultInts)
		{
			AttachChildBuffs_ = CommonFields.TempInts;
			AttachChildBuffs_.Add(p1.AttachChildBuffs_);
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
			AttachChildBuffs_.Add(p1.AttachChildBuffs_);
		}
		if (p1.IgnoreDead)
		{
			IgnoreDead = p1.IgnoreDead;
		}
		if (p1.GroundBufID != 0)
		{
			GroundBufID = p1.GroundBufID;
		}
		if (p1.GroundBufGenerateRule)
		{
			GroundBufGenerateRule = p1.GroundBufGenerateRule;
		}
		if (p1.ReplaceRule != ReplaceRule.ReplaceRule_Priority)
		{
			ReplaceRule = p1.ReplaceRule;
		}
		if (p1.SubType != 0)
		{
			SubType = p1.SubType;
		}
		if (p1.Priority != 0)
		{
			Priority = p1.Priority;
		}
		if (p1.NextRankBuffId != 0)
		{
			NextRankBuffId = p1.NextRankBuffId;
		}
		if (p1.OverlapMax != 0)
		{
			OverlapMax = p1.OverlapMax;
		}
		if (p1.LevelMax != 0)
		{
			LevelMax = p1.LevelMax;
		}
		if (p1.LevelPropertiesMulti != 0)
		{
			LevelPropertiesMulti = p1.LevelPropertiesMulti;
		}
		if (Categories_ == CommonFields.DefaultBufCategorys)
		{
			Categories_ = CommonFields.TempBufCategorys;
			Categories_.Add(p1.Categories_);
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
			Categories_.Add(p1.Categories_);
		}
		if (p1.OtherBuffFlag)
		{
			OtherBuffFlag = p1.OtherBuffFlag;
		}
		if (p1.CanBeDispersed)
		{
			CanBeDispersed = p1.CanBeDispersed;
		}
		if (p1.CanSteal)
		{
			CanSteal = p1.CanSteal;
		}
		if (p1.CanSpread)
		{
			CanSpread = p1.CanSpread;
		}
		if (p1.CanBeDisableByNoSensation)
		{
			CanBeDisableByNoSensation = p1.CanBeDisableByNoSensation;
		}
		if (p1.CanBePreventDisperse)
		{
			CanBePreventDisperse = p1.CanBePreventDisperse;
		}
		if (p1.DetachPeriod != BufDetachPeriod.BufDetachPeriod_Never)
		{
			DetachPeriod = p1.DetachPeriod;
		}
		if (p1.DetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			DetachAction = p1.DetachAction;
		}
		if (DetachActionParam_ == CommonFields.DefaultInts)
		{
			DetachActionParam_ = CommonFields.TempInts;
			DetachActionParam_.Add(p1.DetachActionParam_);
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
			DetachActionParam_.Add(p1.DetachActionParam_);
		}
		if (p1.AllDetachAction != BufLifeReachAction.BufLifeReachAction_None)
		{
			AllDetachAction = p1.AllDetachAction;
		}
		if (AllDetachActionParam_ == CommonFields.DefaultInts)
		{
			AllDetachActionParam_ = CommonFields.TempInts;
			AllDetachActionParam_.Add(p1.AllDetachActionParam_);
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
			AllDetachActionParam_.Add(p1.AllDetachActionParam_);
		}
		if (p1.TrigerCD != 0)
		{
			TrigerCD = p1.TrigerCD;
		}
		if (p1.TriggerTimes != 0)
		{
			TriggerTimes = p1.TriggerTimes;
		}
		if (p1.TriggerTimesMaxEachTurn != 0)
		{
			TriggerTimesMaxEachTurn = p1.TriggerTimesMaxEachTurn;
		}
		if (p1.TriggerTimesMaxEachAction != 0)
		{
			TriggerTimesMaxEachAction = p1.TriggerTimesMaxEachAction;
		}
		if (p1.TriggerNextTurn)
		{
			TriggerNextTurn = p1.TriggerNextTurn;
		}
		if (p1.AddEffect != 0)
		{
			AddEffect = p1.AddEffect;
		}
		if (p1.LoopEffect != 0)
		{
			LoopEffect = p1.LoopEffect;
		}
		if (p1.RemoveEffect != 0)
		{
			RemoveEffect = p1.RemoveEffect;
		}
		if (p1.ChainEffect != 0)
		{
			ChainEffect = p1.ChainEffect;
		}
		if (LevelLoopEffectList_ == CommonFields.DefaultInts)
		{
			LevelLoopEffectList_ = CommonFields.TempInts;
			LevelLoopEffectList_.Add(p1.LevelLoopEffectList_);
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
			LevelLoopEffectList_.Add(p1.LevelLoopEffectList_);
		}
		if (p1.AddSound.Length != 0)
		{
			AddSound = p1.AddSound;
		}
		if (p1.RemoveSound.Length != 0)
		{
			RemoveSound = p1.RemoveSound;
		}
		if (p1.DisplayEffectInShow)
		{
			DisplayEffectInShow = p1.DisplayEffectInShow;
		}
		if (p1.TriggerBehaviorId != 0)
		{
			TriggerBehaviorId = p1.TriggerBehaviorId;
		}
		if (p1.TriggerBehaviorType != TriggerBehaviorType.TriggerBehaviorType_Talent)
		{
			TriggerBehaviorType = p1.TriggerBehaviorType;
		}
		if (p1.SkillPipeline)
		{
			SkillPipeline = p1.SkillPipeline;
		}
		if (p1.Visible != BuffShowType.BuffShowType_Hide)
		{
			Visible = p1.Visible;
		}
		if (p1.IconBackgroundType != IconBackgroundType.IconBackgroundType_Good)
		{
			IconBackgroundType = p1.IconBackgroundType;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.CanDetachByInnerSkillHealOrDamageByTriggerTimes)
		{
			CanDetachByInnerSkillHealOrDamageByTriggerTimes = p1.CanDetachByInnerSkillHealOrDamageByTriggerTimes;
		}
		if (p1.IsBatchAttachBuf != 0)
		{
			IsBatchAttachBuf = p1.IsBatchAttachBuf;
		}
		if (IgnoreTargetCategories_ == CommonFields.DefaultBufCategorys)
		{
			IgnoreTargetCategories_ = CommonFields.TempBufCategorys;
			IgnoreTargetCategories_.Add(p1.IgnoreTargetCategories_);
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
			IgnoreTargetCategories_.Add(p1.IgnoreTargetCategories_);
		}
		if (p1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = p1.NameDescStrKey;
		}
		if (p1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = p1.BuffDescStrKey;
		}
		if (p1.BuffDynamicDescStrKey.Length != 0)
		{
			BuffDynamicDescStrKey = p1.BuffDynamicDescStrKey;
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
				IsChildBuf = p1.ReadBool();
				break;
			case 32u:
				LifeTime = p1.ReadInt32();
				break;
			case 40u:
				FuncType_ = (BufFuncType)p1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (FuncParams_ == CommonFields.DefaultInts)
				{
					FuncParams_ = CommonFields.TempInts;
					FuncParams_.AddEntriesFrom(p1, _repeated_FuncParams_codec);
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
					FuncParams_.AddEntriesFrom(p1, _repeated_FuncParams_codec);
				}
				break;
			case 56u:
				ActiveBattleStageType_ = (BattleStageType)p1.ReadEnum();
				break;
			case 64u:
			case 66u:
				if (ActiveCondIds_ == CommonFields.DefaultInts)
				{
					ActiveCondIds_ = CommonFields.TempInts;
					ActiveCondIds_.AddEntriesFrom(p1, _repeated_ActiveCondIds_codec);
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
					ActiveCondIds_.AddEntriesFrom(p1, _repeated_ActiveCondIds_codec);
				}
				break;
			case 74u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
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
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
				}
				break;
			case 80u:
			case 82u:
				if (_FightLogicFlags_ == CommonFields.DefaultFightLogicFlags)
				{
					_FightLogicFlags_ = CommonFields.TempFightLogicFlags;
					_FightLogicFlags_.AddEntriesFrom(p1, _repeated__FightLogicFlags_codec);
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
					_FightLogicFlags_.AddEntriesFrom(p1, _repeated__FightLogicFlags_codec);
				}
				break;
			case 88u:
			case 90u:
				if (FightLogicFlagParams_ == CommonFields.DefaultInts)
				{
					FightLogicFlagParams_ = CommonFields.TempInts;
					FightLogicFlagParams_.AddEntriesFrom(p1, _repeated_FightLogicFlagParams_codec);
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
					FightLogicFlagParams_.AddEntriesFrom(p1, _repeated_FightLogicFlagParams_codec);
				}
				break;
			case 96u:
			case 98u:
				if (AttachChildBuffs_ == CommonFields.DefaultInts)
				{
					AttachChildBuffs_ = CommonFields.TempInts;
					AttachChildBuffs_.AddEntriesFrom(p1, _repeated_AttachChildBuffs_codec);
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
					AttachChildBuffs_.AddEntriesFrom(p1, _repeated_AttachChildBuffs_codec);
				}
				break;
			case 104u:
				IgnoreDead = p1.ReadBool();
				break;
			case 112u:
				GroundBufID = p1.ReadInt32();
				break;
			case 120u:
				GroundBufGenerateRule = p1.ReadBool();
				break;
			case 128u:
				ReplaceRule_ = (ReplaceRule)p1.ReadEnum();
				break;
			case 136u:
				SubType = p1.ReadInt32();
				break;
			case 144u:
				Priority = p1.ReadInt32();
				break;
			case 152u:
				NextRankBuffId = p1.ReadInt32();
				break;
			case 160u:
				OverlapMax = p1.ReadInt32();
				break;
			case 168u:
				LevelMax = p1.ReadInt32();
				break;
			case 176u:
				LevelPropertiesMulti = p1.ReadInt32();
				break;
			case 184u:
			case 186u:
				if (Categories_ == CommonFields.DefaultBufCategorys)
				{
					Categories_ = CommonFields.TempBufCategorys;
					Categories_.AddEntriesFrom(p1, _repeated_Categories_codec);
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
					Categories_.AddEntriesFrom(p1, _repeated_Categories_codec);
				}
				break;
			case 192u:
				OtherBuffFlag = p1.ReadBool();
				break;
			case 200u:
				CanBeDispersed = p1.ReadBool();
				break;
			case 208u:
				CanSteal = p1.ReadBool();
				break;
			case 216u:
				CanSpread = p1.ReadBool();
				break;
			case 224u:
				CanBeDisableByNoSensation = p1.ReadBool();
				break;
			case 232u:
				CanBePreventDisperse = p1.ReadBool();
				break;
			case 240u:
				DetachPeriod_ = (BufDetachPeriod)p1.ReadEnum();
				break;
			case 248u:
				DetachAction_ = (BufLifeReachAction)p1.ReadEnum();
				break;
			case 256u:
			case 258u:
				if (DetachActionParam_ == CommonFields.DefaultInts)
				{
					DetachActionParam_ = CommonFields.TempInts;
					DetachActionParam_.AddEntriesFrom(p1, _repeated_DetachActionParam_codec);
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
					DetachActionParam_.AddEntriesFrom(p1, _repeated_DetachActionParam_codec);
				}
				break;
			case 264u:
				AllDetachAction_ = (BufLifeReachAction)p1.ReadEnum();
				break;
			case 272u:
			case 274u:
				if (AllDetachActionParam_ == CommonFields.DefaultInts)
				{
					AllDetachActionParam_ = CommonFields.TempInts;
					AllDetachActionParam_.AddEntriesFrom(p1, _repeated_AllDetachActionParam_codec);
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
					AllDetachActionParam_.AddEntriesFrom(p1, _repeated_AllDetachActionParam_codec);
				}
				break;
			case 280u:
				TrigerCD = p1.ReadInt32();
				break;
			case 288u:
				TriggerTimes = p1.ReadInt32();
				break;
			case 296u:
				TriggerTimesMaxEachTurn = p1.ReadInt32();
				break;
			case 304u:
				TriggerTimesMaxEachAction = p1.ReadInt32();
				break;
			case 312u:
				TriggerNextTurn = p1.ReadBool();
				break;
			case 320u:
				AddEffect = p1.ReadInt32();
				break;
			case 328u:
				LoopEffect = p1.ReadInt32();
				break;
			case 336u:
				RemoveEffect = p1.ReadInt32();
				break;
			case 344u:
				ChainEffect = p1.ReadInt32();
				break;
			case 352u:
			case 354u:
				if (LevelLoopEffectList_ == CommonFields.DefaultInts)
				{
					LevelLoopEffectList_ = CommonFields.TempInts;
					LevelLoopEffectList_.AddEntriesFrom(p1, _repeated_LevelLoopEffectList_codec);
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
					LevelLoopEffectList_.AddEntriesFrom(p1, _repeated_LevelLoopEffectList_codec);
				}
				break;
			case 362u:
				AddSound = string.Intern(p1.ReadString());
				break;
			case 370u:
				RemoveSound = string.Intern(p1.ReadString());
				break;
			case 376u:
				DisplayEffectInShow = p1.ReadBool();
				break;
			case 384u:
				TriggerBehaviorId = p1.ReadInt32();
				break;
			case 392u:
				TriggerBehaviorType_ = (TriggerBehaviorType)p1.ReadEnum();
				break;
			case 400u:
				SkillPipeline = p1.ReadBool();
				break;
			case 408u:
				Visible_ = (BuffShowType)p1.ReadEnum();
				break;
			case 416u:
				IconBackgroundType_ = (IconBackgroundType)p1.ReadEnum();
				break;
			case 426u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 432u:
				CanDetachByInnerSkillHealOrDamageByTriggerTimes = p1.ReadBool();
				break;
			case 440u:
				IsBatchAttachBuf = p1.ReadInt32();
				break;
			case 448u:
			case 450u:
				if (IgnoreTargetCategories_ == CommonFields.DefaultBufCategorys)
				{
					IgnoreTargetCategories_ = CommonFields.TempBufCategorys;
					IgnoreTargetCategories_.AddEntriesFrom(p1, _repeated_IgnoreTargetCategories_codec);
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
					IgnoreTargetCategories_.AddEntriesFrom(p1, _repeated_IgnoreTargetCategories_codec);
				}
				break;
			case 458u:
				NameDescStrKey = string.Intern(p1.ReadString());
				break;
			case 466u:
				BuffDescStrKey = string.Intern(p1.ReadString());
				break;
			case 474u:
				BuffDynamicDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
