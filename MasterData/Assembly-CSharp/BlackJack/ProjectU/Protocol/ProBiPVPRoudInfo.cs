using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBiPVPRoudInfo : IMessage<ProBiPVPRoudInfo>, IMessage, IEquatable<ProBiPVPRoudInfo>, IDeepCloneable<ProBiPVPRoudInfo>
{
	private static readonly MessageParser<ProBiPVPRoudInfo> _parser = new MessageParser<ProBiPVPRoudInfo>(() => new ProBiPVPRoudInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int RoundTimeFieldNumber = 2;

	private int RoundTime_;

	public const int RoundHurtFieldNumber = 3;

	private int RoundHurt_;

	public const int RoundDamageFieldNumber = 4;

	private int RoundDamage_;

	public const int AutoFightFieldNumber = 5;

	private bool AutoFight_;

	public const int AutoTimeFieldNumber = 6;

	private int AutoTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBiPVPRoudInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundTime
	{
		get
		{
			return RoundTime_;
		}
		set
		{
			RoundTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundHurt
	{
		get
		{
			return RoundHurt_;
		}
		set
		{
			RoundHurt_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundDamage
	{
		get
		{
			return RoundDamage_;
		}
		set
		{
			RoundDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AutoFight
	{
		get
		{
			return AutoFight_;
		}
		set
		{
			AutoFight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoTime
	{
		get
		{
			return AutoTime_;
		}
		set
		{
			AutoTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBiPVPRoudInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBiPVPRoudInfo(ProBiPVPRoudInfo _1)
		: this()
	{
		Round_ = _1.Round_;
		RoundTime_ = _1.RoundTime_;
		RoundHurt_ = _1.RoundHurt_;
		RoundDamage_ = _1.RoundDamage_;
		AutoFight_ = _1.AutoFight_;
		AutoTime_ = _1.AutoTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBiPVPRoudInfo Clone()
	{
		return new ProBiPVPRoudInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBiPVPRoudInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBiPVPRoudInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (RoundTime != _1.RoundTime)
		{
			return false;
		}
		if (RoundHurt != _1.RoundHurt)
		{
			return false;
		}
		if (RoundDamage != _1.RoundDamage)
		{
			return false;
		}
		if (AutoFight != _1.AutoFight)
		{
			return false;
		}
		if (AutoTime != _1.AutoTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (RoundTime != 0)
		{
			num ^= RoundTime.GetHashCode();
		}
		if (RoundHurt != 0)
		{
			num ^= RoundHurt.GetHashCode();
		}
		if (RoundDamage != 0)
		{
			num ^= RoundDamage.GetHashCode();
		}
		if (AutoFight)
		{
			num ^= AutoFight.GetHashCode();
		}
		if (AutoTime != 0)
		{
			num ^= AutoTime.GetHashCode();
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
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (RoundTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RoundTime);
		}
		if (RoundHurt != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RoundHurt);
		}
		if (RoundDamage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoundDamage);
		}
		if (AutoFight)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(AutoFight);
		}
		if (AutoTime != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AutoTime);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (RoundTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundTime);
		}
		if (RoundHurt != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundHurt);
		}
		if (RoundDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundDamage);
		}
		if (AutoFight)
		{
			num += 2;
		}
		if (AutoTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBiPVPRoudInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.RoundTime != 0)
			{
				RoundTime = _1.RoundTime;
			}
			if (_1.RoundHurt != 0)
			{
				RoundHurt = _1.RoundHurt;
			}
			if (_1.RoundDamage != 0)
			{
				RoundDamage = _1.RoundDamage;
			}
			if (_1.AutoFight)
			{
				AutoFight = _1.AutoFight;
			}
			if (_1.AutoTime != 0)
			{
				AutoTime = _1.AutoTime;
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
				Round = _1.ReadInt32();
				break;
			case 16u:
				RoundTime = _1.ReadInt32();
				break;
			case 24u:
				RoundHurt = _1.ReadInt32();
				break;
			case 32u:
				RoundDamage = _1.ReadInt32();
				break;
			case 40u:
				AutoFight = _1.ReadBool();
				break;
			case 48u:
				AutoTime = _1.ReadInt32();
				break;
			}
		}
	}
}
