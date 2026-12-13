using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateHealViewInfo : IMessage<ProTearlessGateHealViewInfo>, IMessage, IEquatable<ProTearlessGateHealViewInfo>, IDeepCloneable<ProTearlessGateHealViewInfo>
{
	private static readonly MessageParser<ProTearlessGateHealViewInfo> _parser = new MessageParser<ProTearlessGateHealViewInfo>(() => new ProTearlessGateHealViewInfo());

	private UnknownFieldSet _unknownFields;

	public const int HealInfoFieldNumber = 1;

	private ProTearlessGateHealInfo HealInfo_;

	public const int HpFieldNumber = 2;

	private int Hp_;

	public const int MaxHpFieldNumber = 3;

	private int MaxHp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateHealViewInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateHealInfo HealInfo
	{
		get
		{
			return HealInfo_;
		}
		set
		{
			HealInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Hp
	{
		get
		{
			return Hp_;
		}
		set
		{
			Hp_ = value;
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
	public ProTearlessGateHealViewInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealViewInfo(ProTearlessGateHealViewInfo _1)
		: this()
	{
		HealInfo_ = ((_1.HealInfo_ != null) ? _1.HealInfo_.Clone() : null);
		Hp_ = _1.Hp_;
		MaxHp_ = _1.MaxHp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealViewInfo Clone()
	{
		return new ProTearlessGateHealViewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateHealViewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateHealViewInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(HealInfo, _1.HealInfo))
		{
			return false;
		}
		if (Hp != _1.Hp)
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
		if (HealInfo_ != null)
		{
			num ^= HealInfo.GetHashCode();
		}
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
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
		if (HealInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(HealInfo);
		}
		if (Hp != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Hp);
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
		if (HealInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HealInfo);
		}
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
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
	public void MergeFrom(ProTearlessGateHealViewInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.HealInfo_ != null)
		{
			if (HealInfo_ == null)
			{
				HealInfo_ = new ProTearlessGateHealInfo();
			}
			HealInfo.MergeFrom(_1.HealInfo);
		}
		if (_1.Hp != 0)
		{
			Hp = _1.Hp;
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
				if (HealInfo_ == null)
				{
					HealInfo_ = new ProTearlessGateHealInfo();
				}
				_1.ReadMessage(HealInfo_);
				break;
			case 16u:
				Hp = _1.ReadInt32();
				break;
			case 24u:
				MaxHp = _1.ReadInt32();
				break;
			}
		}
	}
}
