using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDramaBehavior : IMessage<ConfigDataDramaBehavior>, IMessage, IEquatable<ConfigDataDramaBehavior>, IDeepCloneable<ConfigDataDramaBehavior>
{
	private static readonly MessageParser<ConfigDataDramaBehavior> _parser = new MessageParser<ConfigDataDramaBehavior>(() => new ConfigDataDramaBehavior());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterMorphIdsFieldNumber = 3;

	private int CharacterMorphIds_;

	public const int CharacterShowIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharacterShowIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> CharacterShowIds_ = CommonFields.DefaultInts;

	public const int ExtraDramaBehaviorIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ExtraDramaBehaviorIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ExtraDramaBehaviorIds_ = CommonFields.DefaultInts;

	public const int ShowFlashFieldNumber = 6;

	private bool ShowFlash_;

	public const int ReturnToIdleFieldNumber = 7;

	private bool ReturnToIdle_;

	public const int PathFieldNumber = 8;

	private string Path_ = "";

	public const int AnimationFieldNumber = 9;

	private string Animation_ = "";

	public const int Animation_3CFieldNumber = 10;

	private string Animation_3C_ = "";

	public const int CastEffectFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_CastEffect_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> CastEffect_ = CommonFields.DefaultInts;

	public const int OnHitEffectFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_OnHitEffect_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> OnHitEffect_ = CommonFields.DefaultInts;

	public const int FlyObjetIdFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_FlyObjetId_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> FlyObjetId_ = CommonFields.DefaultInts;

	public const int BloodDamageShowFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_BloodDamageShow_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> BloodDamageShow_ = CommonFields.DefaultInts;

	public const int SkillSoundFieldNumber = 15;

	private int SkillSound_;

	public const int AttackWeaponFieldNumber = 16;

	private static readonly FieldCodec<WeaponType> _repeated_AttackWeapon_codec = FieldCodec.ForEnum(130u, (WeaponType p1) => (int)p1, (int p1) => (WeaponType)p1);

	private RepeatedField<WeaponType> AttackWeapon_ = CommonFields.DefaultWeaponTypes;

	public const int AttackAngleFieldNumber = 17;

	private static readonly FieldCodec<AttackAngleType> _repeated_AttackAngle_codec = FieldCodec.ForEnum(138u, (AttackAngleType p1) => (int)p1, (int p1) => (AttackAngleType)p1);

	private RepeatedField<AttackAngleType> AttackAngle_ = CommonFields.DefaultAttackAngleTypes;

	public const int AttackStrengthFieldNumber = 18;

	private static readonly FieldCodec<AttackStrengthType> _repeated_AttackStrength_codec = FieldCodec.ForEnum(146u, (AttackStrengthType p1) => (int)p1, (int p1) => (AttackStrengthType)p1);

	private RepeatedField<AttackStrengthType> AttackStrength_ = CommonFields.DefaultAttackStrengthTypes;

	public const int StartEffectFieldNumber = 19;

	private int StartEffect_;

	public const int SummonEffectFieldNumber = 20;

	private int SummonEffect_;

	public const int SkillAnnounce3CTimelineIdFieldNumber = 21;

	private int SkillAnnounce3CTimelineId_;

	public const int MultiPerformDramaBehaviorListFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_MultiPerformDramaBehaviorList_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> MultiPerformDramaBehaviorList_ = CommonFields.DefaultInts;

	public const int DramaOnSkillStageStartFieldNumber = 23;

	private string DramaOnSkillStageStart_ = "";

	public const int DramaOnSkillStageEndFieldNumber = 24;

	private string DramaOnSkillStageEnd_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDramaBehavior> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDramaBehaviorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterMorphIds
	{
		get
		{
			return CharacterMorphIds_;
		}
		set
		{
			CharacterMorphIds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterShowIds => CharacterShowIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExtraDramaBehaviorIds => ExtraDramaBehaviorIds_;

	[DebuggerNonUserCode]
	public bool ShowFlash
	{
		get
		{
			return ShowFlash_;
		}
		set
		{
			ShowFlash_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ReturnToIdle
	{
		get
		{
			return ReturnToIdle_;
		}
		set
		{
			ReturnToIdle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Path
	{
		get
		{
			return Path_;
		}
		set
		{
			Path_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string Animation_3C
	{
		get
		{
			return Animation_3C_;
		}
		set
		{
			Animation_3C_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CastEffect => CastEffect_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OnHitEffect => OnHitEffect_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FlyObjetId => FlyObjetId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BloodDamageShow => BloodDamageShow_;

	[DebuggerNonUserCode]
	public int SkillSound
	{
		get
		{
			return SkillSound_;
		}
		set
		{
			SkillSound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeaponType> AttackWeapon => AttackWeapon_;

	[DebuggerNonUserCode]
	public RepeatedField<AttackAngleType> AttackAngle => AttackAngle_;

	[DebuggerNonUserCode]
	public RepeatedField<AttackStrengthType> AttackStrength => AttackStrength_;

	[DebuggerNonUserCode]
	public int StartEffect
	{
		get
		{
			return StartEffect_;
		}
		set
		{
			StartEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SummonEffect
	{
		get
		{
			return SummonEffect_;
		}
		set
		{
			SummonEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillAnnounce3CTimelineId
	{
		get
		{
			return SkillAnnounce3CTimelineId_;
		}
		set
		{
			SkillAnnounce3CTimelineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MultiPerformDramaBehaviorList => MultiPerformDramaBehaviorList_;

	[DebuggerNonUserCode]
	public string DramaOnSkillStageStart
	{
		get
		{
			return DramaOnSkillStageStart_;
		}
		set
		{
			DramaOnSkillStageStart_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DramaOnSkillStageEnd
	{
		get
		{
			return DramaOnSkillStageEnd_;
		}
		set
		{
			DramaOnSkillStageEnd_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDramaBehavior()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDramaBehavior(ConfigDataDramaBehavior p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterMorphIds_ = p1.CharacterMorphIds_;
		CharacterShowIds_ = p1.CharacterShowIds_.Clone();
		ExtraDramaBehaviorIds_ = p1.ExtraDramaBehaviorIds_.Clone();
		ShowFlash_ = p1.ShowFlash_;
		ReturnToIdle_ = p1.ReturnToIdle_;
		Path_ = p1.Path_;
		Animation_ = p1.Animation_;
		Animation_3C_ = p1.Animation_3C_;
		CastEffect_ = p1.CastEffect_.Clone();
		OnHitEffect_ = p1.OnHitEffect_.Clone();
		FlyObjetId_ = p1.FlyObjetId_.Clone();
		BloodDamageShow_ = p1.BloodDamageShow_.Clone();
		SkillSound_ = p1.SkillSound_;
		AttackWeapon_ = p1.AttackWeapon_.Clone();
		AttackAngle_ = p1.AttackAngle_.Clone();
		AttackStrength_ = p1.AttackStrength_.Clone();
		StartEffect_ = p1.StartEffect_;
		SummonEffect_ = p1.SummonEffect_;
		SkillAnnounce3CTimelineId_ = p1.SkillAnnounce3CTimelineId_;
		MultiPerformDramaBehaviorList_ = p1.MultiPerformDramaBehaviorList_.Clone();
		DramaOnSkillStageStart_ = p1.DramaOnSkillStageStart_;
		DramaOnSkillStageEnd_ = p1.DramaOnSkillStageEnd_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDramaBehavior Clone()
	{
		return new ConfigDataDramaBehavior(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDramaBehavior);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDramaBehavior p1)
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
		if (CharacterMorphIds != p1.CharacterMorphIds)
		{
			return false;
		}
		if (!CharacterShowIds_.Equals(p1.CharacterShowIds_))
		{
			return false;
		}
		if (!ExtraDramaBehaviorIds_.Equals(p1.ExtraDramaBehaviorIds_))
		{
			return false;
		}
		if (ShowFlash != p1.ShowFlash)
		{
			return false;
		}
		if (ReturnToIdle != p1.ReturnToIdle)
		{
			return false;
		}
		if (Path != p1.Path)
		{
			return false;
		}
		if (Animation != p1.Animation)
		{
			return false;
		}
		if (Animation_3C != p1.Animation_3C)
		{
			return false;
		}
		if (!CastEffect_.Equals(p1.CastEffect_))
		{
			return false;
		}
		if (!OnHitEffect_.Equals(p1.OnHitEffect_))
		{
			return false;
		}
		if (!FlyObjetId_.Equals(p1.FlyObjetId_))
		{
			return false;
		}
		if (!BloodDamageShow_.Equals(p1.BloodDamageShow_))
		{
			return false;
		}
		if (SkillSound != p1.SkillSound)
		{
			return false;
		}
		if (!AttackWeapon_.Equals(p1.AttackWeapon_))
		{
			return false;
		}
		if (!AttackAngle_.Equals(p1.AttackAngle_))
		{
			return false;
		}
		if (!AttackStrength_.Equals(p1.AttackStrength_))
		{
			return false;
		}
		if (StartEffect != p1.StartEffect)
		{
			return false;
		}
		if (SummonEffect != p1.SummonEffect)
		{
			return false;
		}
		if (SkillAnnounce3CTimelineId != p1.SkillAnnounce3CTimelineId)
		{
			return false;
		}
		if (!MultiPerformDramaBehaviorList_.Equals(p1.MultiPerformDramaBehaviorList_))
		{
			return false;
		}
		if (DramaOnSkillStageStart != p1.DramaOnSkillStageStart)
		{
			return false;
		}
		if (DramaOnSkillStageEnd != p1.DramaOnSkillStageEnd)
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
		if (CharacterMorphIds != 0)
		{
			num ^= CharacterMorphIds.GetHashCode();
		}
		num ^= CharacterShowIds_.GetHashCode();
		num ^= ExtraDramaBehaviorIds_.GetHashCode();
		if (ShowFlash)
		{
			num ^= ShowFlash.GetHashCode();
		}
		if (ReturnToIdle)
		{
			num ^= ReturnToIdle.GetHashCode();
		}
		if (Path.Length != 0)
		{
			num ^= Path.GetHashCode();
		}
		if (Animation.Length != 0)
		{
			num ^= Animation.GetHashCode();
		}
		if (Animation_3C.Length != 0)
		{
			num ^= Animation_3C.GetHashCode();
		}
		num ^= CastEffect_.GetHashCode();
		num ^= OnHitEffect_.GetHashCode();
		num ^= FlyObjetId_.GetHashCode();
		num ^= BloodDamageShow_.GetHashCode();
		if (SkillSound != 0)
		{
			num ^= SkillSound.GetHashCode();
		}
		num ^= AttackWeapon_.GetHashCode();
		num ^= AttackAngle_.GetHashCode();
		num ^= AttackStrength_.GetHashCode();
		if (StartEffect != 0)
		{
			num ^= StartEffect.GetHashCode();
		}
		if (SummonEffect != 0)
		{
			num ^= SummonEffect.GetHashCode();
		}
		if (SkillAnnounce3CTimelineId != 0)
		{
			num ^= SkillAnnounce3CTimelineId.GetHashCode();
		}
		num ^= MultiPerformDramaBehaviorList_.GetHashCode();
		if (DramaOnSkillStageStart.Length != 0)
		{
			num ^= DramaOnSkillStageStart.GetHashCode();
		}
		if (DramaOnSkillStageEnd.Length != 0)
		{
			num ^= DramaOnSkillStageEnd.GetHashCode();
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
		if (CharacterMorphIds != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterMorphIds);
		}
		CharacterShowIds_.WriteTo(p1, _repeated_CharacterShowIds_codec);
		ExtraDramaBehaviorIds_.WriteTo(p1, _repeated_ExtraDramaBehaviorIds_codec);
		if (ShowFlash)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(ShowFlash);
		}
		if (ReturnToIdle)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(ReturnToIdle);
		}
		if (Path.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Path);
		}
		if (Animation.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Animation);
		}
		if (Animation_3C.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Animation_3C);
		}
		CastEffect_.WriteTo(p1, _repeated_CastEffect_codec);
		OnHitEffect_.WriteTo(p1, _repeated_OnHitEffect_codec);
		FlyObjetId_.WriteTo(p1, _repeated_FlyObjetId_codec);
		BloodDamageShow_.WriteTo(p1, _repeated_BloodDamageShow_codec);
		if (SkillSound != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SkillSound);
		}
		AttackWeapon_.WriteTo(p1, _repeated_AttackWeapon_codec);
		AttackAngle_.WriteTo(p1, _repeated_AttackAngle_codec);
		AttackStrength_.WriteTo(p1, _repeated_AttackStrength_codec);
		if (StartEffect != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(StartEffect);
		}
		if (SummonEffect != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(SummonEffect);
		}
		if (SkillAnnounce3CTimelineId != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(SkillAnnounce3CTimelineId);
		}
		MultiPerformDramaBehaviorList_.WriteTo(p1, _repeated_MultiPerformDramaBehaviorList_codec);
		if (DramaOnSkillStageStart.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(DramaOnSkillStageStart);
		}
		if (DramaOnSkillStageEnd.Length != 0)
		{
			p1.WriteRawTag(194, 1);
			p1.WriteString(DramaOnSkillStageEnd);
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
		if (CharacterMorphIds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterMorphIds);
		}
		num += CharacterShowIds_.CalculateSize(_repeated_CharacterShowIds_codec);
		num += ExtraDramaBehaviorIds_.CalculateSize(_repeated_ExtraDramaBehaviorIds_codec);
		if (ShowFlash)
		{
			num += 2;
		}
		if (ReturnToIdle)
		{
			num += 2;
		}
		if (Path.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Path);
		}
		if (Animation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Animation);
		}
		if (Animation_3C.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Animation_3C);
		}
		num += CastEffect_.CalculateSize(_repeated_CastEffect_codec);
		num += OnHitEffect_.CalculateSize(_repeated_OnHitEffect_codec);
		num += FlyObjetId_.CalculateSize(_repeated_FlyObjetId_codec);
		num += BloodDamageShow_.CalculateSize(_repeated_BloodDamageShow_codec);
		if (SkillSound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillSound);
		}
		num += AttackWeapon_.CalculateSize(_repeated_AttackWeapon_codec);
		num += AttackAngle_.CalculateSize(_repeated_AttackAngle_codec);
		num += AttackStrength_.CalculateSize(_repeated_AttackStrength_codec);
		if (StartEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StartEffect);
		}
		if (SummonEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SummonEffect);
		}
		if (SkillAnnounce3CTimelineId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillAnnounce3CTimelineId);
		}
		num += MultiPerformDramaBehaviorList_.CalculateSize(_repeated_MultiPerformDramaBehaviorList_codec);
		if (DramaOnSkillStageStart.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DramaOnSkillStageStart);
		}
		if (DramaOnSkillStageEnd.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DramaOnSkillStageEnd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDramaBehavior p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharacterMorphIds != 0)
		{
			CharacterMorphIds = p1.CharacterMorphIds;
		}
		if (CharacterShowIds_ == CommonFields.DefaultInts)
		{
			CharacterShowIds_ = CommonFields.TempInts;
			CharacterShowIds_.Add(p1.CharacterShowIds_);
			if (CharacterShowIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterShowIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterShowIds_.Add(p1.CharacterShowIds_);
		}
		if (ExtraDramaBehaviorIds_ == CommonFields.DefaultInts)
		{
			ExtraDramaBehaviorIds_ = CommonFields.TempInts;
			ExtraDramaBehaviorIds_.Add(p1.ExtraDramaBehaviorIds_);
			if (ExtraDramaBehaviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtraDramaBehaviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtraDramaBehaviorIds_.Add(p1.ExtraDramaBehaviorIds_);
		}
		if (p1.ShowFlash)
		{
			ShowFlash = p1.ShowFlash;
		}
		if (p1.ReturnToIdle)
		{
			ReturnToIdle = p1.ReturnToIdle;
		}
		if (p1.Path.Length != 0)
		{
			Path = p1.Path;
		}
		if (p1.Animation.Length != 0)
		{
			Animation = p1.Animation;
		}
		if (p1.Animation_3C.Length != 0)
		{
			Animation_3C = p1.Animation_3C;
		}
		if (CastEffect_ == CommonFields.DefaultInts)
		{
			CastEffect_ = CommonFields.TempInts;
			CastEffect_.Add(p1.CastEffect_);
			if (CastEffect_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CastEffect_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CastEffect_.Add(p1.CastEffect_);
		}
		if (OnHitEffect_ == CommonFields.DefaultInts)
		{
			OnHitEffect_ = CommonFields.TempInts;
			OnHitEffect_.Add(p1.OnHitEffect_);
			if (OnHitEffect_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OnHitEffect_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OnHitEffect_.Add(p1.OnHitEffect_);
		}
		if (FlyObjetId_ == CommonFields.DefaultInts)
		{
			FlyObjetId_ = CommonFields.TempInts;
			FlyObjetId_.Add(p1.FlyObjetId_);
			if (FlyObjetId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FlyObjetId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FlyObjetId_.Add(p1.FlyObjetId_);
		}
		if (BloodDamageShow_ == CommonFields.DefaultInts)
		{
			BloodDamageShow_ = CommonFields.TempInts;
			BloodDamageShow_.Add(p1.BloodDamageShow_);
			if (BloodDamageShow_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BloodDamageShow_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BloodDamageShow_.Add(p1.BloodDamageShow_);
		}
		if (p1.SkillSound != 0)
		{
			SkillSound = p1.SkillSound;
		}
		if (AttackWeapon_ == CommonFields.DefaultWeaponTypes)
		{
			AttackWeapon_ = CommonFields.TempWeaponTypes;
			AttackWeapon_.Add(p1.AttackWeapon_);
			if (AttackWeapon_.Count != 0)
			{
				CommonFields.TempWeaponTypes = new RepeatedField<WeaponType>();
			}
			else
			{
				AttackWeapon_ = CommonFields.DefaultWeaponTypes;
			}
		}
		else
		{
			AttackWeapon_.Add(p1.AttackWeapon_);
		}
		if (AttackAngle_ == CommonFields.DefaultAttackAngleTypes)
		{
			AttackAngle_ = CommonFields.TempAttackAngleTypes;
			AttackAngle_.Add(p1.AttackAngle_);
			if (AttackAngle_.Count != 0)
			{
				CommonFields.TempAttackAngleTypes = new RepeatedField<AttackAngleType>();
			}
			else
			{
				AttackAngle_ = CommonFields.DefaultAttackAngleTypes;
			}
		}
		else
		{
			AttackAngle_.Add(p1.AttackAngle_);
		}
		if (AttackStrength_ == CommonFields.DefaultAttackStrengthTypes)
		{
			AttackStrength_ = CommonFields.TempAttackStrengthTypes;
			AttackStrength_.Add(p1.AttackStrength_);
			if (AttackStrength_.Count != 0)
			{
				CommonFields.TempAttackStrengthTypes = new RepeatedField<AttackStrengthType>();
			}
			else
			{
				AttackStrength_ = CommonFields.DefaultAttackStrengthTypes;
			}
		}
		else
		{
			AttackStrength_.Add(p1.AttackStrength_);
		}
		if (p1.StartEffect != 0)
		{
			StartEffect = p1.StartEffect;
		}
		if (p1.SummonEffect != 0)
		{
			SummonEffect = p1.SummonEffect;
		}
		if (p1.SkillAnnounce3CTimelineId != 0)
		{
			SkillAnnounce3CTimelineId = p1.SkillAnnounce3CTimelineId;
		}
		if (MultiPerformDramaBehaviorList_ == CommonFields.DefaultInts)
		{
			MultiPerformDramaBehaviorList_ = CommonFields.TempInts;
			MultiPerformDramaBehaviorList_.Add(p1.MultiPerformDramaBehaviorList_);
			if (MultiPerformDramaBehaviorList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MultiPerformDramaBehaviorList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MultiPerformDramaBehaviorList_.Add(p1.MultiPerformDramaBehaviorList_);
		}
		if (p1.DramaOnSkillStageStart.Length != 0)
		{
			DramaOnSkillStageStart = p1.DramaOnSkillStageStart;
		}
		if (p1.DramaOnSkillStageEnd.Length != 0)
		{
			DramaOnSkillStageEnd = p1.DramaOnSkillStageEnd;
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
				CharacterMorphIds = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (CharacterShowIds_ == CommonFields.DefaultInts)
				{
					CharacterShowIds_ = CommonFields.TempInts;
					CharacterShowIds_.AddEntriesFrom(p1, _repeated_CharacterShowIds_codec);
					if (CharacterShowIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterShowIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterShowIds_.AddEntriesFrom(p1, _repeated_CharacterShowIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ExtraDramaBehaviorIds_ == CommonFields.DefaultInts)
				{
					ExtraDramaBehaviorIds_ = CommonFields.TempInts;
					ExtraDramaBehaviorIds_.AddEntriesFrom(p1, _repeated_ExtraDramaBehaviorIds_codec);
					if (ExtraDramaBehaviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtraDramaBehaviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtraDramaBehaviorIds_.AddEntriesFrom(p1, _repeated_ExtraDramaBehaviorIds_codec);
				}
				break;
			case 48u:
				ShowFlash = p1.ReadBool();
				break;
			case 56u:
				ReturnToIdle = p1.ReadBool();
				break;
			case 66u:
				Path = string.Intern(p1.ReadString());
				break;
			case 74u:
				Animation = string.Intern(p1.ReadString());
				break;
			case 82u:
				Animation_3C = string.Intern(p1.ReadString());
				break;
			case 88u:
			case 90u:
				if (CastEffect_ == CommonFields.DefaultInts)
				{
					CastEffect_ = CommonFields.TempInts;
					CastEffect_.AddEntriesFrom(p1, _repeated_CastEffect_codec);
					if (CastEffect_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CastEffect_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CastEffect_.AddEntriesFrom(p1, _repeated_CastEffect_codec);
				}
				break;
			case 96u:
			case 98u:
				if (OnHitEffect_ == CommonFields.DefaultInts)
				{
					OnHitEffect_ = CommonFields.TempInts;
					OnHitEffect_.AddEntriesFrom(p1, _repeated_OnHitEffect_codec);
					if (OnHitEffect_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OnHitEffect_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OnHitEffect_.AddEntriesFrom(p1, _repeated_OnHitEffect_codec);
				}
				break;
			case 104u:
			case 106u:
				if (FlyObjetId_ == CommonFields.DefaultInts)
				{
					FlyObjetId_ = CommonFields.TempInts;
					FlyObjetId_.AddEntriesFrom(p1, _repeated_FlyObjetId_codec);
					if (FlyObjetId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FlyObjetId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FlyObjetId_.AddEntriesFrom(p1, _repeated_FlyObjetId_codec);
				}
				break;
			case 112u:
			case 114u:
				if (BloodDamageShow_ == CommonFields.DefaultInts)
				{
					BloodDamageShow_ = CommonFields.TempInts;
					BloodDamageShow_.AddEntriesFrom(p1, _repeated_BloodDamageShow_codec);
					if (BloodDamageShow_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BloodDamageShow_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BloodDamageShow_.AddEntriesFrom(p1, _repeated_BloodDamageShow_codec);
				}
				break;
			case 120u:
				SkillSound = p1.ReadInt32();
				break;
			case 128u:
			case 130u:
				if (AttackWeapon_ == CommonFields.DefaultWeaponTypes)
				{
					AttackWeapon_ = CommonFields.TempWeaponTypes;
					AttackWeapon_.AddEntriesFrom(p1, _repeated_AttackWeapon_codec);
					if (AttackWeapon_.Count != 0)
					{
						CommonFields.TempWeaponTypes = new RepeatedField<WeaponType>();
					}
					else
					{
						AttackWeapon_ = CommonFields.DefaultWeaponTypes;
					}
				}
				else
				{
					AttackWeapon_.AddEntriesFrom(p1, _repeated_AttackWeapon_codec);
				}
				break;
			case 136u:
			case 138u:
				if (AttackAngle_ == CommonFields.DefaultAttackAngleTypes)
				{
					AttackAngle_ = CommonFields.TempAttackAngleTypes;
					AttackAngle_.AddEntriesFrom(p1, _repeated_AttackAngle_codec);
					if (AttackAngle_.Count != 0)
					{
						CommonFields.TempAttackAngleTypes = new RepeatedField<AttackAngleType>();
					}
					else
					{
						AttackAngle_ = CommonFields.DefaultAttackAngleTypes;
					}
				}
				else
				{
					AttackAngle_.AddEntriesFrom(p1, _repeated_AttackAngle_codec);
				}
				break;
			case 144u:
			case 146u:
				if (AttackStrength_ == CommonFields.DefaultAttackStrengthTypes)
				{
					AttackStrength_ = CommonFields.TempAttackStrengthTypes;
					AttackStrength_.AddEntriesFrom(p1, _repeated_AttackStrength_codec);
					if (AttackStrength_.Count != 0)
					{
						CommonFields.TempAttackStrengthTypes = new RepeatedField<AttackStrengthType>();
					}
					else
					{
						AttackStrength_ = CommonFields.DefaultAttackStrengthTypes;
					}
				}
				else
				{
					AttackStrength_.AddEntriesFrom(p1, _repeated_AttackStrength_codec);
				}
				break;
			case 152u:
				StartEffect = p1.ReadInt32();
				break;
			case 160u:
				SummonEffect = p1.ReadInt32();
				break;
			case 168u:
				SkillAnnounce3CTimelineId = p1.ReadInt32();
				break;
			case 176u:
			case 178u:
				if (MultiPerformDramaBehaviorList_ == CommonFields.DefaultInts)
				{
					MultiPerformDramaBehaviorList_ = CommonFields.TempInts;
					MultiPerformDramaBehaviorList_.AddEntriesFrom(p1, _repeated_MultiPerformDramaBehaviorList_codec);
					if (MultiPerformDramaBehaviorList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MultiPerformDramaBehaviorList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MultiPerformDramaBehaviorList_.AddEntriesFrom(p1, _repeated_MultiPerformDramaBehaviorList_codec);
				}
				break;
			case 186u:
				DramaOnSkillStageStart = string.Intern(p1.ReadString());
				break;
			case 194u:
				DramaOnSkillStageEnd = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
