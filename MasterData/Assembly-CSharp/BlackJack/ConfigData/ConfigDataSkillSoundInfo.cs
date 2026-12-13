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

	private static readonly FieldCodec<WeaponType> _repeated_AttackWeapon_codec = FieldCodec.ForEnum(26u, (WeaponType result) => (int)result, (int result) => (WeaponType)result);

	private RepeatedField<WeaponType> AttackWeapon_ = CommonFields.DefaultWeaponTypes;

	public const int AttackAngleFieldNumber = 4;

	private static readonly FieldCodec<AttackAngleType> _repeated_AttackAngle_codec = FieldCodec.ForEnum(34u, (AttackAngleType result) => (int)result, (int result) => (AttackAngleType)result);

	private RepeatedField<AttackAngleType> AttackAngle_ = CommonFields.DefaultAttackAngleTypes;

	public const int AttackStrengthFieldNumber = 5;

	private static readonly FieldCodec<AttackStrengthType> _repeated_AttackStrength_codec = FieldCodec.ForEnum(42u, (AttackStrengthType result) => (int)result, (int result) => (AttackStrengthType)result);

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
	public ConfigDataSkillSoundInfo(ConfigDataSkillSoundInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AttackWeapon_ = _1.AttackWeapon_.Clone();
		AttackAngle_ = _1.AttackAngle_.Clone();
		AttackStrength_ = _1.AttackStrength_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSoundInfo Clone()
	{
		return new ConfigDataSkillSoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillSoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillSoundInfo _1)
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
		if (!AttackWeapon_.Equals(_1.AttackWeapon_))
		{
			return false;
		}
		if (!AttackAngle_.Equals(_1.AttackAngle_))
		{
			return false;
		}
		if (!AttackStrength_.Equals(_1.AttackStrength_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		AttackWeapon_.WriteTo(_1, _repeated_AttackWeapon_codec);
		AttackAngle_.WriteTo(_1, _repeated_AttackAngle_codec);
		AttackStrength_.WriteTo(_1, _repeated_AttackStrength_codec);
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
	public void MergeFrom(ConfigDataSkillSoundInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AttackWeapon_ == CommonFields.DefaultWeaponTypes)
		{
			AttackWeapon_ = CommonFields.TempWeaponTypes;
			AttackWeapon_.Add(_1.AttackWeapon_);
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
			AttackWeapon_.Add(_1.AttackWeapon_);
		}
		if (AttackAngle_ == CommonFields.DefaultAttackAngleTypes)
		{
			AttackAngle_ = CommonFields.TempAttackAngleTypes;
			AttackAngle_.Add(_1.AttackAngle_);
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
			AttackAngle_.Add(_1.AttackAngle_);
		}
		if (AttackStrength_ == CommonFields.DefaultAttackStrengthTypes)
		{
			AttackStrength_ = CommonFields.TempAttackStrengthTypes;
			AttackStrength_.Add(_1.AttackStrength_);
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
			AttackStrength_.Add(_1.AttackStrength_);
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
			case 26u:
				if (AttackWeapon_ == CommonFields.DefaultWeaponTypes)
				{
					AttackWeapon_ = CommonFields.TempWeaponTypes;
					AttackWeapon_.AddEntriesFrom(_1, _repeated_AttackWeapon_codec);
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
					AttackWeapon_.AddEntriesFrom(_1, _repeated_AttackWeapon_codec);
				}
				break;
			case 32u:
			case 34u:
				if (AttackAngle_ == CommonFields.DefaultAttackAngleTypes)
				{
					AttackAngle_ = CommonFields.TempAttackAngleTypes;
					AttackAngle_.AddEntriesFrom(_1, _repeated_AttackAngle_codec);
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
					AttackAngle_.AddEntriesFrom(_1, _repeated_AttackAngle_codec);
				}
				break;
			case 40u:
			case 42u:
				if (AttackStrength_ == CommonFields.DefaultAttackStrengthTypes)
				{
					AttackStrength_ = CommonFields.TempAttackStrengthTypes;
					AttackStrength_.AddEntriesFrom(_1, _repeated_AttackStrength_codec);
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
					AttackStrength_.AddEntriesFrom(_1, _repeated_AttackStrength_codec);
				}
				break;
			}
		}
	}
}
