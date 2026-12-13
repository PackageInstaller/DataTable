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
	public ConfigDataTearlessGateDamageInfo(ConfigDataTearlessGateDamageInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SelectType_ = _1.SelectType_;
		DamageFlag_ = _1.DamageFlag_;
		Sign_ = _1.Sign_;
		Count_ = _1.Count_;
		Damage_ = _1.Damage_;
		Probability_ = _1.Probability_;
		Critical_ = _1.Critical_;
		CriticalDamageMultiplier_ = _1.CriticalDamageMultiplier_;
		DamageFormType_ = _1.DamageFormType_;
		RandomDamageMin_ = _1.RandomDamageMin_;
		RandomDamageMax_ = _1.RandomDamageMax_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateDamageInfo Clone()
	{
		return new ConfigDataTearlessGateDamageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateDamageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateDamageInfo _1)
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
		if (SelectType != _1.SelectType)
		{
			return false;
		}
		if (DamageFlag != _1.DamageFlag)
		{
			return false;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (Damage != _1.Damage)
		{
			return false;
		}
		if (Probability != _1.Probability)
		{
			return false;
		}
		if (Critical != _1.Critical)
		{
			return false;
		}
		if (CriticalDamageMultiplier != _1.CriticalDamageMultiplier)
		{
			return false;
		}
		if (DamageFormType != _1.DamageFormType)
		{
			return false;
		}
		if (RandomDamageMin != _1.RandomDamageMin)
		{
			return false;
		}
		if (RandomDamageMax != _1.RandomDamageMax)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SelectType);
		}
		if (DamageFlag != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DamageFlag);
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Sign);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Count);
		}
		if (Damage != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Damage);
		}
		if (Probability != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Probability);
		}
		if (Critical != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Critical);
		}
		if (CriticalDamageMultiplier != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CriticalDamageMultiplier);
		}
		if (DamageFormType != SkillFormType.SkillFormType_None)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)DamageFormType);
		}
		if (RandomDamageMin != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(RandomDamageMin);
		}
		if (RandomDamageMax != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(RandomDamageMax);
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
	public void MergeFrom(ConfigDataTearlessGateDamageInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_None)
			{
				SelectType = _1.SelectType;
			}
			if (_1.DamageFlag != 0)
			{
				DamageFlag = _1.DamageFlag;
			}
			if (_1.Sign != ActorSign.ActorSign_Unknow)
			{
				Sign = _1.Sign;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.Damage != 0)
			{
				Damage = _1.Damage;
			}
			if (_1.Probability != 0)
			{
				Probability = _1.Probability;
			}
			if (_1.Critical != 0)
			{
				Critical = _1.Critical;
			}
			if (_1.CriticalDamageMultiplier != 0)
			{
				CriticalDamageMultiplier = _1.CriticalDamageMultiplier;
			}
			if (_1.DamageFormType != SkillFormType.SkillFormType_None)
			{
				DamageFormType = _1.DamageFormType;
			}
			if (_1.RandomDamageMin != 0)
			{
				RandomDamageMin = _1.RandomDamageMin;
			}
			if (_1.RandomDamageMax != 0)
			{
				RandomDamageMax = _1.RandomDamageMax;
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
				SelectType_ = (TearlessGateTargetSelectModeType)_1.ReadEnum();
				break;
			case 32u:
				DamageFlag = _1.ReadInt32();
				break;
			case 40u:
				Sign_ = (ActorSign)_1.ReadEnum();
				break;
			case 48u:
				Count = _1.ReadInt32();
				break;
			case 56u:
				Damage = _1.ReadInt32();
				break;
			case 64u:
				Probability = _1.ReadInt32();
				break;
			case 72u:
				Critical = _1.ReadInt32();
				break;
			case 80u:
				CriticalDamageMultiplier = _1.ReadInt32();
				break;
			case 88u:
				DamageFormType_ = (SkillFormType)_1.ReadEnum();
				break;
			case 96u:
				RandomDamageMin = _1.ReadInt32();
				break;
			case 104u:
				RandomDamageMax = _1.ReadInt32();
				break;
			}
		}
	}
}
