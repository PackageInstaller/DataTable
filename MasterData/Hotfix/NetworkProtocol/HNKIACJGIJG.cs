using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HNKIACJGIJG : IMessage<HNKIACJGIJG>, IMessage, IEquatable<HNKIACJGIJG>, IDeepCloneable<HNKIACJGIJG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HNKIACJGIJG> MMNJJHHIGGP = new MessageParser<HNKIACJGIJG>(() => new HNKIACJGIJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FMHMCJBHDFE = 1;

	private uint LOCEMOIDIOG;

	public const int FCFHNHEFDCB = 2;

	private bool KGNKFBJLCMM;

	public const int EPLHFDHFLKP = 3;

	private AACKFODDAAE MBANDIFCICE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HNKIACJGIJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CIJDKNMHBAE
	{
		get
		{
			return KGNKFBJLCMM;
		}
		set
		{
			KGNKFBJLCMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AACKFODDAAE CDABLBDLAFE
	{
		get
		{
			return MBANDIFCICE;
		}
		set
		{
			MBANDIFCICE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		if (CIJDKNMHBAE)
		{
			num ^= CIJDKNMHBAE.GetHashCode();
		}
		if (MBANDIFCICE != null)
		{
			num ^= CDABLBDLAFE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CIJDKNMHBAE = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				if (MBANDIFCICE == null)
				{
					CDABLBDLAFE = new AACKFODDAAE();
				}
				NJLELAOLJLP.ReadMessage(CDABLBDLAFE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNKIACJGIJG Clone()
	{
		return new HNKIACJGIJG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNKIACJGIJG(HNKIACJGIJG FAGMGGJEEDO)
		: this()
	{
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		KGNKFBJLCMM = FAGMGGJEEDO.KGNKFBJLCMM;
		MBANDIFCICE = ((FAGMGGJEEDO.MBANDIFCICE != null) ? FAGMGGJEEDO.MBANDIFCICE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HNKIACJGIJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (CIJDKNMHBAE != FAGMGGJEEDO.CIJDKNMHBAE)
		{
			return false;
		}
		if (!object.Equals(CDABLBDLAFE, FAGMGGJEEDO.CDABLBDLAFE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10215u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNKIACJGIJG()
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
		return Equals(FAGMGGJEEDO as HNKIACJGIJG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HNKIACJGIJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
		{
			PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
		}
		if (FAGMGGJEEDO.CIJDKNMHBAE)
		{
			CIJDKNMHBAE = FAGMGGJEEDO.CIJDKNMHBAE;
		}
		if (FAGMGGJEEDO.MBANDIFCICE != null)
		{
			if (MBANDIFCICE == null)
			{
				CDABLBDLAFE = new AACKFODDAAE();
			}
			CDABLBDLAFE.MergeFrom(FAGMGGJEEDO.CDABLBDLAFE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		if (CIJDKNMHBAE)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CIJDKNMHBAE);
		}
		if (MBANDIFCICE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CDABLBDLAFE);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		if (CIJDKNMHBAE)
		{
			num += 2;
		}
		if (MBANDIFCICE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDABLBDLAFE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
