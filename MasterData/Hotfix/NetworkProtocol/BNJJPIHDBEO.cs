using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BNJJPIHDBEO : IMessage<BNJJPIHDBEO>, IMessage, IEquatable<BNJJPIHDBEO>, IDeepCloneable<BNJJPIHDBEO>, IBufferMessage
{
	private static readonly MessageParser<BNJJPIHDBEO> MMNJJHHIGGP = new MessageParser<BNJJPIHDBEO>(() => new BNJJPIHDBEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int DJHDIALNAEM = 2;

	private long BEGLCPCLILA;

	public const int LNDACDHPAAE = 4;

	private uint IOFKCNKKPFJ;

	public const int GLEOOOJOBAC = 5;

	private bool NPFGEANNOMK;

	public const int GLBOGGCDILO = 6;

	private long MOOBHGLBJHP;

	public const int IIGBGGDPBIM = 7;

	private bool ONFKHHBIANK;

	public const int DIOBNGDBKEJ = 8;

	private uint MBPBLNNGLMC;

	public const int IDJFJDHPOGK = 9;

	private bool BLJKHKKHICB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BNJJPIHDBEO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KIEHGFOFOCH
	{
		get
		{
			return BEGLCPCLILA;
		}
		set
		{
			BEGLCPCLILA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJGHMKPGLCE
	{
		get
		{
			return IOFKCNKKPFJ;
		}
		set
		{
			IOFKCNKKPFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JKFANHOBEHJ
	{
		get
		{
			return NPFGEANNOMK;
		}
		set
		{
			NPFGEANNOMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HGJEANCIOHF
	{
		get
		{
			return MOOBHGLBJHP;
		}
		set
		{
			MOOBHGLBJHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MOHBOENLPKG
	{
		get
		{
			return ONFKHHBIANK;
		}
		set
		{
			ONFKHHBIANK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IDCJKABNDIA
	{
		get
		{
			return MBPBLNNGLMC;
		}
		set
		{
			MBPBLNNGLMC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KGGDKHLEECA
	{
		get
		{
			return BLJKHKKHICB;
		}
		set
		{
			BLJKHKKHICB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (KIEHGFOFOCH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KIEHGFOFOCH);
		}
		if (KJGHMKPGLCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJGHMKPGLCE);
		}
		if (JKFANHOBEHJ)
		{
			num += 2;
		}
		if (HGJEANCIOHF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HGJEANCIOHF);
		}
		if (MOHBOENLPKG)
		{
			num += 2;
		}
		if (IDCJKABNDIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCJKABNDIA);
		}
		if (KGGDKHLEECA)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (KIEHGFOFOCH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(KIEHGFOFOCH);
		}
		if (KJGHMKPGLCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KJGHMKPGLCE);
		}
		if (JKFANHOBEHJ)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(JKFANHOBEHJ);
		}
		if (HGJEANCIOHF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(HGJEANCIOHF);
		}
		if (MOHBOENLPKG)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(MOHBOENLPKG);
		}
		if (IDCJKABNDIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDCJKABNDIA);
		}
		if (KGGDKHLEECA)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(KGGDKHLEECA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public BNJJPIHDBEO Clone()
	{
		return new BNJJPIHDBEO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNJJPIHDBEO(BNJJPIHDBEO FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		BEGLCPCLILA = FAGMGGJEEDO.BEGLCPCLILA;
		IOFKCNKKPFJ = FAGMGGJEEDO.IOFKCNKKPFJ;
		NPFGEANNOMK = FAGMGGJEEDO.NPFGEANNOMK;
		MOOBHGLBJHP = FAGMGGJEEDO.MOOBHGLBJHP;
		ONFKHHBIANK = FAGMGGJEEDO.ONFKHHBIANK;
		MBPBLNNGLMC = FAGMGGJEEDO.MBPBLNNGLMC;
		BLJKHKKHICB = FAGMGGJEEDO.BLJKHKKHICB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (KIEHGFOFOCH != 0L)
		{
			num ^= KIEHGFOFOCH.GetHashCode();
		}
		if (KJGHMKPGLCE != 0)
		{
			num ^= KJGHMKPGLCE.GetHashCode();
		}
		if (JKFANHOBEHJ)
		{
			num ^= JKFANHOBEHJ.GetHashCode();
		}
		if (HGJEANCIOHF != 0L)
		{
			num ^= HGJEANCIOHF.GetHashCode();
		}
		if (MOHBOENLPKG)
		{
			num ^= MOHBOENLPKG.GetHashCode();
		}
		if (IDCJKABNDIA != 0)
		{
			num ^= IDCJKABNDIA.GetHashCode();
		}
		if (KGGDKHLEECA)
		{
			num ^= KGGDKHLEECA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BNJJPIHDBEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.KIEHGFOFOCH != 0L)
			{
				KIEHGFOFOCH = FAGMGGJEEDO.KIEHGFOFOCH;
			}
			if (FAGMGGJEEDO.KJGHMKPGLCE != 0)
			{
				KJGHMKPGLCE = FAGMGGJEEDO.KJGHMKPGLCE;
			}
			if (FAGMGGJEEDO.JKFANHOBEHJ)
			{
				JKFANHOBEHJ = FAGMGGJEEDO.JKFANHOBEHJ;
			}
			if (FAGMGGJEEDO.HGJEANCIOHF != 0L)
			{
				HGJEANCIOHF = FAGMGGJEEDO.HGJEANCIOHF;
			}
			if (FAGMGGJEEDO.MOHBOENLPKG)
			{
				MOHBOENLPKG = FAGMGGJEEDO.MOHBOENLPKG;
			}
			if (FAGMGGJEEDO.IDCJKABNDIA != 0)
			{
				IDCJKABNDIA = FAGMGGJEEDO.IDCJKABNDIA;
			}
			if (FAGMGGJEEDO.KGGDKHLEECA)
			{
				KGGDKHLEECA = FAGMGGJEEDO.KGGDKHLEECA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNJJPIHDBEO()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BNJJPIHDBEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (KIEHGFOFOCH != FAGMGGJEEDO.KIEHGFOFOCH)
		{
			return false;
		}
		if (KJGHMKPGLCE != FAGMGGJEEDO.KJGHMKPGLCE)
		{
			return false;
		}
		if (JKFANHOBEHJ != FAGMGGJEEDO.JKFANHOBEHJ)
		{
			return false;
		}
		if (HGJEANCIOHF != FAGMGGJEEDO.HGJEANCIOHF)
		{
			return false;
		}
		if (MOHBOENLPKG != FAGMGGJEEDO.MOHBOENLPKG)
		{
			return false;
		}
		if (IDCJKABNDIA != FAGMGGJEEDO.IDCJKABNDIA)
		{
			return false;
		}
		if (KGGDKHLEECA != FAGMGGJEEDO.KGGDKHLEECA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KIEHGFOFOCH = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				KJGHMKPGLCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JKFANHOBEHJ = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				HGJEANCIOHF = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				MOHBOENLPKG = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				IDCJKABNDIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KGGDKHLEECA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNJJPIHDBEO);
	}
}
