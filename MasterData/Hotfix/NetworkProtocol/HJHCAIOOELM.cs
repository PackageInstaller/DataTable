using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HJHCAIOOELM : IMessage<HJHCAIOOELM>, IMessage, IEquatable<HJHCAIOOELM>, IDeepCloneable<HJHCAIOOELM>, IBufferMessage
{
	private static readonly MessageParser<HJHCAIOOELM> MMNJJHHIGGP = new MessageParser<HJHCAIOOELM>(() => new HJHCAIOOELM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int DACPKBFJEJK = 4;

	private int BFPKBMJMIMO;

	public const int OHDLDDKACKN = 5;

	private int OHEKKFEFIIN;

	public const int IMCHMKHMCEB = 6;

	private uint PBDDGKAOJMC;

	public const int GLFHMNIEOCC = 7;

	private uint MFHOOOMOACA;

	public const int PJLPICBGLKG = 8;

	private uint EAALGGBGOJG;

	public const int ANLGMNLMLCP = 9;

	private uint DIHKBEPOHCD;

	public const int BGIKCIHCOPD = 10;

	private uint JFIKOFBIAGO;

	public const int GIMCMGBDADO = 14;

	private int NAJGFJAGDGJ;

	public const int HMKMKDIPAHC = 15;

	private uint FHJLHOAAONG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HJHCAIOOELM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHLKBHCPPDH
	{
		get
		{
			return PBDDGKAOJMC;
		}
		set
		{
			PBDDGKAOJMC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KCHNFCKMMAO
	{
		get
		{
			return MFHOOOMOACA;
		}
		set
		{
			MFHOOOMOACA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IAHDOFMAAOF
	{
		get
		{
			return EAALGGBGOJG;
		}
		set
		{
			EAALGGBGOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BEDDBAOHNHP
	{
		get
		{
			return DIHKBEPOHCD;
		}
		set
		{
			DIHKBEPOHCD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PEBACIPDIIG
	{
		get
		{
			return JFIKOFBIAGO;
		}
		set
		{
			JFIKOFBIAGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DCGLOJNEBNN
	{
		get
		{
			return FHJLHOAAONG;
		}
		set
		{
			FHJLHOAAONG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJHCAIOOELM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FHLKBHCPPDH != 0)
		{
			num ^= FHLKBHCPPDH.GetHashCode();
		}
		if (KCHNFCKMMAO != 0)
		{
			num ^= KCHNFCKMMAO.GetHashCode();
		}
		if (IAHDOFMAAOF != 0)
		{
			num ^= IAHDOFMAAOF.GetHashCode();
		}
		if (BEDDBAOHNHP != 0)
		{
			num ^= BEDDBAOHNHP.GetHashCode();
		}
		if (PEBACIPDIIG != 0)
		{
			num ^= PEBACIPDIIG.GetHashCode();
		}
		if (BEILDEGLDFI != 0)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (DCGLOJNEBNN != 0)
		{
			num ^= DCGLOJNEBNN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HJHCAIOOELM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FHLKBHCPPDH != FAGMGGJEEDO.FHLKBHCPPDH)
		{
			return false;
		}
		if (KCHNFCKMMAO != FAGMGGJEEDO.KCHNFCKMMAO)
		{
			return false;
		}
		if (IAHDOFMAAOF != FAGMGGJEEDO.IAHDOFMAAOF)
		{
			return false;
		}
		if (BEDDBAOHNHP != FAGMGGJEEDO.BEDDBAOHNHP)
		{
			return false;
		}
		if (PEBACIPDIIG != FAGMGGJEEDO.PEBACIPDIIG)
		{
			return false;
		}
		if (BEILDEGLDFI != FAGMGGJEEDO.BEILDEGLDFI)
		{
			return false;
		}
		if (DCGLOJNEBNN != FAGMGGJEEDO.DCGLOJNEBNN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HJHCAIOOELM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.FHLKBHCPPDH != 0)
			{
				FHLKBHCPPDH = FAGMGGJEEDO.FHLKBHCPPDH;
			}
			if (FAGMGGJEEDO.KCHNFCKMMAO != 0)
			{
				KCHNFCKMMAO = FAGMGGJEEDO.KCHNFCKMMAO;
			}
			if (FAGMGGJEEDO.IAHDOFMAAOF != 0)
			{
				IAHDOFMAAOF = FAGMGGJEEDO.IAHDOFMAAOF;
			}
			if (FAGMGGJEEDO.BEDDBAOHNHP != 0)
			{
				BEDDBAOHNHP = FAGMGGJEEDO.BEDDBAOHNHP;
			}
			if (FAGMGGJEEDO.PEBACIPDIIG != 0)
			{
				PEBACIPDIIG = FAGMGGJEEDO.PEBACIPDIIG;
			}
			if (FAGMGGJEEDO.BEILDEGLDFI != 0)
			{
				BEILDEGLDFI = FAGMGGJEEDO.BEILDEGLDFI;
			}
			if (FAGMGGJEEDO.DCGLOJNEBNN != 0)
			{
				DCGLOJNEBNN = FAGMGGJEEDO.DCGLOJNEBNN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJHCAIOOELM Clone()
	{
		return new HJHCAIOOELM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJHCAIOOELM()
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JOFKANPGNHN);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KMJFHKHIHJC);
		}
		if (FHLKBHCPPDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHLKBHCPPDH);
		}
		if (KCHNFCKMMAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCHNFCKMMAO);
		}
		if (IAHDOFMAAOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAHDOFMAAOF);
		}
		if (BEDDBAOHNHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEDDBAOHNHP);
		}
		if (PEBACIPDIIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEBACIPDIIG);
		}
		if (BEILDEGLDFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BEILDEGLDFI);
		}
		if (DCGLOJNEBNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCGLOJNEBNN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JOFKANPGNHN = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				FHLKBHCPPDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KCHNFCKMMAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IAHDOFMAAOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BEDDBAOHNHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PEBACIPDIIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				BEILDEGLDFI = NJLELAOLJLP.ReadInt32();
				break;
			case 120u:
				DCGLOJNEBNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JOFKANPGNHN);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KMJFHKHIHJC);
		}
		if (FHLKBHCPPDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FHLKBHCPPDH);
		}
		if (KCHNFCKMMAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KCHNFCKMMAO);
		}
		if (IAHDOFMAAOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IAHDOFMAAOF);
		}
		if (BEDDBAOHNHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BEDDBAOHNHP);
		}
		if (PEBACIPDIIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PEBACIPDIIG);
		}
		if (BEILDEGLDFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt32(BEILDEGLDFI);
		}
		if (DCGLOJNEBNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(DCGLOJNEBNN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJHCAIOOELM(HJHCAIOOELM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		PBDDGKAOJMC = FAGMGGJEEDO.PBDDGKAOJMC;
		MFHOOOMOACA = FAGMGGJEEDO.MFHOOOMOACA;
		EAALGGBGOJG = FAGMGGJEEDO.EAALGGBGOJG;
		DIHKBEPOHCD = FAGMGGJEEDO.DIHKBEPOHCD;
		JFIKOFBIAGO = FAGMGGJEEDO.JFIKOFBIAGO;
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ;
		FHJLHOAAONG = FAGMGGJEEDO.FHJLHOAAONG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
