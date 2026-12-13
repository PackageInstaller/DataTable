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
	public ChasmNodeInfoChasmNodeOpenCond(ChasmNodeInfoChasmNodeOpenCond _1)
		: this()
	{
		OpenCondType_ = _1.OpenCondType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmNodeInfoChasmNodeOpenCond Clone()
	{
		return new ChasmNodeInfoChasmNodeOpenCond(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChasmNodeInfoChasmNodeOpenCond);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmNodeInfoChasmNodeOpenCond _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (OpenCondType != _1.OpenCondType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (OpenCondType != ChasmNodeOpenCondType.ChasmNodeOpenCondType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)OpenCondType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P2);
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
	public void MergeFrom(ChasmNodeInfoChasmNodeOpenCond _1)
	{
		if (_1 != null)
		{
			if (_1.OpenCondType != ChasmNodeOpenCondType.ChasmNodeOpenCondType_None)
			{
				OpenCondType = _1.OpenCondType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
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
				OpenCondType_ = (ChasmNodeOpenCondType)_1.ReadEnum();
				break;
			case 16u:
				P1 = _1.ReadInt32();
				break;
			case 24u:
				P2 = _1.ReadInt32();
				break;
			}
		}
	}
}
