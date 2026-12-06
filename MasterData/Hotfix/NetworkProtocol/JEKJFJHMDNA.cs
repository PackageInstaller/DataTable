using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JEKJFJHMDNA : IMessage<JEKJFJHMDNA>, IMessage, IEquatable<JEKJFJHMDNA>, IDeepCloneable<JEKJFJHMDNA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JEKJFJHMDNA> MMNJJHHIGGP = new MessageParser<JEKJFJHMDNA>(() => new JEKJFJHMDNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

	public const int DGCFEKDPCGF = 3;

	private uint KFJGJLMFAFP;

	public const int FDKHLMIMDFN = 4;

	private uint KNMOEHPGIFE;

	public const int OGLAIJFCCMC = 5;

	private uint DKPKAHOMFFC;

	public const int IACFADAFLIG = 6;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int EEEFLCPMGCN = 7;

	private uint FELEMODOOID;

	public const int NLHDCGOBLIB = 8;

	private uint IPFKOMBPCLP;

	public const int AGKACFFOMEG = 9;

	private uint INNCKILGHPN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JEKJFJHMDNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(50);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NJPHIOHJBJJ
	{
		get
		{
			return KFJGJLMFAFP;
		}
		set
		{
			KFJGJLMFAFP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPLPIFDAPIE
	{
		get
		{
			return IPFKOMBPCLP;
		}
		set
		{
			IPFKOMBPCLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (NJPHIOHJBJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NJPHIOHJBJJ);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		if (HIBMFKMOFGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HIBMFKMOFGD);
		}
		if (BPLPIFDAPIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BPLPIFDAPIE);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (NJPHIOHJBJJ != 0)
		{
			num ^= NJPHIOHJBJJ.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		if (HIBMFKMOFGD != 0)
		{
			num ^= HIBMFKMOFGD.GetHashCode();
		}
		if (BPLPIFDAPIE != 0)
		{
			num ^= BPLPIFDAPIE.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 24u:
				NJPHIOHJBJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				HIBMFKMOFGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BPLPIFDAPIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (NJPHIOHJBJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJPHIOHJBJJ);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		if (HIBMFKMOFGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIBMFKMOFGD);
		}
		if (BPLPIFDAPIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPLPIFDAPIE);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JEKJFJHMDNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (NJPHIOHJBJJ != FAGMGGJEEDO.NJPHIOHJBJJ)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (HIBMFKMOFGD != FAGMGGJEEDO.HIBMFKMOFGD)
		{
			return false;
		}
		if (BPLPIFDAPIE != FAGMGGJEEDO.BPLPIFDAPIE)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JEKJFJHMDNA(JEKJFJHMDNA FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KFJGJLMFAFP = FAGMGGJEEDO.KFJGJLMFAFP;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		FELEMODOOID = FAGMGGJEEDO.FELEMODOOID;
		IPFKOMBPCLP = FAGMGGJEEDO.IPFKOMBPCLP;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JEKJFJHMDNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			if (FAGMGGJEEDO.NJPHIOHJBJJ != 0)
			{
				NJPHIOHJBJJ = FAGMGGJEEDO.NJPHIOHJBJJ;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
			{
				OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
			}
			if (FAGMGGJEEDO.HIBMFKMOFGD != 0)
			{
				HIBMFKMOFGD = FAGMGGJEEDO.HIBMFKMOFGD;
			}
			if (FAGMGGJEEDO.BPLPIFDAPIE != 0)
			{
				BPLPIFDAPIE = FAGMGGJEEDO.BPLPIFDAPIE;
			}
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12190u;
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
		return Equals(FAGMGGJEEDO as JEKJFJHMDNA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JEKJFJHMDNA Clone()
	{
		return new JEKJFJHMDNA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JEKJFJHMDNA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
