using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaNewPublicHeroPoolInfo : IMessage<ConfigDataPeakArenaNewPublicHeroPoolInfo>, IMessage, IEquatable<ConfigDataPeakArenaNewPublicHeroPoolInfo>, IDeepCloneable<ConfigDataPeakArenaNewPublicHeroPoolInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaNewPublicHeroPoolInfo> _parser = new MessageParser<ConfigDataPeakArenaNewPublicHeroPoolInfo>(() => new ConfigDataPeakArenaNewPublicHeroPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int StarFieldNumber = 4;

	private int Star_;

	public const int CurrentSkinFieldNumber = 5;

	private int CurrentSkin_;

	public const int KillEffectIdFieldNumber = 6;

	private int KillEffectId_;

	public const int SkillIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_SkillIdList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> SkillIdList_ = CommonFields.DefaultInts;

	public const int PassiveSkillIdListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_PassiveSkillIdList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> PassiveSkillIdList_ = CommonFields.DefaultInts;

	public const int EquipListFieldNumber = 9;

	private static readonly FieldCodec<EquipInstanceInfo> _repeated_EquipList_codec = FieldCodec.ForMessage(74u, EquipInstanceInfo.Parser);

	private RepeatedField<EquipInstanceInfo> EquipList_ = CommonFields.DefaultEquipInstanceInfos;

	public const int WeaponLevelFieldNumber = 10;

	private int WeaponLevel_;

	public const int WeaponGradeFieldNumber = 11;

	private int WeaponGrade_;

	public const int WeaponSoulItemListFieldNumber = 12;

	private static readonly FieldCodec<SoulInstanceInfo> _repeated_WeaponSoulItemList_codec = FieldCodec.ForMessage(98u, SoulInstanceInfo.Parser);

	private RepeatedField<SoulInstanceInfo> WeaponSoulItemList_ = CommonFields.DefaultSoulInstanceInfos;

	public const int StargazingStepInfoListFieldNumber = 13;

	private static readonly FieldCodec<StargazingStepInfo> _repeated_StargazingStepInfoList_codec = FieldCodec.ForMessage(106u, StargazingStepInfo.Parser);

	private RepeatedField<StargazingStepInfo> StargazingStepInfoList_ = CommonFields.DefaultStargazingStepInfos;

	public const int BigStarStepInfoListFieldNumber = 14;

	private static readonly FieldCodec<StargazingStepInfo> _repeated_BigStarStepInfoList_codec = FieldCodec.ForMessage(114u, StargazingStepInfo.Parser);

	private RepeatedField<StargazingStepInfo> BigStarStepInfoList_ = CommonFields.DefaultStargazingStepInfos;

	public const int SelectBigStarStepIdFieldNumber = 15;

	private int SelectBigStarStepId_;

	public const int InnerPowerFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_InnerPower_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> InnerPower_ = CommonFields.DefaultInts;

	public const int InnerForcePointFieldNumber = 17;

	private int InnerForcePoint_;

	public const int InnerForceSkillIdListFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_InnerForceSkillIdList_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> InnerForceSkillIdList_ = CommonFields.DefaultInts;

	public const int InnerForcePassiveSkillIdListFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_InnerForcePassiveSkillIdList_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> InnerForcePassiveSkillIdList_ = CommonFields.DefaultInts;

	public const int InnerForcePropertiesListFieldNumber = 20;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_InnerForcePropertiesList_codec = FieldCodec.ForMessage(162u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> InnerForcePropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int FetterInfoListFieldNumber = 21;

	private static readonly FieldCodec<FetterInfo> _repeated_FetterInfoList_codec = FieldCodec.ForMessage(170u, FetterInfo.Parser);

	private RepeatedField<FetterInfo> FetterInfoList_ = CommonFields.DefaultFetterInfos;

	public const int StarCrystalInfoListFieldNumber = 22;

	private static readonly FieldCodec<StarCrystalInfo> _repeated_StarCrystalInfoList_codec = FieldCodec.ForMessage(178u, StarCrystalInfo.Parser);

	private RepeatedField<StarCrystalInfo> StarCrystalInfoList_ = CommonFields.DefaultStarCrystalInfos;

	public const int DivineWeaponInfoListFieldNumber = 23;

	private static readonly FieldCodec<DivineWeaponInfo> _repeated_DivineWeaponInfoList_codec = FieldCodec.ForMessage(186u, DivineWeaponInfo.Parser);

	private RepeatedField<DivineWeaponInfo> DivineWeaponInfoList_ = CommonFields.DefaultDivineWeaponInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaNewPublicHeroPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaNewPublicHeroPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CurrentSkin
	{
		get
		{
			return CurrentSkin_;
		}
		set
		{
			CurrentSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillEffectId
	{
		get
		{
			return KillEffectId_;
		}
		set
		{
			KillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SkillIdList => SkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkillIdList => PassiveSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<EquipInstanceInfo> EquipList => EquipList_;

	[DebuggerNonUserCode]
	public int WeaponLevel
	{
		get
		{
			return WeaponLevel_;
		}
		set
		{
			WeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponGrade
	{
		get
		{
			return WeaponGrade_;
		}
		set
		{
			WeaponGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SoulInstanceInfo> WeaponSoulItemList => WeaponSoulItemList_;

	[DebuggerNonUserCode]
	public RepeatedField<StargazingStepInfo> StargazingStepInfoList => StargazingStepInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<StargazingStepInfo> BigStarStepInfoList => BigStarStepInfoList_;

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
	public RepeatedField<int> InnerPower => InnerPower_;

	[DebuggerNonUserCode]
	public int InnerForcePoint
	{
		get
		{
			return InnerForcePoint_;
		}
		set
		{
			InnerForcePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InnerForceSkillIdList => InnerForceSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InnerForcePassiveSkillIdList => InnerForcePassiveSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> InnerForcePropertiesList => InnerForcePropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<FetterInfo> FetterInfoList => FetterInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<StarCrystalInfo> StarCrystalInfoList => StarCrystalInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<DivineWeaponInfo> DivineWeaponInfoList => DivineWeaponInfoList_;

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaNewPublicHeroPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaNewPublicHeroPoolInfo(ConfigDataPeakArenaNewPublicHeroPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		Star_ = p1.Star_;
		CurrentSkin_ = p1.CurrentSkin_;
		KillEffectId_ = p1.KillEffectId_;
		SkillIdList_ = p1.SkillIdList_.Clone();
		PassiveSkillIdList_ = p1.PassiveSkillIdList_.Clone();
		EquipList_ = p1.EquipList_.Clone();
		WeaponLevel_ = p1.WeaponLevel_;
		WeaponGrade_ = p1.WeaponGrade_;
		WeaponSoulItemList_ = p1.WeaponSoulItemList_.Clone();
		StargazingStepInfoList_ = p1.StargazingStepInfoList_.Clone();
		BigStarStepInfoList_ = p1.BigStarStepInfoList_.Clone();
		SelectBigStarStepId_ = p1.SelectBigStarStepId_;
		InnerPower_ = p1.InnerPower_.Clone();
		InnerForcePoint_ = p1.InnerForcePoint_;
		InnerForceSkillIdList_ = p1.InnerForceSkillIdList_.Clone();
		InnerForcePassiveSkillIdList_ = p1.InnerForcePassiveSkillIdList_.Clone();
		InnerForcePropertiesList_ = p1.InnerForcePropertiesList_.Clone();
		FetterInfoList_ = p1.FetterInfoList_.Clone();
		StarCrystalInfoList_ = p1.StarCrystalInfoList_.Clone();
		DivineWeaponInfoList_ = p1.DivineWeaponInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaNewPublicHeroPoolInfo Clone()
	{
		return new ConfigDataPeakArenaNewPublicHeroPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaNewPublicHeroPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaNewPublicHeroPoolInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (CurrentSkin != p1.CurrentSkin)
		{
			return false;
		}
		if (KillEffectId != p1.KillEffectId)
		{
			return false;
		}
		if (!SkillIdList_.Equals(p1.SkillIdList_))
		{
			return false;
		}
		if (!PassiveSkillIdList_.Equals(p1.PassiveSkillIdList_))
		{
			return false;
		}
		if (!EquipList_.Equals(p1.EquipList_))
		{
			return false;
		}
		if (WeaponLevel != p1.WeaponLevel)
		{
			return false;
		}
		if (WeaponGrade != p1.WeaponGrade)
		{
			return false;
		}
		if (!WeaponSoulItemList_.Equals(p1.WeaponSoulItemList_))
		{
			return false;
		}
		if (!StargazingStepInfoList_.Equals(p1.StargazingStepInfoList_))
		{
			return false;
		}
		if (!BigStarStepInfoList_.Equals(p1.BigStarStepInfoList_))
		{
			return false;
		}
		if (SelectBigStarStepId != p1.SelectBigStarStepId)
		{
			return false;
		}
		if (!InnerPower_.Equals(p1.InnerPower_))
		{
			return false;
		}
		if (InnerForcePoint != p1.InnerForcePoint)
		{
			return false;
		}
		if (!InnerForceSkillIdList_.Equals(p1.InnerForceSkillIdList_))
		{
			return false;
		}
		if (!InnerForcePassiveSkillIdList_.Equals(p1.InnerForcePassiveSkillIdList_))
		{
			return false;
		}
		if (!InnerForcePropertiesList_.Equals(p1.InnerForcePropertiesList_))
		{
			return false;
		}
		if (!FetterInfoList_.Equals(p1.FetterInfoList_))
		{
			return false;
		}
		if (!StarCrystalInfoList_.Equals(p1.StarCrystalInfoList_))
		{
			return false;
		}
		if (!DivineWeaponInfoList_.Equals(p1.DivineWeaponInfoList_))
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (CurrentSkin != 0)
		{
			num ^= CurrentSkin.GetHashCode();
		}
		if (KillEffectId != 0)
		{
			num ^= KillEffectId.GetHashCode();
		}
		num ^= SkillIdList_.GetHashCode();
		num ^= PassiveSkillIdList_.GetHashCode();
		num ^= EquipList_.GetHashCode();
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		if (WeaponGrade != 0)
		{
			num ^= WeaponGrade.GetHashCode();
		}
		num ^= WeaponSoulItemList_.GetHashCode();
		num ^= StargazingStepInfoList_.GetHashCode();
		num ^= BigStarStepInfoList_.GetHashCode();
		if (SelectBigStarStepId != 0)
		{
			num ^= SelectBigStarStepId.GetHashCode();
		}
		num ^= InnerPower_.GetHashCode();
		if (InnerForcePoint != 0)
		{
			num ^= InnerForcePoint.GetHashCode();
		}
		num ^= InnerForceSkillIdList_.GetHashCode();
		num ^= InnerForcePassiveSkillIdList_.GetHashCode();
		num ^= InnerForcePropertiesList_.GetHashCode();
		num ^= FetterInfoList_.GetHashCode();
		num ^= StarCrystalInfoList_.GetHashCode();
		num ^= DivineWeaponInfoList_.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Star);
		}
		if (CurrentSkin != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CurrentSkin);
		}
		if (KillEffectId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(KillEffectId);
		}
		SkillIdList_.WriteTo(p1, _repeated_SkillIdList_codec);
		PassiveSkillIdList_.WriteTo(p1, _repeated_PassiveSkillIdList_codec);
		EquipList_.WriteTo(p1, _repeated_EquipList_codec);
		if (WeaponLevel != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(WeaponLevel);
		}
		if (WeaponGrade != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(WeaponGrade);
		}
		WeaponSoulItemList_.WriteTo(p1, _repeated_WeaponSoulItemList_codec);
		StargazingStepInfoList_.WriteTo(p1, _repeated_StargazingStepInfoList_codec);
		BigStarStepInfoList_.WriteTo(p1, _repeated_BigStarStepInfoList_codec);
		if (SelectBigStarStepId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SelectBigStarStepId);
		}
		InnerPower_.WriteTo(p1, _repeated_InnerPower_codec);
		if (InnerForcePoint != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(InnerForcePoint);
		}
		InnerForceSkillIdList_.WriteTo(p1, _repeated_InnerForceSkillIdList_codec);
		InnerForcePassiveSkillIdList_.WriteTo(p1, _repeated_InnerForcePassiveSkillIdList_codec);
		InnerForcePropertiesList_.WriteTo(p1, _repeated_InnerForcePropertiesList_codec);
		FetterInfoList_.WriteTo(p1, _repeated_FetterInfoList_codec);
		StarCrystalInfoList_.WriteTo(p1, _repeated_StarCrystalInfoList_codec);
		DivineWeaponInfoList_.WriteTo(p1, _repeated_DivineWeaponInfoList_codec);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (CurrentSkin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentSkin);
		}
		if (KillEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEffectId);
		}
		num += SkillIdList_.CalculateSize(_repeated_SkillIdList_codec);
		num += PassiveSkillIdList_.CalculateSize(_repeated_PassiveSkillIdList_codec);
		num += EquipList_.CalculateSize(_repeated_EquipList_codec);
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		if (WeaponGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGrade);
		}
		num += WeaponSoulItemList_.CalculateSize(_repeated_WeaponSoulItemList_codec);
		num += StargazingStepInfoList_.CalculateSize(_repeated_StargazingStepInfoList_codec);
		num += BigStarStepInfoList_.CalculateSize(_repeated_BigStarStepInfoList_codec);
		if (SelectBigStarStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectBigStarStepId);
		}
		num += InnerPower_.CalculateSize(_repeated_InnerPower_codec);
		if (InnerForcePoint != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InnerForcePoint);
		}
		num += InnerForceSkillIdList_.CalculateSize(_repeated_InnerForceSkillIdList_codec);
		num += InnerForcePassiveSkillIdList_.CalculateSize(_repeated_InnerForcePassiveSkillIdList_codec);
		num += InnerForcePropertiesList_.CalculateSize(_repeated_InnerForcePropertiesList_codec);
		num += FetterInfoList_.CalculateSize(_repeated_FetterInfoList_codec);
		num += StarCrystalInfoList_.CalculateSize(_repeated_StarCrystalInfoList_codec);
		num += DivineWeaponInfoList_.CalculateSize(_repeated_DivineWeaponInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaNewPublicHeroPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		if (p1.CurrentSkin != 0)
		{
			CurrentSkin = p1.CurrentSkin;
		}
		if (p1.KillEffectId != 0)
		{
			KillEffectId = p1.KillEffectId;
		}
		if (SkillIdList_ == CommonFields.DefaultInts)
		{
			SkillIdList_ = CommonFields.TempInts;
			SkillIdList_.Add(p1.SkillIdList_);
			if (SkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SkillIdList_.Add(p1.SkillIdList_);
		}
		if (PassiveSkillIdList_ == CommonFields.DefaultInts)
		{
			PassiveSkillIdList_ = CommonFields.TempInts;
			PassiveSkillIdList_.Add(p1.PassiveSkillIdList_);
			if (PassiveSkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PassiveSkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PassiveSkillIdList_.Add(p1.PassiveSkillIdList_);
		}
		if (EquipList_ == CommonFields.DefaultEquipInstanceInfos)
		{
			EquipList_ = CommonFields.TempEquipInstanceInfos;
			EquipList_.Add(p1.EquipList_);
			if (EquipList_.Count != 0)
			{
				CommonFields.TempEquipInstanceInfos = new RepeatedField<EquipInstanceInfo>();
			}
			else
			{
				EquipList_ = CommonFields.DefaultEquipInstanceInfos;
			}
		}
		else
		{
			EquipList_.Add(p1.EquipList_);
		}
		if (p1.WeaponLevel != 0)
		{
			WeaponLevel = p1.WeaponLevel;
		}
		if (p1.WeaponGrade != 0)
		{
			WeaponGrade = p1.WeaponGrade;
		}
		if (WeaponSoulItemList_ == CommonFields.DefaultSoulInstanceInfos)
		{
			WeaponSoulItemList_ = CommonFields.TempSoulInstanceInfos;
			WeaponSoulItemList_.Add(p1.WeaponSoulItemList_);
			if (WeaponSoulItemList_.Count != 0)
			{
				CommonFields.TempSoulInstanceInfos = new RepeatedField<SoulInstanceInfo>();
			}
			else
			{
				WeaponSoulItemList_ = CommonFields.DefaultSoulInstanceInfos;
			}
		}
		else
		{
			WeaponSoulItemList_.Add(p1.WeaponSoulItemList_);
		}
		if (StargazingStepInfoList_ == CommonFields.DefaultStargazingStepInfos)
		{
			StargazingStepInfoList_ = CommonFields.TempStargazingStepInfos;
			StargazingStepInfoList_.Add(p1.StargazingStepInfoList_);
			if (StargazingStepInfoList_.Count != 0)
			{
				CommonFields.TempStargazingStepInfos = new RepeatedField<StargazingStepInfo>();
			}
			else
			{
				StargazingStepInfoList_ = CommonFields.DefaultStargazingStepInfos;
			}
		}
		else
		{
			StargazingStepInfoList_.Add(p1.StargazingStepInfoList_);
		}
		if (BigStarStepInfoList_ == CommonFields.DefaultStargazingStepInfos)
		{
			BigStarStepInfoList_ = CommonFields.TempStargazingStepInfos;
			BigStarStepInfoList_.Add(p1.BigStarStepInfoList_);
			if (BigStarStepInfoList_.Count != 0)
			{
				CommonFields.TempStargazingStepInfos = new RepeatedField<StargazingStepInfo>();
			}
			else
			{
				BigStarStepInfoList_ = CommonFields.DefaultStargazingStepInfos;
			}
		}
		else
		{
			BigStarStepInfoList_.Add(p1.BigStarStepInfoList_);
		}
		if (p1.SelectBigStarStepId != 0)
		{
			SelectBigStarStepId = p1.SelectBigStarStepId;
		}
		if (InnerPower_ == CommonFields.DefaultInts)
		{
			InnerPower_ = CommonFields.TempInts;
			InnerPower_.Add(p1.InnerPower_);
			if (InnerPower_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerPower_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerPower_.Add(p1.InnerPower_);
		}
		if (p1.InnerForcePoint != 0)
		{
			InnerForcePoint = p1.InnerForcePoint;
		}
		if (InnerForceSkillIdList_ == CommonFields.DefaultInts)
		{
			InnerForceSkillIdList_ = CommonFields.TempInts;
			InnerForceSkillIdList_.Add(p1.InnerForceSkillIdList_);
			if (InnerForceSkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerForceSkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerForceSkillIdList_.Add(p1.InnerForceSkillIdList_);
		}
		if (InnerForcePassiveSkillIdList_ == CommonFields.DefaultInts)
		{
			InnerForcePassiveSkillIdList_ = CommonFields.TempInts;
			InnerForcePassiveSkillIdList_.Add(p1.InnerForcePassiveSkillIdList_);
			if (InnerForcePassiveSkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerForcePassiveSkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerForcePassiveSkillIdList_.Add(p1.InnerForcePassiveSkillIdList_);
		}
		if (InnerForcePropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			InnerForcePropertiesList_ = CommonFields.TempCommonPropertyInfos;
			InnerForcePropertiesList_.Add(p1.InnerForcePropertiesList_);
			if (InnerForcePropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				InnerForcePropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			InnerForcePropertiesList_.Add(p1.InnerForcePropertiesList_);
		}
		if (FetterInfoList_ == CommonFields.DefaultFetterInfos)
		{
			FetterInfoList_ = CommonFields.TempFetterInfos;
			FetterInfoList_.Add(p1.FetterInfoList_);
			if (FetterInfoList_.Count != 0)
			{
				CommonFields.TempFetterInfos = new RepeatedField<FetterInfo>();
			}
			else
			{
				FetterInfoList_ = CommonFields.DefaultFetterInfos;
			}
		}
		else
		{
			FetterInfoList_.Add(p1.FetterInfoList_);
		}
		if (StarCrystalInfoList_ == CommonFields.DefaultStarCrystalInfos)
		{
			StarCrystalInfoList_ = CommonFields.TempStarCrystalInfos;
			StarCrystalInfoList_.Add(p1.StarCrystalInfoList_);
			if (StarCrystalInfoList_.Count != 0)
			{
				CommonFields.TempStarCrystalInfos = new RepeatedField<StarCrystalInfo>();
			}
			else
			{
				StarCrystalInfoList_ = CommonFields.DefaultStarCrystalInfos;
			}
		}
		else
		{
			StarCrystalInfoList_.Add(p1.StarCrystalInfoList_);
		}
		if (DivineWeaponInfoList_ == CommonFields.DefaultDivineWeaponInfos)
		{
			DivineWeaponInfoList_ = CommonFields.TempDivineWeaponInfos;
			DivineWeaponInfoList_.Add(p1.DivineWeaponInfoList_);
			if (DivineWeaponInfoList_.Count != 0)
			{
				CommonFields.TempDivineWeaponInfos = new RepeatedField<DivineWeaponInfo>();
			}
			else
			{
				DivineWeaponInfoList_ = CommonFields.DefaultDivineWeaponInfos;
			}
		}
		else
		{
			DivineWeaponInfoList_.Add(p1.DivineWeaponInfoList_);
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
				Level = p1.ReadInt32();
				break;
			case 32u:
				Star = p1.ReadInt32();
				break;
			case 40u:
				CurrentSkin = p1.ReadInt32();
				break;
			case 48u:
				KillEffectId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (SkillIdList_ == CommonFields.DefaultInts)
				{
					SkillIdList_ = CommonFields.TempInts;
					SkillIdList_.AddEntriesFrom(p1, _repeated_SkillIdList_codec);
					if (SkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SkillIdList_.AddEntriesFrom(p1, _repeated_SkillIdList_codec);
				}
				break;
			case 64u:
			case 66u:
				if (PassiveSkillIdList_ == CommonFields.DefaultInts)
				{
					PassiveSkillIdList_ = CommonFields.TempInts;
					PassiveSkillIdList_.AddEntriesFrom(p1, _repeated_PassiveSkillIdList_codec);
					if (PassiveSkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PassiveSkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PassiveSkillIdList_.AddEntriesFrom(p1, _repeated_PassiveSkillIdList_codec);
				}
				break;
			case 74u:
				if (EquipList_ == CommonFields.DefaultEquipInstanceInfos)
				{
					EquipList_ = CommonFields.TempEquipInstanceInfos;
					EquipList_.AddEntriesFrom(p1, _repeated_EquipList_codec);
					if (EquipList_.Count != 0)
					{
						CommonFields.TempEquipInstanceInfos = new RepeatedField<EquipInstanceInfo>();
					}
					else
					{
						EquipList_ = CommonFields.DefaultEquipInstanceInfos;
					}
				}
				else
				{
					EquipList_.AddEntriesFrom(p1, _repeated_EquipList_codec);
				}
				break;
			case 80u:
				WeaponLevel = p1.ReadInt32();
				break;
			case 88u:
				WeaponGrade = p1.ReadInt32();
				break;
			case 98u:
				if (WeaponSoulItemList_ == CommonFields.DefaultSoulInstanceInfos)
				{
					WeaponSoulItemList_ = CommonFields.TempSoulInstanceInfos;
					WeaponSoulItemList_.AddEntriesFrom(p1, _repeated_WeaponSoulItemList_codec);
					if (WeaponSoulItemList_.Count != 0)
					{
						CommonFields.TempSoulInstanceInfos = new RepeatedField<SoulInstanceInfo>();
					}
					else
					{
						WeaponSoulItemList_ = CommonFields.DefaultSoulInstanceInfos;
					}
				}
				else
				{
					WeaponSoulItemList_.AddEntriesFrom(p1, _repeated_WeaponSoulItemList_codec);
				}
				break;
			case 106u:
				if (StargazingStepInfoList_ == CommonFields.DefaultStargazingStepInfos)
				{
					StargazingStepInfoList_ = CommonFields.TempStargazingStepInfos;
					StargazingStepInfoList_.AddEntriesFrom(p1, _repeated_StargazingStepInfoList_codec);
					if (StargazingStepInfoList_.Count != 0)
					{
						CommonFields.TempStargazingStepInfos = new RepeatedField<StargazingStepInfo>();
					}
					else
					{
						StargazingStepInfoList_ = CommonFields.DefaultStargazingStepInfos;
					}
				}
				else
				{
					StargazingStepInfoList_.AddEntriesFrom(p1, _repeated_StargazingStepInfoList_codec);
				}
				break;
			case 114u:
				if (BigStarStepInfoList_ == CommonFields.DefaultStargazingStepInfos)
				{
					BigStarStepInfoList_ = CommonFields.TempStargazingStepInfos;
					BigStarStepInfoList_.AddEntriesFrom(p1, _repeated_BigStarStepInfoList_codec);
					if (BigStarStepInfoList_.Count != 0)
					{
						CommonFields.TempStargazingStepInfos = new RepeatedField<StargazingStepInfo>();
					}
					else
					{
						BigStarStepInfoList_ = CommonFields.DefaultStargazingStepInfos;
					}
				}
				else
				{
					BigStarStepInfoList_.AddEntriesFrom(p1, _repeated_BigStarStepInfoList_codec);
				}
				break;
			case 120u:
				SelectBigStarStepId = p1.ReadInt32();
				break;
			case 128u:
			case 130u:
				if (InnerPower_ == CommonFields.DefaultInts)
				{
					InnerPower_ = CommonFields.TempInts;
					InnerPower_.AddEntriesFrom(p1, _repeated_InnerPower_codec);
					if (InnerPower_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerPower_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerPower_.AddEntriesFrom(p1, _repeated_InnerPower_codec);
				}
				break;
			case 136u:
				InnerForcePoint = p1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (InnerForceSkillIdList_ == CommonFields.DefaultInts)
				{
					InnerForceSkillIdList_ = CommonFields.TempInts;
					InnerForceSkillIdList_.AddEntriesFrom(p1, _repeated_InnerForceSkillIdList_codec);
					if (InnerForceSkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerForceSkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerForceSkillIdList_.AddEntriesFrom(p1, _repeated_InnerForceSkillIdList_codec);
				}
				break;
			case 152u:
			case 154u:
				if (InnerForcePassiveSkillIdList_ == CommonFields.DefaultInts)
				{
					InnerForcePassiveSkillIdList_ = CommonFields.TempInts;
					InnerForcePassiveSkillIdList_.AddEntriesFrom(p1, _repeated_InnerForcePassiveSkillIdList_codec);
					if (InnerForcePassiveSkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerForcePassiveSkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerForcePassiveSkillIdList_.AddEntriesFrom(p1, _repeated_InnerForcePassiveSkillIdList_codec);
				}
				break;
			case 162u:
				if (InnerForcePropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					InnerForcePropertiesList_ = CommonFields.TempCommonPropertyInfos;
					InnerForcePropertiesList_.AddEntriesFrom(p1, _repeated_InnerForcePropertiesList_codec);
					if (InnerForcePropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						InnerForcePropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					InnerForcePropertiesList_.AddEntriesFrom(p1, _repeated_InnerForcePropertiesList_codec);
				}
				break;
			case 170u:
				if (FetterInfoList_ == CommonFields.DefaultFetterInfos)
				{
					FetterInfoList_ = CommonFields.TempFetterInfos;
					FetterInfoList_.AddEntriesFrom(p1, _repeated_FetterInfoList_codec);
					if (FetterInfoList_.Count != 0)
					{
						CommonFields.TempFetterInfos = new RepeatedField<FetterInfo>();
					}
					else
					{
						FetterInfoList_ = CommonFields.DefaultFetterInfos;
					}
				}
				else
				{
					FetterInfoList_.AddEntriesFrom(p1, _repeated_FetterInfoList_codec);
				}
				break;
			case 178u:
				if (StarCrystalInfoList_ == CommonFields.DefaultStarCrystalInfos)
				{
					StarCrystalInfoList_ = CommonFields.TempStarCrystalInfos;
					StarCrystalInfoList_.AddEntriesFrom(p1, _repeated_StarCrystalInfoList_codec);
					if (StarCrystalInfoList_.Count != 0)
					{
						CommonFields.TempStarCrystalInfos = new RepeatedField<StarCrystalInfo>();
					}
					else
					{
						StarCrystalInfoList_ = CommonFields.DefaultStarCrystalInfos;
					}
				}
				else
				{
					StarCrystalInfoList_.AddEntriesFrom(p1, _repeated_StarCrystalInfoList_codec);
				}
				break;
			case 186u:
				if (DivineWeaponInfoList_ == CommonFields.DefaultDivineWeaponInfos)
				{
					DivineWeaponInfoList_ = CommonFields.TempDivineWeaponInfos;
					DivineWeaponInfoList_.AddEntriesFrom(p1, _repeated_DivineWeaponInfoList_codec);
					if (DivineWeaponInfoList_.Count != 0)
					{
						CommonFields.TempDivineWeaponInfos = new RepeatedField<DivineWeaponInfo>();
					}
					else
					{
						DivineWeaponInfoList_ = CommonFields.DefaultDivineWeaponInfos;
					}
				}
				else
				{
					DivineWeaponInfoList_.AddEntriesFrom(p1, _repeated_DivineWeaponInfoList_codec);
				}
				break;
			}
		}
	}
}
