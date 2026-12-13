using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoPropertyVal : IMessage<ConfigDataFaBaoPropertyVal>, IMessage, IEquatable<ConfigDataFaBaoPropertyVal>, IDeepCloneable<ConfigDataFaBaoPropertyVal>
{
	private static readonly MessageParser<ConfigDataFaBaoPropertyVal> _parser = new MessageParser<ConfigDataFaBaoPropertyVal>(() => new ConfigDataFaBaoPropertyVal());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HpMaxValueFieldNumber = 3;

	private int HpMaxValue_;

	public const int AttackValueFieldNumber = 4;

	private int AttackValue_;

	public const int SpiritValueFieldNumber = 5;

	private int SpiritValue_;

	public const int PhysicDefendValueFieldNumber = 6;

	private int PhysicDefendValue_;

	public const int MagicDefendValueFieldNumber = 7;

	private int MagicDefendValue_;

	public const int CriticalRateValueFieldNumber = 8;

	private int CriticalRateValue_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoPropertyVal> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoPropertyValReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HpMaxValue
	{
		get
		{
			return HpMaxValue_;
		}
		set
		{
			HpMaxValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackValue
	{
		get
		{
			return AttackValue_;
		}
		set
		{
			AttackValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpiritValue
	{
		get
		{
			return SpiritValue_;
		}
		set
		{
			SpiritValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PhysicDefendValue
	{
		get
		{
			return PhysicDefendValue_;
		}
		set
		{
			PhysicDefendValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MagicDefendValue
	{
		get
		{
			return MagicDefendValue_;
		}
		set
		{
			MagicDefendValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CriticalRateValue
	{
		get
		{
			return CriticalRateValue_;
		}
		set
		{
			CriticalRateValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoPropertyVal()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoPropertyVal(ConfigDataFaBaoPropertyVal _1)
		: this()
	{
		ID_ = _1.ID_;
		HpMaxValue_ = _1.HpMaxValue_;
		AttackValue_ = _1.AttackValue_;
		SpiritValue_ = _1.SpiritValue_;
		PhysicDefendValue_ = _1.PhysicDefendValue_;
		MagicDefendValue_ = _1.MagicDefendValue_;
		CriticalRateValue_ = _1.CriticalRateValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoPropertyVal Clone()
	{
		return new ConfigDataFaBaoPropertyVal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoPropertyVal);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoPropertyVal _1)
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
		if (HpMaxValue != _1.HpMaxValue)
		{
			return false;
		}
		if (AttackValue != _1.AttackValue)
		{
			return false;
		}
		if (SpiritValue != _1.SpiritValue)
		{
			return false;
		}
		if (PhysicDefendValue != _1.PhysicDefendValue)
		{
			return false;
		}
		if (MagicDefendValue != _1.MagicDefendValue)
		{
			return false;
		}
		if (CriticalRateValue != _1.CriticalRateValue)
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
		if (HpMaxValue != 0)
		{
			num ^= HpMaxValue.GetHashCode();
		}
		if (AttackValue != 0)
		{
			num ^= AttackValue.GetHashCode();
		}
		if (SpiritValue != 0)
		{
			num ^= SpiritValue.GetHashCode();
		}
		if (PhysicDefendValue != 0)
		{
			num ^= PhysicDefendValue.GetHashCode();
		}
		if (MagicDefendValue != 0)
		{
			num ^= MagicDefendValue.GetHashCode();
		}
		if (CriticalRateValue != 0)
		{
			num ^= CriticalRateValue.GetHashCode();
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
		if (HpMaxValue != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HpMaxValue);
		}
		if (AttackValue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AttackValue);
		}
		if (SpiritValue != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SpiritValue);
		}
		if (PhysicDefendValue != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PhysicDefendValue);
		}
		if (MagicDefendValue != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MagicDefendValue);
		}
		if (CriticalRateValue != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CriticalRateValue);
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
		if (HpMaxValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpMaxValue);
		}
		if (AttackValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackValue);
		}
		if (SpiritValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpiritValue);
		}
		if (PhysicDefendValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhysicDefendValue);
		}
		if (MagicDefendValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MagicDefendValue);
		}
		if (CriticalRateValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CriticalRateValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoPropertyVal _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.HpMaxValue != 0)
			{
				HpMaxValue = _1.HpMaxValue;
			}
			if (_1.AttackValue != 0)
			{
				AttackValue = _1.AttackValue;
			}
			if (_1.SpiritValue != 0)
			{
				SpiritValue = _1.SpiritValue;
			}
			if (_1.PhysicDefendValue != 0)
			{
				PhysicDefendValue = _1.PhysicDefendValue;
			}
			if (_1.MagicDefendValue != 0)
			{
				MagicDefendValue = _1.MagicDefendValue;
			}
			if (_1.CriticalRateValue != 0)
			{
				CriticalRateValue = _1.CriticalRateValue;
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
				HpMaxValue = _1.ReadInt32();
				break;
			case 32u:
				AttackValue = _1.ReadInt32();
				break;
			case 40u:
				SpiritValue = _1.ReadInt32();
				break;
			case 48u:
				PhysicDefendValue = _1.ReadInt32();
				break;
			case 56u:
				MagicDefendValue = _1.ReadInt32();
				break;
			case 64u:
				CriticalRateValue = _1.ReadInt32();
				break;
			}
		}
	}
}
