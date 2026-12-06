using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LAOBOOBABBO : IMessage<LAOBOOBABBO>, IMessage, IEquatable<LAOBOOBABBO>, IDeepCloneable<LAOBOOBABBO>, IBufferMessage
{
	private static readonly MessageParser<LAOBOOBABBO> MMNJJHHIGGP = new MessageParser<LAOBOOBABBO>(() => new LAOBOOBABBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FHEIMBMAPDH = 1;

	private ulong JJGDKADLOKP;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int ECLKOGFOPII = 3;

	private uint HFKKKJOOMBP;

	public const int MAPEAHIAJJA = 4;

	private uint IPKKHJFPFBP;

	public const int CPGOINEMIKA = 5;

	private uint JIEIBGDPCOP;

	public const int CBDEKADMCNC = 6;

	private uint OLDMMCONNNL;

	public const int EFIJJFCLJEC = 10;

	private uint AINMMMLJGLD;

	public const int MMPCKMLGDIM = 7;

	private uint OOBOALPJFJL;

	public const int PEOPDMMIBAK = 8;

	private uint LNPLFMEMKML;

	public const int GMDKECAOKOC = 9;

	private uint CNGKBBODJBJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LAOBOOBABBO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(111);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong CPFKPDNBBLD
	{
		get
		{
			return JJGDKADLOKP;
		}
		set
		{
			JJGDKADLOKP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AEFIIPDKADC
	{
		get
		{
			return IPKKHJFPFBP;
		}
		set
		{
			IPKKHJFPFBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GOMFAKPNGDD
	{
		get
		{
			return JIEIBGDPCOP;
		}
		set
		{
			JIEIBGDPCOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DIDGLFNFJAF
	{
		get
		{
			return OLDMMCONNNL;
		}
		set
		{
			OLDMMCONNNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHACDONBPLL
	{
		get
		{
			return AINMMMLJGLD;
		}
		set
		{
			AINMMMLJGLD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HPHOFOJHEGL
	{
		get
		{
			return OOBOALPJFJL;
		}
		set
		{
			OOBOALPJFJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PPDGKAJHJJA
	{
		get
		{
			return LNPLFMEMKML;
		}
		set
		{
			LNPLFMEMKML = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LFJCBGAHFPD
	{
		get
		{
			return CNGKBBODJBJ;
		}
		set
		{
			CNGKBBODJBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CPFKPDNBBLD != 0L)
		{
			num ^= CPFKPDNBBLD.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (AEFIIPDKADC != 0)
		{
			num ^= AEFIIPDKADC.GetHashCode();
		}
		if (GOMFAKPNGDD != 0)
		{
			num ^= GOMFAKPNGDD.GetHashCode();
		}
		if (DIDGLFNFJAF != 0)
		{
			num ^= DIDGLFNFJAF.GetHashCode();
		}
		if (JHACDONBPLL != 0)
		{
			num ^= JHACDONBPLL.GetHashCode();
		}
		if (HPHOFOJHEGL != 0)
		{
			num ^= HPHOFOJHEGL.GetHashCode();
		}
		if (PPDGKAJHJJA != 0)
		{
			num ^= PPDGKAJHJJA.GetHashCode();
		}
		if (LFJCBGAHFPD != 0)
		{
			num ^= LFJCBGAHFPD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LAOBOOBABBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CPFKPDNBBLD != FAGMGGJEEDO.CPFKPDNBBLD)
		{
			return false;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (AEFIIPDKADC != FAGMGGJEEDO.AEFIIPDKADC)
		{
			return false;
		}
		if (GOMFAKPNGDD != FAGMGGJEEDO.GOMFAKPNGDD)
		{
			return false;
		}
		if (DIDGLFNFJAF != FAGMGGJEEDO.DIDGLFNFJAF)
		{
			return false;
		}
		if (JHACDONBPLL != FAGMGGJEEDO.JHACDONBPLL)
		{
			return false;
		}
		if (HPHOFOJHEGL != FAGMGGJEEDO.HPHOFOJHEGL)
		{
			return false;
		}
		if (PPDGKAJHJJA != FAGMGGJEEDO.PPDGKAJHJJA)
		{
			return false;
		}
		if (LFJCBGAHFPD != FAGMGGJEEDO.LFJCBGAHFPD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LAOBOOBABBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CPFKPDNBBLD != 0L)
			{
				CPFKPDNBBLD = FAGMGGJEEDO.CPFKPDNBBLD;
			}
			if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
			{
				MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.AEFIIPDKADC != 0)
			{
				AEFIIPDKADC = FAGMGGJEEDO.AEFIIPDKADC;
			}
			if (FAGMGGJEEDO.GOMFAKPNGDD != 0)
			{
				GOMFAKPNGDD = FAGMGGJEEDO.GOMFAKPNGDD;
			}
			if (FAGMGGJEEDO.DIDGLFNFJAF != 0)
			{
				DIDGLFNFJAF = FAGMGGJEEDO.DIDGLFNFJAF;
			}
			if (FAGMGGJEEDO.JHACDONBPLL != 0)
			{
				JHACDONBPLL = FAGMGGJEEDO.JHACDONBPLL;
			}
			if (FAGMGGJEEDO.HPHOFOJHEGL != 0)
			{
				HPHOFOJHEGL = FAGMGGJEEDO.HPHOFOJHEGL;
			}
			if (FAGMGGJEEDO.PPDGKAJHJJA != 0)
			{
				PPDGKAJHJJA = FAGMGGJEEDO.PPDGKAJHJJA;
			}
			if (FAGMGGJEEDO.LFJCBGAHFPD != 0)
			{
				LFJCBGAHFPD = FAGMGGJEEDO.LFJCBGAHFPD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAOBOOBABBO Clone()
	{
		return new LAOBOOBABBO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAOBOOBABBO(LAOBOOBABBO FAGMGGJEEDO)
		: this()
	{
		JJGDKADLOKP = FAGMGGJEEDO.JJGDKADLOKP;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		IPKKHJFPFBP = FAGMGGJEEDO.IPKKHJFPFBP;
		JIEIBGDPCOP = FAGMGGJEEDO.JIEIBGDPCOP;
		OLDMMCONNNL = FAGMGGJEEDO.OLDMMCONNNL;
		AINMMMLJGLD = FAGMGGJEEDO.AINMMMLJGLD;
		OOBOALPJFJL = FAGMGGJEEDO.OOBOALPJFJL;
		LNPLFMEMKML = FAGMGGJEEDO.LNPLFMEMKML;
		CNGKBBODJBJ = FAGMGGJEEDO.CNGKBBODJBJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				CPFKPDNBBLD = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AEFIIPDKADC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GOMFAKPNGDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DIDGLFNFJAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HPHOFOJHEGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PPDGKAJHJJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LFJCBGAHFPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JHACDONBPLL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CPFKPDNBBLD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(CPFKPDNBBLD);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (AEFIIPDKADC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEFIIPDKADC);
		}
		if (GOMFAKPNGDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOMFAKPNGDD);
		}
		if (DIDGLFNFJAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIDGLFNFJAF);
		}
		if (JHACDONBPLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHACDONBPLL);
		}
		if (HPHOFOJHEGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPHOFOJHEGL);
		}
		if (PPDGKAJHJJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPDGKAJHJJA);
		}
		if (LFJCBGAHFPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFJCBGAHFPD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAOBOOBABBO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CPFKPDNBBLD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(CPFKPDNBBLD);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (AEFIIPDKADC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AEFIIPDKADC);
		}
		if (GOMFAKPNGDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GOMFAKPNGDD);
		}
		if (DIDGLFNFJAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DIDGLFNFJAF);
		}
		if (HPHOFOJHEGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HPHOFOJHEGL);
		}
		if (PPDGKAJHJJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PPDGKAJHJJA);
		}
		if (LFJCBGAHFPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LFJCBGAHFPD);
		}
		if (JHACDONBPLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JHACDONBPLL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAOBOOBABBO()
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
}
