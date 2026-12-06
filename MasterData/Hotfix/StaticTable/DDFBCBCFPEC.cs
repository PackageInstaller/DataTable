using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDFBCBCFPEC : FNJFJGIKAEC, IMessage<DDFBCBCFPEC>, IMessage, IEquatable<DDFBCBCFPEC>, IDeepCloneable<DDFBCBCFPEC>
{
	private static readonly MessageParser<DDFBCBCFPEC> MMNJJHHIGGP = new MessageParser<DDFBCBCFPEC>(() => new DDFBCBCFPEC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DKCONGOEGFK = 3;

	private int GFGPANFFPPH;

	public const int KPBJLPOALOH = 4;

	private uint JKPPCLGHOOP;

	public const int EDLEBJMKMNN = 5;

	private uint DJBDMNKDIMO;

	public const int PHNCBOKILEF = 6;

	private uint ICEJGMCDNAD;

	public const int ANGHOJANPJP = 7;

	private bool MIIEMPMAGDN;

	public const int FGHBIEJGPAL = 8;

	private string PNAEENDMOFE = "";

	public const int HBGOFNHFGNK = 9;

	private string IJLNFFBALJC = "";

	public const int PGEBJDAOFMD = 10;

	private static readonly FieldCodec<uint> LGBFGILPPNG = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> KJEMAABHGAD = new RepeatedField<uint>();

	public const int AIILPMAIHJC = 11;

	private uint LKGNADLMBDA;

	public const int GOBEPFEEIKG = 12;

	private static readonly FieldCodec<uint> OBLINLFFAGF = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> NJDLKMCPDDP = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 13;

	private uint NONADLJIBJH;

	public const int ECKECIBJHCI = 14;

	private uint BJDMHGMOCKL;

	public const int CICIIECENEC = 15;

	private static readonly FieldCodec<uint> EADLJDNOCGK = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> JNEDJMPFNPA = new RepeatedField<uint>();

	public const int AIMKIOMDGPD = 16;

	private uint HKNOIEFDBBO;

	public const int JIIGMGCAKAL = 17;

	private static readonly FieldCodec<uint> GAKOPGKFBFK = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> GKBICMGBECJ = new RepeatedField<uint>();

	public const int PGJPCACLGLK = 18;

	private string MKEECHAEGIK = "";

	public const int NHMEGMHKNFA = 19;

	private uint AOBDCAKKLIN;

	public const int PLBMIOMDHFJ = 20;

	private uint GDOBJGIHIJM;

	public const int OFMEHKFADLD = 21;

	private uint ILJGAABDCCA;

	public const int HCMAMEDMNON = 22;

	private uint CEJPNLCJIID;

	public const int FHODODCKICJ = 23;

	private uint CBGDEHCIDGP;

	public const int DBALGBCGDBK = 24;

	private static readonly MapField<uint, uint>.Codec IALDCAGILNE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 194u);

	private readonly MapField<uint, uint> BGGFCLNJAOE = new MapField<uint, uint>();

	public const int BNFONOGNBLO = 25;

	private uint CPJBBGKDHLD;

	public const int EIPNNDHDIJM = 26;

	private uint HPBAOJEGMHP;

	public const int HFIEOJKFPCL = 27;

	private uint APOIEOHAFHL;

	public const int LNILAGEGIAK = 28;

	private uint LHDILPBIHMI;

	public const int AOBKEMCMCMH = 29;

	private uint CHAHABGPKDF;

	public const int LPGKGEFGMPK = 30;

	private uint PBCJDKJAKAI;

	public const int AKKPOJCHIPN = 31;

	private uint OLDLNOEGMAF;

	[DebuggerNonUserCode]
	public static MessageParser<DDFBCBCFPEC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEnemygroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EOOIAAJDIFK
	{
		get
		{
			return GFGPANFFPPH;
		}
		set
		{
			GFGPANFFPPH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMPPNBJHLLP
	{
		get
		{
			return JKPPCLGHOOP;
		}
		set
		{
			JKPPCLGHOOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BPFKEFLPGAN
	{
		get
		{
			return DJBDMNKDIMO;
		}
		set
		{
			DJBDMNKDIMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IAMAONCGONM
	{
		get
		{
			return MIIEMPMAGDN;
		}
		set
		{
			MIIEMPMAGDN = value;
		}
	}

	[DebuggerNonUserCode]
	public string NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DOKAMKCOJNL => KJEMAABHGAD;

	[DebuggerNonUserCode]
	public uint IDKCAJBPGAD
	{
		get
		{
			return LKGNADLMBDA;
		}
		set
		{
			LKGNADLMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DFIKKGBHCKH => NJDLKMCPDDP;

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CODCJHIPCNN => JNEDJMPFNPA;

	[DebuggerNonUserCode]
	public uint LCCCLPELFFD
	{
		get
		{
			return HKNOIEFDBBO;
		}
		set
		{
			HKNOIEFDBBO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MAFLFDAELCB => GKBICMGBECJ;

	[DebuggerNonUserCode]
	public string JCKPCBGPAMK
	{
		get
		{
			return MKEECHAEGIK;
		}
		set
		{
			MKEECHAEGIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EGJDDMCBANP
	{
		get
		{
			return AOBDCAKKLIN;
		}
		set
		{
			AOBDCAKKLIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MDOHJIEDHKB
	{
		get
		{
			return GDOBJGIHIJM;
		}
		set
		{
			GDOBJGIHIJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEOLFKBOPAP
	{
		get
		{
			return ILJGAABDCCA;
		}
		set
		{
			ILJGAABDCCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNGIKLPPFIJ
	{
		get
		{
			return CEJPNLCJIID;
		}
		set
		{
			CEJPNLCJIID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CDLPJDDKBNC
	{
		get
		{
			return CBGDEHCIDGP;
		}
		set
		{
			CBGDEHCIDGP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CGHDLLPOBCB => BGGFCLNJAOE;

	[DebuggerNonUserCode]
	public uint EBIJGBFLIBJ
	{
		get
		{
			return CPJBBGKDHLD;
		}
		set
		{
			CPJBBGKDHLD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGNABCOEEGB
	{
		get
		{
			return HPBAOJEGMHP;
		}
		set
		{
			HPBAOJEGMHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDFDBDADAGA
	{
		get
		{
			return APOIEOHAFHL;
		}
		set
		{
			APOIEOHAFHL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DEGIHLKPONG
	{
		get
		{
			return LHDILPBIHMI;
		}
		set
		{
			LHDILPBIHMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DEFNBLEAIAI
	{
		get
		{
			return CHAHABGPKDF;
		}
		set
		{
			CHAHABGPKDF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKBMLKJBFGP
	{
		get
		{
			return PBCJDKJAKAI;
		}
		set
		{
			PBCJDKJAKAI = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public int KAACBCNIFFE => EOOIAAJDIFK;

	public uint MGGLMBMIOLE => CMPPNBJHLLP;

	public uint OAAKEBPOEII => BPFKEFLPGAN;

	public uint FPGEFLMBLHH => AEMIODFJKKJ;

	public bool EMLEKHIEOHM => IAMAONCGONM;

	public string FCMKJABEDAA => NGKDJOAJPGD;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> ENDIAEJLCGL => DOKAMKCOJNL;

	public uint NDPDLEEFKFJ => IDKCAJBPGAD;

	public RepeatedField<uint> KHCLCOPBPBG => DFIKKGBHCKH;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint LMPKNNDBFFF => FJGEBJEBPJG;

	public RepeatedField<uint> MPCOAMLIABF => CODCJHIPCNN;

	public uint PMIAPCHHLIP => LCCCLPELFFD;

	public RepeatedField<uint> ALEECBJIBGE => MAFLFDAELCB;

	public string CGKLJOFLHBO => JCKPCBGPAMK;

	public uint OFPNIJOJJPE => EGJDDMCBANP;

	public uint FABGJIGAPIE => MDOHJIEDHKB;

	public uint KPFFFKGJJLE => CEOLFKBOPAP;

	public uint KKLLBJEOHLG => LNGIKLPPFIJ;

	public uint FFCLEAIBHAM => CDLPJDDKBNC;

	public MapField<uint, uint> HFDKGJBDNOF => CGHDLLPOBCB;

	public uint DABMILPHGHA => EBIJGBFLIBJ;

	public uint GMKGJCEBHGC => DGNABCOEEGB;

	public uint CHBKGJDCMGI => EDFDBDADAGA;

	public uint AIGHFDINNGE => DEGIHLKPONG;

	public uint IGDKDMGLLFH => DEFNBLEAIAI;

	public uint AHBDNJBNMKM => DKBMLKJBFGP;

	public uint MLKJABHNKHB => IDAAGJDKFKA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDFBCBCFPEC);
	}

	[DebuggerNonUserCode]
	public DDFBCBCFPEC()
	{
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
		if (EOOIAAJDIFK != 0)
		{
			num ^= EOOIAAJDIFK.GetHashCode();
		}
		if (CMPPNBJHLLP != 0)
		{
			num ^= CMPPNBJHLLP.GetHashCode();
		}
		if (BPFKEFLPGAN != 0)
		{
			num ^= BPFKEFLPGAN.GetHashCode();
		}
		if (AEMIODFJKKJ != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (IAMAONCGONM)
		{
			num ^= IAMAONCGONM.GetHashCode();
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= KJEMAABHGAD.GetHashCode();
		if (IDKCAJBPGAD != 0)
		{
			num ^= IDKCAJBPGAD.GetHashCode();
		}
		num ^= NJDLKMCPDDP.GetHashCode();
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		num ^= JNEDJMPFNPA.GetHashCode();
		if (LCCCLPELFFD != 0)
		{
			num ^= LCCCLPELFFD.GetHashCode();
		}
		num ^= GKBICMGBECJ.GetHashCode();
		if (JCKPCBGPAMK.Length != 0)
		{
			num ^= JCKPCBGPAMK.GetHashCode();
		}
		if (EGJDDMCBANP != 0)
		{
			num ^= EGJDDMCBANP.GetHashCode();
		}
		if (MDOHJIEDHKB != 0)
		{
			num ^= MDOHJIEDHKB.GetHashCode();
		}
		if (CEOLFKBOPAP != 0)
		{
			num ^= CEOLFKBOPAP.GetHashCode();
		}
		if (LNGIKLPPFIJ != 0)
		{
			num ^= LNGIKLPPFIJ.GetHashCode();
		}
		if (CDLPJDDKBNC != 0)
		{
			num ^= CDLPJDDKBNC.GetHashCode();
		}
		num ^= CGHDLLPOBCB.GetHashCode();
		if (EBIJGBFLIBJ != 0)
		{
			num ^= EBIJGBFLIBJ.GetHashCode();
		}
		if (DGNABCOEEGB != 0)
		{
			num ^= DGNABCOEEGB.GetHashCode();
		}
		if (EDFDBDADAGA != 0)
		{
			num ^= EDFDBDADAGA.GetHashCode();
		}
		if (DEGIHLKPONG != 0)
		{
			num ^= DEGIHLKPONG.GetHashCode();
		}
		if (DEFNBLEAIAI != 0)
		{
			num ^= DEFNBLEAIAI.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (IDAAGJDKFKA != 0)
		{
			num ^= IDAAGJDKFKA.GetHashCode();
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
			case 24u:
				EOOIAAJDIFK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				CMPPNBJHLLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BPFKEFLPGAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IAMAONCGONM = NJLELAOLJLP.ReadBool();
				break;
			case 66u:
				NGKDJOAJPGD = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 80u:
			case 82u:
				KJEMAABHGAD.AddEntriesFrom(NJLELAOLJLP, LGBFGILPPNG);
				break;
			case 88u:
				IDKCAJBPGAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				NJDLKMCPDDP.AddEntriesFrom(NJLELAOLJLP, OBLINLFFAGF);
				break;
			case 104u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				JNEDJMPFNPA.AddEntriesFrom(NJLELAOLJLP, EADLJDNOCGK);
				break;
			case 128u:
				LCCCLPELFFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
			case 138u:
				GKBICMGBECJ.AddEntriesFrom(NJLELAOLJLP, GAKOPGKFBFK);
				break;
			case 146u:
				JCKPCBGPAMK = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				EGJDDMCBANP = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				MDOHJIEDHKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				CEOLFKBOPAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				LNGIKLPPFIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				CDLPJDDKBNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 194u:
				BGGFCLNJAOE.AddEntriesFrom(NJLELAOLJLP, IALDCAGILNE);
				break;
			case 200u:
				EBIJGBFLIBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				DGNABCOEEGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				EDFDBDADAGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				DEGIHLKPONG = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				DEFNBLEAIAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				DKBMLKJBFGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				IDAAGJDKFKA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDFBCBCFPEC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.EOOIAAJDIFK != 0)
		{
			EOOIAAJDIFK = FAGMGGJEEDO.EOOIAAJDIFK;
		}
		if (FAGMGGJEEDO.CMPPNBJHLLP != 0)
		{
			CMPPNBJHLLP = FAGMGGJEEDO.CMPPNBJHLLP;
		}
		if (FAGMGGJEEDO.BPFKEFLPGAN != 0)
		{
			BPFKEFLPGAN = FAGMGGJEEDO.BPFKEFLPGAN;
		}
		if (FAGMGGJEEDO.AEMIODFJKKJ != 0)
		{
			AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
		}
		if (FAGMGGJEEDO.IAMAONCGONM)
		{
			IAMAONCGONM = FAGMGGJEEDO.IAMAONCGONM;
		}
		if (FAGMGGJEEDO.NGKDJOAJPGD.Length != 0)
		{
			NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		KJEMAABHGAD.Add(FAGMGGJEEDO.KJEMAABHGAD);
		if (FAGMGGJEEDO.IDKCAJBPGAD != 0)
		{
			IDKCAJBPGAD = FAGMGGJEEDO.IDKCAJBPGAD;
		}
		NJDLKMCPDDP.Add(FAGMGGJEEDO.NJDLKMCPDDP);
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		JNEDJMPFNPA.Add(FAGMGGJEEDO.JNEDJMPFNPA);
		if (FAGMGGJEEDO.LCCCLPELFFD != 0)
		{
			LCCCLPELFFD = FAGMGGJEEDO.LCCCLPELFFD;
		}
		GKBICMGBECJ.Add(FAGMGGJEEDO.GKBICMGBECJ);
		if (FAGMGGJEEDO.JCKPCBGPAMK.Length != 0)
		{
			JCKPCBGPAMK = FAGMGGJEEDO.JCKPCBGPAMK;
		}
		if (FAGMGGJEEDO.EGJDDMCBANP != 0)
		{
			EGJDDMCBANP = FAGMGGJEEDO.EGJDDMCBANP;
		}
		if (FAGMGGJEEDO.MDOHJIEDHKB != 0)
		{
			MDOHJIEDHKB = FAGMGGJEEDO.MDOHJIEDHKB;
		}
		if (FAGMGGJEEDO.CEOLFKBOPAP != 0)
		{
			CEOLFKBOPAP = FAGMGGJEEDO.CEOLFKBOPAP;
		}
		if (FAGMGGJEEDO.LNGIKLPPFIJ != 0)
		{
			LNGIKLPPFIJ = FAGMGGJEEDO.LNGIKLPPFIJ;
		}
		if (FAGMGGJEEDO.CDLPJDDKBNC != 0)
		{
			CDLPJDDKBNC = FAGMGGJEEDO.CDLPJDDKBNC;
		}
		BGGFCLNJAOE.Add(FAGMGGJEEDO.BGGFCLNJAOE);
		if (FAGMGGJEEDO.EBIJGBFLIBJ != 0)
		{
			EBIJGBFLIBJ = FAGMGGJEEDO.EBIJGBFLIBJ;
		}
		if (FAGMGGJEEDO.DGNABCOEEGB != 0)
		{
			DGNABCOEEGB = FAGMGGJEEDO.DGNABCOEEGB;
		}
		if (FAGMGGJEEDO.EDFDBDADAGA != 0)
		{
			EDFDBDADAGA = FAGMGGJEEDO.EDFDBDADAGA;
		}
		if (FAGMGGJEEDO.DEGIHLKPONG != 0)
		{
			DEGIHLKPONG = FAGMGGJEEDO.DEGIHLKPONG;
		}
		if (FAGMGGJEEDO.DEFNBLEAIAI != 0)
		{
			DEFNBLEAIAI = FAGMGGJEEDO.DEFNBLEAIAI;
		}
		if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
		{
			DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
		}
		if (FAGMGGJEEDO.IDAAGJDKFKA != 0)
		{
			IDAAGJDKFKA = FAGMGGJEEDO.IDAAGJDKFKA;
		}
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
		if (EOOIAAJDIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EOOIAAJDIFK);
		}
		if (CMPPNBJHLLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CMPPNBJHLLP);
		}
		if (BPFKEFLPGAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BPFKEFLPGAN);
		}
		if (AEMIODFJKKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AEMIODFJKKJ);
		}
		if (IAMAONCGONM)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(IAMAONCGONM);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NGKDJOAJPGD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		KJEMAABHGAD.WriteTo(PIDKCNDGKEF, LGBFGILPPNG);
		if (IDKCAJBPGAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IDKCAJBPGAD);
		}
		NJDLKMCPDDP.WriteTo(PIDKCNDGKEF, OBLINLFFAGF);
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FJGEBJEBPJG);
		}
		JNEDJMPFNPA.WriteTo(PIDKCNDGKEF, EADLJDNOCGK);
		if (LCCCLPELFFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(LCCCLPELFFD);
		}
		GKBICMGBECJ.WriteTo(PIDKCNDGKEF, GAKOPGKFBFK);
		if (JCKPCBGPAMK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(JCKPCBGPAMK);
		}
		if (EGJDDMCBANP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(EGJDDMCBANP);
		}
		if (MDOHJIEDHKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(MDOHJIEDHKB);
		}
		if (CEOLFKBOPAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(CEOLFKBOPAP);
		}
		if (LNGIKLPPFIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(LNGIKLPPFIJ);
		}
		if (CDLPJDDKBNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(CDLPJDDKBNC);
		}
		BGGFCLNJAOE.WriteTo(PIDKCNDGKEF, IALDCAGILNE);
		if (EBIJGBFLIBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(EBIJGBFLIBJ);
		}
		if (DGNABCOEEGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(DGNABCOEEGB);
		}
		if (EDFDBDADAGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(EDFDBDADAGA);
		}
		if (DEGIHLKPONG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(DEGIHLKPONG);
		}
		if (DEFNBLEAIAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(DEFNBLEAIAI);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(DKBMLKJBFGP);
		}
		if (IDAAGJDKFKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(IDAAGJDKFKA);
		}
	}

	[DebuggerNonUserCode]
	public DDFBCBCFPEC(DDFBCBCFPEC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GFGPANFFPPH = FAGMGGJEEDO.GFGPANFFPPH;
		JKPPCLGHOOP = FAGMGGJEEDO.JKPPCLGHOOP;
		DJBDMNKDIMO = FAGMGGJEEDO.DJBDMNKDIMO;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		MIIEMPMAGDN = FAGMGGJEEDO.MIIEMPMAGDN;
		PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		KJEMAABHGAD = FAGMGGJEEDO.KJEMAABHGAD.Clone();
		LKGNADLMBDA = FAGMGGJEEDO.LKGNADLMBDA;
		NJDLKMCPDDP = FAGMGGJEEDO.NJDLKMCPDDP.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		JNEDJMPFNPA = FAGMGGJEEDO.JNEDJMPFNPA.Clone();
		HKNOIEFDBBO = FAGMGGJEEDO.HKNOIEFDBBO;
		GKBICMGBECJ = FAGMGGJEEDO.GKBICMGBECJ.Clone();
		MKEECHAEGIK = FAGMGGJEEDO.MKEECHAEGIK;
		AOBDCAKKLIN = FAGMGGJEEDO.AOBDCAKKLIN;
		GDOBJGIHIJM = FAGMGGJEEDO.GDOBJGIHIJM;
		ILJGAABDCCA = FAGMGGJEEDO.ILJGAABDCCA;
		CEJPNLCJIID = FAGMGGJEEDO.CEJPNLCJIID;
		CBGDEHCIDGP = FAGMGGJEEDO.CBGDEHCIDGP;
		BGGFCLNJAOE = FAGMGGJEEDO.BGGFCLNJAOE.Clone();
		CPJBBGKDHLD = FAGMGGJEEDO.CPJBBGKDHLD;
		HPBAOJEGMHP = FAGMGGJEEDO.HPBAOJEGMHP;
		APOIEOHAFHL = FAGMGGJEEDO.APOIEOHAFHL;
		LHDILPBIHMI = FAGMGGJEEDO.LHDILPBIHMI;
		CHAHABGPKDF = FAGMGGJEEDO.CHAHABGPKDF;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		OLDLNOEGMAF = FAGMGGJEEDO.OLDLNOEGMAF;
	}

	[DebuggerNonUserCode]
	public bool Equals(DDFBCBCFPEC FAGMGGJEEDO)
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
		if (EOOIAAJDIFK != FAGMGGJEEDO.EOOIAAJDIFK)
		{
			return false;
		}
		if (CMPPNBJHLLP != FAGMGGJEEDO.CMPPNBJHLLP)
		{
			return false;
		}
		if (BPFKEFLPGAN != FAGMGGJEEDO.BPFKEFLPGAN)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (IAMAONCGONM != FAGMGGJEEDO.IAMAONCGONM)
		{
			return false;
		}
		if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!KJEMAABHGAD.Equals(FAGMGGJEEDO.KJEMAABHGAD))
		{
			return false;
		}
		if (IDKCAJBPGAD != FAGMGGJEEDO.IDKCAJBPGAD)
		{
			return false;
		}
		if (!NJDLKMCPDDP.Equals(FAGMGGJEEDO.NJDLKMCPDDP))
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (!JNEDJMPFNPA.Equals(FAGMGGJEEDO.JNEDJMPFNPA))
		{
			return false;
		}
		if (LCCCLPELFFD != FAGMGGJEEDO.LCCCLPELFFD)
		{
			return false;
		}
		if (!GKBICMGBECJ.Equals(FAGMGGJEEDO.GKBICMGBECJ))
		{
			return false;
		}
		if (JCKPCBGPAMK != FAGMGGJEEDO.JCKPCBGPAMK)
		{
			return false;
		}
		if (EGJDDMCBANP != FAGMGGJEEDO.EGJDDMCBANP)
		{
			return false;
		}
		if (MDOHJIEDHKB != FAGMGGJEEDO.MDOHJIEDHKB)
		{
			return false;
		}
		if (CEOLFKBOPAP != FAGMGGJEEDO.CEOLFKBOPAP)
		{
			return false;
		}
		if (LNGIKLPPFIJ != FAGMGGJEEDO.LNGIKLPPFIJ)
		{
			return false;
		}
		if (CDLPJDDKBNC != FAGMGGJEEDO.CDLPJDDKBNC)
		{
			return false;
		}
		if (!CGHDLLPOBCB.Equals(FAGMGGJEEDO.CGHDLLPOBCB))
		{
			return false;
		}
		if (EBIJGBFLIBJ != FAGMGGJEEDO.EBIJGBFLIBJ)
		{
			return false;
		}
		if (DGNABCOEEGB != FAGMGGJEEDO.DGNABCOEEGB)
		{
			return false;
		}
		if (EDFDBDADAGA != FAGMGGJEEDO.EDFDBDADAGA)
		{
			return false;
		}
		if (DEGIHLKPONG != FAGMGGJEEDO.DEGIHLKPONG)
		{
			return false;
		}
		if (DEFNBLEAIAI != FAGMGGJEEDO.DEFNBLEAIAI)
		{
			return false;
		}
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (IDAAGJDKFKA != FAGMGGJEEDO.IDAAGJDKFKA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DDFBCBCFPEC Clone()
	{
		return new DDFBCBCFPEC(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (EOOIAAJDIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EOOIAAJDIFK);
		}
		if (CMPPNBJHLLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPPNBJHLLP);
		}
		if (BPFKEFLPGAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPFKEFLPGAN);
		}
		if (AEMIODFJKKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEMIODFJKKJ);
		}
		if (IAMAONCGONM)
		{
			num += 2;
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGKDJOAJPGD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += KJEMAABHGAD.CalculateSize(LGBFGILPPNG);
		if (IDKCAJBPGAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDKCAJBPGAD);
		}
		num += NJDLKMCPDDP.CalculateSize(OBLINLFFAGF);
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGEBJEBPJG);
		}
		num += JNEDJMPFNPA.CalculateSize(EADLJDNOCGK);
		if (LCCCLPELFFD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LCCCLPELFFD);
		}
		num += GKBICMGBECJ.CalculateSize(GAKOPGKFBFK);
		if (JCKPCBGPAMK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JCKPCBGPAMK);
		}
		if (EGJDDMCBANP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EGJDDMCBANP);
		}
		if (MDOHJIEDHKB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MDOHJIEDHKB);
		}
		if (CEOLFKBOPAP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CEOLFKBOPAP);
		}
		if (LNGIKLPPFIJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LNGIKLPPFIJ);
		}
		if (CDLPJDDKBNC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CDLPJDDKBNC);
		}
		num += BGGFCLNJAOE.CalculateSize(IALDCAGILNE);
		if (EBIJGBFLIBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EBIJGBFLIBJ);
		}
		if (DGNABCOEEGB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DGNABCOEEGB);
		}
		if (EDFDBDADAGA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EDFDBDADAGA);
		}
		if (DEGIHLKPONG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DEGIHLKPONG);
		}
		if (DEFNBLEAIAI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DEFNBLEAIAI);
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DKBMLKJBFGP);
		}
		if (IDAAGJDKFKA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IDAAGJDKFKA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
