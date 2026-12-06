using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GPBJKNLKBAN : IMessage<GPBJKNLKBAN>, IMessage, IEquatable<GPBJKNLKBAN>, IDeepCloneable<GPBJKNLKBAN>, IBufferMessage
{
	private static readonly MessageParser<GPBJKNLKBAN> MMNJJHHIGGP = new MessageParser<GPBJKNLKBAN>(() => new GPBJKNLKBAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ENEPLLHODIB = 1;

	private FHIMAIELFIG NBNBKLJFLCJ;

	public const int LBOKJDAINMF = 2;

	private LNEDCPGBCLG KOBCEHFNABK;

	public const int CLOJIFOFGIG = 3;

	private JDHMABDEDOM GGIJOIOOKNG;

	public const int FHDDHECPOGN = 4;

	private bool LOEPNFAKMJI;

	public const int BAMMLPEEBMM = 5;

	private MNMMEGENCKD IPGBDGGIDJP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GPBJKNLKBAN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHIMAIELFIG IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNEDCPGBCLG OBPBFCDNIGM
	{
		get
		{
			return KOBCEHFNABK;
		}
		set
		{
			KOBCEHFNABK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDHMABDEDOM DDENLDIKMOD
	{
		get
		{
			return GGIJOIOOKNG;
		}
		set
		{
			GGIJOIOOKNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GOPKBKPINMJ
	{
		get
		{
			return LOEPNFAKMJI;
		}
		set
		{
			LOEPNFAKMJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNMMEGENCKD JHMIBOOBGDB
	{
		get
		{
			return IPGBDGGIDJP;
		}
		set
		{
			IPGBDGGIDJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GPBJKNLKBAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (OBPBFCDNIGM != FAGMGGJEEDO.OBPBFCDNIGM)
		{
			return false;
		}
		if (DDENLDIKMOD != FAGMGGJEEDO.DDENLDIKMOD)
		{
			return false;
		}
		if (GOPKBKPINMJ != FAGMGGJEEDO.GOPKBKPINMJ)
		{
			return false;
		}
		if (!object.Equals(JHMIBOOBGDB, FAGMGGJEEDO.JHMIBOOBGDB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GPBJKNLKBAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != FHIMAIELFIG.CounterDefault)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.OBPBFCDNIGM != LNEDCPGBCLG.ResetNone)
		{
			OBPBFCDNIGM = FAGMGGJEEDO.OBPBFCDNIGM;
		}
		if (FAGMGGJEEDO.DDENLDIKMOD != JDHMABDEDOM.Default)
		{
			DDENLDIKMOD = FAGMGGJEEDO.DDENLDIKMOD;
		}
		if (FAGMGGJEEDO.GOPKBKPINMJ)
		{
			GOPKBKPINMJ = FAGMGGJEEDO.GOPKBKPINMJ;
		}
		if (FAGMGGJEEDO.IPGBDGGIDJP != null)
		{
			if (IPGBDGGIDJP == null)
			{
				JHMIBOOBGDB = new MNMMEGENCKD();
			}
			JHMIBOOBGDB.MergeFrom(FAGMGGJEEDO.JHMIBOOBGDB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPBJKNLKBAN Clone()
	{
		return new GPBJKNLKBAN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPBJKNLKBAN()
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
				IIBBFIKLKGA = (FHIMAIELFIG)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				OBPBFCDNIGM = (LNEDCPGBCLG)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				DDENLDIKMOD = (JDHMABDEDOM)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				GOPKBKPINMJ = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				if (IPGBDGGIDJP == null)
				{
					JHMIBOOBGDB = new MNMMEGENCKD();
				}
				NJLELAOLJLP.ReadMessage(JHMIBOOBGDB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IIBBFIKLKGA != FHIMAIELFIG.CounterDefault)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (OBPBFCDNIGM != LNEDCPGBCLG.ResetNone)
		{
			num ^= OBPBFCDNIGM.GetHashCode();
		}
		if (DDENLDIKMOD != JDHMABDEDOM.Default)
		{
			num ^= DDENLDIKMOD.GetHashCode();
		}
		if (GOPKBKPINMJ)
		{
			num ^= GOPKBKPINMJ.GetHashCode();
		}
		if (IPGBDGGIDJP != null)
		{
			num ^= JHMIBOOBGDB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IIBBFIKLKGA != FHIMAIELFIG.CounterDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IIBBFIKLKGA);
		}
		if (OBPBFCDNIGM != LNEDCPGBCLG.ResetNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBPBFCDNIGM);
		}
		if (DDENLDIKMOD != JDHMABDEDOM.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DDENLDIKMOD);
		}
		if (GOPKBKPINMJ)
		{
			num += 2;
		}
		if (IPGBDGGIDJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHMIBOOBGDB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPBJKNLKBAN(GPBJKNLKBAN FAGMGGJEEDO)
		: this()
	{
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		KOBCEHFNABK = FAGMGGJEEDO.KOBCEHFNABK;
		GGIJOIOOKNG = FAGMGGJEEDO.GGIJOIOOKNG;
		LOEPNFAKMJI = FAGMGGJEEDO.LOEPNFAKMJI;
		IPGBDGGIDJP = ((FAGMGGJEEDO.IPGBDGGIDJP != null) ? FAGMGGJEEDO.IPGBDGGIDJP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IIBBFIKLKGA != FHIMAIELFIG.CounterDefault)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)IIBBFIKLKGA);
		}
		if (OBPBFCDNIGM != LNEDCPGBCLG.ResetNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)OBPBFCDNIGM);
		}
		if (DDENLDIKMOD != JDHMABDEDOM.Default)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)DDENLDIKMOD);
		}
		if (GOPKBKPINMJ)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(GOPKBKPINMJ);
		}
		if (IPGBDGGIDJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JHMIBOOBGDB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPBJKNLKBAN);
	}
}
