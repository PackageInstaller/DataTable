using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateDamageInfo : IMessage<ConfigDataTearlessGateDamageInfo>, IMessage, IEquatable<ConfigDataTearlessGateDamageInfo>, IDeepCloneable<ConfigDataTearlessGateDamageInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateDamageInfo> _parser = new MessageParser<ConfigDataTearlessGateDamageInfo>(() => new ConfigDataTearlessGateDamageInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SelectTypeFieldNumber = 3;

	private TearlessGateTargetSelectModeType SelectType_;

	public const int DamageFlagFieldNumber = 4;

	private int DamageFlag_;

	public const int SignFieldNumber = 5;

	private ActorSign Sign_;

	public const int CountFieldNumber = 6;

	private int Count_;

	public const int DamageFieldNumber = 7;

	private int Damage_;

	public const int ProbabilityFieldNumber = 8;

	private int Probability_;

	public const int CriticalFieldNumber = 9;

	private int Critical_;

	public const int CriticalDamageMultiplierFieldNumber = 10;

	private int CriticalDamageMultiplier_;

	public const int DamageFormTypeFieldNumber = 11;

	private SkillFormType DamageFormType_;

	public const int RandomDamageMinFieldNumber = 12;

	private int RandomDamageMin_;

	public const int RandomDamageMaxFieldNumber = 13;

	private int RandomDamageMax_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateDamageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateDamageInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TearlessGateTargetSelectModeType SelectType
	{
		get
		{
			return SelectType_;
		}
		set
		{
			SelectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageFlag
	{
		get
		{
			return DamageFlag_;
		}
		set
		{
			DamageFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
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
	public int Probability
	{
		get
		{
			return Probability_;
		}
		set
		{
			Probability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Critical
	{
		get
		{
			return Critical_;
		}
		set
		{
			Critical_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CriticalDamageMultiplier
	{
		get
		{
			return CriticalDamageMultiplier_;
		}
		set
		{
			CriticalDamageMultiplier_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SkillFormType DamageFormType
	{
		get
		{
			return DamageFormType_;
		}
		set
		{
			DamageFormType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomDamageMin
	{
		get
		{
			return RandomDamageMin_;
		}
		set
		{
			RandomDamageMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomDamageMax
	{
		get
		{
			return RandomDamageMax_;
		}
		set
		{
			RandomDamageMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateDamageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateDamageInfo(ConfigDataTearlessGateDamageInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SelectType_ = p1.SelectType_;
		DamageFlag_ = p1.DamageFlag_;
		Sign_ = p1.Sign_;
		Count_ = p1.Count_;
		Damage_ = p1.Damage_;
		Probability_ = p1.Probability_;
		Critical_ = p1.Critical_;
		CriticalDamageMultiplier_ = p1.CriticalDamageMultiplier_;
		DamageFormType_ = p1.DamageFormType_;
		RandomDamageMin_ = p1.RandomDamageMin_;
		RandomDamageMax_ = p1.RandomDamageMax_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateDamageInfo Clone()
	{
		return new ConfigDataTearlessGateDamageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateDamageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateDamageInfo p1)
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
		if (SelectType != p1.SelectType)
		{
			return false;
		}
		if (DamageFlag != p1.DamageFlag)
		{
			return false;
		}
		if (Sign != p1.Sign)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (Probability != p1.Probability)
		{
			return false;
		}
		if (Critical != p1.Critical)
		{
			return false;
		}
		if (CriticalDamageMultiplier != p1.CriticalDamageMultiplier)
		{
			return false;
		}
		if (DamageFormType != p1.DamageFormType)
		{
			return false;
		}
		if (RandomDamageMin != p1.RandomDamageMin)
		{
			return false;
		}
		if (RandomDamageMax != p1.RandomDamageMax)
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
		if (SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_None)
		{
			num ^= SelectType.GetHashCode();
		}
		if (DamageFlag != 0)
		{
			num ^= DamageFlag.GetHashCode();
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num ^= Sign.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (Probability != 0)
		{
			num ^= Probability.GetHashCode();
		}
		if (Critical != 0)
		{
			num ^= Critical.GetHashCode();
		}
		if (CriticalDamageMultiplier != 0)
		{
			num ^= CriticalDamageMultiplier.GetHashCode();
		}
		if (DamageFormType != SkillFormType.SkillFormType_None)
		{
			num ^= DamageFormType.GetHashCode();
		}
		if (RandomDamageMin != 0)
		{
			num ^= RandomDamageMin.GetHashCode();
		}
		if (RandomDamageMax != 0)
		{
			num ^= RandomDamageMax.GetHashCode();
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
		if (SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SelectType);
		}
		if (DamageFlag != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DamageFlag);
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Sign);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Count);
		}
		if (Damage != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Damage);
		}
		if (Probability != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Probability);
		}
		if (Critical != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Critical);
		}
		if (CriticalDamageMultiplier != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CriticalDamageMultiplier);
		}
		if (DamageFormType != SkillFormType.SkillFormType_None)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)DamageFormType);
		}
		if (RandomDamageMin != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(RandomDamageMin);
		}
		if (RandomDamageMax != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(RandomDamageMax);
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
		if (SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SelectType);
		}
		if (DamageFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageFlag);
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Sign);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (Probability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Probability);
		}
		if (Critical != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Critical);
		}
		if (CriticalDamageMultiplier != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CriticalDamageMultiplier);
		}
		if (DamageFormType != SkillFormType.SkillFormType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DamageFormType);
		}
		if (RandomDamageMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomDamageMin);
		}
		if (RandomDamageMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomDamageMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateDamageInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_None)
			{
				SelectType = p1.SelectType;
			}
			if (p1.DamageFlag != 0)
			{
				DamageFlag = p1.DamageFlag;
			}
			if (p1.Sign != ActorSign.ActorSign_Unknow)
			{
				Sign = p1.Sign;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			if (p1.Probability != 0)
			{
				Probability = p1.Probability;
			}
			if (p1.Critical != 0)
			{
				Critical = p1.Critical;
			}
			if (p1.CriticalDamageMultiplier != 0)
			{
				CriticalDamageMultiplier = p1.CriticalDamageMultiplier;
			}
			if (p1.DamageFormType != SkillFormType.SkillFormType_None)
			{
				DamageFormType = p1.DamageFormType;
			}
			if (p1.RandomDamageMin != 0)
			{
				RandomDamageMin = p1.RandomDamageMin;
			}
			if (p1.RandomDamageMax != 0)
			{
				RandomDamageMax = p1.RandomDamageMax;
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
				SelectType_ = (TearlessGateTargetSelectModeType)p1.ReadEnum();
				break;
			case 32u:
				DamageFlag = p1.ReadInt32();
				break;
			case 40u:
				Sign_ = (ActorSign)p1.ReadEnum();
				break;
			case 48u:
				Count = p1.ReadInt32();
				break;
			case 56u:
				Damage = p1.ReadInt32();
				break;
			case 64u:
				Probability = p1.ReadInt32();
				break;
			case 72u:
				Critical = p1.ReadInt32();
				break;
			case 80u:
				CriticalDamageMultiplier = p1.ReadInt32();
				break;
			case 88u:
				DamageFormType_ = (SkillFormType)p1.ReadEnum();
				break;
			case 96u:
				RandomDamageMin = p1.ReadInt32();
				break;
			case 104u:
				RandomDamageMax = p1.ReadInt32();
				break;
			}
		}
	}
}
