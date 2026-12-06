using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KLGGFAABPIB : IMessage<KLGGFAABPIB>, IMessage, IEquatable<KLGGFAABPIB>, IDeepCloneable<KLGGFAABPIB>, IBufferMessage
{
	private static readonly MessageParser<KLGGFAABPIB> MMNJJHHIGGP = new MessageParser<KLGGFAABPIB>(() => new KLGGFAABPIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OLELFKJAJEO = 2;

	private AGPGDMPEEFN LIFKCPAMMNO;

	public const int JMCJEGIBDFJ = 3;

	private FDBKJONNMOI ENNAGGKPKNC;

	public const int ELNPPDKMJMG = 4;

	private GNJGPOOLAJD ICOICFLAOAN;

	public const int LKPBJFDBGIJ = 5;

	private static readonly FieldCodec<GDHAKPPDOJN> CDJAKNNAJPL = FieldCodec.ForMessage(42u, GDHAKPPDOJN.IDHIIDONIOL);

	private readonly RepeatedField<GDHAKPPDOJN> BBNALJPIKLN = new RepeatedField<GDHAKPPDOJN>();

	public const int MEHMNJDGBPH = 6;

	private EHLNLGMDLCK CFJLNFPLJOE;

	public const int JJKDANJPDPL = 7;

	private GHFIOCCBCEH JGEPHLNKFPF;

	public const int EODDBFJCJAD = 9;

	private AICDBACFKLC EDOHCKMAFJI;

	public const int AGNEJFBGMNM = 11;

	private uint GOLHNJKLLFO;

	public const int HINKGPMEOMP = 12;

	private JOPHGEFNGLN DOEHBOONIDA;

	public const int LLLJPIKJAPN = 13;

	private static readonly FieldCodec<NKKGHFGIKJN> OEPKDLBPCKM = FieldCodec.ForMessage(106u, NKKGHFGIKJN.IDHIIDONIOL);

	private readonly RepeatedField<NKKGHFGIKJN> PGNJGJFNECM = new RepeatedField<NKKGHFGIKJN>();

	public const int INMEHEILEAA = 14;

	private JOEDJDHKDEJ MHLEHGOOFJE;

	public const int AENOBEGMLDI = 15;

	private static readonly MapField<uint, DJLJIFHANJF>.Codec PJOODFMKCJM = new MapField<uint, DJLJIFHANJF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DJLJIFHANJF.IDHIIDONIOL), 122u);

	private readonly MapField<uint, DJLJIFHANJF> HMOGCKDFEED = new MapField<uint, DJLJIFHANJF>();

	public const int MPCMGFCKEEC = 17;

	private OIIGHEGBGJL EPCFPOBKKJP;

	public const int COFKAKMLFGO = 18;

	private MKBLPBHKKOK PBJMDGGFMAC;

	public const int KOKBODDDBOL = 19;

	private BIOODCPOCCH MAFEAHCBMGH;

	public const int KMPKILCBCCP = 21;

	private EGPMCHJIOEE OLJBAAIBJKA;

	public const int GJJHHHCNAFJ = 22;

	private BEIHPAEDLFI JMBFFEBNIPI;

	public const int LIEPHIBIFLK = 23;

	private DLEAJKHDAKD JKFIOKCABJK;

	public const int HFGGEOJDIKB = 24;

	private bool DKFNELMCEPC;

	public const int BACONFCJAIN = 27;

	private DDKEDKPKKHO LDJKHAPHOCL;

	public const int HBEHKHIFPDO = 28;

	private static readonly MapField<uint, bool>.Codec CJOIELIABCM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 226u);

	private readonly MapField<uint, bool> KHIEFDGGAKC = new MapField<uint, bool>();

	public const int DNNFPHLEEKA = 29;

	private ByteString DHOBIIMKDCK = ByteString.Empty;

	public const int OJJILFKJBJE = 30;

	private ByteString JHOFPODOPEA = ByteString.Empty;

	public const int MOGPIOEOCNK = 31;

	private IJPPGPHKJLL CGCLFFIIBBI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KLGGFAABPIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGPGDMPEEFN HJPKPEDKABM
	{
		get
		{
			return LIFKCPAMMNO;
		}
		set
		{
			LIFKCPAMMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDBKJONNMOI HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNJGPOOLAJD ECCEOLGDNBA
	{
		get
		{
			return ICOICFLAOAN;
		}
		set
		{
			ICOICFLAOAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GDHAKPPDOJN> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHLNLGMDLCK FFBMNJKKICC
	{
		get
		{
			return CFJLNFPLJOE;
		}
		set
		{
			CFJLNFPLJOE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHFIOCCBCEH AOMCNIGLHCH
	{
		get
		{
			return JGEPHLNKFPF;
		}
		set
		{
			JGEPHLNKFPF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AICDBACFKLC MOMMBKHJCOP
	{
		get
		{
			return EDOHCKMAFJI;
		}
		set
		{
			EDOHCKMAFJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OJAMJHDEFBP
	{
		get
		{
			return GOLHNJKLLFO;
		}
		set
		{
			GOLHNJKLLFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOPHGEFNGLN OMKMEFEFCGA
	{
		get
		{
			return DOEHBOONIDA;
		}
		set
		{
			DOEHBOONIDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NKKGHFGIKJN> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOEDJDHKDEJ KDPMGHPGLEI
	{
		get
		{
			return MHLEHGOOFJE;
		}
		set
		{
			MHLEHGOOFJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, DJLJIFHANJF> PHIGNBCBGPH => HMOGCKDFEED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIIGHEGBGJL HLGICBKMINE
	{
		get
		{
			return EPCFPOBKKJP;
		}
		set
		{
			EPCFPOBKKJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKBLPBHKKOK PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIOODCPOCCH KKHNMJJKGIK
	{
		get
		{
			return MAFEAHCBMGH;
		}
		set
		{
			MAFEAHCBMGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGPMCHJIOEE JAOPCPGBOCD
	{
		get
		{
			return OLJBAAIBJKA;
		}
		set
		{
			OLJBAAIBJKA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BEIHPAEDLFI MEFJMGAHFDG
	{
		get
		{
			return JMBFFEBNIPI;
		}
		set
		{
			JMBFFEBNIPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLEAJKHDAKD DKFILPAFHHD
	{
		get
		{
			return JKFIOKCABJK;
		}
		set
		{
			JKFIOKCABJK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EFOIMHNAKMF
	{
		get
		{
			return DKFNELMCEPC;
		}
		set
		{
			DKFNELMCEPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDKEDKPKKHO OPPOFCKBOJJ
	{
		get
		{
			return LDJKHAPHOCL;
		}
		set
		{
			LDJKHAPHOCL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> PLNKADFPLOE => KHIEFDGGAKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString HLFHHIAIIHF
	{
		get
		{
			return DHOBIIMKDCK;
		}
		set
		{
			DHOBIIMKDCK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString KJBNKNBDIPG
	{
		get
		{
			return JHOFPODOPEA;
		}
		set
		{
			JHOFPODOPEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IJPPGPHKJLL NKNKCDPCDOO
	{
		get
		{
			return CGCLFFIIBBI;
		}
		set
		{
			CGCLFFIIBBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLGGFAABPIB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LIFKCPAMMNO != null)
		{
			num ^= HJPKPEDKABM.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (ICOICFLAOAN != null)
		{
			num ^= ECCEOLGDNBA.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (CFJLNFPLJOE != null)
		{
			num ^= FFBMNJKKICC.GetHashCode();
		}
		if (JGEPHLNKFPF != null)
		{
			num ^= AOMCNIGLHCH.GetHashCode();
		}
		if (EDOHCKMAFJI != null)
		{
			num ^= MOMMBKHJCOP.GetHashCode();
		}
		if (OJAMJHDEFBP != 0)
		{
			num ^= OJAMJHDEFBP.GetHashCode();
		}
		if (DOEHBOONIDA != null)
		{
			num ^= OMKMEFEFCGA.GetHashCode();
		}
		num ^= PGNJGJFNECM.GetHashCode();
		if (MHLEHGOOFJE != null)
		{
			num ^= KDPMGHPGLEI.GetHashCode();
		}
		num ^= PHIGNBCBGPH.GetHashCode();
		if (EPCFPOBKKJP != null)
		{
			num ^= HLGICBKMINE.GetHashCode();
		}
		if (PBJMDGGFMAC != null)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (MAFEAHCBMGH != null)
		{
			num ^= KKHNMJJKGIK.GetHashCode();
		}
		if (OLJBAAIBJKA != null)
		{
			num ^= JAOPCPGBOCD.GetHashCode();
		}
		if (JMBFFEBNIPI != null)
		{
			num ^= MEFJMGAHFDG.GetHashCode();
		}
		if (JKFIOKCABJK != null)
		{
			num ^= DKFILPAFHHD.GetHashCode();
		}
		if (EFOIMHNAKMF)
		{
			num ^= EFOIMHNAKMF.GetHashCode();
		}
		if (LDJKHAPHOCL != null)
		{
			num ^= OPPOFCKBOJJ.GetHashCode();
		}
		num ^= PLNKADFPLOE.GetHashCode();
		if (HLFHHIAIIHF.Length != 0)
		{
			num ^= HLFHHIAIIHF.GetHashCode();
		}
		if (KJBNKNBDIPG.Length != 0)
		{
			num ^= KJBNKNBDIPG.GetHashCode();
		}
		if (CGCLFFIIBBI != null)
		{
			num ^= NKNKCDPCDOO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public KLGGFAABPIB Clone()
	{
		return new KLGGFAABPIB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KLGGFAABPIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LIFKCPAMMNO != null)
		{
			if (LIFKCPAMMNO == null)
			{
				HJPKPEDKABM = new AGPGDMPEEFN();
			}
			HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new FDBKJONNMOI();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.ICOICFLAOAN != null)
		{
			if (ICOICFLAOAN == null)
			{
				ECCEOLGDNBA = new GNJGPOOLAJD();
			}
			ECCEOLGDNBA.MergeFrom(FAGMGGJEEDO.ECCEOLGDNBA);
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.CFJLNFPLJOE != null)
		{
			if (CFJLNFPLJOE == null)
			{
				FFBMNJKKICC = new EHLNLGMDLCK();
			}
			FFBMNJKKICC.MergeFrom(FAGMGGJEEDO.FFBMNJKKICC);
		}
		if (FAGMGGJEEDO.JGEPHLNKFPF != null)
		{
			if (JGEPHLNKFPF == null)
			{
				AOMCNIGLHCH = new GHFIOCCBCEH();
			}
			AOMCNIGLHCH.MergeFrom(FAGMGGJEEDO.AOMCNIGLHCH);
		}
		if (FAGMGGJEEDO.EDOHCKMAFJI != null)
		{
			if (EDOHCKMAFJI == null)
			{
				MOMMBKHJCOP = new AICDBACFKLC();
			}
			MOMMBKHJCOP.MergeFrom(FAGMGGJEEDO.MOMMBKHJCOP);
		}
		if (FAGMGGJEEDO.OJAMJHDEFBP != 0)
		{
			OJAMJHDEFBP = FAGMGGJEEDO.OJAMJHDEFBP;
		}
		if (FAGMGGJEEDO.DOEHBOONIDA != null)
		{
			if (DOEHBOONIDA == null)
			{
				OMKMEFEFCGA = new JOPHGEFNGLN();
			}
			OMKMEFEFCGA.MergeFrom(FAGMGGJEEDO.OMKMEFEFCGA);
		}
		PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
		if (FAGMGGJEEDO.MHLEHGOOFJE != null)
		{
			if (MHLEHGOOFJE == null)
			{
				KDPMGHPGLEI = new JOEDJDHKDEJ();
			}
			KDPMGHPGLEI.MergeFrom(FAGMGGJEEDO.KDPMGHPGLEI);
		}
		HMOGCKDFEED.Add(FAGMGGJEEDO.HMOGCKDFEED);
		if (FAGMGGJEEDO.EPCFPOBKKJP != null)
		{
			if (EPCFPOBKKJP == null)
			{
				HLGICBKMINE = new OIIGHEGBGJL();
			}
			HLGICBKMINE.MergeFrom(FAGMGGJEEDO.HLGICBKMINE);
		}
		if (FAGMGGJEEDO.PBJMDGGFMAC != null)
		{
			if (PBJMDGGFMAC == null)
			{
				PPKCPCNMHNA = new MKBLPBHKKOK();
			}
			PPKCPCNMHNA.MergeFrom(FAGMGGJEEDO.PPKCPCNMHNA);
		}
		if (FAGMGGJEEDO.MAFEAHCBMGH != null)
		{
			if (MAFEAHCBMGH == null)
			{
				KKHNMJJKGIK = new BIOODCPOCCH();
			}
			KKHNMJJKGIK.MergeFrom(FAGMGGJEEDO.KKHNMJJKGIK);
		}
		if (FAGMGGJEEDO.OLJBAAIBJKA != null)
		{
			if (OLJBAAIBJKA == null)
			{
				JAOPCPGBOCD = new EGPMCHJIOEE();
			}
			JAOPCPGBOCD.MergeFrom(FAGMGGJEEDO.JAOPCPGBOCD);
		}
		if (FAGMGGJEEDO.JMBFFEBNIPI != null)
		{
			if (JMBFFEBNIPI == null)
			{
				MEFJMGAHFDG = new BEIHPAEDLFI();
			}
			MEFJMGAHFDG.MergeFrom(FAGMGGJEEDO.MEFJMGAHFDG);
		}
		if (FAGMGGJEEDO.JKFIOKCABJK != null)
		{
			if (JKFIOKCABJK == null)
			{
				DKFILPAFHHD = new DLEAJKHDAKD();
			}
			DKFILPAFHHD.MergeFrom(FAGMGGJEEDO.DKFILPAFHHD);
		}
		if (FAGMGGJEEDO.EFOIMHNAKMF)
		{
			EFOIMHNAKMF = FAGMGGJEEDO.EFOIMHNAKMF;
		}
		if (FAGMGGJEEDO.LDJKHAPHOCL != null)
		{
			if (LDJKHAPHOCL == null)
			{
				OPPOFCKBOJJ = new DDKEDKPKKHO();
			}
			OPPOFCKBOJJ.MergeFrom(FAGMGGJEEDO.OPPOFCKBOJJ);
		}
		KHIEFDGGAKC.Add(FAGMGGJEEDO.KHIEFDGGAKC);
		if (FAGMGGJEEDO.HLFHHIAIIHF.Length != 0)
		{
			HLFHHIAIIHF = FAGMGGJEEDO.HLFHHIAIIHF;
		}
		if (FAGMGGJEEDO.KJBNKNBDIPG.Length != 0)
		{
			KJBNKNBDIPG = FAGMGGJEEDO.KJBNKNBDIPG;
		}
		if (FAGMGGJEEDO.CGCLFFIIBBI != null)
		{
			if (CGCLFFIIBBI == null)
			{
				NKNKCDPCDOO = new IJPPGPHKJLL();
			}
			NKNKCDPCDOO.MergeFrom(FAGMGGJEEDO.NKNKCDPCDOO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KLGGFAABPIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(ECCEOLGDNBA, FAGMGGJEEDO.ECCEOLGDNBA))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(FFBMNJKKICC, FAGMGGJEEDO.FFBMNJKKICC))
		{
			return false;
		}
		if (!object.Equals(AOMCNIGLHCH, FAGMGGJEEDO.AOMCNIGLHCH))
		{
			return false;
		}
		if (!object.Equals(MOMMBKHJCOP, FAGMGGJEEDO.MOMMBKHJCOP))
		{
			return false;
		}
		if (OJAMJHDEFBP != FAGMGGJEEDO.OJAMJHDEFBP)
		{
			return false;
		}
		if (!object.Equals(OMKMEFEFCGA, FAGMGGJEEDO.OMKMEFEFCGA))
		{
			return false;
		}
		if (!PGNJGJFNECM.Equals(FAGMGGJEEDO.PGNJGJFNECM))
		{
			return false;
		}
		if (!object.Equals(KDPMGHPGLEI, FAGMGGJEEDO.KDPMGHPGLEI))
		{
			return false;
		}
		if (!PHIGNBCBGPH.Equals(FAGMGGJEEDO.PHIGNBCBGPH))
		{
			return false;
		}
		if (!object.Equals(HLGICBKMINE, FAGMGGJEEDO.HLGICBKMINE))
		{
			return false;
		}
		if (!object.Equals(PPKCPCNMHNA, FAGMGGJEEDO.PPKCPCNMHNA))
		{
			return false;
		}
		if (!object.Equals(KKHNMJJKGIK, FAGMGGJEEDO.KKHNMJJKGIK))
		{
			return false;
		}
		if (!object.Equals(JAOPCPGBOCD, FAGMGGJEEDO.JAOPCPGBOCD))
		{
			return false;
		}
		if (!object.Equals(MEFJMGAHFDG, FAGMGGJEEDO.MEFJMGAHFDG))
		{
			return false;
		}
		if (!object.Equals(DKFILPAFHHD, FAGMGGJEEDO.DKFILPAFHHD))
		{
			return false;
		}
		if (EFOIMHNAKMF != FAGMGGJEEDO.EFOIMHNAKMF)
		{
			return false;
		}
		if (!object.Equals(OPPOFCKBOJJ, FAGMGGJEEDO.OPPOFCKBOJJ))
		{
			return false;
		}
		if (!PLNKADFPLOE.Equals(FAGMGGJEEDO.PLNKADFPLOE))
		{
			return false;
		}
		if (HLFHHIAIIHF != FAGMGGJEEDO.HLFHHIAIIHF)
		{
			return false;
		}
		if (KJBNKNBDIPG != FAGMGGJEEDO.KJBNKNBDIPG)
		{
			return false;
		}
		if (!object.Equals(NKNKCDPCDOO, FAGMGGJEEDO.NKNKCDPCDOO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 18u:
				if (LIFKCPAMMNO == null)
				{
					HJPKPEDKABM = new AGPGDMPEEFN();
				}
				NJLELAOLJLP.ReadMessage(HJPKPEDKABM);
				break;
			case 26u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new FDBKJONNMOI();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 34u:
				if (ICOICFLAOAN == null)
				{
					ECCEOLGDNBA = new GNJGPOOLAJD();
				}
				NJLELAOLJLP.ReadMessage(ECCEOLGDNBA);
				break;
			case 42u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 50u:
				if (CFJLNFPLJOE == null)
				{
					FFBMNJKKICC = new EHLNLGMDLCK();
				}
				NJLELAOLJLP.ReadMessage(FFBMNJKKICC);
				break;
			case 58u:
				if (JGEPHLNKFPF == null)
				{
					AOMCNIGLHCH = new GHFIOCCBCEH();
				}
				NJLELAOLJLP.ReadMessage(AOMCNIGLHCH);
				break;
			case 74u:
				if (EDOHCKMAFJI == null)
				{
					MOMMBKHJCOP = new AICDBACFKLC();
				}
				NJLELAOLJLP.ReadMessage(MOMMBKHJCOP);
				break;
			case 88u:
				OJAMJHDEFBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (DOEHBOONIDA == null)
				{
					OMKMEFEFCGA = new JOPHGEFNGLN();
				}
				NJLELAOLJLP.ReadMessage(OMKMEFEFCGA);
				break;
			case 106u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, OEPKDLBPCKM);
				break;
			case 114u:
				if (MHLEHGOOFJE == null)
				{
					KDPMGHPGLEI = new JOEDJDHKDEJ();
				}
				NJLELAOLJLP.ReadMessage(KDPMGHPGLEI);
				break;
			case 122u:
				HMOGCKDFEED.AddEntriesFrom(ref NJLELAOLJLP, PJOODFMKCJM);
				break;
			case 138u:
				if (EPCFPOBKKJP == null)
				{
					HLGICBKMINE = new OIIGHEGBGJL();
				}
				NJLELAOLJLP.ReadMessage(HLGICBKMINE);
				break;
			case 146u:
				if (PBJMDGGFMAC == null)
				{
					PPKCPCNMHNA = new MKBLPBHKKOK();
				}
				NJLELAOLJLP.ReadMessage(PPKCPCNMHNA);
				break;
			case 154u:
				if (MAFEAHCBMGH == null)
				{
					KKHNMJJKGIK = new BIOODCPOCCH();
				}
				NJLELAOLJLP.ReadMessage(KKHNMJJKGIK);
				break;
			case 170u:
				if (OLJBAAIBJKA == null)
				{
					JAOPCPGBOCD = new EGPMCHJIOEE();
				}
				NJLELAOLJLP.ReadMessage(JAOPCPGBOCD);
				break;
			case 178u:
				if (JMBFFEBNIPI == null)
				{
					MEFJMGAHFDG = new BEIHPAEDLFI();
				}
				NJLELAOLJLP.ReadMessage(MEFJMGAHFDG);
				break;
			case 186u:
				if (JKFIOKCABJK == null)
				{
					DKFILPAFHHD = new DLEAJKHDAKD();
				}
				NJLELAOLJLP.ReadMessage(DKFILPAFHHD);
				break;
			case 192u:
				EFOIMHNAKMF = NJLELAOLJLP.ReadBool();
				break;
			case 218u:
				if (LDJKHAPHOCL == null)
				{
					OPPOFCKBOJJ = new DDKEDKPKKHO();
				}
				NJLELAOLJLP.ReadMessage(OPPOFCKBOJJ);
				break;
			case 226u:
				KHIEFDGGAKC.AddEntriesFrom(ref NJLELAOLJLP, CJOIELIABCM);
				break;
			case 234u:
				HLFHHIAIIHF = NJLELAOLJLP.ReadBytes();
				break;
			case 242u:
				KJBNKNBDIPG = NJLELAOLJLP.ReadBytes();
				break;
			case 250u:
				if (CGCLFFIIBBI == null)
				{
					NKNKCDPCDOO = new IJPPGPHKJLL();
				}
				NJLELAOLJLP.ReadMessage(NKNKCDPCDOO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLGGFAABPIB(KLGGFAABPIB FAGMGGJEEDO)
		: this()
	{
		LIFKCPAMMNO = ((FAGMGGJEEDO.LIFKCPAMMNO != null) ? FAGMGGJEEDO.LIFKCPAMMNO.Clone() : null);
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		ICOICFLAOAN = ((FAGMGGJEEDO.ICOICFLAOAN != null) ? FAGMGGJEEDO.ICOICFLAOAN.Clone() : null);
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		CFJLNFPLJOE = ((FAGMGGJEEDO.CFJLNFPLJOE != null) ? FAGMGGJEEDO.CFJLNFPLJOE.Clone() : null);
		JGEPHLNKFPF = ((FAGMGGJEEDO.JGEPHLNKFPF != null) ? FAGMGGJEEDO.JGEPHLNKFPF.Clone() : null);
		EDOHCKMAFJI = ((FAGMGGJEEDO.EDOHCKMAFJI != null) ? FAGMGGJEEDO.EDOHCKMAFJI.Clone() : null);
		GOLHNJKLLFO = FAGMGGJEEDO.GOLHNJKLLFO;
		DOEHBOONIDA = ((FAGMGGJEEDO.DOEHBOONIDA != null) ? FAGMGGJEEDO.DOEHBOONIDA.Clone() : null);
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		MHLEHGOOFJE = ((FAGMGGJEEDO.MHLEHGOOFJE != null) ? FAGMGGJEEDO.MHLEHGOOFJE.Clone() : null);
		HMOGCKDFEED = FAGMGGJEEDO.HMOGCKDFEED.Clone();
		EPCFPOBKKJP = ((FAGMGGJEEDO.EPCFPOBKKJP != null) ? FAGMGGJEEDO.EPCFPOBKKJP.Clone() : null);
		PBJMDGGFMAC = ((FAGMGGJEEDO.PBJMDGGFMAC != null) ? FAGMGGJEEDO.PBJMDGGFMAC.Clone() : null);
		MAFEAHCBMGH = ((FAGMGGJEEDO.MAFEAHCBMGH != null) ? FAGMGGJEEDO.MAFEAHCBMGH.Clone() : null);
		OLJBAAIBJKA = ((FAGMGGJEEDO.OLJBAAIBJKA != null) ? FAGMGGJEEDO.OLJBAAIBJKA.Clone() : null);
		JMBFFEBNIPI = ((FAGMGGJEEDO.JMBFFEBNIPI != null) ? FAGMGGJEEDO.JMBFFEBNIPI.Clone() : null);
		JKFIOKCABJK = ((FAGMGGJEEDO.JKFIOKCABJK != null) ? FAGMGGJEEDO.JKFIOKCABJK.Clone() : null);
		DKFNELMCEPC = FAGMGGJEEDO.DKFNELMCEPC;
		LDJKHAPHOCL = ((FAGMGGJEEDO.LDJKHAPHOCL != null) ? FAGMGGJEEDO.LDJKHAPHOCL.Clone() : null);
		KHIEFDGGAKC = FAGMGGJEEDO.KHIEFDGGAKC.Clone();
		DHOBIIMKDCK = FAGMGGJEEDO.DHOBIIMKDCK;
		JHOFPODOPEA = FAGMGGJEEDO.JHOFPODOPEA;
		CGCLFFIIBBI = ((FAGMGGJEEDO.CGCLFFIIBBI != null) ? FAGMGGJEEDO.CGCLFFIIBBI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LIFKCPAMMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (ICOICFLAOAN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECCEOLGDNBA);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (CFJLNFPLJOE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFBMNJKKICC);
		}
		if (JGEPHLNKFPF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AOMCNIGLHCH);
		}
		if (EDOHCKMAFJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOMMBKHJCOP);
		}
		if (OJAMJHDEFBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJAMJHDEFBP);
		}
		if (DOEHBOONIDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMKMEFEFCGA);
		}
		num += PGNJGJFNECM.CalculateSize(OEPKDLBPCKM);
		if (MHLEHGOOFJE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDPMGHPGLEI);
		}
		num += HMOGCKDFEED.CalculateSize(PJOODFMKCJM);
		if (EPCFPOBKKJP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HLGICBKMINE);
		}
		if (PBJMDGGFMAC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PPKCPCNMHNA);
		}
		if (MAFEAHCBMGH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKHNMJJKGIK);
		}
		if (OLJBAAIBJKA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JAOPCPGBOCD);
		}
		if (JMBFFEBNIPI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MEFJMGAHFDG);
		}
		if (JKFIOKCABJK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DKFILPAFHHD);
		}
		if (EFOIMHNAKMF)
		{
			num += 3;
		}
		if (LDJKHAPHOCL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OPPOFCKBOJJ);
		}
		num += KHIEFDGGAKC.CalculateSize(CJOIELIABCM);
		if (HLFHHIAIIHF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeBytesSize(HLFHHIAIIHF);
		}
		if (KJBNKNBDIPG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeBytesSize(KJBNKNBDIPG);
		}
		if (CGCLFFIIBBI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NKNKCDPCDOO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LIFKCPAMMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (ICOICFLAOAN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ECCEOLGDNBA);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (CFJLNFPLJOE != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FFBMNJKKICC);
		}
		if (JGEPHLNKFPF != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(AOMCNIGLHCH);
		}
		if (EDOHCKMAFJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MOMMBKHJCOP);
		}
		if (OJAMJHDEFBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OJAMJHDEFBP);
		}
		if (DOEHBOONIDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(OMKMEFEFCGA);
		}
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, OEPKDLBPCKM);
		if (MHLEHGOOFJE != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(KDPMGHPGLEI);
		}
		HMOGCKDFEED.WriteTo(ref PIDKCNDGKEF, PJOODFMKCJM);
		if (EPCFPOBKKJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(HLGICBKMINE);
		}
		if (PBJMDGGFMAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(PPKCPCNMHNA);
		}
		if (MAFEAHCBMGH != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(KKHNMJJKGIK);
		}
		if (OLJBAAIBJKA != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(JAOPCPGBOCD);
		}
		if (JMBFFEBNIPI != null)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(MEFJMGAHFDG);
		}
		if (JKFIOKCABJK != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(DKFILPAFHHD);
		}
		if (EFOIMHNAKMF)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteBool(EFOIMHNAKMF);
		}
		if (LDJKHAPHOCL != null)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(OPPOFCKBOJJ);
		}
		KHIEFDGGAKC.WriteTo(ref PIDKCNDGKEF, CJOIELIABCM);
		if (HLFHHIAIIHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteBytes(HLFHHIAIIHF);
		}
		if (KJBNKNBDIPG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteBytes(KJBNKNBDIPG);
		}
		if (CGCLFFIIBBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(NKNKCDPCDOO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLGGFAABPIB()
	{
	}
}
