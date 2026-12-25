using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ArrangeInfo : IMessage<ArrangeInfo>, IMessage, IEquatable<ArrangeInfo>, IDeepCloneable<ArrangeInfo>
{
	private static readonly MessageParser<ArrangeInfo> _parser = new MessageParser<ArrangeInfo>(() => new ArrangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int ArrangeTypeFieldNumber = 1;

	private TearlessGateEventArrangeType ArrangeType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<ArrangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TearlessGateEventArrangeType ArrangeType
	{
		get
		{
			return ArrangeType_;
		}
		set
		{
			ArrangeType_ = value;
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
	public ArrangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ArrangeInfo(ArrangeInfo p1)
		: this()
	{
		ArrangeType_ = p1.ArrangeType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArrangeInfo Clone()
	{
		return new ArrangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArrangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArrangeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ArrangeType != p1.ArrangeType)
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
		if (ArrangeType != TearlessGateEventArrangeType.TearlessGateEventArrangeType_None)
		{
			num ^= ArrangeType.GetHashCode();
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
		if (ArrangeType != TearlessGateEventArrangeType.TearlessGateEventArrangeType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)ArrangeType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(24);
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
		if (ArrangeType != TearlessGateEventArrangeType.TearlessGateEventArrangeType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ArrangeType);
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
	public void MergeFrom(ArrangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ArrangeType != TearlessGateEventArrangeType.TearlessGateEventArrangeType_None)
			{
				ArrangeType = p1.ArrangeType;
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
				ArrangeType_ = (TearlessGateEventArrangeType)p1.ReadEnum();
				break;
			case 16u:
				P1 = p1.ReadInt32();
				break;
			case 24u:
				P2 = p1.ReadInt32();
				break;
			}
		}
	}
}
