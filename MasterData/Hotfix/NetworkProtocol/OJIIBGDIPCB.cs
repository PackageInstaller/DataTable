using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OJIIBGDIPCB : IMessage<OJIIBGDIPCB>, IMessage, IEquatable<OJIIBGDIPCB>, IDeepCloneable<OJIIBGDIPCB>, IBufferMessage, DJNHOCIIBMF
{
	public enum BLBDLHOIBIA
	{
		None = 0,
		StepA = 2,
		StepB = 3,
		Final = 4
	}

	private static readonly MessageParser<OJIIBGDIPCB> MMNJJHHIGGP = new MessageParser<OJIIBGDIPCB>(() => new OJIIBGDIPCB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HIMLOJGCOLN = 2;

	public const int FLHGIINBKLA = 3;

	public const int KKFJFFJGBML = 4;

	private object ADCPJPLDBEE;

	private BLBDLHOIBIA FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJIIBGDIPCB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public EKFLFDGIBAD HIOFFGAEMLO
	{
		get
		{
			if (FMJKOJJGBMA != BLBDLHOIBIA.StepA)
			{
				return null;
			}
			return (EKFLFDGIBAD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BLBDLHOIBIA.StepA : BLBDLHOIBIA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPGAGMAKMGJ ALGMICAGLAA
	{
		get
		{
			if (FMJKOJJGBMA != BLBDLHOIBIA.StepB)
			{
				return null;
			}
			return (MPGAGMAKMGJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BLBDLHOIBIA.StepB : BLBDLHOIBIA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGDOJLGJDMC PNLGLJCACPE
	{
		get
		{
			if (FMJKOJJGBMA != BLBDLHOIBIA.Final)
			{
				return null;
			}
			return (JGDOJLGJDMC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BLBDLHOIBIA.Final : BLBDLHOIBIA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLBDLHOIBIA OCBKOKIHDOB => FMJKOJJGBMA;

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
			case 18u:
			{
				EKFLFDGIBAD eKFLFDGIBAD = new EKFLFDGIBAD();
				if (FMJKOJJGBMA == BLBDLHOIBIA.StepA)
				{
					eKFLFDGIBAD.MergeFrom(HIOFFGAEMLO);
				}
				NJLELAOLJLP.ReadMessage(eKFLFDGIBAD);
				HIOFFGAEMLO = eKFLFDGIBAD;
				break;
			}
			case 26u:
			{
				MPGAGMAKMGJ mPGAGMAKMGJ = new MPGAGMAKMGJ();
				if (FMJKOJJGBMA == BLBDLHOIBIA.StepB)
				{
					mPGAGMAKMGJ.MergeFrom(ALGMICAGLAA);
				}
				NJLELAOLJLP.ReadMessage(mPGAGMAKMGJ);
				ALGMICAGLAA = mPGAGMAKMGJ;
				break;
			}
			case 34u:
			{
				JGDOJLGJDMC jGDOJLGJDMC = new JGDOJLGJDMC();
				if (FMJKOJJGBMA == BLBDLHOIBIA.Final)
				{
					jGDOJLGJDMC.MergeFrom(PNLGLJCACPE);
				}
				NJLELAOLJLP.ReadMessage(jGDOJLGJDMC);
				PNLGLJCACPE = jGDOJLGJDMC;
				break;
			}
			}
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
	public OJIIBGDIPCB Clone()
	{
		return new OJIIBGDIPCB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == BLBDLHOIBIA.StepA)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HIOFFGAEMLO);
		}
		if (FMJKOJJGBMA == BLBDLHOIBIA.StepB)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ALGMICAGLAA);
		}
		if (FMJKOJJGBMA == BLBDLHOIBIA.Final)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PNLGLJCACPE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJIIBGDIPCB(OJIIBGDIPCB FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BLBDLHOIBIA.StepA:
			HIOFFGAEMLO = FAGMGGJEEDO.HIOFFGAEMLO.Clone();
			break;
		case BLBDLHOIBIA.StepB:
			ALGMICAGLAA = FAGMGGJEEDO.ALGMICAGLAA.Clone();
			break;
		case BLBDLHOIBIA.Final:
			PNLGLJCACPE = FAGMGGJEEDO.PNLGLJCACPE.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJIIBGDIPCB()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == BLBDLHOIBIA.StepA)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HIOFFGAEMLO);
		}
		if (FMJKOJJGBMA == BLBDLHOIBIA.StepB)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ALGMICAGLAA);
		}
		if (FMJKOJJGBMA == BLBDLHOIBIA.Final)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PNLGLJCACPE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == BLBDLHOIBIA.StepA)
		{
			num ^= HIOFFGAEMLO.GetHashCode();
		}
		if (FMJKOJJGBMA == BLBDLHOIBIA.StepB)
		{
			num ^= ALGMICAGLAA.GetHashCode();
		}
		if (FMJKOJJGBMA == BLBDLHOIBIA.Final)
		{
			num ^= PNLGLJCACPE.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJIIBGDIPCB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = BLBDLHOIBIA.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OJIIBGDIPCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BLBDLHOIBIA.StepA:
			if (HIOFFGAEMLO == null)
			{
				HIOFFGAEMLO = new EKFLFDGIBAD();
			}
			HIOFFGAEMLO.MergeFrom(FAGMGGJEEDO.HIOFFGAEMLO);
			break;
		case BLBDLHOIBIA.StepB:
			if (ALGMICAGLAA == null)
			{
				ALGMICAGLAA = new MPGAGMAKMGJ();
			}
			ALGMICAGLAA.MergeFrom(FAGMGGJEEDO.ALGMICAGLAA);
			break;
		case BLBDLHOIBIA.Final:
			if (PNLGLJCACPE == null)
			{
				PNLGLJCACPE = new JGDOJLGJDMC();
			}
			PNLGLJCACPE.MergeFrom(FAGMGGJEEDO.PNLGLJCACPE);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OJIIBGDIPCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HIOFFGAEMLO, FAGMGGJEEDO.HIOFFGAEMLO))
		{
			return false;
		}
		if (!object.Equals(ALGMICAGLAA, FAGMGGJEEDO.ALGMICAGLAA))
		{
			return false;
		}
		if (!object.Equals(PNLGLJCACPE, FAGMGGJEEDO.PNLGLJCACPE))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11923u;
	}
}
