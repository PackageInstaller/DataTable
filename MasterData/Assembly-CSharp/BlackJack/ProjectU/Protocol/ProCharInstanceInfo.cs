using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharInstanceInfo : IMessage<ProCharInstanceInfo>, IMessage, IEquatable<ProCharInstanceInfo>, IDeepCloneable<ProCharInstanceInfo>
{
	private static readonly MessageParser<ProCharInstanceInfo> _parser = new MessageParser<ProCharInstanceInfo>(() => new ProCharInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int HpPercentFieldNumber = 4;

	private int HpPercent_;

	public const int BtNameFieldNumber = 5;

	private string BtName_ = "";

	public const int BattlePowerFieldNumber = 6;

	private int BattlePower_;

	public const int SkillIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_SkillIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> SkillIds_ = new RepeatedField<int>();

	public const int PassiveSkillIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_PassiveSkillIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> PassiveSkillIds_ = new RepeatedField<int>();

	public const int EquipsFieldNumber = 9;

	private static readonly FieldCodec<ProCharacterEquipInstanceInfo> _repeated_Equips_codec = FieldCodec.ForMessage(74u, ProCharacterEquipInstanceInfo.Parser);

	private readonly RepeatedField<ProCharacterEquipInstanceInfo> Equips_ = new RepeatedField<ProCharacterEquipInstanceInfo>();

	public const int WeaponFieldNumber = 10;

	private ProWeaponInstanceInfo Weapon_;

	public const int StargazingInfosFieldNumber = 11;

	private static readonly FieldCodec<ProCharacterStargazingStepInstanceInfo> _repeated_StargazingInfos_codec = FieldCodec.ForMessage(90u, ProCharacterStargazingStepInstanceInfo.Parser);

	private readonly RepeatedField<ProCharacterStargazingStepInstanceInfo> StargazingInfos_ = new RepeatedField<ProCharacterStargazingStepInstanceInfo>();

	public const int InnerPowerMainFieldNumber = 12;

	private int InnerPowerMain_;

	public const int InnerPowerSupport1FieldNumber = 13;

	private int InnerPowerSupport1_;

	public const int InnerPowerSupport2FieldNumber = 14;

	private int InnerPowerSupport2_;

	public const int CurrentSkinIdFieldNumber = 15;

	private int CurrentSkinId_;

	public const int FetterInfosFieldNumber = 16;

	private static readonly FieldCodec<ProCharacterFetterInfo> _repeated_FetterInfos_codec = FieldCodec.ForMessage(130u, ProCharacterFetterInfo.Parser);

	private readonly RepeatedField<ProCharacterFetterInfo> FetterInfos_ = new RepeatedField<ProCharacterFetterInfo>();

	public const int StarCrystalInfoFieldNumber = 17;

	private ProCharInstanceStarCrystalInfo StarCrystalInfo_;

	public const int DivineWeaponUnitInfosFieldNumber = 18;

	private static readonly FieldCodec<ProDivineWeaponEnhanceUnitInfo> _repeated_DivineWeaponUnitInfos_codec = FieldCodec.ForMessage(146u, ProDivineWeaponEnhanceUnitInfo.Parser);

	private readonly RepeatedField<ProDivineWeaponEnhanceUnitInfo> DivineWeaponUnitInfos_ = new RepeatedField<ProDivineWeaponEnhanceUnitInfo>();

	public const int BigStarStepInfosFieldNumber = 19;

	private static readonly FieldCodec<ProCharacterStargazingStepInstanceInfo> _repeated_BigStarStepInfos_codec = FieldCodec.ForMessage(154u, ProCharacterStargazingStepInstanceInfo.Parser);

	private readonly RepeatedField<ProCharacterStargazingStepInstanceInfo> BigStarStepInfos_ = new RepeatedField<ProCharacterStargazingStepInstanceInfo>();

	public const int SelectBigStarStepIdFieldNumber = 20;

	private int SelectBigStarStepId_;

	public const int InnerForceInfoFieldNumber = 21;

	private ProCharacterInnerForceInstanceInfo InnerForceInfo_;

	public const int IsBasicInfoFieldNumber = 22;

	private bool IsBasicInfo_;

	public const int HpValueFieldNumber = 23;

	private int HpValue_;

	public const int CurrentKillEffectIdFieldNumber = 24;

	private int CurrentKillEffectId_;

	public const int GodDemonInfoFieldNumber = 25;

	private ProCharInstanceGodDemonRefInfo GodDemonInfo_;

	public const int SourceFromFieldNumber = 26;

	private int SourceFrom_;

	public const int PVPBloodTitleIdFieldNumber = 27;

	private int PVPBloodTitleId_;

	public const int ReInforceIdsFieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_ReInforceIds_codec = FieldCodec.ForInt32(226u);

	private readonly RepeatedField<int> ReInforceIds_ = new RepeatedField<int>();

	public const int CurrentSkillEffectIdFieldNumber = 29;

	private int CurrentSkillEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(37);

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
	public int HpPercent
	{
		get
		{
			return HpPercent_;
		}
		set
		{
			HpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BtName
	{
		get
		{
			return BtName_;
		}
		set
		{
			BtName_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<int> SkillIds => SkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkillIds => PassiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterEquipInstanceInfo> Equips => Equips_;

	[DebuggerNonUserCode]
	public ProWeaponInstanceInfo Weapon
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
	public RepeatedField<ProCharacterStargazingStepInstanceInfo> StargazingInfos => StargazingInfos_;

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
	public RepeatedField<ProCharacterFetterInfo> FetterInfos => FetterInfos_;

	[DebuggerNonUserCode]
	public ProCharInstanceStarCrystalInfo StarCrystalInfo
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
	public RepeatedField<ProCharacterStargazingStepInstanceInfo> BigStarStepInfos => BigStarStepInfos_;

	[DebuggerNonUserCode]
	public int SelectBigStarStepId
	{
		get
		{
			return SelectBigStarStepId_;
		}
		set
		{
			SelectBigStarStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInstanceInfo InnerForceInfo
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
	public bool IsBasicInfo
	{
		get
		{
			return IsBasicInfo_;
		}
		set
		{
			IsBasicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpValue
	{
		get
		{
			return HpValue_;
		}
		set
		{
			HpValue_ = value;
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
	public ProCharInstanceGodDemonRefInfo GodDemonInfo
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
	public int SourceFrom
	{
		get
		{
			return SourceFrom_;
		}
		set
		{
			SourceFrom_ = value;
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
	public ProCharInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharInstanceInfo(ProCharInstanceInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		Level_ = _1.Level_;
		Star_ = _1.Star_;
		HpPercent_ = _1.HpPercent_;
		BtName_ = _1.BtName_;
		BattlePower_ = _1.BattlePower_;
		SkillIds_ = _1.SkillIds_.Clone();
		PassiveSkillIds_ = _1.PassiveSkillIds_.Clone();
		Equips_ = _1.Equips_.Clone();
		Weapon_ = ((_1.Weapon_ != null) ? _1.Weapon_.Clone() : null);
		StargazingInfos_ = _1.StargazingInfos_.Clone();
		InnerPowerMain_ = _1.InnerPowerMain_;
		InnerPowerSupport1_ = _1.InnerPowerSupport1_;
		InnerPowerSupport2_ = _1.InnerPowerSupport2_;
		CurrentSkinId_ = _1.CurrentSkinId_;
		FetterInfos_ = _1.FetterInfos_.Clone();
		StarCrystalInfo_ = ((_1.StarCrystalInfo_ != null) ? _1.StarCrystalInfo_.Clone() : null);
		DivineWeaponUnitInfos_ = _1.DivineWeaponUnitInfos_.Clone();
		BigStarStepInfos_ = _1.BigStarStepInfos_.Clone();
		SelectBigStarStepId_ = _1.SelectBigStarStepId_;
		InnerForceInfo_ = ((_1.InnerForceInfo_ != null) ? _1.InnerForceInfo_.Clone() : null);
		IsBasicInfo_ = _1.IsBasicInfo_;
		HpValue_ = _1.HpValue_;
		CurrentKillEffectId_ = _1.CurrentKillEffectId_;
		GodDemonInfo_ = ((_1.GodDemonInfo_ != null) ? _1.GodDemonInfo_.Clone() : null);
		SourceFrom_ = _1.SourceFrom_;
		PVPBloodTitleId_ = _1.PVPBloodTitleId_;
		ReInforceIds_ = _1.ReInforceIds_.Clone();
		CurrentSkillEffectId_ = _1.CurrentSkillEffectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharInstanceInfo Clone()
	{
		return new ProCharInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharInstanceInfo _1)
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
		if (HpPercent != _1.HpPercent)
		{
			return false;
		}
		if (BtName != _1.BtName)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (!SkillIds_.Equals(_1.SkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(_1.PassiveSkillIds_))
		{
			return false;
		}
		if (!Equips_.Equals(_1.Equips_))
		{
			return false;
		}
		if (!object.Equals(Weapon, _1.Weapon))
		{
			return false;
		}
		if (!StargazingInfos_.Equals(_1.StargazingInfos_))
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
		if (CurrentSkinId != _1.CurrentSkinId)
		{
			return false;
		}
		if (!FetterInfos_.Equals(_1.FetterInfos_))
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
		if (!BigStarStepInfos_.Equals(_1.BigStarStepInfos_))
		{
			return false;
		}
		if (SelectBigStarStepId != _1.SelectBigStarStepId)
		{
			return false;
		}
		if (!object.Equals(InnerForceInfo, _1.InnerForceInfo))
		{
			return false;
		}
		if (IsBasicInfo != _1.IsBasicInfo)
		{
			return false;
		}
		if (HpValue != _1.HpValue)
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
		if (SourceFrom != _1.SourceFrom)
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
		if (HpPercent != 0)
		{
			num ^= HpPercent.GetHashCode();
		}
		if (BtName.Length != 0)
		{
			num ^= BtName.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		num ^= SkillIds_.GetHashCode();
		num ^= PassiveSkillIds_.GetHashCode();
		num ^= Equips_.GetHashCode();
		if (Weapon_ != null)
		{
			num ^= Weapon.GetHashCode();
		}
		num ^= StargazingInfos_.GetHashCode();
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
		if (CurrentSkinId != 0)
		{
			num ^= CurrentSkinId.GetHashCode();
		}
		num ^= FetterInfos_.GetHashCode();
		if (StarCrystalInfo_ != null)
		{
			num ^= StarCrystalInfo.GetHashCode();
		}
		num ^= DivineWeaponUnitInfos_.GetHashCode();
		num ^= BigStarStepInfos_.GetHashCode();
		if (SelectBigStarStepId != 0)
		{
			num ^= SelectBigStarStepId.GetHashCode();
		}
		if (InnerForceInfo_ != null)
		{
			num ^= InnerForceInfo.GetHashCode();
		}
		if (IsBasicInfo)
		{
			num ^= IsBasicInfo.GetHashCode();
		}
		if (HpValue != 0)
		{
			num ^= HpValue.GetHashCode();
		}
		if (CurrentKillEffectId != 0)
		{
			num ^= CurrentKillEffectId.GetHashCode();
		}
		if (GodDemonInfo_ != null)
		{
			num ^= GodDemonInfo.GetHashCode();
		}
		if (SourceFrom != 0)
		{
			num ^= SourceFrom.GetHashCode();
		}
		if (PVPBloodTitleId != 0)
		{
			num ^= PVPBloodTitleId.GetHashCode();
		}
		num ^= ReInforceIds_.GetHashCode();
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
		if (HpPercent != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HpPercent);
		}
		if (BtName.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(BtName);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattlePower);
		}
		SkillIds_.WriteTo(_1, _repeated_SkillIds_codec);
		PassiveSkillIds_.WriteTo(_1, _repeated_PassiveSkillIds_codec);
		Equips_.WriteTo(_1, _repeated_Equips_codec);
		if (Weapon_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(Weapon);
		}
		StargazingInfos_.WriteTo(_1, _repeated_StargazingInfos_codec);
		if (InnerPowerMain != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(InnerPowerMain);
		}
		if (InnerPowerSupport1 != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(InnerPowerSupport1);
		}
		if (InnerPowerSupport2 != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(InnerPowerSupport2);
		}
		if (CurrentSkinId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(CurrentSkinId);
		}
		FetterInfos_.WriteTo(_1, _repeated_FetterInfos_codec);
		if (StarCrystalInfo_ != null)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteMessage(StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.WriteTo(_1, _repeated_DivineWeaponUnitInfos_codec);
		BigStarStepInfos_.WriteTo(_1, _repeated_BigStarStepInfos_codec);
		if (SelectBigStarStepId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(SelectBigStarStepId);
		}
		if (InnerForceInfo_ != null)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteMessage(InnerForceInfo);
		}
		if (IsBasicInfo)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteBool(IsBasicInfo);
		}
		if (HpValue != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(HpValue);
		}
		if (CurrentKillEffectId != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(CurrentKillEffectId);
		}
		if (GodDemonInfo_ != null)
		{
			_1.WriteRawTag(202, 1);
			_1.WriteMessage(GodDemonInfo);
		}
		if (SourceFrom != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(SourceFrom);
		}
		if (PVPBloodTitleId != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(PVPBloodTitleId);
		}
		ReInforceIds_.WriteTo(_1, _repeated_ReInforceIds_codec);
		if (CurrentSkillEffectId != 0)
		{
			_1.WriteRawTag(232, 1);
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
		if (HpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpPercent);
		}
		if (BtName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BtName);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		num += SkillIds_.CalculateSize(_repeated_SkillIds_codec);
		num += PassiveSkillIds_.CalculateSize(_repeated_PassiveSkillIds_codec);
		num += Equips_.CalculateSize(_repeated_Equips_codec);
		if (Weapon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Weapon);
		}
		num += StargazingInfos_.CalculateSize(_repeated_StargazingInfos_codec);
		if (InnerPowerMain != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerMain);
		}
		if (InnerPowerSupport1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerSupport1);
		}
		if (InnerPowerSupport2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerSupport2);
		}
		if (CurrentSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentSkinId);
		}
		num += FetterInfos_.CalculateSize(_repeated_FetterInfos_codec);
		if (StarCrystalInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(StarCrystalInfo);
		}
		num += DivineWeaponUnitInfos_.CalculateSize(_repeated_DivineWeaponUnitInfos_codec);
		num += BigStarStepInfos_.CalculateSize(_repeated_BigStarStepInfos_codec);
		if (SelectBigStarStepId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SelectBigStarStepId);
		}
		if (InnerForceInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(InnerForceInfo);
		}
		if (IsBasicInfo)
		{
			num += 3;
		}
		if (HpValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HpValue);
		}
		if (CurrentKillEffectId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurrentKillEffectId);
		}
		if (GodDemonInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GodDemonInfo);
		}
		if (SourceFrom != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SourceFrom);
		}
		if (PVPBloodTitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PVPBloodTitleId);
		}
		num += ReInforceIds_.CalculateSize(_repeated_ReInforceIds_codec);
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
	public void MergeFrom(ProCharInstanceInfo _1)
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
		if (_1.HpPercent != 0)
		{
			HpPercent = _1.HpPercent;
		}
		if (_1.BtName.Length != 0)
		{
			BtName = _1.BtName;
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		SkillIds_.Add(_1.SkillIds_);
		PassiveSkillIds_.Add(_1.PassiveSkillIds_);
		Equips_.Add(_1.Equips_);
		if (_1.Weapon_ != null)
		{
			if (Weapon_ == null)
			{
				Weapon_ = new ProWeaponInstanceInfo();
			}
			Weapon.MergeFrom(_1.Weapon);
		}
		StargazingInfos_.Add(_1.StargazingInfos_);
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
		if (_1.CurrentSkinId != 0)
		{
			CurrentSkinId = _1.CurrentSkinId;
		}
		FetterInfos_.Add(_1.FetterInfos_);
		if (_1.StarCrystalInfo_ != null)
		{
			if (StarCrystalInfo_ == null)
			{
				StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
			}
			StarCrystalInfo.MergeFrom(_1.StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.Add(_1.DivineWeaponUnitInfos_);
		BigStarStepInfos_.Add(_1.BigStarStepInfos_);
		if (_1.SelectBigStarStepId != 0)
		{
			SelectBigStarStepId = _1.SelectBigStarStepId;
		}
		if (_1.InnerForceInfo_ != null)
		{
			if (InnerForceInfo_ == null)
			{
				InnerForceInfo_ = new ProCharacterInnerForceInstanceInfo();
			}
			InnerForceInfo.MergeFrom(_1.InnerForceInfo);
		}
		if (_1.IsBasicInfo)
		{
			IsBasicInfo = _1.IsBasicInfo;
		}
		if (_1.HpValue != 0)
		{
			HpValue = _1.HpValue;
		}
		if (_1.CurrentKillEffectId != 0)
		{
			CurrentKillEffectId = _1.CurrentKillEffectId;
		}
		if (_1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(_1.GodDemonInfo);
		}
		if (_1.SourceFrom != 0)
		{
			SourceFrom = _1.SourceFrom;
		}
		if (_1.PVPBloodTitleId != 0)
		{
			PVPBloodTitleId = _1.PVPBloodTitleId;
		}
		ReInforceIds_.Add(_1.ReInforceIds_);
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
				HpPercent = _1.ReadInt32();
				break;
			case 42u:
				BtName = _1.ReadString();
				break;
			case 48u:
				BattlePower = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				SkillIds_.AddEntriesFrom(_1, _repeated_SkillIds_codec);
				break;
			case 64u:
			case 66u:
				PassiveSkillIds_.AddEntriesFrom(_1, _repeated_PassiveSkillIds_codec);
				break;
			case 74u:
				Equips_.AddEntriesFrom(_1, _repeated_Equips_codec);
				break;
			case 82u:
				if (Weapon_ == null)
				{
					Weapon_ = new ProWeaponInstanceInfo();
				}
				_1.ReadMessage(Weapon_);
				break;
			case 90u:
				StargazingInfos_.AddEntriesFrom(_1, _repeated_StargazingInfos_codec);
				break;
			case 96u:
				InnerPowerMain = _1.ReadInt32();
				break;
			case 104u:
				InnerPowerSupport1 = _1.ReadInt32();
				break;
			case 112u:
				InnerPowerSupport2 = _1.ReadInt32();
				break;
			case 120u:
				CurrentSkinId = _1.ReadInt32();
				break;
			case 130u:
				FetterInfos_.AddEntriesFrom(_1, _repeated_FetterInfos_codec);
				break;
			case 138u:
				if (StarCrystalInfo_ == null)
				{
					StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
				}
				_1.ReadMessage(StarCrystalInfo_);
				break;
			case 146u:
				DivineWeaponUnitInfos_.AddEntriesFrom(_1, _repeated_DivineWeaponUnitInfos_codec);
				break;
			case 154u:
				BigStarStepInfos_.AddEntriesFrom(_1, _repeated_BigStarStepInfos_codec);
				break;
			case 160u:
				SelectBigStarStepId = _1.ReadInt32();
				break;
			case 170u:
				if (InnerForceInfo_ == null)
				{
					InnerForceInfo_ = new ProCharacterInnerForceInstanceInfo();
				}
				_1.ReadMessage(InnerForceInfo_);
				break;
			case 176u:
				IsBasicInfo = _1.ReadBool();
				break;
			case 184u:
				HpValue = _1.ReadInt32();
				break;
			case 192u:
				CurrentKillEffectId = _1.ReadInt32();
				break;
			case 202u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
				}
				_1.ReadMessage(GodDemonInfo_);
				break;
			case 208u:
				SourceFrom = _1.ReadInt32();
				break;
			case 216u:
				PVPBloodTitleId = _1.ReadInt32();
				break;
			case 224u:
			case 226u:
				ReInforceIds_.AddEntriesFrom(_1, _repeated_ReInforceIds_codec);
				break;
			case 232u:
				CurrentSkillEffectId = _1.ReadInt32();
				break;
			}
		}
	}
}
