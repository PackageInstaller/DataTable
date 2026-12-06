using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MIIHDMPNIDI : IMessage<MIIHDMPNIDI>, IMessage, IEquatable<MIIHDMPNIDI>, IDeepCloneable<MIIHDMPNIDI>, IBufferMessage
{
	public enum PJKDBGAAJHH
	{
		None,
		Pong,
		TimeSync
	}

	private static readonly MessageParser<MIIHDMPNIDI> MMNJJHHIGGP = new MessageParser<MIIHDMPNIDI>(() => new MIIHDMPNIDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJAGLEGFG = 1;

	public const int DNAMOCOJHFD = 2;

	private object ADCPJPLDBEE;

	private PJKDBGAAJHH FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MIIHDMPNIDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFILKDMKPLN.ANFEBAFKMFM.BNFICBECDHH EHLODCAPDIG
	{
		get
		{
			if (FMJKOJJGBMA != PJKDBGAAJHH.Pong)
			{
				return null;
			}
			return (IFILKDMKPLN.ANFEBAFKMFM.BNFICBECDHH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PJKDBGAAJHH.Pong : PJKDBGAAJHH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM LMGLMILCJKI
	{
		get
		{
			if (FMJKOJJGBMA != PJKDBGAAJHH.TimeSync)
			{
				return null;
			}
			return (IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PJKDBGAAJHH.TimeSync : PJKDBGAAJHH.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PJKDBGAAJHH OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == PJKDBGAAJHH.Pong)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EHLODCAPDIG);
		}
		if (FMJKOJJGBMA == PJKDBGAAJHH.TimeSync)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LMGLMILCJKI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
			{
				IFILKDMKPLN.ANFEBAFKMFM.BNFICBECDHH bNFICBECDHH = new IFILKDMKPLN.ANFEBAFKMFM.BNFICBECDHH();
				if (FMJKOJJGBMA == PJKDBGAAJHH.Pong)
				{
					bNFICBECDHH.MergeFrom(EHLODCAPDIG);
				}
				NJLELAOLJLP.ReadMessage(bNFICBECDHH);
				EHLODCAPDIG = bNFICBECDHH;
				break;
			}
			case 18u:
			{
				IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM cKPCEJBAGLM = new IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM();
				if (FMJKOJJGBMA == PJKDBGAAJHH.TimeSync)
				{
					cKPCEJBAGLM.MergeFrom(LMGLMILCJKI);
				}
				NJLELAOLJLP.ReadMessage(cKPCEJBAGLM);
				LMGLMILCJKI = cKPCEJBAGLM;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == PJKDBGAAJHH.Pong)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EHLODCAPDIG);
		}
		if (FMJKOJJGBMA == PJKDBGAAJHH.TimeSync)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LMGLMILCJKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MIIHDMPNIDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EHLODCAPDIG, FAGMGGJEEDO.EHLODCAPDIG))
		{
			return false;
		}
		if (!object.Equals(LMGLMILCJKI, FAGMGGJEEDO.LMGLMILCJKI))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = PJKDBGAAJHH.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MIIHDMPNIDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case PJKDBGAAJHH.Pong:
			if (EHLODCAPDIG == null)
			{
				EHLODCAPDIG = new IFILKDMKPLN.ANFEBAFKMFM.BNFICBECDHH();
			}
			EHLODCAPDIG.MergeFrom(FAGMGGJEEDO.EHLODCAPDIG);
			break;
		case PJKDBGAAJHH.TimeSync:
			if (LMGLMILCJKI == null)
			{
				LMGLMILCJKI = new IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM();
			}
			LMGLMILCJKI.MergeFrom(FAGMGGJEEDO.LMGLMILCJKI);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIIHDMPNIDI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == PJKDBGAAJHH.Pong)
		{
			num ^= EHLODCAPDIG.GetHashCode();
		}
		if (FMJKOJJGBMA == PJKDBGAAJHH.TimeSync)
		{
			num ^= LMGLMILCJKI.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MIIHDMPNIDI()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIIHDMPNIDI(MIIHDMPNIDI FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case PJKDBGAAJHH.Pong:
			EHLODCAPDIG = FAGMGGJEEDO.EHLODCAPDIG.Clone();
			break;
		case PJKDBGAAJHH.TimeSync:
			LMGLMILCJKI = FAGMGGJEEDO.LMGLMILCJKI.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MIIHDMPNIDI Clone()
	{
		return new MIIHDMPNIDI(this);
	}
}
