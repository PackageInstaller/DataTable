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
	public ProTearlessGateDamageViewInfo(ProTearlessGateDamageViewInfo p1)
		: this()
	{
		Damage_ = ((p1.Damage_ != null) ? p1.Damage_.Clone() : null);
		CurrHp_ = p1.CurrHp_;
		MaxHp_ = p1.MaxHp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageViewInfo Clone()
	{
		return new ProTearlessGateDamageViewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateDamageViewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateDamageViewInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Damage, p1.Damage))
		{
			return false;
		}
		if (CurrHp != p1.CurrHp)
		{
			return false;
		}
		if (MaxHp != p1.MaxHp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Damage_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Damage);
		}
		if (CurrHp != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrHp);
		}
		if (MaxHp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaxHp);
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
	public void MergeFrom(ProTearlessGateDamageViewInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Damage_ != null)
		{
			if (Damage_ == null)
			{
				Damage_ = new ProTearlessGateDamageInfo();
			}
			Damage.MergeFrom(p1.Damage);
		}
		if (p1.CurrHp != 0)
		{
			CurrHp = p1.CurrHp;
		}
		if (p1.MaxHp != 0)
		{
			MaxHp = p1.MaxHp;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (Damage_ == null)
				{
					Damage_ = new ProTearlessGateDamageInfo();
				}
				p1.ReadMessage(Damage_);
				break;
			case 16u:
				CurrHp = p1.ReadInt32();
				break;
			case 24u:
				MaxHp = p1.ReadInt32();
				break;
			}
		}
	}
}
