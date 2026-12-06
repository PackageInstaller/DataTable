using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKCOJLCFOGL : IMessage<NKCOJLCFOGL>, IMessage, IEquatable<NKCOJLCFOGL>, IDeepCloneable<NKCOJLCFOGL>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FMKKCKKJEFH
	{
		public enum OKLICCBJCFB
		{
			[OriginalName("None")]
			None,
			[OriginalName("SupportBaseChip")]
			SupportBaseChip,
			[OriginalName("SupportCoreChip")]
			SupportCoreChip,
			[OriginalName("WeaponMod")]
			WeaponMod,
			[OriginalName("Weapon")]
			Weapon,
			[OriginalName("Max")]
			Max
		}
	}

	private static readonly MessageParser<NKCOJLCFOGL> MMNJJHHIGGP = new MessageParser<NKCOJLCFOGL>(() => new NKCOJLCFOGL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec LOGPEKHBDLM = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CEAEFDODDFO> BBNALJPIKLN = new MapField<uint, CEAEFDODDFO>();

	public const int KHNKGAIBBEF = 8;

	private static readonly MapField<ulong, HKGFMLAFBLD>.Codec PBGCKNHPGBF = new MapField<ulong, HKGFMLAFBLD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, HKGFMLAFBLD.IDHIIDONIOL), 66u);

	private readonly MapField<ulong, HKGFMLAFBLD> FPAFEEAPIID = new MapField<ulong, HKGFMLAFBLD>();

	public const int HAIDOICEGIH = 15;

	private static readonly MapField<ulong, BLKGNMKEDLH>.Codec KLDADFBBENE = new MapField<ulong, BLKGNMKEDLH>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, BLKGNMKEDLH.IDHIIDONIOL), 122u);

	private readonly MapField<ulong, BLKGNMKEDLH> EMMBANKFKIO = new MapField<ulong, BLKGNMKEDLH>();

	public const int KABCJDMEANE = 16;

	private static readonly MapField<ulong, DKKCFKMMLAF>.Codec NNLDHBEMKOE = new MapField<ulong, DKKCFKMMLAF>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DKKCFKMMLAF.IDHIIDONIOL), 130u);

	private readonly MapField<ulong, DKKCFKMMLAF> MNKFNLNMKAD = new MapField<ulong, DKKCFKMMLAF>();

	public const int JBCKFJLMANJ = 17;

	private HDOCBGKIJEI GIOHGCJOAOA;

	public const int FGNBBMIBNPF = 19;

	private HCMAGIHJBIN MIGGJALDIFK;

	public const int HINKGPMEOMP = 20;

	private DPOMKHOFIBN DOEHBOONIDA;

	public const int MAMEJJKCOIM = 21;

	private OFNEGFFMPLO FDNPCLAHGIA;

	public const int PPILMCNJAIA = 22;

	private static readonly MapField<ulong, DLPPKGMLIID>.Codec KIHALNNCPJD = new MapField<ulong, DLPPKGMLIID>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DLPPKGMLIID.IDHIIDONIOL), 178u);

	private readonly MapField<ulong, DLPPKGMLIID> JFGDOPAGDHB = new MapField<ulong, DLPPKGMLIID>();

	public const int IAFNIHPIIIH = 23;

	private FFIHLGPDIFO FJKJNIEMPDK;

	public const int PGCAHMCOFKP = 24;

	private IDPKOFNBLAA LGDDHGJIAAO;

	public const int GPBFFIGMMEB = 25;

	private EPILKPFIIHM CKEDMBDNKAB;

	public const int AGLKBEBLKMB = 26;

	private PDMPJIFHBEJ CPJBIPPEBCE;

	public const int BDIAPHGHGLM = 27;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec IFFMOICCNLB = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 218u);

	private readonly MapField<uint, CEAEFDODDFO> LDNMLFGCDPD = new MapField<uint, CEAEFDODDFO>();

	public const int HLKHAEIABEP = 28;

	private static readonly MapField<uint, uint>.Codec MDCIGGCGCKL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 226u);

	private readonly MapField<uint, uint> AEBMDKMOENH = new MapField<uint, uint>();

	public const int BANLADMLDAP = 29;

	private static readonly FieldCodec<uint> BBEEEGMGOND = FieldCodec.ForUInt32(234u);

	private readonly RepeatedField<uint> KLOFMIDCCFA = new RepeatedField<uint>();

	public const int ADPJEJGEMIA = 30;

	private static readonly MapField<uint, CCACJCMPLPE>.Codec LEEMANMLLLI = new MapField<uint, CCACJCMPLPE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CCACJCMPLPE.IDHIIDONIOL), 242u);

	private readonly MapField<uint, CCACJCMPLPE> ECAOODBGIIJ = new MapField<uint, CCACJCMPLPE>();

	public const int CMLLGMAHGMC = 31;

	private static readonly MapField<uint, GFPDJEOLCMC>.Codec BNJICBNKAAL = new MapField<uint, GFPDJEOLCMC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GFPDJEOLCMC.IDHIIDONIOL), 250u);

	private readonly MapField<uint, GFPDJEOLCMC> DMOAKFIKCKP = new MapField<uint, GFPDJEOLCMC>();

	public const int GMEJKMJJPEG = 32;

	private DJAAAOJPPJL ICGAKPEMNIF;

	public const int FKIAEFDFBNC = 33;

	private static readonly FieldCodec<uint> BGLIEPBAOAN = FieldCodec.ForUInt32(266u);

	private readonly RepeatedField<uint> MPNJNNOHPKA = new RepeatedField<uint>();

	public const int LEKHLBLCNFF = 34;

	private static readonly MapField<uint, KJJMGKGAOAK>.Codec HHACLBKJIBI = new MapField<uint, KJJMGKGAOAK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KJJMGKGAOAK.IDHIIDONIOL), 274u);

	private readonly MapField<uint, KJJMGKGAOAK> EPOHCOOJPGF = new MapField<uint, KJJMGKGAOAK>();

	public const int AFKLAPFCBNI = 35;

	private static readonly MapField<uint, ulong>.Codec HKGJGPKMDOA = new MapField<uint, ulong>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt64(16u, 0uL), 282u);

	private readonly MapField<uint, ulong> CKOAIKJDOMI = new MapField<uint, ulong>();

	public const int ILDABPCBFEL = 36;

	private static readonly MapField<uint, PBFKEBDAPEC>.Codec KDHNDOFPJIE = new MapField<uint, PBFKEBDAPEC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PBFKEBDAPEC.IDHIIDONIOL), 290u);

	private readonly MapField<uint, PBFKEBDAPEC> GPNCAHDHKII = new MapField<uint, PBFKEBDAPEC>();

	public const int BNBJJDONLGG = 37;

	private static readonly MapField<uint, uint>.Codec COIINDLNINJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 298u);

	private readonly MapField<uint, uint> JJOMMLJLEMJ = new MapField<uint, uint>();

	public const int GOFKAOHEILD = 38;

	private static readonly MapField<uint, uint>.Codec KJMDFOLNAGD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 306u);

	private readonly MapField<uint, uint> FNFCDCBIANN = new MapField<uint, uint>();

	public const int IOJIBILCMOI = 39;

	private static readonly MapField<ulong, ulong>.Codec CLDECJDFCDM = new MapField<ulong, ulong>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt64(16u, 0uL), 314u);

	private readonly MapField<ulong, ulong> BCKBLGIGBNI = new MapField<ulong, ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKCOJLCFOGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BarrackReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEAEFDODDFO> NNLNCDFHMCM => BBNALJPIKLN;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, HKGFMLAFBLD> PPBLDKLONID => FPAFEEAPIID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, BLKGNMKEDLH> ABBLKNDPPEL => EMMBANKFKIO;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, DKKCFKMMLAF> ACIDBBLGGGK => MNKFNLNMKAD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDOCBGKIJEI BIKBNCOANNO
	{
		get
		{
			return GIOHGCJOAOA;
		}
		set
		{
			GIOHGCJOAOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCMAGIHJBIN FJHHPKMCPOF
	{
		get
		{
			return MIGGJALDIFK;
		}
		set
		{
			MIGGJALDIFK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPOMKHOFIBN OMKMEFEFCGA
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
	public OFNEGFFMPLO GHPIAPCPGHL
	{
		get
		{
			return FDNPCLAHGIA;
		}
		set
		{
			FDNPCLAHGIA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, DLPPKGMLIID> KHPLPJKICCD => JFGDOPAGDHB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFIHLGPDIFO FMLADKJBDNC
	{
		get
		{
			return FJKJNIEMPDK;
		}
		set
		{
			FJKJNIEMPDK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDPKOFNBLAA KAFGDGPOAGL
	{
		get
		{
			return LGDDHGJIAAO;
		}
		set
		{
			LGDDHGJIAAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPILKPFIIHM MFPPIAFLENM
	{
		get
		{
			return CKEDMBDNKAB;
		}
		set
		{
			CKEDMBDNKAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDMPJIFHBEJ KKMEBCKILNE
	{
		get
		{
			return CPJBIPPEBCE;
		}
		set
		{
			CPJBIPPEBCE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CEAEFDODDFO> MNOFOJKJENC => LDNMLFGCDPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MEGMCGKJFIJ => AEBMDKMOENH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HBIMIOOGKMF => KLOFMIDCCFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CCACJCMPLPE> EOGCOOPNJFA => ECAOODBGIIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GFPDJEOLCMC> GLCJPOOMAGH => DMOAKFIKCKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJAAAOJPPJL GKAEEEIIBIF
	{
		get
		{
			return ICGAKPEMNIF;
		}
		set
		{
			ICGAKPEMNIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PDOCELMCHCK => MPNJNNOHPKA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KJJMGKGAOAK> GLDDEPGHLOH => EPOHCOOJPGF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public MapField<uint, ulong> AOAACCJIGPG => CKOAIKJDOMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PBFKEBDAPEC> AILBNOLFDOC => GPNCAHDHKII;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CIONHHIPDAC => JJOMMLJLEMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BHMCBJICABE => FNFCDCBIANN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, ulong> PCCLODCOEDH => BCKBLGIGBNI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKCOJLCFOGL(NKCOJLCFOGL FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		EMMBANKFKIO = FAGMGGJEEDO.EMMBANKFKIO.Clone();
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		GIOHGCJOAOA = ((FAGMGGJEEDO.GIOHGCJOAOA != null) ? FAGMGGJEEDO.GIOHGCJOAOA.Clone() : null);
		MIGGJALDIFK = ((FAGMGGJEEDO.MIGGJALDIFK != null) ? FAGMGGJEEDO.MIGGJALDIFK.Clone() : null);
		DOEHBOONIDA = ((FAGMGGJEEDO.DOEHBOONIDA != null) ? FAGMGGJEEDO.DOEHBOONIDA.Clone() : null);
		FDNPCLAHGIA = ((FAGMGGJEEDO.FDNPCLAHGIA != null) ? FAGMGGJEEDO.FDNPCLAHGIA.Clone() : null);
		JFGDOPAGDHB = FAGMGGJEEDO.JFGDOPAGDHB.Clone();
		FJKJNIEMPDK = ((FAGMGGJEEDO.FJKJNIEMPDK != null) ? FAGMGGJEEDO.FJKJNIEMPDK.Clone() : null);
		LGDDHGJIAAO = ((FAGMGGJEEDO.LGDDHGJIAAO != null) ? FAGMGGJEEDO.LGDDHGJIAAO.Clone() : null);
		CKEDMBDNKAB = ((FAGMGGJEEDO.CKEDMBDNKAB != null) ? FAGMGGJEEDO.CKEDMBDNKAB.Clone() : null);
		CPJBIPPEBCE = ((FAGMGGJEEDO.CPJBIPPEBCE != null) ? FAGMGGJEEDO.CPJBIPPEBCE.Clone() : null);
		LDNMLFGCDPD = FAGMGGJEEDO.LDNMLFGCDPD.Clone();
		AEBMDKMOENH = FAGMGGJEEDO.AEBMDKMOENH.Clone();
		KLOFMIDCCFA = FAGMGGJEEDO.KLOFMIDCCFA.Clone();
		ECAOODBGIIJ = FAGMGGJEEDO.ECAOODBGIIJ.Clone();
		DMOAKFIKCKP = FAGMGGJEEDO.DMOAKFIKCKP.Clone();
		ICGAKPEMNIF = ((FAGMGGJEEDO.ICGAKPEMNIF != null) ? FAGMGGJEEDO.ICGAKPEMNIF.Clone() : null);
		MPNJNNOHPKA = FAGMGGJEEDO.MPNJNNOHPKA.Clone();
		EPOHCOOJPGF = FAGMGGJEEDO.EPOHCOOJPGF.Clone();
		CKOAIKJDOMI = FAGMGGJEEDO.CKOAIKJDOMI.Clone();
		GPNCAHDHKII = FAGMGGJEEDO.GPNCAHDHKII.Clone();
		JJOMMLJLEMJ = FAGMGGJEEDO.JJOMMLJLEMJ.Clone();
		FNFCDCBIANN = FAGMGGJEEDO.FNFCDCBIANN.Clone();
		BCKBLGIGBNI = FAGMGGJEEDO.BCKBLGIGBNI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NKCOJLCFOGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
		EMMBANKFKIO.Add(FAGMGGJEEDO.EMMBANKFKIO);
		MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
		if (FAGMGGJEEDO.GIOHGCJOAOA != null)
		{
			if (GIOHGCJOAOA == null)
			{
				BIKBNCOANNO = new HDOCBGKIJEI();
			}
			BIKBNCOANNO.MergeFrom(FAGMGGJEEDO.BIKBNCOANNO);
		}
		if (FAGMGGJEEDO.MIGGJALDIFK != null)
		{
			if (MIGGJALDIFK == null)
			{
				FJHHPKMCPOF = new HCMAGIHJBIN();
			}
			FJHHPKMCPOF.MergeFrom(FAGMGGJEEDO.FJHHPKMCPOF);
		}
		if (FAGMGGJEEDO.DOEHBOONIDA != null)
		{
			if (DOEHBOONIDA == null)
			{
				OMKMEFEFCGA = new DPOMKHOFIBN();
			}
			OMKMEFEFCGA.MergeFrom(FAGMGGJEEDO.OMKMEFEFCGA);
		}
		if (FAGMGGJEEDO.FDNPCLAHGIA != null)
		{
			if (FDNPCLAHGIA == null)
			{
				GHPIAPCPGHL = new OFNEGFFMPLO();
			}
			GHPIAPCPGHL.MergeFrom(FAGMGGJEEDO.GHPIAPCPGHL);
		}
		JFGDOPAGDHB.Add(FAGMGGJEEDO.JFGDOPAGDHB);
		if (FAGMGGJEEDO.FJKJNIEMPDK != null)
		{
			if (FJKJNIEMPDK == null)
			{
				FMLADKJBDNC = new FFIHLGPDIFO();
			}
			FMLADKJBDNC.MergeFrom(FAGMGGJEEDO.FMLADKJBDNC);
		}
		if (FAGMGGJEEDO.LGDDHGJIAAO != null)
		{
			if (LGDDHGJIAAO == null)
			{
				KAFGDGPOAGL = new IDPKOFNBLAA();
			}
			KAFGDGPOAGL.MergeFrom(FAGMGGJEEDO.KAFGDGPOAGL);
		}
		if (FAGMGGJEEDO.CKEDMBDNKAB != null)
		{
			if (CKEDMBDNKAB == null)
			{
				MFPPIAFLENM = new EPILKPFIIHM();
			}
			MFPPIAFLENM.MergeFrom(FAGMGGJEEDO.MFPPIAFLENM);
		}
		if (FAGMGGJEEDO.CPJBIPPEBCE != null)
		{
			if (CPJBIPPEBCE == null)
			{
				KKMEBCKILNE = new PDMPJIFHBEJ();
			}
			KKMEBCKILNE.MergeFrom(FAGMGGJEEDO.KKMEBCKILNE);
		}
		LDNMLFGCDPD.Add(FAGMGGJEEDO.LDNMLFGCDPD);
		AEBMDKMOENH.Add(FAGMGGJEEDO.AEBMDKMOENH);
		KLOFMIDCCFA.Add(FAGMGGJEEDO.KLOFMIDCCFA);
		ECAOODBGIIJ.Add(FAGMGGJEEDO.ECAOODBGIIJ);
		DMOAKFIKCKP.Add(FAGMGGJEEDO.DMOAKFIKCKP);
		if (FAGMGGJEEDO.ICGAKPEMNIF != null)
		{
			if (ICGAKPEMNIF == null)
			{
				GKAEEEIIBIF = new DJAAAOJPPJL();
			}
			GKAEEEIIBIF.MergeFrom(FAGMGGJEEDO.GKAEEEIIBIF);
		}
		MPNJNNOHPKA.Add(FAGMGGJEEDO.MPNJNNOHPKA);
		EPOHCOOJPGF.Add(FAGMGGJEEDO.EPOHCOOJPGF);
		CKOAIKJDOMI.Add(FAGMGGJEEDO.CKOAIKJDOMI);
		GPNCAHDHKII.Add(FAGMGGJEEDO.GPNCAHDHKII);
		JJOMMLJLEMJ.Add(FAGMGGJEEDO.JJOMMLJLEMJ);
		FNFCDCBIANN.Add(FAGMGGJEEDO.FNFCDCBIANN);
		BCKBLGIGBNI.Add(FAGMGGJEEDO.BCKBLGIGBNI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NNLNCDFHMCM.GetHashCode();
		num ^= PPBLDKLONID.GetHashCode();
		num ^= ABBLKNDPPEL.GetHashCode();
		num ^= ACIDBBLGGGK.GetHashCode();
		if (GIOHGCJOAOA != null)
		{
			num ^= BIKBNCOANNO.GetHashCode();
		}
		if (MIGGJALDIFK != null)
		{
			num ^= FJHHPKMCPOF.GetHashCode();
		}
		if (DOEHBOONIDA != null)
		{
			num ^= OMKMEFEFCGA.GetHashCode();
		}
		if (FDNPCLAHGIA != null)
		{
			num ^= GHPIAPCPGHL.GetHashCode();
		}
		num ^= KHPLPJKICCD.GetHashCode();
		if (FJKJNIEMPDK != null)
		{
			num ^= FMLADKJBDNC.GetHashCode();
		}
		if (LGDDHGJIAAO != null)
		{
			num ^= KAFGDGPOAGL.GetHashCode();
		}
		if (CKEDMBDNKAB != null)
		{
			num ^= MFPPIAFLENM.GetHashCode();
		}
		if (CPJBIPPEBCE != null)
		{
			num ^= KKMEBCKILNE.GetHashCode();
		}
		num ^= MNOFOJKJENC.GetHashCode();
		num ^= MEGMCGKJFIJ.GetHashCode();
		num ^= KLOFMIDCCFA.GetHashCode();
		num ^= EOGCOOPNJFA.GetHashCode();
		num ^= GLCJPOOMAGH.GetHashCode();
		if (ICGAKPEMNIF != null)
		{
			num ^= GKAEEEIIBIF.GetHashCode();
		}
		num ^= MPNJNNOHPKA.GetHashCode();
		num ^= GLDDEPGHLOH.GetHashCode();
		num ^= AOAACCJIGPG.GetHashCode();
		num ^= AILBNOLFDOC.GetHashCode();
		num ^= CIONHHIPDAC.GetHashCode();
		num ^= BHMCBJICABE.GetHashCode();
		num ^= PCCLODCOEDH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKCOJLCFOGL Clone()
	{
		return new NKCOJLCFOGL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKCOJLCFOGL);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, LOGPEKHBDLM);
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, PBGCKNHPGBF);
		EMMBANKFKIO.WriteTo(ref PIDKCNDGKEF, KLDADFBBENE);
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, NNLDHBEMKOE);
		if (GIOHGCJOAOA != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(BIKBNCOANNO);
		}
		if (MIGGJALDIFK != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(FJHHPKMCPOF);
		}
		if (DOEHBOONIDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(OMKMEFEFCGA);
		}
		if (FDNPCLAHGIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(GHPIAPCPGHL);
		}
		JFGDOPAGDHB.WriteTo(ref PIDKCNDGKEF, KIHALNNCPJD);
		if (FJKJNIEMPDK != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(FMLADKJBDNC);
		}
		if (LGDDHGJIAAO != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(KAFGDGPOAGL);
		}
		if (CKEDMBDNKAB != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(MFPPIAFLENM);
		}
		if (CPJBIPPEBCE != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(KKMEBCKILNE);
		}
		LDNMLFGCDPD.WriteTo(ref PIDKCNDGKEF, IFFMOICCNLB);
		AEBMDKMOENH.WriteTo(ref PIDKCNDGKEF, MDCIGGCGCKL);
		KLOFMIDCCFA.WriteTo(ref PIDKCNDGKEF, BBEEEGMGOND);
		ECAOODBGIIJ.WriteTo(ref PIDKCNDGKEF, LEEMANMLLLI);
		DMOAKFIKCKP.WriteTo(ref PIDKCNDGKEF, BNJICBNKAAL);
		if (ICGAKPEMNIF != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(GKAEEEIIBIF);
		}
		MPNJNNOHPKA.WriteTo(ref PIDKCNDGKEF, BGLIEPBAOAN);
		EPOHCOOJPGF.WriteTo(ref PIDKCNDGKEF, HHACLBKJIBI);
		CKOAIKJDOMI.WriteTo(ref PIDKCNDGKEF, HKGJGPKMDOA);
		GPNCAHDHKII.WriteTo(ref PIDKCNDGKEF, KDHNDOFPJIE);
		JJOMMLJLEMJ.WriteTo(ref PIDKCNDGKEF, COIINDLNINJ);
		FNFCDCBIANN.WriteTo(ref PIDKCNDGKEF, KJMDFOLNAGD);
		BCKBLGIGBNI.WriteTo(ref PIDKCNDGKEF, CLDECJDFCDM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 10u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, LOGPEKHBDLM);
				break;
			case 66u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, PBGCKNHPGBF);
				break;
			case 122u:
				EMMBANKFKIO.AddEntriesFrom(ref NJLELAOLJLP, KLDADFBBENE);
				break;
			case 130u:
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, NNLDHBEMKOE);
				break;
			case 138u:
				if (GIOHGCJOAOA == null)
				{
					BIKBNCOANNO = new HDOCBGKIJEI();
				}
				NJLELAOLJLP.ReadMessage(BIKBNCOANNO);
				break;
			case 154u:
				if (MIGGJALDIFK == null)
				{
					FJHHPKMCPOF = new HCMAGIHJBIN();
				}
				NJLELAOLJLP.ReadMessage(FJHHPKMCPOF);
				break;
			case 162u:
				if (DOEHBOONIDA == null)
				{
					OMKMEFEFCGA = new DPOMKHOFIBN();
				}
				NJLELAOLJLP.ReadMessage(OMKMEFEFCGA);
				break;
			case 170u:
				if (FDNPCLAHGIA == null)
				{
					GHPIAPCPGHL = new OFNEGFFMPLO();
				}
				NJLELAOLJLP.ReadMessage(GHPIAPCPGHL);
				break;
			case 178u:
				JFGDOPAGDHB.AddEntriesFrom(ref NJLELAOLJLP, KIHALNNCPJD);
				break;
			case 186u:
				if (FJKJNIEMPDK == null)
				{
					FMLADKJBDNC = new FFIHLGPDIFO();
				}
				NJLELAOLJLP.ReadMessage(FMLADKJBDNC);
				break;
			case 194u:
				if (LGDDHGJIAAO == null)
				{
					KAFGDGPOAGL = new IDPKOFNBLAA();
				}
				NJLELAOLJLP.ReadMessage(KAFGDGPOAGL);
				break;
			case 202u:
				if (CKEDMBDNKAB == null)
				{
					MFPPIAFLENM = new EPILKPFIIHM();
				}
				NJLELAOLJLP.ReadMessage(MFPPIAFLENM);
				break;
			case 210u:
				if (CPJBIPPEBCE == null)
				{
					KKMEBCKILNE = new PDMPJIFHBEJ();
				}
				NJLELAOLJLP.ReadMessage(KKMEBCKILNE);
				break;
			case 218u:
				LDNMLFGCDPD.AddEntriesFrom(ref NJLELAOLJLP, IFFMOICCNLB);
				break;
			case 226u:
				AEBMDKMOENH.AddEntriesFrom(ref NJLELAOLJLP, MDCIGGCGCKL);
				break;
			case 232u:
			case 234u:
				KLOFMIDCCFA.AddEntriesFrom(ref NJLELAOLJLP, BBEEEGMGOND);
				break;
			case 242u:
				ECAOODBGIIJ.AddEntriesFrom(ref NJLELAOLJLP, LEEMANMLLLI);
				break;
			case 250u:
				DMOAKFIKCKP.AddEntriesFrom(ref NJLELAOLJLP, BNJICBNKAAL);
				break;
			case 258u:
				if (ICGAKPEMNIF == null)
				{
					GKAEEEIIBIF = new DJAAAOJPPJL();
				}
				NJLELAOLJLP.ReadMessage(GKAEEEIIBIF);
				break;
			case 264u:
			case 266u:
				MPNJNNOHPKA.AddEntriesFrom(ref NJLELAOLJLP, BGLIEPBAOAN);
				break;
			case 274u:
				EPOHCOOJPGF.AddEntriesFrom(ref NJLELAOLJLP, HHACLBKJIBI);
				break;
			case 282u:
				CKOAIKJDOMI.AddEntriesFrom(ref NJLELAOLJLP, HKGJGPKMDOA);
				break;
			case 290u:
				GPNCAHDHKII.AddEntriesFrom(ref NJLELAOLJLP, KDHNDOFPJIE);
				break;
			case 298u:
				JJOMMLJLEMJ.AddEntriesFrom(ref NJLELAOLJLP, COIINDLNINJ);
				break;
			case 306u:
				FNFCDCBIANN.AddEntriesFrom(ref NJLELAOLJLP, KJMDFOLNAGD);
				break;
			case 314u:
				BCKBLGIGBNI.AddEntriesFrom(ref NJLELAOLJLP, CLDECJDFCDM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKCOJLCFOGL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(LOGPEKHBDLM);
		num += FPAFEEAPIID.CalculateSize(PBGCKNHPGBF);
		num += EMMBANKFKIO.CalculateSize(KLDADFBBENE);
		num += MNKFNLNMKAD.CalculateSize(NNLDHBEMKOE);
		if (GIOHGCJOAOA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BIKBNCOANNO);
		}
		if (MIGGJALDIFK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FJHHPKMCPOF);
		}
		if (DOEHBOONIDA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OMKMEFEFCGA);
		}
		if (FDNPCLAHGIA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GHPIAPCPGHL);
		}
		num += JFGDOPAGDHB.CalculateSize(KIHALNNCPJD);
		if (FJKJNIEMPDK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FMLADKJBDNC);
		}
		if (LGDDHGJIAAO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KAFGDGPOAGL);
		}
		if (CKEDMBDNKAB != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MFPPIAFLENM);
		}
		if (CPJBIPPEBCE != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKMEBCKILNE);
		}
		num += LDNMLFGCDPD.CalculateSize(IFFMOICCNLB);
		num += AEBMDKMOENH.CalculateSize(MDCIGGCGCKL);
		num += KLOFMIDCCFA.CalculateSize(BBEEEGMGOND);
		num += ECAOODBGIIJ.CalculateSize(LEEMANMLLLI);
		num += DMOAKFIKCKP.CalculateSize(BNJICBNKAAL);
		if (ICGAKPEMNIF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GKAEEEIIBIF);
		}
		num += MPNJNNOHPKA.CalculateSize(BGLIEPBAOAN);
		num += EPOHCOOJPGF.CalculateSize(HHACLBKJIBI);
		num += CKOAIKJDOMI.CalculateSize(HKGJGPKMDOA);
		num += GPNCAHDHKII.CalculateSize(KDHNDOFPJIE);
		num += JJOMMLJLEMJ.CalculateSize(COIINDLNINJ);
		num += FNFCDCBIANN.CalculateSize(KJMDFOLNAGD);
		num += BCKBLGIGBNI.CalculateSize(CLDECJDFCDM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NKCOJLCFOGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NNLNCDFHMCM.Equals(FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (!PPBLDKLONID.Equals(FAGMGGJEEDO.PPBLDKLONID))
		{
			return false;
		}
		if (!ABBLKNDPPEL.Equals(FAGMGGJEEDO.ABBLKNDPPEL))
		{
			return false;
		}
		if (!ACIDBBLGGGK.Equals(FAGMGGJEEDO.ACIDBBLGGGK))
		{
			return false;
		}
		if (!object.Equals(BIKBNCOANNO, FAGMGGJEEDO.BIKBNCOANNO))
		{
			return false;
		}
		if (!object.Equals(FJHHPKMCPOF, FAGMGGJEEDO.FJHHPKMCPOF))
		{
			return false;
		}
		if (!object.Equals(OMKMEFEFCGA, FAGMGGJEEDO.OMKMEFEFCGA))
		{
			return false;
		}
		if (!object.Equals(GHPIAPCPGHL, FAGMGGJEEDO.GHPIAPCPGHL))
		{
			return false;
		}
		if (!KHPLPJKICCD.Equals(FAGMGGJEEDO.KHPLPJKICCD))
		{
			return false;
		}
		if (!object.Equals(FMLADKJBDNC, FAGMGGJEEDO.FMLADKJBDNC))
		{
			return false;
		}
		if (!object.Equals(KAFGDGPOAGL, FAGMGGJEEDO.KAFGDGPOAGL))
		{
			return false;
		}
		if (!object.Equals(MFPPIAFLENM, FAGMGGJEEDO.MFPPIAFLENM))
		{
			return false;
		}
		if (!object.Equals(KKMEBCKILNE, FAGMGGJEEDO.KKMEBCKILNE))
		{
			return false;
		}
		if (!MNOFOJKJENC.Equals(FAGMGGJEEDO.MNOFOJKJENC))
		{
			return false;
		}
		if (!MEGMCGKJFIJ.Equals(FAGMGGJEEDO.MEGMCGKJFIJ))
		{
			return false;
		}
		if (!KLOFMIDCCFA.Equals(FAGMGGJEEDO.KLOFMIDCCFA))
		{
			return false;
		}
		if (!EOGCOOPNJFA.Equals(FAGMGGJEEDO.EOGCOOPNJFA))
		{
			return false;
		}
		if (!GLCJPOOMAGH.Equals(FAGMGGJEEDO.GLCJPOOMAGH))
		{
			return false;
		}
		if (!object.Equals(GKAEEEIIBIF, FAGMGGJEEDO.GKAEEEIIBIF))
		{
			return false;
		}
		if (!MPNJNNOHPKA.Equals(FAGMGGJEEDO.MPNJNNOHPKA))
		{
			return false;
		}
		if (!GLDDEPGHLOH.Equals(FAGMGGJEEDO.GLDDEPGHLOH))
		{
			return false;
		}
		if (!AOAACCJIGPG.Equals(FAGMGGJEEDO.AOAACCJIGPG))
		{
			return false;
		}
		if (!AILBNOLFDOC.Equals(FAGMGGJEEDO.AILBNOLFDOC))
		{
			return false;
		}
		if (!CIONHHIPDAC.Equals(FAGMGGJEEDO.CIONHHIPDAC))
		{
			return false;
		}
		if (!BHMCBJICABE.Equals(FAGMGGJEEDO.BHMCBJICABE))
		{
			return false;
		}
		if (!PCCLODCOEDH.Equals(FAGMGGJEEDO.PCCLODCOEDH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
