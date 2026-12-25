using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFormatStringParamInfo : IMessage<ProFormatStringParamInfo>, IMessage, IEquatable<ProFormatStringParamInfo>, IDeepCloneable<ProFormatStringParamInfo>
{
	private static readonly MessageParser<ProFormatStringParamInfo> _parser = new MessageParser<ProFormatStringParamInfo>(() => new ProFormatStringParamInfo());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int P1FieldNumber = 2;

	private string P1_ = "";

	public const int P2FieldNumber = 3;

	private string P2_ = "";

	public const int P3FieldNumber = 4;

	private string P3_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProFormatStringParamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(84);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProFormatStringParamInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFormatStringParamInfo(ProFormatStringParamInfo p1)
		: this()
	{
		Index_ = p1.Index_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFormatStringParamInfo Clone()
	{
		return new ProFormatStringParamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFormatStringParamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFormatStringParamInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (P1.Length != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2.Length != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3.Length != 0)
		{
			num ^= P3.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (P1.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(P1);
		}
		if (P2.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(P2);
		}
		if (P3.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(P3);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (P1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(P1);
		}
		if (P2.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(P2);
		}
		if (P3.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(P3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFormatStringParamInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.P1.Length != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2.Length != 0)
			{
				P2 = p1.P2;
			}
			if (p1.P3.Length != 0)
			{
				P3 = p1.P3;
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
				Index = p1.ReadInt32();
				break;
			case 18u:
				P1 = p1.ReadString();
				break;
			case 26u:
				P2 = p1.ReadString();
				break;
			case 34u:
				P3 = p1.ReadString();
				break;
			}
		}
	}
}
