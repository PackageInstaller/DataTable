using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class DNKOOOIBIEM : IMessage<DNKOOOIBIEM>, IMessage, IEquatable<DNKOOOIBIEM>, IDeepCloneable<DNKOOOIBIEM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DNKOOOIBIEM> MMNJJHHIGGP = new MessageParser<DNKOOOIBIEM>(() => new DNKOOOIBIEM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB ENGLNJNNAOJ;

	public const int HOKNFLKLABA = 2;

	private uint CDOOENILAEC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DNKOOOIBIEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(36);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IPHIFCGCLKC
	{
		get
		{
			return CDOOENILAEC;
		}
		set
		{
			CDOOENILAEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				OFCHBADIANN = (MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				IPHIFCGCLKC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DNKOOOIBIEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.IPHIFCGCLKC != 0)
			{
				IPHIFCGCLKC = FAGMGGJEEDO.IPHIFCGCLKC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11929u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (IPHIFCGCLKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPHIFCGCLKC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNKOOOIBIEM Clone()
	{
		return new DNKOOOIBIEM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (IPHIFCGCLKC != 0)
		{
			num ^= IPHIFCGCLKC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNKOOOIBIEM(DNKOOOIBIEM FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CDOOENILAEC = FAGMGGJEEDO.CDOOENILAEC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNKOOOIBIEM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DNKOOOIBIEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (IPHIFCGCLKC != FAGMGGJEEDO.IPHIFCGCLKC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNKOOOIBIEM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (IPHIFCGCLKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPHIFCGCLKC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
