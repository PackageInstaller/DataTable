using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FFJEBPMCEOM : IMessage<FFJEBPMCEOM>, IMessage, IEquatable<FFJEBPMCEOM>, IDeepCloneable<FFJEBPMCEOM>, IBufferMessage
{
	public enum DKIGIEKGAEE
	{
		None,
		Ping,
		TimeSync
	}

	private static readonly MessageParser<FFJEBPMCEOM> MMNJJHHIGGP = new MessageParser<FFJEBPMCEOM>(() => new FFJEBPMCEOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHJNNDEJLAB = 1;

	public const int DNAMOCOJHFD = 2;

	private object ADCPJPLDBEE;

	private DKIGIEKGAEE FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FFJEBPMCEOM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFILKDMKPLN.ANFEBAFKMFM.AIJIFBBAGDI MELLADIOIII
	{
		get
		{
			if (FMJKOJJGBMA != DKIGIEKGAEE.Ping)
			{
				return null;
			}
			return (IFILKDMKPLN.ANFEBAFKMFM.AIJIFBBAGDI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? DKIGIEKGAEE.Ping : DKIGIEKGAEE.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM LMGLMILCJKI
	{
		get
		{
			if (FMJKOJJGBMA != DKIGIEKGAEE.TimeSync)
			{
				return null;
			}
			return (IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? DKIGIEKGAEE.TimeSync : DKIGIEKGAEE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKIGIEKGAEE OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				IFILKDMKPLN.ANFEBAFKMFM.AIJIFBBAGDI aIJIFBBAGDI = new IFILKDMKPLN.ANFEBAFKMFM.AIJIFBBAGDI();
				if (FMJKOJJGBMA == DKIGIEKGAEE.Ping)
				{
					aIJIFBBAGDI.MergeFrom(MELLADIOIII);
				}
				NJLELAOLJLP.ReadMessage(aIJIFBBAGDI);
				MELLADIOIII = aIJIFBBAGDI;
				break;
			}
			case 18u:
			{
				IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM cKPCEJBAGLM = new IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM();
				if (FMJKOJJGBMA == DKIGIEKGAEE.TimeSync)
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
	public FFJEBPMCEOM Clone()
	{
		return new FFJEBPMCEOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == DKIGIEKGAEE.Ping)
		{
			num ^= MELLADIOIII.GetHashCode();
		}
		if (FMJKOJJGBMA == DKIGIEKGAEE.TimeSync)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FFJEBPMCEOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MELLADIOIII, FAGMGGJEEDO.MELLADIOIII))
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
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == DKIGIEKGAEE.Ping)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MELLADIOIII);
		}
		if (FMJKOJJGBMA == DKIGIEKGAEE.TimeSync)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LMGLMILCJKI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFJEBPMCEOM()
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
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = DKIGIEKGAEE.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FFJEBPMCEOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case DKIGIEKGAEE.Ping:
			if (MELLADIOIII == null)
			{
				MELLADIOIII = new IFILKDMKPLN.ANFEBAFKMFM.AIJIFBBAGDI();
			}
			MELLADIOIII.MergeFrom(FAGMGGJEEDO.MELLADIOIII);
			break;
		case DKIGIEKGAEE.TimeSync:
			if (LMGLMILCJKI == null)
			{
				LMGLMILCJKI = new IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM();
			}
			LMGLMILCJKI.MergeFrom(FAGMGGJEEDO.LMGLMILCJKI);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFJEBPMCEOM(FFJEBPMCEOM FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case DKIGIEKGAEE.Ping:
			MELLADIOIII = FAGMGGJEEDO.MELLADIOIII.Clone();
			break;
		case DKIGIEKGAEE.TimeSync:
			LMGLMILCJKI = FAGMGGJEEDO.LMGLMILCJKI.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFJEBPMCEOM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == DKIGIEKGAEE.Ping)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MELLADIOIII);
		}
		if (FMJKOJJGBMA == DKIGIEKGAEE.TimeSync)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LMGLMILCJKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
