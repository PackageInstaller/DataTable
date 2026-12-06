using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ECHPPEHPJPA : IMessage<ECHPPEHPJPA>, IMessage, IEquatable<ECHPPEHPJPA>, IDeepCloneable<ECHPPEHPJPA>, IBufferMessage
{
	private static readonly MessageParser<ECHPPEHPJPA> MMNJJHHIGGP = new MessageParser<ECHPPEHPJPA>(() => new ECHPPEHPJPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FHDNCOAMHEK = 1;

	private uint OOCCGAHJHCM;

	public const int HPMGDLBHEIN = 2;

	private static readonly MapField<uint, uint>.Codec JGOGAKHAGLB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> FNLMMFOFELG = new MapField<uint, uint>();

	public const int BOKFINLDCJP = 3;

	private static readonly FieldCodec<uint> ENCBHFJEADD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FGIADMEFJCJ = new RepeatedField<uint>();

	public const int OEJGECFMCOE = 4;

	private static readonly MapField<uint, NDPEGOMGDOJ>.Codec JHJDPHGNOOO = new MapField<uint, NDPEGOMGDOJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NDPEGOMGDOJ.IDHIIDONIOL), 34u);

	private readonly MapField<uint, NDPEGOMGDOJ> ACOGPALPAFG = new MapField<uint, NDPEGOMGDOJ>();

	public const int IPKAEDGDLBM = 5;

	private static readonly FieldCodec<DILFCFDIOIP> NLOFNHNAGCL = FieldCodec.ForMessage(42u, DILFCFDIOIP.IDHIIDONIOL);

	private readonly RepeatedField<DILFCFDIOIP> MEJMIKMODIP = new RepeatedField<DILFCFDIOIP>();

	public const int CDGCFMOAGCK = 6;

	private static readonly FieldCodec<MOLNKINBMCI> KJDIIABLNLA = FieldCodec.ForMessage(50u, MOLNKINBMCI.IDHIIDONIOL);

	private readonly RepeatedField<MOLNKINBMCI> OFAGKGAEJNN = new RepeatedField<MOLNKINBMCI>();

	public const int NEDFFGLNCEI = 11;

	private static readonly MapField<uint, uint>.Codec JLBLMCILOAG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 90u);

	private readonly MapField<uint, uint> JACCKLIHFMM = new MapField<uint, uint>();

	public const int IMEKHGKMMIB = 8;

	private long DIBNCNKCBNO;

	public const int FOLCNLEKAFA = 9;

	private uint FAHPNCFCJAI;

	public const int HDCPPKMHPMN = 10;

	private static readonly MapField<uint, uint>.Codec EIECIIKJKON = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> EIGGGBAGFNO = new MapField<uint, uint>();

	public const int DNHJDABJCGI = 12;

	private static readonly MapField<uint, LIANPEFAGGO>.Codec DNEJHMHJKIL = new MapField<uint, LIANPEFAGGO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LIANPEFAGGO.IDHIIDONIOL), 98u);

	private readonly MapField<uint, LIANPEFAGGO> JHKCNIKMPNP = new MapField<uint, LIANPEFAGGO>();

	public const int AACMHBKCNPM = 13;

	private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 106u);

	private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

	public const int BJLNFNEENIP = 14;

	private static readonly MapField<uint, JOEEMAPNNDA>.Codec CPDIDPDOCKH = new MapField<uint, JOEEMAPNNDA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JOEEMAPNNDA.IDHIIDONIOL), 114u);

	private readonly MapField<uint, JOEEMAPNNDA> MNCNLGLFIEN = new MapField<uint, JOEEMAPNNDA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ECHPPEHPJPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KLIGCBFHOHF
	{
		get
		{
			return OOCCGAHJHCM;
		}
		set
		{
			OOCCGAHJHCM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> KFCEBCGFPNH => FNLMMFOFELG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> POEPPAICDGN => FGIADMEFJCJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NDPEGOMGDOJ> PBOAIIHLMIN => ACOGPALPAFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DILFCFDIOIP> BOHKMJIOCJO => MEJMIKMODIP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MOLNKINBMCI> CFLAJPKBIHN => OFAGKGAEJNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> ILIMEMCBNJA => JACCKLIHFMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PAPGCCCEEKD
	{
		get
		{
			return DIBNCNKCBNO;
		}
		set
		{
			DIBNCNKCBNO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCMAHECBFNH
	{
		get
		{
			return FAHPNCFCJAI;
		}
		set
		{
			FAHPNCFCJAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OIEPBJJNDNF => EIGGGBAGFNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LIANPEFAGGO> GAKGOHOKPGK => JHKCNIKMPNP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JOEEMAPNNDA> OPEJGHOCMOI => MNCNLGLFIEN;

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
				KLIGCBFHOHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FNLMMFOFELG.AddEntriesFrom(ref NJLELAOLJLP, JGOGAKHAGLB);
				break;
			case 24u:
			case 26u:
				FGIADMEFJCJ.AddEntriesFrom(ref NJLELAOLJLP, ENCBHFJEADD);
				break;
			case 34u:
				ACOGPALPAFG.AddEntriesFrom(ref NJLELAOLJLP, JHJDPHGNOOO);
				break;
			case 42u:
				MEJMIKMODIP.AddEntriesFrom(ref NJLELAOLJLP, NLOFNHNAGCL);
				break;
			case 50u:
				OFAGKGAEJNN.AddEntriesFrom(ref NJLELAOLJLP, KJDIIABLNLA);
				break;
			case 64u:
				PAPGCCCEEKD = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				CCMAHECBFNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				EIGGGBAGFNO.AddEntriesFrom(ref NJLELAOLJLP, EIECIIKJKON);
				break;
			case 90u:
				JACCKLIHFMM.AddEntriesFrom(ref NJLELAOLJLP, JLBLMCILOAG);
				break;
			case 98u:
				JHKCNIKMPNP.AddEntriesFrom(ref NJLELAOLJLP, DNEJHMHJKIL);
				break;
			case 106u:
				IIIKIBNAAOF.AddEntriesFrom(ref NJLELAOLJLP, GMNOLDLCCGN);
				break;
			case 114u:
				MNCNLGLFIEN.AddEntriesFrom(ref NJLELAOLJLP, CPDIDPDOCKH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECHPPEHPJPA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ECHPPEHPJPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KLIGCBFHOHF != FAGMGGJEEDO.KLIGCBFHOHF)
		{
			return false;
		}
		if (!KFCEBCGFPNH.Equals(FAGMGGJEEDO.KFCEBCGFPNH))
		{
			return false;
		}
		if (!FGIADMEFJCJ.Equals(FAGMGGJEEDO.FGIADMEFJCJ))
		{
			return false;
		}
		if (!PBOAIIHLMIN.Equals(FAGMGGJEEDO.PBOAIIHLMIN))
		{
			return false;
		}
		if (!MEJMIKMODIP.Equals(FAGMGGJEEDO.MEJMIKMODIP))
		{
			return false;
		}
		if (!OFAGKGAEJNN.Equals(FAGMGGJEEDO.OFAGKGAEJNN))
		{
			return false;
		}
		if (!ILIMEMCBNJA.Equals(FAGMGGJEEDO.ILIMEMCBNJA))
		{
			return false;
		}
		if (PAPGCCCEEKD != FAGMGGJEEDO.PAPGCCCEEKD)
		{
			return false;
		}
		if (CCMAHECBFNH != FAGMGGJEEDO.CCMAHECBFNH)
		{
			return false;
		}
		if (!OIEPBJJNDNF.Equals(FAGMGGJEEDO.OIEPBJJNDNF))
		{
			return false;
		}
		if (!GAKGOHOKPGK.Equals(FAGMGGJEEDO.GAKGOHOKPGK))
		{
			return false;
		}
		if (!NEJLHJBCNNK.Equals(FAGMGGJEEDO.NEJLHJBCNNK))
		{
			return false;
		}
		if (!OPEJGHOCMOI.Equals(FAGMGGJEEDO.OPEJGHOCMOI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECHPPEHPJPA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KLIGCBFHOHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLIGCBFHOHF);
		}
		num += FNLMMFOFELG.CalculateSize(JGOGAKHAGLB);
		num += FGIADMEFJCJ.CalculateSize(ENCBHFJEADD);
		num += ACOGPALPAFG.CalculateSize(JHJDPHGNOOO);
		num += MEJMIKMODIP.CalculateSize(NLOFNHNAGCL);
		num += OFAGKGAEJNN.CalculateSize(KJDIIABLNLA);
		num += JACCKLIHFMM.CalculateSize(JLBLMCILOAG);
		if (PAPGCCCEEKD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PAPGCCCEEKD);
		}
		if (CCMAHECBFNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCMAHECBFNH);
		}
		num += EIGGGBAGFNO.CalculateSize(EIECIIKJKON);
		num += JHKCNIKMPNP.CalculateSize(DNEJHMHJKIL);
		num += IIIKIBNAAOF.CalculateSize(GMNOLDLCCGN);
		num += MNCNLGLFIEN.CalculateSize(CPDIDPDOCKH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECHPPEHPJPA(ECHPPEHPJPA FAGMGGJEEDO)
		: this()
	{
		OOCCGAHJHCM = FAGMGGJEEDO.OOCCGAHJHCM;
		FNLMMFOFELG = FAGMGGJEEDO.FNLMMFOFELG.Clone();
		FGIADMEFJCJ = FAGMGGJEEDO.FGIADMEFJCJ.Clone();
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG.Clone();
		MEJMIKMODIP = FAGMGGJEEDO.MEJMIKMODIP.Clone();
		OFAGKGAEJNN = FAGMGGJEEDO.OFAGKGAEJNN.Clone();
		JACCKLIHFMM = FAGMGGJEEDO.JACCKLIHFMM.Clone();
		DIBNCNKCBNO = FAGMGGJEEDO.DIBNCNKCBNO;
		FAHPNCFCJAI = FAGMGGJEEDO.FAHPNCFCJAI;
		EIGGGBAGFNO = FAGMGGJEEDO.EIGGGBAGFNO.Clone();
		JHKCNIKMPNP = FAGMGGJEEDO.JHKCNIKMPNP.Clone();
		IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
		MNCNLGLFIEN = FAGMGGJEEDO.MNCNLGLFIEN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KLIGCBFHOHF != 0)
		{
			num ^= KLIGCBFHOHF.GetHashCode();
		}
		num ^= KFCEBCGFPNH.GetHashCode();
		num ^= FGIADMEFJCJ.GetHashCode();
		num ^= PBOAIIHLMIN.GetHashCode();
		num ^= MEJMIKMODIP.GetHashCode();
		num ^= OFAGKGAEJNN.GetHashCode();
		num ^= ILIMEMCBNJA.GetHashCode();
		if (PAPGCCCEEKD != 0L)
		{
			num ^= PAPGCCCEEKD.GetHashCode();
		}
		if (CCMAHECBFNH != 0)
		{
			num ^= CCMAHECBFNH.GetHashCode();
		}
		num ^= OIEPBJJNDNF.GetHashCode();
		num ^= GAKGOHOKPGK.GetHashCode();
		num ^= NEJLHJBCNNK.GetHashCode();
		num ^= OPEJGHOCMOI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECHPPEHPJPA Clone()
	{
		return new ECHPPEHPJPA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ECHPPEHPJPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KLIGCBFHOHF != 0)
			{
				KLIGCBFHOHF = FAGMGGJEEDO.KLIGCBFHOHF;
			}
			FNLMMFOFELG.Add(FAGMGGJEEDO.FNLMMFOFELG);
			FGIADMEFJCJ.Add(FAGMGGJEEDO.FGIADMEFJCJ);
			ACOGPALPAFG.Add(FAGMGGJEEDO.ACOGPALPAFG);
			MEJMIKMODIP.Add(FAGMGGJEEDO.MEJMIKMODIP);
			OFAGKGAEJNN.Add(FAGMGGJEEDO.OFAGKGAEJNN);
			JACCKLIHFMM.Add(FAGMGGJEEDO.JACCKLIHFMM);
			if (FAGMGGJEEDO.PAPGCCCEEKD != 0L)
			{
				PAPGCCCEEKD = FAGMGGJEEDO.PAPGCCCEEKD;
			}
			if (FAGMGGJEEDO.CCMAHECBFNH != 0)
			{
				CCMAHECBFNH = FAGMGGJEEDO.CCMAHECBFNH;
			}
			EIGGGBAGFNO.Add(FAGMGGJEEDO.EIGGGBAGFNO);
			JHKCNIKMPNP.Add(FAGMGGJEEDO.JHKCNIKMPNP);
			IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
			MNCNLGLFIEN.Add(FAGMGGJEEDO.MNCNLGLFIEN);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KLIGCBFHOHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KLIGCBFHOHF);
		}
		FNLMMFOFELG.WriteTo(ref PIDKCNDGKEF, JGOGAKHAGLB);
		FGIADMEFJCJ.WriteTo(ref PIDKCNDGKEF, ENCBHFJEADD);
		ACOGPALPAFG.WriteTo(ref PIDKCNDGKEF, JHJDPHGNOOO);
		MEJMIKMODIP.WriteTo(ref PIDKCNDGKEF, NLOFNHNAGCL);
		OFAGKGAEJNN.WriteTo(ref PIDKCNDGKEF, KJDIIABLNLA);
		if (PAPGCCCEEKD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(PAPGCCCEEKD);
		}
		if (CCMAHECBFNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CCMAHECBFNH);
		}
		EIGGGBAGFNO.WriteTo(ref PIDKCNDGKEF, EIECIIKJKON);
		JACCKLIHFMM.WriteTo(ref PIDKCNDGKEF, JLBLMCILOAG);
		JHKCNIKMPNP.WriteTo(ref PIDKCNDGKEF, DNEJHMHJKIL);
		IIIKIBNAAOF.WriteTo(ref PIDKCNDGKEF, GMNOLDLCCGN);
		MNCNLGLFIEN.WriteTo(ref PIDKCNDGKEF, CPDIDPDOCKH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
