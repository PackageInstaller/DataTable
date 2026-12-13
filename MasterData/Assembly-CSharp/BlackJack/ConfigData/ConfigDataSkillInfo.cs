using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillInfo : IMessage<ConfigDataSkillInfo>, IMessage, IEquatable<ConfigDataSkillInfo>, IDeepCloneable<ConfigDataSkillInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public BitArray PropIdFlags;

	public List<int> GridSelectParam = new List<int>();

	public List<int> CastTargetFilterParam = new List<int>();

	private static readonly MessageParser<ConfigDataSkillInfo> _parser = new MessageParser<ConfigDataSkillInfo>(() => new ConfigDataSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int IsCommonSkillFieldNumber = 4;

	private bool IsCommonSkill_;

	public const int CanBeATrigerSrcFieldNumber = 5;

	private bool CanBeATrigerSrc_;

	public const int IgnoreBanFieldNumber = 6;

	private bool IgnoreBan_;

	public const int IsCastOnDeadFieldNumber = 7;

	private bool IsCastOnDead_;

	public const int SkillFuncTypeFieldNumber = 8;

	private SkillFuncType SkillFuncType_;

	public const int FuncParamsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_FuncParams_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> FuncParams_ = CommonFields.DefaultInts;

	public const int SkillDamageTypeFieldNumber = 10;

	private SkillDamageType SkillDamageType_;

	public const int AngerSlotFieldNumber = 11;

	private int AngerSlot_;

	public const int SkillSwapFieldNumber = 12;

	private int SkillSwap_;

	public const int SkillSwapListFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_SkillSwapList_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> SkillSwapList_ = CommonFields.DefaultInts;

	public const int BloodCostByHpMaxFieldNumber = 14;

	private int BloodCostByHpMax_;

	public const int BloodCostFieldNumber = 15;

	private int BloodCost_;

	public const int DefendSubSrcFieldNumber = 16;

	private int DefendSubSrc_;

	public const int DefendSubConvertRatioFieldNumber = 17;

	private int DefendSubConvertRatio_;

	public const int ActorSignFieldNumber = 18;

	private ActorSign ActorSign_;

	public const int PropertiesListFieldNumber = 19;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(154u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int TriggerBuf4SelfBeforeCastSkillFieldNumber = 20;

	private int TriggerBuf4SelfBeforeCastSkill_;

	public const int BufIds4SelfBeforeCastSkillAndBuffTriggerFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_BufIds4SelfBeforeCastSkillAndBuffTrigger_codec = FieldCodec.ForInt32(170u);

	private RepeatedField<int> BufIds4SelfBeforeCastSkillAndBuffTrigger_ = CommonFields.DefaultInts;

	public const int BufIds4TargetBeforeCastSkillAndBuffTriggerFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_BufIds4TargetBeforeCastSkillAndBuffTrigger_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> BufIds4TargetBeforeCastSkillAndBuffTrigger_ = CommonFields.DefaultInts;

	public const int BufIds4SelfBeforeCastSkillFieldNumber = 23;

	private static readonly FieldCodec<int> _repeated_BufIds4SelfBeforeCastSkill_codec = FieldCodec.ForInt32(186u);

	private RepeatedField<int> BufIds4SelfBeforeCastSkill_ = CommonFields.DefaultInts;

	public const int BufIds4TargetBeforeCastSkillFieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_BufIds4TargetBeforeCastSkill_codec = FieldCodec.ForInt32(194u);

	private RepeatedField<int> BufIds4TargetBeforeCastSkill_ = CommonFields.DefaultInts;

	public const int BufIds4SelfAfterCastSkillFieldNumber = 25;

	private static readonly FieldCodec<int> _repeated_BufIds4SelfAfterCastSkill_codec = FieldCodec.ForInt32(202u);

	private RepeatedField<int> BufIds4SelfAfterCastSkill_ = CommonFields.DefaultInts;

	public const int BufIds4TargetAfterCastSkillFieldNumber = 26;

	private static readonly FieldCodec<int> _repeated_BufIds4TargetAfterCastSkill_codec = FieldCodec.ForInt32(210u);

	private RepeatedField<int> BufIds4TargetAfterCastSkill_ = CommonFields.DefaultInts;

	public const int TriggerBuf4SelfAfterCastSkillFieldNumber = 27;

	private int TriggerBuf4SelfAfterCastSkill_;

	public const int BufIds4SelfAfterCastSkillAfterMoveFieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_BufIds4SelfAfterCastSkillAfterMove_codec = FieldCodec.ForInt32(226u);

	private RepeatedField<int> BufIds4SelfAfterCastSkillAfterMove_ = CommonFields.DefaultInts;

	public const int GridSelectFormTypeFieldNumber = 29;

	private SkillFormType GridSelectFormType_;

	public const int GridSelectCondFieldNumber = 30;

	private static readonly FieldCodec<SkillTargetGridSelectCondType> _repeated_GridSelectCond_codec = FieldCodec.ForEnum(242u, (SkillTargetGridSelectCondType result) => (int)result, (int result) => (SkillTargetGridSelectCondType)result);

	private RepeatedField<SkillTargetGridSelectCondType> GridSelectCond_ = CommonFields.DefaultSkillTargetGridSelectCondTypes;

	public const int GridSelectBufCategoryFilterFieldNumber = 31;

	private static readonly FieldCodec<BufCategoryFilter> _repeated_GridSelectBufCategoryFilter_codec = FieldCodec.ForMessage(250u, BufCategoryFilter.Parser);

	private RepeatedField<BufCategoryFilter> GridSelectBufCategoryFilter_ = CommonFields.DefaultBufCategoryFilters;

	public const int CanSelectFacilitieFieldNumber = 32;

	private bool CanSelectFacilitie_;

	public const int CanTriggerSelectFacilitieFieldNumber = 33;

	private bool CanTriggerSelectFacilitie_;

	public const int GridSelectFormType2FieldNumber = 34;

	private SkillFormType GridSelectFormType2_;

	public const int GridSelectCond2FieldNumber = 35;

	private static readonly FieldCodec<SkillTargetGridSelectCondType> _repeated_GridSelectCond2_codec = FieldCodec.ForEnum(282u, (SkillTargetGridSelectCondType result) => (int)result, (int result) => (SkillTargetGridSelectCondType)result);

	private RepeatedField<SkillTargetGridSelectCondType> GridSelectCond2_ = CommonFields.DefaultSkillTargetGridSelectCondTypes;

	public const int CastAreaFormTypeFieldNumber = 36;

	private SkillFormType CastAreaFormType_;

	public const int CastTargetFilterTypeFieldNumber = 37;

	private SkillCastTargetFilterType CastTargetFilterType_;

	public const int CanTargetFacilitieFieldNumber = 38;

	private bool CanTargetFacilitie_;

	public const int SkillTargetMaxFieldNumber = 39;

	private int SkillTargetMax_;

	public const int DeadTypeFieldNumber = 40;

	private DeadType DeadType_;

	public const int DisperseBufCategorySetIdFieldNumber = 41;

	private int DisperseBufCategorySetId_;

	public const int DisperseBufCountFieldNumber = 42;

	private int DisperseBufCount_;

	public const int DisperseTargetMaxFieldNumber = 43;

	private int DisperseTargetMax_;

	public const int DisperseAheadFieldNumber = 44;

	private bool DisperseAhead_;

	public const int DisplaceMoveTypeFieldNumber = 45;

	private DisplaceMoveType DisplaceMoveType_;

	public const int PassiveMoveFieldNumber = 46;

	private PassiveMoveType PassiveMove_;

	public const int PassiveMoveValueFieldNumber = 47;

	private int PassiveMoveValue_;

	public const int AttachBufIdWhenBlockByPassiveMoveFieldNumber = 48;

	private int AttachBufIdWhenBlockByPassiveMove_;

	public const int PositiveMoveFieldNumber = 49;

	private PositveMoveType PositiveMove_;

	public const int PositiveMoveValueFieldNumber = 50;

	private int PositiveMoveValue_;

	public const int AttachBufIdWhenPassiveMoveResistFieldNumber = 51;

	private int AttachBufIdWhenPassiveMoveResist_;

	public const int CastWeightFieldNumber = 52;

	private int CastWeight_;

	public const int AISkillCastTypeFieldNumber = 53;

	private AISkillCastType AISkillCastType_;

	public const int AITargetFlagFieldNumber = 54;

	private AITargetFlag AITargetFlag_;

	public const int DialogBeforCastFieldNumber = 55;

	private int DialogBeforCast_;

	public const int AnnounceFlagFieldNumber = 56;

	private int AnnounceFlag_;

	public const int IsFadeCameraFieldNumber = 57;

	private int IsFadeCamera_;

	public const int CameraFocusTypeFieldNumber = 58;

	private CameraFocusType CameraFocusType_;

	public const int NormalAttackBehaviorIdsFieldNumber = 59;

	private static readonly FieldCodec<int> _repeated_NormalAttackBehaviorIds_codec = FieldCodec.ForInt32(474u);

	private RepeatedField<int> NormalAttackBehaviorIds_ = CommonFields.DefaultInts;

	public const int FightBackBehaviorIdsFieldNumber = 60;

	private static readonly FieldCodec<int> _repeated_FightBackBehaviorIds_codec = FieldCodec.ForInt32(482u);

	private RepeatedField<int> FightBackBehaviorIds_ = CommonFields.DefaultInts;

	public const int DoubleHitBehaviorIdsFieldNumber = 61;

	private static readonly FieldCodec<int> _repeated_DoubleHitBehaviorIds_codec = FieldCodec.ForInt32(490u);

	private RepeatedField<int> DoubleHitBehaviorIds_ = CommonFields.DefaultInts;

	public const int ChasingStrikeBehaviorIdsFieldNumber = 62;

	private static readonly FieldCodec<int> _repeated_ChasingStrikeBehaviorIds_codec = FieldCodec.ForInt32(498u);

	private RepeatedField<int> ChasingStrikeBehaviorIds_ = CommonFields.DefaultInts;

	public const int CastSkillBehaviorIdsFieldNumber = 63;

	private static readonly FieldCodec<int> _repeated_CastSkillBehaviorIds_codec = FieldCodec.ForInt32(506u);

	private RepeatedField<int> CastSkillBehaviorIds_ = CommonFields.DefaultInts;

	public const int OnHitRestrainEffectFieldNumber = 64;

	private int OnHitRestrainEffect_;

	public const int OnHitDefenseEffectFieldNumber = 65;

	private int OnHitDefenseEffect_;

	public const int QuickFightAttkEffectFieldNumber = 66;

	private int QuickFightAttkEffect_;

	public const int PredictTargetLockTypeFieldNumber = 67;

	private int PredictTargetLockType_;

	public const int PredictTurnCountFieldNumber = 68;

	private int PredictTurnCount_;

	public const int IsCanBreakPredictFieldNumber = 69;

	private bool IsCanBreakPredict_;

	public const int ContinueAfterBreakPredictFieldNumber = 70;

	private int ContinueAfterBreakPredict_;

	public const int IsPredictVisiableFieldNumber = 71;

	private bool IsPredictVisiable_;

	public const int IsDisplayOnUIFieldNumber = 72;

	private bool IsDisplayOnUI_;

	public const int IconFieldNumber = 73;

	private string Icon_ = "";

	public const int DimIconFieldNumber = 74;

	private string DimIcon_ = "";

	public const int SkillEffectTypeFieldNumber = 75;

	private SkillEffectType SkillEffectType_;

	public const int SkillEffectType2FieldNumber = 76;

	private SkillEffectType SkillEffectType2_;

	public const int BufIdsFieldNumber = 77;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(618u);

	private RepeatedField<int> BufIds_ = CommonFields.DefaultInts;

	public const int SkillCDFieldNumber = 78;

	private int SkillCD_;

	public const int SkillPointsCostFieldNumber = 79;

	private int SkillPointsCost_;

	public const int SkillFlagFieldNumber = 80;

	private int SkillFlag_;

	public const int SkillGroupSetFieldNumber = 81;

	private int SkillGroupSet_;

	public const int GroundBufIDFieldNumber = 82;

	private int GroundBufID_;

	public const int GroundBufGenerateRuleFieldNumber = 83;

	private bool GroundBufGenerateRule_;

	public const int GroundBufConvertFieldNumber = 84;

	private int GroundBufConvert_;

	public const int FacilitieIDFieldNumber = 85;

	private int FacilitieID_;

	public const int WeatherBufIDFieldNumber = 86;

	private int WeatherBufID_;

	public const int BattlePowerFieldNumber = 87;

	private int BattlePower_;

	public const int ImmediatelyCastFieldNumber = 88;

	private bool ImmediatelyCast_;

	public const int IsUseMasterPropertyCacheFieldNumber = 89;

	private bool IsUseMasterPropertyCache_;

	public const int HideAngrySlotFieldNumber = 90;

	private bool HideAngrySlot_;

	public const int ShowAllHpPercentInSkillSelectTargetFieldNumber = 91;

	private int ShowAllHpPercentInSkillSelectTarget_;

	public const int DisableTransferPassiveMoveOrTeleportAfterCaskSkillFieldNumber = 92;

	private int DisableTransferPassiveMoveOrTeleportAfterCaskSkill_;

	public const int SkillTypeDescStrKeyFieldNumber = 93;

	private string SkillTypeDescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 94;

	private string NameStrKey_ = "";

	public const int AnotherNameStrKeyFieldNumber = 95;

	private string AnotherNameStrKey_ = "";

	public const int SkillDescStrKeyFieldNumber = 96;

	private string SkillDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCommonSkill
	{
		get
		{
			return IsCommonSkill_;
		}
		set
		{
			IsCommonSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanBeATrigerSrc
	{
		get
		{
			return CanBeATrigerSrc_;
		}
		set
		{
			CanBeATrigerSrc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IgnoreBan
	{
		get
		{
			return IgnoreBan_;
		}
		set
		{
			IgnoreBan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCastOnDead
	{
		get
		{
			return IsCastOnDead_;
		}
		set
		{
			IsCastOnDead_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SkillFuncType SkillFuncType
	{
		get
		{
			return SkillFuncType_;
		}
		set
		{
			SkillFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FuncParams => FuncParams_;

	[DebuggerNonUserCode]
	public SkillDamageType SkillDamageType
	{
		get
		{
			return SkillDamageType_;
		}
		set
		{
			SkillDamageType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AngerSlot
	{
		get
		{
			return AngerSlot_;
		}
		set
		{
			AngerSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillSwap
	{
		get
		{
			return SkillSwap_;
		}
		set
		{
			SkillSwap_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SkillSwapList => SkillSwapList_;

	[DebuggerNonUserCode]
	public int BloodCostByHpMax
	{
		get
		{
			return BloodCostByHpMax_;
		}
		set
		{
			BloodCostByHpMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BloodCost
	{
		get
		{
			return BloodCost_;
		}
		set
		{
			BloodCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendSubSrc
	{
		get
		{
			return DefendSubSrc_;
		}
		set
		{
			DefendSubSrc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendSubConvertRatio
	{
		get
		{
			return DefendSubConvertRatio_;
		}
		set
		{
			DefendSubConvertRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public int TriggerBuf4SelfBeforeCastSkill
	{
		get
		{
			return TriggerBuf4SelfBeforeCastSkill_;
		}
		set
		{
			TriggerBuf4SelfBeforeCastSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4SelfBeforeCastSkillAndBuffTrigger => BufIds4SelfBeforeCastSkillAndBuffTrigger_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4TargetBeforeCastSkillAndBuffTrigger => BufIds4TargetBeforeCastSkillAndBuffTrigger_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4SelfBeforeCastSkill => BufIds4SelfBeforeCastSkill_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4TargetBeforeCastSkill => BufIds4TargetBeforeCastSkill_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4SelfAfterCastSkill => BufIds4SelfAfterCastSkill_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4TargetAfterCastSkill => BufIds4TargetAfterCastSkill_;

	[DebuggerNonUserCode]
	public int TriggerBuf4SelfAfterCastSkill
	{
		get
		{
			return TriggerBuf4SelfAfterCastSkill_;
		}
		set
		{
			TriggerBuf4SelfAfterCastSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds4SelfAfterCastSkillAfterMove => BufIds4SelfAfterCastSkillAfterMove_;

	[DebuggerNonUserCode]
	public SkillFormType GridSelectFormType
	{
		get
		{
			return GridSelectFormType_;
		}
		set
		{
			GridSelectFormType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SkillTargetGridSelectCondType> GridSelectCond => GridSelectCond_;

	[DebuggerNonUserCode]
	public RepeatedField<BufCategoryFilter> GridSelectBufCategoryFilter => GridSelectBufCategoryFilter_;

	[DebuggerNonUserCode]
	public bool CanSelectFacilitie
	{
		get
		{
			return CanSelectFacilitie_;
		}
		set
		{
			CanSelectFacilitie_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanTriggerSelectFacilitie
	{
		get
		{
			return CanTriggerSelectFacilitie_;
		}
		set
		{
			CanTriggerSelectFacilitie_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SkillFormType GridSelectFormType2
	{
		get
		{
			return GridSelectFormType2_;
		}
		set
		{
			GridSelectFormType2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SkillTargetGridSelectCondType> GridSelectCond2 => GridSelectCond2_;

	[DebuggerNonUserCode]
	public SkillFormType CastAreaFormType
	{
		get
		{
			return CastAreaFormType_;
		}
		set
		{
			CastAreaFormType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SkillCastTargetFilterType CastTargetFilterType
	{
		get
		{
			return CastTargetFilterType_;
		}
		set
		{
			CastTargetFilterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanTargetFacilitie
	{
		get
		{
			return CanTargetFacilitie_;
		}
		set
		{
			CanTargetFacilitie_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillTargetMax
	{
		get
		{
			return SkillTargetMax_;
		}
		set
		{
			SkillTargetMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DeadType DeadType
	{
		get
		{
			return DeadType_;
		}
		set
		{
			DeadType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisperseBufCategorySetId
	{
		get
		{
			return DisperseBufCategorySetId_;
		}
		set
		{
			DisperseBufCategorySetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisperseBufCount
	{
		get
		{
			return DisperseBufCount_;
		}
		set
		{
			DisperseBufCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisperseTargetMax
	{
		get
		{
			return DisperseTargetMax_;
		}
		set
		{
			DisperseTargetMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DisperseAhead
	{
		get
		{
			return DisperseAhead_;
		}
		set
		{
			DisperseAhead_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DisplaceMoveType DisplaceMoveType
	{
		get
		{
			return DisplaceMoveType_;
		}
		set
		{
			DisplaceMoveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PassiveMoveType PassiveMove
	{
		get
		{
			return PassiveMove_;
		}
		set
		{
			PassiveMove_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PassiveMoveValue
	{
		get
		{
			return PassiveMoveValue_;
		}
		set
		{
			PassiveMoveValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttachBufIdWhenBlockByPassiveMove
	{
		get
		{
			return AttachBufIdWhenBlockByPassiveMove_;
		}
		set
		{
			AttachBufIdWhenBlockByPassiveMove_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PositveMoveType PositiveMove
	{
		get
		{
			return PositiveMove_;
		}
		set
		{
			PositiveMove_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PositiveMoveValue
	{
		get
		{
			return PositiveMoveValue_;
		}
		set
		{
			PositiveMoveValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttachBufIdWhenPassiveMoveResist
	{
		get
		{
			return AttachBufIdWhenPassiveMoveResist_;
		}
		set
		{
			AttachBufIdWhenPassiveMoveResist_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CastWeight
	{
		get
		{
			return CastWeight_;
		}
		set
		{
			CastWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AISkillCastType AISkillCastType
	{
		get
		{
			return AISkillCastType_;
		}
		set
		{
			AISkillCastType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AITargetFlag AITargetFlag
	{
		get
		{
			return AITargetFlag_;
		}
		set
		{
			AITargetFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforCast
	{
		get
		{
			return DialogBeforCast_;
		}
		set
		{
			DialogBeforCast_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AnnounceFlag
	{
		get
		{
			return AnnounceFlag_;
		}
		set
		{
			AnnounceFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsFadeCamera
	{
		get
		{
			return IsFadeCamera_;
		}
		set
		{
			IsFadeCamera_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CameraFocusType CameraFocusType
	{
		get
		{
			return CameraFocusType_;
		}
		set
		{
			CameraFocusType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NormalAttackBehaviorIds => NormalAttackBehaviorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FightBackBehaviorIds => FightBackBehaviorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DoubleHitBehaviorIds => DoubleHitBehaviorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ChasingStrikeBehaviorIds => ChasingStrikeBehaviorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CastSkillBehaviorIds => CastSkillBehaviorIds_;

	[DebuggerNonUserCode]
	public int OnHitRestrainEffect
	{
		get
		{
			return OnHitRestrainEffect_;
		}
		set
		{
			OnHitRestrainEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OnHitDefenseEffect
	{
		get
		{
			return OnHitDefenseEffect_;
		}
		set
		{
			OnHitDefenseEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int QuickFightAttkEffect
	{
		get
		{
			return QuickFightAttkEffect_;
		}
		set
		{
			QuickFightAttkEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PredictTargetLockType
	{
		get
		{
			return PredictTargetLockType_;
		}
		set
		{
			PredictTargetLockType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PredictTurnCount
	{
		get
		{
			return PredictTurnCount_;
		}
		set
		{
			PredictTurnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCanBreakPredict
	{
		get
		{
			return IsCanBreakPredict_;
		}
		set
		{
			IsCanBreakPredict_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ContinueAfterBreakPredict
	{
		get
		{
			return ContinueAfterBreakPredict_;
		}
		set
		{
			ContinueAfterBreakPredict_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsPredictVisiable
	{
		get
		{
			return IsPredictVisiable_;
		}
		set
		{
			IsPredictVisiable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDisplayOnUI
	{
		get
		{
			return IsDisplayOnUI_;
		}
		set
		{
			IsDisplayOnUI_ = value;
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
	public string DimIcon
	{
		get
		{
			return DimIcon_;
		}
		set
		{
			DimIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SkillEffectType SkillEffectType
	{
		get
		{
			return SkillEffectType_;
		}
		set
		{
			SkillEffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SkillEffectType SkillEffectType2
	{
		get
		{
			return SkillEffectType2_;
		}
		set
		{
			SkillEffectType2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public int SkillCD
	{
		get
		{
			return SkillCD_;
		}
		set
		{
			SkillCD_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillPointsCost
	{
		get
		{
			return SkillPointsCost_;
		}
		set
		{
			SkillPointsCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillFlag
	{
		get
		{
			return SkillFlag_;
		}
		set
		{
			SkillFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillGroupSet
	{
		get
		{
			return SkillGroupSet_;
		}
		set
		{
			SkillGroupSet_ = value;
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
	public int GroundBufConvert
	{
		get
		{
			return GroundBufConvert_;
		}
		set
		{
			GroundBufConvert_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FacilitieID
	{
		get
		{
			return FacilitieID_;
		}
		set
		{
			FacilitieID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeatherBufID
	{
		get
		{
			return WeatherBufID_;
		}
		set
		{
			WeatherBufID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ImmediatelyCast
	{
		get
		{
			return ImmediatelyCast_;
		}
		set
		{
			ImmediatelyCast_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsUseMasterPropertyCache
	{
		get
		{
			return IsUseMasterPropertyCache_;
		}
		set
		{
			IsUseMasterPropertyCache_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HideAngrySlot
	{
		get
		{
			return HideAngrySlot_;
		}
		set
		{
			HideAngrySlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowAllHpPercentInSkillSelectTarget
	{
		get
		{
			return ShowAllHpPercentInSkillSelectTarget_;
		}
		set
		{
			ShowAllHpPercentInSkillSelectTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisableTransferPassiveMoveOrTeleportAfterCaskSkill
	{
		get
		{
			return DisableTransferPassiveMoveOrTeleportAfterCaskSkill_;
		}
		set
		{
			DisableTransferPassiveMoveOrTeleportAfterCaskSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SkillTypeDescStrKey
	{
		get
		{
			return SkillTypeDescStrKey_;
		}
		set
		{
			SkillTypeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillTypeDesc => ConfigDataUtils._0024MGb(SkillTypeDescStrKey);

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
	public string AnotherNameStrKey
	{
		get
		{
			return AnotherNameStrKey_;
		}
		set
		{
			AnotherNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AnotherName => ConfigDataUtils._0024MGb(AnotherNameStrKey);

	[DebuggerNonUserCode]
	public string SkillDescStrKey
	{
		get
		{
			return SkillDescStrKey_;
		}
		set
		{
			SkillDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillDesc => ConfigDataUtils._0024MGb(SkillDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillInfo(ConfigDataSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		IsCommonSkill_ = _1.IsCommonSkill_;
		CanBeATrigerSrc_ = _1.CanBeATrigerSrc_;
		IgnoreBan_ = _1.IgnoreBan_;
		IsCastOnDead_ = _1.IsCastOnDead_;
		SkillFuncType_ = _1.SkillFuncType_;
		FuncParams_ = _1.FuncParams_.Clone();
		SkillDamageType_ = _1.SkillDamageType_;
		AngerSlot_ = _1.AngerSlot_;
		SkillSwap_ = _1.SkillSwap_;
		SkillSwapList_ = _1.SkillSwapList_.Clone();
		BloodCostByHpMax_ = _1.BloodCostByHpMax_;
		BloodCost_ = _1.BloodCost_;
		DefendSubSrc_ = _1.DefendSubSrc_;
		DefendSubConvertRatio_ = _1.DefendSubConvertRatio_;
		ActorSign_ = _1.ActorSign_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		TriggerBuf4SelfBeforeCastSkill_ = _1.TriggerBuf4SelfBeforeCastSkill_;
		BufIds4SelfBeforeCastSkillAndBuffTrigger_ = _1.BufIds4SelfBeforeCastSkillAndBuffTrigger_.Clone();
		BufIds4TargetBeforeCastSkillAndBuffTrigger_ = _1.BufIds4TargetBeforeCastSkillAndBuffTrigger_.Clone();
		BufIds4SelfBeforeCastSkill_ = _1.BufIds4SelfBeforeCastSkill_.Clone();
		BufIds4TargetBeforeCastSkill_ = _1.BufIds4TargetBeforeCastSkill_.Clone();
		BufIds4SelfAfterCastSkill_ = _1.BufIds4SelfAfterCastSkill_.Clone();
		BufIds4TargetAfterCastSkill_ = _1.BufIds4TargetAfterCastSkill_.Clone();
		TriggerBuf4SelfAfterCastSkill_ = _1.TriggerBuf4SelfAfterCastSkill_;
		BufIds4SelfAfterCastSkillAfterMove_ = _1.BufIds4SelfAfterCastSkillAfterMove_.Clone();
		GridSelectFormType_ = _1.GridSelectFormType_;
		GridSelectCond_ = _1.GridSelectCond_.Clone();
		GridSelectBufCategoryFilter_ = _1.GridSelectBufCategoryFilter_.Clone();
		CanSelectFacilitie_ = _1.CanSelectFacilitie_;
		CanTriggerSelectFacilitie_ = _1.CanTriggerSelectFacilitie_;
		GridSelectFormType2_ = _1.GridSelectFormType2_;
		GridSelectCond2_ = _1.GridSelectCond2_.Clone();
		CastAreaFormType_ = _1.CastAreaFormType_;
		CastTargetFilterType_ = _1.CastTargetFilterType_;
		CanTargetFacilitie_ = _1.CanTargetFacilitie_;
		SkillTargetMax_ = _1.SkillTargetMax_;
		DeadType_ = _1.DeadType_;
		DisperseBufCategorySetId_ = _1.DisperseBufCategorySetId_;
		DisperseBufCount_ = _1.DisperseBufCount_;
		DisperseTargetMax_ = _1.DisperseTargetMax_;
		DisperseAhead_ = _1.DisperseAhead_;
		DisplaceMoveType_ = _1.DisplaceMoveType_;
		PassiveMove_ = _1.PassiveMove_;
		PassiveMoveValue_ = _1.PassiveMoveValue_;
		AttachBufIdWhenBlockByPassiveMove_ = _1.AttachBufIdWhenBlockByPassiveMove_;
		PositiveMove_ = _1.PositiveMove_;
		PositiveMoveValue_ = _1.PositiveMoveValue_;
		AttachBufIdWhenPassiveMoveResist_ = _1.AttachBufIdWhenPassiveMoveResist_;
		CastWeight_ = _1.CastWeight_;
		AISkillCastType_ = _1.AISkillCastType_;
		AITargetFlag_ = _1.AITargetFlag_;
		DialogBeforCast_ = _1.DialogBeforCast_;
		AnnounceFlag_ = _1.AnnounceFlag_;
		IsFadeCamera_ = _1.IsFadeCamera_;
		CameraFocusType_ = _1.CameraFocusType_;
		NormalAttackBehaviorIds_ = _1.NormalAttackBehaviorIds_.Clone();
		FightBackBehaviorIds_ = _1.FightBackBehaviorIds_.Clone();
		DoubleHitBehaviorIds_ = _1.DoubleHitBehaviorIds_.Clone();
		ChasingStrikeBehaviorIds_ = _1.ChasingStrikeBehaviorIds_.Clone();
		CastSkillBehaviorIds_ = _1.CastSkillBehaviorIds_.Clone();
		OnHitRestrainEffect_ = _1.OnHitRestrainEffect_;
		OnHitDefenseEffect_ = _1.OnHitDefenseEffect_;
		QuickFightAttkEffect_ = _1.QuickFightAttkEffect_;
		PredictTargetLockType_ = _1.PredictTargetLockType_;
		PredictTurnCount_ = _1.PredictTurnCount_;
		IsCanBreakPredict_ = _1.IsCanBreakPredict_;
		ContinueAfterBreakPredict_ = _1.ContinueAfterBreakPredict_;
		IsPredictVisiable_ = _1.IsPredictVisiable_;
		IsDisplayOnUI_ = _1.IsDisplayOnUI_;
		Icon_ = _1.Icon_;
		DimIcon_ = _1.DimIcon_;
		SkillEffectType_ = _1.SkillEffectType_;
		SkillEffectType2_ = _1.SkillEffectType2_;
		BufIds_ = _1.BufIds_.Clone();
		SkillCD_ = _1.SkillCD_;
		SkillPointsCost_ = _1.SkillPointsCost_;
		SkillFlag_ = _1.SkillFlag_;
		SkillGroupSet_ = _1.SkillGroupSet_;
		GroundBufID_ = _1.GroundBufID_;
		GroundBufGenerateRule_ = _1.GroundBufGenerateRule_;
		GroundBufConvert_ = _1.GroundBufConvert_;
		FacilitieID_ = _1.FacilitieID_;
		WeatherBufID_ = _1.WeatherBufID_;
		BattlePower_ = _1.BattlePower_;
		ImmediatelyCast_ = _1.ImmediatelyCast_;
		IsUseMasterPropertyCache_ = _1.IsUseMasterPropertyCache_;
		HideAngrySlot_ = _1.HideAngrySlot_;
		ShowAllHpPercentInSkillSelectTarget_ = _1.ShowAllHpPercentInSkillSelectTarget_;
		DisableTransferPassiveMoveOrTeleportAfterCaskSkill_ = _1.DisableTransferPassiveMoveOrTeleportAfterCaskSkill_;
		SkillTypeDescStrKey_ = _1.SkillTypeDescStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		AnotherNameStrKey_ = _1.AnotherNameStrKey_;
		SkillDescStrKey_ = _1.SkillDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillInfo Clone()
	{
		return new ConfigDataSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (IsCommonSkill != _1.IsCommonSkill)
		{
			return false;
		}
		if (CanBeATrigerSrc != _1.CanBeATrigerSrc)
		{
			return false;
		}
		if (IgnoreBan != _1.IgnoreBan)
		{
			return false;
		}
		if (IsCastOnDead != _1.IsCastOnDead)
		{
			return false;
		}
		if (SkillFuncType != _1.SkillFuncType)
		{
			return false;
		}
		if (!FuncParams_.Equals(_1.FuncParams_))
		{
			return false;
		}
		if (SkillDamageType != _1.SkillDamageType)
		{
			return false;
		}
		if (AngerSlot != _1.AngerSlot)
		{
			return false;
		}
		if (SkillSwap != _1.SkillSwap)
		{
			return false;
		}
		if (!SkillSwapList_.Equals(_1.SkillSwapList_))
		{
			return false;
		}
		if (BloodCostByHpMax != _1.BloodCostByHpMax)
		{
			return false;
		}
		if (BloodCost != _1.BloodCost)
		{
			return false;
		}
		if (DefendSubSrc != _1.DefendSubSrc)
		{
			return false;
		}
		if (DefendSubConvertRatio != _1.DefendSubConvertRatio)
		{
			return false;
		}
		if (ActorSign != _1.ActorSign)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (TriggerBuf4SelfBeforeCastSkill != _1.TriggerBuf4SelfBeforeCastSkill)
		{
			return false;
		}
		if (!BufIds4SelfBeforeCastSkillAndBuffTrigger_.Equals(_1.BufIds4SelfBeforeCastSkillAndBuffTrigger_))
		{
			return false;
		}
		if (!BufIds4TargetBeforeCastSkillAndBuffTrigger_.Equals(_1.BufIds4TargetBeforeCastSkillAndBuffTrigger_))
		{
			return false;
		}
		if (!BufIds4SelfBeforeCastSkill_.Equals(_1.BufIds4SelfBeforeCastSkill_))
		{
			return false;
		}
		if (!BufIds4TargetBeforeCastSkill_.Equals(_1.BufIds4TargetBeforeCastSkill_))
		{
			return false;
		}
		if (!BufIds4SelfAfterCastSkill_.Equals(_1.BufIds4SelfAfterCastSkill_))
		{
			return false;
		}
		if (!BufIds4TargetAfterCastSkill_.Equals(_1.BufIds4TargetAfterCastSkill_))
		{
			return false;
		}
		if (TriggerBuf4SelfAfterCastSkill != _1.TriggerBuf4SelfAfterCastSkill)
		{
			return false;
		}
		if (!BufIds4SelfAfterCastSkillAfterMove_.Equals(_1.BufIds4SelfAfterCastSkillAfterMove_))
		{
			return false;
		}
		if (GridSelectFormType != _1.GridSelectFormType)
		{
			return false;
		}
		if (!GridSelectCond_.Equals(_1.GridSelectCond_))
		{
			return false;
		}
		if (!GridSelectBufCategoryFilter_.Equals(_1.GridSelectBufCategoryFilter_))
		{
			return false;
		}
		if (CanSelectFacilitie != _1.CanSelectFacilitie)
		{
			return false;
		}
		if (CanTriggerSelectFacilitie != _1.CanTriggerSelectFacilitie)
		{
			return false;
		}
		if (GridSelectFormType2 != _1.GridSelectFormType2)
		{
			return false;
		}
		if (!GridSelectCond2_.Equals(_1.GridSelectCond2_))
		{
			return false;
		}
		if (CastAreaFormType != _1.CastAreaFormType)
		{
			return false;
		}
		if (CastTargetFilterType != _1.CastTargetFilterType)
		{
			return false;
		}
		if (CanTargetFacilitie != _1.CanTargetFacilitie)
		{
			return false;
		}
		if (SkillTargetMax != _1.SkillTargetMax)
		{
			return false;
		}
		if (DeadType != _1.DeadType)
		{
			return false;
		}
		if (DisperseBufCategorySetId != _1.DisperseBufCategorySetId)
		{
			return false;
		}
		if (DisperseBufCount != _1.DisperseBufCount)
		{
			return false;
		}
		if (DisperseTargetMax != _1.DisperseTargetMax)
		{
			return false;
		}
		if (DisperseAhead != _1.DisperseAhead)
		{
			return false;
		}
		if (DisplaceMoveType != _1.DisplaceMoveType)
		{
			return false;
		}
		if (PassiveMove != _1.PassiveMove)
		{
			return false;
		}
		if (PassiveMoveValue != _1.PassiveMoveValue)
		{
			return false;
		}
		if (AttachBufIdWhenBlockByPassiveMove != _1.AttachBufIdWhenBlockByPassiveMove)
		{
			return false;
		}
		if (PositiveMove != _1.PositiveMove)
		{
			return false;
		}
		if (PositiveMoveValue != _1.PositiveMoveValue)
		{
			return false;
		}
		if (AttachBufIdWhenPassiveMoveResist != _1.AttachBufIdWhenPassiveMoveResist)
		{
			return false;
		}
		if (CastWeight != _1.CastWeight)
		{
			return false;
		}
		if (AISkillCastType != _1.AISkillCastType)
		{
			return false;
		}
		if (AITargetFlag != _1.AITargetFlag)
		{
			return false;
		}
		if (DialogBeforCast != _1.DialogBeforCast)
		{
			return false;
		}
		if (AnnounceFlag != _1.AnnounceFlag)
		{
			return false;
		}
		if (IsFadeCamera != _1.IsFadeCamera)
		{
			return false;
		}
		if (CameraFocusType != _1.CameraFocusType)
		{
			return false;
		}
		if (!NormalAttackBehaviorIds_.Equals(_1.NormalAttackBehaviorIds_))
		{
			return false;
		}
		if (!FightBackBehaviorIds_.Equals(_1.FightBackBehaviorIds_))
		{
			return false;
		}
		if (!DoubleHitBehaviorIds_.Equals(_1.DoubleHitBehaviorIds_))
		{
			return false;
		}
		if (!ChasingStrikeBehaviorIds_.Equals(_1.ChasingStrikeBehaviorIds_))
		{
			return false;
		}
		if (!CastSkillBehaviorIds_.Equals(_1.CastSkillBehaviorIds_))
		{
			return false;
		}
		if (OnHitRestrainEffect != _1.OnHitRestrainEffect)
		{
			return false;
		}
		if (OnHitDefenseEffect != _1.OnHitDefenseEffect)
		{
			return false;
		}
		if (QuickFightAttkEffect != _1.QuickFightAttkEffect)
		{
			return false;
		}
		if (PredictTargetLockType != _1.PredictTargetLockType)
		{
			return false;
		}
		if (PredictTurnCount != _1.PredictTurnCount)
		{
			return false;
		}
		if (IsCanBreakPredict != _1.IsCanBreakPredict)
		{
			return false;
		}
		if (ContinueAfterBreakPredict != _1.ContinueAfterBreakPredict)
		{
			return false;
		}
		if (IsPredictVisiable != _1.IsPredictVisiable)
		{
			return false;
		}
		if (IsDisplayOnUI != _1.IsDisplayOnUI)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (DimIcon != _1.DimIcon)
		{
			return false;
		}
		if (SkillEffectType != _1.SkillEffectType)
		{
			return false;
		}
		if (SkillEffectType2 != _1.SkillEffectType2)
		{
			return false;
		}
		if (!BufIds_.Equals(_1.BufIds_))
		{
			return false;
		}
		if (SkillCD != _1.SkillCD)
		{
			return false;
		}
		if (SkillPointsCost != _1.SkillPointsCost)
		{
			return false;
		}
		if (SkillFlag != _1.SkillFlag)
		{
			return false;
		}
		if (SkillGroupSet != _1.SkillGroupSet)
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
		if (GroundBufConvert != _1.GroundBufConvert)
		{
			return false;
		}
		if (FacilitieID != _1.FacilitieID)
		{
			return false;
		}
		if (WeatherBufID != _1.WeatherBufID)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (ImmediatelyCast != _1.ImmediatelyCast)
		{
			return false;
		}
		if (IsUseMasterPropertyCache != _1.IsUseMasterPropertyCache)
		{
			return false;
		}
		if (HideAngrySlot != _1.HideAngrySlot)
		{
			return false;
		}
		if (ShowAllHpPercentInSkillSelectTarget != _1.ShowAllHpPercentInSkillSelectTarget)
		{
			return false;
		}
		if (DisableTransferPassiveMoveOrTeleportAfterCaskSkill != _1.DisableTransferPassiveMoveOrTeleportAfterCaskSkill)
		{
			return false;
		}
		if (SkillTypeDescStrKey != _1.SkillTypeDescStrKey)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (AnotherNameStrKey != _1.AnotherNameStrKey)
		{
			return false;
		}
		if (SkillDescStrKey != _1.SkillDescStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (IsCommonSkill)
		{
			num ^= IsCommonSkill.GetHashCode();
		}
		if (CanBeATrigerSrc)
		{
			num ^= CanBeATrigerSrc.GetHashCode();
		}
		if (IgnoreBan)
		{
			num ^= IgnoreBan.GetHashCode();
		}
		if (IsCastOnDead)
		{
			num ^= IsCastOnDead.GetHashCode();
		}
		if (SkillFuncType != SkillFuncType.SkillFuncType_Normal)
		{
			num ^= SkillFuncType.GetHashCode();
		}
		num ^= FuncParams_.GetHashCode();
		if (SkillDamageType != SkillDamageType.SkillDamageType_None)
		{
			num ^= SkillDamageType.GetHashCode();
		}
		if (AngerSlot != 0)
		{
			num ^= AngerSlot.GetHashCode();
		}
		if (SkillSwap != 0)
		{
			num ^= SkillSwap.GetHashCode();
		}
		num ^= SkillSwapList_.GetHashCode();
		if (BloodCostByHpMax != 0)
		{
			num ^= BloodCostByHpMax.GetHashCode();
		}
		if (BloodCost != 0)
		{
			num ^= BloodCost.GetHashCode();
		}
		if (DefendSubSrc != 0)
		{
			num ^= DefendSubSrc.GetHashCode();
		}
		if (DefendSubConvertRatio != 0)
		{
			num ^= DefendSubConvertRatio.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		if (TriggerBuf4SelfBeforeCastSkill != 0)
		{
			num ^= TriggerBuf4SelfBeforeCastSkill.GetHashCode();
		}
		num ^= BufIds4SelfBeforeCastSkillAndBuffTrigger_.GetHashCode();
		num ^= BufIds4TargetBeforeCastSkillAndBuffTrigger_.GetHashCode();
		num ^= BufIds4SelfBeforeCastSkill_.GetHashCode();
		num ^= BufIds4TargetBeforeCastSkill_.GetHashCode();
		num ^= BufIds4SelfAfterCastSkill_.GetHashCode();
		num ^= BufIds4TargetAfterCastSkill_.GetHashCode();
		if (TriggerBuf4SelfAfterCastSkill != 0)
		{
			num ^= TriggerBuf4SelfAfterCastSkill.GetHashCode();
		}
		num ^= BufIds4SelfAfterCastSkillAfterMove_.GetHashCode();
		if (GridSelectFormType != SkillFormType.SkillFormType_None)
		{
			num ^= GridSelectFormType.GetHashCode();
		}
		num ^= GridSelectCond_.GetHashCode();
		num ^= GridSelectBufCategoryFilter_.GetHashCode();
		if (CanSelectFacilitie)
		{
			num ^= CanSelectFacilitie.GetHashCode();
		}
		if (CanTriggerSelectFacilitie)
		{
			num ^= CanTriggerSelectFacilitie.GetHashCode();
		}
		if (GridSelectFormType2 != SkillFormType.SkillFormType_None)
		{
			num ^= GridSelectFormType2.GetHashCode();
		}
		num ^= GridSelectCond2_.GetHashCode();
		if (CastAreaFormType != SkillFormType.SkillFormType_None)
		{
			num ^= CastAreaFormType.GetHashCode();
		}
		if (CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All)
		{
			num ^= CastTargetFilterType.GetHashCode();
		}
		if (CanTargetFacilitie)
		{
			num ^= CanTargetFacilitie.GetHashCode();
		}
		if (SkillTargetMax != 0)
		{
			num ^= SkillTargetMax.GetHashCode();
		}
		if (DeadType != DeadType.DeadType_Normal)
		{
			num ^= DeadType.GetHashCode();
		}
		if (DisperseBufCategorySetId != 0)
		{
			num ^= DisperseBufCategorySetId.GetHashCode();
		}
		if (DisperseBufCount != 0)
		{
			num ^= DisperseBufCount.GetHashCode();
		}
		if (DisperseTargetMax != 0)
		{
			num ^= DisperseTargetMax.GetHashCode();
		}
		if (DisperseAhead)
		{
			num ^= DisperseAhead.GetHashCode();
		}
		if (DisplaceMoveType != DisplaceMoveType.DisplaceMoveType_None)
		{
			num ^= DisplaceMoveType.GetHashCode();
		}
		if (PassiveMove != PassiveMoveType.PassiveMoveType_None)
		{
			num ^= PassiveMove.GetHashCode();
		}
		if (PassiveMoveValue != 0)
		{
			num ^= PassiveMoveValue.GetHashCode();
		}
		if (AttachBufIdWhenBlockByPassiveMove != 0)
		{
			num ^= AttachBufIdWhenBlockByPassiveMove.GetHashCode();
		}
		if (PositiveMove != PositveMoveType.PositveMoveType_None)
		{
			num ^= PositiveMove.GetHashCode();
		}
		if (PositiveMoveValue != 0)
		{
			num ^= PositiveMoveValue.GetHashCode();
		}
		if (AttachBufIdWhenPassiveMoveResist != 0)
		{
			num ^= AttachBufIdWhenPassiveMoveResist.GetHashCode();
		}
		if (CastWeight != 0)
		{
			num ^= CastWeight.GetHashCode();
		}
		if (AISkillCastType != AISkillCastType.AISkillCastType_Null)
		{
			num ^= AISkillCastType.GetHashCode();
		}
		if (AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			num ^= AITargetFlag.GetHashCode();
		}
		if (DialogBeforCast != 0)
		{
			num ^= DialogBeforCast.GetHashCode();
		}
		if (AnnounceFlag != 0)
		{
			num ^= AnnounceFlag.GetHashCode();
		}
		if (IsFadeCamera != 0)
		{
			num ^= IsFadeCamera.GetHashCode();
		}
		if (CameraFocusType != CameraFocusType.CameraFocusType_None)
		{
			num ^= CameraFocusType.GetHashCode();
		}
		num ^= NormalAttackBehaviorIds_.GetHashCode();
		num ^= FightBackBehaviorIds_.GetHashCode();
		num ^= DoubleHitBehaviorIds_.GetHashCode();
		num ^= ChasingStrikeBehaviorIds_.GetHashCode();
		num ^= CastSkillBehaviorIds_.GetHashCode();
		if (OnHitRestrainEffect != 0)
		{
			num ^= OnHitRestrainEffect.GetHashCode();
		}
		if (OnHitDefenseEffect != 0)
		{
			num ^= OnHitDefenseEffect.GetHashCode();
		}
		if (QuickFightAttkEffect != 0)
		{
			num ^= QuickFightAttkEffect.GetHashCode();
		}
		if (PredictTargetLockType != 0)
		{
			num ^= PredictTargetLockType.GetHashCode();
		}
		if (PredictTurnCount != 0)
		{
			num ^= PredictTurnCount.GetHashCode();
		}
		if (IsCanBreakPredict)
		{
			num ^= IsCanBreakPredict.GetHashCode();
		}
		if (ContinueAfterBreakPredict != 0)
		{
			num ^= ContinueAfterBreakPredict.GetHashCode();
		}
		if (IsPredictVisiable)
		{
			num ^= IsPredictVisiable.GetHashCode();
		}
		if (IsDisplayOnUI)
		{
			num ^= IsDisplayOnUI.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (DimIcon.Length != 0)
		{
			num ^= DimIcon.GetHashCode();
		}
		if (SkillEffectType != SkillEffectType.SkillEffectType_Damage)
		{
			num ^= SkillEffectType.GetHashCode();
		}
		if (SkillEffectType2 != SkillEffectType.SkillEffectType_Damage)
		{
			num ^= SkillEffectType2.GetHashCode();
		}
		num ^= BufIds_.GetHashCode();
		if (SkillCD != 0)
		{
			num ^= SkillCD.GetHashCode();
		}
		if (SkillPointsCost != 0)
		{
			num ^= SkillPointsCost.GetHashCode();
		}
		if (SkillFlag != 0)
		{
			num ^= SkillFlag.GetHashCode();
		}
		if (SkillGroupSet != 0)
		{
			num ^= SkillGroupSet.GetHashCode();
		}
		if (GroundBufID != 0)
		{
			num ^= GroundBufID.GetHashCode();
		}
		if (GroundBufGenerateRule)
		{
			num ^= GroundBufGenerateRule.GetHashCode();
		}
		if (GroundBufConvert != 0)
		{
			num ^= GroundBufConvert.GetHashCode();
		}
		if (FacilitieID != 0)
		{
			num ^= FacilitieID.GetHashCode();
		}
		if (WeatherBufID != 0)
		{
			num ^= WeatherBufID.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (ImmediatelyCast)
		{
			num ^= ImmediatelyCast.GetHashCode();
		}
		if (IsUseMasterPropertyCache)
		{
			num ^= IsUseMasterPropertyCache.GetHashCode();
		}
		if (HideAngrySlot)
		{
			num ^= HideAngrySlot.GetHashCode();
		}
		if (ShowAllHpPercentInSkillSelectTarget != 0)
		{
			num ^= ShowAllHpPercentInSkillSelectTarget.GetHashCode();
		}
		if (DisableTransferPassiveMoveOrTeleportAfterCaskSkill != 0)
		{
			num ^= DisableTransferPassiveMoveOrTeleportAfterCaskSkill.GetHashCode();
		}
		if (SkillTypeDescStrKey.Length != 0)
		{
			num ^= SkillTypeDescStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (AnotherNameStrKey.Length != 0)
		{
			num ^= AnotherNameStrKey.GetHashCode();
		}
		if (SkillDescStrKey.Length != 0)
		{
			num ^= SkillDescStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (IsCommonSkill)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsCommonSkill);
		}
		if (CanBeATrigerSrc)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(CanBeATrigerSrc);
		}
		if (IgnoreBan)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IgnoreBan);
		}
		if (IsCastOnDead)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsCastOnDead);
		}
		if (SkillFuncType != SkillFuncType.SkillFuncType_Normal)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)SkillFuncType);
		}
		FuncParams_.WriteTo(_1, _repeated_FuncParams_codec);
		if (SkillDamageType != SkillDamageType.SkillDamageType_None)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)SkillDamageType);
		}
		if (AngerSlot != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(AngerSlot);
		}
		if (SkillSwap != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SkillSwap);
		}
		SkillSwapList_.WriteTo(_1, _repeated_SkillSwapList_codec);
		if (BloodCostByHpMax != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(BloodCostByHpMax);
		}
		if (BloodCost != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(BloodCost);
		}
		if (DefendSubSrc != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DefendSubSrc);
		}
		if (DefendSubConvertRatio != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(DefendSubConvertRatio);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteEnum((int)ActorSign);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		if (TriggerBuf4SelfBeforeCastSkill != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(TriggerBuf4SelfBeforeCastSkill);
		}
		BufIds4SelfBeforeCastSkillAndBuffTrigger_.WriteTo(_1, _repeated_BufIds4SelfBeforeCastSkillAndBuffTrigger_codec);
		BufIds4TargetBeforeCastSkillAndBuffTrigger_.WriteTo(_1, _repeated_BufIds4TargetBeforeCastSkillAndBuffTrigger_codec);
		BufIds4SelfBeforeCastSkill_.WriteTo(_1, _repeated_BufIds4SelfBeforeCastSkill_codec);
		BufIds4TargetBeforeCastSkill_.WriteTo(_1, _repeated_BufIds4TargetBeforeCastSkill_codec);
		BufIds4SelfAfterCastSkill_.WriteTo(_1, _repeated_BufIds4SelfAfterCastSkill_codec);
		BufIds4TargetAfterCastSkill_.WriteTo(_1, _repeated_BufIds4TargetAfterCastSkill_codec);
		if (TriggerBuf4SelfAfterCastSkill != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(TriggerBuf4SelfAfterCastSkill);
		}
		BufIds4SelfAfterCastSkillAfterMove_.WriteTo(_1, _repeated_BufIds4SelfAfterCastSkillAfterMove_codec);
		if (GridSelectFormType != SkillFormType.SkillFormType_None)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteEnum((int)GridSelectFormType);
		}
		GridSelectCond_.WriteTo(_1, _repeated_GridSelectCond_codec);
		GridSelectBufCategoryFilter_.WriteTo(_1, _repeated_GridSelectBufCategoryFilter_codec);
		if (CanSelectFacilitie)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteBool(CanSelectFacilitie);
		}
		if (CanTriggerSelectFacilitie)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteBool(CanTriggerSelectFacilitie);
		}
		if (GridSelectFormType2 != SkillFormType.SkillFormType_None)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteEnum((int)GridSelectFormType2);
		}
		GridSelectCond2_.WriteTo(_1, _repeated_GridSelectCond2_codec);
		if (CastAreaFormType != SkillFormType.SkillFormType_None)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteEnum((int)CastAreaFormType);
		}
		if (CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteEnum((int)CastTargetFilterType);
		}
		if (CanTargetFacilitie)
		{
			_1.WriteRawTag(176, 2);
			_1.WriteBool(CanTargetFacilitie);
		}
		if (SkillTargetMax != 0)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteInt32(SkillTargetMax);
		}
		if (DeadType != DeadType.DeadType_Normal)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteEnum((int)DeadType);
		}
		if (DisperseBufCategorySetId != 0)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteInt32(DisperseBufCategorySetId);
		}
		if (DisperseBufCount != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(DisperseBufCount);
		}
		if (DisperseTargetMax != 0)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt32(DisperseTargetMax);
		}
		if (DisperseAhead)
		{
			_1.WriteRawTag(224, 2);
			_1.WriteBool(DisperseAhead);
		}
		if (DisplaceMoveType != DisplaceMoveType.DisplaceMoveType_None)
		{
			_1.WriteRawTag(232, 2);
			_1.WriteEnum((int)DisplaceMoveType);
		}
		if (PassiveMove != PassiveMoveType.PassiveMoveType_None)
		{
			_1.WriteRawTag(240, 2);
			_1.WriteEnum((int)PassiveMove);
		}
		if (PassiveMoveValue != 0)
		{
			_1.WriteRawTag(248, 2);
			_1.WriteInt32(PassiveMoveValue);
		}
		if (AttachBufIdWhenBlockByPassiveMove != 0)
		{
			_1.WriteRawTag(128, 3);
			_1.WriteInt32(AttachBufIdWhenBlockByPassiveMove);
		}
		if (PositiveMove != PositveMoveType.PositveMoveType_None)
		{
			_1.WriteRawTag(136, 3);
			_1.WriteEnum((int)PositiveMove);
		}
		if (PositiveMoveValue != 0)
		{
			_1.WriteRawTag(144, 3);
			_1.WriteInt32(PositiveMoveValue);
		}
		if (AttachBufIdWhenPassiveMoveResist != 0)
		{
			_1.WriteRawTag(152, 3);
			_1.WriteInt32(AttachBufIdWhenPassiveMoveResist);
		}
		if (CastWeight != 0)
		{
			_1.WriteRawTag(160, 3);
			_1.WriteInt32(CastWeight);
		}
		if (AISkillCastType != AISkillCastType.AISkillCastType_Null)
		{
			_1.WriteRawTag(168, 3);
			_1.WriteEnum((int)AISkillCastType);
		}
		if (AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			_1.WriteRawTag(176, 3);
			_1.WriteEnum((int)AITargetFlag);
		}
		if (DialogBeforCast != 0)
		{
			_1.WriteRawTag(184, 3);
			_1.WriteInt32(DialogBeforCast);
		}
		if (AnnounceFlag != 0)
		{
			_1.WriteRawTag(192, 3);
			_1.WriteInt32(AnnounceFlag);
		}
		if (IsFadeCamera != 0)
		{
			_1.WriteRawTag(200, 3);
			_1.WriteInt32(IsFadeCamera);
		}
		if (CameraFocusType != CameraFocusType.CameraFocusType_None)
		{
			_1.WriteRawTag(208, 3);
			_1.WriteEnum((int)CameraFocusType);
		}
		NormalAttackBehaviorIds_.WriteTo(_1, _repeated_NormalAttackBehaviorIds_codec);
		FightBackBehaviorIds_.WriteTo(_1, _repeated_FightBackBehaviorIds_codec);
		DoubleHitBehaviorIds_.WriteTo(_1, _repeated_DoubleHitBehaviorIds_codec);
		ChasingStrikeBehaviorIds_.WriteTo(_1, _repeated_ChasingStrikeBehaviorIds_codec);
		CastSkillBehaviorIds_.WriteTo(_1, _repeated_CastSkillBehaviorIds_codec);
		if (OnHitRestrainEffect != 0)
		{
			_1.WriteRawTag(128, 4);
			_1.WriteInt32(OnHitRestrainEffect);
		}
		if (OnHitDefenseEffect != 0)
		{
			_1.WriteRawTag(136, 4);
			_1.WriteInt32(OnHitDefenseEffect);
		}
		if (QuickFightAttkEffect != 0)
		{
			_1.WriteRawTag(144, 4);
			_1.WriteInt32(QuickFightAttkEffect);
		}
		if (PredictTargetLockType != 0)
		{
			_1.WriteRawTag(152, 4);
			_1.WriteInt32(PredictTargetLockType);
		}
		if (PredictTurnCount != 0)
		{
			_1.WriteRawTag(160, 4);
			_1.WriteInt32(PredictTurnCount);
		}
		if (IsCanBreakPredict)
		{
			_1.WriteRawTag(168, 4);
			_1.WriteBool(IsCanBreakPredict);
		}
		if (ContinueAfterBreakPredict != 0)
		{
			_1.WriteRawTag(176, 4);
			_1.WriteInt32(ContinueAfterBreakPredict);
		}
		if (IsPredictVisiable)
		{
			_1.WriteRawTag(184, 4);
			_1.WriteBool(IsPredictVisiable);
		}
		if (IsDisplayOnUI)
		{
			_1.WriteRawTag(192, 4);
			_1.WriteBool(IsDisplayOnUI);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(202, 4);
			_1.WriteString(Icon);
		}
		if (DimIcon.Length != 0)
		{
			_1.WriteRawTag(210, 4);
			_1.WriteString(DimIcon);
		}
		if (SkillEffectType != SkillEffectType.SkillEffectType_Damage)
		{
			_1.WriteRawTag(216, 4);
			_1.WriteEnum((int)SkillEffectType);
		}
		if (SkillEffectType2 != SkillEffectType.SkillEffectType_Damage)
		{
			_1.WriteRawTag(224, 4);
			_1.WriteEnum((int)SkillEffectType2);
		}
		BufIds_.WriteTo(_1, _repeated_BufIds_codec);
		if (SkillCD != 0)
		{
			_1.WriteRawTag(240, 4);
			_1.WriteInt32(SkillCD);
		}
		if (SkillPointsCost != 0)
		{
			_1.WriteRawTag(248, 4);
			_1.WriteInt32(SkillPointsCost);
		}
		if (SkillFlag != 0)
		{
			_1.WriteRawTag(128, 5);
			_1.WriteInt32(SkillFlag);
		}
		if (SkillGroupSet != 0)
		{
			_1.WriteRawTag(136, 5);
			_1.WriteInt32(SkillGroupSet);
		}
		if (GroundBufID != 0)
		{
			_1.WriteRawTag(144, 5);
			_1.WriteInt32(GroundBufID);
		}
		if (GroundBufGenerateRule)
		{
			_1.WriteRawTag(152, 5);
			_1.WriteBool(GroundBufGenerateRule);
		}
		if (GroundBufConvert != 0)
		{
			_1.WriteRawTag(160, 5);
			_1.WriteInt32(GroundBufConvert);
		}
		if (FacilitieID != 0)
		{
			_1.WriteRawTag(168, 5);
			_1.WriteInt32(FacilitieID);
		}
		if (WeatherBufID != 0)
		{
			_1.WriteRawTag(176, 5);
			_1.WriteInt32(WeatherBufID);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(184, 5);
			_1.WriteInt32(BattlePower);
		}
		if (ImmediatelyCast)
		{
			_1.WriteRawTag(192, 5);
			_1.WriteBool(ImmediatelyCast);
		}
		if (IsUseMasterPropertyCache)
		{
			_1.WriteRawTag(200, 5);
			_1.WriteBool(IsUseMasterPropertyCache);
		}
		if (HideAngrySlot)
		{
			_1.WriteRawTag(208, 5);
			_1.WriteBool(HideAngrySlot);
		}
		if (ShowAllHpPercentInSkillSelectTarget != 0)
		{
			_1.WriteRawTag(216, 5);
			_1.WriteInt32(ShowAllHpPercentInSkillSelectTarget);
		}
		if (DisableTransferPassiveMoveOrTeleportAfterCaskSkill != 0)
		{
			_1.WriteRawTag(224, 5);
			_1.WriteInt32(DisableTransferPassiveMoveOrTeleportAfterCaskSkill);
		}
		if (SkillTypeDescStrKey.Length != 0)
		{
			_1.WriteRawTag(234, 5);
			_1.WriteString(SkillTypeDescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(242, 5);
			_1.WriteString(NameStrKey);
		}
		if (AnotherNameStrKey.Length != 0)
		{
			_1.WriteRawTag(250, 5);
			_1.WriteString(AnotherNameStrKey);
		}
		if (SkillDescStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 6);
			_1.WriteString(SkillDescStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (IsCommonSkill)
		{
			num += 2;
		}
		if (CanBeATrigerSrc)
		{
			num += 2;
		}
		if (IgnoreBan)
		{
			num += 2;
		}
		if (IsCastOnDead)
		{
			num += 2;
		}
		if (SkillFuncType != SkillFuncType.SkillFuncType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SkillFuncType);
		}
		num += FuncParams_.CalculateSize(_repeated_FuncParams_codec);
		if (SkillDamageType != SkillDamageType.SkillDamageType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SkillDamageType);
		}
		if (AngerSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AngerSlot);
		}
		if (SkillSwap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillSwap);
		}
		num += SkillSwapList_.CalculateSize(_repeated_SkillSwapList_codec);
		if (BloodCostByHpMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BloodCostByHpMax);
		}
		if (BloodCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BloodCost);
		}
		if (DefendSubSrc != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefendSubSrc);
		}
		if (DefendSubConvertRatio != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefendSubConvertRatio);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		if (TriggerBuf4SelfBeforeCastSkill != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerBuf4SelfBeforeCastSkill);
		}
		num += BufIds4SelfBeforeCastSkillAndBuffTrigger_.CalculateSize(_repeated_BufIds4SelfBeforeCastSkillAndBuffTrigger_codec);
		num += BufIds4TargetBeforeCastSkillAndBuffTrigger_.CalculateSize(_repeated_BufIds4TargetBeforeCastSkillAndBuffTrigger_codec);
		num += BufIds4SelfBeforeCastSkill_.CalculateSize(_repeated_BufIds4SelfBeforeCastSkill_codec);
		num += BufIds4TargetBeforeCastSkill_.CalculateSize(_repeated_BufIds4TargetBeforeCastSkill_codec);
		num += BufIds4SelfAfterCastSkill_.CalculateSize(_repeated_BufIds4SelfAfterCastSkill_codec);
		num += BufIds4TargetAfterCastSkill_.CalculateSize(_repeated_BufIds4TargetAfterCastSkill_codec);
		if (TriggerBuf4SelfAfterCastSkill != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerBuf4SelfAfterCastSkill);
		}
		num += BufIds4SelfAfterCastSkillAfterMove_.CalculateSize(_repeated_BufIds4SelfAfterCastSkillAfterMove_codec);
		if (GridSelectFormType != SkillFormType.SkillFormType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)GridSelectFormType);
		}
		num += GridSelectCond_.CalculateSize(_repeated_GridSelectCond_codec);
		num += GridSelectBufCategoryFilter_.CalculateSize(_repeated_GridSelectBufCategoryFilter_codec);
		if (CanSelectFacilitie)
		{
			num += 3;
		}
		if (CanTriggerSelectFacilitie)
		{
			num += 3;
		}
		if (GridSelectFormType2 != SkillFormType.SkillFormType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)GridSelectFormType2);
		}
		num += GridSelectCond2_.CalculateSize(_repeated_GridSelectCond2_codec);
		if (CastAreaFormType != SkillFormType.SkillFormType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CastAreaFormType);
		}
		if (CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CastTargetFilterType);
		}
		if (CanTargetFacilitie)
		{
			num += 3;
		}
		if (SkillTargetMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillTargetMax);
		}
		if (DeadType != DeadType.DeadType_Normal)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DeadType);
		}
		if (DisperseBufCategorySetId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DisperseBufCategorySetId);
		}
		if (DisperseBufCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DisperseBufCount);
		}
		if (DisperseTargetMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DisperseTargetMax);
		}
		if (DisperseAhead)
		{
			num += 3;
		}
		if (DisplaceMoveType != DisplaceMoveType.DisplaceMoveType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DisplaceMoveType);
		}
		if (PassiveMove != PassiveMoveType.PassiveMoveType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)PassiveMove);
		}
		if (PassiveMoveValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PassiveMoveValue);
		}
		if (AttachBufIdWhenBlockByPassiveMove != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AttachBufIdWhenBlockByPassiveMove);
		}
		if (PositiveMove != PositveMoveType.PositveMoveType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)PositiveMove);
		}
		if (PositiveMoveValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PositiveMoveValue);
		}
		if (AttachBufIdWhenPassiveMoveResist != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AttachBufIdWhenPassiveMoveResist);
		}
		if (CastWeight != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CastWeight);
		}
		if (AISkillCastType != AISkillCastType.AISkillCastType_Null)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)AISkillCastType);
		}
		if (AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)AITargetFlag);
		}
		if (DialogBeforCast != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogBeforCast);
		}
		if (AnnounceFlag != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AnnounceFlag);
		}
		if (IsFadeCamera != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IsFadeCamera);
		}
		if (CameraFocusType != CameraFocusType.CameraFocusType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CameraFocusType);
		}
		num += NormalAttackBehaviorIds_.CalculateSize(_repeated_NormalAttackBehaviorIds_codec);
		num += FightBackBehaviorIds_.CalculateSize(_repeated_FightBackBehaviorIds_codec);
		num += DoubleHitBehaviorIds_.CalculateSize(_repeated_DoubleHitBehaviorIds_codec);
		num += ChasingStrikeBehaviorIds_.CalculateSize(_repeated_ChasingStrikeBehaviorIds_codec);
		num += CastSkillBehaviorIds_.CalculateSize(_repeated_CastSkillBehaviorIds_codec);
		if (OnHitRestrainEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OnHitRestrainEffect);
		}
		if (OnHitDefenseEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OnHitDefenseEffect);
		}
		if (QuickFightAttkEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(QuickFightAttkEffect);
		}
		if (PredictTargetLockType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PredictTargetLockType);
		}
		if (PredictTurnCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PredictTurnCount);
		}
		if (IsCanBreakPredict)
		{
			num += 3;
		}
		if (ContinueAfterBreakPredict != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ContinueAfterBreakPredict);
		}
		if (IsPredictVisiable)
		{
			num += 3;
		}
		if (IsDisplayOnUI)
		{
			num += 3;
		}
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (DimIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DimIcon);
		}
		if (SkillEffectType != SkillEffectType.SkillEffectType_Damage)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)SkillEffectType);
		}
		if (SkillEffectType2 != SkillEffectType.SkillEffectType_Damage)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)SkillEffectType2);
		}
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (SkillCD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillCD);
		}
		if (SkillPointsCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillPointsCost);
		}
		if (SkillFlag != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillFlag);
		}
		if (SkillGroupSet != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillGroupSet);
		}
		if (GroundBufID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GroundBufID);
		}
		if (GroundBufGenerateRule)
		{
			num += 3;
		}
		if (GroundBufConvert != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GroundBufConvert);
		}
		if (FacilitieID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FacilitieID);
		}
		if (WeatherBufID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WeatherBufID);
		}
		if (BattlePower != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (ImmediatelyCast)
		{
			num += 3;
		}
		if (IsUseMasterPropertyCache)
		{
			num += 3;
		}
		if (HideAngrySlot)
		{
			num += 3;
		}
		if (ShowAllHpPercentInSkillSelectTarget != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShowAllHpPercentInSkillSelectTarget);
		}
		if (DisableTransferPassiveMoveOrTeleportAfterCaskSkill != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DisableTransferPassiveMoveOrTeleportAfterCaskSkill);
		}
		if (SkillTypeDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SkillTypeDescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (AnotherNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AnotherNameStrKey);
		}
		if (SkillDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SkillDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.IsCommonSkill)
		{
			IsCommonSkill = _1.IsCommonSkill;
		}
		if (_1.CanBeATrigerSrc)
		{
			CanBeATrigerSrc = _1.CanBeATrigerSrc;
		}
		if (_1.IgnoreBan)
		{
			IgnoreBan = _1.IgnoreBan;
		}
		if (_1.IsCastOnDead)
		{
			IsCastOnDead = _1.IsCastOnDead;
		}
		if (_1.SkillFuncType != SkillFuncType.SkillFuncType_Normal)
		{
			SkillFuncType = _1.SkillFuncType;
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
		if (_1.SkillDamageType != SkillDamageType.SkillDamageType_None)
		{
			SkillDamageType = _1.SkillDamageType;
		}
		if (_1.AngerSlot != 0)
		{
			AngerSlot = _1.AngerSlot;
		}
		if (_1.SkillSwap != 0)
		{
			SkillSwap = _1.SkillSwap;
		}
		if (SkillSwapList_ == CommonFields.DefaultInts)
		{
			SkillSwapList_ = CommonFields.TempInts;
			SkillSwapList_.Add(_1.SkillSwapList_);
			if (SkillSwapList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SkillSwapList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SkillSwapList_.Add(_1.SkillSwapList_);
		}
		if (_1.BloodCostByHpMax != 0)
		{
			BloodCostByHpMax = _1.BloodCostByHpMax;
		}
		if (_1.BloodCost != 0)
		{
			BloodCost = _1.BloodCost;
		}
		if (_1.DefendSubSrc != 0)
		{
			DefendSubSrc = _1.DefendSubSrc;
		}
		if (_1.DefendSubConvertRatio != 0)
		{
			DefendSubConvertRatio = _1.DefendSubConvertRatio;
		}
		if (_1.ActorSign != ActorSign.ActorSign_Unknow)
		{
			ActorSign = _1.ActorSign;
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
		if (_1.TriggerBuf4SelfBeforeCastSkill != 0)
		{
			TriggerBuf4SelfBeforeCastSkill = _1.TriggerBuf4SelfBeforeCastSkill;
		}
		if (BufIds4SelfBeforeCastSkillAndBuffTrigger_ == CommonFields.DefaultInts)
		{
			BufIds4SelfBeforeCastSkillAndBuffTrigger_ = CommonFields.TempInts;
			BufIds4SelfBeforeCastSkillAndBuffTrigger_.Add(_1.BufIds4SelfBeforeCastSkillAndBuffTrigger_);
			if (BufIds4SelfBeforeCastSkillAndBuffTrigger_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4SelfBeforeCastSkillAndBuffTrigger_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4SelfBeforeCastSkillAndBuffTrigger_.Add(_1.BufIds4SelfBeforeCastSkillAndBuffTrigger_);
		}
		if (BufIds4TargetBeforeCastSkillAndBuffTrigger_ == CommonFields.DefaultInts)
		{
			BufIds4TargetBeforeCastSkillAndBuffTrigger_ = CommonFields.TempInts;
			BufIds4TargetBeforeCastSkillAndBuffTrigger_.Add(_1.BufIds4TargetBeforeCastSkillAndBuffTrigger_);
			if (BufIds4TargetBeforeCastSkillAndBuffTrigger_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4TargetBeforeCastSkillAndBuffTrigger_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4TargetBeforeCastSkillAndBuffTrigger_.Add(_1.BufIds4TargetBeforeCastSkillAndBuffTrigger_);
		}
		if (BufIds4SelfBeforeCastSkill_ == CommonFields.DefaultInts)
		{
			BufIds4SelfBeforeCastSkill_ = CommonFields.TempInts;
			BufIds4SelfBeforeCastSkill_.Add(_1.BufIds4SelfBeforeCastSkill_);
			if (BufIds4SelfBeforeCastSkill_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4SelfBeforeCastSkill_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4SelfBeforeCastSkill_.Add(_1.BufIds4SelfBeforeCastSkill_);
		}
		if (BufIds4TargetBeforeCastSkill_ == CommonFields.DefaultInts)
		{
			BufIds4TargetBeforeCastSkill_ = CommonFields.TempInts;
			BufIds4TargetBeforeCastSkill_.Add(_1.BufIds4TargetBeforeCastSkill_);
			if (BufIds4TargetBeforeCastSkill_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4TargetBeforeCastSkill_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4TargetBeforeCastSkill_.Add(_1.BufIds4TargetBeforeCastSkill_);
		}
		if (BufIds4SelfAfterCastSkill_ == CommonFields.DefaultInts)
		{
			BufIds4SelfAfterCastSkill_ = CommonFields.TempInts;
			BufIds4SelfAfterCastSkill_.Add(_1.BufIds4SelfAfterCastSkill_);
			if (BufIds4SelfAfterCastSkill_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4SelfAfterCastSkill_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4SelfAfterCastSkill_.Add(_1.BufIds4SelfAfterCastSkill_);
		}
		if (BufIds4TargetAfterCastSkill_ == CommonFields.DefaultInts)
		{
			BufIds4TargetAfterCastSkill_ = CommonFields.TempInts;
			BufIds4TargetAfterCastSkill_.Add(_1.BufIds4TargetAfterCastSkill_);
			if (BufIds4TargetAfterCastSkill_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4TargetAfterCastSkill_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4TargetAfterCastSkill_.Add(_1.BufIds4TargetAfterCastSkill_);
		}
		if (_1.TriggerBuf4SelfAfterCastSkill != 0)
		{
			TriggerBuf4SelfAfterCastSkill = _1.TriggerBuf4SelfAfterCastSkill;
		}
		if (BufIds4SelfAfterCastSkillAfterMove_ == CommonFields.DefaultInts)
		{
			BufIds4SelfAfterCastSkillAfterMove_ = CommonFields.TempInts;
			BufIds4SelfAfterCastSkillAfterMove_.Add(_1.BufIds4SelfAfterCastSkillAfterMove_);
			if (BufIds4SelfAfterCastSkillAfterMove_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds4SelfAfterCastSkillAfterMove_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds4SelfAfterCastSkillAfterMove_.Add(_1.BufIds4SelfAfterCastSkillAfterMove_);
		}
		if (_1.GridSelectFormType != SkillFormType.SkillFormType_None)
		{
			GridSelectFormType = _1.GridSelectFormType;
		}
		if (GridSelectCond_ == CommonFields.DefaultSkillTargetGridSelectCondTypes)
		{
			GridSelectCond_ = CommonFields.TempSkillTargetGridSelectCondTypes;
			GridSelectCond_.Add(_1.GridSelectCond_);
			if (GridSelectCond_.Count != 0)
			{
				CommonFields.TempSkillTargetGridSelectCondTypes = new RepeatedField<SkillTargetGridSelectCondType>();
			}
			else
			{
				GridSelectCond_ = CommonFields.DefaultSkillTargetGridSelectCondTypes;
			}
		}
		else
		{
			GridSelectCond_.Add(_1.GridSelectCond_);
		}
		if (GridSelectBufCategoryFilter_ == CommonFields.DefaultBufCategoryFilters)
		{
			GridSelectBufCategoryFilter_ = CommonFields.TempBufCategoryFilters;
			GridSelectBufCategoryFilter_.Add(_1.GridSelectBufCategoryFilter_);
			if (GridSelectBufCategoryFilter_.Count != 0)
			{
				CommonFields.TempBufCategoryFilters = new RepeatedField<BufCategoryFilter>();
			}
			else
			{
				GridSelectBufCategoryFilter_ = CommonFields.DefaultBufCategoryFilters;
			}
		}
		else
		{
			GridSelectBufCategoryFilter_.Add(_1.GridSelectBufCategoryFilter_);
		}
		if (_1.CanSelectFacilitie)
		{
			CanSelectFacilitie = _1.CanSelectFacilitie;
		}
		if (_1.CanTriggerSelectFacilitie)
		{
			CanTriggerSelectFacilitie = _1.CanTriggerSelectFacilitie;
		}
		if (_1.GridSelectFormType2 != SkillFormType.SkillFormType_None)
		{
			GridSelectFormType2 = _1.GridSelectFormType2;
		}
		if (GridSelectCond2_ == CommonFields.DefaultSkillTargetGridSelectCondTypes)
		{
			GridSelectCond2_ = CommonFields.TempSkillTargetGridSelectCondTypes;
			GridSelectCond2_.Add(_1.GridSelectCond2_);
			if (GridSelectCond2_.Count != 0)
			{
				CommonFields.TempSkillTargetGridSelectCondTypes = new RepeatedField<SkillTargetGridSelectCondType>();
			}
			else
			{
				GridSelectCond2_ = CommonFields.DefaultSkillTargetGridSelectCondTypes;
			}
		}
		else
		{
			GridSelectCond2_.Add(_1.GridSelectCond2_);
		}
		if (_1.CastAreaFormType != SkillFormType.SkillFormType_None)
		{
			CastAreaFormType = _1.CastAreaFormType;
		}
		if (_1.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All)
		{
			CastTargetFilterType = _1.CastTargetFilterType;
		}
		if (_1.CanTargetFacilitie)
		{
			CanTargetFacilitie = _1.CanTargetFacilitie;
		}
		if (_1.SkillTargetMax != 0)
		{
			SkillTargetMax = _1.SkillTargetMax;
		}
		if (_1.DeadType != DeadType.DeadType_Normal)
		{
			DeadType = _1.DeadType;
		}
		if (_1.DisperseBufCategorySetId != 0)
		{
			DisperseBufCategorySetId = _1.DisperseBufCategorySetId;
		}
		if (_1.DisperseBufCount != 0)
		{
			DisperseBufCount = _1.DisperseBufCount;
		}
		if (_1.DisperseTargetMax != 0)
		{
			DisperseTargetMax = _1.DisperseTargetMax;
		}
		if (_1.DisperseAhead)
		{
			DisperseAhead = _1.DisperseAhead;
		}
		if (_1.DisplaceMoveType != DisplaceMoveType.DisplaceMoveType_None)
		{
			DisplaceMoveType = _1.DisplaceMoveType;
		}
		if (_1.PassiveMove != PassiveMoveType.PassiveMoveType_None)
		{
			PassiveMove = _1.PassiveMove;
		}
		if (_1.PassiveMoveValue != 0)
		{
			PassiveMoveValue = _1.PassiveMoveValue;
		}
		if (_1.AttachBufIdWhenBlockByPassiveMove != 0)
		{
			AttachBufIdWhenBlockByPassiveMove = _1.AttachBufIdWhenBlockByPassiveMove;
		}
		if (_1.PositiveMove != PositveMoveType.PositveMoveType_None)
		{
			PositiveMove = _1.PositiveMove;
		}
		if (_1.PositiveMoveValue != 0)
		{
			PositiveMoveValue = _1.PositiveMoveValue;
		}
		if (_1.AttachBufIdWhenPassiveMoveResist != 0)
		{
			AttachBufIdWhenPassiveMoveResist = _1.AttachBufIdWhenPassiveMoveResist;
		}
		if (_1.CastWeight != 0)
		{
			CastWeight = _1.CastWeight;
		}
		if (_1.AISkillCastType != AISkillCastType.AISkillCastType_Null)
		{
			AISkillCastType = _1.AISkillCastType;
		}
		if (_1.AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			AITargetFlag = _1.AITargetFlag;
		}
		if (_1.DialogBeforCast != 0)
		{
			DialogBeforCast = _1.DialogBeforCast;
		}
		if (_1.AnnounceFlag != 0)
		{
			AnnounceFlag = _1.AnnounceFlag;
		}
		if (_1.IsFadeCamera != 0)
		{
			IsFadeCamera = _1.IsFadeCamera;
		}
		if (_1.CameraFocusType != CameraFocusType.CameraFocusType_None)
		{
			CameraFocusType = _1.CameraFocusType;
		}
		if (NormalAttackBehaviorIds_ == CommonFields.DefaultInts)
		{
			NormalAttackBehaviorIds_ = CommonFields.TempInts;
			NormalAttackBehaviorIds_.Add(_1.NormalAttackBehaviorIds_);
			if (NormalAttackBehaviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NormalAttackBehaviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NormalAttackBehaviorIds_.Add(_1.NormalAttackBehaviorIds_);
		}
		if (FightBackBehaviorIds_ == CommonFields.DefaultInts)
		{
			FightBackBehaviorIds_ = CommonFields.TempInts;
			FightBackBehaviorIds_.Add(_1.FightBackBehaviorIds_);
			if (FightBackBehaviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FightBackBehaviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FightBackBehaviorIds_.Add(_1.FightBackBehaviorIds_);
		}
		if (DoubleHitBehaviorIds_ == CommonFields.DefaultInts)
		{
			DoubleHitBehaviorIds_ = CommonFields.TempInts;
			DoubleHitBehaviorIds_.Add(_1.DoubleHitBehaviorIds_);
			if (DoubleHitBehaviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DoubleHitBehaviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DoubleHitBehaviorIds_.Add(_1.DoubleHitBehaviorIds_);
		}
		if (ChasingStrikeBehaviorIds_ == CommonFields.DefaultInts)
		{
			ChasingStrikeBehaviorIds_ = CommonFields.TempInts;
			ChasingStrikeBehaviorIds_.Add(_1.ChasingStrikeBehaviorIds_);
			if (ChasingStrikeBehaviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChasingStrikeBehaviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChasingStrikeBehaviorIds_.Add(_1.ChasingStrikeBehaviorIds_);
		}
		if (CastSkillBehaviorIds_ == CommonFields.DefaultInts)
		{
			CastSkillBehaviorIds_ = CommonFields.TempInts;
			CastSkillBehaviorIds_.Add(_1.CastSkillBehaviorIds_);
			if (CastSkillBehaviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CastSkillBehaviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CastSkillBehaviorIds_.Add(_1.CastSkillBehaviorIds_);
		}
		if (_1.OnHitRestrainEffect != 0)
		{
			OnHitRestrainEffect = _1.OnHitRestrainEffect;
		}
		if (_1.OnHitDefenseEffect != 0)
		{
			OnHitDefenseEffect = _1.OnHitDefenseEffect;
		}
		if (_1.QuickFightAttkEffect != 0)
		{
			QuickFightAttkEffect = _1.QuickFightAttkEffect;
		}
		if (_1.PredictTargetLockType != 0)
		{
			PredictTargetLockType = _1.PredictTargetLockType;
		}
		if (_1.PredictTurnCount != 0)
		{
			PredictTurnCount = _1.PredictTurnCount;
		}
		if (_1.IsCanBreakPredict)
		{
			IsCanBreakPredict = _1.IsCanBreakPredict;
		}
		if (_1.ContinueAfterBreakPredict != 0)
		{
			ContinueAfterBreakPredict = _1.ContinueAfterBreakPredict;
		}
		if (_1.IsPredictVisiable)
		{
			IsPredictVisiable = _1.IsPredictVisiable;
		}
		if (_1.IsDisplayOnUI)
		{
			IsDisplayOnUI = _1.IsDisplayOnUI;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.DimIcon.Length != 0)
		{
			DimIcon = _1.DimIcon;
		}
		if (_1.SkillEffectType != SkillEffectType.SkillEffectType_Damage)
		{
			SkillEffectType = _1.SkillEffectType;
		}
		if (_1.SkillEffectType2 != SkillEffectType.SkillEffectType_Damage)
		{
			SkillEffectType2 = _1.SkillEffectType2;
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(_1.BufIds_);
			if (BufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds_.Add(_1.BufIds_);
		}
		if (_1.SkillCD != 0)
		{
			SkillCD = _1.SkillCD;
		}
		if (_1.SkillPointsCost != 0)
		{
			SkillPointsCost = _1.SkillPointsCost;
		}
		if (_1.SkillFlag != 0)
		{
			SkillFlag = _1.SkillFlag;
		}
		if (_1.SkillGroupSet != 0)
		{
			SkillGroupSet = _1.SkillGroupSet;
		}
		if (_1.GroundBufID != 0)
		{
			GroundBufID = _1.GroundBufID;
		}
		if (_1.GroundBufGenerateRule)
		{
			GroundBufGenerateRule = _1.GroundBufGenerateRule;
		}
		if (_1.GroundBufConvert != 0)
		{
			GroundBufConvert = _1.GroundBufConvert;
		}
		if (_1.FacilitieID != 0)
		{
			FacilitieID = _1.FacilitieID;
		}
		if (_1.WeatherBufID != 0)
		{
			WeatherBufID = _1.WeatherBufID;
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		if (_1.ImmediatelyCast)
		{
			ImmediatelyCast = _1.ImmediatelyCast;
		}
		if (_1.IsUseMasterPropertyCache)
		{
			IsUseMasterPropertyCache = _1.IsUseMasterPropertyCache;
		}
		if (_1.HideAngrySlot)
		{
			HideAngrySlot = _1.HideAngrySlot;
		}
		if (_1.ShowAllHpPercentInSkillSelectTarget != 0)
		{
			ShowAllHpPercentInSkillSelectTarget = _1.ShowAllHpPercentInSkillSelectTarget;
		}
		if (_1.DisableTransferPassiveMoveOrTeleportAfterCaskSkill != 0)
		{
			DisableTransferPassiveMoveOrTeleportAfterCaskSkill = _1.DisableTransferPassiveMoveOrTeleportAfterCaskSkill;
		}
		if (_1.SkillTypeDescStrKey.Length != 0)
		{
			SkillTypeDescStrKey = _1.SkillTypeDescStrKey;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.AnotherNameStrKey.Length != 0)
		{
			AnotherNameStrKey = _1.AnotherNameStrKey;
		}
		if (_1.SkillDescStrKey.Length != 0)
		{
			SkillDescStrKey = _1.SkillDescStrKey;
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				IsCommonSkill = _1.ReadBool();
				break;
			case 40u:
				CanBeATrigerSrc = _1.ReadBool();
				break;
			case 48u:
				IgnoreBan = _1.ReadBool();
				break;
			case 56u:
				IsCastOnDead = _1.ReadBool();
				break;
			case 64u:
				SkillFuncType_ = (SkillFuncType)_1.ReadEnum();
				break;
			case 72u:
			case 74u:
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
			case 80u:
				SkillDamageType_ = (SkillDamageType)_1.ReadEnum();
				break;
			case 88u:
				AngerSlot = _1.ReadInt32();
				break;
			case 96u:
				SkillSwap = _1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (SkillSwapList_ == CommonFields.DefaultInts)
				{
					SkillSwapList_ = CommonFields.TempInts;
					SkillSwapList_.AddEntriesFrom(_1, _repeated_SkillSwapList_codec);
					if (SkillSwapList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SkillSwapList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SkillSwapList_.AddEntriesFrom(_1, _repeated_SkillSwapList_codec);
				}
				break;
			case 112u:
				BloodCostByHpMax = _1.ReadInt32();
				break;
			case 120u:
				BloodCost = _1.ReadInt32();
				break;
			case 128u:
				DefendSubSrc = _1.ReadInt32();
				break;
			case 136u:
				DefendSubConvertRatio = _1.ReadInt32();
				break;
			case 144u:
				ActorSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 154u:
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
			case 160u:
				TriggerBuf4SelfBeforeCastSkill = _1.ReadInt32();
				break;
			case 168u:
			case 170u:
				if (BufIds4SelfBeforeCastSkillAndBuffTrigger_ == CommonFields.DefaultInts)
				{
					BufIds4SelfBeforeCastSkillAndBuffTrigger_ = CommonFields.TempInts;
					BufIds4SelfBeforeCastSkillAndBuffTrigger_.AddEntriesFrom(_1, _repeated_BufIds4SelfBeforeCastSkillAndBuffTrigger_codec);
					if (BufIds4SelfBeforeCastSkillAndBuffTrigger_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4SelfBeforeCastSkillAndBuffTrigger_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4SelfBeforeCastSkillAndBuffTrigger_.AddEntriesFrom(_1, _repeated_BufIds4SelfBeforeCastSkillAndBuffTrigger_codec);
				}
				break;
			case 176u:
			case 178u:
				if (BufIds4TargetBeforeCastSkillAndBuffTrigger_ == CommonFields.DefaultInts)
				{
					BufIds4TargetBeforeCastSkillAndBuffTrigger_ = CommonFields.TempInts;
					BufIds4TargetBeforeCastSkillAndBuffTrigger_.AddEntriesFrom(_1, _repeated_BufIds4TargetBeforeCastSkillAndBuffTrigger_codec);
					if (BufIds4TargetBeforeCastSkillAndBuffTrigger_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4TargetBeforeCastSkillAndBuffTrigger_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4TargetBeforeCastSkillAndBuffTrigger_.AddEntriesFrom(_1, _repeated_BufIds4TargetBeforeCastSkillAndBuffTrigger_codec);
				}
				break;
			case 184u:
			case 186u:
				if (BufIds4SelfBeforeCastSkill_ == CommonFields.DefaultInts)
				{
					BufIds4SelfBeforeCastSkill_ = CommonFields.TempInts;
					BufIds4SelfBeforeCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4SelfBeforeCastSkill_codec);
					if (BufIds4SelfBeforeCastSkill_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4SelfBeforeCastSkill_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4SelfBeforeCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4SelfBeforeCastSkill_codec);
				}
				break;
			case 192u:
			case 194u:
				if (BufIds4TargetBeforeCastSkill_ == CommonFields.DefaultInts)
				{
					BufIds4TargetBeforeCastSkill_ = CommonFields.TempInts;
					BufIds4TargetBeforeCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4TargetBeforeCastSkill_codec);
					if (BufIds4TargetBeforeCastSkill_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4TargetBeforeCastSkill_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4TargetBeforeCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4TargetBeforeCastSkill_codec);
				}
				break;
			case 200u:
			case 202u:
				if (BufIds4SelfAfterCastSkill_ == CommonFields.DefaultInts)
				{
					BufIds4SelfAfterCastSkill_ = CommonFields.TempInts;
					BufIds4SelfAfterCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4SelfAfterCastSkill_codec);
					if (BufIds4SelfAfterCastSkill_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4SelfAfterCastSkill_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4SelfAfterCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4SelfAfterCastSkill_codec);
				}
				break;
			case 208u:
			case 210u:
				if (BufIds4TargetAfterCastSkill_ == CommonFields.DefaultInts)
				{
					BufIds4TargetAfterCastSkill_ = CommonFields.TempInts;
					BufIds4TargetAfterCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4TargetAfterCastSkill_codec);
					if (BufIds4TargetAfterCastSkill_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4TargetAfterCastSkill_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4TargetAfterCastSkill_.AddEntriesFrom(_1, _repeated_BufIds4TargetAfterCastSkill_codec);
				}
				break;
			case 216u:
				TriggerBuf4SelfAfterCastSkill = _1.ReadInt32();
				break;
			case 224u:
			case 226u:
				if (BufIds4SelfAfterCastSkillAfterMove_ == CommonFields.DefaultInts)
				{
					BufIds4SelfAfterCastSkillAfterMove_ = CommonFields.TempInts;
					BufIds4SelfAfterCastSkillAfterMove_.AddEntriesFrom(_1, _repeated_BufIds4SelfAfterCastSkillAfterMove_codec);
					if (BufIds4SelfAfterCastSkillAfterMove_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds4SelfAfterCastSkillAfterMove_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds4SelfAfterCastSkillAfterMove_.AddEntriesFrom(_1, _repeated_BufIds4SelfAfterCastSkillAfterMove_codec);
				}
				break;
			case 232u:
				GridSelectFormType_ = (SkillFormType)_1.ReadEnum();
				break;
			case 240u:
			case 242u:
				if (GridSelectCond_ == CommonFields.DefaultSkillTargetGridSelectCondTypes)
				{
					GridSelectCond_ = CommonFields.TempSkillTargetGridSelectCondTypes;
					GridSelectCond_.AddEntriesFrom(_1, _repeated_GridSelectCond_codec);
					if (GridSelectCond_.Count != 0)
					{
						CommonFields.TempSkillTargetGridSelectCondTypes = new RepeatedField<SkillTargetGridSelectCondType>();
					}
					else
					{
						GridSelectCond_ = CommonFields.DefaultSkillTargetGridSelectCondTypes;
					}
				}
				else
				{
					GridSelectCond_.AddEntriesFrom(_1, _repeated_GridSelectCond_codec);
				}
				break;
			case 250u:
				if (GridSelectBufCategoryFilter_ == CommonFields.DefaultBufCategoryFilters)
				{
					GridSelectBufCategoryFilter_ = CommonFields.TempBufCategoryFilters;
					GridSelectBufCategoryFilter_.AddEntriesFrom(_1, _repeated_GridSelectBufCategoryFilter_codec);
					if (GridSelectBufCategoryFilter_.Count != 0)
					{
						CommonFields.TempBufCategoryFilters = new RepeatedField<BufCategoryFilter>();
					}
					else
					{
						GridSelectBufCategoryFilter_ = CommonFields.DefaultBufCategoryFilters;
					}
				}
				else
				{
					GridSelectBufCategoryFilter_.AddEntriesFrom(_1, _repeated_GridSelectBufCategoryFilter_codec);
				}
				break;
			case 256u:
				CanSelectFacilitie = _1.ReadBool();
				break;
			case 264u:
				CanTriggerSelectFacilitie = _1.ReadBool();
				break;
			case 272u:
				GridSelectFormType2_ = (SkillFormType)_1.ReadEnum();
				break;
			case 280u:
			case 282u:
				if (GridSelectCond2_ == CommonFields.DefaultSkillTargetGridSelectCondTypes)
				{
					GridSelectCond2_ = CommonFields.TempSkillTargetGridSelectCondTypes;
					GridSelectCond2_.AddEntriesFrom(_1, _repeated_GridSelectCond2_codec);
					if (GridSelectCond2_.Count != 0)
					{
						CommonFields.TempSkillTargetGridSelectCondTypes = new RepeatedField<SkillTargetGridSelectCondType>();
					}
					else
					{
						GridSelectCond2_ = CommonFields.DefaultSkillTargetGridSelectCondTypes;
					}
				}
				else
				{
					GridSelectCond2_.AddEntriesFrom(_1, _repeated_GridSelectCond2_codec);
				}
				break;
			case 288u:
				CastAreaFormType_ = (SkillFormType)_1.ReadEnum();
				break;
			case 296u:
				CastTargetFilterType_ = (SkillCastTargetFilterType)_1.ReadEnum();
				break;
			case 304u:
				CanTargetFacilitie = _1.ReadBool();
				break;
			case 312u:
				SkillTargetMax = _1.ReadInt32();
				break;
			case 320u:
				DeadType_ = (DeadType)_1.ReadEnum();
				break;
			case 328u:
				DisperseBufCategorySetId = _1.ReadInt32();
				break;
			case 336u:
				DisperseBufCount = _1.ReadInt32();
				break;
			case 344u:
				DisperseTargetMax = _1.ReadInt32();
				break;
			case 352u:
				DisperseAhead = _1.ReadBool();
				break;
			case 360u:
				DisplaceMoveType_ = (DisplaceMoveType)_1.ReadEnum();
				break;
			case 368u:
				PassiveMove_ = (PassiveMoveType)_1.ReadEnum();
				break;
			case 376u:
				PassiveMoveValue = _1.ReadInt32();
				break;
			case 384u:
				AttachBufIdWhenBlockByPassiveMove = _1.ReadInt32();
				break;
			case 392u:
				PositiveMove_ = (PositveMoveType)_1.ReadEnum();
				break;
			case 400u:
				PositiveMoveValue = _1.ReadInt32();
				break;
			case 408u:
				AttachBufIdWhenPassiveMoveResist = _1.ReadInt32();
				break;
			case 416u:
				CastWeight = _1.ReadInt32();
				break;
			case 424u:
				AISkillCastType_ = (AISkillCastType)_1.ReadEnum();
				break;
			case 432u:
				AITargetFlag_ = (AITargetFlag)_1.ReadEnum();
				break;
			case 440u:
				DialogBeforCast = _1.ReadInt32();
				break;
			case 448u:
				AnnounceFlag = _1.ReadInt32();
				break;
			case 456u:
				IsFadeCamera = _1.ReadInt32();
				break;
			case 464u:
				CameraFocusType_ = (CameraFocusType)_1.ReadEnum();
				break;
			case 472u:
			case 474u:
				if (NormalAttackBehaviorIds_ == CommonFields.DefaultInts)
				{
					NormalAttackBehaviorIds_ = CommonFields.TempInts;
					NormalAttackBehaviorIds_.AddEntriesFrom(_1, _repeated_NormalAttackBehaviorIds_codec);
					if (NormalAttackBehaviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NormalAttackBehaviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NormalAttackBehaviorIds_.AddEntriesFrom(_1, _repeated_NormalAttackBehaviorIds_codec);
				}
				break;
			case 480u:
			case 482u:
				if (FightBackBehaviorIds_ == CommonFields.DefaultInts)
				{
					FightBackBehaviorIds_ = CommonFields.TempInts;
					FightBackBehaviorIds_.AddEntriesFrom(_1, _repeated_FightBackBehaviorIds_codec);
					if (FightBackBehaviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FightBackBehaviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FightBackBehaviorIds_.AddEntriesFrom(_1, _repeated_FightBackBehaviorIds_codec);
				}
				break;
			case 488u:
			case 490u:
				if (DoubleHitBehaviorIds_ == CommonFields.DefaultInts)
				{
					DoubleHitBehaviorIds_ = CommonFields.TempInts;
					DoubleHitBehaviorIds_.AddEntriesFrom(_1, _repeated_DoubleHitBehaviorIds_codec);
					if (DoubleHitBehaviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DoubleHitBehaviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DoubleHitBehaviorIds_.AddEntriesFrom(_1, _repeated_DoubleHitBehaviorIds_codec);
				}
				break;
			case 496u:
			case 498u:
				if (ChasingStrikeBehaviorIds_ == CommonFields.DefaultInts)
				{
					ChasingStrikeBehaviorIds_ = CommonFields.TempInts;
					ChasingStrikeBehaviorIds_.AddEntriesFrom(_1, _repeated_ChasingStrikeBehaviorIds_codec);
					if (ChasingStrikeBehaviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChasingStrikeBehaviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChasingStrikeBehaviorIds_.AddEntriesFrom(_1, _repeated_ChasingStrikeBehaviorIds_codec);
				}
				break;
			case 504u:
			case 506u:
				if (CastSkillBehaviorIds_ == CommonFields.DefaultInts)
				{
					CastSkillBehaviorIds_ = CommonFields.TempInts;
					CastSkillBehaviorIds_.AddEntriesFrom(_1, _repeated_CastSkillBehaviorIds_codec);
					if (CastSkillBehaviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CastSkillBehaviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CastSkillBehaviorIds_.AddEntriesFrom(_1, _repeated_CastSkillBehaviorIds_codec);
				}
				break;
			case 512u:
				OnHitRestrainEffect = _1.ReadInt32();
				break;
			case 520u:
				OnHitDefenseEffect = _1.ReadInt32();
				break;
			case 528u:
				QuickFightAttkEffect = _1.ReadInt32();
				break;
			case 536u:
				PredictTargetLockType = _1.ReadInt32();
				break;
			case 544u:
				PredictTurnCount = _1.ReadInt32();
				break;
			case 552u:
				IsCanBreakPredict = _1.ReadBool();
				break;
			case 560u:
				ContinueAfterBreakPredict = _1.ReadInt32();
				break;
			case 568u:
				IsPredictVisiable = _1.ReadBool();
				break;
			case 576u:
				IsDisplayOnUI = _1.ReadBool();
				break;
			case 586u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 594u:
				DimIcon = string.Intern(_1.ReadString());
				break;
			case 600u:
				SkillEffectType_ = (SkillEffectType)_1.ReadEnum();
				break;
			case 608u:
				SkillEffectType2_ = (SkillEffectType)_1.ReadEnum();
				break;
			case 616u:
			case 618u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
					if (BufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
				}
				break;
			case 624u:
				SkillCD = _1.ReadInt32();
				break;
			case 632u:
				SkillPointsCost = _1.ReadInt32();
				break;
			case 640u:
				SkillFlag = _1.ReadInt32();
				break;
			case 648u:
				SkillGroupSet = _1.ReadInt32();
				break;
			case 656u:
				GroundBufID = _1.ReadInt32();
				break;
			case 664u:
				GroundBufGenerateRule = _1.ReadBool();
				break;
			case 672u:
				GroundBufConvert = _1.ReadInt32();
				break;
			case 680u:
				FacilitieID = _1.ReadInt32();
				break;
			case 688u:
				WeatherBufID = _1.ReadInt32();
				break;
			case 696u:
				BattlePower = _1.ReadInt32();
				break;
			case 704u:
				ImmediatelyCast = _1.ReadBool();
				break;
			case 712u:
				IsUseMasterPropertyCache = _1.ReadBool();
				break;
			case 720u:
				HideAngrySlot = _1.ReadBool();
				break;
			case 728u:
				ShowAllHpPercentInSkillSelectTarget = _1.ReadInt32();
				break;
			case 736u:
				DisableTransferPassiveMoveOrTeleportAfterCaskSkill = _1.ReadInt32();
				break;
			case 746u:
				SkillTypeDescStrKey = string.Intern(_1.ReadString());
				break;
			case 754u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 762u:
				AnotherNameStrKey = string.Intern(_1.ReadString());
				break;
			case 770u:
				SkillDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
