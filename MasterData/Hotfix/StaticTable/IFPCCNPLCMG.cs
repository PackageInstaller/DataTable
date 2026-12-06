using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFPCCNPLCMG : FNJFJGIKAEC, IMessage<IFPCCNPLCMG>, IMessage, IEquatable<IFPCCNPLCMG>, IDeepCloneable<IFPCCNPLCMG>
{
	private static readonly MessageParser<IFPCCNPLCMG> MMNJJHHIGGP = new MessageParser<IFPCCNPLCMG>(() => new IFPCCNPLCMG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private string KCBCLDAGKAK = "";

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int HKKKCBGPEBO = 5;

	private uint FEJJBALAEIF;

	public const int IHNECKNKPDM = 6;

	private uint HCJGPAOAMBL;

	public const int LHJBCCHLLHB = 7;

	private static readonly MapField<uint, uint>.Codec KOPEEOBOAOH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> OABFILPBLDD = new MapField<uint, uint>();

	public const int CPOJDDHLENM = 8;

	private string AHFPFDBIOIG = "";

	public const int JOLDEFPANED = 9;

	private string PKKGCCJKPJF = "";

	public const int HJKLJJCAIAJ = 10;

	private string AKBMLNPLOGP = "";

	public const int ELOKKGKHKMG = 11;

	private string ELAPHHAKMCC = "";

	public const int KGHALPDHDLI = 12;

	private string CJMBAFPNNGJ = "";

	public const int JJCCFPCHKPD = 13;

	private string JGJMMPLCCHM = "";

	public const int GOOOIILDPKH = 14;

	private string HFFOJGICMHG = "";

	public const int IPMOMPOOHDE = 15;

	private string KMFGBNLICBP = "";

	public const int LBFHMMICFDI = 16;

	private int DCEPHEOBMLM;

	public const int MJBPDGNDJGN = 17;

	private static readonly FieldCodec<int> EIKHFMDFNEJ = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> HEGLOHLJPIK = new RepeatedField<int>();

	public const int DEANPCFJKHN = 18;

	private static readonly MapField<uint, uint>.Codec ODBAIBNJMAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 146u);

	private readonly MapField<uint, uint> FFHIHJPKGBN = new MapField<uint, uint>();

	public const int NLIMCGOGFHH = 19;

	private int PPFEPNHNFMI;

	public const int FIDJINCMPLC = 20;

	private static readonly FieldCodec<int> CFDPADJLEPP = FieldCodec.ForInt32(162u);

	private readonly RepeatedField<int> GBDLHCAPMKL = new RepeatedField<int>();

	public const int DNOFFIMNANN = 21;

	private static readonly FieldCodec<int> IBJMIDOJLKD = FieldCodec.ForInt32(170u);

	private readonly RepeatedField<int> LDDAJOANOFE = new RepeatedField<int>();

	public const int MHJNJLKDKFL = 22;

	private bool IKIACGPENOP;

	public const int BGKNNFNCLMJ = 23;

	private static readonly FieldCodec<uint> CEIFAKMKPEN = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> OJMLBJIBFCL = new RepeatedField<uint>();

	public const int LPPMFICONHM = 24;

	private uint JLPJCBCJNML;

	public const int MEOGFICHOEJ = 25;

	private static readonly MapField<uint, uint>.Codec NGCCCGKHAID = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 202u);

	private readonly MapField<uint, uint> JLGHCCCBEMI = new MapField<uint, uint>();

	public const int DLIDOPPJGDH = 26;

	private string HCBJODBMHIK = "";

	public const int IEFLPHDCMOC = 27;

	private uint GINDHEGBEFO;

	public const int OMKNDNDBIFP = 28;

	private uint JNBAFEMMNNE;

	public const int HHIMJPKHOEC = 29;

	private uint HNODCKEJLEO;

	public const int DBKKGFJEKJF = 30;

	private static readonly MapField<uint, uint>.Codec JBCBHDIHGKD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 242u);

	private readonly MapField<uint, uint> GENEOCKNLBH = new MapField<uint, uint>();

	public const int MOFDFKCHKAD = 31;

	private uint ICAENOCAEBL;

	public const int LLNNHFIALPG = 32;

	private static readonly FieldCodec<uint> KFPLAIEEJFM = FieldCodec.ForUInt32(258u);

	private readonly RepeatedField<uint> ODHNBMAOGDA = new RepeatedField<uint>();

	public const int BCEJOCCMAMF = 33;

	private uint HDGIEAINDKN;

	public const int MAEOCLKEIHN = 34;

	private uint CNHPBKMAEPA;

	public const int AJMGBPBOJID = 35;

	private string BMACJBCEGDD = "";

	public const int DDEHJICJIHD = 36;

	private uint INBEBHNKAPC;

	public const int EOIBIENCNFK = 37;

	private bool JGJJCPEFKIP;

	public const int DBEDONPENME = 38;

	private bool BHIOLLADJDJ;

	public const int OGGIKPKDAJH = 39;

	private static readonly MapField<uint, uint>.Codec JONOBPLGOBM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 314u);

	private readonly MapField<uint, uint> HHEIDPBFEIC = new MapField<uint, uint>();

	public const int DHJGLCKBLFC = 40;

	private uint ENNJLLLJGBC;

	public const int AKKPOJCHIPN = 41;

	private uint OLDLNOEGMAF;

	public const int AHHNCKJJLCD = 42;

	private uint LLJFGMAICGK;

	[DebuggerNonUserCode]
	public static MessageParser<IFPCCNPLCMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjMainReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJGMMCCJCNA
	{
		get
		{
			return HCJGPAOAMBL;
		}
		set
		{
			HCJGPAOAMBL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BFNMHCFDELN => OABFILPBLDD;

	[DebuggerNonUserCode]
	public string MKOAPFHOOAG
	{
		get
		{
			return AHFPFDBIOIG;
		}
		set
		{
			AHFPFDBIOIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LAMGFCFOLPK
	{
		get
		{
			return PKKGCCJKPJF;
		}
		set
		{
			PKKGCCJKPJF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HNGLFFIOPKA
	{
		get
		{
			return AKBMLNPLOGP;
		}
		set
		{
			AKBMLNPLOGP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DFKIPLMGIKO
	{
		get
		{
			return ELAPHHAKMCC;
		}
		set
		{
			ELAPHHAKMCC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HCNGNCINOEA
	{
		get
		{
			return CJMBAFPNNGJ;
		}
		set
		{
			CJMBAFPNNGJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CMOFMBFMMNA
	{
		get
		{
			return JGJMMPLCCHM;
		}
		set
		{
			JGJMMPLCCHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CGKOAAPMJPI
	{
		get
		{
			return HFFOJGICMHG;
		}
		set
		{
			HFFOJGICMHG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KDBLHDLFJDF
	{
		get
		{
			return KMFGBNLICBP;
		}
		set
		{
			KMFGBNLICBP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NOLNOKFAEFE
	{
		get
		{
			return DCEPHEOBMLM;
		}
		set
		{
			DCEPHEOBMLM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CEHCLFNIAGB => HEGLOHLJPIK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> PNHKPPGPBDL => FFHIHJPKGBN;

	[DebuggerNonUserCode]
	public int IMIELNBDNDD
	{
		get
		{
			return PPFEPNHNFMI;
		}
		set
		{
			PPFEPNHNFMI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MEPCOOMMAAK => GBDLHCAPMKL;

	[DebuggerNonUserCode]
	public RepeatedField<int> ANDJIDGGKCO => LDDAJOANOFE;

	[DebuggerNonUserCode]
	public bool BFHALLCDFLP
	{
		get
		{
			return IKIACGPENOP;
		}
		set
		{
			IKIACGPENOP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GKLPNMLKGAM => OJMLBJIBFCL;

	[DebuggerNonUserCode]
	public uint HDGHBFCIJEM
	{
		get
		{
			return JLPJCBCJNML;
		}
		set
		{
			JLPJCBCJNML = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GIOBJIADPGM => JLGHCCCBEMI;

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BIANBJLEOCL
	{
		get
		{
			return GINDHEGBEFO;
		}
		set
		{
			GINDHEGBEFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFIKPKIGAHJ
	{
		get
		{
			return JNBAFEMMNNE;
		}
		set
		{
			JNBAFEMMNNE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HOMMDAGDLKN
	{
		get
		{
			return HNODCKEJLEO;
		}
		set
		{
			HNODCKEJLEO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BCPJDEDFIHE => GENEOCKNLBH;

	[DebuggerNonUserCode]
	public uint NIFHPJGPCFM
	{
		get
		{
			return ICAENOCAEBL;
		}
		set
		{
			ICAENOCAEBL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PAHBAAHGMHP => ODHNBMAOGDA;

	[DebuggerNonUserCode]
	public uint DLOPGKDNDFA
	{
		get
		{
			return HDGIEAINDKN;
		}
		set
		{
			HDGIEAINDKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFDOBKBDDME
	{
		get
		{
			return CNHPBKMAEPA;
		}
		set
		{
			CNHPBKMAEPA = value;
		}
	}

	[DebuggerNonUserCode]
	public string DGGFIGIHFLK
	{
		get
		{
			return BMACJBCEGDD;
		}
		set
		{
			BMACJBCEGDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ICNNIMOGHKF
	{
		get
		{
			return INBEBHNKAPC;
		}
		set
		{
			INBEBHNKAPC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MJKFFOAOHGL
	{
		get
		{
			return JGJJCPEFKIP;
		}
		set
		{
			JGJJCPEFKIP = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OGGOJPFOGAH
	{
		get
		{
			return BHIOLLADJDJ;
		}
		set
		{
			BHIOLLADJDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FPJOIPDPBCK => HHEIDPBFEIC;

	[DebuggerNonUserCode]
	public uint HHCCAHJMEKB
	{
		get
		{
			return ENNJLLLJGBC;
		}
		set
		{
			ENNJLLLJGBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDAAGJDKFKA
	{
		get
		{
			return OLDLNOEGMAF;
		}
		set
		{
			OLDLNOEGMAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEOBKMJGIHH
	{
		get
		{
			return LLJFGMAICGK;
		}
		set
		{
			LLJFGMAICGK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string CKDEHPPKOEB => OMIBMHHMEMM;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint BDFIDCGJPFA => LJGMMCCJCNA;

	public MapField<uint, uint> DCNCKLOKFJM => BFNMHCFDELN;

	public string FAFGFMEBAIL => MKOAPFHOOAG;

	public string ELDHCIOHLDH => LAMGFCFOLPK;

	public string NICAIOGDEIH => HNGLFFIOPKA;

	public string LONJAGDEMAB => DFKIPLMGIKO;

	public string HHBPJIBDIIE => HCNGNCINOEA;

	public string CGMPMGCBHCI => CMOFMBFMMNA;

	public string EJBDLNMKILG => CGKOAAPMJPI;

	public string ACANIKNADOF => KDBLHDLFJDF;

	public int LJOMDKDDDJI => NOLNOKFAEFE;

	public RepeatedField<int> DJDIEELCCBG => CEHCLFNIAGB;

	public MapField<uint, uint> GDFDGKOJDEN => PNHKPPGPBDL;

	public int BNPJMIMLHEH => IMIELNBDNDD;

	public RepeatedField<int> IIGPMGCOMDM => MEPCOOMMAAK;

	public RepeatedField<int> BPIMMMILAEC => ANDJIDGGKCO;

	public bool OKLPLDIBJDL => BFHALLCDFLP;

	public RepeatedField<uint> GENLHHNHJHA => GKLPNMLKGAM;

	public uint NBBONOCGCDB => HDGHBFCIJEM;

	public MapField<uint, uint> INKPMEGBCGE => GIOBJIADPGM;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public uint CBGGECOCKGA => BIANBJLEOCL;

	public uint BDKCGKBAIBI => MFIKPKIGAHJ;

	public uint GLNOKEJFEKI => HOMMDAGDLKN;

	public MapField<uint, uint> JEOGJGOCLMM => BCPJDEDFIHE;

	public uint KLEMOMJFEFJ => NIFHPJGPCFM;

	public RepeatedField<uint> OMCAIALPDBI => PAHBAAHGMHP;

	public uint IJFIACAFKBC => DLOPGKDNDFA;

	public uint AIFPCECMJBG => MFDOBKBDDME;

	public string OGLCAFBABKI => DGGFIGIHFLK;

	public uint PKLEIMEEKCC => ICNNIMOGHKF;

	public bool BIGNBMBJGLH => MJKFFOAOHGL;

	public bool EEJAKHMLPFI => OGGOJPFOGAH;

	public MapField<uint, uint> MBCPGLAOAED => FPJOIPDPBCK;

	public uint NJIJLOFCGGO => HHCCAHJMEKB;

	public uint MLKJABHNKHB => IDAAGJDKFKA;

	public uint JBCMPABDMHK => NEOBKMJGIHH;

	[DebuggerNonUserCode]
	public IFPCCNPLCMG Clone()
	{
		return new IFPCCNPLCMG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFPCCNPLCMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OMIBMHHMEMM.Length != 0)
		{
			OMIBMHHMEMM = FAGMGGJEEDO.OMIBMHHMEMM;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
		if (FAGMGGJEEDO.LJGMMCCJCNA != 0)
		{
			LJGMMCCJCNA = FAGMGGJEEDO.LJGMMCCJCNA;
		}
		OABFILPBLDD.Add(FAGMGGJEEDO.OABFILPBLDD);
		if (FAGMGGJEEDO.MKOAPFHOOAG.Length != 0)
		{
			MKOAPFHOOAG = FAGMGGJEEDO.MKOAPFHOOAG;
		}
		if (FAGMGGJEEDO.LAMGFCFOLPK.Length != 0)
		{
			LAMGFCFOLPK = FAGMGGJEEDO.LAMGFCFOLPK;
		}
		if (FAGMGGJEEDO.HNGLFFIOPKA.Length != 0)
		{
			HNGLFFIOPKA = FAGMGGJEEDO.HNGLFFIOPKA;
		}
		if (FAGMGGJEEDO.DFKIPLMGIKO.Length != 0)
		{
			DFKIPLMGIKO = FAGMGGJEEDO.DFKIPLMGIKO;
		}
		if (FAGMGGJEEDO.HCNGNCINOEA.Length != 0)
		{
			HCNGNCINOEA = FAGMGGJEEDO.HCNGNCINOEA;
		}
		if (FAGMGGJEEDO.CMOFMBFMMNA.Length != 0)
		{
			CMOFMBFMMNA = FAGMGGJEEDO.CMOFMBFMMNA;
		}
		if (FAGMGGJEEDO.CGKOAAPMJPI.Length != 0)
		{
			CGKOAAPMJPI = FAGMGGJEEDO.CGKOAAPMJPI;
		}
		if (FAGMGGJEEDO.KDBLHDLFJDF.Length != 0)
		{
			KDBLHDLFJDF = FAGMGGJEEDO.KDBLHDLFJDF;
		}
		if (FAGMGGJEEDO.NOLNOKFAEFE != 0)
		{
			NOLNOKFAEFE = FAGMGGJEEDO.NOLNOKFAEFE;
		}
		HEGLOHLJPIK.Add(FAGMGGJEEDO.HEGLOHLJPIK);
		FFHIHJPKGBN.Add(FAGMGGJEEDO.FFHIHJPKGBN);
		if (FAGMGGJEEDO.IMIELNBDNDD != 0)
		{
			IMIELNBDNDD = FAGMGGJEEDO.IMIELNBDNDD;
		}
		GBDLHCAPMKL.Add(FAGMGGJEEDO.GBDLHCAPMKL);
		LDDAJOANOFE.Add(FAGMGGJEEDO.LDDAJOANOFE);
		if (FAGMGGJEEDO.BFHALLCDFLP)
		{
			BFHALLCDFLP = FAGMGGJEEDO.BFHALLCDFLP;
		}
		OJMLBJIBFCL.Add(FAGMGGJEEDO.OJMLBJIBFCL);
		if (FAGMGGJEEDO.HDGHBFCIJEM != 0)
		{
			HDGHBFCIJEM = FAGMGGJEEDO.HDGHBFCIJEM;
		}
		JLGHCCCBEMI.Add(FAGMGGJEEDO.JLGHCCCBEMI);
		if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
		{
			DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
		}
		if (FAGMGGJEEDO.BIANBJLEOCL != 0)
		{
			BIANBJLEOCL = FAGMGGJEEDO.BIANBJLEOCL;
		}
		if (FAGMGGJEEDO.MFIKPKIGAHJ != 0)
		{
			MFIKPKIGAHJ = FAGMGGJEEDO.MFIKPKIGAHJ;
		}
		if (FAGMGGJEEDO.HOMMDAGDLKN != 0)
		{
			HOMMDAGDLKN = FAGMGGJEEDO.HOMMDAGDLKN;
		}
		GENEOCKNLBH.Add(FAGMGGJEEDO.GENEOCKNLBH);
		if (FAGMGGJEEDO.NIFHPJGPCFM != 0)
		{
			NIFHPJGPCFM = FAGMGGJEEDO.NIFHPJGPCFM;
		}
		ODHNBMAOGDA.Add(FAGMGGJEEDO.ODHNBMAOGDA);
		if (FAGMGGJEEDO.DLOPGKDNDFA != 0)
		{
			DLOPGKDNDFA = FAGMGGJEEDO.DLOPGKDNDFA;
		}
		if (FAGMGGJEEDO.MFDOBKBDDME != 0)
		{
			MFDOBKBDDME = FAGMGGJEEDO.MFDOBKBDDME;
		}
		if (FAGMGGJEEDO.DGGFIGIHFLK.Length != 0)
		{
			DGGFIGIHFLK = FAGMGGJEEDO.DGGFIGIHFLK;
		}
		if (FAGMGGJEEDO.ICNNIMOGHKF != 0)
		{
			ICNNIMOGHKF = FAGMGGJEEDO.ICNNIMOGHKF;
		}
		if (FAGMGGJEEDO.MJKFFOAOHGL)
		{
			MJKFFOAOHGL = FAGMGGJEEDO.MJKFFOAOHGL;
		}
		if (FAGMGGJEEDO.OGGOJPFOGAH)
		{
			OGGOJPFOGAH = FAGMGGJEEDO.OGGOJPFOGAH;
		}
		HHEIDPBFEIC.Add(FAGMGGJEEDO.HHEIDPBFEIC);
		if (FAGMGGJEEDO.HHCCAHJMEKB != 0)
		{
			HHCCAHJMEKB = FAGMGGJEEDO.HHCCAHJMEKB;
		}
		if (FAGMGGJEEDO.IDAAGJDKFKA != 0)
		{
			IDAAGJDKFKA = FAGMGGJEEDO.IDAAGJDKFKA;
		}
		if (FAGMGGJEEDO.NEOBKMJGIHH != 0)
		{
			NEOBKMJGIHH = FAGMGGJEEDO.NEOBKMJGIHH;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMIBMHHMEMM);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (LJGMMCCJCNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJGMMCCJCNA);
		}
		num += OABFILPBLDD.CalculateSize(KOPEEOBOAOH);
		if (MKOAPFHOOAG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MKOAPFHOOAG);
		}
		if (LAMGFCFOLPK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LAMGFCFOLPK);
		}
		if (HNGLFFIOPKA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNGLFFIOPKA);
		}
		if (DFKIPLMGIKO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFKIPLMGIKO);
		}
		if (HCNGNCINOEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCNGNCINOEA);
		}
		if (CMOFMBFMMNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMOFMBFMMNA);
		}
		if (CGKOAAPMJPI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGKOAAPMJPI);
		}
		if (KDBLHDLFJDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDBLHDLFJDF);
		}
		if (NOLNOKFAEFE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NOLNOKFAEFE);
		}
		num += HEGLOHLJPIK.CalculateSize(EIKHFMDFNEJ);
		num += FFHIHJPKGBN.CalculateSize(ODBAIBNJMAO);
		if (IMIELNBDNDD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IMIELNBDNDD);
		}
		num += GBDLHCAPMKL.CalculateSize(CFDPADJLEPP);
		num += LDDAJOANOFE.CalculateSize(IBJMIDOJLKD);
		if (BFHALLCDFLP)
		{
			num += 3;
		}
		num += OJMLBJIBFCL.CalculateSize(CEIFAKMKPEN);
		if (HDGHBFCIJEM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HDGHBFCIJEM);
		}
		num += JLGHCCCBEMI.CalculateSize(NGCCCGKHAID);
		if (DDFILLABJKL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (BIANBJLEOCL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BIANBJLEOCL);
		}
		if (MFIKPKIGAHJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MFIKPKIGAHJ);
		}
		if (HOMMDAGDLKN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HOMMDAGDLKN);
		}
		num += GENEOCKNLBH.CalculateSize(JBCBHDIHGKD);
		if (NIFHPJGPCFM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NIFHPJGPCFM);
		}
		num += ODHNBMAOGDA.CalculateSize(KFPLAIEEJFM);
		if (DLOPGKDNDFA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DLOPGKDNDFA);
		}
		if (MFDOBKBDDME != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MFDOBKBDDME);
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DGGFIGIHFLK);
		}
		if (ICNNIMOGHKF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ICNNIMOGHKF);
		}
		if (MJKFFOAOHGL)
		{
			num += 3;
		}
		if (OGGOJPFOGAH)
		{
			num += 3;
		}
		num += HHEIDPBFEIC.CalculateSize(JONOBPLGOBM);
		if (HHCCAHJMEKB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HHCCAHJMEKB);
		}
		if (IDAAGJDKFKA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IDAAGJDKFKA);
		}
		if (NEOBKMJGIHH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NEOBKMJGIHH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (LJGMMCCJCNA != 0)
		{
			num ^= LJGMMCCJCNA.GetHashCode();
		}
		num ^= BFNMHCFDELN.GetHashCode();
		if (MKOAPFHOOAG.Length != 0)
		{
			num ^= MKOAPFHOOAG.GetHashCode();
		}
		if (LAMGFCFOLPK.Length != 0)
		{
			num ^= LAMGFCFOLPK.GetHashCode();
		}
		if (HNGLFFIOPKA.Length != 0)
		{
			num ^= HNGLFFIOPKA.GetHashCode();
		}
		if (DFKIPLMGIKO.Length != 0)
		{
			num ^= DFKIPLMGIKO.GetHashCode();
		}
		if (HCNGNCINOEA.Length != 0)
		{
			num ^= HCNGNCINOEA.GetHashCode();
		}
		if (CMOFMBFMMNA.Length != 0)
		{
			num ^= CMOFMBFMMNA.GetHashCode();
		}
		if (CGKOAAPMJPI.Length != 0)
		{
			num ^= CGKOAAPMJPI.GetHashCode();
		}
		if (KDBLHDLFJDF.Length != 0)
		{
			num ^= KDBLHDLFJDF.GetHashCode();
		}
		if (NOLNOKFAEFE != 0)
		{
			num ^= NOLNOKFAEFE.GetHashCode();
		}
		num ^= HEGLOHLJPIK.GetHashCode();
		num ^= PNHKPPGPBDL.GetHashCode();
		if (IMIELNBDNDD != 0)
		{
			num ^= IMIELNBDNDD.GetHashCode();
		}
		num ^= GBDLHCAPMKL.GetHashCode();
		num ^= LDDAJOANOFE.GetHashCode();
		if (BFHALLCDFLP)
		{
			num ^= BFHALLCDFLP.GetHashCode();
		}
		num ^= OJMLBJIBFCL.GetHashCode();
		if (HDGHBFCIJEM != 0)
		{
			num ^= HDGHBFCIJEM.GetHashCode();
		}
		num ^= GIOBJIADPGM.GetHashCode();
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (BIANBJLEOCL != 0)
		{
			num ^= BIANBJLEOCL.GetHashCode();
		}
		if (MFIKPKIGAHJ != 0)
		{
			num ^= MFIKPKIGAHJ.GetHashCode();
		}
		if (HOMMDAGDLKN != 0)
		{
			num ^= HOMMDAGDLKN.GetHashCode();
		}
		num ^= BCPJDEDFIHE.GetHashCode();
		if (NIFHPJGPCFM != 0)
		{
			num ^= NIFHPJGPCFM.GetHashCode();
		}
		num ^= ODHNBMAOGDA.GetHashCode();
		if (DLOPGKDNDFA != 0)
		{
			num ^= DLOPGKDNDFA.GetHashCode();
		}
		if (MFDOBKBDDME != 0)
		{
			num ^= MFDOBKBDDME.GetHashCode();
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			num ^= DGGFIGIHFLK.GetHashCode();
		}
		if (ICNNIMOGHKF != 0)
		{
			num ^= ICNNIMOGHKF.GetHashCode();
		}
		if (MJKFFOAOHGL)
		{
			num ^= MJKFFOAOHGL.GetHashCode();
		}
		if (OGGOJPFOGAH)
		{
			num ^= OGGOJPFOGAH.GetHashCode();
		}
		num ^= FPJOIPDPBCK.GetHashCode();
		if (HHCCAHJMEKB != 0)
		{
			num ^= HHCCAHJMEKB.GetHashCode();
		}
		if (IDAAGJDKFKA != 0)
		{
			num ^= IDAAGJDKFKA.GetHashCode();
		}
		if (NEOBKMJGIHH != 0)
		{
			num ^= NEOBKMJGIHH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				OMIBMHHMEMM = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LJGMMCCJCNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OABFILPBLDD.AddEntriesFrom(NJLELAOLJLP, KOPEEOBOAOH);
				break;
			case 66u:
				MKOAPFHOOAG = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				LAMGFCFOLPK = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				HNGLFFIOPKA = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				DFKIPLMGIKO = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				HCNGNCINOEA = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				CMOFMBFMMNA = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				CGKOAAPMJPI = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				KDBLHDLFJDF = NJLELAOLJLP.ReadString();
				break;
			case 128u:
				NOLNOKFAEFE = NJLELAOLJLP.ReadInt32();
				break;
			case 136u:
			case 138u:
				HEGLOHLJPIK.AddEntriesFrom(NJLELAOLJLP, EIKHFMDFNEJ);
				break;
			case 146u:
				FFHIHJPKGBN.AddEntriesFrom(NJLELAOLJLP, ODBAIBNJMAO);
				break;
			case 152u:
				IMIELNBDNDD = NJLELAOLJLP.ReadInt32();
				break;
			case 160u:
			case 162u:
				GBDLHCAPMKL.AddEntriesFrom(NJLELAOLJLP, CFDPADJLEPP);
				break;
			case 168u:
			case 170u:
				LDDAJOANOFE.AddEntriesFrom(NJLELAOLJLP, IBJMIDOJLKD);
				break;
			case 176u:
				BFHALLCDFLP = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
			case 186u:
				OJMLBJIBFCL.AddEntriesFrom(NJLELAOLJLP, CEIFAKMKPEN);
				break;
			case 192u:
				HDGHBFCIJEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 202u:
				JLGHCCCBEMI.AddEntriesFrom(NJLELAOLJLP, NGCCCGKHAID);
				break;
			case 210u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 216u:
				BIANBJLEOCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				MFIKPKIGAHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				HOMMDAGDLKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 242u:
				GENEOCKNLBH.AddEntriesFrom(NJLELAOLJLP, JBCBHDIHGKD);
				break;
			case 248u:
				NIFHPJGPCFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
			case 258u:
				ODHNBMAOGDA.AddEntriesFrom(NJLELAOLJLP, KFPLAIEEJFM);
				break;
			case 264u:
				DLOPGKDNDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 272u:
				MFDOBKBDDME = NJLELAOLJLP.ReadUInt32();
				break;
			case 282u:
				DGGFIGIHFLK = NJLELAOLJLP.ReadString();
				break;
			case 288u:
				ICNNIMOGHKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 296u:
				MJKFFOAOHGL = NJLELAOLJLP.ReadBool();
				break;
			case 304u:
				OGGOJPFOGAH = NJLELAOLJLP.ReadBool();
				break;
			case 314u:
				HHEIDPBFEIC.AddEntriesFrom(NJLELAOLJLP, JONOBPLGOBM);
				break;
			case 320u:
				HHCCAHJMEKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
				IDAAGJDKFKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 336u:
				NEOBKMJGIHH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFPCCNPLCMG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IFPCCNPLCMG(IFPCCNPLCMG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KCBCLDAGKAK = FAGMGGJEEDO.KCBCLDAGKAK;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		HCJGPAOAMBL = FAGMGGJEEDO.HCJGPAOAMBL;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD.Clone();
		AHFPFDBIOIG = FAGMGGJEEDO.AHFPFDBIOIG;
		PKKGCCJKPJF = FAGMGGJEEDO.PKKGCCJKPJF;
		AKBMLNPLOGP = FAGMGGJEEDO.AKBMLNPLOGP;
		ELAPHHAKMCC = FAGMGGJEEDO.ELAPHHAKMCC;
		CJMBAFPNNGJ = FAGMGGJEEDO.CJMBAFPNNGJ;
		JGJMMPLCCHM = FAGMGGJEEDO.JGJMMPLCCHM;
		HFFOJGICMHG = FAGMGGJEEDO.HFFOJGICMHG;
		KMFGBNLICBP = FAGMGGJEEDO.KMFGBNLICBP;
		DCEPHEOBMLM = FAGMGGJEEDO.DCEPHEOBMLM;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK.Clone();
		FFHIHJPKGBN = FAGMGGJEEDO.FFHIHJPKGBN.Clone();
		PPFEPNHNFMI = FAGMGGJEEDO.PPFEPNHNFMI;
		GBDLHCAPMKL = FAGMGGJEEDO.GBDLHCAPMKL.Clone();
		LDDAJOANOFE = FAGMGGJEEDO.LDDAJOANOFE.Clone();
		IKIACGPENOP = FAGMGGJEEDO.IKIACGPENOP;
		OJMLBJIBFCL = FAGMGGJEEDO.OJMLBJIBFCL.Clone();
		JLPJCBCJNML = FAGMGGJEEDO.JLPJCBCJNML;
		JLGHCCCBEMI = FAGMGGJEEDO.JLGHCCCBEMI.Clone();
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		GINDHEGBEFO = FAGMGGJEEDO.GINDHEGBEFO;
		JNBAFEMMNNE = FAGMGGJEEDO.JNBAFEMMNNE;
		HNODCKEJLEO = FAGMGGJEEDO.HNODCKEJLEO;
		GENEOCKNLBH = FAGMGGJEEDO.GENEOCKNLBH.Clone();
		ICAENOCAEBL = FAGMGGJEEDO.ICAENOCAEBL;
		ODHNBMAOGDA = FAGMGGJEEDO.ODHNBMAOGDA.Clone();
		HDGIEAINDKN = FAGMGGJEEDO.HDGIEAINDKN;
		CNHPBKMAEPA = FAGMGGJEEDO.CNHPBKMAEPA;
		BMACJBCEGDD = FAGMGGJEEDO.BMACJBCEGDD;
		INBEBHNKAPC = FAGMGGJEEDO.INBEBHNKAPC;
		JGJJCPEFKIP = FAGMGGJEEDO.JGJJCPEFKIP;
		BHIOLLADJDJ = FAGMGGJEEDO.BHIOLLADJDJ;
		HHEIDPBFEIC = FAGMGGJEEDO.HHEIDPBFEIC.Clone();
		ENNJLLLJGBC = FAGMGGJEEDO.ENNJLLLJGBC;
		OLDLNOEGMAF = FAGMGGJEEDO.OLDLNOEGMAF;
		LLJFGMAICGK = FAGMGGJEEDO.LLJFGMAICGK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OMIBMHHMEMM);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (LJGMMCCJCNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LJGMMCCJCNA);
		}
		OABFILPBLDD.WriteTo(PIDKCNDGKEF, KOPEEOBOAOH);
		if (MKOAPFHOOAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MKOAPFHOOAG);
		}
		if (LAMGFCFOLPK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(LAMGFCFOLPK);
		}
		if (HNGLFFIOPKA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(HNGLFFIOPKA);
		}
		if (DFKIPLMGIKO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(DFKIPLMGIKO);
		}
		if (HCNGNCINOEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(HCNGNCINOEA);
		}
		if (CMOFMBFMMNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(CMOFMBFMMNA);
		}
		if (CGKOAAPMJPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(CGKOAAPMJPI);
		}
		if (KDBLHDLFJDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(KDBLHDLFJDF);
		}
		if (NOLNOKFAEFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteInt32(NOLNOKFAEFE);
		}
		HEGLOHLJPIK.WriteTo(PIDKCNDGKEF, EIKHFMDFNEJ);
		FFHIHJPKGBN.WriteTo(PIDKCNDGKEF, ODBAIBNJMAO);
		if (IMIELNBDNDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt32(IMIELNBDNDD);
		}
		GBDLHCAPMKL.WriteTo(PIDKCNDGKEF, CFDPADJLEPP);
		LDDAJOANOFE.WriteTo(PIDKCNDGKEF, IBJMIDOJLKD);
		if (BFHALLCDFLP)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(BFHALLCDFLP);
		}
		OJMLBJIBFCL.WriteTo(PIDKCNDGKEF, CEIFAKMKPEN);
		if (HDGHBFCIJEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(HDGHBFCIJEM);
		}
		JLGHCCCBEMI.WriteTo(PIDKCNDGKEF, NGCCCGKHAID);
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (BIANBJLEOCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(BIANBJLEOCL);
		}
		if (MFIKPKIGAHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(MFIKPKIGAHJ);
		}
		if (HOMMDAGDLKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(HOMMDAGDLKN);
		}
		GENEOCKNLBH.WriteTo(PIDKCNDGKEF, JBCBHDIHGKD);
		if (NIFHPJGPCFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(NIFHPJGPCFM);
		}
		ODHNBMAOGDA.WriteTo(PIDKCNDGKEF, KFPLAIEEJFM);
		if (DLOPGKDNDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(DLOPGKDNDFA);
		}
		if (MFDOBKBDDME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(MFDOBKBDDME);
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteString(DGGFIGIHFLK);
		}
		if (ICNNIMOGHKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteUInt32(ICNNIMOGHKF);
		}
		if (MJKFFOAOHGL)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteBool(MJKFFOAOHGL);
		}
		if (OGGOJPFOGAH)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteBool(OGGOJPFOGAH);
		}
		HHEIDPBFEIC.WriteTo(PIDKCNDGKEF, JONOBPLGOBM);
		if (HHCCAHJMEKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(HHCCAHJMEKB);
		}
		if (IDAAGJDKFKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteUInt32(IDAAGJDKFKA);
		}
		if (NEOBKMJGIHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteUInt32(NEOBKMJGIHH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IFPCCNPLCMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (OMIBMHHMEMM != FAGMGGJEEDO.OMIBMHHMEMM)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (LJGMMCCJCNA != FAGMGGJEEDO.LJGMMCCJCNA)
		{
			return false;
		}
		if (!BFNMHCFDELN.Equals(FAGMGGJEEDO.BFNMHCFDELN))
		{
			return false;
		}
		if (MKOAPFHOOAG != FAGMGGJEEDO.MKOAPFHOOAG)
		{
			return false;
		}
		if (LAMGFCFOLPK != FAGMGGJEEDO.LAMGFCFOLPK)
		{
			return false;
		}
		if (HNGLFFIOPKA != FAGMGGJEEDO.HNGLFFIOPKA)
		{
			return false;
		}
		if (DFKIPLMGIKO != FAGMGGJEEDO.DFKIPLMGIKO)
		{
			return false;
		}
		if (HCNGNCINOEA != FAGMGGJEEDO.HCNGNCINOEA)
		{
			return false;
		}
		if (CMOFMBFMMNA != FAGMGGJEEDO.CMOFMBFMMNA)
		{
			return false;
		}
		if (CGKOAAPMJPI != FAGMGGJEEDO.CGKOAAPMJPI)
		{
			return false;
		}
		if (KDBLHDLFJDF != FAGMGGJEEDO.KDBLHDLFJDF)
		{
			return false;
		}
		if (NOLNOKFAEFE != FAGMGGJEEDO.NOLNOKFAEFE)
		{
			return false;
		}
		if (!HEGLOHLJPIK.Equals(FAGMGGJEEDO.HEGLOHLJPIK))
		{
			return false;
		}
		if (!PNHKPPGPBDL.Equals(FAGMGGJEEDO.PNHKPPGPBDL))
		{
			return false;
		}
		if (IMIELNBDNDD != FAGMGGJEEDO.IMIELNBDNDD)
		{
			return false;
		}
		if (!GBDLHCAPMKL.Equals(FAGMGGJEEDO.GBDLHCAPMKL))
		{
			return false;
		}
		if (!LDDAJOANOFE.Equals(FAGMGGJEEDO.LDDAJOANOFE))
		{
			return false;
		}
		if (BFHALLCDFLP != FAGMGGJEEDO.BFHALLCDFLP)
		{
			return false;
		}
		if (!OJMLBJIBFCL.Equals(FAGMGGJEEDO.OJMLBJIBFCL))
		{
			return false;
		}
		if (HDGHBFCIJEM != FAGMGGJEEDO.HDGHBFCIJEM)
		{
			return false;
		}
		if (!GIOBJIADPGM.Equals(FAGMGGJEEDO.GIOBJIADPGM))
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (BIANBJLEOCL != FAGMGGJEEDO.BIANBJLEOCL)
		{
			return false;
		}
		if (MFIKPKIGAHJ != FAGMGGJEEDO.MFIKPKIGAHJ)
		{
			return false;
		}
		if (HOMMDAGDLKN != FAGMGGJEEDO.HOMMDAGDLKN)
		{
			return false;
		}
		if (!BCPJDEDFIHE.Equals(FAGMGGJEEDO.BCPJDEDFIHE))
		{
			return false;
		}
		if (NIFHPJGPCFM != FAGMGGJEEDO.NIFHPJGPCFM)
		{
			return false;
		}
		if (!ODHNBMAOGDA.Equals(FAGMGGJEEDO.ODHNBMAOGDA))
		{
			return false;
		}
		if (DLOPGKDNDFA != FAGMGGJEEDO.DLOPGKDNDFA)
		{
			return false;
		}
		if (MFDOBKBDDME != FAGMGGJEEDO.MFDOBKBDDME)
		{
			return false;
		}
		if (DGGFIGIHFLK != FAGMGGJEEDO.DGGFIGIHFLK)
		{
			return false;
		}
		if (ICNNIMOGHKF != FAGMGGJEEDO.ICNNIMOGHKF)
		{
			return false;
		}
		if (MJKFFOAOHGL != FAGMGGJEEDO.MJKFFOAOHGL)
		{
			return false;
		}
		if (OGGOJPFOGAH != FAGMGGJEEDO.OGGOJPFOGAH)
		{
			return false;
		}
		if (!FPJOIPDPBCK.Equals(FAGMGGJEEDO.FPJOIPDPBCK))
		{
			return false;
		}
		if (HHCCAHJMEKB != FAGMGGJEEDO.HHCCAHJMEKB)
		{
			return false;
		}
		if (IDAAGJDKFKA != FAGMGGJEEDO.IDAAGJDKFKA)
		{
			return false;
		}
		if (NEOBKMJGIHH != FAGMGGJEEDO.NEOBKMJGIHH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IFPCCNPLCMG()
	{
	}
}
