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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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
	public ConfigDataEquipSeparatorKongFuSetupInfo(ConfigDataEquipSeparatorKongFuSetupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		Level_ = _1.Level_;
		InnerLevel_ = _1.InnerLevel_.Clone();
		InnerForcePoint_ = _1.InnerForcePoint_;
		WeaponLevel_ = _1.WeaponLevel_;
		WeaponGradeLevel_ = _1.WeaponGradeLevel_;
		EquipSectionLevel_ = _1.EquipSectionLevel_;
		SStargazingLevel_ = _1.SStargazingLevel_.Clone();
		BStargazingLevel_ = _1.BStargazingLevel_.Clone();
		CurBigStar_ = _1.CurBigStar_;
		DivineWeaponLevel_ = _1.DivineWeaponLevel_;
		DivineWeapon_ = _1.DivineWeapon_.Clone();
		StarCrystal_ = _1.StarCrystal_.Clone();
		InnerForceRefined_ = _1.InnerForceRefined_;
		InnerArcaneSkills_ = _1.InnerArcaneSkills_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuSetupInfo Clone()
	{
		return new ConfigDataEquipSeparatorKongFuSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEquipSeparatorKongFuSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEquipSeparatorKongFuSetupInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!InnerLevel_.Equals(_1.InnerLevel_))
		{
			return false;
		}
		if (InnerForcePoint != _1.InnerForcePoint)
		{
			return false;
		}
		if (WeaponLevel != _1.WeaponLevel)
		{
			return false;
		}
		if (WeaponGradeLevel != _1.WeaponGradeLevel)
		{
			return false;
		}
		if (EquipSectionLevel != _1.EquipSectionLevel)
		{
			return false;
		}
		if (!SStargazingLevel_.Equals(_1.SStargazingLevel_))
		{
			return false;
		}
		if (!BStargazingLevel_.Equals(_1.BStargazingLevel_))
		{
			return false;
		}
		if (CurBigStar != _1.CurBigStar)
		{
			return false;
		}
		if (DivineWeaponLevel != _1.DivineWeaponLevel)
		{
			return false;
		}
		if (!DivineWeapon_.Equals(_1.DivineWeapon_))
		{
			return false;
		}
		if (!StarCrystal_.Equals(_1.StarCrystal_))
		{
			return false;
		}
		if (InnerForceRefined != _1.InnerForceRefined)
		{
			return false;
		}
		if (InnerArcaneSkills != _1.InnerArcaneSkills)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		InnerLevel_.WriteTo(_1, _repeated_InnerLevel_codec);
		if (InnerForcePoint != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(InnerForcePoint);
		}
		if (WeaponLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(EquipSectionLevel);
		}
		SStargazingLevel_.WriteTo(_1, _repeated_SStargazingLevel_codec);
		BStargazingLevel_.WriteTo(_1, _repeated_BStargazingLevel_codec);
		if (CurBigStar != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CurBigStar);
		}
		if (DivineWeaponLevel != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DivineWeaponLevel);
		}
		DivineWeapon_.WriteTo(_1, _repeated_DivineWeapon_codec);
		StarCrystal_.WriteTo(_1, _repeated_StarCrystal_codec);
		if (InnerForceRefined != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(InnerForceRefined);
		}
		if (InnerArcaneSkills != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(InnerArcaneSkills);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (InnerLevel_ == CommonFields.DefaultInts)
		{
			InnerLevel_ = CommonFields.TempInts;
			InnerLevel_.Add(_1.InnerLevel_);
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
			InnerLevel_.Add(_1.InnerLevel_);
		}
		if (_1.InnerForcePoint != 0)
		{
			InnerForcePoint = _1.InnerForcePoint;
		}
		if (_1.WeaponLevel != 0)
		{
			WeaponLevel = _1.WeaponLevel;
		}
		if (_1.WeaponGradeLevel != 0)
		{
			WeaponGradeLevel = _1.WeaponGradeLevel;
		}
		if (_1.EquipSectionLevel != 0)
		{
			EquipSectionLevel = _1.EquipSectionLevel;
		}
		if (SStargazingLevel_ == CommonFields.DefaultInts)
		{
			SStargazingLevel_ = CommonFields.TempInts;
			SStargazingLevel_.Add(_1.SStargazingLevel_);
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
			SStargazingLevel_.Add(_1.SStargazingLevel_);
		}
		if (BStargazingLevel_ == CommonFields.DefaultInts)
		{
			BStargazingLevel_ = CommonFields.TempInts;
			BStargazingLevel_.Add(_1.BStargazingLevel_);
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
			BStargazingLevel_.Add(_1.BStargazingLevel_);
		}
		if (_1.CurBigStar != 0)
		{
			CurBigStar = _1.CurBigStar;
		}
		if (_1.DivineWeaponLevel != 0)
		{
			DivineWeaponLevel = _1.DivineWeaponLevel;
		}
		if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
		{
			DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
			DivineWeapon_.Add(_1.DivineWeapon_);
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
			DivineWeapon_.Add(_1.DivineWeapon_);
		}
		if (StarCrystal_ == CommonFields.DefaultInts)
		{
			StarCrystal_ = CommonFields.TempInts;
			StarCrystal_.Add(_1.StarCrystal_);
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
			StarCrystal_.Add(_1.StarCrystal_);
		}
		if (_1.InnerForceRefined != 0)
		{
			InnerForceRefined = _1.InnerForceRefined;
		}
		if (_1.InnerArcaneSkills != 0)
		{
			InnerArcaneSkills = _1.InnerArcaneSkills;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (InnerLevel_ == CommonFields.DefaultInts)
				{
					InnerLevel_ = CommonFields.TempInts;
					InnerLevel_.AddEntriesFrom(_1, _repeated_InnerLevel_codec);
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
					InnerLevel_.AddEntriesFrom(_1, _repeated_InnerLevel_codec);
				}
				break;
			case 48u:
				InnerForcePoint = _1.ReadInt32();
				break;
			case 56u:
				WeaponLevel = _1.ReadInt32();
				break;
			case 64u:
				WeaponGradeLevel = _1.ReadInt32();
				break;
			case 72u:
				EquipSectionLevel = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (SStargazingLevel_ == CommonFields.DefaultInts)
				{
					SStargazingLevel_ = CommonFields.TempInts;
					SStargazingLevel_.AddEntriesFrom(_1, _repeated_SStargazingLevel_codec);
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
					SStargazingLevel_.AddEntriesFrom(_1, _repeated_SStargazingLevel_codec);
				}
				break;
			case 88u:
			case 90u:
				if (BStargazingLevel_ == CommonFields.DefaultInts)
				{
					BStargazingLevel_ = CommonFields.TempInts;
					BStargazingLevel_.AddEntriesFrom(_1, _repeated_BStargazingLevel_codec);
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
					BStargazingLevel_.AddEntriesFrom(_1, _repeated_BStargazingLevel_codec);
				}
				break;
			case 96u:
				CurBigStar = _1.ReadInt32();
				break;
			case 104u:
				DivineWeaponLevel = _1.ReadInt32();
				break;
			case 114u:
				if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
				{
					DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
					DivineWeapon_.AddEntriesFrom(_1, _repeated_DivineWeapon_codec);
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
					DivineWeapon_.AddEntriesFrom(_1, _repeated_DivineWeapon_codec);
				}
				break;
			case 120u:
			case 122u:
				if (StarCrystal_ == CommonFields.DefaultInts)
				{
					StarCrystal_ = CommonFields.TempInts;
					StarCrystal_.AddEntriesFrom(_1, _repeated_StarCrystal_codec);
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
					StarCrystal_.AddEntriesFrom(_1, _repeated_StarCrystal_codec);
				}
				break;
			case 128u:
				InnerForceRefined = _1.ReadInt32();
				break;
			case 136u:
				InnerArcaneSkills = _1.ReadInt32();
				break;
			case 146u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
