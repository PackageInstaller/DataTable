using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IIKOOMLEPFI : IMessage<IIKOOMLEPFI>, IMessage, IEquatable<IIKOOMLEPFI>, IDeepCloneable<IIKOOMLEPFI>, IBufferMessage
{
	private static readonly MessageParser<IIKOOMLEPFI> MMNJJHHIGGP = new MessageParser<IIKOOMLEPFI>(() => new IIKOOMLEPFI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int OANJDNCLLAM = 2;

	private uint PHNGNDPCFFA;

	public const int LFICDCOHGLF = 3;

	private static readonly FieldCodec<uint> HDALNKPLPJK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KECKOODOAJP = new RepeatedField<uint>();

	public const int MDOOPFILICG = 4;

	private static readonly FieldCodec<uint> FPNNHLABOHG = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EIOMGOONHIO = new RepeatedField<uint>();

	public const int OGLAIJFCCMC = 5;

	private uint DKPKAHOMFFC;

	public const int LDFIIGCIDEO = 6;

	private static readonly MapField<uint, PBDLLBOKHMJ>.Codec DECFMFKKGKF = new MapField<uint, PBDLLBOKHMJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PBDLLBOKHMJ.IDHIIDONIOL), 50u);

	private readonly MapField<uint, PBDLLBOKHMJ> HKECDHCGELD = new MapField<uint, PBDLLBOKHMJ>();

	public const int JEOOLOGJFFE = 7;

	private static readonly MapField<uint, CEIFHFJPLJE>.Codec IAMLLFKDDKF = new MapField<uint, CEIFHFJPLJE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEIFHFJPLJE.IDHIIDONIOL), 58u);

	private readonly MapField<uint, CEIFHFJPLJE> ANMFMBJAFBA = new MapField<uint, CEIFHFJPLJE>();

	public const int MBNDCMPCFHG = 8;

	private long PEFPEMBLBJP;

	public const int AFIJIOEAPEN = 9;

	private static readonly MapField<uint, uint>.Codec KALCKLJPECA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> ILCHINKMOKL = new MapField<uint, uint>();

	public const int FPKJGMFJIID = 10;

	private uint PJKNLKLMBEO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IIKOOMLEPFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint APDEAGJFCDI
	{
		get
		{
			return PHNGNDPCFFA;
		}
		set
		{
			PHNGNDPCFFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CONMKNPOAPA => KECKOODOAJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JOBBNHLDMJI => EIOMGOONHIO;

	[DebuggerNonUserCode]
	[Obsolete]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PBDLLBOKHMJ> LBBACHGDOPE => HKECDHCGELD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CEIFHFJPLJE> FACMIBLKGMI => ANMFMBJAFBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GJLNEMPNKMF
	{
		get
		{
			return PEFPEMBLBJP;
		}
		set
		{
			PEFPEMBLBJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AONLHJDAHMN => ILCHINKMOKL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IIKOOMLEPFI(IIKOOMLEPFI FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		EIOMGOONHIO = FAGMGGJEEDO.EIOMGOONHIO.Clone();
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		HKECDHCGELD = FAGMGGJEEDO.HKECDHCGELD.Clone();
		ANMFMBJAFBA = FAGMGGJEEDO.ANMFMBJAFBA.Clone();
		PEFPEMBLBJP = FAGMGGJEEDO.PEFPEMBLBJP;
		ILCHINKMOKL = FAGMGGJEEDO.ILCHINKMOKL.Clone();
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				APDEAGJFCDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, HDALNKPLPJK);
				break;
			case 32u:
			case 34u:
				EIOMGOONHIO.AddEntriesFrom(ref NJLELAOLJLP, FPNNHLABOHG);
				break;
			case 40u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				HKECDHCGELD.AddEntriesFrom(ref NJLELAOLJLP, DECFMFKKGKF);
				break;
			case 58u:
				ANMFMBJAFBA.AddEntriesFrom(ref NJLELAOLJLP, IAMLLFKDDKF);
				break;
			case 64u:
				GJLNEMPNKMF = NJLELAOLJLP.ReadInt64();
				break;
			case 74u:
				ILCHINKMOKL.AddEntriesFrom(ref NJLELAOLJLP, KALCKLJPECA);
				break;
			case 80u:
				JIPCCPADALL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (APDEAGJFCDI != 0)
		{
			num ^= APDEAGJFCDI.GetHashCode();
		}
		num ^= KECKOODOAJP.GetHashCode();
		num ^= EIOMGOONHIO.GetHashCode();
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		num ^= LBBACHGDOPE.GetHashCode();
		num ^= FACMIBLKGMI.GetHashCode();
		if (GJLNEMPNKMF != 0L)
		{
			num ^= GJLNEMPNKMF.GetHashCode();
		}
		num ^= AONLHJDAHMN.GetHashCode();
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (APDEAGJFCDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(APDEAGJFCDI);
		}
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, HDALNKPLPJK);
		EIOMGOONHIO.WriteTo(ref PIDKCNDGKEF, FPNNHLABOHG);
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		HKECDHCGELD.WriteTo(ref PIDKCNDGKEF, DECFMFKKGKF);
		ANMFMBJAFBA.WriteTo(ref PIDKCNDGKEF, IAMLLFKDDKF);
		if (GJLNEMPNKMF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(GJLNEMPNKMF);
		}
		ILCHINKMOKL.WriteTo(ref PIDKCNDGKEF, KALCKLJPECA);
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JIPCCPADALL);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (APDEAGJFCDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APDEAGJFCDI);
		}
		num += KECKOODOAJP.CalculateSize(HDALNKPLPJK);
		num += EIOMGOONHIO.CalculateSize(FPNNHLABOHG);
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		num += HKECDHCGELD.CalculateSize(DECFMFKKGKF);
		num += ANMFMBJAFBA.CalculateSize(IAMLLFKDDKF);
		if (GJLNEMPNKMF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GJLNEMPNKMF);
		}
		num += ILCHINKMOKL.CalculateSize(KALCKLJPECA);
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCCPADALL);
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
		return Equals(FAGMGGJEEDO as IIKOOMLEPFI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IIKOOMLEPFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.APDEAGJFCDI != 0)
			{
				APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
			}
			KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
			EIOMGOONHIO.Add(FAGMGGJEEDO.EIOMGOONHIO);
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			HKECDHCGELD.Add(FAGMGGJEEDO.HKECDHCGELD);
			ANMFMBJAFBA.Add(FAGMGGJEEDO.ANMFMBJAFBA);
			if (FAGMGGJEEDO.GJLNEMPNKMF != 0L)
			{
				GJLNEMPNKMF = FAGMGGJEEDO.GJLNEMPNKMF;
			}
			ILCHINKMOKL.Add(FAGMGGJEEDO.ILCHINKMOKL);
			if (FAGMGGJEEDO.JIPCCPADALL != 0)
			{
				JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IIKOOMLEPFI Clone()
	{
		return new IIKOOMLEPFI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IIKOOMLEPFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (APDEAGJFCDI != FAGMGGJEEDO.APDEAGJFCDI)
		{
			return false;
		}
		if (!KECKOODOAJP.Equals(FAGMGGJEEDO.KECKOODOAJP))
		{
			return false;
		}
		if (!EIOMGOONHIO.Equals(FAGMGGJEEDO.EIOMGOONHIO))
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (!LBBACHGDOPE.Equals(FAGMGGJEEDO.LBBACHGDOPE))
		{
			return false;
		}
		if (!FACMIBLKGMI.Equals(FAGMGGJEEDO.FACMIBLKGMI))
		{
			return false;
		}
		if (GJLNEMPNKMF != FAGMGGJEEDO.GJLNEMPNKMF)
		{
			return false;
		}
		if (!AONLHJDAHMN.Equals(FAGMGGJEEDO.AONLHJDAHMN))
		{
			return false;
		}
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IIKOOMLEPFI()
	{
	}
}
