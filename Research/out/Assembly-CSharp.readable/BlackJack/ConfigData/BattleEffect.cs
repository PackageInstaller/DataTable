using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleEffect : IMessage<BattleEffect>, IMessage, IEquatable<BattleEffect>, IDeepCloneable<BattleEffect>
{
	private static readonly MessageParser<BattleEffect> _parser = new MessageParser<BattleEffect>(() => new BattleEffect());

	private UnknownFieldSet _unknownFields;

	public const int EffectTypeFieldNumber = 1;

	private TalismanBattleEffectType EffectType_;

	public const int TargetTypeFieldNumber = 2;

	private int TargetType_;

	public const int P1FieldNumber = 3;

	private int P1_;

	public const int P2FieldNumber = 4;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleEffect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TalismanBattleEffectType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetType
	{
		get
		{
			return TargetType_;
		}
		set
		{
			TargetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleEffect()
	{
	}

	[DebuggerNonUserCode]
	public BattleEffect(BattleEffect p1)
		: this()
	{
		EffectType_ = p1.EffectType_;
		TargetType_ = p1.TargetType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleEffect Clone()
	{
		return new BattleEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleEffect p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EffectType != p1.EffectType)
		{
			return false;
		}
		if (TargetType != p1.TargetType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EffectType != TalismanBattleEffectType.TalismanBattleEffectType_Unknow)
		{
			num ^= EffectType.GetHashCode();
		}
		if (TargetType != 0)
		{
			num ^= TargetType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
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
		if (EffectType != TalismanBattleEffectType.TalismanBattleEffectType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)EffectType);
		}
		if (TargetType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TargetType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P2);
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
		if (EffectType != TalismanBattleEffectType.TalismanBattleEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (TargetType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleEffect p1)
	{
		if (p1 != null)
		{
			if (p1.EffectType != TalismanBattleEffectType.TalismanBattleEffectType_Unknow)
			{
				EffectType = p1.EffectType;
			}
			if (p1.TargetType != 0)
			{
				TargetType = p1.TargetType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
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
			case 8u:
				EffectType_ = (TalismanBattleEffectType)p1.ReadEnum();
				break;
			case 16u:
				TargetType = p1.ReadInt32();
				break;
			case 24u:
				P1 = p1.ReadInt32();
				break;
			case 32u:
				P2 = p1.ReadInt32();
				break;
			}
		}
	}
}
