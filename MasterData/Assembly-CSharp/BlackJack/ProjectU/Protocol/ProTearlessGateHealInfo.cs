using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateHealInfo : IMessage<ProTearlessGateHealInfo>, IMessage, IEquatable<ProTearlessGateHealInfo>, IDeepCloneable<ProTearlessGateHealInfo>
{
	private static readonly MessageParser<ProTearlessGateHealInfo> _parser = new MessageParser<ProTearlessGateHealInfo>(() => new ProTearlessGateHealInfo());

	private UnknownFieldSet _unknownFields;

	public const int SrcGridFieldNumber = 1;

	private ProGrid2D SrcGrid_;

	public const int DestGridFieldNumber = 2;

	private ProGrid2D DestGrid_;

	public const int HealHpFieldNumber = 3;

	private int HealHp_;

	public const int HealMaxHpFieldNumber = 4;

	private int HealMaxHp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateHealInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGrid2D SrcGrid
	{
		get
		{
			return SrcGrid_;
		}
		set
		{
			SrcGrid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D DestGrid
	{
		get
		{
			return DestGrid_;
		}
		set
		{
			DestGrid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HealHp
	{
		get
		{
			return HealHp_;
		}
		set
		{
			HealHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HealMaxHp
	{
		get
		{
			return HealMaxHp_;
		}
		set
		{
			HealMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealInfo(ProTearlessGateHealInfo p1)
		: this()
	{
		SrcGrid_ = ((p1.SrcGrid_ != null) ? p1.SrcGrid_.Clone() : null);
		DestGrid_ = ((p1.DestGrid_ != null) ? p1.DestGrid_.Clone() : null);
		HealHp_ = p1.HealHp_;
		HealMaxHp_ = p1.HealMaxHp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealInfo Clone()
	{
		return new ProTearlessGateHealInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateHealInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateHealInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SrcGrid, p1.SrcGrid))
		{
			return false;
		}
		if (!object.Equals(DestGrid, p1.DestGrid))
		{
			return false;
		}
		if (HealHp != p1.HealHp)
		{
			return false;
		}
		if (HealMaxHp != p1.HealMaxHp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SrcGrid_ != null)
		{
			num ^= SrcGrid.GetHashCode();
		}
		if (DestGrid_ != null)
		{
			num ^= DestGrid.GetHashCode();
		}
		if (HealHp != 0)
		{
			num ^= HealHp.GetHashCode();
		}
		if (HealMaxHp != 0)
		{
			num ^= HealMaxHp.GetHashCode();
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
		if (SrcGrid_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SrcGrid);
		}
		if (DestGrid_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DestGrid);
		}
		if (HealHp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HealHp);
		}
		if (HealMaxHp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HealMaxHp);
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
		if (SrcGrid_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SrcGrid);
		}
		if (DestGrid_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DestGrid);
		}
		if (HealHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HealHp);
		}
		if (HealMaxHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HealMaxHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateHealInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SrcGrid_ != null)
		{
			if (SrcGrid_ == null)
			{
				SrcGrid_ = new ProGrid2D();
			}
			SrcGrid.MergeFrom(p1.SrcGrid);
		}
		if (p1.DestGrid_ != null)
		{
			if (DestGrid_ == null)
			{
				DestGrid_ = new ProGrid2D();
			}
			DestGrid.MergeFrom(p1.DestGrid);
		}
		if (p1.HealHp != 0)
		{
			HealHp = p1.HealHp;
		}
		if (p1.HealMaxHp != 0)
		{
			HealMaxHp = p1.HealMaxHp;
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
				if (SrcGrid_ == null)
				{
					SrcGrid_ = new ProGrid2D();
				}
				p1.ReadMessage(SrcGrid_);
				break;
			case 18u:
				if (DestGrid_ == null)
				{
					DestGrid_ = new ProGrid2D();
				}
				p1.ReadMessage(DestGrid_);
				break;
			case 24u:
				HealHp = p1.ReadInt32();
				break;
			case 32u:
				HealMaxHp = p1.ReadInt32();
				break;
			}
		}
	}
}
