using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiBattleInfo : IMessage<ConfigDataTaiWuXiShuaiBattleInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiBattleInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiBattleInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiBattleInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiBattleInfo>(() => new ConfigDataTaiWuXiShuaiBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HpFieldNumber = 3;

	private int Hp_;

	public const int SpFieldNumber = 4;

	private int Sp_;

	public const int VigorFieldNumber = 5;

	private int Vigor_;

	public const int StrengthFieldNumber = 6;

	private int Strength_;

	public const int BiteFieldNumber = 7;

	private int Bite_;

	public const int DeadlinessFieldNumber = 8;

	private int Deadliness_;

	public const int DamageFieldNumber = 9;

	private int Damage_;

	public const int CrippleFieldNumber = 10;

	private int Cripple_;

	public const int DefenseFieldNumber = 11;

	private int Defense_;

	public const int DamageReduceFieldNumber = 12;

	private int DamageReduce_;

	public const int CounterFieldNumber = 13;

	private int Counter_;

	public const int DurabilityFieldNumber = 14;

	private int Durability_;

	public const int MaxDurabilityFieldNumber = 15;

	private int MaxDurability_;

	public const int SkillTypeFieldNumber = 16;

	private TaiWuXiShuaiBattleSkillType SkillType_;

	public const int SingPitchFieldNumber = 17;

	private int SingPitch_;

	public const int SingSizeFieldNumber = 18;

	private int SingSize_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Hp
	{
		get
		{
			return Hp_;
		}
		set
		{
			Hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Sp
	{
		get
		{
			return Sp_;
		}
		set
		{
			Sp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Vigor
	{
		get
		{
			return Vigor_;
		}
		set
		{
			Vigor_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Strength
	{
		get
		{
			return Strength_;
		}
		set
		{
			Strength_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Bite
	{
		get
		{
			return Bite_;
		}
		set
		{
			Bite_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Deadliness
	{
		get
		{
			return Deadliness_;
		}
		set
		{
			Deadliness_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Damage
	{
		get
		{
			return Damage_;
		}
		set
		{
			Damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Cripple
	{
		get
		{
			return Cripple_;
		}
		set
		{
			Cripple_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Defense
	{
		get
		{
			return Defense_;
		}
		set
		{
			Defense_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageReduce
	{
		get
		{
			return DamageReduce_;
		}
		set
		{
			DamageReduce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Counter
	{
		get
		{
			return Counter_;
		}
		set
		{
			Counter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Durability
	{
		get
		{
			return Durability_;
		}
		set
		{
			Durability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxDurability
	{
		get
		{
			return MaxDurability_;
		}
		set
		{
			MaxDurability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiBattleSkillType SkillType
	{
		get
		{
			return SkillType_;
		}
		set
		{
			SkillType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingPitch
	{
		get
		{
			return SingPitch_;
		}
		set
		{
			SingPitch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingSize
	{
		get
		{
			return SingSize_;
		}
		set
		{
			SingSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleInfo(ConfigDataTaiWuXiShuaiBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Hp_ = _1.Hp_;
		Sp_ = _1.Sp_;
		Vigor_ = _1.Vigor_;
		Strength_ = _1.Strength_;
		Bite_ = _1.Bite_;
		Deadliness_ = _1.Deadliness_;
		Damage_ = _1.Damage_;
		Cripple_ = _1.Cripple_;
		Defense_ = _1.Defense_;
		DamageReduce_ = _1.DamageReduce_;
		Counter_ = _1.Counter_;
		Durability_ = _1.Durability_;
		MaxDurability_ = _1.MaxDurability_;
		SkillType_ = _1.SkillType_;
		SingPitch_ = _1.SingPitch_;
		SingSize_ = _1.SingSize_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiBattleInfo _1)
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
		if (Hp != _1.Hp)
		{
			return false;
		}
		if (Sp != _1.Sp)
		{
			return false;
		}
		if (Vigor != _1.Vigor)
		{
			return false;
		}
		if (Strength != _1.Strength)
		{
			return false;
		}
		if (Bite != _1.Bite)
		{
			return false;
		}
		if (Deadliness != _1.Deadliness)
		{
			return false;
		}
		if (Damage != _1.Damage)
		{
			return false;
		}
		if (Cripple != _1.Cripple)
		{
			return false;
		}
		if (Defense != _1.Defense)
		{
			return false;
		}
		if (DamageReduce != _1.DamageReduce)
		{
			return false;
		}
		if (Counter != _1.Counter)
		{
			return false;
		}
		if (Durability != _1.Durability)
		{
			return false;
		}
		if (MaxDurability != _1.MaxDurability)
		{
			return false;
		}
		if (SkillType != _1.SkillType)
		{
			return false;
		}
		if (SingPitch != _1.SingPitch)
		{
			return false;
		}
		if (SingSize != _1.SingSize)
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
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		if (Sp != 0)
		{
			num ^= Sp.GetHashCode();
		}
		if (Vigor != 0)
		{
			num ^= Vigor.GetHashCode();
		}
		if (Strength != 0)
		{
			num ^= Strength.GetHashCode();
		}
		if (Bite != 0)
		{
			num ^= Bite.GetHashCode();
		}
		if (Deadliness != 0)
		{
			num ^= Deadliness.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (Cripple != 0)
		{
			num ^= Cripple.GetHashCode();
		}
		if (Defense != 0)
		{
			num ^= Defense.GetHashCode();
		}
		if (DamageReduce != 0)
		{
			num ^= DamageReduce.GetHashCode();
		}
		if (Counter != 0)
		{
			num ^= Counter.GetHashCode();
		}
		if (Durability != 0)
		{
			num ^= Durability.GetHashCode();
		}
		if (MaxDurability != 0)
		{
			num ^= MaxDurability.GetHashCode();
		}
		if (SkillType != TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
		{
			num ^= SkillType.GetHashCode();
		}
		if (SingPitch != 0)
		{
			num ^= SingPitch.GetHashCode();
		}
		if (SingSize != 0)
		{
			num ^= SingSize.GetHashCode();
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
		if (Hp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Hp);
		}
		if (Sp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Sp);
		}
		if (Vigor != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Vigor);
		}
		if (Strength != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Strength);
		}
		if (Bite != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Bite);
		}
		if (Deadliness != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Deadliness);
		}
		if (Damage != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Damage);
		}
		if (Cripple != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Cripple);
		}
		if (Defense != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Defense);
		}
		if (DamageReduce != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DamageReduce);
		}
		if (Counter != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(Counter);
		}
		if (Durability != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(Durability);
		}
		if (MaxDurability != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(MaxDurability);
		}
		if (SkillType != TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteEnum((int)SkillType);
		}
		if (SingPitch != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(SingPitch);
		}
		if (SingSize != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(SingSize);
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
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		if (Sp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sp);
		}
		if (Vigor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Vigor);
		}
		if (Strength != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Strength);
		}
		if (Bite != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Bite);
		}
		if (Deadliness != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Deadliness);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (Cripple != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cripple);
		}
		if (Defense != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Defense);
		}
		if (DamageReduce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageReduce);
		}
		if (Counter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Counter);
		}
		if (Durability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Durability);
		}
		if (MaxDurability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDurability);
		}
		if (SkillType != TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)SkillType);
		}
		if (SingPitch != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SingPitch);
		}
		if (SingSize != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SingSize);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiBattleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Hp != 0)
			{
				Hp = _1.Hp;
			}
			if (_1.Sp != 0)
			{
				Sp = _1.Sp;
			}
			if (_1.Vigor != 0)
			{
				Vigor = _1.Vigor;
			}
			if (_1.Strength != 0)
			{
				Strength = _1.Strength;
			}
			if (_1.Bite != 0)
			{
				Bite = _1.Bite;
			}
			if (_1.Deadliness != 0)
			{
				Deadliness = _1.Deadliness;
			}
			if (_1.Damage != 0)
			{
				Damage = _1.Damage;
			}
			if (_1.Cripple != 0)
			{
				Cripple = _1.Cripple;
			}
			if (_1.Defense != 0)
			{
				Defense = _1.Defense;
			}
			if (_1.DamageReduce != 0)
			{
				DamageReduce = _1.DamageReduce;
			}
			if (_1.Counter != 0)
			{
				Counter = _1.Counter;
			}
			if (_1.Durability != 0)
			{
				Durability = _1.Durability;
			}
			if (_1.MaxDurability != 0)
			{
				MaxDurability = _1.MaxDurability;
			}
			if (_1.SkillType != TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
			{
				SkillType = _1.SkillType;
			}
			if (_1.SingPitch != 0)
			{
				SingPitch = _1.SingPitch;
			}
			if (_1.SingSize != 0)
			{
				SingSize = _1.SingSize;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Hp = _1.ReadInt32();
				break;
			case 32u:
				Sp = _1.ReadInt32();
				break;
			case 40u:
				Vigor = _1.ReadInt32();
				break;
			case 48u:
				Strength = _1.ReadInt32();
				break;
			case 56u:
				Bite = _1.ReadInt32();
				break;
			case 64u:
				Deadliness = _1.ReadInt32();
				break;
			case 72u:
				Damage = _1.ReadInt32();
				break;
			case 80u:
				Cripple = _1.ReadInt32();
				break;
			case 88u:
				Defense = _1.ReadInt32();
				break;
			case 96u:
				DamageReduce = _1.ReadInt32();
				break;
			case 104u:
				Counter = _1.ReadInt32();
				break;
			case 112u:
				Durability = _1.ReadInt32();
				break;
			case 120u:
				MaxDurability = _1.ReadInt32();
				break;
			case 128u:
				SkillType_ = (TaiWuXiShuaiBattleSkillType)_1.ReadEnum();
				break;
			case 136u:
				SingPitch = _1.ReadInt32();
				break;
			case 144u:
				SingSize = _1.ReadInt32();
				break;
			}
		}
	}
}
