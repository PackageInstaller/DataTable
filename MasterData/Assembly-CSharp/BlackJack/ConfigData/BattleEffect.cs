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
	public BattleEffect(BattleEffect _1)
		: this()
	{
		EffectType_ = _1.EffectType_;
		TargetType_ = _1.TargetType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleEffect Clone()
	{
		return new BattleEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleEffect _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (TargetType != _1.TargetType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EffectType != TalismanBattleEffectType.TalismanBattleEffectType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)EffectType);
		}
		if (TargetType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TargetType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P2);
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
	public void MergeFrom(BattleEffect _1)
	{
		if (_1 != null)
		{
			if (_1.EffectType != TalismanBattleEffectType.TalismanBattleEffectType_Unknow)
			{
				EffectType = _1.EffectType;
			}
			if (_1.TargetType != 0)
			{
				TargetType = _1.TargetType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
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
				EffectType_ = (TalismanBattleEffectType)_1.ReadEnum();
				break;
			case 16u:
				TargetType = _1.ReadInt32();
				break;
			case 24u:
				P1 = _1.ReadInt32();
				break;
			case 32u:
				P2 = _1.ReadInt32();
				break;
			}
		}
	}
}
