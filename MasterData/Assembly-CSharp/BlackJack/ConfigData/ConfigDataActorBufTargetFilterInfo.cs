using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorBufTargetFilterInfo : IMessage<ConfigDataActorBufTargetFilterInfo>, IMessage, IEquatable<ConfigDataActorBufTargetFilterInfo>, IDeepCloneable<ConfigDataActorBufTargetFilterInfo>
{
	private static readonly MessageParser<ConfigDataActorBufTargetFilterInfo> _parser = new MessageParser<ConfigDataActorBufTargetFilterInfo>(() => new ConfigDataActorBufTargetFilterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CastTargetFilterTypeFieldNumber = 3;

	private int CastTargetFilterType_;

	public const int CastTargetFilterTypeListFieldNumber = 4;

	private static readonly FieldCodec<BufTargetFilterTargetType> _repeated_CastTargetFilterTypeList_codec = FieldCodec.ForEnum(34u, (BufTargetFilterTargetType result) => (int)result, (int result) => (BufTargetFilterTargetType)result);

	private RepeatedField<BufTargetFilterTargetType> CastTargetFilterTypeList_ = CommonFields.DefaultBufTargetFilterTargetTypes;

	public const int CastTargetFilterTypeParamListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CastTargetFilterTypeParamList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CastTargetFilterTypeParamList_ = CommonFields.DefaultInts;

	public const int IsIncludeSelfFieldNumber = 6;

	private bool IsIncludeSelf_;

	public const int GenderFieldNumber = 7;

	private static readonly FieldCodec<ActorGender> _repeated_Gender_codec = FieldCodec.ForEnum(58u, (ActorGender result) => (int)result, (int result) => (ActorGender)result);

	private RepeatedField<ActorGender> Gender_ = CommonFields.DefaultActorGenders;

	public const int ActorSignFieldNumber = 8;

	private static readonly FieldCodec<ActorSign> _repeated_ActorSign_codec = FieldCodec.ForEnum(66u, (ActorSign result) => (int)result, (int result) => (ActorSign)result);

	private RepeatedField<ActorSign> ActorSign_ = CommonFields.DefaultActorSigns;

	public const int EthnicFieldNumber = 9;

	private static readonly FieldCodec<EthnicType> _repeated_Ethnic_codec = FieldCodec.ForEnum(74u, (EthnicType result) => (int)result, (int result) => (EthnicType)result);

	private RepeatedField<EthnicType> Ethnic_ = CommonFields.DefaultEthnicTypes;

	public const int CareerFieldNumber = 10;

	private static readonly FieldCodec<CareerType> _repeated_Career_codec = FieldCodec.ForEnum(82u, (CareerType result) => (int)result, (int result) => (CareerType)result);

	private RepeatedField<CareerType> Career_ = CommonFields.DefaultCareerTypes;

	public const int CliqueFieldNumber = 11;

	private static readonly FieldCodec<CliqueType> _repeated_Clique_codec = FieldCodec.ForEnum(90u, (CliqueType result) => (int)result, (int result) => (CliqueType)result);

	private RepeatedField<CliqueType> Clique_ = CommonFields.DefaultCliqueTypes;

	public const int GroundBufFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_GroundBuf_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> GroundBuf_ = CommonFields.DefaultInts;

	public const int UnGroundBufFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_UnGroundBuf_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> UnGroundBuf_ = CommonFields.DefaultInts;

	public const int MoveTypeFieldNumber = 14;

	private int MoveType_;

	public const int Compare2TargetFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_Compare2Target_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> Compare2Target_ = CommonFields.DefaultInts;

	public const int Compare2TargetParamsFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_Compare2TargetParams_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> Compare2TargetParams_ = CommonFields.DefaultInts;

	public const int CharPropCompare2TargetFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_CharPropCompare2Target_codec = FieldCodec.ForInt32(138u);

	private RepeatedField<int> CharPropCompare2Target_ = CommonFields.DefaultInts;

	public const int ContainsBufCategoryFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_ContainsBufCategory_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> ContainsBufCategory_ = CommonFields.DefaultInts;

	public const int UnContainsBufCategoryFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_UnContainsBufCategory_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> UnContainsBufCategory_ = CommonFields.DefaultInts;

	public const int ContainBufIDFieldNumber = 20;

	private int ContainBufID_;

	public const int UnContainBufIDFieldNumber = 21;

	private int UnContainBufID_;

	public const int HpPercentFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_HpPercent_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> HpPercent_ = CommonFields.DefaultInts;

	public const int SortPropFieldNumber = 23;

	private int SortProp_;

	public const int SortOrderFieldNumber = 24;

	private int SortOrder_;

	public const int ContainBufIDAndIsAttachBySelfFieldNumber = 25;

	private int ContainBufIDAndIsAttachBySelf_;

	public const int UnContainBufIDAndIsAttachBySelfFieldNumber = 26;

	private int UnContainBufIDAndIsAttachBySelf_;

	public const int IsCheckTargetBeAttackDamageFlagFieldNumber = 27;

	private bool IsCheckTargetBeAttackDamageFlag_;

	public const int TargetBeAttackDamageFlagCondFieldNumber = 28;

	private int TargetBeAttackDamageFlagCond_;

	public const int TargetBeAttackDamageSkillSrcFieldNumber = 29;

	private int TargetBeAttackDamageSkillSrc_;

	public const int SumNumberOfSkillNotInCDFieldNumber = 30;

	private static readonly FieldCodec<int> _repeated_SumNumberOfSkillNotInCD_codec = FieldCodec.ForInt32(242u);

	private RepeatedField<int> SumNumberOfSkillNotInCD_ = CommonFields.DefaultInts;

	public const int InCurrentContextSkillAffectTargetsFieldNumber = 31;

	private int InCurrentContextSkillAffectTargets_;

	public const int IsActionInitiatorFieldNumber = 32;

	private int IsActionInitiator_;

	public const int TargetIsCountlessTiesEndpointFieldNumber = 33;

	private int TargetIsCountlessTiesEndpoint_;

	public const int InCurrentContextSkillExtraLogicAffectTargetsFieldNumber = 34;

	private int InCurrentContextSkillExtraLogicAffectTargets_;

	public const int InCurrentContextSkillGridSelectFieldNumber = 35;

	private int InCurrentContextSkillGridSelect_;

	public const int IsActionEndFieldNumber = 36;

	private int IsActionEnd_;

	public const int IsBehindMeWhenDirectionSkillAttackFieldNumber = 37;

	private int IsBehindMeWhenDirectionSkillAttack_;

	public const int SumNumberOfSkillInCDFieldNumber = 38;

	private static readonly FieldCodec<int> _repeated_SumNumberOfSkillInCD_codec = FieldCodec.ForInt32(306u);

	private RepeatedField<int> SumNumberOfSkillInCD_ = CommonFields.DefaultInts;

	public const int TargetIsSrcActorOfThisBuffFieldNumber = 39;

	private int TargetIsSrcActorOfThisBuff_;

	public const int SetBufSrcAsFilterSrcFieldNumber = 40;

	private int SetBufSrcAsFilterSrc_;

	public const int IgnoreDeadFieldNumber = 41;

	private bool IgnoreDead_;

	public const int SignRestraintFieldNumber = 42;

	private int SignRestraint_;

	public const int ContainBufIDAndLevelFieldNumber = 43;

	private static readonly FieldCodec<int> _repeated_ContainBufIDAndLevel_codec = FieldCodec.ForInt32(346u);

	private RepeatedField<int> ContainBufIDAndLevel_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorBufTargetFilterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorBufTargetFilterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CastTargetFilterType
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
	public RepeatedField<BufTargetFilterTargetType> CastTargetFilterTypeList => CastTargetFilterTypeList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CastTargetFilterTypeParamList => CastTargetFilterTypeParamList_;

	[DebuggerNonUserCode]
	public bool IsIncludeSelf
	{
		get
		{
			return IsIncludeSelf_;
		}
		set
		{
			IsIncludeSelf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActorGender> Gender => Gender_;

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> ActorSign => ActorSign_;

	[DebuggerNonUserCode]
	public RepeatedField<EthnicType> Ethnic => Ethnic_;

	[DebuggerNonUserCode]
	public RepeatedField<CareerType> Career => Career_;

	[DebuggerNonUserCode]
	public RepeatedField<CliqueType> Clique => Clique_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GroundBuf => GroundBuf_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnGroundBuf => UnGroundBuf_;

	[DebuggerNonUserCode]
	public int MoveType
	{
		get
		{
			return MoveType_;
		}
		set
		{
			MoveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Compare2Target => Compare2Target_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Compare2TargetParams => Compare2TargetParams_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CharPropCompare2Target => CharPropCompare2Target_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ContainsBufCategory => ContainsBufCategory_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnContainsBufCategory => UnContainsBufCategory_;

	[DebuggerNonUserCode]
	public int ContainBufID
	{
		get
		{
			return ContainBufID_;
		}
		set
		{
			ContainBufID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnContainBufID
	{
		get
		{
			return UnContainBufID_;
		}
		set
		{
			UnContainBufID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HpPercent => HpPercent_;

	[DebuggerNonUserCode]
	public int SortProp
	{
		get
		{
			return SortProp_;
		}
		set
		{
			SortProp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortOrder
	{
		get
		{
			return SortOrder_;
		}
		set
		{
			SortOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ContainBufIDAndIsAttachBySelf
	{
		get
		{
			return ContainBufIDAndIsAttachBySelf_;
		}
		set
		{
			ContainBufIDAndIsAttachBySelf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnContainBufIDAndIsAttachBySelf
	{
		get
		{
			return UnContainBufIDAndIsAttachBySelf_;
		}
		set
		{
			UnContainBufIDAndIsAttachBySelf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCheckTargetBeAttackDamageFlag
	{
		get
		{
			return IsCheckTargetBeAttackDamageFlag_;
		}
		set
		{
			IsCheckTargetBeAttackDamageFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetBeAttackDamageFlagCond
	{
		get
		{
			return TargetBeAttackDamageFlagCond_;
		}
		set
		{
			TargetBeAttackDamageFlagCond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetBeAttackDamageSkillSrc
	{
		get
		{
			return TargetBeAttackDamageSkillSrc_;
		}
		set
		{
			TargetBeAttackDamageSkillSrc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SumNumberOfSkillNotInCD => SumNumberOfSkillNotInCD_;

	[DebuggerNonUserCode]
	public int InCurrentContextSkillAffectTargets
	{
		get
		{
			return InCurrentContextSkillAffectTargets_;
		}
		set
		{
			InCurrentContextSkillAffectTargets_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsActionInitiator
	{
		get
		{
			return IsActionInitiator_;
		}
		set
		{
			IsActionInitiator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetIsCountlessTiesEndpoint
	{
		get
		{
			return TargetIsCountlessTiesEndpoint_;
		}
		set
		{
			TargetIsCountlessTiesEndpoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InCurrentContextSkillExtraLogicAffectTargets
	{
		get
		{
			return InCurrentContextSkillExtraLogicAffectTargets_;
		}
		set
		{
			InCurrentContextSkillExtraLogicAffectTargets_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InCurrentContextSkillGridSelect
	{
		get
		{
			return InCurrentContextSkillGridSelect_;
		}
		set
		{
			InCurrentContextSkillGridSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsActionEnd
	{
		get
		{
			return IsActionEnd_;
		}
		set
		{
			IsActionEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsBehindMeWhenDirectionSkillAttack
	{
		get
		{
			return IsBehindMeWhenDirectionSkillAttack_;
		}
		set
		{
			IsBehindMeWhenDirectionSkillAttack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SumNumberOfSkillInCD => SumNumberOfSkillInCD_;

	[DebuggerNonUserCode]
	public int TargetIsSrcActorOfThisBuff
	{
		get
		{
			return TargetIsSrcActorOfThisBuff_;
		}
		set
		{
			TargetIsSrcActorOfThisBuff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SetBufSrcAsFilterSrc
	{
		get
		{
			return SetBufSrcAsFilterSrc_;
		}
		set
		{
			SetBufSrcAsFilterSrc_ = value;
		}
	}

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
	public int SignRestraint
	{
		get
		{
			return SignRestraint_;
		}
		set
		{
			SignRestraint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ContainBufIDAndLevel => ContainBufIDAndLevel_;

	[DebuggerNonUserCode]
	public ConfigDataActorBufTargetFilterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufTargetFilterInfo(ConfigDataActorBufTargetFilterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CastTargetFilterType_ = _1.CastTargetFilterType_;
		CastTargetFilterTypeList_ = _1.CastTargetFilterTypeList_.Clone();
		CastTargetFilterTypeParamList_ = _1.CastTargetFilterTypeParamList_.Clone();
		IsIncludeSelf_ = _1.IsIncludeSelf_;
		Gender_ = _1.Gender_.Clone();
		ActorSign_ = _1.ActorSign_.Clone();
		Ethnic_ = _1.Ethnic_.Clone();
		Career_ = _1.Career_.Clone();
		Clique_ = _1.Clique_.Clone();
		GroundBuf_ = _1.GroundBuf_.Clone();
		UnGroundBuf_ = _1.UnGroundBuf_.Clone();
		MoveType_ = _1.MoveType_;
		Compare2Target_ = _1.Compare2Target_.Clone();
		Compare2TargetParams_ = _1.Compare2TargetParams_.Clone();
		CharPropCompare2Target_ = _1.CharPropCompare2Target_.Clone();
		ContainsBufCategory_ = _1.ContainsBufCategory_.Clone();
		UnContainsBufCategory_ = _1.UnContainsBufCategory_.Clone();
		ContainBufID_ = _1.ContainBufID_;
		UnContainBufID_ = _1.UnContainBufID_;
		HpPercent_ = _1.HpPercent_.Clone();
		SortProp_ = _1.SortProp_;
		SortOrder_ = _1.SortOrder_;
		ContainBufIDAndIsAttachBySelf_ = _1.ContainBufIDAndIsAttachBySelf_;
		UnContainBufIDAndIsAttachBySelf_ = _1.UnContainBufIDAndIsAttachBySelf_;
		IsCheckTargetBeAttackDamageFlag_ = _1.IsCheckTargetBeAttackDamageFlag_;
		TargetBeAttackDamageFlagCond_ = _1.TargetBeAttackDamageFlagCond_;
		TargetBeAttackDamageSkillSrc_ = _1.TargetBeAttackDamageSkillSrc_;
		SumNumberOfSkillNotInCD_ = _1.SumNumberOfSkillNotInCD_.Clone();
		InCurrentContextSkillAffectTargets_ = _1.InCurrentContextSkillAffectTargets_;
		IsActionInitiator_ = _1.IsActionInitiator_;
		TargetIsCountlessTiesEndpoint_ = _1.TargetIsCountlessTiesEndpoint_;
		InCurrentContextSkillExtraLogicAffectTargets_ = _1.InCurrentContextSkillExtraLogicAffectTargets_;
		InCurrentContextSkillGridSelect_ = _1.InCurrentContextSkillGridSelect_;
		IsActionEnd_ = _1.IsActionEnd_;
		IsBehindMeWhenDirectionSkillAttack_ = _1.IsBehindMeWhenDirectionSkillAttack_;
		SumNumberOfSkillInCD_ = _1.SumNumberOfSkillInCD_.Clone();
		TargetIsSrcActorOfThisBuff_ = _1.TargetIsSrcActorOfThisBuff_;
		SetBufSrcAsFilterSrc_ = _1.SetBufSrcAsFilterSrc_;
		IgnoreDead_ = _1.IgnoreDead_;
		SignRestraint_ = _1.SignRestraint_;
		ContainBufIDAndLevel_ = _1.ContainBufIDAndLevel_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufTargetFilterInfo Clone()
	{
		return new ConfigDataActorBufTargetFilterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorBufTargetFilterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorBufTargetFilterInfo _1)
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
		if (CastTargetFilterType != _1.CastTargetFilterType)
		{
			return false;
		}
		if (!CastTargetFilterTypeList_.Equals(_1.CastTargetFilterTypeList_))
		{
			return false;
		}
		if (!CastTargetFilterTypeParamList_.Equals(_1.CastTargetFilterTypeParamList_))
		{
			return false;
		}
		if (IsIncludeSelf != _1.IsIncludeSelf)
		{
			return false;
		}
		if (!Gender_.Equals(_1.Gender_))
		{
			return false;
		}
		if (!ActorSign_.Equals(_1.ActorSign_))
		{
			return false;
		}
		if (!Ethnic_.Equals(_1.Ethnic_))
		{
			return false;
		}
		if (!Career_.Equals(_1.Career_))
		{
			return false;
		}
		if (!Clique_.Equals(_1.Clique_))
		{
			return false;
		}
		if (!GroundBuf_.Equals(_1.GroundBuf_))
		{
			return false;
		}
		if (!UnGroundBuf_.Equals(_1.UnGroundBuf_))
		{
			return false;
		}
		if (MoveType != _1.MoveType)
		{
			return false;
		}
		if (!Compare2Target_.Equals(_1.Compare2Target_))
		{
			return false;
		}
		if (!Compare2TargetParams_.Equals(_1.Compare2TargetParams_))
		{
			return false;
		}
		if (!CharPropCompare2Target_.Equals(_1.CharPropCompare2Target_))
		{
			return false;
		}
		if (!ContainsBufCategory_.Equals(_1.ContainsBufCategory_))
		{
			return false;
		}
		if (!UnContainsBufCategory_.Equals(_1.UnContainsBufCategory_))
		{
			return false;
		}
		if (ContainBufID != _1.ContainBufID)
		{
			return false;
		}
		if (UnContainBufID != _1.UnContainBufID)
		{
			return false;
		}
		if (!HpPercent_.Equals(_1.HpPercent_))
		{
			return false;
		}
		if (SortProp != _1.SortProp)
		{
			return false;
		}
		if (SortOrder != _1.SortOrder)
		{
			return false;
		}
		if (ContainBufIDAndIsAttachBySelf != _1.ContainBufIDAndIsAttachBySelf)
		{
			return false;
		}
		if (UnContainBufIDAndIsAttachBySelf != _1.UnContainBufIDAndIsAttachBySelf)
		{
			return false;
		}
		if (IsCheckTargetBeAttackDamageFlag != _1.IsCheckTargetBeAttackDamageFlag)
		{
			return false;
		}
		if (TargetBeAttackDamageFlagCond != _1.TargetBeAttackDamageFlagCond)
		{
			return false;
		}
		if (TargetBeAttackDamageSkillSrc != _1.TargetBeAttackDamageSkillSrc)
		{
			return false;
		}
		if (!SumNumberOfSkillNotInCD_.Equals(_1.SumNumberOfSkillNotInCD_))
		{
			return false;
		}
		if (InCurrentContextSkillAffectTargets != _1.InCurrentContextSkillAffectTargets)
		{
			return false;
		}
		if (IsActionInitiator != _1.IsActionInitiator)
		{
			return false;
		}
		if (TargetIsCountlessTiesEndpoint != _1.TargetIsCountlessTiesEndpoint)
		{
			return false;
		}
		if (InCurrentContextSkillExtraLogicAffectTargets != _1.InCurrentContextSkillExtraLogicAffectTargets)
		{
			return false;
		}
		if (InCurrentContextSkillGridSelect != _1.InCurrentContextSkillGridSelect)
		{
			return false;
		}
		if (IsActionEnd != _1.IsActionEnd)
		{
			return false;
		}
		if (IsBehindMeWhenDirectionSkillAttack != _1.IsBehindMeWhenDirectionSkillAttack)
		{
			return false;
		}
		if (!SumNumberOfSkillInCD_.Equals(_1.SumNumberOfSkillInCD_))
		{
			return false;
		}
		if (TargetIsSrcActorOfThisBuff != _1.TargetIsSrcActorOfThisBuff)
		{
			return false;
		}
		if (SetBufSrcAsFilterSrc != _1.SetBufSrcAsFilterSrc)
		{
			return false;
		}
		if (IgnoreDead != _1.IgnoreDead)
		{
			return false;
		}
		if (SignRestraint != _1.SignRestraint)
		{
			return false;
		}
		if (!ContainBufIDAndLevel_.Equals(_1.ContainBufIDAndLevel_))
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
		if (CastTargetFilterType != 0)
		{
			num ^= CastTargetFilterType.GetHashCode();
		}
		num ^= CastTargetFilterTypeList_.GetHashCode();
		num ^= CastTargetFilterTypeParamList_.GetHashCode();
		if (IsIncludeSelf)
		{
			num ^= IsIncludeSelf.GetHashCode();
		}
		num ^= Gender_.GetHashCode();
		num ^= ActorSign_.GetHashCode();
		num ^= Ethnic_.GetHashCode();
		num ^= Career_.GetHashCode();
		num ^= Clique_.GetHashCode();
		num ^= GroundBuf_.GetHashCode();
		num ^= UnGroundBuf_.GetHashCode();
		if (MoveType != 0)
		{
			num ^= MoveType.GetHashCode();
		}
		num ^= Compare2Target_.GetHashCode();
		num ^= Compare2TargetParams_.GetHashCode();
		num ^= CharPropCompare2Target_.GetHashCode();
		num ^= ContainsBufCategory_.GetHashCode();
		num ^= UnContainsBufCategory_.GetHashCode();
		if (ContainBufID != 0)
		{
			num ^= ContainBufID.GetHashCode();
		}
		if (UnContainBufID != 0)
		{
			num ^= UnContainBufID.GetHashCode();
		}
		num ^= HpPercent_.GetHashCode();
		if (SortProp != 0)
		{
			num ^= SortProp.GetHashCode();
		}
		if (SortOrder != 0)
		{
			num ^= SortOrder.GetHashCode();
		}
		if (ContainBufIDAndIsAttachBySelf != 0)
		{
			num ^= ContainBufIDAndIsAttachBySelf.GetHashCode();
		}
		if (UnContainBufIDAndIsAttachBySelf != 0)
		{
			num ^= UnContainBufIDAndIsAttachBySelf.GetHashCode();
		}
		if (IsCheckTargetBeAttackDamageFlag)
		{
			num ^= IsCheckTargetBeAttackDamageFlag.GetHashCode();
		}
		if (TargetBeAttackDamageFlagCond != 0)
		{
			num ^= TargetBeAttackDamageFlagCond.GetHashCode();
		}
		if (TargetBeAttackDamageSkillSrc != 0)
		{
			num ^= TargetBeAttackDamageSkillSrc.GetHashCode();
		}
		num ^= SumNumberOfSkillNotInCD_.GetHashCode();
		if (InCurrentContextSkillAffectTargets != 0)
		{
			num ^= InCurrentContextSkillAffectTargets.GetHashCode();
		}
		if (IsActionInitiator != 0)
		{
			num ^= IsActionInitiator.GetHashCode();
		}
		if (TargetIsCountlessTiesEndpoint != 0)
		{
			num ^= TargetIsCountlessTiesEndpoint.GetHashCode();
		}
		if (InCurrentContextSkillExtraLogicAffectTargets != 0)
		{
			num ^= InCurrentContextSkillExtraLogicAffectTargets.GetHashCode();
		}
		if (InCurrentContextSkillGridSelect != 0)
		{
			num ^= InCurrentContextSkillGridSelect.GetHashCode();
		}
		if (IsActionEnd != 0)
		{
			num ^= IsActionEnd.GetHashCode();
		}
		if (IsBehindMeWhenDirectionSkillAttack != 0)
		{
			num ^= IsBehindMeWhenDirectionSkillAttack.GetHashCode();
		}
		num ^= SumNumberOfSkillInCD_.GetHashCode();
		if (TargetIsSrcActorOfThisBuff != 0)
		{
			num ^= TargetIsSrcActorOfThisBuff.GetHashCode();
		}
		if (SetBufSrcAsFilterSrc != 0)
		{
			num ^= SetBufSrcAsFilterSrc.GetHashCode();
		}
		if (IgnoreDead)
		{
			num ^= IgnoreDead.GetHashCode();
		}
		if (SignRestraint != 0)
		{
			num ^= SignRestraint.GetHashCode();
		}
		num ^= ContainBufIDAndLevel_.GetHashCode();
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
		if (CastTargetFilterType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CastTargetFilterType);
		}
		CastTargetFilterTypeList_.WriteTo(_1, _repeated_CastTargetFilterTypeList_codec);
		CastTargetFilterTypeParamList_.WriteTo(_1, _repeated_CastTargetFilterTypeParamList_codec);
		if (IsIncludeSelf)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsIncludeSelf);
		}
		Gender_.WriteTo(_1, _repeated_Gender_codec);
		ActorSign_.WriteTo(_1, _repeated_ActorSign_codec);
		Ethnic_.WriteTo(_1, _repeated_Ethnic_codec);
		Career_.WriteTo(_1, _repeated_Career_codec);
		Clique_.WriteTo(_1, _repeated_Clique_codec);
		GroundBuf_.WriteTo(_1, _repeated_GroundBuf_codec);
		UnGroundBuf_.WriteTo(_1, _repeated_UnGroundBuf_codec);
		if (MoveType != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(MoveType);
		}
		Compare2Target_.WriteTo(_1, _repeated_Compare2Target_codec);
		Compare2TargetParams_.WriteTo(_1, _repeated_Compare2TargetParams_codec);
		CharPropCompare2Target_.WriteTo(_1, _repeated_CharPropCompare2Target_codec);
		ContainsBufCategory_.WriteTo(_1, _repeated_ContainsBufCategory_codec);
		UnContainsBufCategory_.WriteTo(_1, _repeated_UnContainsBufCategory_codec);
		if (ContainBufID != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(ContainBufID);
		}
		if (UnContainBufID != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(UnContainBufID);
		}
		HpPercent_.WriteTo(_1, _repeated_HpPercent_codec);
		if (SortProp != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(SortProp);
		}
		if (SortOrder != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(SortOrder);
		}
		if (ContainBufIDAndIsAttachBySelf != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(ContainBufIDAndIsAttachBySelf);
		}
		if (UnContainBufIDAndIsAttachBySelf != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(UnContainBufIDAndIsAttachBySelf);
		}
		if (IsCheckTargetBeAttackDamageFlag)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteBool(IsCheckTargetBeAttackDamageFlag);
		}
		if (TargetBeAttackDamageFlagCond != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(TargetBeAttackDamageFlagCond);
		}
		if (TargetBeAttackDamageSkillSrc != 0)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt32(TargetBeAttackDamageSkillSrc);
		}
		SumNumberOfSkillNotInCD_.WriteTo(_1, _repeated_SumNumberOfSkillNotInCD_codec);
		if (InCurrentContextSkillAffectTargets != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(InCurrentContextSkillAffectTargets);
		}
		if (IsActionInitiator != 0)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteInt32(IsActionInitiator);
		}
		if (TargetIsCountlessTiesEndpoint != 0)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteInt32(TargetIsCountlessTiesEndpoint);
		}
		if (InCurrentContextSkillExtraLogicAffectTargets != 0)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteInt32(InCurrentContextSkillExtraLogicAffectTargets);
		}
		if (InCurrentContextSkillGridSelect != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(InCurrentContextSkillGridSelect);
		}
		if (IsActionEnd != 0)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt32(IsActionEnd);
		}
		if (IsBehindMeWhenDirectionSkillAttack != 0)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteInt32(IsBehindMeWhenDirectionSkillAttack);
		}
		SumNumberOfSkillInCD_.WriteTo(_1, _repeated_SumNumberOfSkillInCD_codec);
		if (TargetIsSrcActorOfThisBuff != 0)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteInt32(TargetIsSrcActorOfThisBuff);
		}
		if (SetBufSrcAsFilterSrc != 0)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteInt32(SetBufSrcAsFilterSrc);
		}
		if (IgnoreDead)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteBool(IgnoreDead);
		}
		if (SignRestraint != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(SignRestraint);
		}
		ContainBufIDAndLevel_.WriteTo(_1, _repeated_ContainBufIDAndLevel_codec);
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
		if (CastTargetFilterType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CastTargetFilterType);
		}
		num += CastTargetFilterTypeList_.CalculateSize(_repeated_CastTargetFilterTypeList_codec);
		num += CastTargetFilterTypeParamList_.CalculateSize(_repeated_CastTargetFilterTypeParamList_codec);
		if (IsIncludeSelf)
		{
			num += 2;
		}
		num += Gender_.CalculateSize(_repeated_Gender_codec);
		num += ActorSign_.CalculateSize(_repeated_ActorSign_codec);
		num += Ethnic_.CalculateSize(_repeated_Ethnic_codec);
		num += Career_.CalculateSize(_repeated_Career_codec);
		num += Clique_.CalculateSize(_repeated_Clique_codec);
		num += GroundBuf_.CalculateSize(_repeated_GroundBuf_codec);
		num += UnGroundBuf_.CalculateSize(_repeated_UnGroundBuf_codec);
		if (MoveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveType);
		}
		num += Compare2Target_.CalculateSize(_repeated_Compare2Target_codec);
		num += Compare2TargetParams_.CalculateSize(_repeated_Compare2TargetParams_codec);
		num += CharPropCompare2Target_.CalculateSize(_repeated_CharPropCompare2Target_codec);
		num += ContainsBufCategory_.CalculateSize(_repeated_ContainsBufCategory_codec);
		num += UnContainsBufCategory_.CalculateSize(_repeated_UnContainsBufCategory_codec);
		if (ContainBufID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ContainBufID);
		}
		if (UnContainBufID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UnContainBufID);
		}
		num += HpPercent_.CalculateSize(_repeated_HpPercent_codec);
		if (SortProp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SortProp);
		}
		if (SortOrder != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SortOrder);
		}
		if (ContainBufIDAndIsAttachBySelf != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ContainBufIDAndIsAttachBySelf);
		}
		if (UnContainBufIDAndIsAttachBySelf != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UnContainBufIDAndIsAttachBySelf);
		}
		if (IsCheckTargetBeAttackDamageFlag)
		{
			num += 3;
		}
		if (TargetBeAttackDamageFlagCond != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TargetBeAttackDamageFlagCond);
		}
		if (TargetBeAttackDamageSkillSrc != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TargetBeAttackDamageSkillSrc);
		}
		num += SumNumberOfSkillNotInCD_.CalculateSize(_repeated_SumNumberOfSkillNotInCD_codec);
		if (InCurrentContextSkillAffectTargets != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InCurrentContextSkillAffectTargets);
		}
		if (IsActionInitiator != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IsActionInitiator);
		}
		if (TargetIsCountlessTiesEndpoint != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TargetIsCountlessTiesEndpoint);
		}
		if (InCurrentContextSkillExtraLogicAffectTargets != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InCurrentContextSkillExtraLogicAffectTargets);
		}
		if (InCurrentContextSkillGridSelect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InCurrentContextSkillGridSelect);
		}
		if (IsActionEnd != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IsActionEnd);
		}
		if (IsBehindMeWhenDirectionSkillAttack != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IsBehindMeWhenDirectionSkillAttack);
		}
		num += SumNumberOfSkillInCD_.CalculateSize(_repeated_SumNumberOfSkillInCD_codec);
		if (TargetIsSrcActorOfThisBuff != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TargetIsSrcActorOfThisBuff);
		}
		if (SetBufSrcAsFilterSrc != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SetBufSrcAsFilterSrc);
		}
		if (IgnoreDead)
		{
			num += 3;
		}
		if (SignRestraint != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SignRestraint);
		}
		num += ContainBufIDAndLevel_.CalculateSize(_repeated_ContainBufIDAndLevel_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorBufTargetFilterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CastTargetFilterType != 0)
		{
			CastTargetFilterType = _1.CastTargetFilterType;
		}
		if (CastTargetFilterTypeList_ == CommonFields.DefaultBufTargetFilterTargetTypes)
		{
			CastTargetFilterTypeList_ = CommonFields.TempBufTargetFilterTargetTypes;
			CastTargetFilterTypeList_.Add(_1.CastTargetFilterTypeList_);
			if (CastTargetFilterTypeList_.Count != 0)
			{
				CommonFields.TempBufTargetFilterTargetTypes = new RepeatedField<BufTargetFilterTargetType>();
			}
			else
			{
				CastTargetFilterTypeList_ = CommonFields.DefaultBufTargetFilterTargetTypes;
			}
		}
		else
		{
			CastTargetFilterTypeList_.Add(_1.CastTargetFilterTypeList_);
		}
		if (CastTargetFilterTypeParamList_ == CommonFields.DefaultInts)
		{
			CastTargetFilterTypeParamList_ = CommonFields.TempInts;
			CastTargetFilterTypeParamList_.Add(_1.CastTargetFilterTypeParamList_);
			if (CastTargetFilterTypeParamList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CastTargetFilterTypeParamList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CastTargetFilterTypeParamList_.Add(_1.CastTargetFilterTypeParamList_);
		}
		if (_1.IsIncludeSelf)
		{
			IsIncludeSelf = _1.IsIncludeSelf;
		}
		if (Gender_ == CommonFields.DefaultActorGenders)
		{
			Gender_ = CommonFields.TempActorGenders;
			Gender_.Add(_1.Gender_);
			if (Gender_.Count != 0)
			{
				CommonFields.TempActorGenders = new RepeatedField<ActorGender>();
			}
			else
			{
				Gender_ = CommonFields.DefaultActorGenders;
			}
		}
		else
		{
			Gender_.Add(_1.Gender_);
		}
		if (ActorSign_ == CommonFields.DefaultActorSigns)
		{
			ActorSign_ = CommonFields.TempActorSigns;
			ActorSign_.Add(_1.ActorSign_);
			if (ActorSign_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				ActorSign_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			ActorSign_.Add(_1.ActorSign_);
		}
		if (Ethnic_ == CommonFields.DefaultEthnicTypes)
		{
			Ethnic_ = CommonFields.TempEthnicTypes;
			Ethnic_.Add(_1.Ethnic_);
			if (Ethnic_.Count != 0)
			{
				CommonFields.TempEthnicTypes = new RepeatedField<EthnicType>();
			}
			else
			{
				Ethnic_ = CommonFields.DefaultEthnicTypes;
			}
		}
		else
		{
			Ethnic_.Add(_1.Ethnic_);
		}
		if (Career_ == CommonFields.DefaultCareerTypes)
		{
			Career_ = CommonFields.TempCareerTypes;
			Career_.Add(_1.Career_);
			if (Career_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				Career_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			Career_.Add(_1.Career_);
		}
		if (Clique_ == CommonFields.DefaultCliqueTypes)
		{
			Clique_ = CommonFields.TempCliqueTypes;
			Clique_.Add(_1.Clique_);
			if (Clique_.Count != 0)
			{
				CommonFields.TempCliqueTypes = new RepeatedField<CliqueType>();
			}
			else
			{
				Clique_ = CommonFields.DefaultCliqueTypes;
			}
		}
		else
		{
			Clique_.Add(_1.Clique_);
		}
		if (GroundBuf_ == CommonFields.DefaultInts)
		{
			GroundBuf_ = CommonFields.TempInts;
			GroundBuf_.Add(_1.GroundBuf_);
			if (GroundBuf_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GroundBuf_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GroundBuf_.Add(_1.GroundBuf_);
		}
		if (UnGroundBuf_ == CommonFields.DefaultInts)
		{
			UnGroundBuf_ = CommonFields.TempInts;
			UnGroundBuf_.Add(_1.UnGroundBuf_);
			if (UnGroundBuf_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnGroundBuf_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnGroundBuf_.Add(_1.UnGroundBuf_);
		}
		if (_1.MoveType != 0)
		{
			MoveType = _1.MoveType;
		}
		if (Compare2Target_ == CommonFields.DefaultInts)
		{
			Compare2Target_ = CommonFields.TempInts;
			Compare2Target_.Add(_1.Compare2Target_);
			if (Compare2Target_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Compare2Target_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Compare2Target_.Add(_1.Compare2Target_);
		}
		if (Compare2TargetParams_ == CommonFields.DefaultInts)
		{
			Compare2TargetParams_ = CommonFields.TempInts;
			Compare2TargetParams_.Add(_1.Compare2TargetParams_);
			if (Compare2TargetParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Compare2TargetParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Compare2TargetParams_.Add(_1.Compare2TargetParams_);
		}
		if (CharPropCompare2Target_ == CommonFields.DefaultInts)
		{
			CharPropCompare2Target_ = CommonFields.TempInts;
			CharPropCompare2Target_.Add(_1.CharPropCompare2Target_);
			if (CharPropCompare2Target_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharPropCompare2Target_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharPropCompare2Target_.Add(_1.CharPropCompare2Target_);
		}
		if (ContainsBufCategory_ == CommonFields.DefaultInts)
		{
			ContainsBufCategory_ = CommonFields.TempInts;
			ContainsBufCategory_.Add(_1.ContainsBufCategory_);
			if (ContainsBufCategory_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ContainsBufCategory_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ContainsBufCategory_.Add(_1.ContainsBufCategory_);
		}
		if (UnContainsBufCategory_ == CommonFields.DefaultInts)
		{
			UnContainsBufCategory_ = CommonFields.TempInts;
			UnContainsBufCategory_.Add(_1.UnContainsBufCategory_);
			if (UnContainsBufCategory_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnContainsBufCategory_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnContainsBufCategory_.Add(_1.UnContainsBufCategory_);
		}
		if (_1.ContainBufID != 0)
		{
			ContainBufID = _1.ContainBufID;
		}
		if (_1.UnContainBufID != 0)
		{
			UnContainBufID = _1.UnContainBufID;
		}
		if (HpPercent_ == CommonFields.DefaultInts)
		{
			HpPercent_ = CommonFields.TempInts;
			HpPercent_.Add(_1.HpPercent_);
			if (HpPercent_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HpPercent_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HpPercent_.Add(_1.HpPercent_);
		}
		if (_1.SortProp != 0)
		{
			SortProp = _1.SortProp;
		}
		if (_1.SortOrder != 0)
		{
			SortOrder = _1.SortOrder;
		}
		if (_1.ContainBufIDAndIsAttachBySelf != 0)
		{
			ContainBufIDAndIsAttachBySelf = _1.ContainBufIDAndIsAttachBySelf;
		}
		if (_1.UnContainBufIDAndIsAttachBySelf != 0)
		{
			UnContainBufIDAndIsAttachBySelf = _1.UnContainBufIDAndIsAttachBySelf;
		}
		if (_1.IsCheckTargetBeAttackDamageFlag)
		{
			IsCheckTargetBeAttackDamageFlag = _1.IsCheckTargetBeAttackDamageFlag;
		}
		if (_1.TargetBeAttackDamageFlagCond != 0)
		{
			TargetBeAttackDamageFlagCond = _1.TargetBeAttackDamageFlagCond;
		}
		if (_1.TargetBeAttackDamageSkillSrc != 0)
		{
			TargetBeAttackDamageSkillSrc = _1.TargetBeAttackDamageSkillSrc;
		}
		if (SumNumberOfSkillNotInCD_ == CommonFields.DefaultInts)
		{
			SumNumberOfSkillNotInCD_ = CommonFields.TempInts;
			SumNumberOfSkillNotInCD_.Add(_1.SumNumberOfSkillNotInCD_);
			if (SumNumberOfSkillNotInCD_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SumNumberOfSkillNotInCD_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SumNumberOfSkillNotInCD_.Add(_1.SumNumberOfSkillNotInCD_);
		}
		if (_1.InCurrentContextSkillAffectTargets != 0)
		{
			InCurrentContextSkillAffectTargets = _1.InCurrentContextSkillAffectTargets;
		}
		if (_1.IsActionInitiator != 0)
		{
			IsActionInitiator = _1.IsActionInitiator;
		}
		if (_1.TargetIsCountlessTiesEndpoint != 0)
		{
			TargetIsCountlessTiesEndpoint = _1.TargetIsCountlessTiesEndpoint;
		}
		if (_1.InCurrentContextSkillExtraLogicAffectTargets != 0)
		{
			InCurrentContextSkillExtraLogicAffectTargets = _1.InCurrentContextSkillExtraLogicAffectTargets;
		}
		if (_1.InCurrentContextSkillGridSelect != 0)
		{
			InCurrentContextSkillGridSelect = _1.InCurrentContextSkillGridSelect;
		}
		if (_1.IsActionEnd != 0)
		{
			IsActionEnd = _1.IsActionEnd;
		}
		if (_1.IsBehindMeWhenDirectionSkillAttack != 0)
		{
			IsBehindMeWhenDirectionSkillAttack = _1.IsBehindMeWhenDirectionSkillAttack;
		}
		if (SumNumberOfSkillInCD_ == CommonFields.DefaultInts)
		{
			SumNumberOfSkillInCD_ = CommonFields.TempInts;
			SumNumberOfSkillInCD_.Add(_1.SumNumberOfSkillInCD_);
			if (SumNumberOfSkillInCD_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SumNumberOfSkillInCD_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SumNumberOfSkillInCD_.Add(_1.SumNumberOfSkillInCD_);
		}
		if (_1.TargetIsSrcActorOfThisBuff != 0)
		{
			TargetIsSrcActorOfThisBuff = _1.TargetIsSrcActorOfThisBuff;
		}
		if (_1.SetBufSrcAsFilterSrc != 0)
		{
			SetBufSrcAsFilterSrc = _1.SetBufSrcAsFilterSrc;
		}
		if (_1.IgnoreDead)
		{
			IgnoreDead = _1.IgnoreDead;
		}
		if (_1.SignRestraint != 0)
		{
			SignRestraint = _1.SignRestraint;
		}
		if (ContainBufIDAndLevel_ == CommonFields.DefaultInts)
		{
			ContainBufIDAndLevel_ = CommonFields.TempInts;
			ContainBufIDAndLevel_.Add(_1.ContainBufIDAndLevel_);
			if (ContainBufIDAndLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ContainBufIDAndLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ContainBufIDAndLevel_.Add(_1.ContainBufIDAndLevel_);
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
				CastTargetFilterType = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (CastTargetFilterTypeList_ == CommonFields.DefaultBufTargetFilterTargetTypes)
				{
					CastTargetFilterTypeList_ = CommonFields.TempBufTargetFilterTargetTypes;
					CastTargetFilterTypeList_.AddEntriesFrom(_1, _repeated_CastTargetFilterTypeList_codec);
					if (CastTargetFilterTypeList_.Count != 0)
					{
						CommonFields.TempBufTargetFilterTargetTypes = new RepeatedField<BufTargetFilterTargetType>();
					}
					else
					{
						CastTargetFilterTypeList_ = CommonFields.DefaultBufTargetFilterTargetTypes;
					}
				}
				else
				{
					CastTargetFilterTypeList_.AddEntriesFrom(_1, _repeated_CastTargetFilterTypeList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (CastTargetFilterTypeParamList_ == CommonFields.DefaultInts)
				{
					CastTargetFilterTypeParamList_ = CommonFields.TempInts;
					CastTargetFilterTypeParamList_.AddEntriesFrom(_1, _repeated_CastTargetFilterTypeParamList_codec);
					if (CastTargetFilterTypeParamList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CastTargetFilterTypeParamList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CastTargetFilterTypeParamList_.AddEntriesFrom(_1, _repeated_CastTargetFilterTypeParamList_codec);
				}
				break;
			case 48u:
				IsIncludeSelf = _1.ReadBool();
				break;
			case 56u:
			case 58u:
				if (Gender_ == CommonFields.DefaultActorGenders)
				{
					Gender_ = CommonFields.TempActorGenders;
					Gender_.AddEntriesFrom(_1, _repeated_Gender_codec);
					if (Gender_.Count != 0)
					{
						CommonFields.TempActorGenders = new RepeatedField<ActorGender>();
					}
					else
					{
						Gender_ = CommonFields.DefaultActorGenders;
					}
				}
				else
				{
					Gender_.AddEntriesFrom(_1, _repeated_Gender_codec);
				}
				break;
			case 64u:
			case 66u:
				if (ActorSign_ == CommonFields.DefaultActorSigns)
				{
					ActorSign_ = CommonFields.TempActorSigns;
					ActorSign_.AddEntriesFrom(_1, _repeated_ActorSign_codec);
					if (ActorSign_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						ActorSign_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					ActorSign_.AddEntriesFrom(_1, _repeated_ActorSign_codec);
				}
				break;
			case 72u:
			case 74u:
				if (Ethnic_ == CommonFields.DefaultEthnicTypes)
				{
					Ethnic_ = CommonFields.TempEthnicTypes;
					Ethnic_.AddEntriesFrom(_1, _repeated_Ethnic_codec);
					if (Ethnic_.Count != 0)
					{
						CommonFields.TempEthnicTypes = new RepeatedField<EthnicType>();
					}
					else
					{
						Ethnic_ = CommonFields.DefaultEthnicTypes;
					}
				}
				else
				{
					Ethnic_.AddEntriesFrom(_1, _repeated_Ethnic_codec);
				}
				break;
			case 80u:
			case 82u:
				if (Career_ == CommonFields.DefaultCareerTypes)
				{
					Career_ = CommonFields.TempCareerTypes;
					Career_.AddEntriesFrom(_1, _repeated_Career_codec);
					if (Career_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						Career_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					Career_.AddEntriesFrom(_1, _repeated_Career_codec);
				}
				break;
			case 88u:
			case 90u:
				if (Clique_ == CommonFields.DefaultCliqueTypes)
				{
					Clique_ = CommonFields.TempCliqueTypes;
					Clique_.AddEntriesFrom(_1, _repeated_Clique_codec);
					if (Clique_.Count != 0)
					{
						CommonFields.TempCliqueTypes = new RepeatedField<CliqueType>();
					}
					else
					{
						Clique_ = CommonFields.DefaultCliqueTypes;
					}
				}
				else
				{
					Clique_.AddEntriesFrom(_1, _repeated_Clique_codec);
				}
				break;
			case 96u:
			case 98u:
				if (GroundBuf_ == CommonFields.DefaultInts)
				{
					GroundBuf_ = CommonFields.TempInts;
					GroundBuf_.AddEntriesFrom(_1, _repeated_GroundBuf_codec);
					if (GroundBuf_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GroundBuf_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GroundBuf_.AddEntriesFrom(_1, _repeated_GroundBuf_codec);
				}
				break;
			case 104u:
			case 106u:
				if (UnGroundBuf_ == CommonFields.DefaultInts)
				{
					UnGroundBuf_ = CommonFields.TempInts;
					UnGroundBuf_.AddEntriesFrom(_1, _repeated_UnGroundBuf_codec);
					if (UnGroundBuf_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnGroundBuf_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnGroundBuf_.AddEntriesFrom(_1, _repeated_UnGroundBuf_codec);
				}
				break;
			case 112u:
				MoveType = _1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (Compare2Target_ == CommonFields.DefaultInts)
				{
					Compare2Target_ = CommonFields.TempInts;
					Compare2Target_.AddEntriesFrom(_1, _repeated_Compare2Target_codec);
					if (Compare2Target_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Compare2Target_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Compare2Target_.AddEntriesFrom(_1, _repeated_Compare2Target_codec);
				}
				break;
			case 128u:
			case 130u:
				if (Compare2TargetParams_ == CommonFields.DefaultInts)
				{
					Compare2TargetParams_ = CommonFields.TempInts;
					Compare2TargetParams_.AddEntriesFrom(_1, _repeated_Compare2TargetParams_codec);
					if (Compare2TargetParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Compare2TargetParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Compare2TargetParams_.AddEntriesFrom(_1, _repeated_Compare2TargetParams_codec);
				}
				break;
			case 136u:
			case 138u:
				if (CharPropCompare2Target_ == CommonFields.DefaultInts)
				{
					CharPropCompare2Target_ = CommonFields.TempInts;
					CharPropCompare2Target_.AddEntriesFrom(_1, _repeated_CharPropCompare2Target_codec);
					if (CharPropCompare2Target_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharPropCompare2Target_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharPropCompare2Target_.AddEntriesFrom(_1, _repeated_CharPropCompare2Target_codec);
				}
				break;
			case 144u:
			case 146u:
				if (ContainsBufCategory_ == CommonFields.DefaultInts)
				{
					ContainsBufCategory_ = CommonFields.TempInts;
					ContainsBufCategory_.AddEntriesFrom(_1, _repeated_ContainsBufCategory_codec);
					if (ContainsBufCategory_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ContainsBufCategory_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ContainsBufCategory_.AddEntriesFrom(_1, _repeated_ContainsBufCategory_codec);
				}
				break;
			case 152u:
			case 154u:
				if (UnContainsBufCategory_ == CommonFields.DefaultInts)
				{
					UnContainsBufCategory_ = CommonFields.TempInts;
					UnContainsBufCategory_.AddEntriesFrom(_1, _repeated_UnContainsBufCategory_codec);
					if (UnContainsBufCategory_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnContainsBufCategory_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnContainsBufCategory_.AddEntriesFrom(_1, _repeated_UnContainsBufCategory_codec);
				}
				break;
			case 160u:
				ContainBufID = _1.ReadInt32();
				break;
			case 168u:
				UnContainBufID = _1.ReadInt32();
				break;
			case 176u:
			case 178u:
				if (HpPercent_ == CommonFields.DefaultInts)
				{
					HpPercent_ = CommonFields.TempInts;
					HpPercent_.AddEntriesFrom(_1, _repeated_HpPercent_codec);
					if (HpPercent_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HpPercent_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HpPercent_.AddEntriesFrom(_1, _repeated_HpPercent_codec);
				}
				break;
			case 184u:
				SortProp = _1.ReadInt32();
				break;
			case 192u:
				SortOrder = _1.ReadInt32();
				break;
			case 200u:
				ContainBufIDAndIsAttachBySelf = _1.ReadInt32();
				break;
			case 208u:
				UnContainBufIDAndIsAttachBySelf = _1.ReadInt32();
				break;
			case 216u:
				IsCheckTargetBeAttackDamageFlag = _1.ReadBool();
				break;
			case 224u:
				TargetBeAttackDamageFlagCond = _1.ReadInt32();
				break;
			case 232u:
				TargetBeAttackDamageSkillSrc = _1.ReadInt32();
				break;
			case 240u:
			case 242u:
				if (SumNumberOfSkillNotInCD_ == CommonFields.DefaultInts)
				{
					SumNumberOfSkillNotInCD_ = CommonFields.TempInts;
					SumNumberOfSkillNotInCD_.AddEntriesFrom(_1, _repeated_SumNumberOfSkillNotInCD_codec);
					if (SumNumberOfSkillNotInCD_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SumNumberOfSkillNotInCD_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SumNumberOfSkillNotInCD_.AddEntriesFrom(_1, _repeated_SumNumberOfSkillNotInCD_codec);
				}
				break;
			case 248u:
				InCurrentContextSkillAffectTargets = _1.ReadInt32();
				break;
			case 256u:
				IsActionInitiator = _1.ReadInt32();
				break;
			case 264u:
				TargetIsCountlessTiesEndpoint = _1.ReadInt32();
				break;
			case 272u:
				InCurrentContextSkillExtraLogicAffectTargets = _1.ReadInt32();
				break;
			case 280u:
				InCurrentContextSkillGridSelect = _1.ReadInt32();
				break;
			case 288u:
				IsActionEnd = _1.ReadInt32();
				break;
			case 296u:
				IsBehindMeWhenDirectionSkillAttack = _1.ReadInt32();
				break;
			case 304u:
			case 306u:
				if (SumNumberOfSkillInCD_ == CommonFields.DefaultInts)
				{
					SumNumberOfSkillInCD_ = CommonFields.TempInts;
					SumNumberOfSkillInCD_.AddEntriesFrom(_1, _repeated_SumNumberOfSkillInCD_codec);
					if (SumNumberOfSkillInCD_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SumNumberOfSkillInCD_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SumNumberOfSkillInCD_.AddEntriesFrom(_1, _repeated_SumNumberOfSkillInCD_codec);
				}
				break;
			case 312u:
				TargetIsSrcActorOfThisBuff = _1.ReadInt32();
				break;
			case 320u:
				SetBufSrcAsFilterSrc = _1.ReadInt32();
				break;
			case 328u:
				IgnoreDead = _1.ReadBool();
				break;
			case 336u:
				SignRestraint = _1.ReadInt32();
				break;
			case 344u:
			case 346u:
				if (ContainBufIDAndLevel_ == CommonFields.DefaultInts)
				{
					ContainBufIDAndLevel_ = CommonFields.TempInts;
					ContainBufIDAndLevel_.AddEntriesFrom(_1, _repeated_ContainBufIDAndLevel_codec);
					if (ContainBufIDAndLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ContainBufIDAndLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ContainBufIDAndLevel_.AddEntriesFrom(_1, _repeated_ContainBufIDAndLevel_codec);
				}
				break;
			}
		}
	}
}
