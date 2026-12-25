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
	public ConfigDataTaiWuXiShuaiBattleInfo(ConfigDataTaiWuXiShuaiBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Hp_ = p1.Hp_;
		Sp_ = p1.Sp_;
		Vigor_ = p1.Vigor_;
		Strength_ = p1.Strength_;
		Bite_ = p1.Bite_;
		Deadliness_ = p1.Deadliness_;
		Damage_ = p1.Damage_;
		Cripple_ = p1.Cripple_;
		Defense_ = p1.Defense_;
		DamageReduce_ = p1.DamageReduce_;
		Counter_ = p1.Counter_;
		Durability_ = p1.Durability_;
		MaxDurability_ = p1.MaxDurability_;
		SkillType_ = p1.SkillType_;
		SingPitch_ = p1.SingPitch_;
		SingSize_ = p1.SingSize_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiBattleInfo p1)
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
		if (Hp != p1.Hp)
		{
			return false;
		}
		if (Sp != p1.Sp)
		{
			return false;
		}
		if (Vigor != p1.Vigor)
		{
			return false;
		}
		if (Strength != p1.Strength)
		{
			return false;
		}
		if (Bite != p1.Bite)
		{
			return false;
		}
		if (Deadliness != p1.Deadliness)
		{
			return false;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (Cripple != p1.Cripple)
		{
			return false;
		}
		if (Defense != p1.Defense)
		{
			return false;
		}
		if (DamageReduce != p1.DamageReduce)
		{
			return false;
		}
		if (Counter != p1.Counter)
		{
			return false;
		}
		if (Durability != p1.Durability)
		{
			return false;
		}
		if (MaxDurability != p1.MaxDurability)
		{
			return false;
		}
		if (SkillType != p1.SkillType)
		{
			return false;
		}
		if (SingPitch != p1.SingPitch)
		{
			return false;
		}
		if (SingSize != p1.SingSize)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Hp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Hp);
		}
		if (Sp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sp);
		}
		if (Vigor != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Vigor);
		}
		if (Strength != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Strength);
		}
		if (Bite != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Bite);
		}
		if (Deadliness != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Deadliness);
		}
		if (Damage != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Damage);
		}
		if (Cripple != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Cripple);
		}
		if (Defense != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Defense);
		}
		if (DamageReduce != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DamageReduce);
		}
		if (Counter != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(Counter);
		}
		if (Durability != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(Durability);
		}
		if (MaxDurability != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(MaxDurability);
		}
		if (SkillType != TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteEnum((int)SkillType);
		}
		if (SingPitch != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(SingPitch);
		}
		if (SingSize != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(SingSize);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Hp != 0)
			{
				Hp = p1.Hp;
			}
			if (p1.Sp != 0)
			{
				Sp = p1.Sp;
			}
			if (p1.Vigor != 0)
			{
				Vigor = p1.Vigor;
			}
			if (p1.Strength != 0)
			{
				Strength = p1.Strength;
			}
			if (p1.Bite != 0)
			{
				Bite = p1.Bite;
			}
			if (p1.Deadliness != 0)
			{
				Deadliness = p1.Deadliness;
			}
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			if (p1.Cripple != 0)
			{
				Cripple = p1.Cripple;
			}
			if (p1.Defense != 0)
			{
				Defense = p1.Defense;
			}
			if (p1.DamageReduce != 0)
			{
				DamageReduce = p1.DamageReduce;
			}
			if (p1.Counter != 0)
			{
				Counter = p1.Counter;
			}
			if (p1.Durability != 0)
			{
				Durability = p1.Durability;
			}
			if (p1.MaxDurability != 0)
			{
				MaxDurability = p1.MaxDurability;
			}
			if (p1.SkillType != TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
			{
				SkillType = p1.SkillType;
			}
			if (p1.SingPitch != 0)
			{
				SingPitch = p1.SingPitch;
			}
			if (p1.SingSize != 0)
			{
				SingSize = p1.SingSize;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Hp = p1.ReadInt32();
				break;
			case 32u:
				Sp = p1.ReadInt32();
				break;
			case 40u:
				Vigor = p1.ReadInt32();
				break;
			case 48u:
				Strength = p1.ReadInt32();
				break;
			case 56u:
				Bite = p1.ReadInt32();
				break;
			case 64u:
				Deadliness = p1.ReadInt32();
				break;
			case 72u:
				Damage = p1.ReadInt32();
				break;
			case 80u:
				Cripple = p1.ReadInt32();
				break;
			case 88u:
				Defense = p1.ReadInt32();
				break;
			case 96u:
				DamageReduce = p1.ReadInt32();
				break;
			case 104u:
				Counter = p1.ReadInt32();
				break;
			case 112u:
				Durability = p1.ReadInt32();
				break;
			case 120u:
				MaxDurability = p1.ReadInt32();
				break;
			case 128u:
				SkillType_ = (TaiWuXiShuaiBattleSkillType)p1.ReadEnum();
				break;
			case 136u:
				SingPitch = p1.ReadInt32();
				break;
			case 144u:
				SingSize = p1.ReadInt32();
				break;
			}
		}
	}
}
