using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BJADBDPOHIK : IMessage<BJADBDPOHIK>, IMessage, IEquatable<BJADBDPOHIK>, IDeepCloneable<BJADBDPOHIK>, IBufferMessage
{
	private static readonly MessageParser<BJADBDPOHIK> MMNJJHHIGGP = new MessageParser<BJADBDPOHIK>(() => new BJADBDPOHIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FHEDDIPHMOK = 1;

	private uint BOMKPFABMNB;

	public const int DACPKBFJEJK = 2;

	private uint BFPKBMJMIMO;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int PNOFBLHLOIM = 4;

	private uint ENGLNJNNAOJ;

	public const int NJNBDDADDHJ = 5;

	private uint HDHDIHOJCLB;

	public const int LGEHFHPMIOJ = 6;

	private uint IIHPEJHPIIN;

	public const int LGJGEALGIBK = 7;

	private uint JCGGNJMJEHE;

	public const int FBOJOEFMBEL = 8;

	private uint BGIJNLNIJJF;

	public const int LMJMLKLNLDF = 9;

	private uint EADCDMIFNFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJADBDPOHIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(146);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KGKBBHMKDGP
	{
		get
		{
			return BOMKPFABMNB;
		}
		set
		{
			BOMKPFABMNB = value;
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
	public uint OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IBOEKFHPGGA
	{
		get
		{
			return HDHDIHOJCLB;
		}
		set
		{
			HDHDIHOJCLB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint POGGBKEHJGF
	{
		get
		{
			return IIHPEJHPIIN;
		}
		set
		{
			IIHPEJHPIIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFDJFJODPBD
	{
		get
		{
			return BGIJNLNIJJF;
		}
		set
		{
			BGIJNLNIJJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AJEGFCEGMKB
	{
		get
		{
			return EADCDMIFNFH;
		}
		set
		{
			EADCDMIFNFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KGKBBHMKDGP != 0)
		{
			num ^= KGKBBHMKDGP.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OFCHBADIANN != 0)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (IBOEKFHPGGA != 0)
		{
			num ^= IBOEKFHPGGA.GetHashCode();
		}
		if (POGGBKEHJGF != 0)
		{
			num ^= POGGBKEHJGF.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (PFDJFJODPBD != 0)
		{
			num ^= PFDJFJODPBD.GetHashCode();
		}
		if (AJEGFCEGMKB != 0)
		{
			num ^= AJEGFCEGMKB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BJADBDPOHIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KGKBBHMKDGP != FAGMGGJEEDO.KGKBBHMKDGP)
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
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (IBOEKFHPGGA != FAGMGGJEEDO.IBOEKFHPGGA)
		{
			return false;
		}
		if (POGGBKEHJGF != FAGMGGJEEDO.POGGBKEHJGF)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (PFDJFJODPBD != FAGMGGJEEDO.PFDJFJODPBD)
		{
			return false;
		}
		if (AJEGFCEGMKB != FAGMGGJEEDO.AJEGFCEGMKB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJADBDPOHIK(BJADBDPOHIK FAGMGGJEEDO)
		: this()
	{
		BOMKPFABMNB = FAGMGGJEEDO.BOMKPFABMNB;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		HDHDIHOJCLB = FAGMGGJEEDO.HDHDIHOJCLB;
		IIHPEJHPIIN = FAGMGGJEEDO.IIHPEJHPIIN;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		BGIJNLNIJJF = FAGMGGJEEDO.BGIJNLNIJJF;
		EADCDMIFNFH = FAGMGGJEEDO.EADCDMIFNFH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJADBDPOHIK Clone()
	{
		return new BJADBDPOHIK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KGKBBHMKDGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KGKBBHMKDGP);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OFCHBADIANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OFCHBADIANN);
		}
		if (IBOEKFHPGGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IBOEKFHPGGA);
		}
		if (POGGBKEHJGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(POGGBKEHJGF);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (PFDJFJODPBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PFDJFJODPBD);
		}
		if (AJEGFCEGMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AJEGFCEGMKB);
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
		if (KGKBBHMKDGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGKBBHMKDGP);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OFCHBADIANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFCHBADIANN);
		}
		if (IBOEKFHPGGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBOEKFHPGGA);
		}
		if (POGGBKEHJGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POGGBKEHJGF);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (PFDJFJODPBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFDJFJODPBD);
		}
		if (AJEGFCEGMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJEGFCEGMKB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJADBDPOHIK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public BJADBDPOHIK()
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
	public void MergeFrom(BJADBDPOHIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KGKBBHMKDGP != 0)
			{
				KGKBBHMKDGP = FAGMGGJEEDO.KGKBBHMKDGP;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != 0)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.IBOEKFHPGGA != 0)
			{
				IBOEKFHPGGA = FAGMGGJEEDO.IBOEKFHPGGA;
			}
			if (FAGMGGJEEDO.POGGBKEHJGF != 0)
			{
				POGGBKEHJGF = FAGMGGJEEDO.POGGBKEHJGF;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.PFDJFJODPBD != 0)
			{
				PFDJFJODPBD = FAGMGGJEEDO.PFDJFJODPBD;
			}
			if (FAGMGGJEEDO.AJEGFCEGMKB != 0)
			{
				AJEGFCEGMKB = FAGMGGJEEDO.AJEGFCEGMKB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				KGKBBHMKDGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OFCHBADIANN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IBOEKFHPGGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				POGGBKEHJGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PFDJFJODPBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AJEGFCEGMKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
