using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AIDEPNELMKP : FNJFJGIKAEC, IMessage<AIDEPNELMKP>, IMessage, IEquatable<AIDEPNELMKP>, IDeepCloneable<AIDEPNELMKP>
{
	private static readonly MessageParser<AIDEPNELMKP> MMNJJHHIGGP = new MessageParser<AIDEPNELMKP>(() => new AIDEPNELMKP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOJHGJDIOPE = 2;

	private uint HIPAGHDILGI;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int ACJOIOJCNFI = 8;

	private uint OHHNPFCDMGA;

	public const int MJBPDGNDJGN = 9;

	private uint HEGLOHLJPIK;

	public const int IDKHINNNOFC = 10;

	private uint JGHHBEJDMNB;

	public const int IKKPHKLMNNA = 11;

	private uint DKCAKFINMHH;

	public const int FMHKIBHLDNN = 12;

	private uint LHPEFBCIAGE;

	public const int GLFCEMFJCPI = 13;

	private static readonly FieldCodec<uint> HBOAEGHBAAK = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> PBAAHJLGMPM = new RepeatedField<uint>();

	public const int BIIJMBAJMDN = 14;

	private uint DOIMECPPBLF;

	public const int FEELHEJFHKH = 15;

	private uint IGDDKPKLJAP;

	public const int LFNAOIJGEOE = 16;

	private static readonly FieldCodec<uint> GCIODAIPNMA = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> JHNCLJLACHM = new RepeatedField<uint>();

	public const int FDNGGPGKPIA = 17;

	private static readonly FieldCodec<int> GDEFDHCHIBB = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> MCPGGCKMOLG = new RepeatedField<int>();

	public const int CJOKLNMPNHH = 18;

	private string PJHELLOOLIL = "";

	public const int KIKFNFNMGKB = 19;

	private uint JMFOEKLGFCI;

	public const int BIGMMLJIPLA = 20;

	private uint NDBBCOPMOBK;

	public const int BPAIFPCGLNK = 21;

	private string NBPEFFFDPEH = "";

	public const int OECBKGFCMNL = 22;

	private uint EAIJPMMMIIJ;

	public const int PIKGDBDMPMI = 23;

	private uint ALHENEEEMAH;

	public const int NOPLGBGCKIM = 24;

	private static readonly FieldCodec<uint> CNFOBFIDFDD = FieldCodec.ForUInt32(194u);

	private readonly RepeatedField<uint> JDPLAOEDFLN = new RepeatedField<uint>();

	public const int NEKDIMAFGMP = 25;

	private uint BPLHLAGGECD;

	public const int KOCFBJBMIAI = 26;

	private uint IHILKJGILJG;

	public const int FDKHCNAECLH = 27;

	private uint BAKFONCODMD;

	public const int PNCLOCJJAFO = 28;

	private uint ICJEGIAOGIG;

	public const int PAFEEIDJNED = 29;

	private uint CEPKFFMOHAF;

	public const int DNEAAIEIINH = 30;

	private uint HFFENMNLABK;

	[DebuggerNonUserCode]
	public static MessageParser<AIDEPNELMKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSkillConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PLAOHFKOBNC
	{
		get
		{
			return HIPAGHDILGI;
		}
		set
		{
			HIPAGHDILGI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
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
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEKCCEFCBCF
	{
		get
		{
			return JGHHBEJDMNB;
		}
		set
		{
			JGHHBEJDMNB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKDKFCJCKIP
	{
		get
		{
			return DKCAKFINMHH;
		}
		set
		{
			DKCAKFINMHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJAKOLKMOOF
	{
		get
		{
			return LHPEFBCIAGE;
		}
		set
		{
			LHPEFBCIAGE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DPCKKCPDBAG => PBAAHJLGMPM;

	[DebuggerNonUserCode]
	public uint LPGGNMJKPAO
	{
		get
		{
			return DOIMECPPBLF;
		}
		set
		{
			DOIMECPPBLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LLECMFHGPAB
	{
		get
		{
			return IGDDKPKLJAP;
		}
		set
		{
			IGDDKPKLJAP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NPMAGODAFED => JHNCLJLACHM;

	[DebuggerNonUserCode]
	public RepeatedField<int> JHFGDMDEDDO => MCPGGCKMOLG;

	[DebuggerNonUserCode]
	public string LIMIAENPJNA
	{
		get
		{
			return PJHELLOOLIL;
		}
		set
		{
			PJHELLOOLIL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAHNPCMNPGP
	{
		get
		{
			return NDBBCOPMOBK;
		}
		set
		{
			NDBBCOPMOBK = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMJHCLECJOJ
	{
		get
		{
			return NBPEFFFDPEH;
		}
		set
		{
			NBPEFFFDPEH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OJPILHMLMLF
	{
		get
		{
			return EAIJPMMMIIJ;
		}
		set
		{
			EAIJPMMMIIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHFPODDKFAC
	{
		get
		{
			return ALHENEEEMAH;
		}
		set
		{
			ALHENEEEMAH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LFJOCGPJECH => JDPLAOEDFLN;

	[DebuggerNonUserCode]
	public uint PHEILJJODJA
	{
		get
		{
			return BPLHLAGGECD;
		}
		set
		{
			BPLHLAGGECD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GHNPBBKGNFF
	{
		get
		{
			return IHILKJGILJG;
		}
		set
		{
			IHILKJGILJG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIFADFPCECF
	{
		get
		{
			return BAKFONCODMD;
		}
		set
		{
			BAKFONCODMD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KIPEOMFCBOP
	{
		get
		{
			return ICJEGIAOGIG;
		}
		set
		{
			ICJEGIAOGIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGHDAJOBJHP
	{
		get
		{
			return CEPKFFMOHAF;
		}
		set
		{
			CEPKFFMOHAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LMEBJIGMGJH
	{
		get
		{
			return HFFENMNLABK;
		}
		set
		{
			HFFENMNLABK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HEOMBCLODDG => PLAOHFKOBNC;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public uint DJDIEELCCBG => CEHCLFNIAGB;

	public uint MLENPPAABHL => MEKCCEFCBCF;

	public uint GMBNJEDFJDC => EKDKFCJCKIP;

	public uint IKFLDCFLDDP => GJAKOLKMOOF;

	public RepeatedField<uint> HNGKLIKDLNK => DPCKKCPDBAG;

	public uint MJFDHLHKEGI => LPGGNMJKPAO;

	public uint PMKMILMMOMK => LLECMFHGPAB;

	public RepeatedField<uint> CAKKDCGAPOG => NPMAGODAFED;

	public RepeatedField<int> EHDADJBOCCK => JHFGDMDEDDO;

	public string KIIOFBGKMPB => LIMIAENPJNA;

	public uint HKPFCJPBJHF => DFIBHFFIEDF;

	public uint IIJJHCKCCOL => MAHNPCMNPGP;

	public string CPPNONBNFGD => AMJHCLECJOJ;

	public uint LHONLGLADFD => OJPILHMLMLF;

	public uint FKKCMNECPOM => DHFPODDKFAC;

	public RepeatedField<uint> ILHLMKPPLNA => LFJOCGPJECH;

	public uint EOBLJFLGHID => PHEILJJODJA;

	public uint NEABPMHAOLG => GHNPBBKGNFF;

	public uint JEJDCLJJKHC => LIFADFPCECF;

	public uint COLHNMDMKLP => KIPEOMFCBOP;

	public uint GNKENGDMLFL => KGHDAJOBJHP;

	public uint PPCCBKDAAMG => LMEBJIGMGJH;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIDEPNELMKP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PLAOHFKOBNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLAOHFKOBNC);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		if (CEHCLFNIAGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEHCLFNIAGB);
		}
		if (MEKCCEFCBCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEKCCEFCBCF);
		}
		if (EKDKFCJCKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKDKFCJCKIP);
		}
		if (GJAKOLKMOOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJAKOLKMOOF);
		}
		num += PBAAHJLGMPM.CalculateSize(HBOAEGHBAAK);
		if (LPGGNMJKPAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPGGNMJKPAO);
		}
		if (LLECMFHGPAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLECMFHGPAB);
		}
		num += JHNCLJLACHM.CalculateSize(GCIODAIPNMA);
		num += MCPGGCKMOLG.CalculateSize(GDEFDHCHIBB);
		if (LIMIAENPJNA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LIMIAENPJNA);
		}
		if (DFIBHFFIEDF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DFIBHFFIEDF);
		}
		if (MAHNPCMNPGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MAHNPCMNPGP);
		}
		if (AMJHCLECJOJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AMJHCLECJOJ);
		}
		if (OJPILHMLMLF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OJPILHMLMLF);
		}
		if (DHFPODDKFAC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DHFPODDKFAC);
		}
		num += JDPLAOEDFLN.CalculateSize(CNFOBFIDFDD);
		if (PHEILJJODJA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PHEILJJODJA);
		}
		if (GHNPBBKGNFF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GHNPBBKGNFF);
		}
		if (LIFADFPCECF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LIFADFPCECF);
		}
		if (KIPEOMFCBOP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KIPEOMFCBOP);
		}
		if (KGHDAJOBJHP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KGHDAJOBJHP);
		}
		if (LMEBJIGMGJH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LMEBJIGMGJH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AIDEPNELMKP(AIDEPNELMKP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HIPAGHDILGI = FAGMGGJEEDO.HIPAGHDILGI;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
		JGHHBEJDMNB = FAGMGGJEEDO.JGHHBEJDMNB;
		DKCAKFINMHH = FAGMGGJEEDO.DKCAKFINMHH;
		LHPEFBCIAGE = FAGMGGJEEDO.LHPEFBCIAGE;
		PBAAHJLGMPM = FAGMGGJEEDO.PBAAHJLGMPM.Clone();
		DOIMECPPBLF = FAGMGGJEEDO.DOIMECPPBLF;
		IGDDKPKLJAP = FAGMGGJEEDO.IGDDKPKLJAP;
		JHNCLJLACHM = FAGMGGJEEDO.JHNCLJLACHM.Clone();
		MCPGGCKMOLG = FAGMGGJEEDO.MCPGGCKMOLG.Clone();
		PJHELLOOLIL = FAGMGGJEEDO.PJHELLOOLIL;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		NDBBCOPMOBK = FAGMGGJEEDO.NDBBCOPMOBK;
		NBPEFFFDPEH = FAGMGGJEEDO.NBPEFFFDPEH;
		EAIJPMMMIIJ = FAGMGGJEEDO.EAIJPMMMIIJ;
		ALHENEEEMAH = FAGMGGJEEDO.ALHENEEEMAH;
		JDPLAOEDFLN = FAGMGGJEEDO.JDPLAOEDFLN.Clone();
		BPLHLAGGECD = FAGMGGJEEDO.BPLHLAGGECD;
		IHILKJGILJG = FAGMGGJEEDO.IHILKJGILJG;
		BAKFONCODMD = FAGMGGJEEDO.BAKFONCODMD;
		ICJEGIAOGIG = FAGMGGJEEDO.ICJEGIAOGIG;
		CEPKFFMOHAF = FAGMGGJEEDO.CEPKFFMOHAF;
		HFFENMNLABK = FAGMGGJEEDO.HFFENMNLABK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PLAOHFKOBNC != 0)
		{
			num ^= PLAOHFKOBNC.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (CEHCLFNIAGB != 0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		if (MEKCCEFCBCF != 0)
		{
			num ^= MEKCCEFCBCF.GetHashCode();
		}
		if (EKDKFCJCKIP != 0)
		{
			num ^= EKDKFCJCKIP.GetHashCode();
		}
		if (GJAKOLKMOOF != 0)
		{
			num ^= GJAKOLKMOOF.GetHashCode();
		}
		num ^= PBAAHJLGMPM.GetHashCode();
		if (LPGGNMJKPAO != 0)
		{
			num ^= LPGGNMJKPAO.GetHashCode();
		}
		if (LLECMFHGPAB != 0)
		{
			num ^= LLECMFHGPAB.GetHashCode();
		}
		num ^= JHNCLJLACHM.GetHashCode();
		num ^= MCPGGCKMOLG.GetHashCode();
		if (LIMIAENPJNA.Length != 0)
		{
			num ^= LIMIAENPJNA.GetHashCode();
		}
		if (DFIBHFFIEDF != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		if (MAHNPCMNPGP != 0)
		{
			num ^= MAHNPCMNPGP.GetHashCode();
		}
		if (AMJHCLECJOJ.Length != 0)
		{
			num ^= AMJHCLECJOJ.GetHashCode();
		}
		if (OJPILHMLMLF != 0)
		{
			num ^= OJPILHMLMLF.GetHashCode();
		}
		if (DHFPODDKFAC != 0)
		{
			num ^= DHFPODDKFAC.GetHashCode();
		}
		num ^= JDPLAOEDFLN.GetHashCode();
		if (PHEILJJODJA != 0)
		{
			num ^= PHEILJJODJA.GetHashCode();
		}
		if (GHNPBBKGNFF != 0)
		{
			num ^= GHNPBBKGNFF.GetHashCode();
		}
		if (LIFADFPCECF != 0)
		{
			num ^= LIFADFPCECF.GetHashCode();
		}
		if (KIPEOMFCBOP != 0)
		{
			num ^= KIPEOMFCBOP.GetHashCode();
		}
		if (KGHDAJOBJHP != 0)
		{
			num ^= KGHDAJOBJHP.GetHashCode();
		}
		if (LMEBJIGMGJH != 0)
		{
			num ^= LMEBJIGMGJH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AIDEPNELMKP Clone()
	{
		return new AIDEPNELMKP(this);
	}

	[DebuggerNonUserCode]
	public AIDEPNELMKP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AIDEPNELMKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PLAOHFKOBNC != 0)
		{
			PLAOHFKOBNC = FAGMGGJEEDO.PLAOHFKOBNC;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.JINKPHMFNAN != 0)
		{
			JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
		}
		if (FAGMGGJEEDO.CEHCLFNIAGB != 0)
		{
			CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
		}
		if (FAGMGGJEEDO.MEKCCEFCBCF != 0)
		{
			MEKCCEFCBCF = FAGMGGJEEDO.MEKCCEFCBCF;
		}
		if (FAGMGGJEEDO.EKDKFCJCKIP != 0)
		{
			EKDKFCJCKIP = FAGMGGJEEDO.EKDKFCJCKIP;
		}
		if (FAGMGGJEEDO.GJAKOLKMOOF != 0)
		{
			GJAKOLKMOOF = FAGMGGJEEDO.GJAKOLKMOOF;
		}
		PBAAHJLGMPM.Add(FAGMGGJEEDO.PBAAHJLGMPM);
		if (FAGMGGJEEDO.LPGGNMJKPAO != 0)
		{
			LPGGNMJKPAO = FAGMGGJEEDO.LPGGNMJKPAO;
		}
		if (FAGMGGJEEDO.LLECMFHGPAB != 0)
		{
			LLECMFHGPAB = FAGMGGJEEDO.LLECMFHGPAB;
		}
		JHNCLJLACHM.Add(FAGMGGJEEDO.JHNCLJLACHM);
		MCPGGCKMOLG.Add(FAGMGGJEEDO.MCPGGCKMOLG);
		if (FAGMGGJEEDO.LIMIAENPJNA.Length != 0)
		{
			LIMIAENPJNA = FAGMGGJEEDO.LIMIAENPJNA;
		}
		if (FAGMGGJEEDO.DFIBHFFIEDF != 0)
		{
			DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
		}
		if (FAGMGGJEEDO.MAHNPCMNPGP != 0)
		{
			MAHNPCMNPGP = FAGMGGJEEDO.MAHNPCMNPGP;
		}
		if (FAGMGGJEEDO.AMJHCLECJOJ.Length != 0)
		{
			AMJHCLECJOJ = FAGMGGJEEDO.AMJHCLECJOJ;
		}
		if (FAGMGGJEEDO.OJPILHMLMLF != 0)
		{
			OJPILHMLMLF = FAGMGGJEEDO.OJPILHMLMLF;
		}
		if (FAGMGGJEEDO.DHFPODDKFAC != 0)
		{
			DHFPODDKFAC = FAGMGGJEEDO.DHFPODDKFAC;
		}
		JDPLAOEDFLN.Add(FAGMGGJEEDO.JDPLAOEDFLN);
		if (FAGMGGJEEDO.PHEILJJODJA != 0)
		{
			PHEILJJODJA = FAGMGGJEEDO.PHEILJJODJA;
		}
		if (FAGMGGJEEDO.GHNPBBKGNFF != 0)
		{
			GHNPBBKGNFF = FAGMGGJEEDO.GHNPBBKGNFF;
		}
		if (FAGMGGJEEDO.LIFADFPCECF != 0)
		{
			LIFADFPCECF = FAGMGGJEEDO.LIFADFPCECF;
		}
		if (FAGMGGJEEDO.KIPEOMFCBOP != 0)
		{
			KIPEOMFCBOP = FAGMGGJEEDO.KIPEOMFCBOP;
		}
		if (FAGMGGJEEDO.KGHDAJOBJHP != 0)
		{
			KGHDAJOBJHP = FAGMGGJEEDO.KGHDAJOBJHP;
		}
		if (FAGMGGJEEDO.LMEBJIGMGJH != 0)
		{
			LMEBJIGMGJH = FAGMGGJEEDO.LMEBJIGMGJH;
		}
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
			case 16u:
				PLAOHFKOBNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MEKCCEFCBCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				EKDKFCJCKIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				GJAKOLKMOOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				PBAAHJLGMPM.AddEntriesFrom(NJLELAOLJLP, HBOAEGHBAAK);
				break;
			case 112u:
				LPGGNMJKPAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				LLECMFHGPAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
			case 130u:
				JHNCLJLACHM.AddEntriesFrom(NJLELAOLJLP, GCIODAIPNMA);
				break;
			case 136u:
			case 138u:
				MCPGGCKMOLG.AddEntriesFrom(NJLELAOLJLP, GDEFDHCHIBB);
				break;
			case 146u:
				LIMIAENPJNA = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				MAHNPCMNPGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
				AMJHCLECJOJ = NJLELAOLJLP.ReadString();
				break;
			case 176u:
				OJPILHMLMLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				DHFPODDKFAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
			case 194u:
				JDPLAOEDFLN.AddEntriesFrom(NJLELAOLJLP, CNFOBFIDFDD);
				break;
			case 200u:
				PHEILJJODJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				GHNPBBKGNFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				LIFADFPCECF = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				KIPEOMFCBOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				KGHDAJOBJHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				LMEBJIGMGJH = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (PLAOHFKOBNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLAOHFKOBNC);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		if (CEHCLFNIAGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CEHCLFNIAGB);
		}
		if (MEKCCEFCBCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MEKCCEFCBCF);
		}
		if (EKDKFCJCKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(EKDKFCJCKIP);
		}
		if (GJAKOLKMOOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GJAKOLKMOOF);
		}
		PBAAHJLGMPM.WriteTo(PIDKCNDGKEF, HBOAEGHBAAK);
		if (LPGGNMJKPAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LPGGNMJKPAO);
		}
		if (LLECMFHGPAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(LLECMFHGPAB);
		}
		JHNCLJLACHM.WriteTo(PIDKCNDGKEF, GCIODAIPNMA);
		MCPGGCKMOLG.WriteTo(PIDKCNDGKEF, GDEFDHCHIBB);
		if (LIMIAENPJNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(LIMIAENPJNA);
		}
		if (DFIBHFFIEDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(DFIBHFFIEDF);
		}
		if (MAHNPCMNPGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(MAHNPCMNPGP);
		}
		if (AMJHCLECJOJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(AMJHCLECJOJ);
		}
		if (OJPILHMLMLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(OJPILHMLMLF);
		}
		if (DHFPODDKFAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(DHFPODDKFAC);
		}
		JDPLAOEDFLN.WriteTo(PIDKCNDGKEF, CNFOBFIDFDD);
		if (PHEILJJODJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(PHEILJJODJA);
		}
		if (GHNPBBKGNFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(GHNPBBKGNFF);
		}
		if (LIFADFPCECF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(LIFADFPCECF);
		}
		if (KIPEOMFCBOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(KIPEOMFCBOP);
		}
		if (KGHDAJOBJHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(KGHDAJOBJHP);
		}
		if (LMEBJIGMGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(LMEBJIGMGJH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AIDEPNELMKP FAGMGGJEEDO)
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
		if (PLAOHFKOBNC != FAGMGGJEEDO.PLAOHFKOBNC)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		if (MEKCCEFCBCF != FAGMGGJEEDO.MEKCCEFCBCF)
		{
			return false;
		}
		if (EKDKFCJCKIP != FAGMGGJEEDO.EKDKFCJCKIP)
		{
			return false;
		}
		if (GJAKOLKMOOF != FAGMGGJEEDO.GJAKOLKMOOF)
		{
			return false;
		}
		if (!PBAAHJLGMPM.Equals(FAGMGGJEEDO.PBAAHJLGMPM))
		{
			return false;
		}
		if (LPGGNMJKPAO != FAGMGGJEEDO.LPGGNMJKPAO)
		{
			return false;
		}
		if (LLECMFHGPAB != FAGMGGJEEDO.LLECMFHGPAB)
		{
			return false;
		}
		if (!JHNCLJLACHM.Equals(FAGMGGJEEDO.JHNCLJLACHM))
		{
			return false;
		}
		if (!MCPGGCKMOLG.Equals(FAGMGGJEEDO.MCPGGCKMOLG))
		{
			return false;
		}
		if (LIMIAENPJNA != FAGMGGJEEDO.LIMIAENPJNA)
		{
			return false;
		}
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (MAHNPCMNPGP != FAGMGGJEEDO.MAHNPCMNPGP)
		{
			return false;
		}
		if (AMJHCLECJOJ != FAGMGGJEEDO.AMJHCLECJOJ)
		{
			return false;
		}
		if (OJPILHMLMLF != FAGMGGJEEDO.OJPILHMLMLF)
		{
			return false;
		}
		if (DHFPODDKFAC != FAGMGGJEEDO.DHFPODDKFAC)
		{
			return false;
		}
		if (!JDPLAOEDFLN.Equals(FAGMGGJEEDO.JDPLAOEDFLN))
		{
			return false;
		}
		if (PHEILJJODJA != FAGMGGJEEDO.PHEILJJODJA)
		{
			return false;
		}
		if (GHNPBBKGNFF != FAGMGGJEEDO.GHNPBBKGNFF)
		{
			return false;
		}
		if (LIFADFPCECF != FAGMGGJEEDO.LIFADFPCECF)
		{
			return false;
		}
		if (KIPEOMFCBOP != FAGMGGJEEDO.KIPEOMFCBOP)
		{
			return false;
		}
		if (KGHDAJOBJHP != FAGMGGJEEDO.KGHDAJOBJHP)
		{
			return false;
		}
		if (LMEBJIGMGJH != FAGMGGJEEDO.LMEBJIGMGJH)
		{
			return false;
		}
		return true;
	}
}
