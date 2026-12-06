using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFNAEIDHGFJ : IMessage<MFNAEIDHGFJ>, IMessage, IEquatable<MFNAEIDHGFJ>, IDeepCloneable<MFNAEIDHGFJ>, IBufferMessage
{
	private static readonly MessageParser<MFNAEIDHGFJ> MMNJJHHIGGP = new MessageParser<MFNAEIDHGFJ>(() => new MFNAEIDHGFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGOPABOGOMJ = 1;

	private uint EFELPCFJOKN;

	public const int ALLFMMKEGPC = 2;

	private long OLGJPOIBPMM;

	public const int EHCNOLMHEFC = 3;

	private uint HBMALNJHFIA;

	public const int EMMFJIHEOOD = 4;

	private long BAJCEJKBMCH;

	public const int DHDNPLGLHEP = 5;

	private bool BMCMFFMDMIA;

	public const int DJJJNLDFPGE = 6;

	private uint PMPDMKCEGCI;

	public const int GFEHHDENKNL = 7;

	private bool ABINIBEJIOK;

	public const int PCOHKLDAGIG = 8;

	private uint MNJKIFFDCGF;

	public const int FJHHEIHGLFI = 9;

	private PDHDFHIKGPF IIKAIGIKDBJ;

	public const int BMAOFDAFJKJ = 10;

	private bool MDCLGMMKGGG;

	public const int CDDGONHCFPB = 12;

	private bool ODIANNGGPLC;

	public const int HHFHIAABHNI = 11;

	private OOMHMMAADOM OPBHJODPAAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MFNAEIDHGFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJCMEPFCJDE
	{
		get
		{
			return EFELPCFJOKN;
		}
		set
		{
			EFELPCFJOKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LEPNAGMKCOB
	{
		get
		{
			return HBMALNJHFIA;
		}
		set
		{
			HBMALNJHFIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GKJJCFDOHGB
	{
		get
		{
			return BAJCEJKBMCH;
		}
		set
		{
			BAJCEJKBMCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PFBIHIAOKBP
	{
		get
		{
			return BMCMFFMDMIA;
		}
		set
		{
			BMCMFFMDMIA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FKMHEHCPOFH
	{
		get
		{
			return PMPDMKCEGCI;
		}
		set
		{
			PMPDMKCEGCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FGFLJALLNNH
	{
		get
		{
			return ABINIBEJIOK;
		}
		set
		{
			ABINIBEJIOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDHDFHIKGPF DNANDIFFHLN
	{
		get
		{
			return IIKAIGIKDBJ;
		}
		set
		{
			IIKAIGIKDBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GPLDAPKOKKC
	{
		get
		{
			return MDCLGMMKGGG;
		}
		set
		{
			MDCLGMMKGGG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GHPOAFEAJDL
	{
		get
		{
			return ODIANNGGPLC;
		}
		set
		{
			ODIANNGGPLC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOMHMMAADOM GGGKJMDJOGK
	{
		get
		{
			return OPBHJODPAAN;
		}
		set
		{
			OPBHJODPAAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFNAEIDHGFJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFNAEIDHGFJ(MFNAEIDHGFJ FAGMGGJEEDO)
		: this()
	{
		EFELPCFJOKN = FAGMGGJEEDO.EFELPCFJOKN;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		HBMALNJHFIA = FAGMGGJEEDO.HBMALNJHFIA;
		BAJCEJKBMCH = FAGMGGJEEDO.BAJCEJKBMCH;
		BMCMFFMDMIA = FAGMGGJEEDO.BMCMFFMDMIA;
		PMPDMKCEGCI = FAGMGGJEEDO.PMPDMKCEGCI;
		ABINIBEJIOK = FAGMGGJEEDO.ABINIBEJIOK;
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		IIKAIGIKDBJ = ((FAGMGGJEEDO.IIKAIGIKDBJ != null) ? FAGMGGJEEDO.IIKAIGIKDBJ.Clone() : null);
		MDCLGMMKGGG = FAGMGGJEEDO.MDCLGMMKGGG;
		ODIANNGGPLC = FAGMGGJEEDO.ODIANNGGPLC;
		OPBHJODPAAN = ((FAGMGGJEEDO.OPBHJODPAAN != null) ? FAGMGGJEEDO.OPBHJODPAAN.Clone() : null);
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
				KJCMEPFCJDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				INGKKACELNO = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				LEPNAGMKCOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GKJJCFDOHGB = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				PFBIHIAOKBP = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				FKMHEHCPOFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FGFLJALLNNH = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (IIKAIGIKDBJ == null)
				{
					DNANDIFFHLN = new PDHDFHIKGPF();
				}
				NJLELAOLJLP.ReadMessage(DNANDIFFHLN);
				break;
			case 80u:
				GPLDAPKOKKC = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				if (OPBHJODPAAN == null)
				{
					GGGKJMDJOGK = new OOMHMMAADOM();
				}
				NJLELAOLJLP.ReadMessage(GGGKJMDJOGK);
				break;
			case 96u:
				GHPOAFEAJDL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCMEPFCJDE != 0)
		{
			num ^= KJCMEPFCJDE.GetHashCode();
		}
		if (INGKKACELNO != 0L)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (LEPNAGMKCOB != 0)
		{
			num ^= LEPNAGMKCOB.GetHashCode();
		}
		if (GKJJCFDOHGB != 0L)
		{
			num ^= GKJJCFDOHGB.GetHashCode();
		}
		if (PFBIHIAOKBP)
		{
			num ^= PFBIHIAOKBP.GetHashCode();
		}
		if (FKMHEHCPOFH != 0)
		{
			num ^= FKMHEHCPOFH.GetHashCode();
		}
		if (FGFLJALLNNH)
		{
			num ^= FGFLJALLNNH.GetHashCode();
		}
		if (IAFJDOGNNLM != 0)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		if (IIKAIGIKDBJ != null)
		{
			num ^= DNANDIFFHLN.GetHashCode();
		}
		if (GPLDAPKOKKC)
		{
			num ^= GPLDAPKOKKC.GetHashCode();
		}
		if (GHPOAFEAJDL)
		{
			num ^= GHPOAFEAJDL.GetHashCode();
		}
		if (OPBHJODPAAN != null)
		{
			num ^= GGGKJMDJOGK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KJCMEPFCJDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCMEPFCJDE);
		}
		if (INGKKACELNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(INGKKACELNO);
		}
		if (LEPNAGMKCOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LEPNAGMKCOB);
		}
		if (GKJJCFDOHGB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(GKJJCFDOHGB);
		}
		if (PFBIHIAOKBP)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(PFBIHIAOKBP);
		}
		if (FKMHEHCPOFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FKMHEHCPOFH);
		}
		if (FGFLJALLNNH)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(FGFLJALLNNH);
		}
		if (IAFJDOGNNLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IAFJDOGNNLM);
		}
		if (IIKAIGIKDBJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(DNANDIFFHLN);
		}
		if (GPLDAPKOKKC)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(GPLDAPKOKKC);
		}
		if (OPBHJODPAAN != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(GGGKJMDJOGK);
		}
		if (GHPOAFEAJDL)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(GHPOAFEAJDL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFNAEIDHGFJ Clone()
	{
		return new MFNAEIDHGFJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MFNAEIDHGFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCMEPFCJDE != FAGMGGJEEDO.KJCMEPFCJDE)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (LEPNAGMKCOB != FAGMGGJEEDO.LEPNAGMKCOB)
		{
			return false;
		}
		if (GKJJCFDOHGB != FAGMGGJEEDO.GKJJCFDOHGB)
		{
			return false;
		}
		if (PFBIHIAOKBP != FAGMGGJEEDO.PFBIHIAOKBP)
		{
			return false;
		}
		if (FKMHEHCPOFH != FAGMGGJEEDO.FKMHEHCPOFH)
		{
			return false;
		}
		if (FGFLJALLNNH != FAGMGGJEEDO.FGFLJALLNNH)
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!object.Equals(DNANDIFFHLN, FAGMGGJEEDO.DNANDIFFHLN))
		{
			return false;
		}
		if (GPLDAPKOKKC != FAGMGGJEEDO.GPLDAPKOKKC)
		{
			return false;
		}
		if (GHPOAFEAJDL != FAGMGGJEEDO.GHPOAFEAJDL)
		{
			return false;
		}
		if (!object.Equals(GGGKJMDJOGK, FAGMGGJEEDO.GGGKJMDJOGK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFNAEIDHGFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJCMEPFCJDE != 0)
		{
			KJCMEPFCJDE = FAGMGGJEEDO.KJCMEPFCJDE;
		}
		if (FAGMGGJEEDO.INGKKACELNO != 0L)
		{
			INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
		}
		if (FAGMGGJEEDO.LEPNAGMKCOB != 0)
		{
			LEPNAGMKCOB = FAGMGGJEEDO.LEPNAGMKCOB;
		}
		if (FAGMGGJEEDO.GKJJCFDOHGB != 0L)
		{
			GKJJCFDOHGB = FAGMGGJEEDO.GKJJCFDOHGB;
		}
		if (FAGMGGJEEDO.PFBIHIAOKBP)
		{
			PFBIHIAOKBP = FAGMGGJEEDO.PFBIHIAOKBP;
		}
		if (FAGMGGJEEDO.FKMHEHCPOFH != 0)
		{
			FKMHEHCPOFH = FAGMGGJEEDO.FKMHEHCPOFH;
		}
		if (FAGMGGJEEDO.FGFLJALLNNH)
		{
			FGFLJALLNNH = FAGMGGJEEDO.FGFLJALLNNH;
		}
		if (FAGMGGJEEDO.IAFJDOGNNLM != 0)
		{
			IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
		}
		if (FAGMGGJEEDO.IIKAIGIKDBJ != null)
		{
			if (IIKAIGIKDBJ == null)
			{
				DNANDIFFHLN = new PDHDFHIKGPF();
			}
			DNANDIFFHLN.MergeFrom(FAGMGGJEEDO.DNANDIFFHLN);
		}
		if (FAGMGGJEEDO.GPLDAPKOKKC)
		{
			GPLDAPKOKKC = FAGMGGJEEDO.GPLDAPKOKKC;
		}
		if (FAGMGGJEEDO.GHPOAFEAJDL)
		{
			GHPOAFEAJDL = FAGMGGJEEDO.GHPOAFEAJDL;
		}
		if (FAGMGGJEEDO.OPBHJODPAAN != null)
		{
			if (OPBHJODPAAN == null)
			{
				GGGKJMDJOGK = new OOMHMMAADOM();
			}
			GGGKJMDJOGK.MergeFrom(FAGMGGJEEDO.GGGKJMDJOGK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFNAEIDHGFJ()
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
	public int CalculateSize()
	{
		int num = 0;
		if (KJCMEPFCJDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCMEPFCJDE);
		}
		if (INGKKACELNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
		}
		if (LEPNAGMKCOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEPNAGMKCOB);
		}
		if (GKJJCFDOHGB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GKJJCFDOHGB);
		}
		if (PFBIHIAOKBP)
		{
			num += 2;
		}
		if (FKMHEHCPOFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKMHEHCPOFH);
		}
		if (FGFLJALLNNH)
		{
			num += 2;
		}
		if (IAFJDOGNNLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAFJDOGNNLM);
		}
		if (IIKAIGIKDBJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DNANDIFFHLN);
		}
		if (GPLDAPKOKKC)
		{
			num += 2;
		}
		if (GHPOAFEAJDL)
		{
			num += 2;
		}
		if (OPBHJODPAAN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GGGKJMDJOGK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
