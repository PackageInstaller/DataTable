using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectCustomizedActorInfo : IMessage<ProSBSectCustomizedActorInfo>, IMessage, IEquatable<ProSBSectCustomizedActorInfo>, IDeepCloneable<ProSBSectCustomizedActorInfo>
{
	private static readonly MessageParser<ProSBSectCustomizedActorInfo> _parser = new MessageParser<ProSBSectCustomizedActorInfo>(() => new ProSBSectCustomizedActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int StarFieldNumber = 2;

	private int Star_;

	public const int WeaponLevelFieldNumber = 3;

	private int WeaponLevel_;

	public const int WeaponGradeLevelFieldNumber = 4;

	private int WeaponGradeLevel_;

	public const int EquipSectionLevelFieldNumber = 5;

	private int EquipSectionLevel_;

	public const int StargazingLevelFieldNumber = 6;

	private int StargazingLevel_;

	public const int DivineWeaponLevelFieldNumber = 7;

	private int DivineWeaponLevel_;

	public const int DivineWeaponFieldNumber = 8;

	private static readonly FieldCodec<ProDictionary> _repeated_DivineWeapon_codec = FieldCodec.ForMessage(66u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> DivineWeapon_ = new RepeatedField<ProDictionary>();

	public const int StarCrystalFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_StarCrystal_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> StarCrystal_ = new RepeatedField<int>();

	public const int InnerForceRefinedFieldNumber = 10;

	private static readonly FieldCodec<ProDictionary> _repeated_InnerForceRefined_codec = FieldCodec.ForMessage(82u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> InnerForceRefined_ = new RepeatedField<ProDictionary>();

	public const int InnerArcaneSkillsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_InnerArcaneSkills_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> InnerArcaneSkills_ = new RepeatedField<int>();

	public const int InnerMainLevelFieldNumber = 12;

	private int InnerMainLevel_;

	public const int InnerForcePointFieldNumber = 13;

	private int InnerForcePoint_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectCustomizedActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int StargazingLevel
	{
		get
		{
			return StargazingLevel_;
		}
		set
		{
			StargazingLevel_ = value;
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
	public RepeatedField<ProDictionary> DivineWeapon => DivineWeapon_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StarCrystal => StarCrystal_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> InnerForceRefined => InnerForceRefined_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InnerArcaneSkills => InnerArcaneSkills_;

	[DebuggerNonUserCode]
	public int InnerMainLevel
	{
		get
		{
			return InnerMainLevel_;
		}
		set
		{
			InnerMainLevel_ = value;
		}
	}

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
	public ProSBSectCustomizedActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectCustomizedActorInfo(ProSBSectCustomizedActorInfo p1)
		: this()
	{
		Level_ = p1.Level_;
		Star_ = p1.Star_;
		WeaponLevel_ = p1.WeaponLevel_;
		WeaponGradeLevel_ = p1.WeaponGradeLevel_;
		EquipSectionLevel_ = p1.EquipSectionLevel_;
		StargazingLevel_ = p1.StargazingLevel_;
		DivineWeaponLevel_ = p1.DivineWeaponLevel_;
		DivineWeapon_ = p1.DivineWeapon_.Clone();
		StarCrystal_ = p1.StarCrystal_.Clone();
		InnerForceRefined_ = p1.InnerForceRefined_.Clone();
		InnerArcaneSkills_ = p1.InnerArcaneSkills_.Clone();
		InnerMainLevel_ = p1.InnerMainLevel_;
		InnerForcePoint_ = p1.InnerForcePoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectCustomizedActorInfo Clone()
	{
		return new ProSBSectCustomizedActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectCustomizedActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectCustomizedActorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Star != p1.Star)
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
		if (StargazingLevel != p1.StargazingLevel)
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
		if (!InnerForceRefined_.Equals(p1.InnerForceRefined_))
		{
			return false;
		}
		if (!InnerArcaneSkills_.Equals(p1.InnerArcaneSkills_))
		{
			return false;
		}
		if (InnerMainLevel != p1.InnerMainLevel)
		{
			return false;
		}
		if (InnerForcePoint != p1.InnerForcePoint)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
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
		if (StargazingLevel != 0)
		{
			num ^= StargazingLevel.GetHashCode();
		}
		if (DivineWeaponLevel != 0)
		{
			num ^= DivineWeaponLevel.GetHashCode();
		}
		num ^= DivineWeapon_.GetHashCode();
		num ^= StarCrystal_.GetHashCode();
		num ^= InnerForceRefined_.GetHashCode();
		num ^= InnerArcaneSkills_.GetHashCode();
		if (InnerMainLevel != 0)
		{
			num ^= InnerMainLevel.GetHashCode();
		}
		if (InnerForcePoint != 0)
		{
			num ^= InnerForcePoint.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Star);
		}
		if (WeaponLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EquipSectionLevel);
		}
		if (StargazingLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(StargazingLevel);
		}
		if (DivineWeaponLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DivineWeaponLevel);
		}
		DivineWeapon_.WriteTo(p1, _repeated_DivineWeapon_codec);
		StarCrystal_.WriteTo(p1, _repeated_StarCrystal_codec);
		InnerForceRefined_.WriteTo(p1, _repeated_InnerForceRefined_codec);
		InnerArcaneSkills_.WriteTo(p1, _repeated_InnerArcaneSkills_codec);
		if (InnerMainLevel != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(InnerMainLevel);
		}
		if (InnerForcePoint != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(InnerForcePoint);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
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
		if (StargazingLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StargazingLevel);
		}
		if (DivineWeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DivineWeaponLevel);
		}
		num += DivineWeapon_.CalculateSize(_repeated_DivineWeapon_codec);
		num += StarCrystal_.CalculateSize(_repeated_StarCrystal_codec);
		num += InnerForceRefined_.CalculateSize(_repeated_InnerForceRefined_codec);
		num += InnerArcaneSkills_.CalculateSize(_repeated_InnerArcaneSkills_codec);
		if (InnerMainLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerMainLevel);
		}
		if (InnerForcePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForcePoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectCustomizedActorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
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
			if (p1.StargazingLevel != 0)
			{
				StargazingLevel = p1.StargazingLevel;
			}
			if (p1.DivineWeaponLevel != 0)
			{
				DivineWeaponLevel = p1.DivineWeaponLevel;
			}
			DivineWeapon_.Add(p1.DivineWeapon_);
			StarCrystal_.Add(p1.StarCrystal_);
			InnerForceRefined_.Add(p1.InnerForceRefined_);
			InnerArcaneSkills_.Add(p1.InnerArcaneSkills_);
			if (p1.InnerMainLevel != 0)
			{
				InnerMainLevel = p1.InnerMainLevel;
			}
			if (p1.InnerForcePoint != 0)
			{
				InnerForcePoint = p1.InnerForcePoint;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Level = p1.ReadInt32();
				break;
			case 16u:
				Star = p1.ReadInt32();
				break;
			case 24u:
				WeaponLevel = p1.ReadInt32();
				break;
			case 32u:
				WeaponGradeLevel = p1.ReadInt32();
				break;
			case 40u:
				EquipSectionLevel = p1.ReadInt32();
				break;
			case 48u:
				StargazingLevel = p1.ReadInt32();
				break;
			case 56u:
				DivineWeaponLevel = p1.ReadInt32();
				break;
			case 66u:
				DivineWeapon_.AddEntriesFrom(p1, _repeated_DivineWeapon_codec);
				break;
			case 72u:
			case 74u:
				StarCrystal_.AddEntriesFrom(p1, _repeated_StarCrystal_codec);
				break;
			case 82u:
				InnerForceRefined_.AddEntriesFrom(p1, _repeated_InnerForceRefined_codec);
				break;
			case 88u:
			case 90u:
				InnerArcaneSkills_.AddEntriesFrom(p1, _repeated_InnerArcaneSkills_codec);
				break;
			case 96u:
				InnerMainLevel = p1.ReadInt32();
				break;
			case 104u:
				InnerForcePoint = p1.ReadInt32();
				break;
			}
		}
	}
}
