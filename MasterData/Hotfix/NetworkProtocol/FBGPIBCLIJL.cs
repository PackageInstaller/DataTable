using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FBGPIBCLIJL : IMessage<FBGPIBCLIJL>, IMessage, IEquatable<FBGPIBCLIJL>, IDeepCloneable<FBGPIBCLIJL>, IBufferMessage
{
	private static readonly MessageParser<FBGPIBCLIJL> MMNJJHHIGGP = new MessageParser<FBGPIBCLIJL>(() => new FBGPIBCLIJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PIIHLHMMAEL = 1;

	private long LEOOIOJBEKG;

	public const int EIJCHKPGCIA = 2;

	private long KOOJODLLFHJ;

	public const int LFLELCBEAGC = 3;

	private long CPAJPOGAFCK;

	public const int BDGFMAANMPI = 4;

	private uint HDHGEMMGKEA;

	public const int BHHEJJCBHFG = 5;

	private uint MKKPFMCMNEA;

	public const int MCODACNFDIG = 6;

	private int LODCGGDDDCG;

	public const int EFBKNFIPGIG = 7;

	private int BOJAJKPHLOG;

	public const int DKFILAKCENC = 8;

	private bool PJIDLGOBBKL;

	public const int MMEHLFKHAGF = 9;

	private long OAAFFIOPFHG;

	public const int LLMJCBECOLP = 10;

	private int EMCFGGHMOND;

	public const int CFMOOPEDKDM = 11;

	private uint GJOCMPCPOGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FBGPIBCLIJL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NJKOCBDBFND
	{
		get
		{
			return LEOOIOJBEKG;
		}
		set
		{
			LEOOIOJBEKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OHKADHDDPKK
	{
		get
		{
			return KOOJODLLFHJ;
		}
		set
		{
			KOOJODLLFHJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IBFNBOFGJAB
	{
		get
		{
			return CPAJPOGAFCK;
		}
		set
		{
			CPAJPOGAFCK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NKAHJAECDNP
	{
		get
		{
			return HDHGEMMGKEA;
		}
		set
		{
			HDHGEMMGKEA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NMPDLPHEMLK
	{
		get
		{
			return MKKPFMCMNEA;
		}
		set
		{
			MKKPFMCMNEA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BHPLLLDCHPB
	{
		get
		{
			return LODCGGDDDCG;
		}
		set
		{
			LODCGGDDDCG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FPKACBLONGB
	{
		get
		{
			return BOJAJKPHLOG;
		}
		set
		{
			BOJAJKPHLOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KLAFFHFDPMN
	{
		get
		{
			return PJIDLGOBBKL;
		}
		set
		{
			PJIDLGOBBKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long PHLCGOHMEBK
	{
		get
		{
			return OAAFFIOPFHG;
		}
		set
		{
			OAAFFIOPFHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AANCIBBGIIP
	{
		get
		{
			return GJOCMPCPOGA;
		}
		set
		{
			GJOCMPCPOGA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBGPIBCLIJL(FBGPIBCLIJL FAGMGGJEEDO)
		: this()
	{
		LEOOIOJBEKG = FAGMGGJEEDO.LEOOIOJBEKG;
		KOOJODLLFHJ = FAGMGGJEEDO.KOOJODLLFHJ;
		CPAJPOGAFCK = FAGMGGJEEDO.CPAJPOGAFCK;
		HDHGEMMGKEA = FAGMGGJEEDO.HDHGEMMGKEA;
		MKKPFMCMNEA = FAGMGGJEEDO.MKKPFMCMNEA;
		LODCGGDDDCG = FAGMGGJEEDO.LODCGGDDDCG;
		BOJAJKPHLOG = FAGMGGJEEDO.BOJAJKPHLOG;
		PJIDLGOBBKL = FAGMGGJEEDO.PJIDLGOBBKL;
		OAAFFIOPFHG = FAGMGGJEEDO.OAAFFIOPFHG;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		GJOCMPCPOGA = FAGMGGJEEDO.GJOCMPCPOGA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NJKOCBDBFND != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NJKOCBDBFND);
		}
		if (OHKADHDDPKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OHKADHDDPKK);
		}
		if (IBFNBOFGJAB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IBFNBOFGJAB);
		}
		if (NKAHJAECDNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKAHJAECDNP);
		}
		if (NMPDLPHEMLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMPDLPHEMLK);
		}
		if (BHPLLLDCHPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BHPLLLDCHPB);
		}
		if (FPKACBLONGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FPKACBLONGB);
		}
		if (KLAFFHFDPMN)
		{
			num += 2;
		}
		if (PHLCGOHMEBK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PHLCGOHMEBK);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BGNGHDPGLFL);
		}
		if (AANCIBBGIIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AANCIBBGIIP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBGPIBCLIJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJKOCBDBFND != FAGMGGJEEDO.NJKOCBDBFND)
		{
			return false;
		}
		if (OHKADHDDPKK != FAGMGGJEEDO.OHKADHDDPKK)
		{
			return false;
		}
		if (IBFNBOFGJAB != FAGMGGJEEDO.IBFNBOFGJAB)
		{
			return false;
		}
		if (NKAHJAECDNP != FAGMGGJEEDO.NKAHJAECDNP)
		{
			return false;
		}
		if (NMPDLPHEMLK != FAGMGGJEEDO.NMPDLPHEMLK)
		{
			return false;
		}
		if (BHPLLLDCHPB != FAGMGGJEEDO.BHPLLLDCHPB)
		{
			return false;
		}
		if (FPKACBLONGB != FAGMGGJEEDO.FPKACBLONGB)
		{
			return false;
		}
		if (KLAFFHFDPMN != FAGMGGJEEDO.KLAFFHFDPMN)
		{
			return false;
		}
		if (PHLCGOHMEBK != FAGMGGJEEDO.PHLCGOHMEBK)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (AANCIBBGIIP != FAGMGGJEEDO.AANCIBBGIIP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NJKOCBDBFND != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NJKOCBDBFND);
		}
		if (OHKADHDDPKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(OHKADHDDPKK);
		}
		if (IBFNBOFGJAB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(IBFNBOFGJAB);
		}
		if (NKAHJAECDNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NKAHJAECDNP);
		}
		if (NMPDLPHEMLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NMPDLPHEMLK);
		}
		if (BHPLLLDCHPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(BHPLLLDCHPB);
		}
		if (FPKACBLONGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(FPKACBLONGB);
		}
		if (KLAFFHFDPMN)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(KLAFFHFDPMN);
		}
		if (PHLCGOHMEBK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(PHLCGOHMEBK);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(BGNGHDPGLFL);
		}
		if (AANCIBBGIIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(AANCIBBGIIP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(FBGPIBCLIJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NJKOCBDBFND != 0L)
			{
				NJKOCBDBFND = FAGMGGJEEDO.NJKOCBDBFND;
			}
			if (FAGMGGJEEDO.OHKADHDDPKK != 0L)
			{
				OHKADHDDPKK = FAGMGGJEEDO.OHKADHDDPKK;
			}
			if (FAGMGGJEEDO.IBFNBOFGJAB != 0L)
			{
				IBFNBOFGJAB = FAGMGGJEEDO.IBFNBOFGJAB;
			}
			if (FAGMGGJEEDO.NKAHJAECDNP != 0)
			{
				NKAHJAECDNP = FAGMGGJEEDO.NKAHJAECDNP;
			}
			if (FAGMGGJEEDO.NMPDLPHEMLK != 0)
			{
				NMPDLPHEMLK = FAGMGGJEEDO.NMPDLPHEMLK;
			}
			if (FAGMGGJEEDO.BHPLLLDCHPB != 0)
			{
				BHPLLLDCHPB = FAGMGGJEEDO.BHPLLLDCHPB;
			}
			if (FAGMGGJEEDO.FPKACBLONGB != 0)
			{
				FPKACBLONGB = FAGMGGJEEDO.FPKACBLONGB;
			}
			if (FAGMGGJEEDO.KLAFFHFDPMN)
			{
				KLAFFHFDPMN = FAGMGGJEEDO.KLAFFHFDPMN;
			}
			if (FAGMGGJEEDO.PHLCGOHMEBK != 0L)
			{
				PHLCGOHMEBK = FAGMGGJEEDO.PHLCGOHMEBK;
			}
			if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
			{
				BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
			}
			if (FAGMGGJEEDO.AANCIBBGIIP != 0)
			{
				AANCIBBGIIP = FAGMGGJEEDO.AANCIBBGIIP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBGPIBCLIJL()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBGPIBCLIJL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJKOCBDBFND != 0L)
		{
			num ^= NJKOCBDBFND.GetHashCode();
		}
		if (OHKADHDDPKK != 0L)
		{
			num ^= OHKADHDDPKK.GetHashCode();
		}
		if (IBFNBOFGJAB != 0L)
		{
			num ^= IBFNBOFGJAB.GetHashCode();
		}
		if (NKAHJAECDNP != 0)
		{
			num ^= NKAHJAECDNP.GetHashCode();
		}
		if (NMPDLPHEMLK != 0)
		{
			num ^= NMPDLPHEMLK.GetHashCode();
		}
		if (BHPLLLDCHPB != 0)
		{
			num ^= BHPLLLDCHPB.GetHashCode();
		}
		if (FPKACBLONGB != 0)
		{
			num ^= FPKACBLONGB.GetHashCode();
		}
		if (KLAFFHFDPMN)
		{
			num ^= KLAFFHFDPMN.GetHashCode();
		}
		if (PHLCGOHMEBK != 0L)
		{
			num ^= PHLCGOHMEBK.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (AANCIBBGIIP != 0)
		{
			num ^= AANCIBBGIIP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBGPIBCLIJL Clone()
	{
		return new FBGPIBCLIJL(this);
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
				NJKOCBDBFND = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				OHKADHDDPKK = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				IBFNBOFGJAB = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				NKAHJAECDNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NMPDLPHEMLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BHPLLLDCHPB = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				FPKACBLONGB = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				KLAFFHFDPMN = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				PHLCGOHMEBK = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				AANCIBBGIIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
