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
	public ProCharInstanceInfo(ProCharInstanceInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Level_ = p1.Level_;
		Star_ = p1.Star_;
		HpPercent_ = p1.HpPercent_;
		BtName_ = p1.BtName_;
		BattlePower_ = p1.BattlePower_;
		SkillIds_ = p1.SkillIds_.Clone();
		PassiveSkillIds_ = p1.PassiveSkillIds_.Clone();
		Equips_ = p1.Equips_.Clone();
		Weapon_ = ((p1.Weapon_ != null) ? p1.Weapon_.Clone() : null);
		StargazingInfos_ = p1.StargazingInfos_.Clone();
		InnerPowerMain_ = p1.InnerPowerMain_;
		InnerPowerSupport1_ = p1.InnerPowerSupport1_;
		InnerPowerSupport2_ = p1.InnerPowerSupport2_;
		CurrentSkinId_ = p1.CurrentSkinId_;
		FetterInfos_ = p1.FetterInfos_.Clone();
		StarCrystalInfo_ = ((p1.StarCrystalInfo_ != null) ? p1.StarCrystalInfo_.Clone() : null);
		DivineWeaponUnitInfos_ = p1.DivineWeaponUnitInfos_.Clone();
		BigStarStepInfos_ = p1.BigStarStepInfos_.Clone();
		SelectBigStarStepId_ = p1.SelectBigStarStepId_;
		InnerForceInfo_ = ((p1.InnerForceInfo_ != null) ? p1.InnerForceInfo_.Clone() : null);
		IsBasicInfo_ = p1.IsBasicInfo_;
		HpValue_ = p1.HpValue_;
		CurrentKillEffectId_ = p1.CurrentKillEffectId_;
		GodDemonInfo_ = ((p1.GodDemonInfo_ != null) ? p1.GodDemonInfo_.Clone() : null);
		SourceFrom_ = p1.SourceFrom_;
		PVPBloodTitleId_ = p1.PVPBloodTitleId_;
		ReInforceIds_ = p1.ReInforceIds_.Clone();
		CurrentSkillEffectId_ = p1.CurrentSkillEffectId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharInstanceInfo Clone()
	{
		return new ProCharInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharInstanceInfo p1)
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
		if (HpPercent != p1.HpPercent)
		{
			return false;
		}
		if (BtName != p1.BtName)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (!SkillIds_.Equals(p1.SkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(p1.PassiveSkillIds_))
		{
			return false;
		}
		if (!Equips_.Equals(p1.Equips_))
		{
			return false;
		}
		if (!object.Equals(Weapon, p1.Weapon))
		{
			return false;
		}
		if (!StargazingInfos_.Equals(p1.StargazingInfos_))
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
		if (CurrentSkinId != p1.CurrentSkinId)
		{
			return false;
		}
		if (!FetterInfos_.Equals(p1.FetterInfos_))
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
		if (!BigStarStepInfos_.Equals(p1.BigStarStepInfos_))
		{
			return false;
		}
		if (SelectBigStarStepId != p1.SelectBigStarStepId)
		{
			return false;
		}
		if (!object.Equals(InnerForceInfo, p1.InnerForceInfo))
		{
			return false;
		}
		if (IsBasicInfo != p1.IsBasicInfo)
		{
			return false;
		}
		if (HpValue != p1.HpValue)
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
		if (SourceFrom != p1.SourceFrom)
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
		if (HpPercent != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HpPercent);
		}
		if (BtName.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(BtName);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattlePower);
		}
		SkillIds_.WriteTo(p1, _repeated_SkillIds_codec);
		PassiveSkillIds_.WriteTo(p1, _repeated_PassiveSkillIds_codec);
		Equips_.WriteTo(p1, _repeated_Equips_codec);
		if (Weapon_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(Weapon);
		}
		StargazingInfos_.WriteTo(p1, _repeated_StargazingInfos_codec);
		if (InnerPowerMain != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(InnerPowerMain);
		}
		if (InnerPowerSupport1 != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(InnerPowerSupport1);
		}
		if (InnerPowerSupport2 != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(InnerPowerSupport2);
		}
		if (CurrentSkinId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(CurrentSkinId);
		}
		FetterInfos_.WriteTo(p1, _repeated_FetterInfos_codec);
		if (StarCrystalInfo_ != null)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteMessage(StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.WriteTo(p1, _repeated_DivineWeaponUnitInfos_codec);
		BigStarStepInfos_.WriteTo(p1, _repeated_BigStarStepInfos_codec);
		if (SelectBigStarStepId != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(SelectBigStarStepId);
		}
		if (InnerForceInfo_ != null)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteMessage(InnerForceInfo);
		}
		if (IsBasicInfo)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteBool(IsBasicInfo);
		}
		if (HpValue != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(HpValue);
		}
		if (CurrentKillEffectId != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(CurrentKillEffectId);
		}
		if (GodDemonInfo_ != null)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteMessage(GodDemonInfo);
		}
		if (SourceFrom != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(SourceFrom);
		}
		if (PVPBloodTitleId != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(PVPBloodTitleId);
		}
		ReInforceIds_.WriteTo(p1, _repeated_ReInforceIds_codec);
		if (CurrentSkillEffectId != 0)
		{
			p1.WriteRawTag(232, 1);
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
	public void MergeFrom(ProCharInstanceInfo p1)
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
		if (p1.HpPercent != 0)
		{
			HpPercent = p1.HpPercent;
		}
		if (p1.BtName.Length != 0)
		{
			BtName = p1.BtName;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		SkillIds_.Add(p1.SkillIds_);
		PassiveSkillIds_.Add(p1.PassiveSkillIds_);
		Equips_.Add(p1.Equips_);
		if (p1.Weapon_ != null)
		{
			if (Weapon_ == null)
			{
				Weapon_ = new ProWeaponInstanceInfo();
			}
			Weapon.MergeFrom(p1.Weapon);
		}
		StargazingInfos_.Add(p1.StargazingInfos_);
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
		if (p1.CurrentSkinId != 0)
		{
			CurrentSkinId = p1.CurrentSkinId;
		}
		FetterInfos_.Add(p1.FetterInfos_);
		if (p1.StarCrystalInfo_ != null)
		{
			if (StarCrystalInfo_ == null)
			{
				StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
			}
			StarCrystalInfo.MergeFrom(p1.StarCrystalInfo);
		}
		DivineWeaponUnitInfos_.Add(p1.DivineWeaponUnitInfos_);
		BigStarStepInfos_.Add(p1.BigStarStepInfos_);
		if (p1.SelectBigStarStepId != 0)
		{
			SelectBigStarStepId = p1.SelectBigStarStepId;
		}
		if (p1.InnerForceInfo_ != null)
		{
			if (InnerForceInfo_ == null)
			{
				InnerForceInfo_ = new ProCharacterInnerForceInstanceInfo();
			}
			InnerForceInfo.MergeFrom(p1.InnerForceInfo);
		}
		if (p1.IsBasicInfo)
		{
			IsBasicInfo = p1.IsBasicInfo;
		}
		if (p1.HpValue != 0)
		{
			HpValue = p1.HpValue;
		}
		if (p1.CurrentKillEffectId != 0)
		{
			CurrentKillEffectId = p1.CurrentKillEffectId;
		}
		if (p1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(p1.GodDemonInfo);
		}
		if (p1.SourceFrom != 0)
		{
			SourceFrom = p1.SourceFrom;
		}
		if (p1.PVPBloodTitleId != 0)
		{
			PVPBloodTitleId = p1.PVPBloodTitleId;
		}
		ReInforceIds_.Add(p1.ReInforceIds_);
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
				HpPercent = p1.ReadInt32();
				break;
			case 42u:
				BtName = p1.ReadString();
				break;
			case 48u:
				BattlePower = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				SkillIds_.AddEntriesFrom(p1, _repeated_SkillIds_codec);
				break;
			case 64u:
			case 66u:
				PassiveSkillIds_.AddEntriesFrom(p1, _repeated_PassiveSkillIds_codec);
				break;
			case 74u:
				Equips_.AddEntriesFrom(p1, _repeated_Equips_codec);
				break;
			case 82u:
				if (Weapon_ == null)
				{
					Weapon_ = new ProWeaponInstanceInfo();
				}
				p1.ReadMessage(Weapon_);
				break;
			case 90u:
				StargazingInfos_.AddEntriesFrom(p1, _repeated_StargazingInfos_codec);
				break;
			case 96u:
				InnerPowerMain = p1.ReadInt32();
				break;
			case 104u:
				InnerPowerSupport1 = p1.ReadInt32();
				break;
			case 112u:
				InnerPowerSupport2 = p1.ReadInt32();
				break;
			case 120u:
				CurrentSkinId = p1.ReadInt32();
				break;
			case 130u:
				FetterInfos_.AddEntriesFrom(p1, _repeated_FetterInfos_codec);
				break;
			case 138u:
				if (StarCrystalInfo_ == null)
				{
					StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
				}
				p1.ReadMessage(StarCrystalInfo_);
				break;
			case 146u:
				DivineWeaponUnitInfos_.AddEntriesFrom(p1, _repeated_DivineWeaponUnitInfos_codec);
				break;
			case 154u:
				BigStarStepInfos_.AddEntriesFrom(p1, _repeated_BigStarStepInfos_codec);
				break;
			case 160u:
				SelectBigStarStepId = p1.ReadInt32();
				break;
			case 170u:
				if (InnerForceInfo_ == null)
				{
					InnerForceInfo_ = new ProCharacterInnerForceInstanceInfo();
				}
				p1.ReadMessage(InnerForceInfo_);
				break;
			case 176u:
				IsBasicInfo = p1.ReadBool();
				break;
			case 184u:
				HpValue = p1.ReadInt32();
				break;
			case 192u:
				CurrentKillEffectId = p1.ReadInt32();
				break;
			case 202u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
				}
				p1.ReadMessage(GodDemonInfo_);
				break;
			case 208u:
				SourceFrom = p1.ReadInt32();
				break;
			case 216u:
				PVPBloodTitleId = p1.ReadInt32();
				break;
			case 224u:
			case 226u:
				ReInforceIds_.AddEntriesFrom(p1, _repeated_ReInforceIds_codec);
				break;
			case 232u:
				CurrentSkillEffectId = p1.ReadInt32();
				break;
			}
		}
	}
}
