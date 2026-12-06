using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MGLMAKCJCKO : IMessage<MGLMAKCJCKO>, IMessage, IEquatable<MGLMAKCJCKO>, IDeepCloneable<MGLMAKCJCKO>, IBufferMessage
{
	public enum NDENINMAGBH
	{
		None = 0,
		HighPvpRankLog = 100,
		CommonRankLog = 101,
		GuildOperateLog = 102,
		GuildNumberLog = 103,
		GuildExpLevelLog = 104,
		GuildwarCollectionLog = 105,
		GuildwarForceLog = 106,
		GuildwarReputationLog = 107
	}

	private static readonly MessageParser<MGLMAKCJCKO> MMNJJHHIGGP = new MessageParser<MGLMAKCJCKO>(() => new MGLMAKCJCKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GEAIPNDJKKB = 1;

	private long PEIIPFJCHDD;

	public const int LMFCGABFCFM = 100;

	public const int BBANPAFGPAC = 101;

	public const int HPJJDKMBOJB = 102;

	public const int CJCDDKNOLNP = 103;

	public const int FKMNGPFFOMG = 104;

	public const int FDCPMLKCIEM = 105;

	public const int PFMLBFPJEFG = 106;

	public const int CDMJLBDPJBH = 107;

	private object EKOBCIGFACM;

	private NDENINMAGBH IAAEDBLDIOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MGLMAKCJCKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssCenterReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long MGDDGOKJCKG
	{
		get
		{
			return PEIIPFJCHDD;
		}
		set
		{
			PEIIPFJCHDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOHEGJGLFLB IMMMMOJIENB
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.HighPvpRankLog)
			{
				return null;
			}
			return (HOHEGJGLFLB)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.HighPvpRankLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIIMCJENLHN MKKLNBNFBHL
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.CommonRankLog)
			{
				return null;
			}
			return (HIIMCJENLHN)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.CommonRankLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLGENLBKBAP NMLGIAHGFBF
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.GuildOperateLog)
			{
				return null;
			}
			return (KLGENLBKBAP)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.GuildOperateLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCCBGAAJANF FHPKHFNBMNO
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.GuildNumberLog)
			{
				return null;
			}
			return (LCCBGAAJANF)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.GuildNumberLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMLMJEPBEDJ MNAENJPGPMJ
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.GuildExpLevelLog)
			{
				return null;
			}
			return (HMLMJEPBEDJ)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.GuildExpLevelLog : NDENINMAGBH.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPOCNEEJJMD IJNJMDOPBDD
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.GuildwarCollectionLog)
			{
				return null;
			}
			return (KPOCNEEJJMD)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.GuildwarCollectionLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJMHJBFIHKH DCGCJGAPMND
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.GuildwarForceLog)
			{
				return null;
			}
			return (OJMHJBFIHKH)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.GuildwarForceLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNLLOLHJJOK OBHPBAAGBII
	{
		get
		{
			if (IAAEDBLDIOD != NDENINMAGBH.GuildwarReputationLog)
			{
				return null;
			}
			return (HNLLOLHJJOK)EKOBCIGFACM;
		}
		set
		{
			EKOBCIGFACM = value;
			IAAEDBLDIOD = ((value != null) ? NDENINMAGBH.GuildwarReputationLog : NDENINMAGBH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDENINMAGBH EBGMBHPDMKM => IAAEDBLDIOD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MGLMAKCJCKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MGDDGOKJCKG != 0L)
		{
			MGDDGOKJCKG = FAGMGGJEEDO.MGDDGOKJCKG;
		}
		switch (FAGMGGJEEDO.EBGMBHPDMKM)
		{
		case NDENINMAGBH.HighPvpRankLog:
			if (IMMMMOJIENB == null)
			{
				IMMMMOJIENB = new HOHEGJGLFLB();
			}
			IMMMMOJIENB.MergeFrom(FAGMGGJEEDO.IMMMMOJIENB);
			break;
		case NDENINMAGBH.CommonRankLog:
			if (MKKLNBNFBHL == null)
			{
				MKKLNBNFBHL = new HIIMCJENLHN();
			}
			MKKLNBNFBHL.MergeFrom(FAGMGGJEEDO.MKKLNBNFBHL);
			break;
		case NDENINMAGBH.GuildOperateLog:
			if (NMLGIAHGFBF == null)
			{
				NMLGIAHGFBF = new KLGENLBKBAP();
			}
			NMLGIAHGFBF.MergeFrom(FAGMGGJEEDO.NMLGIAHGFBF);
			break;
		case NDENINMAGBH.GuildNumberLog:
			if (FHPKHFNBMNO == null)
			{
				FHPKHFNBMNO = new LCCBGAAJANF();
			}
			FHPKHFNBMNO.MergeFrom(FAGMGGJEEDO.FHPKHFNBMNO);
			break;
		case NDENINMAGBH.GuildExpLevelLog:
			if (MNAENJPGPMJ == null)
			{
				MNAENJPGPMJ = new HMLMJEPBEDJ();
			}
			MNAENJPGPMJ.MergeFrom(FAGMGGJEEDO.MNAENJPGPMJ);
			break;
		case NDENINMAGBH.GuildwarCollectionLog:
			if (IJNJMDOPBDD == null)
			{
				IJNJMDOPBDD = new KPOCNEEJJMD();
			}
			IJNJMDOPBDD.MergeFrom(FAGMGGJEEDO.IJNJMDOPBDD);
			break;
		case NDENINMAGBH.GuildwarForceLog:
			if (DCGCJGAPMND == null)
			{
				DCGCJGAPMND = new OJMHJBFIHKH();
			}
			DCGCJGAPMND.MergeFrom(FAGMGGJEEDO.DCGCJGAPMND);
			break;
		case NDENINMAGBH.GuildwarReputationLog:
			if (OBHPBAAGBII == null)
			{
				OBHPBAAGBII = new HNLLOLHJJOK();
			}
			OBHPBAAGBII.MergeFrom(FAGMGGJEEDO.OBHPBAAGBII);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGLMAKCJCKO Clone()
	{
		return new MGLMAKCJCKO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MGLMAKCJCKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MGDDGOKJCKG != FAGMGGJEEDO.MGDDGOKJCKG)
		{
			return false;
		}
		if (!object.Equals(IMMMMOJIENB, FAGMGGJEEDO.IMMMMOJIENB))
		{
			return false;
		}
		if (!object.Equals(MKKLNBNFBHL, FAGMGGJEEDO.MKKLNBNFBHL))
		{
			return false;
		}
		if (!object.Equals(NMLGIAHGFBF, FAGMGGJEEDO.NMLGIAHGFBF))
		{
			return false;
		}
		if (!object.Equals(FHPKHFNBMNO, FAGMGGJEEDO.FHPKHFNBMNO))
		{
			return false;
		}
		if (!object.Equals(MNAENJPGPMJ, FAGMGGJEEDO.MNAENJPGPMJ))
		{
			return false;
		}
		if (!object.Equals(IJNJMDOPBDD, FAGMGGJEEDO.IJNJMDOPBDD))
		{
			return false;
		}
		if (!object.Equals(DCGCJGAPMND, FAGMGGJEEDO.DCGCJGAPMND))
		{
			return false;
		}
		if (!object.Equals(OBHPBAAGBII, FAGMGGJEEDO.OBHPBAAGBII))
		{
			return false;
		}
		if (EBGMBHPDMKM != FAGMGGJEEDO.EBGMBHPDMKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as MGLMAKCJCKO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MECFPANGHFF()
	{
		IAAEDBLDIOD = NDENINMAGBH.None;
		EKOBCIGFACM = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		if (MGDDGOKJCKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MGDDGOKJCKG);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.HighPvpRankLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IMMMMOJIENB);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.CommonRankLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MKKLNBNFBHL);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildOperateLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NMLGIAHGFBF);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildNumberLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FHPKHFNBMNO);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildExpLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MNAENJPGPMJ);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarCollectionLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IJNJMDOPBDD);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarForceLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DCGCJGAPMND);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarReputationLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OBHPBAAGBII);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MGDDGOKJCKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(MGDDGOKJCKG);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.HighPvpRankLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(IMMMMOJIENB);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.CommonRankLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(MKKLNBNFBHL);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildOperateLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(NMLGIAHGFBF);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildNumberLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(FHPKHFNBMNO);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildExpLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(MNAENJPGPMJ);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarCollectionLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(IJNJMDOPBDD);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarForceLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(DCGCJGAPMND);
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarReputationLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 6);
			PIDKCNDGKEF.WriteMessage(OBHPBAAGBII);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGLMAKCJCKO()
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
	public MGLMAKCJCKO(MGLMAKCJCKO FAGMGGJEEDO)
		: this()
	{
		PEIIPFJCHDD = FAGMGGJEEDO.PEIIPFJCHDD;
		switch (FAGMGGJEEDO.EBGMBHPDMKM)
		{
		case NDENINMAGBH.HighPvpRankLog:
			IMMMMOJIENB = FAGMGGJEEDO.IMMMMOJIENB.Clone();
			break;
		case NDENINMAGBH.CommonRankLog:
			MKKLNBNFBHL = FAGMGGJEEDO.MKKLNBNFBHL.Clone();
			break;
		case NDENINMAGBH.GuildOperateLog:
			NMLGIAHGFBF = FAGMGGJEEDO.NMLGIAHGFBF.Clone();
			break;
		case NDENINMAGBH.GuildNumberLog:
			FHPKHFNBMNO = FAGMGGJEEDO.FHPKHFNBMNO.Clone();
			break;
		case NDENINMAGBH.GuildExpLevelLog:
			MNAENJPGPMJ = FAGMGGJEEDO.MNAENJPGPMJ.Clone();
			break;
		case NDENINMAGBH.GuildwarCollectionLog:
			IJNJMDOPBDD = FAGMGGJEEDO.IJNJMDOPBDD.Clone();
			break;
		case NDENINMAGBH.GuildwarForceLog:
			DCGCJGAPMND = FAGMGGJEEDO.DCGCJGAPMND.Clone();
			break;
		case NDENINMAGBH.GuildwarReputationLog:
			OBHPBAAGBII = FAGMGGJEEDO.OBHPBAAGBII.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				MGDDGOKJCKG = NJLELAOLJLP.ReadInt64();
				break;
			case 802u:
			{
				HOHEGJGLFLB hOHEGJGLFLB = new HOHEGJGLFLB();
				if (IAAEDBLDIOD == NDENINMAGBH.HighPvpRankLog)
				{
					hOHEGJGLFLB.MergeFrom(IMMMMOJIENB);
				}
				NJLELAOLJLP.ReadMessage(hOHEGJGLFLB);
				IMMMMOJIENB = hOHEGJGLFLB;
				break;
			}
			case 810u:
			{
				HIIMCJENLHN hIIMCJENLHN = new HIIMCJENLHN();
				if (IAAEDBLDIOD == NDENINMAGBH.CommonRankLog)
				{
					hIIMCJENLHN.MergeFrom(MKKLNBNFBHL);
				}
				NJLELAOLJLP.ReadMessage(hIIMCJENLHN);
				MKKLNBNFBHL = hIIMCJENLHN;
				break;
			}
			case 818u:
			{
				KLGENLBKBAP kLGENLBKBAP = new KLGENLBKBAP();
				if (IAAEDBLDIOD == NDENINMAGBH.GuildOperateLog)
				{
					kLGENLBKBAP.MergeFrom(NMLGIAHGFBF);
				}
				NJLELAOLJLP.ReadMessage(kLGENLBKBAP);
				NMLGIAHGFBF = kLGENLBKBAP;
				break;
			}
			case 826u:
			{
				LCCBGAAJANF lCCBGAAJANF = new LCCBGAAJANF();
				if (IAAEDBLDIOD == NDENINMAGBH.GuildNumberLog)
				{
					lCCBGAAJANF.MergeFrom(FHPKHFNBMNO);
				}
				NJLELAOLJLP.ReadMessage(lCCBGAAJANF);
				FHPKHFNBMNO = lCCBGAAJANF;
				break;
			}
			case 834u:
			{
				HMLMJEPBEDJ hMLMJEPBEDJ = new HMLMJEPBEDJ();
				if (IAAEDBLDIOD == NDENINMAGBH.GuildExpLevelLog)
				{
					hMLMJEPBEDJ.MergeFrom(MNAENJPGPMJ);
				}
				NJLELAOLJLP.ReadMessage(hMLMJEPBEDJ);
				MNAENJPGPMJ = hMLMJEPBEDJ;
				break;
			}
			case 842u:
			{
				KPOCNEEJJMD kPOCNEEJJMD = new KPOCNEEJJMD();
				if (IAAEDBLDIOD == NDENINMAGBH.GuildwarCollectionLog)
				{
					kPOCNEEJJMD.MergeFrom(IJNJMDOPBDD);
				}
				NJLELAOLJLP.ReadMessage(kPOCNEEJJMD);
				IJNJMDOPBDD = kPOCNEEJJMD;
				break;
			}
			case 850u:
			{
				OJMHJBFIHKH oJMHJBFIHKH = new OJMHJBFIHKH();
				if (IAAEDBLDIOD == NDENINMAGBH.GuildwarForceLog)
				{
					oJMHJBFIHKH.MergeFrom(DCGCJGAPMND);
				}
				NJLELAOLJLP.ReadMessage(oJMHJBFIHKH);
				DCGCJGAPMND = oJMHJBFIHKH;
				break;
			}
			case 858u:
			{
				HNLLOLHJJOK hNLLOLHJJOK = new HNLLOLHJJOK();
				if (IAAEDBLDIOD == NDENINMAGBH.GuildwarReputationLog)
				{
					hNLLOLHJJOK.MergeFrom(OBHPBAAGBII);
				}
				NJLELAOLJLP.ReadMessage(hNLLOLHJJOK);
				OBHPBAAGBII = hNLLOLHJJOK;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MGDDGOKJCKG != 0L)
		{
			num ^= MGDDGOKJCKG.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.HighPvpRankLog)
		{
			num ^= IMMMMOJIENB.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.CommonRankLog)
		{
			num ^= MKKLNBNFBHL.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildOperateLog)
		{
			num ^= NMLGIAHGFBF.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildNumberLog)
		{
			num ^= FHPKHFNBMNO.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildExpLevelLog)
		{
			num ^= MNAENJPGPMJ.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarCollectionLog)
		{
			num ^= IJNJMDOPBDD.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarForceLog)
		{
			num ^= DCGCJGAPMND.GetHashCode();
		}
		if (IAAEDBLDIOD == NDENINMAGBH.GuildwarReputationLog)
		{
			num ^= OBHPBAAGBII.GetHashCode();
		}
		num ^= (int)IAAEDBLDIOD;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
