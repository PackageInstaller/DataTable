using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFacilitieStateInfo : IMessage<ConfigDataFacilitieStateInfo>, IMessage, IEquatable<ConfigDataFacilitieStateInfo>, IDeepCloneable<ConfigDataFacilitieStateInfo>
{
	private static readonly MessageParser<ConfigDataFacilitieStateInfo> _parser = new MessageParser<ConfigDataFacilitieStateInfo>(() => new ConfigDataFacilitieStateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TriggerFuncTpFieldNumber = 3;

	private TriggerFuncType TriggerFuncTp_;

	public const int FluenceScopeByBufRangeToFormFieldNumber = 4;

	private int FluenceScopeByBufRangeToForm_;

	public const int FluenceScopeFieldNumber = 5;

	private int FluenceScope_;

	public const int ValidFluenceTargetFieldNumber = 6;

	private int ValidFluenceTarget_;

	public const int FluenceBufIdFieldNumber = 7;

	private int FluenceBufId_;

	public const int TriggerUseFluenceScopeFieldNumber = 8;

	private bool TriggerUseFluenceScope_;

	public const int TriggerCampFieldNumber = 9;

	private bool TriggerCamp_;

	public const int CanBeSkillTargetFieldNumber = 10;

	private int CanBeSkillTarget_;

	public const int ValidCampFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_ValidCamp_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> ValidCamp_ = CommonFields.DefaultInts;

	public const int ValidSignFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_ValidSign_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> ValidSign_ = CommonFields.DefaultInts;

	public const int ValidTargetFieldNumber = 13;

	private int ValidTarget_;

	public const int DurabilityFieldNumber = 14;

	private int Durability_;

	public const int TriggerCountFieldNumber = 15;

	private int TriggerCount_;

	public const int TriggerToStateFieldNumber = 16;

	private int TriggerToState_;

	public const int VanishToStateFieldNumber = 17;

	private int VanishToState_;

	public const int BuffListFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_BuffList_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> BuffList_ = CommonFields.DefaultInts;

	public const int KeepBuffListWhenChangeStateFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_KeepBuffListWhenChangeState_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> KeepBuffListWhenChangeState_ = CommonFields.DefaultInts;

	public const int GridModifyFieldNumber = 20;

	private int GridModify_;

	public const int AnimationFieldNumber = 21;

	private string Animation_ = "";

	public const int AIMoveWeightFieldNumber = 22;

	private int AIMoveWeight_;

	public const int InVisibleFieldNumber = 23;

	private bool InVisible_;

	public const int IconFieldNumber = 24;

	private string Icon_ = "";

	public const int EffectScopeFieldNumber = 25;

	private bool EffectScope_;

	public const int NameDescStrKeyFieldNumber = 26;

	private string NameDescStrKey_ = "";

	public const int BuffDescStrKeyFieldNumber = 27;

	private string BuffDescStrKey_ = "";

	public const int DescDynamicStrKeyFieldNumber = 28;

	private string DescDynamicStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFacilitieStateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFacilitieStateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TriggerFuncType TriggerFuncTp
	{
		get
		{
			return TriggerFuncTp_;
		}
		set
		{
			TriggerFuncTp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FluenceScopeByBufRangeToForm
	{
		get
		{
			return FluenceScopeByBufRangeToForm_;
		}
		set
		{
			FluenceScopeByBufRangeToForm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FluenceScope
	{
		get
		{
			return FluenceScope_;
		}
		set
		{
			FluenceScope_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ValidFluenceTarget
	{
		get
		{
			return ValidFluenceTarget_;
		}
		set
		{
			ValidFluenceTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FluenceBufId
	{
		get
		{
			return FluenceBufId_;
		}
		set
		{
			FluenceBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TriggerUseFluenceScope
	{
		get
		{
			return TriggerUseFluenceScope_;
		}
		set
		{
			TriggerUseFluenceScope_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TriggerCamp
	{
		get
		{
			return TriggerCamp_;
		}
		set
		{
			TriggerCamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanBeSkillTarget
	{
		get
		{
			return CanBeSkillTarget_;
		}
		set
		{
			CanBeSkillTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ValidCamp => ValidCamp_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ValidSign => ValidSign_;

	[DebuggerNonUserCode]
	public int ValidTarget
	{
		get
		{
			return ValidTarget_;
		}
		set
		{
			ValidTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Durability
	{
		get
		{
			return Durability_;
		}
		set
		{
			Durability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerCount
	{
		get
		{
			return TriggerCount_;
		}
		set
		{
			TriggerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerToState
	{
		get
		{
			return TriggerToState_;
		}
		set
		{
			TriggerToState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VanishToState
	{
		get
		{
			return VanishToState_;
		}
		set
		{
			VanishToState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BuffList => BuffList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> KeepBuffListWhenChangeState => KeepBuffListWhenChangeState_;

	[DebuggerNonUserCode]
	public int GridModify
	{
		get
		{
			return GridModify_;
		}
		set
		{
			GridModify_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Animation
	{
		get
		{
			return Animation_;
		}
		set
		{
			Animation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AIMoveWeight
	{
		get
		{
			return AIMoveWeight_;
		}
		set
		{
			AIMoveWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool InVisible
	{
		get
		{
			return InVisible_;
		}
		set
		{
			InVisible_ = value;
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
	public bool EffectScope
	{
		get
		{
			return EffectScope_;
		}
		set
		{
			EffectScope_ = value;
		}
	}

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

	public string Desc => ConfigDataUtils._0024kGb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public string DescDynamicStrKey
	{
		get
		{
			return DescDynamicStrKey_;
		}
		set
		{
			DescDynamicStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DescDynamic => ConfigDataUtils._0024kGb(DescDynamicStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFacilitieStateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieStateInfo(ConfigDataFacilitieStateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TriggerFuncTp_ = _1.TriggerFuncTp_;
		FluenceScopeByBufRangeToForm_ = _1.FluenceScopeByBufRangeToForm_;
		FluenceScope_ = _1.FluenceScope_;
		ValidFluenceTarget_ = _1.ValidFluenceTarget_;
		FluenceBufId_ = _1.FluenceBufId_;
		TriggerUseFluenceScope_ = _1.TriggerUseFluenceScope_;
		TriggerCamp_ = _1.TriggerCamp_;
		CanBeSkillTarget_ = _1.CanBeSkillTarget_;
		ValidCamp_ = _1.ValidCamp_.Clone();
		ValidSign_ = _1.ValidSign_.Clone();
		ValidTarget_ = _1.ValidTarget_;
		Durability_ = _1.Durability_;
		TriggerCount_ = _1.TriggerCount_;
		TriggerToState_ = _1.TriggerToState_;
		VanishToState_ = _1.VanishToState_;
		BuffList_ = _1.BuffList_.Clone();
		KeepBuffListWhenChangeState_ = _1.KeepBuffListWhenChangeState_.Clone();
		GridModify_ = _1.GridModify_;
		Animation_ = _1.Animation_;
		AIMoveWeight_ = _1.AIMoveWeight_;
		InVisible_ = _1.InVisible_;
		Icon_ = _1.Icon_;
		EffectScope_ = _1.EffectScope_;
		NameDescStrKey_ = _1.NameDescStrKey_;
		BuffDescStrKey_ = _1.BuffDescStrKey_;
		DescDynamicStrKey_ = _1.DescDynamicStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieStateInfo Clone()
	{
		return new ConfigDataFacilitieStateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFacilitieStateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFacilitieStateInfo _1)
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
		if (TriggerFuncTp != _1.TriggerFuncTp)
		{
			return false;
		}
		if (FluenceScopeByBufRangeToForm != _1.FluenceScopeByBufRangeToForm)
		{
			return false;
		}
		if (FluenceScope != _1.FluenceScope)
		{
			return false;
		}
		if (ValidFluenceTarget != _1.ValidFluenceTarget)
		{
			return false;
		}
		if (FluenceBufId != _1.FluenceBufId)
		{
			return false;
		}
		if (TriggerUseFluenceScope != _1.TriggerUseFluenceScope)
		{
			return false;
		}
		if (TriggerCamp != _1.TriggerCamp)
		{
			return false;
		}
		if (CanBeSkillTarget != _1.CanBeSkillTarget)
		{
			return false;
		}
		if (!ValidCamp_.Equals(_1.ValidCamp_))
		{
			return false;
		}
		if (!ValidSign_.Equals(_1.ValidSign_))
		{
			return false;
		}
		if (ValidTarget != _1.ValidTarget)
		{
			return false;
		}
		if (Durability != _1.Durability)
		{
			return false;
		}
		if (TriggerCount != _1.TriggerCount)
		{
			return false;
		}
		if (TriggerToState != _1.TriggerToState)
		{
			return false;
		}
		if (VanishToState != _1.VanishToState)
		{
			return false;
		}
		if (!BuffList_.Equals(_1.BuffList_))
		{
			return false;
		}
		if (!KeepBuffListWhenChangeState_.Equals(_1.KeepBuffListWhenChangeState_))
		{
			return false;
		}
		if (GridModify != _1.GridModify)
		{
			return false;
		}
		if (Animation != _1.Animation)
		{
			return false;
		}
		if (AIMoveWeight != _1.AIMoveWeight)
		{
			return false;
		}
		if (InVisible != _1.InVisible)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (EffectScope != _1.EffectScope)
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
		if (DescDynamicStrKey != _1.DescDynamicStrKey)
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
		if (TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			num ^= TriggerFuncTp.GetHashCode();
		}
		if (FluenceScopeByBufRangeToForm != 0)
		{
			num ^= FluenceScopeByBufRangeToForm.GetHashCode();
		}
		if (FluenceScope != 0)
		{
			num ^= FluenceScope.GetHashCode();
		}
		if (ValidFluenceTarget != 0)
		{
			num ^= ValidFluenceTarget.GetHashCode();
		}
		if (FluenceBufId != 0)
		{
			num ^= FluenceBufId.GetHashCode();
		}
		if (TriggerUseFluenceScope)
		{
			num ^= TriggerUseFluenceScope.GetHashCode();
		}
		if (TriggerCamp)
		{
			num ^= TriggerCamp.GetHashCode();
		}
		if (CanBeSkillTarget != 0)
		{
			num ^= CanBeSkillTarget.GetHashCode();
		}
		num ^= ValidCamp_.GetHashCode();
		num ^= ValidSign_.GetHashCode();
		if (ValidTarget != 0)
		{
			num ^= ValidTarget.GetHashCode();
		}
		if (Durability != 0)
		{
			num ^= Durability.GetHashCode();
		}
		if (TriggerCount != 0)
		{
			num ^= TriggerCount.GetHashCode();
		}
		if (TriggerToState != 0)
		{
			num ^= TriggerToState.GetHashCode();
		}
		if (VanishToState != 0)
		{
			num ^= VanishToState.GetHashCode();
		}
		num ^= BuffList_.GetHashCode();
		num ^= KeepBuffListWhenChangeState_.GetHashCode();
		if (GridModify != 0)
		{
			num ^= GridModify.GetHashCode();
		}
		if (Animation.Length != 0)
		{
			num ^= Animation.GetHashCode();
		}
		if (AIMoveWeight != 0)
		{
			num ^= AIMoveWeight.GetHashCode();
		}
		if (InVisible)
		{
			num ^= InVisible.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (EffectScope)
		{
			num ^= EffectScope.GetHashCode();
		}
		if (NameDescStrKey.Length != 0)
		{
			num ^= NameDescStrKey.GetHashCode();
		}
		if (BuffDescStrKey.Length != 0)
		{
			num ^= BuffDescStrKey.GetHashCode();
		}
		if (DescDynamicStrKey.Length != 0)
		{
			num ^= DescDynamicStrKey.GetHashCode();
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
		if (TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TriggerFuncTp);
		}
		if (FluenceScopeByBufRangeToForm != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FluenceScopeByBufRangeToForm);
		}
		if (FluenceScope != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FluenceScope);
		}
		if (ValidFluenceTarget != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ValidFluenceTarget);
		}
		if (FluenceBufId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FluenceBufId);
		}
		if (TriggerUseFluenceScope)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(TriggerUseFluenceScope);
		}
		if (TriggerCamp)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(TriggerCamp);
		}
		if (CanBeSkillTarget != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CanBeSkillTarget);
		}
		ValidCamp_.WriteTo(_1, _repeated_ValidCamp_codec);
		ValidSign_.WriteTo(_1, _repeated_ValidSign_codec);
		if (ValidTarget != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ValidTarget);
		}
		if (Durability != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(Durability);
		}
		if (TriggerCount != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(TriggerCount);
		}
		if (TriggerToState != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(TriggerToState);
		}
		if (VanishToState != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(VanishToState);
		}
		BuffList_.WriteTo(_1, _repeated_BuffList_codec);
		KeepBuffListWhenChangeState_.WriteTo(_1, _repeated_KeepBuffListWhenChangeState_codec);
		if (GridModify != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(GridModify);
		}
		if (Animation.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(Animation);
		}
		if (AIMoveWeight != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(AIMoveWeight);
		}
		if (InVisible)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteBool(InVisible);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(Icon);
		}
		if (EffectScope)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteBool(EffectScope);
		}
		if (NameDescStrKey.Length != 0)
		{
			_1.WriteRawTag(210, 1);
			_1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			_1.WriteRawTag(218, 1);
			_1.WriteString(BuffDescStrKey);
		}
		if (DescDynamicStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 1);
			_1.WriteString(DescDynamicStrKey);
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
		if (TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerFuncTp);
		}
		if (FluenceScopeByBufRangeToForm != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FluenceScopeByBufRangeToForm);
		}
		if (FluenceScope != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FluenceScope);
		}
		if (ValidFluenceTarget != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ValidFluenceTarget);
		}
		if (FluenceBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FluenceBufId);
		}
		if (TriggerUseFluenceScope)
		{
			num += 2;
		}
		if (TriggerCamp)
		{
			num += 2;
		}
		if (CanBeSkillTarget != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanBeSkillTarget);
		}
		num += ValidCamp_.CalculateSize(_repeated_ValidCamp_codec);
		num += ValidSign_.CalculateSize(_repeated_ValidSign_codec);
		if (ValidTarget != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ValidTarget);
		}
		if (Durability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Durability);
		}
		if (TriggerCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerCount);
		}
		if (TriggerToState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TriggerToState);
		}
		if (VanishToState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(VanishToState);
		}
		num += BuffList_.CalculateSize(_repeated_BuffList_codec);
		num += KeepBuffListWhenChangeState_.CalculateSize(_repeated_KeepBuffListWhenChangeState_codec);
		if (GridModify != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GridModify);
		}
		if (Animation.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Animation);
		}
		if (AIMoveWeight != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AIMoveWeight);
		}
		if (InVisible)
		{
			num += 3;
		}
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (EffectScope)
		{
			num += 3;
		}
		if (NameDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffDescStrKey);
		}
		if (DescDynamicStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescDynamicStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFacilitieStateInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TriggerFuncTp != TriggerFuncType.TriggerFuncType_None)
		{
			TriggerFuncTp = _1.TriggerFuncTp;
		}
		if (_1.FluenceScopeByBufRangeToForm != 0)
		{
			FluenceScopeByBufRangeToForm = _1.FluenceScopeByBufRangeToForm;
		}
		if (_1.FluenceScope != 0)
		{
			FluenceScope = _1.FluenceScope;
		}
		if (_1.ValidFluenceTarget != 0)
		{
			ValidFluenceTarget = _1.ValidFluenceTarget;
		}
		if (_1.FluenceBufId != 0)
		{
			FluenceBufId = _1.FluenceBufId;
		}
		if (_1.TriggerUseFluenceScope)
		{
			TriggerUseFluenceScope = _1.TriggerUseFluenceScope;
		}
		if (_1.TriggerCamp)
		{
			TriggerCamp = _1.TriggerCamp;
		}
		if (_1.CanBeSkillTarget != 0)
		{
			CanBeSkillTarget = _1.CanBeSkillTarget;
		}
		if (ValidCamp_ == CommonFields.DefaultInts)
		{
			ValidCamp_ = CommonFields.TempInts;
			ValidCamp_.Add(_1.ValidCamp_);
			if (ValidCamp_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ValidCamp_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ValidCamp_.Add(_1.ValidCamp_);
		}
		if (ValidSign_ == CommonFields.DefaultInts)
		{
			ValidSign_ = CommonFields.TempInts;
			ValidSign_.Add(_1.ValidSign_);
			if (ValidSign_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ValidSign_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ValidSign_.Add(_1.ValidSign_);
		}
		if (_1.ValidTarget != 0)
		{
			ValidTarget = _1.ValidTarget;
		}
		if (_1.Durability != 0)
		{
			Durability = _1.Durability;
		}
		if (_1.TriggerCount != 0)
		{
			TriggerCount = _1.TriggerCount;
		}
		if (_1.TriggerToState != 0)
		{
			TriggerToState = _1.TriggerToState;
		}
		if (_1.VanishToState != 0)
		{
			VanishToState = _1.VanishToState;
		}
		if (BuffList_ == CommonFields.DefaultInts)
		{
			BuffList_ = CommonFields.TempInts;
			BuffList_.Add(_1.BuffList_);
			if (BuffList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BuffList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BuffList_.Add(_1.BuffList_);
		}
		if (KeepBuffListWhenChangeState_ == CommonFields.DefaultInts)
		{
			KeepBuffListWhenChangeState_ = CommonFields.TempInts;
			KeepBuffListWhenChangeState_.Add(_1.KeepBuffListWhenChangeState_);
			if (KeepBuffListWhenChangeState_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				KeepBuffListWhenChangeState_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			KeepBuffListWhenChangeState_.Add(_1.KeepBuffListWhenChangeState_);
		}
		if (_1.GridModify != 0)
		{
			GridModify = _1.GridModify;
		}
		if (_1.Animation.Length != 0)
		{
			Animation = _1.Animation;
		}
		if (_1.AIMoveWeight != 0)
		{
			AIMoveWeight = _1.AIMoveWeight;
		}
		if (_1.InVisible)
		{
			InVisible = _1.InVisible;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.EffectScope)
		{
			EffectScope = _1.EffectScope;
		}
		if (_1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = _1.NameDescStrKey;
		}
		if (_1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = _1.BuffDescStrKey;
		}
		if (_1.DescDynamicStrKey.Length != 0)
		{
			DescDynamicStrKey = _1.DescDynamicStrKey;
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
				TriggerFuncTp_ = (TriggerFuncType)_1.ReadEnum();
				break;
			case 32u:
				FluenceScopeByBufRangeToForm = _1.ReadInt32();
				break;
			case 40u:
				FluenceScope = _1.ReadInt32();
				break;
			case 48u:
				ValidFluenceTarget = _1.ReadInt32();
				break;
			case 56u:
				FluenceBufId = _1.ReadInt32();
				break;
			case 64u:
				TriggerUseFluenceScope = _1.ReadBool();
				break;
			case 72u:
				TriggerCamp = _1.ReadBool();
				break;
			case 80u:
				CanBeSkillTarget = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (ValidCamp_ == CommonFields.DefaultInts)
				{
					ValidCamp_ = CommonFields.TempInts;
					ValidCamp_.AddEntriesFrom(_1, _repeated_ValidCamp_codec);
					if (ValidCamp_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ValidCamp_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ValidCamp_.AddEntriesFrom(_1, _repeated_ValidCamp_codec);
				}
				break;
			case 96u:
			case 98u:
				if (ValidSign_ == CommonFields.DefaultInts)
				{
					ValidSign_ = CommonFields.TempInts;
					ValidSign_.AddEntriesFrom(_1, _repeated_ValidSign_codec);
					if (ValidSign_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ValidSign_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ValidSign_.AddEntriesFrom(_1, _repeated_ValidSign_codec);
				}
				break;
			case 104u:
				ValidTarget = _1.ReadInt32();
				break;
			case 112u:
				Durability = _1.ReadInt32();
				break;
			case 120u:
				TriggerCount = _1.ReadInt32();
				break;
			case 128u:
				TriggerToState = _1.ReadInt32();
				break;
			case 136u:
				VanishToState = _1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (BuffList_ == CommonFields.DefaultInts)
				{
					BuffList_ = CommonFields.TempInts;
					BuffList_.AddEntriesFrom(_1, _repeated_BuffList_codec);
					if (BuffList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BuffList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BuffList_.AddEntriesFrom(_1, _repeated_BuffList_codec);
				}
				break;
			case 152u:
			case 154u:
				if (KeepBuffListWhenChangeState_ == CommonFields.DefaultInts)
				{
					KeepBuffListWhenChangeState_ = CommonFields.TempInts;
					KeepBuffListWhenChangeState_.AddEntriesFrom(_1, _repeated_KeepBuffListWhenChangeState_codec);
					if (KeepBuffListWhenChangeState_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						KeepBuffListWhenChangeState_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					KeepBuffListWhenChangeState_.AddEntriesFrom(_1, _repeated_KeepBuffListWhenChangeState_codec);
				}
				break;
			case 160u:
				GridModify = _1.ReadInt32();
				break;
			case 170u:
				Animation = string.Intern(_1.ReadString());
				break;
			case 176u:
				AIMoveWeight = _1.ReadInt32();
				break;
			case 184u:
				InVisible = _1.ReadBool();
				break;
			case 194u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 200u:
				EffectScope = _1.ReadBool();
				break;
			case 210u:
				NameDescStrKey = string.Intern(_1.ReadString());
				break;
			case 218u:
				BuffDescStrKey = string.Intern(_1.ReadString());
				break;
			case 226u:
				DescDynamicStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
