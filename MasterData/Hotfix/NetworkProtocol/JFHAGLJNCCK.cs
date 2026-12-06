using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JFHAGLJNCCK : IMessage<JFHAGLJNCCK>, IMessage, IEquatable<JFHAGLJNCCK>, IDeepCloneable<JFHAGLJNCCK>, IBufferMessage
{
	private static readonly MessageParser<JFHAGLJNCCK> MMNJJHHIGGP = new MessageParser<JFHAGLJNCCK>(() => new JFHAGLJNCCK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int OANJDNCLLAM = 2;

	private uint PHNGNDPCFFA;

	public const int ELBPIBKJJAH = 3;

	private uint LAEBPEIEEKC;

	public const int OLMLNIBGLCE = 9;

	private static readonly MapField<uint, uint>.Codec DNODOHGDKCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> LMMHHBOOLHO = new MapField<uint, uint>();

	public const int ACAKDIKPJJF = 11;

	private LHPPKDFDOLP NGABGFMPJPG;

	public const int KLMMMPNAIFG = 27;

	private static readonly MapField<uint, ByteString>.Codec OEJOJLLGLKF = new MapField<uint, ByteString>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBytes(18u, ByteString.Empty), 218u);

	private readonly MapField<uint, ByteString> EDAINBCKHGA = new MapField<uint, ByteString>();

	public const int FMPDGHMDPJO = 29;

	private static readonly FieldCodec<MFKJINEKIMD> DLCFJOOOHEM = FieldCodec.ForMessage(234u, MFKJINEKIMD.IDHIIDONIOL);

	private readonly RepeatedField<MFKJINEKIMD> BLADCEODBPF = new RepeatedField<MFKJINEKIMD>();

	public const int LOBJBGNCHPA = 12;

	private static readonly FieldCodec<uint> EJJEIBJGCHF = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> OCNLAJNNFIF = new RepeatedField<uint>();

	public const int IPKAEDGDLBM = 13;

	private static readonly FieldCodec<DILFCFDIOIP> NLOFNHNAGCL = FieldCodec.ForMessage(106u, DILFCFDIOIP.IDHIIDONIOL);

	private readonly RepeatedField<DILFCFDIOIP> MEJMIKMODIP = new RepeatedField<DILFCFDIOIP>();

	public const int CDGCFMOAGCK = 14;

	private static readonly FieldCodec<MOLNKINBMCI> KJDIIABLNLA = FieldCodec.ForMessage(114u, MOLNKINBMCI.IDHIIDONIOL);

	private readonly RepeatedField<MOLNKINBMCI> OFAGKGAEJNN = new RepeatedField<MOLNKINBMCI>();

	public const int PHEILKMGKEH = 16;

	private static readonly FieldCodec<uint> LMNPIBHAMAA = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> ILFGCIOHKBD = new RepeatedField<uint>();

	public const int JCIJKBLMMGL = 17;

	private static readonly MapField<uint, uint>.Codec PGMLCNFNGKB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 138u);

	private readonly MapField<uint, uint> OGNPJEEMFBD = new MapField<uint, uint>();

	public const int HDCPPKMHPMN = 18;

	private static readonly MapField<uint, uint>.Codec EIECIIKJKON = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 146u);

	private readonly MapField<uint, uint> EIGGGBAGFNO = new MapField<uint, uint>();

	public const int PMGPFOBPPBJ = 19;

	private static readonly MapField<uint, uint>.Codec FHGLPCFLHDI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 154u);

	private readonly MapField<uint, uint> CDKOIPEOELP = new MapField<uint, uint>();

	public const int PEIDPKFMIFN = 20;

	private uint PBPEKFJFPPA;

	public const int LFICDCOHGLF = 23;

	private static readonly MapField<uint, bool>.Codec GJHCIAJDKNK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 186u);

	private readonly MapField<uint, bool> KECKOODOAJP = new MapField<uint, bool>();

	public const int MDOOPFILICG = 24;

	private static readonly MapField<uint, bool>.Codec HJFCHEOCJMC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 194u);

	private readonly MapField<uint, bool> EIOMGOONHIO = new MapField<uint, bool>();

	public const int AACMHBKCNPM = 26;

	private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 210u);

	private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

	public const int BALDLIGBICA = 30;

	private bool LFKCBHOLNGF;

	public const int GDPHJHFHHBJ = 31;

	private static readonly FieldCodec<uint> MBGBACEJACG = FieldCodec.ForUInt32(250u);

	private readonly RepeatedField<uint> LDAMBHFJLGM = new RepeatedField<uint>();

	public const int CAPKJGOGLHF = 32;

	private LMHOOAHNLFG KHCAOLMKIEO;

	public const int HHJCFHPNNAI = 33;

	private static readonly MapField<uint, JHDIIKMDBDH>.Codec APIMBAMBAGG = new MapField<uint, JHDIIKMDBDH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JHDIIKMDBDH.IDHIIDONIOL), 266u);

	private readonly MapField<uint, JHDIIKMDBDH> NJHIAOMGEPF = new MapField<uint, JHDIIKMDBDH>();

	public const int ECAFDNFEFNN = 34;

	private static readonly MapField<uint, uint>.Codec JKHPAGELPOF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 274u);

	private readonly MapField<uint, uint> NKJPJMPEPBF = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JFHAGLJNCCK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FKIOOCKKJKG
	{
		get
		{
			return LAEBPEIEEKC;
		}
		set
		{
			LAEBPEIEEKC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> EIDGGLBKLJP => LMMHHBOOLHO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHPPKDFDOLP CKLBPDAHMPO
	{
		get
		{
			return NGABGFMPJPG;
		}
		set
		{
			NGABGFMPJPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ByteString> KEAFLPLHLBH => EDAINBCKHGA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MFKJINEKIMD> BKCAKGFGFDN => BLADCEODBPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PCDMDCIAPAO => OCNLAJNNFIF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DILFCFDIOIP> BOHKMJIOCJO => MEJMIKMODIP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MOLNKINBMCI> CFLAJPKBIHN => OFAGKGAEJNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AFMOKIICPDK => ILFGCIOHKBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NMPHNHCMPMK => OGNPJEEMFBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OIEPBJJNDNF => EIGGGBAGFNO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HEGCDOHBGGG => CDKOIPEOELP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ANJCNFKHFHD
	{
		get
		{
			return PBPEKFJFPPA;
		}
		set
		{
			PBPEKFJFPPA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> CONMKNPOAPA => KECKOODOAJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> JOBBNHLDMJI => EIOMGOONHIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OPHCEJEOMDP
	{
		get
		{
			return LFKCBHOLNGF;
		}
		set
		{
			LFKCBHOLNGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OFBCHIDLLEI => LDAMBHFJLGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMHOOAHNLFG BDLEMAPGPGG
	{
		get
		{
			return KHCAOLMKIEO;
		}
		set
		{
			KHCAOLMKIEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JHDIIKMDBDH> AJLDGBIEKIH => NJHIAOMGEPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PEEBNBLJMNH => NKJPJMPEPBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFHAGLJNCCK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (FKIOOCKKJKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKIOOCKKJKG);
		}
		num += LMMHHBOOLHO.CalculateSize(DNODOHGDKCL);
		if (NGABGFMPJPG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKLBPDAHMPO);
		}
		num += EDAINBCKHGA.CalculateSize(OEJOJLLGLKF);
		num += BLADCEODBPF.CalculateSize(DLCFJOOOHEM);
		num += OCNLAJNNFIF.CalculateSize(EJJEIBJGCHF);
		num += MEJMIKMODIP.CalculateSize(NLOFNHNAGCL);
		num += OFAGKGAEJNN.CalculateSize(KJDIIABLNLA);
		num += ILFGCIOHKBD.CalculateSize(LMNPIBHAMAA);
		num += OGNPJEEMFBD.CalculateSize(PGMLCNFNGKB);
		num += EIGGGBAGFNO.CalculateSize(EIECIIKJKON);
		num += CDKOIPEOELP.CalculateSize(FHGLPCFLHDI);
		if (ANJCNFKHFHD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ANJCNFKHFHD);
		}
		num += KECKOODOAJP.CalculateSize(GJHCIAJDKNK);
		num += EIOMGOONHIO.CalculateSize(HJFCHEOCJMC);
		num += IIIKIBNAAOF.CalculateSize(GMNOLDLCCGN);
		if (OPHCEJEOMDP)
		{
			num += 3;
		}
		num += LDAMBHFJLGM.CalculateSize(MBGBACEJACG);
		if (KHCAOLMKIEO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BDLEMAPGPGG);
		}
		num += NJHIAOMGEPF.CalculateSize(APIMBAMBAGG);
		num += NKJPJMPEPBF.CalculateSize(JKHPAGELPOF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (FKIOOCKKJKG != 0)
		{
			num ^= FKIOOCKKJKG.GetHashCode();
		}
		num ^= EIDGGLBKLJP.GetHashCode();
		if (NGABGFMPJPG != null)
		{
			num ^= CKLBPDAHMPO.GetHashCode();
		}
		num ^= KEAFLPLHLBH.GetHashCode();
		num ^= BLADCEODBPF.GetHashCode();
		num ^= OCNLAJNNFIF.GetHashCode();
		num ^= MEJMIKMODIP.GetHashCode();
		num ^= OFAGKGAEJNN.GetHashCode();
		num ^= ILFGCIOHKBD.GetHashCode();
		num ^= NMPHNHCMPMK.GetHashCode();
		num ^= OIEPBJJNDNF.GetHashCode();
		num ^= HEGCDOHBGGG.GetHashCode();
		if (ANJCNFKHFHD != 0)
		{
			num ^= ANJCNFKHFHD.GetHashCode();
		}
		num ^= CONMKNPOAPA.GetHashCode();
		num ^= JOBBNHLDMJI.GetHashCode();
		num ^= NEJLHJBCNNK.GetHashCode();
		if (OPHCEJEOMDP)
		{
			num ^= OPHCEJEOMDP.GetHashCode();
		}
		num ^= LDAMBHFJLGM.GetHashCode();
		if (KHCAOLMKIEO != null)
		{
			num ^= BDLEMAPGPGG.GetHashCode();
		}
		num ^= AJLDGBIEKIH.GetHashCode();
		num ^= PEEBNBLJMNH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (FKIOOCKKJKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FKIOOCKKJKG);
		}
		LMMHHBOOLHO.WriteTo(ref PIDKCNDGKEF, DNODOHGDKCL);
		if (NGABGFMPJPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(CKLBPDAHMPO);
		}
		OCNLAJNNFIF.WriteTo(ref PIDKCNDGKEF, EJJEIBJGCHF);
		MEJMIKMODIP.WriteTo(ref PIDKCNDGKEF, NLOFNHNAGCL);
		OFAGKGAEJNN.WriteTo(ref PIDKCNDGKEF, KJDIIABLNLA);
		ILFGCIOHKBD.WriteTo(ref PIDKCNDGKEF, LMNPIBHAMAA);
		OGNPJEEMFBD.WriteTo(ref PIDKCNDGKEF, PGMLCNFNGKB);
		EIGGGBAGFNO.WriteTo(ref PIDKCNDGKEF, EIECIIKJKON);
		CDKOIPEOELP.WriteTo(ref PIDKCNDGKEF, FHGLPCFLHDI);
		if (ANJCNFKHFHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(ANJCNFKHFHD);
		}
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, GJHCIAJDKNK);
		EIOMGOONHIO.WriteTo(ref PIDKCNDGKEF, HJFCHEOCJMC);
		IIIKIBNAAOF.WriteTo(ref PIDKCNDGKEF, GMNOLDLCCGN);
		EDAINBCKHGA.WriteTo(ref PIDKCNDGKEF, OEJOJLLGLKF);
		BLADCEODBPF.WriteTo(ref PIDKCNDGKEF, DLCFJOOOHEM);
		if (OPHCEJEOMDP)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteBool(OPHCEJEOMDP);
		}
		LDAMBHFJLGM.WriteTo(ref PIDKCNDGKEF, MBGBACEJACG);
		if (KHCAOLMKIEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(BDLEMAPGPGG);
		}
		NJHIAOMGEPF.WriteTo(ref PIDKCNDGKEF, APIMBAMBAGG);
		NKJPJMPEPBF.WriteTo(ref PIDKCNDGKEF, JKHPAGELPOF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFHAGLJNCCK Clone()
	{
		return new JFHAGLJNCCK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JFHAGLJNCCK FAGMGGJEEDO)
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
		if (FKIOOCKKJKG != FAGMGGJEEDO.FKIOOCKKJKG)
		{
			return false;
		}
		if (!EIDGGLBKLJP.Equals(FAGMGGJEEDO.EIDGGLBKLJP))
		{
			return false;
		}
		if (!object.Equals(CKLBPDAHMPO, FAGMGGJEEDO.CKLBPDAHMPO))
		{
			return false;
		}
		if (!KEAFLPLHLBH.Equals(FAGMGGJEEDO.KEAFLPLHLBH))
		{
			return false;
		}
		if (!BLADCEODBPF.Equals(FAGMGGJEEDO.BLADCEODBPF))
		{
			return false;
		}
		if (!OCNLAJNNFIF.Equals(FAGMGGJEEDO.OCNLAJNNFIF))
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
		if (!ILFGCIOHKBD.Equals(FAGMGGJEEDO.ILFGCIOHKBD))
		{
			return false;
		}
		if (!NMPHNHCMPMK.Equals(FAGMGGJEEDO.NMPHNHCMPMK))
		{
			return false;
		}
		if (!OIEPBJJNDNF.Equals(FAGMGGJEEDO.OIEPBJJNDNF))
		{
			return false;
		}
		if (!HEGCDOHBGGG.Equals(FAGMGGJEEDO.HEGCDOHBGGG))
		{
			return false;
		}
		if (ANJCNFKHFHD != FAGMGGJEEDO.ANJCNFKHFHD)
		{
			return false;
		}
		if (!CONMKNPOAPA.Equals(FAGMGGJEEDO.CONMKNPOAPA))
		{
			return false;
		}
		if (!JOBBNHLDMJI.Equals(FAGMGGJEEDO.JOBBNHLDMJI))
		{
			return false;
		}
		if (!NEJLHJBCNNK.Equals(FAGMGGJEEDO.NEJLHJBCNNK))
		{
			return false;
		}
		if (OPHCEJEOMDP != FAGMGGJEEDO.OPHCEJEOMDP)
		{
			return false;
		}
		if (!LDAMBHFJLGM.Equals(FAGMGGJEEDO.LDAMBHFJLGM))
		{
			return false;
		}
		if (!object.Equals(BDLEMAPGPGG, FAGMGGJEEDO.BDLEMAPGPGG))
		{
			return false;
		}
		if (!AJLDGBIEKIH.Equals(FAGMGGJEEDO.AJLDGBIEKIH))
		{
			return false;
		}
		if (!PEEBNBLJMNH.Equals(FAGMGGJEEDO.PEEBNBLJMNH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				APDEAGJFCDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FKIOOCKKJKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				LMMHHBOOLHO.AddEntriesFrom(ref NJLELAOLJLP, DNODOHGDKCL);
				break;
			case 90u:
				if (NGABGFMPJPG == null)
				{
					CKLBPDAHMPO = new LHPPKDFDOLP();
				}
				NJLELAOLJLP.ReadMessage(CKLBPDAHMPO);
				break;
			case 96u:
			case 98u:
				OCNLAJNNFIF.AddEntriesFrom(ref NJLELAOLJLP, EJJEIBJGCHF);
				break;
			case 106u:
				MEJMIKMODIP.AddEntriesFrom(ref NJLELAOLJLP, NLOFNHNAGCL);
				break;
			case 114u:
				OFAGKGAEJNN.AddEntriesFrom(ref NJLELAOLJLP, KJDIIABLNLA);
				break;
			case 128u:
			case 130u:
				ILFGCIOHKBD.AddEntriesFrom(ref NJLELAOLJLP, LMNPIBHAMAA);
				break;
			case 138u:
				OGNPJEEMFBD.AddEntriesFrom(ref NJLELAOLJLP, PGMLCNFNGKB);
				break;
			case 146u:
				EIGGGBAGFNO.AddEntriesFrom(ref NJLELAOLJLP, EIECIIKJKON);
				break;
			case 154u:
				CDKOIPEOELP.AddEntriesFrom(ref NJLELAOLJLP, FHGLPCFLHDI);
				break;
			case 160u:
				ANJCNFKHFHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 186u:
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, GJHCIAJDKNK);
				break;
			case 194u:
				EIOMGOONHIO.AddEntriesFrom(ref NJLELAOLJLP, HJFCHEOCJMC);
				break;
			case 210u:
				IIIKIBNAAOF.AddEntriesFrom(ref NJLELAOLJLP, GMNOLDLCCGN);
				break;
			case 218u:
				EDAINBCKHGA.AddEntriesFrom(ref NJLELAOLJLP, OEJOJLLGLKF);
				break;
			case 234u:
				BLADCEODBPF.AddEntriesFrom(ref NJLELAOLJLP, DLCFJOOOHEM);
				break;
			case 240u:
				OPHCEJEOMDP = NJLELAOLJLP.ReadBool();
				break;
			case 248u:
			case 250u:
				LDAMBHFJLGM.AddEntriesFrom(ref NJLELAOLJLP, MBGBACEJACG);
				break;
			case 258u:
				if (KHCAOLMKIEO == null)
				{
					BDLEMAPGPGG = new LMHOOAHNLFG();
				}
				NJLELAOLJLP.ReadMessage(BDLEMAPGPGG);
				break;
			case 266u:
				NJHIAOMGEPF.AddEntriesFrom(ref NJLELAOLJLP, APIMBAMBAGG);
				break;
			case 274u:
				NKJPJMPEPBF.AddEntriesFrom(ref NJLELAOLJLP, JKHPAGELPOF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFHAGLJNCCK(JFHAGLJNCCK FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
		LAEBPEIEEKC = FAGMGGJEEDO.LAEBPEIEEKC;
		LMMHHBOOLHO = FAGMGGJEEDO.LMMHHBOOLHO.Clone();
		NGABGFMPJPG = ((FAGMGGJEEDO.NGABGFMPJPG != null) ? FAGMGGJEEDO.NGABGFMPJPG.Clone() : null);
		EDAINBCKHGA = FAGMGGJEEDO.EDAINBCKHGA.Clone();
		BLADCEODBPF = FAGMGGJEEDO.BLADCEODBPF.Clone();
		OCNLAJNNFIF = FAGMGGJEEDO.OCNLAJNNFIF.Clone();
		MEJMIKMODIP = FAGMGGJEEDO.MEJMIKMODIP.Clone();
		OFAGKGAEJNN = FAGMGGJEEDO.OFAGKGAEJNN.Clone();
		ILFGCIOHKBD = FAGMGGJEEDO.ILFGCIOHKBD.Clone();
		OGNPJEEMFBD = FAGMGGJEEDO.OGNPJEEMFBD.Clone();
		EIGGGBAGFNO = FAGMGGJEEDO.EIGGGBAGFNO.Clone();
		CDKOIPEOELP = FAGMGGJEEDO.CDKOIPEOELP.Clone();
		PBPEKFJFPPA = FAGMGGJEEDO.PBPEKFJFPPA;
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		EIOMGOONHIO = FAGMGGJEEDO.EIOMGOONHIO.Clone();
		IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
		LFKCBHOLNGF = FAGMGGJEEDO.LFKCBHOLNGF;
		LDAMBHFJLGM = FAGMGGJEEDO.LDAMBHFJLGM.Clone();
		KHCAOLMKIEO = ((FAGMGGJEEDO.KHCAOLMKIEO != null) ? FAGMGGJEEDO.KHCAOLMKIEO.Clone() : null);
		NJHIAOMGEPF = FAGMGGJEEDO.NJHIAOMGEPF.Clone();
		NKJPJMPEPBF = FAGMGGJEEDO.NKJPJMPEPBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFHAGLJNCCK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JFHAGLJNCCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
		{
			LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
		}
		if (FAGMGGJEEDO.APDEAGJFCDI != 0)
		{
			APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
		}
		if (FAGMGGJEEDO.FKIOOCKKJKG != 0)
		{
			FKIOOCKKJKG = FAGMGGJEEDO.FKIOOCKKJKG;
		}
		LMMHHBOOLHO.Add(FAGMGGJEEDO.LMMHHBOOLHO);
		if (FAGMGGJEEDO.NGABGFMPJPG != null)
		{
			if (NGABGFMPJPG == null)
			{
				CKLBPDAHMPO = new LHPPKDFDOLP();
			}
			CKLBPDAHMPO.MergeFrom(FAGMGGJEEDO.CKLBPDAHMPO);
		}
		EDAINBCKHGA.Add(FAGMGGJEEDO.EDAINBCKHGA);
		BLADCEODBPF.Add(FAGMGGJEEDO.BLADCEODBPF);
		OCNLAJNNFIF.Add(FAGMGGJEEDO.OCNLAJNNFIF);
		MEJMIKMODIP.Add(FAGMGGJEEDO.MEJMIKMODIP);
		OFAGKGAEJNN.Add(FAGMGGJEEDO.OFAGKGAEJNN);
		ILFGCIOHKBD.Add(FAGMGGJEEDO.ILFGCIOHKBD);
		OGNPJEEMFBD.Add(FAGMGGJEEDO.OGNPJEEMFBD);
		EIGGGBAGFNO.Add(FAGMGGJEEDO.EIGGGBAGFNO);
		CDKOIPEOELP.Add(FAGMGGJEEDO.CDKOIPEOELP);
		if (FAGMGGJEEDO.ANJCNFKHFHD != 0)
		{
			ANJCNFKHFHD = FAGMGGJEEDO.ANJCNFKHFHD;
		}
		KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
		EIOMGOONHIO.Add(FAGMGGJEEDO.EIOMGOONHIO);
		IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
		if (FAGMGGJEEDO.OPHCEJEOMDP)
		{
			OPHCEJEOMDP = FAGMGGJEEDO.OPHCEJEOMDP;
		}
		LDAMBHFJLGM.Add(FAGMGGJEEDO.LDAMBHFJLGM);
		if (FAGMGGJEEDO.KHCAOLMKIEO != null)
		{
			if (KHCAOLMKIEO == null)
			{
				BDLEMAPGPGG = new LMHOOAHNLFG();
			}
			BDLEMAPGPGG.MergeFrom(FAGMGGJEEDO.BDLEMAPGPGG);
		}
		NJHIAOMGEPF.Add(FAGMGGJEEDO.NJHIAOMGEPF);
		NKJPJMPEPBF.Add(FAGMGGJEEDO.NKJPJMPEPBF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
