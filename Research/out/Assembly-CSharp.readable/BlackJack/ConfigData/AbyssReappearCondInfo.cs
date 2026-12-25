using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class AbyssReappearCondInfo : IMessage<AbyssReappearCondInfo>, IMessage, IEquatable<AbyssReappearCondInfo>, IDeepCloneable<AbyssReappearCondInfo>
{
	private static readonly MessageParser<AbyssReappearCondInfo> _parser = new MessageParser<AbyssReappearCondInfo>(() => new AbyssReappearCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int CondTypeFieldNumber = 1;

	private AbyssReappearConditionType CondType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<AbyssReappearCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public AbyssReappearConditionType CondType
	{
		get
		{
			return CondType_;
		}
		set
		{
			CondType_ = value;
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
	public AbyssReappearCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public AbyssReappearCondInfo(AbyssReappearCondInfo p1)
		: this()
	{
		CondType_ = p1.CondType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearCondInfo Clone()
	{
		return new AbyssReappearCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbyssReappearCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearCondInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CondType != p1.CondType)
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
		if (CondType != AbyssReappearConditionType.AbyssReappearConditionType_None)
		{
			num ^= CondType.GetHashCode();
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
		if (CondType != AbyssReappearConditionType.AbyssReappearConditionType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)CondType);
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
		if (CondType != AbyssReappearConditionType.AbyssReappearConditionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CondType);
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
	public void MergeFrom(AbyssReappearCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CondType != AbyssReappearConditionType.AbyssReappearConditionType_None)
			{
				CondType = p1.CondType;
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
				CondType_ = (AbyssReappearConditionType)p1.ReadEnum();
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
