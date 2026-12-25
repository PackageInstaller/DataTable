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
	public ConfigDataFaBaoPropertyVal(ConfigDataFaBaoPropertyVal p1)
		: this()
	{
		ID_ = p1.ID_;
		HpMaxValue_ = p1.HpMaxValue_;
		AttackValue_ = p1.AttackValue_;
		SpiritValue_ = p1.SpiritValue_;
		PhysicDefendValue_ = p1.PhysicDefendValue_;
		MagicDefendValue_ = p1.MagicDefendValue_;
		CriticalRateValue_ = p1.CriticalRateValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoPropertyVal Clone()
	{
		return new ConfigDataFaBaoPropertyVal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoPropertyVal);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoPropertyVal p1)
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
		if (HpMaxValue != p1.HpMaxValue)
		{
			return false;
		}
		if (AttackValue != p1.AttackValue)
		{
			return false;
		}
		if (SpiritValue != p1.SpiritValue)
		{
			return false;
		}
		if (PhysicDefendValue != p1.PhysicDefendValue)
		{
			return false;
		}
		if (MagicDefendValue != p1.MagicDefendValue)
		{
			return false;
		}
		if (CriticalRateValue != p1.CriticalRateValue)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (HpMaxValue != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HpMaxValue);
		}
		if (AttackValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AttackValue);
		}
		if (SpiritValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SpiritValue);
		}
		if (PhysicDefendValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PhysicDefendValue);
		}
		if (MagicDefendValue != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MagicDefendValue);
		}
		if (CriticalRateValue != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CriticalRateValue);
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
	public void MergeFrom(ConfigDataFaBaoPropertyVal p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.HpMaxValue != 0)
			{
				HpMaxValue = p1.HpMaxValue;
			}
			if (p1.AttackValue != 0)
			{
				AttackValue = p1.AttackValue;
			}
			if (p1.SpiritValue != 0)
			{
				SpiritValue = p1.SpiritValue;
			}
			if (p1.PhysicDefendValue != 0)
			{
				PhysicDefendValue = p1.PhysicDefendValue;
			}
			if (p1.MagicDefendValue != 0)
			{
				MagicDefendValue = p1.MagicDefendValue;
			}
			if (p1.CriticalRateValue != 0)
			{
				CriticalRateValue = p1.CriticalRateValue;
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
				HpMaxValue = p1.ReadInt32();
				break;
			case 32u:
				AttackValue = p1.ReadInt32();
				break;
			case 40u:
				SpiritValue = p1.ReadInt32();
				break;
			case 48u:
				PhysicDefendValue = p1.ReadInt32();
				break;
			case 56u:
				MagicDefendValue = p1.ReadInt32();
				break;
			case 64u:
				CriticalRateValue = p1.ReadInt32();
				break;
			}
		}
	}
}
