using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LGJFCFDAGDJ : IMessage<LGJFCFDAGDJ>, IMessage, IEquatable<LGJFCFDAGDJ>, IDeepCloneable<LGJFCFDAGDJ>, IBufferMessage
{
	private static readonly MessageParser<LGJFCFDAGDJ> MMNJJHHIGGP = new MessageParser<LGJFCFDAGDJ>(() => new LGJFCFDAGDJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDJMIONMOGH = 1;

	private static readonly FieldCodec<uint> OEAKJFHBMHJ = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> BDBMHMAMNCJ = new RepeatedField<uint>();

	public const int KMMLGJMNPCO = 2;

	private static readonly FieldCodec<uint> ICPMIPKBGOK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AAEBAEHEHCA = new RepeatedField<uint>();

	public const int DFDMFJEONPL = 3;

	private static readonly FieldCodec<ulong> KGFIBLBPHCE = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> MKBIKLLGGJP = new RepeatedField<ulong>();

	public const int EMBLOKCLHIF = 4;

	private ulong GKPBFNFGIEH;

	public const int MFGKLKEPJFJ = 5;

	private ulong KENDEPIBOJF;

	public const int CLMBENGKGKM = 6;

	private static readonly MapField<uint, int>.Codec HBLMMGMNDAO = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 50u);

	private readonly MapField<uint, int> CAJBCFFPBBL = new MapField<uint, int>();

	public const int GIKOAGJFEAJ = 7;

	private ulong MIMJBMGALBK;

	public const int FHGOFMBCMHA = 8;

	private uint DJBGIAHJKPF;

	public const int BPIPLEKLLPD = 9;

	private uint AFLMGNEODGM;

	public const int OPFGDLCDMOG = 10;

	private static readonly MapField<uint, int>.Codec EPFDGKGJKJG = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<uint, int> JJGEHGPBEKB = new MapField<uint, int>();

	public const int FIDEACJKFFO = 11;

	private static readonly MapField<uint, uint>.Codec KFJPCFNPFKC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 90u);

	private readonly MapField<uint, uint> KKOECDDBMBA = new MapField<uint, uint>();

	public const int DFNCLBABIAL = 12;

	private static readonly FieldCodec<int> DAHDALPMPGC = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> OLFLIMHJFHO = new RepeatedField<int>();

	public const int PCLMCIOBMNE = 13;

	private static readonly MapField<uint, uint>.Codec JNDDIJEDIKO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 106u);

	private readonly MapField<uint, uint> LFGDDBPOJOC = new MapField<uint, uint>();

	public const int ECPNCFMNBBL = 14;

	private static readonly FieldCodec<int> LGIBJPCOPCD = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> NCIOBDABILD = new RepeatedField<int>();

	public const int LGCNNLLPHOC = 15;

	private uint MKHINMMFCAA;

	public const int NJLDCMFGPIP = 16;

	private ulong HCHDDNGAPGM;

	public const int FBLFICNHFPF = 17;

	private uint HCOHINHGFOM;

	public const int MIFDAGKELLA = 18;

	private bool MCEOKEKLBFB;

	public const int HKDAFGAEGAM = 19;

	private bool KMOIMLKGHIM;

	public const int GDNKHCDJKFD = 20;

	private int NGCMPAEPNAG;

	public const int LPDMKABEHLJ = 21;

	private uint PPEKMLDDNND;

	public const int IFNMFLGPEHM = 22;

	private uint IDBMGEAGMCO;

	public const int BMPMNDIHOGM = 23;

	private static readonly FieldCodec<uint> ACJJBNMGLIC = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> MIJHGLLDOLA = new RepeatedField<uint>();

	public const int AOPLAHPGCDC = 24;

	private static readonly FieldCodec<uint> OKCDMEBPGOJ = FieldCodec.ForUInt32(194u);

	private readonly RepeatedField<uint> JMAEBOPAMBB = new RepeatedField<uint>();

	public const int FOOLAJILDJB = 25;

	private uint HGCCDBADOJK;

	public const int CPCPONMHKHE = 26;

	private bool FFHGDCNNOKH;

	public const int IIPHFKGJLIF = 27;

	private static readonly FieldCodec<int> PPEEPANNBPA = FieldCodec.ForInt32(218u);

	private readonly RepeatedField<int> GMOAGADPOHG = new RepeatedField<int>();

	public const int PHIBMNNLLMF = 28;

	private static readonly MapField<uint, int>.Codec DKLEACCECCJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 226u);

	private readonly MapField<uint, int> HEFCFBBGHIL = new MapField<uint, int>();

	public const int LHHGOEBDOEC = 29;

	private static readonly MapField<string, uint>.Codec BIHHOFGLIBG = new MapField<string, uint>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForUInt32(16u, 0u), 234u);

	private readonly MapField<string, uint> AEKOPCDBGDC = new MapField<string, uint>();

	public const int KHJBPEOBMHF = 30;

	private uint CMGCOEHHDNL;

	public const int AJPNPNPHEPH = 31;

	private uint KELMLDJLPNK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LGJFCFDAGDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ClientDataReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> KHALEGLMNOF => BDBMHMAMNCJ;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NFCAIFJFALP => AAEBAEHEHCA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<ulong> APNPOEMHCDO => MKBIKLLGGJP;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public ulong AGELBDDCGJG
	{
		get
		{
			return GKPBFNFGIEH;
		}
		set
		{
			GKPBFNFGIEH = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BPNOJGEDEBC
	{
		get
		{
			return KENDEPIBOJF;
		}
		set
		{
			KENDEPIBOJF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> BCNMFCMMDIJ => CAJBCFFPBBL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PLKEMDLEAEJ
	{
		get
		{
			return MIMJBMGALBK;
		}
		set
		{
			MIMJBMGALBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AACLJELPIMH
	{
		get
		{
			return DJBGIAHJKPF;
		}
		set
		{
			DJBGIAHJKPF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BHHMGFFCDHK
	{
		get
		{
			return AFLMGNEODGM;
		}
		set
		{
			AFLMGNEODGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> DHONMIEKDLN => JJGEHGPBEKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> LOIGLOAPNDN => KKOECDDBMBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> PIJHJOEHEPJ => OLFLIMHJFHO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CJDHLAHEGHA => LFGDDBPOJOC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> JDFHMGKADFD => NCIOBDABILD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CAMFEKNPODP
	{
		get
		{
			return MKHINMMFCAA;
		}
		set
		{
			MKHINMMFCAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong CAFDBPKBECA
	{
		get
		{
			return HCHDDNGAPGM;
		}
		set
		{
			HCHDDNGAPGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHGDFCHIEFM
	{
		get
		{
			return HCOHINHGFOM;
		}
		set
		{
			HCOHINHGFOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ANFLLBBMCIC
	{
		get
		{
			return MCEOKEKLBFB;
		}
		set
		{
			MCEOKEKLBFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GMJJIBAHGKG
	{
		get
		{
			return KMOIMLKGHIM;
		}
		set
		{
			KMOIMLKGHIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BGIMDPEOPBH
	{
		get
		{
			return NGCMPAEPNAG;
		}
		set
		{
			NGCMPAEPNAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NKJEBCCEHCA
	{
		get
		{
			return IDBMGEAGMCO;
		}
		set
		{
			IDBMGEAGMCO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DGMFAHHNFEN => MIJHGLLDOLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DDJBFCINEPG => JMAEBOPAMBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NDPPNIMHBJN
	{
		get
		{
			return HGCCDBADOJK;
		}
		set
		{
			HGCCDBADOJK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool OECEKAMCCPL
	{
		get
		{
			return FFHGDCNNOKH;
		}
		set
		{
			FFHGDCNNOKH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> AMEFGHLGJAL => GMOAGADPOHG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> LANELBJEDMP => HEFCFBBGHIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, uint> NKJOBOENLPI => AEKOPCDBGDC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PEOJEGGDMPF
	{
		get
		{
			return CMGCOEHHDNL;
		}
		set
		{
			CMGCOEHHDNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DGDILCLPBHC
	{
		get
		{
			return KELMLDJLPNK;
		}
		set
		{
			KELMLDJLPNK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LGJFCFDAGDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BDBMHMAMNCJ.Equals(FAGMGGJEEDO.BDBMHMAMNCJ))
		{
			return false;
		}
		if (!AAEBAEHEHCA.Equals(FAGMGGJEEDO.AAEBAEHEHCA))
		{
			return false;
		}
		if (!MKBIKLLGGJP.Equals(FAGMGGJEEDO.MKBIKLLGGJP))
		{
			return false;
		}
		if (AGELBDDCGJG != FAGMGGJEEDO.AGELBDDCGJG)
		{
			return false;
		}
		if (BPNOJGEDEBC != FAGMGGJEEDO.BPNOJGEDEBC)
		{
			return false;
		}
		if (!BCNMFCMMDIJ.Equals(FAGMGGJEEDO.BCNMFCMMDIJ))
		{
			return false;
		}
		if (PLKEMDLEAEJ != FAGMGGJEEDO.PLKEMDLEAEJ)
		{
			return false;
		}
		if (AACLJELPIMH != FAGMGGJEEDO.AACLJELPIMH)
		{
			return false;
		}
		if (BHHMGFFCDHK != FAGMGGJEEDO.BHHMGFFCDHK)
		{
			return false;
		}
		if (!DHONMIEKDLN.Equals(FAGMGGJEEDO.DHONMIEKDLN))
		{
			return false;
		}
		if (!LOIGLOAPNDN.Equals(FAGMGGJEEDO.LOIGLOAPNDN))
		{
			return false;
		}
		if (!OLFLIMHJFHO.Equals(FAGMGGJEEDO.OLFLIMHJFHO))
		{
			return false;
		}
		if (!CJDHLAHEGHA.Equals(FAGMGGJEEDO.CJDHLAHEGHA))
		{
			return false;
		}
		if (!NCIOBDABILD.Equals(FAGMGGJEEDO.NCIOBDABILD))
		{
			return false;
		}
		if (CAMFEKNPODP != FAGMGGJEEDO.CAMFEKNPODP)
		{
			return false;
		}
		if (CAFDBPKBECA != FAGMGGJEEDO.CAFDBPKBECA)
		{
			return false;
		}
		if (JHGDFCHIEFM != FAGMGGJEEDO.JHGDFCHIEFM)
		{
			return false;
		}
		if (ANFLLBBMCIC != FAGMGGJEEDO.ANFLLBBMCIC)
		{
			return false;
		}
		if (GMJJIBAHGKG != FAGMGGJEEDO.GMJJIBAHGKG)
		{
			return false;
		}
		if (BGIMDPEOPBH != FAGMGGJEEDO.BGIMDPEOPBH)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (NKJEBCCEHCA != FAGMGGJEEDO.NKJEBCCEHCA)
		{
			return false;
		}
		if (!MIJHGLLDOLA.Equals(FAGMGGJEEDO.MIJHGLLDOLA))
		{
			return false;
		}
		if (!JMAEBOPAMBB.Equals(FAGMGGJEEDO.JMAEBOPAMBB))
		{
			return false;
		}
		if (NDPPNIMHBJN != FAGMGGJEEDO.NDPPNIMHBJN)
		{
			return false;
		}
		if (OECEKAMCCPL != FAGMGGJEEDO.OECEKAMCCPL)
		{
			return false;
		}
		if (!GMOAGADPOHG.Equals(FAGMGGJEEDO.GMOAGADPOHG))
		{
			return false;
		}
		if (!LANELBJEDMP.Equals(FAGMGGJEEDO.LANELBJEDMP))
		{
			return false;
		}
		if (!NKJOBOENLPI.Equals(FAGMGGJEEDO.NKJOBOENLPI))
		{
			return false;
		}
		if (PEOJEGGDMPF != FAGMGGJEEDO.PEOJEGGDMPF)
		{
			return false;
		}
		if (DGDILCLPBHC != FAGMGGJEEDO.DGDILCLPBHC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BDBMHMAMNCJ.GetHashCode();
		num ^= AAEBAEHEHCA.GetHashCode();
		num ^= MKBIKLLGGJP.GetHashCode();
		if (AGELBDDCGJG != 0L)
		{
			num ^= AGELBDDCGJG.GetHashCode();
		}
		if (BPNOJGEDEBC != 0L)
		{
			num ^= BPNOJGEDEBC.GetHashCode();
		}
		num ^= BCNMFCMMDIJ.GetHashCode();
		if (PLKEMDLEAEJ != 0L)
		{
			num ^= PLKEMDLEAEJ.GetHashCode();
		}
		if (AACLJELPIMH != 0)
		{
			num ^= AACLJELPIMH.GetHashCode();
		}
		if (BHHMGFFCDHK != 0)
		{
			num ^= BHHMGFFCDHK.GetHashCode();
		}
		num ^= DHONMIEKDLN.GetHashCode();
		num ^= LOIGLOAPNDN.GetHashCode();
		num ^= OLFLIMHJFHO.GetHashCode();
		num ^= CJDHLAHEGHA.GetHashCode();
		num ^= NCIOBDABILD.GetHashCode();
		if (CAMFEKNPODP != 0)
		{
			num ^= CAMFEKNPODP.GetHashCode();
		}
		if (CAFDBPKBECA != 0L)
		{
			num ^= CAFDBPKBECA.GetHashCode();
		}
		if (JHGDFCHIEFM != 0)
		{
			num ^= JHGDFCHIEFM.GetHashCode();
		}
		if (ANFLLBBMCIC)
		{
			num ^= ANFLLBBMCIC.GetHashCode();
		}
		if (GMJJIBAHGKG)
		{
			num ^= GMJJIBAHGKG.GetHashCode();
		}
		if (BGIMDPEOPBH != 0)
		{
			num ^= BGIMDPEOPBH.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (NKJEBCCEHCA != 0)
		{
			num ^= NKJEBCCEHCA.GetHashCode();
		}
		num ^= MIJHGLLDOLA.GetHashCode();
		num ^= JMAEBOPAMBB.GetHashCode();
		if (NDPPNIMHBJN != 0)
		{
			num ^= NDPPNIMHBJN.GetHashCode();
		}
		if (OECEKAMCCPL)
		{
			num ^= OECEKAMCCPL.GetHashCode();
		}
		num ^= GMOAGADPOHG.GetHashCode();
		num ^= LANELBJEDMP.GetHashCode();
		num ^= NKJOBOENLPI.GetHashCode();
		if (PEOJEGGDMPF != 0)
		{
			num ^= PEOJEGGDMPF.GetHashCode();
		}
		if (DGDILCLPBHC != 0)
		{
			num ^= DGDILCLPBHC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGJFCFDAGDJ Clone()
	{
		return new LGJFCFDAGDJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGJFCFDAGDJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGJFCFDAGDJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 10u:
				BDBMHMAMNCJ.AddEntriesFrom(ref NJLELAOLJLP, OEAKJFHBMHJ);
				break;
			case 16u:
			case 18u:
				AAEBAEHEHCA.AddEntriesFrom(ref NJLELAOLJLP, ICPMIPKBGOK);
				break;
			case 24u:
			case 26u:
				MKBIKLLGGJP.AddEntriesFrom(ref NJLELAOLJLP, KGFIBLBPHCE);
				break;
			case 32u:
				AGELBDDCGJG = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				BPNOJGEDEBC = NJLELAOLJLP.ReadUInt64();
				break;
			case 50u:
				CAJBCFFPBBL.AddEntriesFrom(ref NJLELAOLJLP, HBLMMGMNDAO);
				break;
			case 56u:
				PLKEMDLEAEJ = NJLELAOLJLP.ReadUInt64();
				break;
			case 64u:
				AACLJELPIMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BHHMGFFCDHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				JJGEHGPBEKB.AddEntriesFrom(ref NJLELAOLJLP, EPFDGKGJKJG);
				break;
			case 90u:
				KKOECDDBMBA.AddEntriesFrom(ref NJLELAOLJLP, KFJPCFNPFKC);
				break;
			case 96u:
			case 98u:
				OLFLIMHJFHO.AddEntriesFrom(ref NJLELAOLJLP, DAHDALPMPGC);
				break;
			case 106u:
				LFGDDBPOJOC.AddEntriesFrom(ref NJLELAOLJLP, JNDDIJEDIKO);
				break;
			case 112u:
			case 114u:
				NCIOBDABILD.AddEntriesFrom(ref NJLELAOLJLP, LGIBJPCOPCD);
				break;
			case 120u:
				CAMFEKNPODP = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				CAFDBPKBECA = NJLELAOLJLP.ReadUInt64();
				break;
			case 136u:
				JHGDFCHIEFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				ANFLLBBMCIC = NJLELAOLJLP.ReadBool();
				break;
			case 152u:
				GMJJIBAHGKG = NJLELAOLJLP.ReadBool();
				break;
			case 160u:
				BGIMDPEOPBH = NJLELAOLJLP.ReadInt32();
				break;
			case 168u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				NKJEBCCEHCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
			case 186u:
				MIJHGLLDOLA.AddEntriesFrom(ref NJLELAOLJLP, ACJJBNMGLIC);
				break;
			case 192u:
			case 194u:
				JMAEBOPAMBB.AddEntriesFrom(ref NJLELAOLJLP, OKCDMEBPGOJ);
				break;
			case 200u:
				NDPPNIMHBJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				OECEKAMCCPL = NJLELAOLJLP.ReadBool();
				break;
			case 216u:
			case 218u:
				GMOAGADPOHG.AddEntriesFrom(ref NJLELAOLJLP, PPEEPANNBPA);
				break;
			case 226u:
				HEFCFBBGHIL.AddEntriesFrom(ref NJLELAOLJLP, DKLEACCECCJ);
				break;
			case 234u:
				AEKOPCDBGDC.AddEntriesFrom(ref NJLELAOLJLP, BIHHOFGLIBG);
				break;
			case 240u:
				PEOJEGGDMPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				DGDILCLPBHC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGJFCFDAGDJ(LGJFCFDAGDJ FAGMGGJEEDO)
		: this()
	{
		BDBMHMAMNCJ = FAGMGGJEEDO.BDBMHMAMNCJ.Clone();
		AAEBAEHEHCA = FAGMGGJEEDO.AAEBAEHEHCA.Clone();
		MKBIKLLGGJP = FAGMGGJEEDO.MKBIKLLGGJP.Clone();
		GKPBFNFGIEH = FAGMGGJEEDO.GKPBFNFGIEH;
		KENDEPIBOJF = FAGMGGJEEDO.KENDEPIBOJF;
		CAJBCFFPBBL = FAGMGGJEEDO.CAJBCFFPBBL.Clone();
		MIMJBMGALBK = FAGMGGJEEDO.MIMJBMGALBK;
		DJBGIAHJKPF = FAGMGGJEEDO.DJBGIAHJKPF;
		AFLMGNEODGM = FAGMGGJEEDO.AFLMGNEODGM;
		JJGEHGPBEKB = FAGMGGJEEDO.JJGEHGPBEKB.Clone();
		KKOECDDBMBA = FAGMGGJEEDO.KKOECDDBMBA.Clone();
		OLFLIMHJFHO = FAGMGGJEEDO.OLFLIMHJFHO.Clone();
		LFGDDBPOJOC = FAGMGGJEEDO.LFGDDBPOJOC.Clone();
		NCIOBDABILD = FAGMGGJEEDO.NCIOBDABILD.Clone();
		MKHINMMFCAA = FAGMGGJEEDO.MKHINMMFCAA;
		HCHDDNGAPGM = FAGMGGJEEDO.HCHDDNGAPGM;
		HCOHINHGFOM = FAGMGGJEEDO.HCOHINHGFOM;
		MCEOKEKLBFB = FAGMGGJEEDO.MCEOKEKLBFB;
		KMOIMLKGHIM = FAGMGGJEEDO.KMOIMLKGHIM;
		NGCMPAEPNAG = FAGMGGJEEDO.NGCMPAEPNAG;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		IDBMGEAGMCO = FAGMGGJEEDO.IDBMGEAGMCO;
		MIJHGLLDOLA = FAGMGGJEEDO.MIJHGLLDOLA.Clone();
		JMAEBOPAMBB = FAGMGGJEEDO.JMAEBOPAMBB.Clone();
		HGCCDBADOJK = FAGMGGJEEDO.HGCCDBADOJK;
		FFHGDCNNOKH = FAGMGGJEEDO.FFHGDCNNOKH;
		GMOAGADPOHG = FAGMGGJEEDO.GMOAGADPOHG.Clone();
		HEFCFBBGHIL = FAGMGGJEEDO.HEFCFBBGHIL.Clone();
		AEKOPCDBGDC = FAGMGGJEEDO.AEKOPCDBGDC.Clone();
		CMGCOEHHDNL = FAGMGGJEEDO.CMGCOEHHDNL;
		KELMLDJLPNK = FAGMGGJEEDO.KELMLDJLPNK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BDBMHMAMNCJ.CalculateSize(OEAKJFHBMHJ);
		num += AAEBAEHEHCA.CalculateSize(ICPMIPKBGOK);
		num += MKBIKLLGGJP.CalculateSize(KGFIBLBPHCE);
		if (AGELBDDCGJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AGELBDDCGJG);
		}
		if (BPNOJGEDEBC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BPNOJGEDEBC);
		}
		num += CAJBCFFPBBL.CalculateSize(HBLMMGMNDAO);
		if (PLKEMDLEAEJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PLKEMDLEAEJ);
		}
		if (AACLJELPIMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AACLJELPIMH);
		}
		if (BHHMGFFCDHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHMGFFCDHK);
		}
		num += JJGEHGPBEKB.CalculateSize(EPFDGKGJKJG);
		num += KKOECDDBMBA.CalculateSize(KFJPCFNPFKC);
		num += OLFLIMHJFHO.CalculateSize(DAHDALPMPGC);
		num += LFGDDBPOJOC.CalculateSize(JNDDIJEDIKO);
		num += NCIOBDABILD.CalculateSize(LGIBJPCOPCD);
		if (CAMFEKNPODP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAMFEKNPODP);
		}
		if (CAFDBPKBECA != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(CAFDBPKBECA);
		}
		if (JHGDFCHIEFM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JHGDFCHIEFM);
		}
		if (ANFLLBBMCIC)
		{
			num += 3;
		}
		if (GMJJIBAHGKG)
		{
			num += 3;
		}
		if (BGIMDPEOPBH != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BGIMDPEOPBH);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (NKJEBCCEHCA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NKJEBCCEHCA);
		}
		num += MIJHGLLDOLA.CalculateSize(ACJJBNMGLIC);
		num += JMAEBOPAMBB.CalculateSize(OKCDMEBPGOJ);
		if (NDPPNIMHBJN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NDPPNIMHBJN);
		}
		if (OECEKAMCCPL)
		{
			num += 3;
		}
		num += GMOAGADPOHG.CalculateSize(PPEEPANNBPA);
		num += HEFCFBBGHIL.CalculateSize(DKLEACCECCJ);
		num += AEKOPCDBGDC.CalculateSize(BIHHOFGLIBG);
		if (PEOJEGGDMPF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PEOJEGGDMPF);
		}
		if (DGDILCLPBHC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DGDILCLPBHC);
		}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BDBMHMAMNCJ.WriteTo(ref PIDKCNDGKEF, OEAKJFHBMHJ);
		AAEBAEHEHCA.WriteTo(ref PIDKCNDGKEF, ICPMIPKBGOK);
		MKBIKLLGGJP.WriteTo(ref PIDKCNDGKEF, KGFIBLBPHCE);
		if (AGELBDDCGJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(AGELBDDCGJG);
		}
		if (BPNOJGEDEBC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(BPNOJGEDEBC);
		}
		CAJBCFFPBBL.WriteTo(ref PIDKCNDGKEF, HBLMMGMNDAO);
		if (PLKEMDLEAEJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(PLKEMDLEAEJ);
		}
		if (AACLJELPIMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AACLJELPIMH);
		}
		if (BHHMGFFCDHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BHHMGFFCDHK);
		}
		JJGEHGPBEKB.WriteTo(ref PIDKCNDGKEF, EPFDGKGJKJG);
		KKOECDDBMBA.WriteTo(ref PIDKCNDGKEF, KFJPCFNPFKC);
		OLFLIMHJFHO.WriteTo(ref PIDKCNDGKEF, DAHDALPMPGC);
		LFGDDBPOJOC.WriteTo(ref PIDKCNDGKEF, JNDDIJEDIKO);
		NCIOBDABILD.WriteTo(ref PIDKCNDGKEF, LGIBJPCOPCD);
		if (CAMFEKNPODP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CAMFEKNPODP);
		}
		if (CAFDBPKBECA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt64(CAFDBPKBECA);
		}
		if (JHGDFCHIEFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(JHGDFCHIEFM);
		}
		if (ANFLLBBMCIC)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteBool(ANFLLBBMCIC);
		}
		if (GMJJIBAHGKG)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(GMJJIBAHGKG);
		}
		if (BGIMDPEOPBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteInt32(BGIMDPEOPBH);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (NKJEBCCEHCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(NKJEBCCEHCA);
		}
		MIJHGLLDOLA.WriteTo(ref PIDKCNDGKEF, ACJJBNMGLIC);
		JMAEBOPAMBB.WriteTo(ref PIDKCNDGKEF, OKCDMEBPGOJ);
		if (NDPPNIMHBJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(NDPPNIMHBJN);
		}
		if (OECEKAMCCPL)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteBool(OECEKAMCCPL);
		}
		GMOAGADPOHG.WriteTo(ref PIDKCNDGKEF, PPEEPANNBPA);
		HEFCFBBGHIL.WriteTo(ref PIDKCNDGKEF, DKLEACCECCJ);
		AEKOPCDBGDC.WriteTo(ref PIDKCNDGKEF, BIHHOFGLIBG);
		if (PEOJEGGDMPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(PEOJEGGDMPF);
		}
		if (DGDILCLPBHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(DGDILCLPBHC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LGJFCFDAGDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BDBMHMAMNCJ.Add(FAGMGGJEEDO.BDBMHMAMNCJ);
			AAEBAEHEHCA.Add(FAGMGGJEEDO.AAEBAEHEHCA);
			MKBIKLLGGJP.Add(FAGMGGJEEDO.MKBIKLLGGJP);
			if (FAGMGGJEEDO.AGELBDDCGJG != 0L)
			{
				AGELBDDCGJG = FAGMGGJEEDO.AGELBDDCGJG;
			}
			if (FAGMGGJEEDO.BPNOJGEDEBC != 0L)
			{
				BPNOJGEDEBC = FAGMGGJEEDO.BPNOJGEDEBC;
			}
			CAJBCFFPBBL.Add(FAGMGGJEEDO.CAJBCFFPBBL);
			if (FAGMGGJEEDO.PLKEMDLEAEJ != 0L)
			{
				PLKEMDLEAEJ = FAGMGGJEEDO.PLKEMDLEAEJ;
			}
			if (FAGMGGJEEDO.AACLJELPIMH != 0)
			{
				AACLJELPIMH = FAGMGGJEEDO.AACLJELPIMH;
			}
			if (FAGMGGJEEDO.BHHMGFFCDHK != 0)
			{
				BHHMGFFCDHK = FAGMGGJEEDO.BHHMGFFCDHK;
			}
			JJGEHGPBEKB.Add(FAGMGGJEEDO.JJGEHGPBEKB);
			KKOECDDBMBA.Add(FAGMGGJEEDO.KKOECDDBMBA);
			OLFLIMHJFHO.Add(FAGMGGJEEDO.OLFLIMHJFHO);
			LFGDDBPOJOC.Add(FAGMGGJEEDO.LFGDDBPOJOC);
			NCIOBDABILD.Add(FAGMGGJEEDO.NCIOBDABILD);
			if (FAGMGGJEEDO.CAMFEKNPODP != 0)
			{
				CAMFEKNPODP = FAGMGGJEEDO.CAMFEKNPODP;
			}
			if (FAGMGGJEEDO.CAFDBPKBECA != 0L)
			{
				CAFDBPKBECA = FAGMGGJEEDO.CAFDBPKBECA;
			}
			if (FAGMGGJEEDO.JHGDFCHIEFM != 0)
			{
				JHGDFCHIEFM = FAGMGGJEEDO.JHGDFCHIEFM;
			}
			if (FAGMGGJEEDO.ANFLLBBMCIC)
			{
				ANFLLBBMCIC = FAGMGGJEEDO.ANFLLBBMCIC;
			}
			if (FAGMGGJEEDO.GMJJIBAHGKG)
			{
				GMJJIBAHGKG = FAGMGGJEEDO.GMJJIBAHGKG;
			}
			if (FAGMGGJEEDO.BGIMDPEOPBH != 0)
			{
				BGIMDPEOPBH = FAGMGGJEEDO.BGIMDPEOPBH;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.NKJEBCCEHCA != 0)
			{
				NKJEBCCEHCA = FAGMGGJEEDO.NKJEBCCEHCA;
			}
			MIJHGLLDOLA.Add(FAGMGGJEEDO.MIJHGLLDOLA);
			JMAEBOPAMBB.Add(FAGMGGJEEDO.JMAEBOPAMBB);
			if (FAGMGGJEEDO.NDPPNIMHBJN != 0)
			{
				NDPPNIMHBJN = FAGMGGJEEDO.NDPPNIMHBJN;
			}
			if (FAGMGGJEEDO.OECEKAMCCPL)
			{
				OECEKAMCCPL = FAGMGGJEEDO.OECEKAMCCPL;
			}
			GMOAGADPOHG.Add(FAGMGGJEEDO.GMOAGADPOHG);
			HEFCFBBGHIL.Add(FAGMGGJEEDO.HEFCFBBGHIL);
			AEKOPCDBGDC.Add(FAGMGGJEEDO.AEKOPCDBGDC);
			if (FAGMGGJEEDO.PEOJEGGDMPF != 0)
			{
				PEOJEGGDMPF = FAGMGGJEEDO.PEOJEGGDMPF;
			}
			if (FAGMGGJEEDO.DGDILCLPBHC != 0)
			{
				DGDILCLPBHC = FAGMGGJEEDO.DGDILCLPBHC;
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
}
