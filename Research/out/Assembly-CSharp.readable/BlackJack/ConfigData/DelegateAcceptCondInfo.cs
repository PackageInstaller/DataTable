using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DelegateAcceptCondInfo : IMessage<DelegateAcceptCondInfo>, IMessage, IEquatable<DelegateAcceptCondInfo>, IDeepCloneable<DelegateAcceptCondInfo>
{
	private static readonly MessageParser<DelegateAcceptCondInfo> _parser = new MessageParser<DelegateAcceptCondInfo>(() => new DelegateAcceptCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private DelegateCondType Type_;

	public const int CountFieldNumber = 2;

	private int Count_;

	public const int P1FieldNumber = 3;

	private int P1_;

	public const int P2FieldNumber = 4;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<DelegateAcceptCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(77);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public DelegateCondType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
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
	public DelegateAcceptCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public DelegateAcceptCondInfo(DelegateAcceptCondInfo p1)
		: this()
	{
		Type_ = p1.Type_;
		Count_ = p1.Count_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DelegateAcceptCondInfo Clone()
	{
		return new DelegateAcceptCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DelegateAcceptCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(DelegateAcceptCondInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (Count != p1.Count)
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
		if (Type != DelegateCondType.DelegateCondType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (Type != DelegateCondType.DelegateCondType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Type);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Count);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(32);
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
		if (Type != DelegateCondType.DelegateCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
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
	public void MergeFrom(DelegateAcceptCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Type != DelegateCondType.DelegateCondType_None)
			{
				Type = p1.Type;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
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
				Type_ = (DelegateCondType)p1.ReadEnum();
				break;
			case 16u:
				Count = p1.ReadInt32();
				break;
			case 24u:
				P1 = p1.ReadInt32();
				break;
			case 32u:
				P2 = p1.ReadInt32();
				break;
			}
		}
	}
}
