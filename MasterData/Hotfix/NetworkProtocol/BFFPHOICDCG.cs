using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BFFPHOICDCG : IMessage<BFFPHOICDCG>, IMessage, IEquatable<BFFPHOICDCG>, IDeepCloneable<BFFPHOICDCG>, IBufferMessage
{
	private static readonly MessageParser<BFFPHOICDCG> MMNJJHHIGGP = new MessageParser<BFFPHOICDCG>(() => new BFFPHOICDCG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LDCJJIPABOD = 1;

	private uint HLOGHMPOAAB;

	public const int MMAKHMAKNBF = 2;

	private static readonly MapField<uint, uint>.Codec DAEIKDELPCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> CFEGEPHEIAC = new MapField<uint, uint>();

	public const int HPMGDLBHEIN = 3;

	private static readonly MapField<uint, uint>.Codec JGOGAKHAGLB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> FNLMMFOFELG = new MapField<uint, uint>();

	public const int DNHJDABJCGI = 4;

	private static readonly MapField<uint, LIANPEFAGGO>.Codec DNEJHMHJKIL = new MapField<uint, LIANPEFAGGO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LIANPEFAGGO.IDHIIDONIOL), 34u);

	private readonly MapField<uint, LIANPEFAGGO> JHKCNIKMPNP = new MapField<uint, LIANPEFAGGO>();

	public const int NEDFFGLNCEI = 5;

	private static readonly MapField<uint, uint>.Codec JLBLMCILOAG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> JACCKLIHFMM = new MapField<uint, uint>();

	public const int OEJGECFMCOE = 6;

	private static readonly MapField<uint, NDPEGOMGDOJ>.Codec JHJDPHGNOOO = new MapField<uint, NDPEGOMGDOJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NDPEGOMGDOJ.IDHIIDONIOL), 50u);

	private readonly MapField<uint, NDPEGOMGDOJ> ACOGPALPAFG = new MapField<uint, NDPEGOMGDOJ>();

	public const int INGLMEBEGCF = 7;

	private long JFHALLJNKCB;

	public const int AACMHBKCNPM = 8;

	private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BFFPHOICDCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FENBEKGPODJ
	{
		get
		{
			return HLOGHMPOAAB;
		}
		set
		{
			HLOGHMPOAAB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HOIDABPGLNH => CFEGEPHEIAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KFCEBCGFPNH => FNLMMFOFELG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LIANPEFAGGO> GAKGOHOKPGK => JHKCNIKMPNP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> ILIMEMCBNJA => JACCKLIHFMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NDPEGOMGDOJ> PBOAIIHLMIN => ACOGPALPAFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long APDNPNIFAOL
	{
		get
		{
			return JFHALLJNKCB;
		}
		set
		{
			JFHALLJNKCB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFFPHOICDCG(BFFPHOICDCG FAGMGGJEEDO)
		: this()
	{
		HLOGHMPOAAB = FAGMGGJEEDO.HLOGHMPOAAB;
		CFEGEPHEIAC = FAGMGGJEEDO.CFEGEPHEIAC.Clone();
		FNLMMFOFELG = FAGMGGJEEDO.FNLMMFOFELG.Clone();
		JHKCNIKMPNP = FAGMGGJEEDO.JHKCNIKMPNP.Clone();
		JACCKLIHFMM = FAGMGGJEEDO.JACCKLIHFMM.Clone();
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG.Clone();
		JFHALLJNKCB = FAGMGGJEEDO.JFHALLJNKCB;
		IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFFPHOICDCG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFFPHOICDCG Clone()
	{
		return new BFFPHOICDCG(this);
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
				FENBEKGPODJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CFEGEPHEIAC.AddEntriesFrom(ref NJLELAOLJLP, DAEIKDELPCE);
				break;
			case 26u:
				FNLMMFOFELG.AddEntriesFrom(ref NJLELAOLJLP, JGOGAKHAGLB);
				break;
			case 34u:
				JHKCNIKMPNP.AddEntriesFrom(ref NJLELAOLJLP, DNEJHMHJKIL);
				break;
			case 42u:
				JACCKLIHFMM.AddEntriesFrom(ref NJLELAOLJLP, JLBLMCILOAG);
				break;
			case 50u:
				ACOGPALPAFG.AddEntriesFrom(ref NJLELAOLJLP, JHJDPHGNOOO);
				break;
			case 56u:
				APDNPNIFAOL = NJLELAOLJLP.ReadInt64();
				break;
			case 66u:
				IIIKIBNAAOF.AddEntriesFrom(ref NJLELAOLJLP, GMNOLDLCCGN);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FENBEKGPODJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FENBEKGPODJ);
		}
		CFEGEPHEIAC.WriteTo(ref PIDKCNDGKEF, DAEIKDELPCE);
		FNLMMFOFELG.WriteTo(ref PIDKCNDGKEF, JGOGAKHAGLB);
		JHKCNIKMPNP.WriteTo(ref PIDKCNDGKEF, DNEJHMHJKIL);
		JACCKLIHFMM.WriteTo(ref PIDKCNDGKEF, JLBLMCILOAG);
		ACOGPALPAFG.WriteTo(ref PIDKCNDGKEF, JHJDPHGNOOO);
		if (APDNPNIFAOL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(APDNPNIFAOL);
		}
		IIIKIBNAAOF.WriteTo(ref PIDKCNDGKEF, GMNOLDLCCGN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BFFPHOICDCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FENBEKGPODJ != FAGMGGJEEDO.FENBEKGPODJ)
		{
			return false;
		}
		if (!HOIDABPGLNH.Equals(FAGMGGJEEDO.HOIDABPGLNH))
		{
			return false;
		}
		if (!KFCEBCGFPNH.Equals(FAGMGGJEEDO.KFCEBCGFPNH))
		{
			return false;
		}
		if (!GAKGOHOKPGK.Equals(FAGMGGJEEDO.GAKGOHOKPGK))
		{
			return false;
		}
		if (!ILIMEMCBNJA.Equals(FAGMGGJEEDO.ILIMEMCBNJA))
		{
			return false;
		}
		if (!PBOAIIHLMIN.Equals(FAGMGGJEEDO.PBOAIIHLMIN))
		{
			return false;
		}
		if (APDNPNIFAOL != FAGMGGJEEDO.APDNPNIFAOL)
		{
			return false;
		}
		if (!NEJLHJBCNNK.Equals(FAGMGGJEEDO.NEJLHJBCNNK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFFPHOICDCG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FENBEKGPODJ != 0)
		{
			num ^= FENBEKGPODJ.GetHashCode();
		}
		num ^= HOIDABPGLNH.GetHashCode();
		num ^= KFCEBCGFPNH.GetHashCode();
		num ^= GAKGOHOKPGK.GetHashCode();
		num ^= ILIMEMCBNJA.GetHashCode();
		num ^= PBOAIIHLMIN.GetHashCode();
		if (APDNPNIFAOL != 0L)
		{
			num ^= APDNPNIFAOL.GetHashCode();
		}
		num ^= NEJLHJBCNNK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FENBEKGPODJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FENBEKGPODJ);
		}
		num += CFEGEPHEIAC.CalculateSize(DAEIKDELPCE);
		num += FNLMMFOFELG.CalculateSize(JGOGAKHAGLB);
		num += JHKCNIKMPNP.CalculateSize(DNEJHMHJKIL);
		num += JACCKLIHFMM.CalculateSize(JLBLMCILOAG);
		num += ACOGPALPAFG.CalculateSize(JHJDPHGNOOO);
		if (APDNPNIFAOL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(APDNPNIFAOL);
		}
		num += IIIKIBNAAOF.CalculateSize(GMNOLDLCCGN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BFFPHOICDCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FENBEKGPODJ != 0)
			{
				FENBEKGPODJ = FAGMGGJEEDO.FENBEKGPODJ;
			}
			CFEGEPHEIAC.Add(FAGMGGJEEDO.CFEGEPHEIAC);
			FNLMMFOFELG.Add(FAGMGGJEEDO.FNLMMFOFELG);
			JHKCNIKMPNP.Add(FAGMGGJEEDO.JHKCNIKMPNP);
			JACCKLIHFMM.Add(FAGMGGJEEDO.JACCKLIHFMM);
			ACOGPALPAFG.Add(FAGMGGJEEDO.ACOGPALPAFG);
			if (FAGMGGJEEDO.APDNPNIFAOL != 0L)
			{
				APDNPNIFAOL = FAGMGGJEEDO.APDNPNIFAOL;
			}
			IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
