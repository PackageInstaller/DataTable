using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDunHuangPaintColorRGBInfo : IMessage<ProDunHuangPaintColorRGBInfo>, IMessage, IEquatable<ProDunHuangPaintColorRGBInfo>, IDeepCloneable<ProDunHuangPaintColorRGBInfo>
{
	private static readonly MessageParser<ProDunHuangPaintColorRGBInfo> _parser = new MessageParser<ProDunHuangPaintColorRGBInfo>(() => new ProDunHuangPaintColorRGBInfo());

	private UnknownFieldSet _unknownFields;

	public const int P1FieldNumber = 1;

	private int P1_;

	public const int P2FieldNumber = 2;

	private int P2_;

	public const int P3FieldNumber = 3;

	private int P3_;

	public const int P4FieldNumber = 4;

	private int P4_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDunHuangPaintColorRGBInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int P4
	{
		get
		{
			return P4_;
		}
		set
		{
			P4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDunHuangPaintColorRGBInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDunHuangPaintColorRGBInfo(ProDunHuangPaintColorRGBInfo p1)
		: this()
	{
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		P4_ = p1.P4_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDunHuangPaintColorRGBInfo Clone()
	{
		return new ProDunHuangPaintColorRGBInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDunHuangPaintColorRGBInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDunHuangPaintColorRGBInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (P4 != p1.P4)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (P4 != 0)
		{
			num ^= P4.GetHashCode();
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
		if (P1 != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(P4);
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
		if (P4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P4);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDunHuangPaintColorRGBInfo p1)
	{
		if (p1 != null)
		{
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
			if (p1.P4 != 0)
			{
				P4 = p1.P4;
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
				P1 = p1.ReadInt32();
				break;
			case 16u:
				P2 = p1.ReadInt32();
				break;
			case 24u:
				P3 = p1.ReadInt32();
				break;
			case 32u:
				P4 = p1.ReadInt32();
				break;
			}
		}
	}
}
