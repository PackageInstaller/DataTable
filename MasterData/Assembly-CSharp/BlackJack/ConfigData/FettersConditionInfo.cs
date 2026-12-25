using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class FettersConditionInfo : IMessage<FettersConditionInfo>, IMessage, IEquatable<FettersConditionInfo>, IDeepCloneable<FettersConditionInfo>
{
	private static readonly MessageParser<FettersConditionInfo> _parser = new MessageParser<FettersConditionInfo>(() => new FettersConditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int ConditionTypeFieldNumber = 1;

	private FettersConditionType ConditionType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	public const int P3FieldNumber = 4;

	private int P3_;

	public const int PropertyGroupIdFieldNumber = 5;

	private int PropertyGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<FettersConditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(99);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public FettersConditionType ConditionType
	{
		get
		{
			return ConditionType_;
		}
		set
		{
			ConditionType_ = value;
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
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PropertyGroupId
	{
		get
		{
			return PropertyGroupId_;
		}
		set
		{
			PropertyGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FettersConditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public FettersConditionInfo(FettersConditionInfo p1)
		: this()
	{
		ConditionType_ = p1.ConditionType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		PropertyGroupId_ = p1.PropertyGroupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FettersConditionInfo Clone()
	{
		return new FettersConditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FettersConditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FettersConditionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ConditionType != p1.ConditionType)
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
		if (P3 != p1.P3)
		{
			return false;
		}
		if (PropertyGroupId != p1.PropertyGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConditionType != FettersConditionType.FettersConditionType_Unknow)
		{
			num ^= ConditionType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
		}
		if (PropertyGroupId != 0)
		{
			num ^= PropertyGroupId.GetHashCode();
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
		if (ConditionType != FettersConditionType.FettersConditionType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)ConditionType);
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
		if (P3 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P3);
		}
		if (PropertyGroupId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PropertyGroupId);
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
		if (ConditionType != FettersConditionType.FettersConditionType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ConditionType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (PropertyGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FettersConditionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ConditionType != FettersConditionType.FettersConditionType_Unknow)
			{
				ConditionType = p1.ConditionType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
			}
			if (p1.P3 != 0)
			{
				P3 = p1.P3;
			}
			if (p1.PropertyGroupId != 0)
			{
				PropertyGroupId = p1.PropertyGroupId;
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
				ConditionType_ = (FettersConditionType)p1.ReadEnum();
				break;
			case 16u:
				P1 = p1.ReadInt32();
				break;
			case 24u:
				P2 = p1.ReadInt32();
				break;
			case 32u:
				P3 = p1.ReadInt32();
				break;
			case 40u:
				PropertyGroupId = p1.ReadInt32();
				break;
			}
		}
	}
}
