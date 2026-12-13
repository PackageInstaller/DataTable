using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterInfo : IMessage<ProCharacterInfo>, IMessage, IEquatable<ProCharacterInfo>, IDeepCloneable<ProCharacterInfo>
{
	private static readonly MessageParser<ProCharacterInfo> _parser = new MessageParser<ProCharacterInfo>(() => new ProCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int ExpFieldNumber = 4;

	private int Exp_;

	public const int OugiSkillIdFieldNumber = 5;

	private int OugiSkillId_;

	public const int BattlePowerFieldNumber = 6;

	private int BattlePower_;

	public const int ActiveSkillIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ActiveSkillIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> ActiveSkillIds_ = new RepeatedField<int>();

	public const int PassiveSkillInfosFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_PassiveSkillInfos_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> PassiveSkillInfos_ = new RepeatedField<int>();

	public const int SelectedActiveSkillIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SelectedActiveSkillIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> SelectedActiveSkillIds_ = new RepeatedField<int>();

	public const int SelectedPassiveSkillIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_SelectedPassiveSkillIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> SelectedPassiveSkillIds_ = new RepeatedField<int>();

	public const int WeaponFieldNumber = 11;

	private ProWeaponInfo Weapon_;

	public const int EquipInfosFieldNumber = 12;

	private static readonly FieldCodec<ProCharacterEquipInfo> _repeated_EquipInfos_codec = FieldCodec.ForMessage(98u, ProCharacterEquipInfo.Parser);

	private readonly RepeatedField<ProCharacterEquipInfo> EquipInfos_ = new RepeatedField<ProCharacterEquipInfo>();

	public const int ListStarInfoFieldNumber = 13;

	private ProCharacterListStarInfo ListStarInfo_;

	public const int InnerPowerMainFieldNumber = 16;

	private int InnerPowerMain_;

	public const int InnerPowerSupport1FieldNumber = 17;

	private int InnerPowerSupport1_;

	public const int InnerPowerSupport2FieldNumber = 18;

	private int InnerPowerSupport2_;

	public const int UseCommonInnerPowerPointCountFieldNumber = 19;

	private int UseCommonInnerPowerPointCount_;

	public const int CurrentSkinIdFieldNumber = 20;

	private int CurrentSkinId_;

	public const int OwnedSkinFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_OwnedSkin_codec = FieldCodec.ForInt32(170u);

	private readonly RepeatedField<int> OwnedSkin_ = new RepeatedField<int>();

	public const int StarCrystalInfoFieldNumber = 22;

	private ProCharacterStarCrystalInfo StarCrystalInfo_;

	public const int DivineWeaponUnitInfosFieldNumber = 23;

	private static readonly FieldCodec<ProDivineWeaponEnhanceUnitInfo> _repeated_DivineWeaponUnitInfos_codec = FieldCodec.ForMessage(186u, ProDivineWeaponEnhanceUnitInfo.Parser);

	private readonly RepeatedField<ProDivineWeaponEnhanceUnitInfo> DivineWeaponUnitInfos_ = new RepeatedField<ProDivineWeaponEnhanceUnitInfo>();

	public const int InnerForceInfoFieldNumber = 24;

	private ProCharacterInnerForceInfo InnerForceInfo_;

	public const int CurrentKillEffectIdFieldNumber = 25;

	private int CurrentKillEffectId_;

	public const int GodDemonInfoFieldNumber = 26;

	private ProCharacterGodDemonRefInfo GodDemonInfo_;

	public const int PVPBloodTitleIdFieldNumber = 27;

	private int PVPBloodTitleId_;

	public const int ReInforceIdsFieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_ReInforceIds_codec = FieldCodec.ForInt32(226u);

	private readonly RepeatedField<int> ReInforceIds_ = new RepeatedField<int>();

	public const int OwnedSkillEffectFieldNumber = 29;

	private static readonly FieldCodec<int> _repeated_OwnedSkillEffect_codec = FieldCodec.ForInt32(234u);

	private readonly RepeatedField<int> OwnedSkillEffect_ = new RepeatedField<int>();

	public const int CurrentSkillEffectIdFieldNumber = 30;

	private int CurrentSkillEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OugiSkillId
	{
		get
		{
			return OugiSkillId_;
		}
		set
		{
			OugiSkillId_ = value;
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
	public RepeatedField<int> ActiveSkillIds => ActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkillInfos => PassiveSkillInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedActiveSkillIds => SelectedActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPassiveSkillIds => SelectedPassiveSkillIds_;

	[DebuggerNonUserCode]
	public ProWeaponInfo Weapon
	{
		get
		{
			return Weapon_;
		}
		set
		{
			Weapon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterEquipInfo> EquipInfos => EquipInfos_;

	[DebuggerNonUserCode]
	public ProCharacterListStarInfo ListStarInfo
	{
		get
		{
			return ListStarInfo_;
		}
		set
		{
			ListStarInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerMain
	{
		get
		{
			return InnerPowerMain_;
		}
		set
		{
			InnerPowerMain_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerSupport1
	{
		get
		{
			return InnerPowerSupport1_;
		}
		set
		{
			InnerPowerSupport1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerSupport2
	{
		get
		{
			return InnerPowerSupport2_;
		}
		set
		{
			InnerPowerSupport2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseCommonInnerPowerPointCount
	{
		get
		{
			return UseCommonInnerPowerPointCount_;
		}
		set
		{
			UseCommonInnerPowerPointCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrentSkinId
	{
		get
		{
			return CurrentSkinId_;
		}
		set
		{
			CurrentSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OwnedSkin => OwnedSkin_;

	[DebuggerNonUserCode]
	public ProCharacterStarCrystalInfo StarCrystalInfo
	{
		get
		{
			return StarCrystalInfo_;
		}
		set
		{
			StarCrystalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDivineWeaponEnhanceUnitInfo> DivineWeaponUnitInfos => DivineWeaponUnitInfos_;

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInfo InnerForceInfo
	{
		get
		{
			return InnerForceInfo_;
		}
		set
		{
			InnerForceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrentKillEffectId
	{
		get
		{
			return CurrentKillEffectId_;
		}
		set
		{
			CurrentKillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterGodDemonRefInfo GodDemonInfo
	{
		get
		{
			return GodDemonInfo_;
		}
		set
		{
			GodDemonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PVPBloodTitleId
	{
		get
		{
			return PVPBloodTitleId_;
		}
		set
		{
			PVPBloodTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReInforceIds => ReInforceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OwnedSkillEffect => OwnedSkillEffect_;

	[DebuggerNonUserCode]
	public int CurrentSkillEffectId
	{
		get
		{
			return CurrentSkillEffectId_;
		}
		set
		{
			CurrentSkillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterInfo(ProCharacterInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		Level_ = _1.Level_;
		Star_ = _1.Star_;
		Exp_ = _1.Exp_;
		OugiSkillId_ = _1.OugiSkillId_;
		BattlePower_ = _1.BattlePower_;
		ActiveSkillIds_ = _1.ActiveSkillIds_.Clone();
		PassiveSkillInfos_ = _1.PassiveSkillInfos_.Clone();
		SelectedActiveSkillIds_ = _1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = _1.SelectedPassiveSkillIds_.Clone();
		Weapon_ = ((_1.Weapon_ != null) ? _1.Weapon_.Clone() : null);
		EquipInfos_ = _1.EquipInfos_.Clone();
		ListStarInfo_ = ((_1.ListStarInfo_ != null) ? _1.ListStarInfo_.Clone() : null);
		InnerPowerMain_ = _1.InnerPowerMain_;
		InnerPowerSupport1_ = _1.InnerPowerSupport1_;
		InnerPowerSupport2_ = _1.InnerPowerSupport2_;
		UseCommonInnerPowerPointCount_ = _1.UseCommonInnerPowerPointCount_;
		CurrentSkinId_ = _1.CurrentSkinId_;
		OwnedSkin_ = _1.OwnedSkin_.Clone();
		StarCrystalInfo_ = ((_1.StarCrystalInfo_ != null) ? _1.StarCrystalInfo_.Clone() : null);
		DivineWeaponUnitInfos_ = _1.DivineWeaponUnitInfos_.Clone();
		InnerForceInfo_ = ((_1.InnerForceInfo_ != null) ? _1.InnerForceInfo_.Clone() : null);
		CurrentKillEffectId_ = _1.CurrentKillEffectId_;
		GodDemonInfo_ = ((_1.GodDemonInfo_ != null) ? _1.GodDemonInfo_.Clone() : null);
		PVPBloodTitleId_ = _1.PVPBloodTitleId_;
		ReInforceIds_ = _1.ReInforceIds_.Clone();
		OwnedSkillEffect_ = _1.OwnedSkillEffect_.Clone();
		CurrentSkillEffectId_ = _1.CurrentSkillEffectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterInfo Clone()
	{
		return new ProCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (OugiSkillId != _1.OugiSkillId)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(_1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillInfos_.Equals(_1.PassiveSkillInfos_))
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(_1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(_1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		if (!object.Equals(Weapon, _1.Weapon))
		{
			return false;
		}
		if (!EquipInfos_.Equals(_1.EquipInfos_))
		{
			return false;
		}
		if (!object.Equals(ListStarInfo, _1.ListStarInfo))
		{
			return false;
		}
		if (InnerPowerMain != _1.InnerPowerMain)
		{
			return false;
		}
		if (InnerPowerSupport1 != _1.InnerPowerSupport1)
		{
			return false;
		}
		if (InnerPowerSupport2 != _1.InnerPowerSupport2)
		{
			return false;
		}
		if (UseCommonInnerPowerPointCount != _1.UseCommonInnerPowerPointCount)
		{
			return false;
		}
		if (CurrentSkinId != _1.CurrentSkinId)
		{
			return false;
		}
		if (!OwnedSkin_.Equals(_1.OwnedSkin_))
		{
			return false;
		}
		if (!object.Equals(StarCrystalInfo, _1.StarCrystalInfo))
		{
			return false;
		}
		if (!DivineWeaponUnitInfos_.Equals(_1.DivineWeaponUnitInfos_))
		{
			return false;
		}
		if (!object.Equals(InnerForceInfo, _1.InnerForceInfo))
		{
			return false;
		}
		if (CurrentKillEffectId != _1.CurrentKillEffectId)
		{
			return false;
		}
		if (!object.Equals(GodDemonInfo, _1.GodDemonInfo))
		{
			return false;
		}
		if (PVPBloodTitleId != _1.PVPBloodTitleId)
		{
			return false;
		}
		if (!ReInforceIds_.Equals(_1.ReInforceIds_))
		{
			return false;
		}
		if (!OwnedSkillEffect_.Equals(_1.OwnedSkillEffect_))
		{
			return false;
		}
		if (CurrentSkillEffectId != _1.CurrentSkillEffectId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (OugiSkillId != 0)
		{
			num ^= OugiSkillId.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		num ^= ActiveSkillIds_.GetHashCode();
		num ^= PassiveSkillInfos_.GetHashCode();
		num ^= SelectedActiveSkillIds_.GetHashCode();
		num ^= SelectedPassiveSkillIds_.GetHashCode();
		if (Weapon_ != null)
		{
			num ^= Weapon.GetHashCode();
		}
		num ^= EquipInfos_.GetHashCode();
		if (ListStarInfo_ != null)
		{
			num ^= ListStarInfo.GetHashCode();
		}
		if (InnerPowerMain != 0)
		{
			num ^= InnerPowerMain.GetHashCode();
		}
		if (InnerPowerSupport1 != 0)
		{
			num ^= InnerPowerSupport1.GetHashCode();
		}
		if (InnerPowerSupport2 != 0)
		{
			num ^= InnerPowerSupport2.GetHashCode();
		}
		if (UseCommonInnerPowerPointCount != 0)
		{
			num ^= UseCommonInnerPowerPointCount.GetHashCode();
		}
		if (CurrentSkinId != 0)
		{
			num ^= CurrentSkinId.GetHashCode();
		}
		num ^= OwnedSkin_.GetHashCode();
		if (StarCrystalInfo_ != null)
		{
			num ^= StarCrystalInfo.GetHashCode();
		}
		num ^= DivineWeaponUnitInfos_.GetHashCode();
		if (InnerForceInfo_ != null)
		{
			num ^= InnerForceInfo.GetHashCode();
		}
		if (CurrentKillEffectId != 0)
		{
			num ^= CurrentKillEffectId.GetHashCode();
		}
		if (GodDemonInfo_ != null)
		{
			num ^= GodDemonInfo.GetHashCode();
		}
		if (PVPBloodTitleId != 0)
		{
			num ^= PVPBloodTitleId.GetHashCode();
		}
		num ^= ReInforceIds_.GetHashCode();
		num ^= OwnedSkillEffect_.GetHashCode();
		if (CurrentSkillEffectId != 0)
		{
			num ^= CurrentSkillEffectId.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Star);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Exp);
		}
		if (OugiSkillId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OugiSkillId);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattlePower);
		}
		ActiveSkillIds_.WriteTo(_1, _repeated_ActiveSkillIds_codec);
		PassiveSkillInfos_.WriteTo(_1, _repeated_PassiveSkillInfos_codec);
		SelectedActiveSkillIds_.WriteTo(_1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(_1, _repeated_SelectedPassiveSkillIds_codec);
		if (Weapon_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(Weapon);
		}
		EquipInfos_.WriteTo(_1, _repeated_EquipInfos_codec);
		if (ListStarInfo_ != null)
		{
			_1.WriteRawTag(106);
			_1.WriteMessage(ListStarInfo);
		}
		if (InnerPowerMain != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(InnerPowerMain);
		}
		if (InnerPowerSupport1 != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(InnerPowerSupport1);
		}
		if (InnerPowerSupport2 != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(InnerPowerSupport2);
		}
		if (UseCommonInnerPowerPointCount != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(UseCommonInnerPowerPointCount);
		}
		if (CurrentSkinId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(CurrentSkinId);
		}
		OwnedSkin_.WriteTo(_1, _repeated_OwnedSkin_codec);
		if (StarCrystalInfo_ != null)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteMessage(StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.WriteTo(_1, _repeated_DivineWeaponUnitInfos_codec);
		if (InnerForceInfo_ != null)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteMessage(InnerForceInfo);
		}
		if (CurrentKillEffectId != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(CurrentKillEffectId);
		}
		if (GodDemonInfo_ != null)
		{
			_1.WriteRawTag(210, 1);
			_1.WriteMessage(GodDemonInfo);
		}
		if (PVPBloodTitleId != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(PVPBloodTitleId);
		}
		ReInforceIds_.WriteTo(_1, _repeated_ReInforceIds_codec);
		OwnedSkillEffect_.WriteTo(_1, _repeated_OwnedSkillEffect_codec);
		if (CurrentSkillEffectId != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(CurrentSkillEffectId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (OugiSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OugiSkillId);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		num += ActiveSkillIds_.CalculateSize(_repeated_ActiveSkillIds_codec);
		num += PassiveSkillInfos_.CalculateSize(_repeated_PassiveSkillInfos_codec);
		num += SelectedActiveSkillIds_.CalculateSize(_repeated_SelectedActiveSkillIds_codec);
		num += SelectedPassiveSkillIds_.CalculateSize(_repeated_SelectedPassiveSkillIds_codec);
		if (Weapon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Weapon);
		}
		num += EquipInfos_.CalculateSize(_repeated_EquipInfos_codec);
		if (ListStarInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ListStarInfo);
		}
		if (InnerPowerMain != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InnerPowerMain);
		}
		if (InnerPowerSupport1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InnerPowerSupport1);
		}
		if (InnerPowerSupport2 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InnerPowerSupport2);
		}
		if (UseCommonInnerPowerPointCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UseCommonInnerPowerPointCount);
		}
		if (CurrentSkinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurrentSkinId);
		}
		num += OwnedSkin_.CalculateSize(_repeated_OwnedSkin_codec);
		if (StarCrystalInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(StarCrystalInfo);
		}
		num += DivineWeaponUnitInfos_.CalculateSize(_repeated_DivineWeaponUnitInfos_codec);
		if (InnerForceInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(InnerForceInfo);
		}
		if (CurrentKillEffectId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurrentKillEffectId);
		}
		if (GodDemonInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GodDemonInfo);
		}
		if (PVPBloodTitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PVPBloodTitleId);
		}
		num += ReInforceIds_.CalculateSize(_repeated_ReInforceIds_codec);
		num += OwnedSkillEffect_.CalculateSize(_repeated_OwnedSkillEffect_codec);
		if (CurrentSkillEffectId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurrentSkillEffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
		}
		if (_1.OugiSkillId != 0)
		{
			OugiSkillId = _1.OugiSkillId;
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		ActiveSkillIds_.Add(_1.ActiveSkillIds_);
		PassiveSkillInfos_.Add(_1.PassiveSkillInfos_);
		SelectedActiveSkillIds_.Add(_1.SelectedActiveSkillIds_);
		SelectedPassiveSkillIds_.Add(_1.SelectedPassiveSkillIds_);
		if (_1.Weapon_ != null)
		{
			if (Weapon_ == null)
			{
				Weapon_ = new ProWeaponInfo();
			}
			Weapon.MergeFrom(_1.Weapon);
		}
		EquipInfos_.Add(_1.EquipInfos_);
		if (_1.ListStarInfo_ != null)
		{
			if (ListStarInfo_ == null)
			{
				ListStarInfo_ = new ProCharacterListStarInfo();
			}
			ListStarInfo.MergeFrom(_1.ListStarInfo);
		}
		if (_1.InnerPowerMain != 0)
		{
			InnerPowerMain = _1.InnerPowerMain;
		}
		if (_1.InnerPowerSupport1 != 0)
		{
			InnerPowerSupport1 = _1.InnerPowerSupport1;
		}
		if (_1.InnerPowerSupport2 != 0)
		{
			InnerPowerSupport2 = _1.InnerPowerSupport2;
		}
		if (_1.UseCommonInnerPowerPointCount != 0)
		{
			UseCommonInnerPowerPointCount = _1.UseCommonInnerPowerPointCount;
		}
		if (_1.CurrentSkinId != 0)
		{
			CurrentSkinId = _1.CurrentSkinId;
		}
		OwnedSkin_.Add(_1.OwnedSkin_);
		if (_1.StarCrystalInfo_ != null)
		{
			if (StarCrystalInfo_ == null)
			{
				StarCrystalInfo_ = new ProCharacterStarCrystalInfo();
			}
			StarCrystalInfo.MergeFrom(_1.StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.Add(_1.DivineWeaponUnitInfos_);
		if (_1.InnerForceInfo_ != null)
		{
			if (InnerForceInfo_ == null)
			{
				InnerForceInfo_ = new ProCharacterInnerForceInfo();
			}
			InnerForceInfo.MergeFrom(_1.InnerForceInfo);
		}
		if (_1.CurrentKillEffectId != 0)
		{
			CurrentKillEffectId = _1.CurrentKillEffectId;
		}
		if (_1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(_1.GodDemonInfo);
		}
		if (_1.PVPBloodTitleId != 0)
		{
			PVPBloodTitleId = _1.PVPBloodTitleId;
		}
		ReInforceIds_.Add(_1.ReInforceIds_);
		OwnedSkillEffect_.Add(_1.OwnedSkillEffect_);
		if (_1.CurrentSkillEffectId != 0)
		{
			CurrentSkillEffectId = _1.CurrentSkillEffectId;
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
			case 8u:
				CharId = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Star = _1.ReadInt32();
				break;
			case 32u:
				Exp = _1.ReadInt32();
				break;
			case 40u:
				OugiSkillId = _1.ReadInt32();
				break;
			case 48u:
				BattlePower = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				ActiveSkillIds_.AddEntriesFrom(_1, _repeated_ActiveSkillIds_codec);
				break;
			case 64u:
			case 66u:
				PassiveSkillInfos_.AddEntriesFrom(_1, _repeated_PassiveSkillInfos_codec);
				break;
			case 72u:
			case 74u:
				SelectedActiveSkillIds_.AddEntriesFrom(_1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 80u:
			case 82u:
				SelectedPassiveSkillIds_.AddEntriesFrom(_1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			case 90u:
				if (Weapon_ == null)
				{
					Weapon_ = new ProWeaponInfo();
				}
				_1.ReadMessage(Weapon_);
				break;
			case 98u:
				EquipInfos_.AddEntriesFrom(_1, _repeated_EquipInfos_codec);
				break;
			case 106u:
				if (ListStarInfo_ == null)
				{
					ListStarInfo_ = new ProCharacterListStarInfo();
				}
				_1.ReadMessage(ListStarInfo_);
				break;
			case 128u:
				InnerPowerMain = _1.ReadInt32();
				break;
			case 136u:
				InnerPowerSupport1 = _1.ReadInt32();
				break;
			case 144u:
				InnerPowerSupport2 = _1.ReadInt32();
				break;
			case 152u:
				UseCommonInnerPowerPointCount = _1.ReadInt32();
				break;
			case 160u:
				CurrentSkinId = _1.ReadInt32();
				break;
			case 168u:
			case 170u:
				OwnedSkin_.AddEntriesFrom(_1, _repeated_OwnedSkin_codec);
				break;
			case 178u:
				if (StarCrystalInfo_ == null)
				{
					StarCrystalInfo_ = new ProCharacterStarCrystalInfo();
				}
				_1.ReadMessage(StarCrystalInfo_);
				break;
			case 186u:
				DivineWeaponUnitInfos_.AddEntriesFrom(_1, _repeated_DivineWeaponUnitInfos_codec);
				break;
			case 194u:
				if (InnerForceInfo_ == null)
				{
					InnerForceInfo_ = new ProCharacterInnerForceInfo();
				}
				_1.ReadMessage(InnerForceInfo_);
				break;
			case 200u:
				CurrentKillEffectId = _1.ReadInt32();
				break;
			case 210u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
				}
				_1.ReadMessage(GodDemonInfo_);
				break;
			case 216u:
				PVPBloodTitleId = _1.ReadInt32();
				break;
			case 224u:
			case 226u:
				ReInforceIds_.AddEntriesFrom(_1, _repeated_ReInforceIds_codec);
				break;
			case 232u:
			case 234u:
				OwnedSkillEffect_.AddEntriesFrom(_1, _repeated_OwnedSkillEffect_codec);
				break;
			case 240u:
				CurrentSkillEffectId = _1.ReadInt32();
				break;
			}
		}
	}
}
