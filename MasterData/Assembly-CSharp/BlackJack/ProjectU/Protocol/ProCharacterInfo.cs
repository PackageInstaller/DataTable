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
	public ProCharacterInfo(ProCharacterInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Level_ = p1.Level_;
		Star_ = p1.Star_;
		Exp_ = p1.Exp_;
		OugiSkillId_ = p1.OugiSkillId_;
		BattlePower_ = p1.BattlePower_;
		ActiveSkillIds_ = p1.ActiveSkillIds_.Clone();
		PassiveSkillInfos_ = p1.PassiveSkillInfos_.Clone();
		SelectedActiveSkillIds_ = p1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = p1.SelectedPassiveSkillIds_.Clone();
		Weapon_ = ((p1.Weapon_ != null) ? p1.Weapon_.Clone() : null);
		EquipInfos_ = p1.EquipInfos_.Clone();
		ListStarInfo_ = ((p1.ListStarInfo_ != null) ? p1.ListStarInfo_.Clone() : null);
		InnerPowerMain_ = p1.InnerPowerMain_;
		InnerPowerSupport1_ = p1.InnerPowerSupport1_;
		InnerPowerSupport2_ = p1.InnerPowerSupport2_;
		UseCommonInnerPowerPointCount_ = p1.UseCommonInnerPowerPointCount_;
		CurrentSkinId_ = p1.CurrentSkinId_;
		OwnedSkin_ = p1.OwnedSkin_.Clone();
		StarCrystalInfo_ = ((p1.StarCrystalInfo_ != null) ? p1.StarCrystalInfo_.Clone() : null);
		DivineWeaponUnitInfos_ = p1.DivineWeaponUnitInfos_.Clone();
		InnerForceInfo_ = ((p1.InnerForceInfo_ != null) ? p1.InnerForceInfo_.Clone() : null);
		CurrentKillEffectId_ = p1.CurrentKillEffectId_;
		GodDemonInfo_ = ((p1.GodDemonInfo_ != null) ? p1.GodDemonInfo_.Clone() : null);
		PVPBloodTitleId_ = p1.PVPBloodTitleId_;
		ReInforceIds_ = p1.ReInforceIds_.Clone();
		OwnedSkillEffect_ = p1.OwnedSkillEffect_.Clone();
		CurrentSkillEffectId_ = p1.CurrentSkillEffectId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterInfo Clone()
	{
		return new ProCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (OugiSkillId != p1.OugiSkillId)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(p1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillInfos_.Equals(p1.PassiveSkillInfos_))
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(p1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(p1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		if (!object.Equals(Weapon, p1.Weapon))
		{
			return false;
		}
		if (!EquipInfos_.Equals(p1.EquipInfos_))
		{
			return false;
		}
		if (!object.Equals(ListStarInfo, p1.ListStarInfo))
		{
			return false;
		}
		if (InnerPowerMain != p1.InnerPowerMain)
		{
			return false;
		}
		if (InnerPowerSupport1 != p1.InnerPowerSupport1)
		{
			return false;
		}
		if (InnerPowerSupport2 != p1.InnerPowerSupport2)
		{
			return false;
		}
		if (UseCommonInnerPowerPointCount != p1.UseCommonInnerPowerPointCount)
		{
			return false;
		}
		if (CurrentSkinId != p1.CurrentSkinId)
		{
			return false;
		}
		if (!OwnedSkin_.Equals(p1.OwnedSkin_))
		{
			return false;
		}
		if (!object.Equals(StarCrystalInfo, p1.StarCrystalInfo))
		{
			return false;
		}
		if (!DivineWeaponUnitInfos_.Equals(p1.DivineWeaponUnitInfos_))
		{
			return false;
		}
		if (!object.Equals(InnerForceInfo, p1.InnerForceInfo))
		{
			return false;
		}
		if (CurrentKillEffectId != p1.CurrentKillEffectId)
		{
			return false;
		}
		if (!object.Equals(GodDemonInfo, p1.GodDemonInfo))
		{
			return false;
		}
		if (PVPBloodTitleId != p1.PVPBloodTitleId)
		{
			return false;
		}
		if (!ReInforceIds_.Equals(p1.ReInforceIds_))
		{
			return false;
		}
		if (!OwnedSkillEffect_.Equals(p1.OwnedSkillEffect_))
		{
			return false;
		}
		if (CurrentSkillEffectId != p1.CurrentSkillEffectId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Star);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Exp);
		}
		if (OugiSkillId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OugiSkillId);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattlePower);
		}
		ActiveSkillIds_.WriteTo(p1, _repeated_ActiveSkillIds_codec);
		PassiveSkillInfos_.WriteTo(p1, _repeated_PassiveSkillInfos_codec);
		SelectedActiveSkillIds_.WriteTo(p1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(p1, _repeated_SelectedPassiveSkillIds_codec);
		if (Weapon_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(Weapon);
		}
		EquipInfos_.WriteTo(p1, _repeated_EquipInfos_codec);
		if (ListStarInfo_ != null)
		{
			p1.WriteRawTag(106);
			p1.WriteMessage(ListStarInfo);
		}
		if (InnerPowerMain != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(InnerPowerMain);
		}
		if (InnerPowerSupport1 != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(InnerPowerSupport1);
		}
		if (InnerPowerSupport2 != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(InnerPowerSupport2);
		}
		if (UseCommonInnerPowerPointCount != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(UseCommonInnerPowerPointCount);
		}
		if (CurrentSkinId != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(CurrentSkinId);
		}
		OwnedSkin_.WriteTo(p1, _repeated_OwnedSkin_codec);
		if (StarCrystalInfo_ != null)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteMessage(StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.WriteTo(p1, _repeated_DivineWeaponUnitInfos_codec);
		if (InnerForceInfo_ != null)
		{
			p1.WriteRawTag(194, 1);
			p1.WriteMessage(InnerForceInfo);
		}
		if (CurrentKillEffectId != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(CurrentKillEffectId);
		}
		if (GodDemonInfo_ != null)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteMessage(GodDemonInfo);
		}
		if (PVPBloodTitleId != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(PVPBloodTitleId);
		}
		ReInforceIds_.WriteTo(p1, _repeated_ReInforceIds_codec);
		OwnedSkillEffect_.WriteTo(p1, _repeated_OwnedSkillEffect_codec);
		if (CurrentSkillEffectId != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(CurrentSkillEffectId);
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
	public void MergeFrom(ProCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		if (p1.Exp != 0)
		{
			Exp = p1.Exp;
		}
		if (p1.OugiSkillId != 0)
		{
			OugiSkillId = p1.OugiSkillId;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		ActiveSkillIds_.Add(p1.ActiveSkillIds_);
		PassiveSkillInfos_.Add(p1.PassiveSkillInfos_);
		SelectedActiveSkillIds_.Add(p1.SelectedActiveSkillIds_);
		SelectedPassiveSkillIds_.Add(p1.SelectedPassiveSkillIds_);
		if (p1.Weapon_ != null)
		{
			if (Weapon_ == null)
			{
				Weapon_ = new ProWeaponInfo();
			}
			Weapon.MergeFrom(p1.Weapon);
		}
		EquipInfos_.Add(p1.EquipInfos_);
		if (p1.ListStarInfo_ != null)
		{
			if (ListStarInfo_ == null)
			{
				ListStarInfo_ = new ProCharacterListStarInfo();
			}
			ListStarInfo.MergeFrom(p1.ListStarInfo);
		}
		if (p1.InnerPowerMain != 0)
		{
			InnerPowerMain = p1.InnerPowerMain;
		}
		if (p1.InnerPowerSupport1 != 0)
		{
			InnerPowerSupport1 = p1.InnerPowerSupport1;
		}
		if (p1.InnerPowerSupport2 != 0)
		{
			InnerPowerSupport2 = p1.InnerPowerSupport2;
		}
		if (p1.UseCommonInnerPowerPointCount != 0)
		{
			UseCommonInnerPowerPointCount = p1.UseCommonInnerPowerPointCount;
		}
		if (p1.CurrentSkinId != 0)
		{
			CurrentSkinId = p1.CurrentSkinId;
		}
		OwnedSkin_.Add(p1.OwnedSkin_);
		if (p1.StarCrystalInfo_ != null)
		{
			if (StarCrystalInfo_ == null)
			{
				StarCrystalInfo_ = new ProCharacterStarCrystalInfo();
			}
			StarCrystalInfo.MergeFrom(p1.StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.Add(p1.DivineWeaponUnitInfos_);
		if (p1.InnerForceInfo_ != null)
		{
			if (InnerForceInfo_ == null)
			{
				InnerForceInfo_ = new ProCharacterInnerForceInfo();
			}
			InnerForceInfo.MergeFrom(p1.InnerForceInfo);
		}
		if (p1.CurrentKillEffectId != 0)
		{
			CurrentKillEffectId = p1.CurrentKillEffectId;
		}
		if (p1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(p1.GodDemonInfo);
		}
		if (p1.PVPBloodTitleId != 0)
		{
			PVPBloodTitleId = p1.PVPBloodTitleId;
		}
		ReInforceIds_.Add(p1.ReInforceIds_);
		OwnedSkillEffect_.Add(p1.OwnedSkillEffect_);
		if (p1.CurrentSkillEffectId != 0)
		{
			CurrentSkillEffectId = p1.CurrentSkillEffectId;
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Star = p1.ReadInt32();
				break;
			case 32u:
				Exp = p1.ReadInt32();
				break;
			case 40u:
				OugiSkillId = p1.ReadInt32();
				break;
			case 48u:
				BattlePower = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				ActiveSkillIds_.AddEntriesFrom(p1, _repeated_ActiveSkillIds_codec);
				break;
			case 64u:
			case 66u:
				PassiveSkillInfos_.AddEntriesFrom(p1, _repeated_PassiveSkillInfos_codec);
				break;
			case 72u:
			case 74u:
				SelectedActiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 80u:
			case 82u:
				SelectedPassiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			case 90u:
				if (Weapon_ == null)
				{
					Weapon_ = new ProWeaponInfo();
				}
				p1.ReadMessage(Weapon_);
				break;
			case 98u:
				EquipInfos_.AddEntriesFrom(p1, _repeated_EquipInfos_codec);
				break;
			case 106u:
				if (ListStarInfo_ == null)
				{
					ListStarInfo_ = new ProCharacterListStarInfo();
				}
				p1.ReadMessage(ListStarInfo_);
				break;
			case 128u:
				InnerPowerMain = p1.ReadInt32();
				break;
			case 136u:
				InnerPowerSupport1 = p1.ReadInt32();
				break;
			case 144u:
				InnerPowerSupport2 = p1.ReadInt32();
				break;
			case 152u:
				UseCommonInnerPowerPointCount = p1.ReadInt32();
				break;
			case 160u:
				CurrentSkinId = p1.ReadInt32();
				break;
			case 168u:
			case 170u:
				OwnedSkin_.AddEntriesFrom(p1, _repeated_OwnedSkin_codec);
				break;
			case 178u:
				if (StarCrystalInfo_ == null)
				{
					StarCrystalInfo_ = new ProCharacterStarCrystalInfo();
				}
				p1.ReadMessage(StarCrystalInfo_);
				break;
			case 186u:
				DivineWeaponUnitInfos_.AddEntriesFrom(p1, _repeated_DivineWeaponUnitInfos_codec);
				break;
			case 194u:
				if (InnerForceInfo_ == null)
				{
					InnerForceInfo_ = new ProCharacterInnerForceInfo();
				}
				p1.ReadMessage(InnerForceInfo_);
				break;
			case 200u:
				CurrentKillEffectId = p1.ReadInt32();
				break;
			case 210u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
				}
				p1.ReadMessage(GodDemonInfo_);
				break;
			case 216u:
				PVPBloodTitleId = p1.ReadInt32();
				break;
			case 224u:
			case 226u:
				ReInforceIds_.AddEntriesFrom(p1, _repeated_ReInforceIds_codec);
				break;
			case 232u:
			case 234u:
				OwnedSkillEffect_.AddEntriesFrom(p1, _repeated_OwnedSkillEffect_codec);
				break;
			case 240u:
				CurrentSkillEffectId = p1.ReadInt32();
				break;
			}
		}
	}
}
