using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BFAOFMKEIIC : IMessage<BFAOFMKEIIC>, IMessage, IEquatable<BFAOFMKEIIC>, IDeepCloneable<BFAOFMKEIIC>, IBufferMessage
{
	public enum JFKNEOANHNI
	{
		None = 0,
		DynamicCover = 100,
		StageCover = 101
	}

	private static readonly MessageParser<BFAOFMKEIIC> MMNJJHHIGGP = new MessageParser<BFAOFMKEIIC>(() => new BFAOFMKEIIC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MJOFANHMPJJ = 1;

	private bool IMKFOFKMIPF;

	public const int HBJFBAAANPI = 2;

	private int DHNIFEDGFNO;

	public const int LFJBEFFKAMI = 3;

	private uint IAMGFKFIJII;

	public const int MCIFFOKNHDL = 4;

	private bool EBEMMJAFIBO;

	public const int PJFOJPFPACA = 5;

	private int CNMFGFIBJJE;

	public const int CIBLLMOIDGL = 100;

	public const int IFNMGDKEEIM = 101;

	private object IFGEKNPHOLG;

	private JFKNEOANHNI NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BFAOFMKEIIC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IJDBHIBMDGI
	{
		get
		{
			return IMKFOFKMIPF;
		}
		set
		{
			IMKFOFKMIPF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BOKGBPANEEH
	{
		get
		{
			return DHNIFEDGFNO;
		}
		set
		{
			DHNIFEDGFNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MDAPKAJNEAM
	{
		get
		{
			return IAMGFKFIJII;
		}
		set
		{
			IAMGFKFIJII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CHMBFMFBKKB
	{
		get
		{
			return EBEMMJAFIBO;
		}
		set
		{
			EBEMMJAFIBO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BNFMIPDHKBK
	{
		get
		{
			return CNMFGFIBJJE;
		}
		set
		{
			CNMFGFIBJJE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDIPIIIMMBJ ENBBKGHCANM
	{
		get
		{
			if (NFMKFPDAPIK != JFKNEOANHNI.DynamicCover)
			{
				return null;
			}
			return (LDIPIIIMMBJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JFKNEOANHNI.DynamicCover : JFKNEOANHNI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBOJCHMIDBN PGMIPCKPINK
	{
		get
		{
			if (NFMKFPDAPIK != JFKNEOANHNI.StageCover)
			{
				return null;
			}
			return (FBOJCHMIDBN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JFKNEOANHNI.StageCover : JFKNEOANHNI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFKNEOANHNI BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IJDBHIBMDGI)
		{
			num ^= IJDBHIBMDGI.GetHashCode();
		}
		if (BOKGBPANEEH != 0)
		{
			num ^= BOKGBPANEEH.GetHashCode();
		}
		if (MDAPKAJNEAM != 0)
		{
			num ^= MDAPKAJNEAM.GetHashCode();
		}
		if (CHMBFMFBKKB)
		{
			num ^= CHMBFMFBKKB.GetHashCode();
		}
		if (BNFMIPDHKBK != 0)
		{
			num ^= BNFMIPDHKBK.GetHashCode();
		}
		if (NFMKFPDAPIK == JFKNEOANHNI.DynamicCover)
		{
			num ^= ENBBKGHCANM.GetHashCode();
		}
		if (NFMKFPDAPIK == JFKNEOANHNI.StageCover)
		{
			num ^= PGMIPCKPINK.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFAOFMKEIIC(BFAOFMKEIIC FAGMGGJEEDO)
		: this()
	{
		IMKFOFKMIPF = FAGMGGJEEDO.IMKFOFKMIPF;
		DHNIFEDGFNO = FAGMGGJEEDO.DHNIFEDGFNO;
		IAMGFKFIJII = FAGMGGJEEDO.IAMGFKFIJII;
		EBEMMJAFIBO = FAGMGGJEEDO.EBEMMJAFIBO;
		CNMFGFIBJJE = FAGMGGJEEDO.CNMFGFIBJJE;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case JFKNEOANHNI.DynamicCover:
			ENBBKGHCANM = FAGMGGJEEDO.ENBBKGHCANM.Clone();
			break;
		case JFKNEOANHNI.StageCover:
			PGMIPCKPINK = FAGMGGJEEDO.PGMIPCKPINK.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJDBHIBMDGI)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(IJDBHIBMDGI);
		}
		if (BOKGBPANEEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(BOKGBPANEEH);
		}
		if (MDAPKAJNEAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MDAPKAJNEAM);
		}
		if (CHMBFMFBKKB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(CHMBFMFBKKB);
		}
		if (BNFMIPDHKBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BNFMIPDHKBK);
		}
		if (NFMKFPDAPIK == JFKNEOANHNI.DynamicCover)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(ENBBKGHCANM);
		}
		if (NFMKFPDAPIK == JFKNEOANHNI.StageCover)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(PGMIPCKPINK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFAOFMKEIIC Clone()
	{
		return new BFAOFMKEIIC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IJDBHIBMDGI)
		{
			num += 2;
		}
		if (BOKGBPANEEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BOKGBPANEEH);
		}
		if (MDAPKAJNEAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDAPKAJNEAM);
		}
		if (CHMBFMFBKKB)
		{
			num += 2;
		}
		if (BNFMIPDHKBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BNFMIPDHKBK);
		}
		if (NFMKFPDAPIK == JFKNEOANHNI.DynamicCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ENBBKGHCANM);
		}
		if (NFMKFPDAPIK == JFKNEOANHNI.StageCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PGMIPCKPINK);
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
				IJDBHIBMDGI = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				BOKGBPANEEH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MDAPKAJNEAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CHMBFMFBKKB = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				BNFMIPDHKBK = NJLELAOLJLP.ReadInt32();
				break;
			case 802u:
			{
				LDIPIIIMMBJ lDIPIIIMMBJ = new LDIPIIIMMBJ();
				if (NFMKFPDAPIK == JFKNEOANHNI.DynamicCover)
				{
					lDIPIIIMMBJ.MergeFrom(ENBBKGHCANM);
				}
				NJLELAOLJLP.ReadMessage(lDIPIIIMMBJ);
				ENBBKGHCANM = lDIPIIIMMBJ;
				break;
			}
			case 810u:
			{
				FBOJCHMIDBN fBOJCHMIDBN = new FBOJCHMIDBN();
				if (NFMKFPDAPIK == JFKNEOANHNI.StageCover)
				{
					fBOJCHMIDBN.MergeFrom(PGMIPCKPINK);
				}
				NJLELAOLJLP.ReadMessage(fBOJCHMIDBN);
				PGMIPCKPINK = fBOJCHMIDBN;
				break;
			}
			}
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
	public void MergeFrom(BFAOFMKEIIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IJDBHIBMDGI)
		{
			IJDBHIBMDGI = FAGMGGJEEDO.IJDBHIBMDGI;
		}
		if (FAGMGGJEEDO.BOKGBPANEEH != 0)
		{
			BOKGBPANEEH = FAGMGGJEEDO.BOKGBPANEEH;
		}
		if (FAGMGGJEEDO.MDAPKAJNEAM != 0)
		{
			MDAPKAJNEAM = FAGMGGJEEDO.MDAPKAJNEAM;
		}
		if (FAGMGGJEEDO.CHMBFMFBKKB)
		{
			CHMBFMFBKKB = FAGMGGJEEDO.CHMBFMFBKKB;
		}
		if (FAGMGGJEEDO.BNFMIPDHKBK != 0)
		{
			BNFMIPDHKBK = FAGMGGJEEDO.BNFMIPDHKBK;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case JFKNEOANHNI.DynamicCover:
			if (ENBBKGHCANM == null)
			{
				ENBBKGHCANM = new LDIPIIIMMBJ();
			}
			ENBBKGHCANM.MergeFrom(FAGMGGJEEDO.ENBBKGHCANM);
			break;
		case JFKNEOANHNI.StageCover:
			if (PGMIPCKPINK == null)
			{
				PGMIPCKPINK = new FBOJCHMIDBN();
			}
			PGMIPCKPINK.MergeFrom(FAGMGGJEEDO.PGMIPCKPINK);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFAOFMKEIIC()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFAOFMKEIIC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = JFKNEOANHNI.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BFAOFMKEIIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IJDBHIBMDGI != FAGMGGJEEDO.IJDBHIBMDGI)
		{
			return false;
		}
		if (BOKGBPANEEH != FAGMGGJEEDO.BOKGBPANEEH)
		{
			return false;
		}
		if (MDAPKAJNEAM != FAGMGGJEEDO.MDAPKAJNEAM)
		{
			return false;
		}
		if (CHMBFMFBKKB != FAGMGGJEEDO.CHMBFMFBKKB)
		{
			return false;
		}
		if (BNFMIPDHKBK != FAGMGGJEEDO.BNFMIPDHKBK)
		{
			return false;
		}
		if (!object.Equals(ENBBKGHCANM, FAGMGGJEEDO.ENBBKGHCANM))
		{
			return false;
		}
		if (!object.Equals(PGMIPCKPINK, FAGMGGJEEDO.PGMIPCKPINK))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
