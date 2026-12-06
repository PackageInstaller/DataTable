using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FBMBGPAOFEG : IMessage<FBMBGPAOFEG>, IMessage, IEquatable<FBMBGPAOFEG>, IDeepCloneable<FBMBGPAOFEG>, IBufferMessage
{
	private static readonly MessageParser<FBMBGPAOFEG> MMNJJHHIGGP = new MessageParser<FBMBGPAOFEG>(() => new FBMBGPAOFEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHLPGLMLKEG = 1;

	private uint AFIEKLAFENK;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int DACPKBFJEJK = 3;

	private uint BFPKBMJMIMO;

	public const int LKMFBFFEDAK = 4;

	private uint JIBLHLBHOCC;

	public const int DLGLBLBPFNP = 5;

	private uint HLOHLCDGMDN;

	public const int KENONGHDBAP = 6;

	private uint FNMFCMADMCE;

	public const int PMKFGMNOHNA = 7;

	private uint BOPJJMDPJNJ;

	public const int EEEFLCPMGCN = 8;

	private uint FELEMODOOID;

	public const int DDFDBNDJAMA = 9;

	private uint AJKNLAIIMND;

	public const int OGLAIJFCCMC = 11;

	private uint DKPKAHOMFFC;

	public const int EOEDNLPKEPN = 12;

	private EAMNLOIIHAM GDIMJDDPNKK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FBMBGPAOFEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(198);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAHBPMFMOFJ
	{
		get
		{
			return FNMFCMADMCE;
		}
		set
		{
			FNMFCMADMCE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FPKMFENGMCB
	{
		get
		{
			return BOPJJMDPJNJ;
		}
		set
		{
			BOPJJMDPJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HIBMFKMOFGD
	{
		get
		{
			return FELEMODOOID;
		}
		set
		{
			FELEMODOOID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAMNLOIIHAM OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (BAHBPMFMOFJ != 0)
		{
			num ^= BAHBPMFMOFJ.GetHashCode();
		}
		if (FPKMFENGMCB != 0)
		{
			num ^= FPKMFENGMCB.GetHashCode();
		}
		if (HIBMFKMOFGD != 0)
		{
			num ^= HIBMFKMOFGD.GetHashCode();
		}
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (OBCNKHDDCMM != EAMNLOIIHAM.Default)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBMBGPAOFEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
		{
			return false;
		}
		if (FPKMFENGMCB != FAGMGGJEEDO.FPKMFENGMCB)
		{
			return false;
		}
		if (HIBMFKMOFGD != FAGMGGJEEDO.HIBMFKMOFGD)
		{
			return false;
		}
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBMBGPAOFEG Clone()
	{
		return new FBMBGPAOFEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBMBGPAOFEG()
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
	public void MergeFrom(FBMBGPAOFEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
			{
				BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
			}
			if (FAGMGGJEEDO.FPKMFENGMCB != 0)
			{
				FPKMFENGMCB = FAGMGGJEEDO.FPKMFENGMCB;
			}
			if (FAGMGGJEEDO.HIBMFKMOFGD != 0)
			{
				HIBMFKMOFGD = FAGMGGJEEDO.HIBMFKMOFGD;
			}
			if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
			{
				NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
			}
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != EAMNLOIIHAM.Default)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FPKMFENGMCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HIBMFKMOFGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OBCNKHDDCMM = (EAMNLOIIHAM)NJLELAOLJLP.ReadEnum();
				break;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMFENGMCB);
		}
		if (HIBMFKMOFGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIBMFKMOFGD);
		}
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (OBCNKHDDCMM != EAMNLOIIHAM.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBCNKHDDCMM);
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
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (BAHBPMFMOFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FPKMFENGMCB);
		}
		if (HIBMFKMOFGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HIBMFKMOFGD);
		}
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (OBCNKHDDCMM != EAMNLOIIHAM.Default)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteEnum((int)OBCNKHDDCMM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBMBGPAOFEG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBMBGPAOFEG(FBMBGPAOFEG FAGMGGJEEDO)
		: this()
	{
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		BOPJJMDPJNJ = FAGMGGJEEDO.BOPJJMDPJNJ;
		FELEMODOOID = FAGMGGJEEDO.FELEMODOOID;
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
