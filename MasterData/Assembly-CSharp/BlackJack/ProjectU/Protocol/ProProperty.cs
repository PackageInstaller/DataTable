using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProProperty : IMessage<ProProperty>, IMessage, IEquatable<ProProperty>, IDeepCloneable<ProProperty>
{
	private static readonly MessageParser<ProProperty> _parser = new MessageParser<ProProperty>(() => new ProProperty());

	private UnknownFieldSet _unknownFields;

	public const int HpMaxBaseFieldNumber = 1;

	private int HpMaxBase_;

	public const int PhysicDefendBaseFieldNumber = 2;

	private int PhysicDefendBase_;

	public const int MagicDefendBaseFieldNumber = 3;

	private int MagicDefendBase_;

	public const int AttackBaseFieldNumber = 4;

	private int AttackBase_;

	public const int SpiritBaseFieldNumber = 5;

	private int SpiritBase_;

	public const int CriticalRateBaseFieldNumber = 6;

	private int CriticalRateBase_;

	public const int HpMaxFieldNumber = 7;

	private int HpMax_;

	public const int PhysicDefendFieldNumber = 8;

	private int PhysicDefend_;

	public const int MagicDefendFieldNumber = 9;

	private int MagicDefend_;

	public const int AttackFieldNumber = 10;

	private int Attack_;

	public const int SpiritFieldNumber = 11;

	private int Spirit_;

	public const int CriticalRateFieldNumber = 12;

	private int CriticalRate_;

	[DebuggerNonUserCode]
	public static MessageParser<ProProperty> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HpMaxBase
	{
		get
		{
			return HpMaxBase_;
		}
		set
		{
			HpMaxBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PhysicDefendBase
	{
		get
		{
			return PhysicDefendBase_;
		}
		set
		{
			PhysicDefendBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MagicDefendBase
	{
		get
		{
			return MagicDefendBase_;
		}
		set
		{
			MagicDefendBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackBase
	{
		get
		{
			return AttackBase_;
		}
		set
		{
			AttackBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpiritBase
	{
		get
		{
			return SpiritBase_;
		}
		set
		{
			SpiritBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CriticalRateBase
	{
		get
		{
			return CriticalRateBase_;
		}
		set
		{
			CriticalRateBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpMax
	{
		get
		{
			return HpMax_;
		}
		set
		{
			HpMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PhysicDefend
	{
		get
		{
			return PhysicDefend_;
		}
		set
		{
			PhysicDefend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MagicDefend
	{
		get
		{
			return MagicDefend_;
		}
		set
		{
			MagicDefend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Attack
	{
		get
		{
			return Attack_;
		}
		set
		{
			Attack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Spirit
	{
		get
		{
			return Spirit_;
		}
		set
		{
			Spirit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CriticalRate
	{
		get
		{
			return CriticalRate_;
		}
		set
		{
			CriticalRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProProperty()
	{
	}

	[DebuggerNonUserCode]
	public ProProperty(ProProperty _1)
		: this()
	{
		HpMaxBase_ = _1.HpMaxBase_;
		PhysicDefendBase_ = _1.PhysicDefendBase_;
		MagicDefendBase_ = _1.MagicDefendBase_;
		AttackBase_ = _1.AttackBase_;
		SpiritBase_ = _1.SpiritBase_;
		CriticalRateBase_ = _1.CriticalRateBase_;
		HpMax_ = _1.HpMax_;
		PhysicDefend_ = _1.PhysicDefend_;
		MagicDefend_ = _1.MagicDefend_;
		Attack_ = _1.Attack_;
		Spirit_ = _1.Spirit_;
		CriticalRate_ = _1.CriticalRate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProperty Clone()
	{
		return new ProProperty(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProProperty);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProperty _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HpMaxBase != _1.HpMaxBase)
		{
			return false;
		}
		if (PhysicDefendBase != _1.PhysicDefendBase)
		{
			return false;
		}
		if (MagicDefendBase != _1.MagicDefendBase)
		{
			return false;
		}
		if (AttackBase != _1.AttackBase)
		{
			return false;
		}
		if (SpiritBase != _1.SpiritBase)
		{
			return false;
		}
		if (CriticalRateBase != _1.CriticalRateBase)
		{
			return false;
		}
		if (HpMax != _1.HpMax)
		{
			return false;
		}
		if (PhysicDefend != _1.PhysicDefend)
		{
			return false;
		}
		if (MagicDefend != _1.MagicDefend)
		{
			return false;
		}
		if (Attack != _1.Attack)
		{
			return false;
		}
		if (Spirit != _1.Spirit)
		{
			return false;
		}
		if (CriticalRate != _1.CriticalRate)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HpMaxBase != 0)
		{
			num ^= HpMaxBase.GetHashCode();
		}
		if (PhysicDefendBase != 0)
		{
			num ^= PhysicDefendBase.GetHashCode();
		}
		if (MagicDefendBase != 0)
		{
			num ^= MagicDefendBase.GetHashCode();
		}
		if (AttackBase != 0)
		{
			num ^= AttackBase.GetHashCode();
		}
		if (SpiritBase != 0)
		{
			num ^= SpiritBase.GetHashCode();
		}
		if (CriticalRateBase != 0)
		{
			num ^= CriticalRateBase.GetHashCode();
		}
		if (HpMax != 0)
		{
			num ^= HpMax.GetHashCode();
		}
		if (PhysicDefend != 0)
		{
			num ^= PhysicDefend.GetHashCode();
		}
		if (MagicDefend != 0)
		{
			num ^= MagicDefend.GetHashCode();
		}
		if (Attack != 0)
		{
			num ^= Attack.GetHashCode();
		}
		if (Spirit != 0)
		{
			num ^= Spirit.GetHashCode();
		}
		if (CriticalRate != 0)
		{
			num ^= CriticalRate.GetHashCode();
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
		if (HpMaxBase != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HpMaxBase);
		}
		if (PhysicDefendBase != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PhysicDefendBase);
		}
		if (MagicDefendBase != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MagicDefendBase);
		}
		if (AttackBase != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AttackBase);
		}
		if (SpiritBase != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SpiritBase);
		}
		if (CriticalRateBase != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CriticalRateBase);
		}
		if (HpMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HpMax);
		}
		if (PhysicDefend != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(PhysicDefend);
		}
		if (MagicDefend != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MagicDefend);
		}
		if (Attack != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Attack);
		}
		if (Spirit != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Spirit);
		}
		if (CriticalRate != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CriticalRate);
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
		if (HpMaxBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpMaxBase);
		}
		if (PhysicDefendBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhysicDefendBase);
		}
		if (MagicDefendBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MagicDefendBase);
		}
		if (AttackBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackBase);
		}
		if (SpiritBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpiritBase);
		}
		if (CriticalRateBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CriticalRateBase);
		}
		if (HpMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpMax);
		}
		if (PhysicDefend != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhysicDefend);
		}
		if (MagicDefend != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MagicDefend);
		}
		if (Attack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Attack);
		}
		if (Spirit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Spirit);
		}
		if (CriticalRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CriticalRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProProperty _1)
	{
		if (_1 != null)
		{
			if (_1.HpMaxBase != 0)
			{
				HpMaxBase = _1.HpMaxBase;
			}
			if (_1.PhysicDefendBase != 0)
			{
				PhysicDefendBase = _1.PhysicDefendBase;
			}
			if (_1.MagicDefendBase != 0)
			{
				MagicDefendBase = _1.MagicDefendBase;
			}
			if (_1.AttackBase != 0)
			{
				AttackBase = _1.AttackBase;
			}
			if (_1.SpiritBase != 0)
			{
				SpiritBase = _1.SpiritBase;
			}
			if (_1.CriticalRateBase != 0)
			{
				CriticalRateBase = _1.CriticalRateBase;
			}
			if (_1.HpMax != 0)
			{
				HpMax = _1.HpMax;
			}
			if (_1.PhysicDefend != 0)
			{
				PhysicDefend = _1.PhysicDefend;
			}
			if (_1.MagicDefend != 0)
			{
				MagicDefend = _1.MagicDefend;
			}
			if (_1.Attack != 0)
			{
				Attack = _1.Attack;
			}
			if (_1.Spirit != 0)
			{
				Spirit = _1.Spirit;
			}
			if (_1.CriticalRate != 0)
			{
				CriticalRate = _1.CriticalRate;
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
				HpMaxBase = _1.ReadInt32();
				break;
			case 16u:
				PhysicDefendBase = _1.ReadInt32();
				break;
			case 24u:
				MagicDefendBase = _1.ReadInt32();
				break;
			case 32u:
				AttackBase = _1.ReadInt32();
				break;
			case 40u:
				SpiritBase = _1.ReadInt32();
				break;
			case 48u:
				CriticalRateBase = _1.ReadInt32();
				break;
			case 56u:
				HpMax = _1.ReadInt32();
				break;
			case 64u:
				PhysicDefend = _1.ReadInt32();
				break;
			case 72u:
				MagicDefend = _1.ReadInt32();
				break;
			case 80u:
				Attack = _1.ReadInt32();
				break;
			case 88u:
				Spirit = _1.ReadInt32();
				break;
			case 96u:
				CriticalRate = _1.ReadInt32();
				break;
			}
		}
	}
}
