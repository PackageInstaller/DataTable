using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ChasmNodeInfoChasmNodeOpenCond : IMessage<ChasmNodeInfoChasmNodeOpenCond>, IMessage, IEquatable<ChasmNodeInfoChasmNodeOpenCond>, IDeepCloneable<ChasmNodeInfoChasmNodeOpenCond>
{
	private static readonly MessageParser<ChasmNodeInfoChasmNodeOpenCond> _parser = new MessageParser<ChasmNodeInfoChasmNodeOpenCond>(() => new ChasmNodeInfoChasmNodeOpenCond());

	private UnknownFieldSet _unknownFields;

	public const int OpenCondTypeFieldNumber = 1;

	private ChasmNodeOpenCondType OpenCondType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<ChasmNodeInfoChasmNodeOpenCond> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ChasmNodeOpenCondType OpenCondType
	{
		get
		{
			return OpenCondType_;
		}
		set
		{
			OpenCondType_ = value;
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
	public ChasmNodeInfoChasmNodeOpenCond()
	{
	}

	[DebuggerNonUserCode]
	public ChasmNodeInfoChasmNodeOpenCond(ChasmNodeInfoChasmNodeOpenCond p1)
		: this()
	{
		OpenCondType_ = p1.OpenCondType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmNodeInfoChasmNodeOpenCond Clone()
	{
		return new ChasmNodeInfoChasmNodeOpenCond(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChasmNodeInfoChasmNodeOpenCond);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmNodeInfoChasmNodeOpenCond p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OpenCondType != p1.OpenCondType)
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
		if (OpenCondType != ChasmNodeOpenCondType.ChasmNodeOpenCondType_None)
		{
			num ^= OpenCondType.GetHashCode();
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
		if (OpenCondType != ChasmNodeOpenCondType.ChasmNodeOpenCondType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)OpenCondType);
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
		if (OpenCondType != ChasmNodeOpenCondType.ChasmNodeOpenCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OpenCondType);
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
	public void MergeFrom(ChasmNodeInfoChasmNodeOpenCond p1)
	{
		if (p1 != null)
		{
			if (p1.OpenCondType != ChasmNodeOpenCondType.ChasmNodeOpenCondType_None)
			{
				OpenCondType = p1.OpenCondType;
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
				OpenCondType_ = (ChasmNodeOpenCondType)p1.ReadEnum();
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
