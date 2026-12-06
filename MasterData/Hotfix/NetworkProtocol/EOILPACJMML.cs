using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EOILPACJMML : IMessage<EOILPACJMML>, IMessage, IEquatable<EOILPACJMML>, IDeepCloneable<EOILPACJMML>, IBufferMessage
{
	private static readonly MessageParser<EOILPACJMML> MMNJJHHIGGP = new MessageParser<EOILPACJMML>(() => new EOILPACJMML());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PIOJCFCPLHF = 2;

	private static readonly MapField<uint, EAIMDDBJIDF>.Codec NOPCDOGLMNN = new MapField<uint, EAIMDDBJIDF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EAIMDDBJIDF.IDHIIDONIOL), 18u);

	private readonly MapField<uint, EAIMDDBJIDF> LAEEEBBFJIA = new MapField<uint, EAIMDDBJIDF>();

	public const int JHENGFHOPDN = 4;

	private static readonly FieldCodec<bool> HGBEIBHKAPK = FieldCodec.ForBool(34u);

	private readonly RepeatedField<bool> EIKIEKDJDIN = new RepeatedField<bool>();

	public const int JFKOJHELPFE = 5;

	private ByteString COFFEMCGNNO = ByteString.Empty;

	public const int KOMFBDFBJDD = 10;

	private static readonly MapField<uint, CHFAHGALBGD>.Codec CDFLLLOMJBF = new MapField<uint, CHFAHGALBGD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CHFAHGALBGD.IDHIIDONIOL), 82u);

	private readonly MapField<uint, CHFAHGALBGD> HFFOAFMMIPA = new MapField<uint, CHFAHGALBGD>();

	public const int PONDCFALFDI = 11;

	private static readonly MapField<uint, DIFKADAFDDC>.Codec FNJNEMPFLFD = new MapField<uint, DIFKADAFDDC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DIFKADAFDDC.IDHIIDONIOL), 90u);

	private readonly MapField<uint, DIFKADAFDDC> OPNODECNNFF = new MapField<uint, DIFKADAFDDC>();

	public const int KKMCNOCJBDE = 14;

	private static readonly MapField<long, NEICGJFBAFH>.Codec HLPJDCEMKAF = new MapField<long, NEICGJFBAFH>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, NEICGJFBAFH.IDHIIDONIOL), 114u);

	private readonly MapField<long, NEICGJFBAFH> CCDCHMJNHMJ = new MapField<long, NEICGJFBAFH>();

	public const int LOCMOCGIOHA = 15;

	private FLCDGBIOPLE HKIFKEJBCBM;

	public const int DIGBOEKAGKI = 16;

	private static readonly MapField<uint, bool>.Codec LEFDDKCONDP = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 130u);

	private readonly MapField<uint, bool> LHPCEHKNOJK = new MapField<uint, bool>();

	public const int HONGKFEGCPI = 17;

	private bool MAHOOLNHLFO;

	public const int JHMJOBLOOGP = 18;

	private uint HALFKPDBIFM;

	public const int JJJADKFEDPC = 19;

	private uint JDGCGHLHEMP;

	public const int EECDIHKPMLL = 20;

	private FNFPCNJCMPF BJFDANKNIIG;

	public const int FBLPAFFGIAA = 21;

	private uint OEILNAJJNAK;

	public const int NFDOBDLCMAA = 22;

	private static readonly MapField<uint, bool>.Codec HNNMNCOLFJF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 178u);

	private readonly MapField<uint, bool> ICMBHIGONLL = new MapField<uint, bool>();

	public const int HKGONCNMPOL = 23;

	private static readonly MapField<uint, bool>.Codec ECAEFIABGGA = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 186u);

	private readonly MapField<uint, bool> PCFHKGJOMKK = new MapField<uint, bool>();

	public const int LPJCBJFNCJN = 25;

	private static readonly MapField<uint, uint>.Codec ELDODMELBDM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 202u);

	private readonly MapField<uint, uint> JDMICGNEGIO = new MapField<uint, uint>();

	public const int IAENBNHOGCB = 26;

	private uint EKHJBPLMACN;

	public const int ABPFALLNIKF = 27;

	private bool HJPPFJHHFPD;

	public const int AELMFDGCHON = 28;

	private static readonly MapField<uint, IECBCGLGBGM>.Codec BBPPFJFCGNC = new MapField<uint, IECBCGLGBGM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IECBCGLGBGM.IDHIIDONIOL), 226u);

	private readonly MapField<uint, IECBCGLGBGM> MIFFOJEBOFJ = new MapField<uint, IECBCGLGBGM>();

	public const int BLGIAFIJONO = 29;

	private BCACJPLJOIB LPJNOCONMPG;

	public const int BDDOLLILMIH = 30;

	private ODPMLLBDDLN ACANFJOPNGO;

	public const int APOJIIHJODG = 31;

	private static readonly MapField<uint, DBKBGGGAOAC>.Codec BBENMODADDE = new MapField<uint, DBKBGGGAOAC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DBKBGGGAOAC.IDHIIDONIOL), 250u);

	private readonly MapField<uint, DBKBGGGAOAC> OBBCDCNHNJB = new MapField<uint, DBKBGGGAOAC>();

	public const int KIDHPFIOGMJ = 32;

	private MLNCOKHAKOO DOEHPAKFOOF;

	public const int MAKLNEDCEEP = 33;

	private EOCBKKBJFJM BCEHKIGIPPL;

	public const int JMOLNLCOGCB = 34;

	private uint MOMPDCPEHBK;

	public const int LAJNCPNDJBO = 35;

	private static readonly MapField<uint, CEHEJLLMLCN>.Codec GFHMAELEIKN = new MapField<uint, CEHEJLLMLCN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEHEJLLMLCN.IDHIIDONIOL), 282u);

	private readonly MapField<uint, CEHEJLLMLCN> AMFGNFGKONI = new MapField<uint, CEHEJLLMLCN>();

	public const int KAMPGOGCHHA = 47;

	private IDDCPLALBNL NAGJKPGKNNL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EOILPACJMML> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EAIMDDBJIDF> HJGEGCDHKEF => LAEEEBBFJIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<bool> NOIONHMEMJM => EIKIEKDJDIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString KPIGMDICPFO
	{
		get
		{
			return COFFEMCGNNO;
		}
		set
		{
			COFFEMCGNNO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CHFAHGALBGD> BCOHPJOIJDD => HFFOAFMMIPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, DIFKADAFDDC> KHLGLKDPGFI => OPNODECNNFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, NEICGJFBAFH> GECJADBICAK => CCDCHMJNHMJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLCDGBIOPLE HMNKDBFJBOF
	{
		get
		{
			return HKIFKEJBCBM;
		}
		set
		{
			HKIFKEJBCBM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> DAOGMJOEPGH => LHPCEHKNOJK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool DGOCBGIPNOG
	{
		get
		{
			return MAHOOLNHLFO;
		}
		set
		{
			MAHOOLNHLFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHFOFEGEJEO
	{
		get
		{
			return HALFKPDBIFM;
		}
		set
		{
			HALFKPDBIFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOPLCBMAPIL
	{
		get
		{
			return JDGCGHLHEMP;
		}
		set
		{
			JDGCGHLHEMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNFPCNJCMPF DHJGDCCHHLJ
	{
		get
		{
			return BJFDANKNIIG;
		}
		set
		{
			BJFDANKNIIG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PEOLAACDBOE
	{
		get
		{
			return OEILNAJJNAK;
		}
		set
		{
			OEILNAJJNAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> JMMHIKCPODH => ICMBHIGONLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> GLHDHIHJKHJ => PCFHKGJOMKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> ELPGKAOAICA => JDMICGNEGIO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GIBCNDHBMDC
	{
		get
		{
			return EKHJBPLMACN;
		}
		set
		{
			EKHJBPLMACN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GPAOGCNCMBA
	{
		get
		{
			return HJPPFJHHFPD;
		}
		set
		{
			HJPPFJHHFPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IECBCGLGBGM> GAPDFJLGBDC => MIFFOJEBOFJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BCACJPLJOIB EOANLINFGBI
	{
		get
		{
			return LPJNOCONMPG;
		}
		set
		{
			LPJNOCONMPG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ODPMLLBDDLN HIOILAMLCPO
	{
		get
		{
			return ACANFJOPNGO;
		}
		set
		{
			ACANFJOPNGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DBKBGGGAOAC> HPHFCPFDMCM => OBBCDCNHNJB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLNCOKHAKOO JJAKCNKJDMF
	{
		get
		{
			return DOEHPAKFOOF;
		}
		set
		{
			DOEHPAKFOOF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOCBKKBJFJM KPMCBNJKFGP
	{
		get
		{
			return BCEHKIGIPPL;
		}
		set
		{
			BCEHKIGIPPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LJNMPLJCHDG
	{
		get
		{
			return MOMPDCPEHBK;
		}
		set
		{
			MOMPDCPEHBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEHEJLLMLCN> AKEFGDNLCMF => AMFGNFGKONI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDDCPLALBNL DFGMFOHMBBI
	{
		get
		{
			return NAGJKPGKNNL;
		}
		set
		{
			NAGJKPGKNNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOILPACJMML()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HJGEGCDHKEF.GetHashCode();
		num ^= EIKIEKDJDIN.GetHashCode();
		if (KPIGMDICPFO.Length != 0)
		{
			num ^= KPIGMDICPFO.GetHashCode();
		}
		num ^= BCOHPJOIJDD.GetHashCode();
		num ^= KHLGLKDPGFI.GetHashCode();
		num ^= GECJADBICAK.GetHashCode();
		if (HKIFKEJBCBM != null)
		{
			num ^= HMNKDBFJBOF.GetHashCode();
		}
		num ^= DAOGMJOEPGH.GetHashCode();
		if (DGOCBGIPNOG)
		{
			num ^= DGOCBGIPNOG.GetHashCode();
		}
		if (DHFOFEGEJEO != 0)
		{
			num ^= DHFOFEGEJEO.GetHashCode();
		}
		if (JOPLCBMAPIL != 0)
		{
			num ^= JOPLCBMAPIL.GetHashCode();
		}
		if (BJFDANKNIIG != null)
		{
			num ^= DHJGDCCHHLJ.GetHashCode();
		}
		if (PEOLAACDBOE != 0)
		{
			num ^= PEOLAACDBOE.GetHashCode();
		}
		num ^= JMMHIKCPODH.GetHashCode();
		num ^= GLHDHIHJKHJ.GetHashCode();
		num ^= ELPGKAOAICA.GetHashCode();
		if (GIBCNDHBMDC != 0)
		{
			num ^= GIBCNDHBMDC.GetHashCode();
		}
		if (GPAOGCNCMBA)
		{
			num ^= GPAOGCNCMBA.GetHashCode();
		}
		num ^= GAPDFJLGBDC.GetHashCode();
		if (LPJNOCONMPG != null)
		{
			num ^= EOANLINFGBI.GetHashCode();
		}
		if (ACANFJOPNGO != null)
		{
			num ^= HIOILAMLCPO.GetHashCode();
		}
		num ^= HPHFCPFDMCM.GetHashCode();
		if (DOEHPAKFOOF != null)
		{
			num ^= JJAKCNKJDMF.GetHashCode();
		}
		if (BCEHKIGIPPL != null)
		{
			num ^= KPMCBNJKFGP.GetHashCode();
		}
		if (LJNMPLJCHDG != 0)
		{
			num ^= LJNMPLJCHDG.GetHashCode();
		}
		num ^= AKEFGDNLCMF.GetHashCode();
		if (NAGJKPGKNNL != null)
		{
			num ^= DFGMFOHMBBI.GetHashCode();
		}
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
		num += LAEEEBBFJIA.CalculateSize(NOPCDOGLMNN);
		num += EIKIEKDJDIN.CalculateSize(HGBEIBHKAPK);
		if (KPIGMDICPFO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(KPIGMDICPFO);
		}
		num += HFFOAFMMIPA.CalculateSize(CDFLLLOMJBF);
		num += OPNODECNNFF.CalculateSize(FNJNEMPFLFD);
		num += CCDCHMJNHMJ.CalculateSize(HLPJDCEMKAF);
		if (HKIFKEJBCBM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HMNKDBFJBOF);
		}
		num += LHPCEHKNOJK.CalculateSize(LEFDDKCONDP);
		if (DGOCBGIPNOG)
		{
			num += 3;
		}
		if (DHFOFEGEJEO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DHFOFEGEJEO);
		}
		if (JOPLCBMAPIL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JOPLCBMAPIL);
		}
		if (BJFDANKNIIG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DHJGDCCHHLJ);
		}
		if (PEOLAACDBOE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PEOLAACDBOE);
		}
		num += ICMBHIGONLL.CalculateSize(HNNMNCOLFJF);
		num += PCFHKGJOMKK.CalculateSize(ECAEFIABGGA);
		num += JDMICGNEGIO.CalculateSize(ELDODMELBDM);
		if (GIBCNDHBMDC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GIBCNDHBMDC);
		}
		if (GPAOGCNCMBA)
		{
			num += 3;
		}
		num += MIFFOJEBOFJ.CalculateSize(BBPPFJFCGNC);
		if (LPJNOCONMPG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EOANLINFGBI);
		}
		if (ACANFJOPNGO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HIOILAMLCPO);
		}
		num += OBBCDCNHNJB.CalculateSize(BBENMODADDE);
		if (DOEHPAKFOOF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JJAKCNKJDMF);
		}
		if (BCEHKIGIPPL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KPMCBNJKFGP);
		}
		if (LJNMPLJCHDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LJNMPLJCHDG);
		}
		num += AMFGNFGKONI.CalculateSize(GFHMAELEIKN);
		if (NAGJKPGKNNL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DFGMFOHMBBI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 18u:
				LAEEEBBFJIA.AddEntriesFrom(ref NJLELAOLJLP, NOPCDOGLMNN);
				break;
			case 32u:
			case 34u:
				EIKIEKDJDIN.AddEntriesFrom(ref NJLELAOLJLP, HGBEIBHKAPK);
				break;
			case 42u:
				KPIGMDICPFO = NJLELAOLJLP.ReadBytes();
				break;
			case 82u:
				HFFOAFMMIPA.AddEntriesFrom(ref NJLELAOLJLP, CDFLLLOMJBF);
				break;
			case 90u:
				OPNODECNNFF.AddEntriesFrom(ref NJLELAOLJLP, FNJNEMPFLFD);
				break;
			case 114u:
				CCDCHMJNHMJ.AddEntriesFrom(ref NJLELAOLJLP, HLPJDCEMKAF);
				break;
			case 122u:
				if (HKIFKEJBCBM == null)
				{
					HMNKDBFJBOF = new FLCDGBIOPLE();
				}
				NJLELAOLJLP.ReadMessage(HMNKDBFJBOF);
				break;
			case 130u:
				LHPCEHKNOJK.AddEntriesFrom(ref NJLELAOLJLP, LEFDDKCONDP);
				break;
			case 136u:
				DGOCBGIPNOG = NJLELAOLJLP.ReadBool();
				break;
			case 144u:
				DHFOFEGEJEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				JOPLCBMAPIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				if (BJFDANKNIIG == null)
				{
					DHJGDCCHHLJ = new FNFPCNJCMPF();
				}
				NJLELAOLJLP.ReadMessage(DHJGDCCHHLJ);
				break;
			case 168u:
				PEOLAACDBOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 178u:
				ICMBHIGONLL.AddEntriesFrom(ref NJLELAOLJLP, HNNMNCOLFJF);
				break;
			case 186u:
				PCFHKGJOMKK.AddEntriesFrom(ref NJLELAOLJLP, ECAEFIABGGA);
				break;
			case 202u:
				JDMICGNEGIO.AddEntriesFrom(ref NJLELAOLJLP, ELDODMELBDM);
				break;
			case 208u:
				GIBCNDHBMDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				GPAOGCNCMBA = NJLELAOLJLP.ReadBool();
				break;
			case 226u:
				MIFFOJEBOFJ.AddEntriesFrom(ref NJLELAOLJLP, BBPPFJFCGNC);
				break;
			case 234u:
				if (LPJNOCONMPG == null)
				{
					EOANLINFGBI = new BCACJPLJOIB();
				}
				NJLELAOLJLP.ReadMessage(EOANLINFGBI);
				break;
			case 242u:
				if (ACANFJOPNGO == null)
				{
					HIOILAMLCPO = new ODPMLLBDDLN();
				}
				NJLELAOLJLP.ReadMessage(HIOILAMLCPO);
				break;
			case 250u:
				OBBCDCNHNJB.AddEntriesFrom(ref NJLELAOLJLP, BBENMODADDE);
				break;
			case 258u:
				if (DOEHPAKFOOF == null)
				{
					JJAKCNKJDMF = new MLNCOKHAKOO();
				}
				NJLELAOLJLP.ReadMessage(JJAKCNKJDMF);
				break;
			case 266u:
				if (BCEHKIGIPPL == null)
				{
					KPMCBNJKFGP = new EOCBKKBJFJM();
				}
				NJLELAOLJLP.ReadMessage(KPMCBNJKFGP);
				break;
			case 272u:
				LJNMPLJCHDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 282u:
				AMFGNFGKONI.AddEntriesFrom(ref NJLELAOLJLP, GFHMAELEIKN);
				break;
			case 378u:
				if (NAGJKPGKNNL == null)
				{
					DFGMFOHMBBI = new IDDCPLALBNL();
				}
				NJLELAOLJLP.ReadMessage(DFGMFOHMBBI);
				break;
			}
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
	public EOILPACJMML(EOILPACJMML FAGMGGJEEDO)
		: this()
	{
		LAEEEBBFJIA = FAGMGGJEEDO.LAEEEBBFJIA.Clone();
		EIKIEKDJDIN = FAGMGGJEEDO.EIKIEKDJDIN.Clone();
		COFFEMCGNNO = FAGMGGJEEDO.COFFEMCGNNO;
		HFFOAFMMIPA = FAGMGGJEEDO.HFFOAFMMIPA.Clone();
		OPNODECNNFF = FAGMGGJEEDO.OPNODECNNFF.Clone();
		CCDCHMJNHMJ = FAGMGGJEEDO.CCDCHMJNHMJ.Clone();
		HKIFKEJBCBM = ((FAGMGGJEEDO.HKIFKEJBCBM != null) ? FAGMGGJEEDO.HKIFKEJBCBM.Clone() : null);
		LHPCEHKNOJK = FAGMGGJEEDO.LHPCEHKNOJK.Clone();
		MAHOOLNHLFO = FAGMGGJEEDO.MAHOOLNHLFO;
		HALFKPDBIFM = FAGMGGJEEDO.HALFKPDBIFM;
		JDGCGHLHEMP = FAGMGGJEEDO.JDGCGHLHEMP;
		BJFDANKNIIG = ((FAGMGGJEEDO.BJFDANKNIIG != null) ? FAGMGGJEEDO.BJFDANKNIIG.Clone() : null);
		OEILNAJJNAK = FAGMGGJEEDO.OEILNAJJNAK;
		ICMBHIGONLL = FAGMGGJEEDO.ICMBHIGONLL.Clone();
		PCFHKGJOMKK = FAGMGGJEEDO.PCFHKGJOMKK.Clone();
		JDMICGNEGIO = FAGMGGJEEDO.JDMICGNEGIO.Clone();
		EKHJBPLMACN = FAGMGGJEEDO.EKHJBPLMACN;
		HJPPFJHHFPD = FAGMGGJEEDO.HJPPFJHHFPD;
		MIFFOJEBOFJ = FAGMGGJEEDO.MIFFOJEBOFJ.Clone();
		LPJNOCONMPG = ((FAGMGGJEEDO.LPJNOCONMPG != null) ? FAGMGGJEEDO.LPJNOCONMPG.Clone() : null);
		ACANFJOPNGO = ((FAGMGGJEEDO.ACANFJOPNGO != null) ? FAGMGGJEEDO.ACANFJOPNGO.Clone() : null);
		OBBCDCNHNJB = FAGMGGJEEDO.OBBCDCNHNJB.Clone();
		DOEHPAKFOOF = ((FAGMGGJEEDO.DOEHPAKFOOF != null) ? FAGMGGJEEDO.DOEHPAKFOOF.Clone() : null);
		BCEHKIGIPPL = ((FAGMGGJEEDO.BCEHKIGIPPL != null) ? FAGMGGJEEDO.BCEHKIGIPPL.Clone() : null);
		MOMPDCPEHBK = FAGMGGJEEDO.MOMPDCPEHBK;
		AMFGNFGKONI = FAGMGGJEEDO.AMFGNFGKONI.Clone();
		NAGJKPGKNNL = ((FAGMGGJEEDO.NAGJKPGKNNL != null) ? FAGMGGJEEDO.NAGJKPGKNNL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LAEEEBBFJIA.WriteTo(ref PIDKCNDGKEF, NOPCDOGLMNN);
		EIKIEKDJDIN.WriteTo(ref PIDKCNDGKEF, HGBEIBHKAPK);
		if (KPIGMDICPFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteBytes(KPIGMDICPFO);
		}
		HFFOAFMMIPA.WriteTo(ref PIDKCNDGKEF, CDFLLLOMJBF);
		OPNODECNNFF.WriteTo(ref PIDKCNDGKEF, FNJNEMPFLFD);
		CCDCHMJNHMJ.WriteTo(ref PIDKCNDGKEF, HLPJDCEMKAF);
		if (HKIFKEJBCBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(HMNKDBFJBOF);
		}
		LHPCEHKNOJK.WriteTo(ref PIDKCNDGKEF, LEFDDKCONDP);
		if (DGOCBGIPNOG)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(DGOCBGIPNOG);
		}
		if (DHFOFEGEJEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(DHFOFEGEJEO);
		}
		if (JOPLCBMAPIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(JOPLCBMAPIL);
		}
		if (BJFDANKNIIG != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(DHJGDCCHHLJ);
		}
		if (PEOLAACDBOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(PEOLAACDBOE);
		}
		ICMBHIGONLL.WriteTo(ref PIDKCNDGKEF, HNNMNCOLFJF);
		PCFHKGJOMKK.WriteTo(ref PIDKCNDGKEF, ECAEFIABGGA);
		JDMICGNEGIO.WriteTo(ref PIDKCNDGKEF, ELDODMELBDM);
		if (GIBCNDHBMDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(GIBCNDHBMDC);
		}
		if (GPAOGCNCMBA)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteBool(GPAOGCNCMBA);
		}
		MIFFOJEBOFJ.WriteTo(ref PIDKCNDGKEF, BBPPFJFCGNC);
		if (LPJNOCONMPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteMessage(EOANLINFGBI);
		}
		if (ACANFJOPNGO != null)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteMessage(HIOILAMLCPO);
		}
		OBBCDCNHNJB.WriteTo(ref PIDKCNDGKEF, BBENMODADDE);
		if (DOEHPAKFOOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(JJAKCNKJDMF);
		}
		if (BCEHKIGIPPL != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteMessage(KPMCBNJKFGP);
		}
		if (LJNMPLJCHDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(LJNMPLJCHDG);
		}
		AMFGNFGKONI.WriteTo(ref PIDKCNDGKEF, GFHMAELEIKN);
		if (NAGJKPGKNNL != null)
		{
			PIDKCNDGKEF.WriteRawTag(250, 2);
			PIDKCNDGKEF.WriteMessage(DFGMFOHMBBI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOILPACJMML Clone()
	{
		return new EOILPACJMML(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EOILPACJMML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		LAEEEBBFJIA.Add(FAGMGGJEEDO.LAEEEBBFJIA);
		EIKIEKDJDIN.Add(FAGMGGJEEDO.EIKIEKDJDIN);
		if (FAGMGGJEEDO.KPIGMDICPFO.Length != 0)
		{
			KPIGMDICPFO = FAGMGGJEEDO.KPIGMDICPFO;
		}
		HFFOAFMMIPA.Add(FAGMGGJEEDO.HFFOAFMMIPA);
		OPNODECNNFF.Add(FAGMGGJEEDO.OPNODECNNFF);
		CCDCHMJNHMJ.Add(FAGMGGJEEDO.CCDCHMJNHMJ);
		if (FAGMGGJEEDO.HKIFKEJBCBM != null)
		{
			if (HKIFKEJBCBM == null)
			{
				HMNKDBFJBOF = new FLCDGBIOPLE();
			}
			HMNKDBFJBOF.MergeFrom(FAGMGGJEEDO.HMNKDBFJBOF);
		}
		LHPCEHKNOJK.Add(FAGMGGJEEDO.LHPCEHKNOJK);
		if (FAGMGGJEEDO.DGOCBGIPNOG)
		{
			DGOCBGIPNOG = FAGMGGJEEDO.DGOCBGIPNOG;
		}
		if (FAGMGGJEEDO.DHFOFEGEJEO != 0)
		{
			DHFOFEGEJEO = FAGMGGJEEDO.DHFOFEGEJEO;
		}
		if (FAGMGGJEEDO.JOPLCBMAPIL != 0)
		{
			JOPLCBMAPIL = FAGMGGJEEDO.JOPLCBMAPIL;
		}
		if (FAGMGGJEEDO.BJFDANKNIIG != null)
		{
			if (BJFDANKNIIG == null)
			{
				DHJGDCCHHLJ = new FNFPCNJCMPF();
			}
			DHJGDCCHHLJ.MergeFrom(FAGMGGJEEDO.DHJGDCCHHLJ);
		}
		if (FAGMGGJEEDO.PEOLAACDBOE != 0)
		{
			PEOLAACDBOE = FAGMGGJEEDO.PEOLAACDBOE;
		}
		ICMBHIGONLL.Add(FAGMGGJEEDO.ICMBHIGONLL);
		PCFHKGJOMKK.Add(FAGMGGJEEDO.PCFHKGJOMKK);
		JDMICGNEGIO.Add(FAGMGGJEEDO.JDMICGNEGIO);
		if (FAGMGGJEEDO.GIBCNDHBMDC != 0)
		{
			GIBCNDHBMDC = FAGMGGJEEDO.GIBCNDHBMDC;
		}
		if (FAGMGGJEEDO.GPAOGCNCMBA)
		{
			GPAOGCNCMBA = FAGMGGJEEDO.GPAOGCNCMBA;
		}
		MIFFOJEBOFJ.Add(FAGMGGJEEDO.MIFFOJEBOFJ);
		if (FAGMGGJEEDO.LPJNOCONMPG != null)
		{
			if (LPJNOCONMPG == null)
			{
				EOANLINFGBI = new BCACJPLJOIB();
			}
			EOANLINFGBI.MergeFrom(FAGMGGJEEDO.EOANLINFGBI);
		}
		if (FAGMGGJEEDO.ACANFJOPNGO != null)
		{
			if (ACANFJOPNGO == null)
			{
				HIOILAMLCPO = new ODPMLLBDDLN();
			}
			HIOILAMLCPO.MergeFrom(FAGMGGJEEDO.HIOILAMLCPO);
		}
		OBBCDCNHNJB.Add(FAGMGGJEEDO.OBBCDCNHNJB);
		if (FAGMGGJEEDO.DOEHPAKFOOF != null)
		{
			if (DOEHPAKFOOF == null)
			{
				JJAKCNKJDMF = new MLNCOKHAKOO();
			}
			JJAKCNKJDMF.MergeFrom(FAGMGGJEEDO.JJAKCNKJDMF);
		}
		if (FAGMGGJEEDO.BCEHKIGIPPL != null)
		{
			if (BCEHKIGIPPL == null)
			{
				KPMCBNJKFGP = new EOCBKKBJFJM();
			}
			KPMCBNJKFGP.MergeFrom(FAGMGGJEEDO.KPMCBNJKFGP);
		}
		if (FAGMGGJEEDO.LJNMPLJCHDG != 0)
		{
			LJNMPLJCHDG = FAGMGGJEEDO.LJNMPLJCHDG;
		}
		AMFGNFGKONI.Add(FAGMGGJEEDO.AMFGNFGKONI);
		if (FAGMGGJEEDO.NAGJKPGKNNL != null)
		{
			if (NAGJKPGKNNL == null)
			{
				DFGMFOHMBBI = new IDDCPLALBNL();
			}
			DFGMFOHMBBI.MergeFrom(FAGMGGJEEDO.DFGMFOHMBBI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOILPACJMML);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EOILPACJMML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HJGEGCDHKEF.Equals(FAGMGGJEEDO.HJGEGCDHKEF))
		{
			return false;
		}
		if (!EIKIEKDJDIN.Equals(FAGMGGJEEDO.EIKIEKDJDIN))
		{
			return false;
		}
		if (KPIGMDICPFO != FAGMGGJEEDO.KPIGMDICPFO)
		{
			return false;
		}
		if (!BCOHPJOIJDD.Equals(FAGMGGJEEDO.BCOHPJOIJDD))
		{
			return false;
		}
		if (!KHLGLKDPGFI.Equals(FAGMGGJEEDO.KHLGLKDPGFI))
		{
			return false;
		}
		if (!GECJADBICAK.Equals(FAGMGGJEEDO.GECJADBICAK))
		{
			return false;
		}
		if (!object.Equals(HMNKDBFJBOF, FAGMGGJEEDO.HMNKDBFJBOF))
		{
			return false;
		}
		if (!DAOGMJOEPGH.Equals(FAGMGGJEEDO.DAOGMJOEPGH))
		{
			return false;
		}
		if (DGOCBGIPNOG != FAGMGGJEEDO.DGOCBGIPNOG)
		{
			return false;
		}
		if (DHFOFEGEJEO != FAGMGGJEEDO.DHFOFEGEJEO)
		{
			return false;
		}
		if (JOPLCBMAPIL != FAGMGGJEEDO.JOPLCBMAPIL)
		{
			return false;
		}
		if (!object.Equals(DHJGDCCHHLJ, FAGMGGJEEDO.DHJGDCCHHLJ))
		{
			return false;
		}
		if (PEOLAACDBOE != FAGMGGJEEDO.PEOLAACDBOE)
		{
			return false;
		}
		if (!JMMHIKCPODH.Equals(FAGMGGJEEDO.JMMHIKCPODH))
		{
			return false;
		}
		if (!GLHDHIHJKHJ.Equals(FAGMGGJEEDO.GLHDHIHJKHJ))
		{
			return false;
		}
		if (!ELPGKAOAICA.Equals(FAGMGGJEEDO.ELPGKAOAICA))
		{
			return false;
		}
		if (GIBCNDHBMDC != FAGMGGJEEDO.GIBCNDHBMDC)
		{
			return false;
		}
		if (GPAOGCNCMBA != FAGMGGJEEDO.GPAOGCNCMBA)
		{
			return false;
		}
		if (!GAPDFJLGBDC.Equals(FAGMGGJEEDO.GAPDFJLGBDC))
		{
			return false;
		}
		if (!object.Equals(EOANLINFGBI, FAGMGGJEEDO.EOANLINFGBI))
		{
			return false;
		}
		if (!object.Equals(HIOILAMLCPO, FAGMGGJEEDO.HIOILAMLCPO))
		{
			return false;
		}
		if (!HPHFCPFDMCM.Equals(FAGMGGJEEDO.HPHFCPFDMCM))
		{
			return false;
		}
		if (!object.Equals(JJAKCNKJDMF, FAGMGGJEEDO.JJAKCNKJDMF))
		{
			return false;
		}
		if (!object.Equals(KPMCBNJKFGP, FAGMGGJEEDO.KPMCBNJKFGP))
		{
			return false;
		}
		if (LJNMPLJCHDG != FAGMGGJEEDO.LJNMPLJCHDG)
		{
			return false;
		}
		if (!AKEFGDNLCMF.Equals(FAGMGGJEEDO.AKEFGDNLCMF))
		{
			return false;
		}
		if (!object.Equals(DFGMFOHMBBI, FAGMGGJEEDO.DFGMFOHMBBI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
