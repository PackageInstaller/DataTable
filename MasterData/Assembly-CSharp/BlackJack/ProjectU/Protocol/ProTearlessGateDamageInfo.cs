using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateDamageInfo : IMessage<ProTearlessGateDamageInfo>, IMessage, IEquatable<ProTearlessGateDamageInfo>, IDeepCloneable<ProTearlessGateDamageInfo>
{
	private static readonly MessageParser<ProTearlessGateDamageInfo> _parser = new MessageParser<ProTearlessGateDamageInfo>(() => new ProTearlessGateDamageInfo());

	private UnknownFieldSet _unknownFields;

	public const int DamageFieldNumber = 1;

	private int Damage_;

	public const int TargetFieldNumber = 2;

	private ProGrid2D Target_;

	public const int DamageFlagFieldNumber = 3;

	private int DamageFlag_;

	public const int ReduceMaxHpFieldNumber = 4;

	private int ReduceMaxHp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateDamageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ProGrid2D Target
	{
		get
		{
			return Target_;
		}
		set
		{
			Target_ = value;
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
	public int ReduceMaxHp
	{
		get
		{
			return ReduceMaxHp_;
		}
		set
		{
			ReduceMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageInfo(ProTearlessGateDamageInfo _1)
		: this()
	{
		Damage_ = _1.Damage_;
		Target_ = ((_1.Target_ != null) ? _1.Target_.Clone() : null);
		DamageFlag_ = _1.DamageFlag_;
		ReduceMaxHp_ = _1.ReduceMaxHp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageInfo Clone()
	{
		return new ProTearlessGateDamageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateDamageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateDamageInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Damage != _1.Damage)
		{
			return false;
		}
		if (!object.Equals(Target, _1.Target))
		{
			return false;
		}
		if (DamageFlag != _1.DamageFlag)
		{
			return false;
		}
		if (ReduceMaxHp != _1.ReduceMaxHp)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (Target_ != null)
		{
			num ^= Target.GetHashCode();
		}
		if (DamageFlag != 0)
		{
			num ^= DamageFlag.GetHashCode();
		}
		if (ReduceMaxHp != 0)
		{
			num ^= ReduceMaxHp.GetHashCode();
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
		if (Damage != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Damage);
		}
		if (Target_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Target);
		}
		if (DamageFlag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DamageFlag);
		}
		if (ReduceMaxHp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ReduceMaxHp);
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
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (Target_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Target);
		}
		if (DamageFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageFlag);
		}
		if (ReduceMaxHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReduceMaxHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateDamageInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Damage != 0)
		{
			Damage = _1.Damage;
		}
		if (_1.Target_ != null)
		{
			if (Target_ == null)
			{
				Target_ = new ProGrid2D();
			}
			Target.MergeFrom(_1.Target);
		}
		if (_1.DamageFlag != 0)
		{
			DamageFlag = _1.DamageFlag;
		}
		if (_1.ReduceMaxHp != 0)
		{
			ReduceMaxHp = _1.ReduceMaxHp;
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
			case 8u:
				Damage = _1.ReadInt32();
				break;
			case 18u:
				if (Target_ == null)
				{
					Target_ = new ProGrid2D();
				}
				_1.ReadMessage(Target_);
				break;
			case 24u:
				DamageFlag = _1.ReadInt32();
				break;
			case 32u:
				ReduceMaxHp = _1.ReadInt32();
				break;
			}
		}
	}
}
