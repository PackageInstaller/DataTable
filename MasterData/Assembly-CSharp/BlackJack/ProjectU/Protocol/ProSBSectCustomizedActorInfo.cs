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
	public ProSBSectCustomizedActorInfo(ProSBSectCustomizedActorInfo _1)
		: this()
	{
		Level_ = _1.Level_;
		Star_ = _1.Star_;
		WeaponLevel_ = _1.WeaponLevel_;
		WeaponGradeLevel_ = _1.WeaponGradeLevel_;
		EquipSectionLevel_ = _1.EquipSectionLevel_;
		StargazingLevel_ = _1.StargazingLevel_;
		DivineWeaponLevel_ = _1.DivineWeaponLevel_;
		DivineWeapon_ = _1.DivineWeapon_.Clone();
		StarCrystal_ = _1.StarCrystal_.Clone();
		InnerForceRefined_ = _1.InnerForceRefined_.Clone();
		InnerArcaneSkills_ = _1.InnerArcaneSkills_.Clone();
		InnerMainLevel_ = _1.InnerMainLevel_;
		InnerForcePoint_ = _1.InnerForcePoint_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectCustomizedActorInfo Clone()
	{
		return new ProSBSectCustomizedActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectCustomizedActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectCustomizedActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Star != _1.Star)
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
		if (StargazingLevel != _1.StargazingLevel)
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
		if (!InnerForceRefined_.Equals(_1.InnerForceRefined_))
		{
			return false;
		}
		if (!InnerArcaneSkills_.Equals(_1.InnerArcaneSkills_))
		{
			return false;
		}
		if (InnerMainLevel != _1.InnerMainLevel)
		{
			return false;
		}
		if (InnerForcePoint != _1.InnerForcePoint)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Level != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Star);
		}
		if (WeaponLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EquipSectionLevel);
		}
		if (StargazingLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StargazingLevel);
		}
		if (DivineWeaponLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DivineWeaponLevel);
		}
		DivineWeapon_.WriteTo(_1, _repeated_DivineWeapon_codec);
		StarCrystal_.WriteTo(_1, _repeated_StarCrystal_codec);
		InnerForceRefined_.WriteTo(_1, _repeated_InnerForceRefined_codec);
		InnerArcaneSkills_.WriteTo(_1, _repeated_InnerArcaneSkills_codec);
		if (InnerMainLevel != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(InnerMainLevel);
		}
		if (InnerForcePoint != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(InnerForcePoint);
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
	public void MergeFrom(ProSBSectCustomizedActorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Star != 0)
			{
				Star = _1.Star;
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
			if (_1.StargazingLevel != 0)
			{
				StargazingLevel = _1.StargazingLevel;
			}
			if (_1.DivineWeaponLevel != 0)
			{
				DivineWeaponLevel = _1.DivineWeaponLevel;
			}
			DivineWeapon_.Add(_1.DivineWeapon_);
			StarCrystal_.Add(_1.StarCrystal_);
			InnerForceRefined_.Add(_1.InnerForceRefined_);
			InnerArcaneSkills_.Add(_1.InnerArcaneSkills_);
			if (_1.InnerMainLevel != 0)
			{
				InnerMainLevel = _1.InnerMainLevel;
			}
			if (_1.InnerForcePoint != 0)
			{
				InnerForcePoint = _1.InnerForcePoint;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Level = _1.ReadInt32();
				break;
			case 16u:
				Star = _1.ReadInt32();
				break;
			case 24u:
				WeaponLevel = _1.ReadInt32();
				break;
			case 32u:
				WeaponGradeLevel = _1.ReadInt32();
				break;
			case 40u:
				EquipSectionLevel = _1.ReadInt32();
				break;
			case 48u:
				StargazingLevel = _1.ReadInt32();
				break;
			case 56u:
				DivineWeaponLevel = _1.ReadInt32();
				break;
			case 66u:
				DivineWeapon_.AddEntriesFrom(_1, _repeated_DivineWeapon_codec);
				break;
			case 72u:
			case 74u:
				StarCrystal_.AddEntriesFrom(_1, _repeated_StarCrystal_codec);
				break;
			case 82u:
				InnerForceRefined_.AddEntriesFrom(_1, _repeated_InnerForceRefined_codec);
				break;
			case 88u:
			case 90u:
				InnerArcaneSkills_.AddEntriesFrom(_1, _repeated_InnerArcaneSkills_codec);
				break;
			case 96u:
				InnerMainLevel = _1.ReadInt32();
				break;
			case 104u:
				InnerForcePoint = _1.ReadInt32();
				break;
			}
		}
	}
}
