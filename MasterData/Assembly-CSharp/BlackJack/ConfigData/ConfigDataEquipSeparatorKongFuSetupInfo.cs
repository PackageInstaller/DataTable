using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEquipSeparatorKongFuSetupInfo : IMessage<ConfigDataEquipSeparatorKongFuSetupInfo>, IMessage, IEquatable<ConfigDataEquipSeparatorKongFuSetupInfo>, IDeepCloneable<ConfigDataEquipSeparatorKongFuSetupInfo>
{
	private static readonly MessageParser<ConfigDataEquipSeparatorKongFuSetupInfo> _parser = new MessageParser<ConfigDataEquipSeparatorKongFuSetupInfo>(() => new ConfigDataEquipSeparatorKongFuSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int InnerLevelFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_InnerLevel_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> InnerLevel_ = CommonFields.DefaultInts;

	public const int InnerForcePointFieldNumber = 6;

	private int InnerForcePoint_;

	public const int WeaponLevelFieldNumber = 7;

	private int WeaponLevel_;

	public const int WeaponGradeLevelFieldNumber = 8;

	private int WeaponGradeLevel_;

	public const int EquipSectionLevelFieldNumber = 9;

	private int EquipSectionLevel_;

	public const int SStargazingLevelFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_SStargazingLevel_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> SStargazingLevel_ = CommonFields.DefaultInts;

	public const int BStargazingLevelFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_BStargazingLevel_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> BStargazingLevel_ = CommonFields.DefaultInts;

	public const int CurBigStarFieldNumber = 12;

	private int CurBigStar_;

	public const int DivineWeaponLevelFieldNumber = 13;

	private int DivineWeaponLevel_;

	public const int DivineWeaponFieldNumber = 14;

	private static readonly FieldCodec<DivineWeaponProcessInfo> _repeated_DivineWeapon_codec = FieldCodec.ForMessage(114u, DivineWeaponProcessInfo.Parser);

	private RepeatedField<DivineWeaponProcessInfo> DivineWeapon_ = CommonFields.DefaultDivineWeaponProcessInfos;

	public const int StarCrystalFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_StarCrystal_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> StarCrystal_ = CommonFields.DefaultInts;

	public const int InnerForceRefinedFieldNumber = 16;

	private int InnerForceRefined_;

	public const int InnerArcaneSkillsFieldNumber = 17;

	private int InnerArcaneSkills_;

	public const int NameStrKeyFieldNumber = 18;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEquipSeparatorKongFuSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEquipSeparatorKongFuSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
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
	public RepeatedField<int> InnerLevel => InnerLevel_;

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
	public int WeaponGradeLevel
	{
		get
		{
			return WeaponGradeLevel_;
		}
		set
		{
			WeaponGradeLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipSectionLevel
	{
		get
		{
			return EquipSectionLevel_;
		}
		set
		{
			EquipSectionLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SStargazingLevel => SStargazingLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BStargazingLevel => BStargazingLevel_;

	[DebuggerNonUserCode]
	public int CurBigStar
	{
		get
		{
			return CurBigStar_;
		}
		set
		{
			CurBigStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DivineWeaponLevel
	{
		get
		{
			return DivineWeaponLevel_;
		}
		set
		{
			DivineWeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DivineWeaponProcessInfo> DivineWeapon => DivineWeapon_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StarCrystal => StarCrystal_;

	[DebuggerNonUserCode]
	public int InnerForceRefined
	{
		get
		{
			return InnerForceRefined_;
		}
		set
		{
			InnerForceRefined_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerArcaneSkills
	{
		get
		{
			return InnerArcaneSkills_;
		}
		set
		{
			InnerArcaneSkills_ = value;
		}
	}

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public bool HasStarCrystals()
	{
		for (int i = 0; i < StarCrystal.Count; i++)
		{
			if (StarCrystal.get_Item(i) > 0)
			{
				return true;
			}
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuSetupInfo(ConfigDataEquipSeparatorKongFuSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		Level_ = p1.Level_;
		InnerLevel_ = p1.InnerLevel_.Clone();
		InnerForcePoint_ = p1.InnerForcePoint_;
		WeaponLevel_ = p1.WeaponLevel_;
		WeaponGradeLevel_ = p1.WeaponGradeLevel_;
		EquipSectionLevel_ = p1.EquipSectionLevel_;
		SStargazingLevel_ = p1.SStargazingLevel_.Clone();
		BStargazingLevel_ = p1.BStargazingLevel_.Clone();
		CurBigStar_ = p1.CurBigStar_;
		DivineWeaponLevel_ = p1.DivineWeaponLevel_;
		DivineWeapon_ = p1.DivineWeapon_.Clone();
		StarCrystal_ = p1.StarCrystal_.Clone();
		InnerForceRefined_ = p1.InnerForceRefined_;
		InnerArcaneSkills_ = p1.InnerArcaneSkills_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuSetupInfo Clone()
	{
		return new ConfigDataEquipSeparatorKongFuSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEquipSeparatorKongFuSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEquipSeparatorKongFuSetupInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!InnerLevel_.Equals(p1.InnerLevel_))
		{
			return false;
		}
		if (InnerForcePoint != p1.InnerForcePoint)
		{
			return false;
		}
		if (WeaponLevel != p1.WeaponLevel)
		{
			return false;
		}
		if (WeaponGradeLevel != p1.WeaponGradeLevel)
		{
			return false;
		}
		if (EquipSectionLevel != p1.EquipSectionLevel)
		{
			return false;
		}
		if (!SStargazingLevel_.Equals(p1.SStargazingLevel_))
		{
			return false;
		}
		if (!BStargazingLevel_.Equals(p1.BStargazingLevel_))
		{
			return false;
		}
		if (CurBigStar != p1.CurBigStar)
		{
			return false;
		}
		if (DivineWeaponLevel != p1.DivineWeaponLevel)
		{
			return false;
		}
		if (!DivineWeapon_.Equals(p1.DivineWeapon_))
		{
			return false;
		}
		if (!StarCrystal_.Equals(p1.StarCrystal_))
		{
			return false;
		}
		if (InnerForceRefined != p1.InnerForceRefined)
		{
			return false;
		}
		if (InnerArcaneSkills != p1.InnerArcaneSkills)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= InnerLevel_.GetHashCode();
		if (InnerForcePoint != 0)
		{
			num ^= InnerForcePoint.GetHashCode();
		}
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		if (WeaponGradeLevel != 0)
		{
			num ^= WeaponGradeLevel.GetHashCode();
		}
		if (EquipSectionLevel != 0)
		{
			num ^= EquipSectionLevel.GetHashCode();
		}
		num ^= SStargazingLevel_.GetHashCode();
		num ^= BStargazingLevel_.GetHashCode();
		if (CurBigStar != 0)
		{
			num ^= CurBigStar.GetHashCode();
		}
		if (DivineWeaponLevel != 0)
		{
			num ^= DivineWeaponLevel.GetHashCode();
		}
		num ^= DivineWeapon_.GetHashCode();
		num ^= StarCrystal_.GetHashCode();
		if (InnerForceRefined != 0)
		{
			num ^= InnerForceRefined.GetHashCode();
		}
		if (InnerArcaneSkills != 0)
		{
			num ^= InnerArcaneSkills.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		InnerLevel_.WriteTo(p1, _repeated_InnerLevel_codec);
		if (InnerForcePoint != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(InnerForcePoint);
		}
		if (WeaponLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(EquipSectionLevel);
		}
		SStargazingLevel_.WriteTo(p1, _repeated_SStargazingLevel_codec);
		BStargazingLevel_.WriteTo(p1, _repeated_BStargazingLevel_codec);
		if (CurBigStar != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CurBigStar);
		}
		if (DivineWeaponLevel != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(DivineWeaponLevel);
		}
		DivineWeapon_.WriteTo(p1, _repeated_DivineWeapon_codec);
		StarCrystal_.WriteTo(p1, _repeated_StarCrystal_codec);
		if (InnerForceRefined != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(InnerForceRefined);
		}
		if (InnerArcaneSkills != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(InnerArcaneSkills);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(NameStrKey);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += InnerLevel_.CalculateSize(_repeated_InnerLevel_codec);
		if (InnerForcePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForcePoint);
		}
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipSectionLevel);
		}
		num += SStargazingLevel_.CalculateSize(_repeated_SStargazingLevel_codec);
		num += BStargazingLevel_.CalculateSize(_repeated_BStargazingLevel_codec);
		if (CurBigStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurBigStar);
		}
		if (DivineWeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DivineWeaponLevel);
		}
		num += DivineWeapon_.CalculateSize(_repeated_DivineWeapon_codec);
		num += StarCrystal_.CalculateSize(_repeated_StarCrystal_codec);
		if (InnerForceRefined != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InnerForceRefined);
		}
		if (InnerArcaneSkills != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InnerArcaneSkills);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEquipSeparatorKongFuSetupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (InnerLevel_ == CommonFields.DefaultInts)
		{
			InnerLevel_ = CommonFields.TempInts;
			InnerLevel_.Add(p1.InnerLevel_);
			if (InnerLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerLevel_.Add(p1.InnerLevel_);
		}
		if (p1.InnerForcePoint != 0)
		{
			InnerForcePoint = p1.InnerForcePoint;
		}
		if (p1.WeaponLevel != 0)
		{
			WeaponLevel = p1.WeaponLevel;
		}
		if (p1.WeaponGradeLevel != 0)
		{
			WeaponGradeLevel = p1.WeaponGradeLevel;
		}
		if (p1.EquipSectionLevel != 0)
		{
			EquipSectionLevel = p1.EquipSectionLevel;
		}
		if (SStargazingLevel_ == CommonFields.DefaultInts)
		{
			SStargazingLevel_ = CommonFields.TempInts;
			SStargazingLevel_.Add(p1.SStargazingLevel_);
			if (SStargazingLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SStargazingLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SStargazingLevel_.Add(p1.SStargazingLevel_);
		}
		if (BStargazingLevel_ == CommonFields.DefaultInts)
		{
			BStargazingLevel_ = CommonFields.TempInts;
			BStargazingLevel_.Add(p1.BStargazingLevel_);
			if (BStargazingLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BStargazingLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BStargazingLevel_.Add(p1.BStargazingLevel_);
		}
		if (p1.CurBigStar != 0)
		{
			CurBigStar = p1.CurBigStar;
		}
		if (p1.DivineWeaponLevel != 0)
		{
			DivineWeaponLevel = p1.DivineWeaponLevel;
		}
		if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
		{
			DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
			DivineWeapon_.Add(p1.DivineWeapon_);
			if (DivineWeapon_.Count != 0)
			{
				CommonFields.TempDivineWeaponProcessInfos = new RepeatedField<DivineWeaponProcessInfo>();
			}
			else
			{
				DivineWeapon_ = CommonFields.DefaultDivineWeaponProcessInfos;
			}
		}
		else
		{
			DivineWeapon_.Add(p1.DivineWeapon_);
		}
		if (StarCrystal_ == CommonFields.DefaultInts)
		{
			StarCrystal_ = CommonFields.TempInts;
			StarCrystal_.Add(p1.StarCrystal_);
			if (StarCrystal_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StarCrystal_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StarCrystal_.Add(p1.StarCrystal_);
		}
		if (p1.InnerForceRefined != 0)
		{
			InnerForceRefined = p1.InnerForceRefined;
		}
		if (p1.InnerArcaneSkills != 0)
		{
			InnerArcaneSkills = p1.InnerArcaneSkills;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				GroupId = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (InnerLevel_ == CommonFields.DefaultInts)
				{
					InnerLevel_ = CommonFields.TempInts;
					InnerLevel_.AddEntriesFrom(p1, _repeated_InnerLevel_codec);
					if (InnerLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerLevel_.AddEntriesFrom(p1, _repeated_InnerLevel_codec);
				}
				break;
			case 48u:
				InnerForcePoint = p1.ReadInt32();
				break;
			case 56u:
				WeaponLevel = p1.ReadInt32();
				break;
			case 64u:
				WeaponGradeLevel = p1.ReadInt32();
				break;
			case 72u:
				EquipSectionLevel = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (SStargazingLevel_ == CommonFields.DefaultInts)
				{
					SStargazingLevel_ = CommonFields.TempInts;
					SStargazingLevel_.AddEntriesFrom(p1, _repeated_SStargazingLevel_codec);
					if (SStargazingLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SStargazingLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SStargazingLevel_.AddEntriesFrom(p1, _repeated_SStargazingLevel_codec);
				}
				break;
			case 88u:
			case 90u:
				if (BStargazingLevel_ == CommonFields.DefaultInts)
				{
					BStargazingLevel_ = CommonFields.TempInts;
					BStargazingLevel_.AddEntriesFrom(p1, _repeated_BStargazingLevel_codec);
					if (BStargazingLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BStargazingLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BStargazingLevel_.AddEntriesFrom(p1, _repeated_BStargazingLevel_codec);
				}
				break;
			case 96u:
				CurBigStar = p1.ReadInt32();
				break;
			case 104u:
				DivineWeaponLevel = p1.ReadInt32();
				break;
			case 114u:
				if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
				{
					DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
					DivineWeapon_.AddEntriesFrom(p1, _repeated_DivineWeapon_codec);
					if (DivineWeapon_.Count != 0)
					{
						CommonFields.TempDivineWeaponProcessInfos = new RepeatedField<DivineWeaponProcessInfo>();
					}
					else
					{
						DivineWeapon_ = CommonFields.DefaultDivineWeaponProcessInfos;
					}
				}
				else
				{
					DivineWeapon_.AddEntriesFrom(p1, _repeated_DivineWeapon_codec);
				}
				break;
			case 120u:
			case 122u:
				if (StarCrystal_ == CommonFields.DefaultInts)
				{
					StarCrystal_ = CommonFields.TempInts;
					StarCrystal_.AddEntriesFrom(p1, _repeated_StarCrystal_codec);
					if (StarCrystal_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StarCrystal_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StarCrystal_.AddEntriesFrom(p1, _repeated_StarCrystal_codec);
				}
				break;
			case 128u:
				InnerForceRefined = p1.ReadInt32();
				break;
			case 136u:
				InnerArcaneSkills = p1.ReadInt32();
				break;
			case 146u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
