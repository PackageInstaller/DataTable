using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GACLFGBHEID : IMessage<GACLFGBHEID>, IMessage, IEquatable<GACLFGBHEID>, IDeepCloneable<GACLFGBHEID>, IBufferMessage
{
	private static readonly MessageParser<GACLFGBHEID> MMNJJHHIGGP = new MessageParser<GACLFGBHEID>(() => new GACLFGBHEID());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int EGJBEPPDFNO = 2;

	private uint FIPMGOHKOIE;

	public const int MKCDGODKMMK = 3;

	private uint PBMANFBCEDG;

	public const int KBCJEHBLHAK = 4;

	private uint DKDKIKMKAJP;

	public const int PMLFBHCIGCP = 5;

	private uint JHIJJAHMBNM;

	public const int AFMGCGHNBNM = 6;

	private uint MFIBODAELMF;

	public const int FDEBEPOHFNO = 7;

	private uint JNGLJKJPCBC;

	public const int MCOLOAKGPNL = 8;

	private uint EPDINGEEPHP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GACLFGBHEID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(189);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FFGLDFHPLLD
	{
		get
		{
			return FIPMGOHKOIE;
		}
		set
		{
			FIPMGOHKOIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMNOBEHDMCE
	{
		get
		{
			return PBMANFBCEDG;
		}
		set
		{
			PBMANFBCEDG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MHLBFDCIHJG
	{
		get
		{
			return DKDKIKMKAJP;
		}
		set
		{
			DKDKIKMKAJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MANKKAENDCP
	{
		get
		{
			return JHIJJAHMBNM;
		}
		set
		{
			JHIJJAHMBNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IAMFHLFFAJN
	{
		get
		{
			return MFIBODAELMF;
		}
		set
		{
			MFIBODAELMF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JEDPICLPOKM
	{
		get
		{
			return JNGLJKJPCBC;
		}
		set
		{
			JNGLJKJPCBC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLLHGLECLML
	{
		get
		{
			return EPDINGEEPHP;
		}
		set
		{
			EPDINGEEPHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GACLFGBHEID()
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
	public GACLFGBHEID Clone()
	{
		return new GACLFGBHEID(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GACLFGBHEID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (FFGLDFHPLLD != FAGMGGJEEDO.FFGLDFHPLLD)
		{
			return false;
		}
		if (FMNOBEHDMCE != FAGMGGJEEDO.FMNOBEHDMCE)
		{
			return false;
		}
		if (MHLBFDCIHJG != FAGMGGJEEDO.MHLBFDCIHJG)
		{
			return false;
		}
		if (MANKKAENDCP != FAGMGGJEEDO.MANKKAENDCP)
		{
			return false;
		}
		if (IAMFHLFFAJN != FAGMGGJEEDO.IAMFHLFFAJN)
		{
			return false;
		}
		if (JEDPICLPOKM != FAGMGGJEEDO.JEDPICLPOKM)
		{
			return false;
		}
		if (HLLHGLECLML != FAGMGGJEEDO.HLLHGLECLML)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GACLFGBHEID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.FFGLDFHPLLD != 0)
			{
				FFGLDFHPLLD = FAGMGGJEEDO.FFGLDFHPLLD;
			}
			if (FAGMGGJEEDO.FMNOBEHDMCE != 0)
			{
				FMNOBEHDMCE = FAGMGGJEEDO.FMNOBEHDMCE;
			}
			if (FAGMGGJEEDO.MHLBFDCIHJG != 0)
			{
				MHLBFDCIHJG = FAGMGGJEEDO.MHLBFDCIHJG;
			}
			if (FAGMGGJEEDO.MANKKAENDCP != 0)
			{
				MANKKAENDCP = FAGMGGJEEDO.MANKKAENDCP;
			}
			if (FAGMGGJEEDO.IAMFHLFFAJN != 0)
			{
				IAMFHLFFAJN = FAGMGGJEEDO.IAMFHLFFAJN;
			}
			if (FAGMGGJEEDO.JEDPICLPOKM != 0)
			{
				JEDPICLPOKM = FAGMGGJEEDO.JEDPICLPOKM;
			}
			if (FAGMGGJEEDO.HLLHGLECLML != 0)
			{
				HLLHGLECLML = FAGMGGJEEDO.HLLHGLECLML;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GACLFGBHEID);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (FFGLDFHPLLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFGLDFHPLLD);
		}
		if (FMNOBEHDMCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMNOBEHDMCE);
		}
		if (MHLBFDCIHJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MHLBFDCIHJG);
		}
		if (MANKKAENDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MANKKAENDCP);
		}
		if (IAMFHLFFAJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IAMFHLFFAJN);
		}
		if (JEDPICLPOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JEDPICLPOKM);
		}
		if (HLLHGLECLML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HLLHGLECLML);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (FFGLDFHPLLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFGLDFHPLLD);
		}
		if (FMNOBEHDMCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMNOBEHDMCE);
		}
		if (MHLBFDCIHJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHLBFDCIHJG);
		}
		if (MANKKAENDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MANKKAENDCP);
		}
		if (IAMFHLFFAJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAMFHLFFAJN);
		}
		if (JEDPICLPOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEDPICLPOKM);
		}
		if (HLLHGLECLML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLLHGLECLML);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GACLFGBHEID(GACLFGBHEID FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FIPMGOHKOIE = FAGMGGJEEDO.FIPMGOHKOIE;
		PBMANFBCEDG = FAGMGGJEEDO.PBMANFBCEDG;
		DKDKIKMKAJP = FAGMGGJEEDO.DKDKIKMKAJP;
		JHIJJAHMBNM = FAGMGGJEEDO.JHIJJAHMBNM;
		MFIBODAELMF = FAGMGGJEEDO.MFIBODAELMF;
		JNGLJKJPCBC = FAGMGGJEEDO.JNGLJKJPCBC;
		EPDINGEEPHP = FAGMGGJEEDO.EPDINGEEPHP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (FFGLDFHPLLD != 0)
		{
			num ^= FFGLDFHPLLD.GetHashCode();
		}
		if (FMNOBEHDMCE != 0)
		{
			num ^= FMNOBEHDMCE.GetHashCode();
		}
		if (MHLBFDCIHJG != 0)
		{
			num ^= MHLBFDCIHJG.GetHashCode();
		}
		if (MANKKAENDCP != 0)
		{
			num ^= MANKKAENDCP.GetHashCode();
		}
		if (IAMFHLFFAJN != 0)
		{
			num ^= IAMFHLFFAJN.GetHashCode();
		}
		if (JEDPICLPOKM != 0)
		{
			num ^= JEDPICLPOKM.GetHashCode();
		}
		if (HLLHGLECLML != 0)
		{
			num ^= HLLHGLECLML.GetHashCode();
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FFGLDFHPLLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FMNOBEHDMCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MHLBFDCIHJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MANKKAENDCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IAMFHLFFAJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JEDPICLPOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HLLHGLECLML = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
