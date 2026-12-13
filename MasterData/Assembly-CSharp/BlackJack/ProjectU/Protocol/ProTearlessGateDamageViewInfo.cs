using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateDamageViewInfo : IMessage<ProTearlessGateDamageViewInfo>, IMessage, IEquatable<ProTearlessGateDamageViewInfo>, IDeepCloneable<ProTearlessGateDamageViewInfo>
{
	private static readonly MessageParser<ProTearlessGateDamageViewInfo> _parser = new MessageParser<ProTearlessGateDamageViewInfo>(() => new ProTearlessGateDamageViewInfo());

	private UnknownFieldSet _unknownFields;

	public const int DamageFieldNumber = 1;

	private ProTearlessGateDamageInfo Damage_;

	public const int CurrHpFieldNumber = 2;

	private int CurrHp_;

	public const int MaxHpFieldNumber = 3;

	private int MaxHp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateDamageViewInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateDamageInfo Damage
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
	public int CurrHp
	{
		get
		{
			return CurrHp_;
		}
		set
		{
			CurrHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxHp
	{
		get
		{
			return MaxHp_;
		}
		set
		{
			MaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageViewInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageViewInfo(ProTearlessGateDamageViewInfo _1)
		: this()
	{
		Damage_ = ((_1.Damage_ != null) ? _1.Damage_.Clone() : null);
		CurrHp_ = _1.CurrHp_;
		MaxHp_ = _1.MaxHp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageViewInfo Clone()
	{
		return new ProTearlessGateDamageViewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateDamageViewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateDamageViewInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Damage, _1.Damage))
		{
			return false;
		}
		if (CurrHp != _1.CurrHp)
		{
			return false;
		}
		if (MaxHp != _1.MaxHp)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Damage_ != null)
		{
			num ^= Damage.GetHashCode();
		}
		if (CurrHp != 0)
		{
			num ^= CurrHp.GetHashCode();
		}
		if (MaxHp != 0)
		{
			num ^= MaxHp.GetHashCode();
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
		if (Damage_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Damage);
		}
		if (CurrHp != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurrHp);
		}
		if (MaxHp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaxHp);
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
		if (Damage_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Damage);
		}
		if (CurrHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrHp);
		}
		if (MaxHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateDamageViewInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Damage_ != null)
		{
			if (Damage_ == null)
			{
				Damage_ = new ProTearlessGateDamageInfo();
			}
			Damage.MergeFrom(_1.Damage);
		}
		if (_1.CurrHp != 0)
		{
			CurrHp = _1.CurrHp;
		}
		if (_1.MaxHp != 0)
		{
			MaxHp = _1.MaxHp;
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
			case 10u:
				if (Damage_ == null)
				{
					Damage_ = new ProTearlessGateDamageInfo();
				}
				_1.ReadMessage(Damage_);
				break;
			case 16u:
				CurrHp = _1.ReadInt32();
				break;
			case 24u:
				MaxHp = _1.ReadInt32();
				break;
			}
		}
	}
}
