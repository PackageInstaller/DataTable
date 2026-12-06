using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class CNIHEGJDDHA : FNJFJGIKAEC, IMessage<CNIHEGJDDHA>, IMessage, IEquatable<CNIHEGJDDHA>, IDeepCloneable<CNIHEGJDDHA>, OCKHJIPBLAO
{
	private static readonly MessageParser<CNIHEGJDDHA> MMNJJHHIGGP = new MessageParser<CNIHEGJDDHA>(() => new CNIHEGJDDHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCOGDPOFJIB = 2;

	private uint OOJLOAJKAPJ;

	public const int KIMGIBOPKNH = 3;

	private uint IAFEAACLHCK;

	public const int LKMFBFFEDAK = 4;

	private uint JIBLHLBHOCC;

	public const int HENJAFOHCIP = 5;

	private static readonly FieldCodec<uint> MPNHAPPMKPP = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> ONFJNAEINCD = new RepeatedField<uint>();

	public const int GHNLIAKHGBK = 6;

	private static readonly FieldCodec<uint> DLGBCKDOBEH = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JHMOHIAAFDO = new RepeatedField<uint>();

	public const int NCINFPFKICI = 7;

	private string JIOBJNKOKNA = "";

	public const int GGOECJMOCLC = 8;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 9;

	private string IJLNFFBALJC = "";

	public const int IHILEHLCADF = 10;

	private JPKBLHJDOAI AALNFNGBMLP;

	public const int MBKDANLEPDK = 11;

	private uint GCMIOPOCHGH;

	public const int BKPHLGDFPCH = 12;

	private uint MJJOHABAGBH;

	public const int LPGKGEFGMPK = 13;

	private uint PBCJDKJAKAI;

	public const int GCAMKFELENB = 14;

	private string PPCOPGONCJP = "";

	public const int GJEJFAEOCFC = 15;

	private uint ANNHOJBMHIE;

	public const int DJMFONNHDNM = 16;

	private uint HIHCEMPMIFM;

	public const int MFPBABNPGAC = 17;

	private bool CFKCNAMKAEP;

	public const int JOHHCNKBCLB = 18;

	private uint IKILIAOBDMD;

	public const int PCEOMEMGBFI = 19;

	private string EDBICNOCBMC = "";

	public const int CAPHDJOGNOL = 20;

	private uint IAEBHEDPMEB;

	public const int EJDEOFJDNDJ = 21;

	private static readonly FieldCodec<string> EJMNKPKIEOO = FieldCodec.ForString(170u);

	private readonly RepeatedField<string> MMMLMEPAILI = new RepeatedField<string>();

	public const int KONDHILFDJG = 22;

	private uint EIHLJDOPNHK;

	public const int JFMJACOKELO = 23;

	private bool ANIKNCFGPEB;

	public const int ALJGFOAELGK = 24;

	private int GDLABMCPOBJ;

	public Vector2 GKMELDANOLP;

	[DebuggerNonUserCode]
	public static MessageParser<CNIHEGJDDHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKHBJHLEMNL
	{
		get
		{
			return IAFEAACLHCK;
		}
		set
		{
			IAFEAACLHCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FAKLGFMHKMI => ONFJNAEINCD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ICANGPPIFMF => JHMOHIAAFDO;

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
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
	public JPKBLHJDOAI FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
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
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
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
	public string MOBOMJOGPIK
	{
		get
		{
			return PPCOPGONCJP;
		}
		set
		{
			PPCOPGONCJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OGCNGGFPIIO
	{
		get
		{
			return ANNHOJBMHIE;
		}
		set
		{
			ANNHOJBMHIE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCOPGGAFGHL
	{
		get
		{
			return HIHCEMPMIFM;
		}
		set
		{
			HIHCEMPMIFM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LOGNNNBCDAH
	{
		get
		{
			return CFKCNAMKAEP;
		}
		set
		{
			CFKCNAMKAEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ECPMOEHFLGF
	{
		get
		{
			return IKILIAOBDMD;
		}
		set
		{
			IKILIAOBDMD = value;
		}
	}

	[DebuggerNonUserCode]
	public string DHFGHBJBBDI
	{
		get
		{
			return EDBICNOCBMC;
		}
		set
		{
			EDBICNOCBMC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PKCIBOMEANH
	{
		get
		{
			return IAEBHEDPMEB;
		}
		set
		{
			IAEBHEDPMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> JJICOKJBJAL => MMMLMEPAILI;

	[DebuggerNonUserCode]
	public uint ENHLFJLKNML
	{
		get
		{
			return EIHLJDOPNHK;
		}
		set
		{
			EIHLJDOPNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool INHNDJIHLMB
	{
		get
		{
			return ANIKNCFGPEB;
		}
		set
		{
			ANIKNCFGPEB = value;
		}
	}

	[DebuggerNonUserCode]
	public int LKCKKGABPKD
	{
		get
		{
			return GDLABMCPOBJ;
		}
		set
		{
			GDLABMCPOBJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DDEBGGPJONC => KOIMMNKCGEE;

	public uint MGKMNPILIHJ => EKHBJHLEMNL;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public RepeatedField<uint> FHGHOBHELNK => FAKLGFMHKMI;

	public RepeatedField<uint> FJMIGGHJDHN => ICANGPPIFMF;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI CLPIBAHMDDP => FKDGELDHGHP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public uint AHBDNJBNMKM => DKBMLKJBFGP;

	public string FGKOBABLIJG => MOBOMJOGPIK;

	public uint IEMMBILBLIH => OGCNGGFPIIO;

	public uint ABJHPHDOJHB => MCOPGGAFGHL;

	public bool HJHNKAMINNI => LOGNNNBCDAH;

	public uint JAOFDLKHIMD => ECPMOEHFLGF;

	public string LPJGALKPCOI => DHFGHBJBBDI;

	public uint GMKPBCPJMOO => PKCIBOMEANH;

	public RepeatedField<string> DHNCADBJOAK => JJICOKJBJAL;

	public uint HBLNPFHKONK => ENHLFJLKNML;

	public bool FDDKBFOHPED => INHNDJIHLMB;

	public int DALGPDHCJCF => LKCKKGABPKD;

	public string GIJKEOCDPIN
	{
		get
		{
			if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(MOLMKCBPIAH)))
			{
				return JPKBLHJDOAI.MEKONCAOKFG(MOLMKCBPIAH);
			}
			return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(GICFPAGICGE)?.FKDGELDHGHP;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CNIHEGJDDHA FAGMGGJEEDO)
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
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (EKHBJHLEMNL != FAGMGGJEEDO.EKHBJHLEMNL)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!ONFJNAEINCD.Equals(FAGMGGJEEDO.ONFJNAEINCD))
		{
			return false;
		}
		if (!JHMOHIAAFDO.Equals(FAGMGGJEEDO.JHMOHIAAFDO))
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(FKDGELDHGHP, FAGMGGJEEDO.FKDGELDHGHP))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (MOBOMJOGPIK != FAGMGGJEEDO.MOBOMJOGPIK)
		{
			return false;
		}
		if (OGCNGGFPIIO != FAGMGGJEEDO.OGCNGGFPIIO)
		{
			return false;
		}
		if (MCOPGGAFGHL != FAGMGGJEEDO.MCOPGGAFGHL)
		{
			return false;
		}
		if (LOGNNNBCDAH != FAGMGGJEEDO.LOGNNNBCDAH)
		{
			return false;
		}
		if (ECPMOEHFLGF != FAGMGGJEEDO.ECPMOEHFLGF)
		{
			return false;
		}
		if (DHFGHBJBBDI != FAGMGGJEEDO.DHFGHBJBBDI)
		{
			return false;
		}
		if (PKCIBOMEANH != FAGMGGJEEDO.PKCIBOMEANH)
		{
			return false;
		}
		if (!MMMLMEPAILI.Equals(FAGMGGJEEDO.MMMLMEPAILI))
		{
			return false;
		}
		if (ENHLFJLKNML != FAGMGGJEEDO.ENHLFJLKNML)
		{
			return false;
		}
		if (INHNDJIHLMB != FAGMGGJEEDO.INHNDJIHLMB)
		{
			return false;
		}
		if (LKCKKGABPKD != FAGMGGJEEDO.LKCKKGABPKD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNIHEGJDDHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
		{
			KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
		}
		if (FAGMGGJEEDO.EKHBJHLEMNL != 0)
		{
			EKHBJHLEMNL = FAGMGGJEEDO.EKHBJHLEMNL;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		ONFJNAEINCD.Add(FAGMGGJEEDO.ONFJNAEINCD);
		JHMOHIAAFDO.Add(FAGMGGJEEDO.JHMOHIAAFDO);
		if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
		{
			BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.AALNFNGBMLP != null)
		{
			if (AALNFNGBMLP == null)
			{
				AALNFNGBMLP = new JPKBLHJDOAI();
			}
			FKDGELDHGHP.MergeFrom(FAGMGGJEEDO.FKDGELDHGHP);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
		if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
		{
			DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
		}
		if (FAGMGGJEEDO.MOBOMJOGPIK.Length != 0)
		{
			MOBOMJOGPIK = FAGMGGJEEDO.MOBOMJOGPIK;
		}
		if (FAGMGGJEEDO.OGCNGGFPIIO != 0)
		{
			OGCNGGFPIIO = FAGMGGJEEDO.OGCNGGFPIIO;
		}
		if (FAGMGGJEEDO.MCOPGGAFGHL != 0)
		{
			MCOPGGAFGHL = FAGMGGJEEDO.MCOPGGAFGHL;
		}
		if (FAGMGGJEEDO.LOGNNNBCDAH)
		{
			LOGNNNBCDAH = FAGMGGJEEDO.LOGNNNBCDAH;
		}
		if (FAGMGGJEEDO.ECPMOEHFLGF != 0)
		{
			ECPMOEHFLGF = FAGMGGJEEDO.ECPMOEHFLGF;
		}
		if (FAGMGGJEEDO.DHFGHBJBBDI.Length != 0)
		{
			DHFGHBJBBDI = FAGMGGJEEDO.DHFGHBJBBDI;
		}
		if (FAGMGGJEEDO.PKCIBOMEANH != 0)
		{
			PKCIBOMEANH = FAGMGGJEEDO.PKCIBOMEANH;
		}
		MMMLMEPAILI.Add(FAGMGGJEEDO.MMMLMEPAILI);
		if (FAGMGGJEEDO.ENHLFJLKNML != 0)
		{
			ENHLFJLKNML = FAGMGGJEEDO.ENHLFJLKNML;
		}
		if (FAGMGGJEEDO.INHNDJIHLMB)
		{
			INHNDJIHLMB = FAGMGGJEEDO.INHNDJIHLMB;
		}
		if (FAGMGGJEEDO.LKCKKGABPKD != 0)
		{
			LKCKKGABPKD = FAGMGGJEEDO.LKCKKGABPKD;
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
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (EKHBJHLEMNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EKHBJHLEMNL);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		ONFJNAEINCD.WriteTo(PIDKCNDGKEF, MPNHAPPMKPP);
		JHMOHIAAFDO.WriteTo(PIDKCNDGKEF, DLGBCKDOBEH);
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (AALNFNGBMLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(FKDGELDHGHP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(DKBMLKJBFGP);
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(MOBOMJOGPIK);
		}
		if (OGCNGGFPIIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(OGCNGGFPIIO);
		}
		if (MCOPGGAFGHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(MCOPGGAFGHL);
		}
		if (LOGNNNBCDAH)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(LOGNNNBCDAH);
		}
		if (ECPMOEHFLGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(ECPMOEHFLGF);
		}
		if (DHFGHBJBBDI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(DHFGHBJBBDI);
		}
		if (PKCIBOMEANH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(PKCIBOMEANH);
		}
		MMMLMEPAILI.WriteTo(PIDKCNDGKEF, EJMNKPKIEOO);
		if (ENHLFJLKNML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(ENHLFJLKNML);
		}
		if (INHNDJIHLMB)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteBool(INHNDJIHLMB);
		}
		if (LKCKKGABPKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteInt32(LKCKKGABPKD);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EKHBJHLEMNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				ONFJNAEINCD.AddEntriesFrom(NJLELAOLJLP, MPNHAPPMKPP);
				break;
			case 48u:
			case 50u:
				JHMOHIAAFDO.AddEntriesFrom(NJLELAOLJLP, DLGBCKDOBEH);
				break;
			case 58u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 74u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (AALNFNGBMLP == null)
				{
					AALNFNGBMLP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AALNFNGBMLP);
				break;
			case 88u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				DKBMLKJBFGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				MOBOMJOGPIK = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				OGCNGGFPIIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				MCOPGGAFGHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				LOGNNNBCDAH = NJLELAOLJLP.ReadBool();
				break;
			case 144u:
				ECPMOEHFLGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				DHFGHBJBBDI = NJLELAOLJLP.ReadString();
				break;
			case 160u:
				PKCIBOMEANH = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
				MMMLMEPAILI.AddEntriesFrom(NJLELAOLJLP, EJMNKPKIEOO);
				break;
			case 176u:
				ENHLFJLKNML = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				INHNDJIHLMB = NJLELAOLJLP.ReadBool();
				break;
			case 192u:
				LKCKKGABPKD = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CNIHEGJDDHA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNIHEGJDDHA);
	}

	public void Init()
	{
		GKMELDANOLP = CICBDNJLIBA.BIBGCPJCHAE(OPADFCOKLIM);
	}

	[DebuggerNonUserCode]
	public CNIHEGJDDHA(CNIHEGJDDHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		IAFEAACLHCK = FAGMGGJEEDO.IAFEAACLHCK;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		ONFJNAEINCD = FAGMGGJEEDO.ONFJNAEINCD.Clone();
		JHMOHIAAFDO = FAGMGGJEEDO.JHMOHIAAFDO.Clone();
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		FKDGELDHGHP = ((FAGMGGJEEDO.AALNFNGBMLP != null) ? FAGMGGJEEDO.FKDGELDHGHP.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		PPCOPGONCJP = FAGMGGJEEDO.PPCOPGONCJP;
		ANNHOJBMHIE = FAGMGGJEEDO.ANNHOJBMHIE;
		HIHCEMPMIFM = FAGMGGJEEDO.HIHCEMPMIFM;
		CFKCNAMKAEP = FAGMGGJEEDO.CFKCNAMKAEP;
		IKILIAOBDMD = FAGMGGJEEDO.IKILIAOBDMD;
		EDBICNOCBMC = FAGMGGJEEDO.EDBICNOCBMC;
		IAEBHEDPMEB = FAGMGGJEEDO.IAEBHEDPMEB;
		MMMLMEPAILI = FAGMGGJEEDO.MMMLMEPAILI.Clone();
		EIHLJDOPNHK = FAGMGGJEEDO.EIHLJDOPNHK;
		ANIKNCFGPEB = FAGMGGJEEDO.ANIKNCFGPEB;
		GDLABMCPOBJ = FAGMGGJEEDO.GDLABMCPOBJ;
	}

	[DebuggerNonUserCode]
	public CNIHEGJDDHA Clone()
	{
		return new CNIHEGJDDHA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (EKHBJHLEMNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKHBJHLEMNL);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += ONFJNAEINCD.CalculateSize(MPNHAPPMKPP);
		num += JHMOHIAAFDO.CalculateSize(DLGBCKDOBEH);
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (AALNFNGBMLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKDGELDHGHP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKBMLKJBFGP);
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOBOMJOGPIK);
		}
		if (OGCNGGFPIIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGCNGGFPIIO);
		}
		if (MCOPGGAFGHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MCOPGGAFGHL);
		}
		if (LOGNNNBCDAH)
		{
			num += 3;
		}
		if (ECPMOEHFLGF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ECPMOEHFLGF);
		}
		if (DHFGHBJBBDI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DHFGHBJBBDI);
		}
		if (PKCIBOMEANH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PKCIBOMEANH);
		}
		num += MMMLMEPAILI.CalculateSize(EJMNKPKIEOO);
		if (ENHLFJLKNML != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ENHLFJLKNML);
		}
		if (INHNDJIHLMB)
		{
			num += 3;
		}
		if (LKCKKGABPKD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LKCKKGABPKD);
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
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (EKHBJHLEMNL != 0)
		{
			num ^= EKHBJHLEMNL.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= ONFJNAEINCD.GetHashCode();
		num ^= JHMOHIAAFDO.GetHashCode();
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (AALNFNGBMLP != null)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			num ^= MOBOMJOGPIK.GetHashCode();
		}
		if (OGCNGGFPIIO != 0)
		{
			num ^= OGCNGGFPIIO.GetHashCode();
		}
		if (MCOPGGAFGHL != 0)
		{
			num ^= MCOPGGAFGHL.GetHashCode();
		}
		if (LOGNNNBCDAH)
		{
			num ^= LOGNNNBCDAH.GetHashCode();
		}
		if (ECPMOEHFLGF != 0)
		{
			num ^= ECPMOEHFLGF.GetHashCode();
		}
		if (DHFGHBJBBDI.Length != 0)
		{
			num ^= DHFGHBJBBDI.GetHashCode();
		}
		if (PKCIBOMEANH != 0)
		{
			num ^= PKCIBOMEANH.GetHashCode();
		}
		num ^= MMMLMEPAILI.GetHashCode();
		if (ENHLFJLKNML != 0)
		{
			num ^= ENHLFJLKNML.GetHashCode();
		}
		if (INHNDJIHLMB)
		{
			num ^= INHNDJIHLMB.GetHashCode();
		}
		if (LKCKKGABPKD != 0)
		{
			num ^= LKCKKGABPKD.GetHashCode();
		}
		return num;
	}
}
