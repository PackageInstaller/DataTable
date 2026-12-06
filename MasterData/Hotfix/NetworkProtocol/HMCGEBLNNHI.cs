using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HMCGEBLNNHI : IMessage<HMCGEBLNNHI>, IMessage, IEquatable<HMCGEBLNNHI>, IDeepCloneable<HMCGEBLNNHI>, IBufferMessage
{
	private static readonly MessageParser<HMCGEBLNNHI> MMNJJHHIGGP = new MessageParser<HMCGEBLNNHI>(() => new HMCGEBLNNHI());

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

	private ulong FELEMODOOID;

	public const int OBKLCNDHEBC = 9;

	private uint AFDAKIJFIGB;

	public const int BCPKCEDHGGJ = 10;

	private uint EGLNNNHHNDL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HMCGEBLNNHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssDarkzoneReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong HIBMFKMOFGD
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JMMBCAFFMFE
	{
		get
		{
			return AFDAKIJFIGB;
		}
		set
		{
			AFDAKIJFIGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IMCLHANGPAJ
	{
		get
		{
			return EGLNNNHHNDL;
		}
		set
		{
			EGLNNNHHNDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMCGEBLNNHI FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.HIBMFKMOFGD != 0L)
			{
				HIBMFKMOFGD = FAGMGGJEEDO.HIBMFKMOFGD;
			}
			if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
			{
				JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
			}
			if (FAGMGGJEEDO.IMCLHANGPAJ != 0)
			{
				IMCLHANGPAJ = FAGMGGJEEDO.IMCLHANGPAJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (HIBMFKMOFGD != 0L)
		{
			num ^= HIBMFKMOFGD.GetHashCode();
		}
		if (JMMBCAFFMFE != 0)
		{
			num ^= JMMBCAFFMFE.GetHashCode();
		}
		if (IMCLHANGPAJ != 0)
		{
			num ^= IMCLHANGPAJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMCGEBLNNHI(HMCGEBLNNHI FAGMGGJEEDO)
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
		AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
		EGLNNNHHNDL = FAGMGGJEEDO.EGLNNNHHNDL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMCGEBLNNHI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (HIBMFKMOFGD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt64(HIBMFKMOFGD);
		}
		if (JMMBCAFFMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
		}
		if (IMCLHANGPAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IMCLHANGPAJ);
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
				HIBMFKMOFGD = NJLELAOLJLP.ReadUInt64();
				break;
			case 72u:
				JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IMCLHANGPAJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (HIBMFKMOFGD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HIBMFKMOFGD);
		}
		if (JMMBCAFFMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
		}
		if (IMCLHANGPAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMCLHANGPAJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMCGEBLNNHI()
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
	public bool Equals(HMCGEBLNNHI FAGMGGJEEDO)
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
		if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
		{
			return false;
		}
		if (IMCLHANGPAJ != FAGMGGJEEDO.IMCLHANGPAJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMCGEBLNNHI Clone()
	{
		return new HMCGEBLNNHI(this);
	}
}
