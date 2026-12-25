using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillSoundInfo : IMessage<ConfigDataSkillSoundInfo>, IMessage, IEquatable<ConfigDataSkillSoundInfo>, IDeepCloneable<ConfigDataSkillSoundInfo>
{
	private static readonly MessageParser<ConfigDataSkillSoundInfo> _parser = new MessageParser<ConfigDataSkillSoundInfo>(() => new ConfigDataSkillSoundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackWeaponFieldNumber = 3;

	private static readonly FieldCodec<WeaponType> _repeated_AttackWeapon_codec = FieldCodec.ForEnum(26u, (WeaponType p1) => (int)p1, (int p1) => (WeaponType)p1);

	private RepeatedField<WeaponType> AttackWeapon_ = CommonFields.DefaultWeaponTypes;

	public const int AttackAngleFieldNumber = 4;

	private static readonly FieldCodec<AttackAngleType> _repeated_AttackAngle_codec = FieldCodec.ForEnum(34u, (AttackAngleType p1) => (int)p1, (int p1) => (AttackAngleType)p1);

	private RepeatedField<AttackAngleType> AttackAngle_ = CommonFields.DefaultAttackAngleTypes;

	public const int AttackStrengthFieldNumber = 5;

	private static readonly FieldCodec<AttackStrengthType> _repeated_AttackStrength_codec = FieldCodec.ForEnum(42u, (AttackStrengthType p1) => (int)p1, (int p1) => (AttackStrengthType)p1);

	private RepeatedField<AttackStrengthType> AttackStrength_ = CommonFields.DefaultAttackStrengthTypes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillSoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillSoundInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<WeaponType> AttackWeapon => AttackWeapon_;

	[DebuggerNonUserCode]
	public RepeatedField<AttackAngleType> AttackAngle => AttackAngle_;

	[DebuggerNonUserCode]
	public RepeatedField<AttackStrengthType> AttackStrength => AttackStrength_;

	[DebuggerNonUserCode]
	public ConfigDataSkillSoundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSoundInfo(ConfigDataSkillSoundInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AttackWeapon_ = p1.AttackWeapon_.Clone();
		AttackAngle_ = p1.AttackAngle_.Clone();
		AttackStrength_ = p1.AttackStrength_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSoundInfo Clone()
	{
		return new ConfigDataSkillSoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillSoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillSoundInfo p1)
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
		num ^= AttackWeapon_.GetHashCode();
		num ^= AttackAngle_.GetHashCode();
		num ^= AttackStrength_.GetHashCode();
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
		AttackWeapon_.WriteTo(p1, _repeated_AttackWeapon_codec);
		AttackAngle_.WriteTo(p1, _repeated_AttackAngle_codec);
		AttackStrength_.WriteTo(p1, _repeated_AttackStrength_codec);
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
		num += AttackWeapon_.CalculateSize(_repeated_AttackWeapon_codec);
		num += AttackAngle_.CalculateSize(_repeated_AttackAngle_codec);
		num += AttackStrength_.CalculateSize(_repeated_AttackStrength_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillSoundInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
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
			case 26u:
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
			case 32u:
			case 34u:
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
			case 40u:
			case 42u:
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
			}
		}
	}
}
