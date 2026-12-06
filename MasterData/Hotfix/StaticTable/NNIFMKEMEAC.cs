using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNIFMKEMEAC : FNJFJGIKAEC, IMessage<NNIFMKEMEAC>, IMessage, IEquatable<NNIFMKEMEAC>, IDeepCloneable<NNIFMKEMEAC>
{
	private static readonly MessageParser<NNIFMKEMEAC> MMNJJHHIGGP = new MessageParser<NNIFMKEMEAC>(() => new NNIFMKEMEAC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NDKIBDCNJAI = 2;

	private uint PLJBNPOANLH;

	public const int LFGGBIEJOAN = 3;

	private uint FLDJGMHIJOI;

	public const int EOONBDPEAKM = 4;

	private uint LIOBGDCJINP;

	public const int BJOLKLDBPAG = 5;

	private uint EPFPCCDBOOC;

	public const int CDBEBFGHGNO = 6;

	private uint GAOFJIDBONG;

	public const int KCLPGBJAIHP = 7;

	private uint MAFIFHGOPGG;

	public const int LAPCPKAAMDC = 8;

	private bool AJMEBGHONOJ;

	public const int NMDOKJIMHNA = 9;

	private uint MIDDFIMMHPI;

	public const int CDCBMIMGLFC = 10;

	private uint KDFKKIHMFHF;

	public const int CBDJNMBIICP = 11;

	private uint ONNOBKFGFEI;

	public const int KJGOIGKDLLH = 12;

	private uint GEGLBKONCEJ;

	public const int HKKBFCEFOID = 13;

	private static readonly MapField<uint, uint>.Codec BDEFDDCBJAE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> BCDPMALBJFF = new MapField<uint, uint>();

	public const int GIPFOFCDABB = 14;

	private uint FHDNHAMMIJB;

	public const int PAIAOBHCBEN = 15;

	private static readonly MapField<uint, uint>.Codec LEAMEPHKMHJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> HKBIMMNMOHJ = new MapField<uint, uint>();

	public const int AODDIFFPMNO = 16;

	private uint HPCCOAGJIJL;

	public const int FICFCOIDHPI = 17;

	private JPKBLHJDOAI KDJPPPGFPPA;

	public const int PINKNOCNMCP = 18;

	private string BGMBKBMHMMK = "";

	public const int PGJMJLKPINJ = 19;

	private JPKBLHJDOAI HDKEGHJEGBB;

	public const int BCNPGHCBLPE = 20;

	private string CHGDDOJABAH = "";

	public const int FCMJNDBPKLD = 21;

	private JPKBLHJDOAI BMPLINJNOBH;

	public const int DHNEIFFENIL = 22;

	private string BLEAOKJFLEO = "";

	public const int DBMLNHCMIKO = 23;

	private JPKBLHJDOAI ICPDPEOMDGF;

	public const int BPAJBKLMHHG = 24;

	private string OJGAAGICEOL = "";

	public const int ENEHHJINLIF = 25;

	private static readonly FieldCodec<uint> MENBOBMMOEP = FieldCodec.ForUInt32(202u);

	private readonly RepeatedField<uint> DHNMIOPANOK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NNIFMKEMEAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimDrinkReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GNKMKNBFPHC
	{
		get
		{
			return PLJBNPOANLH;
		}
		set
		{
			PLJBNPOANLH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IKNMBIBJHJA
	{
		get
		{
			return FLDJGMHIJOI;
		}
		set
		{
			FLDJGMHIJOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOFFALCJILM
	{
		get
		{
			return LIOBGDCJINP;
		}
		set
		{
			LIOBGDCJINP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHGAOOKGOPN
	{
		get
		{
			return EPFPCCDBOOC;
		}
		set
		{
			EPFPCCDBOOC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABDMKENKDID
	{
		get
		{
			return GAOFJIDBONG;
		}
		set
		{
			GAOFJIDBONG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODMHOOIIDIA
	{
		get
		{
			return MAFIFHGOPGG;
		}
		set
		{
			MAFIFHGOPGG = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GDEPLHGEMOJ
	{
		get
		{
			return AJMEBGHONOJ;
		}
		set
		{
			AJMEBGHONOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDOLCFACFCM
	{
		get
		{
			return MIDDFIMMHPI;
		}
		set
		{
			MIDDFIMMHPI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKLHFNDMEEF
	{
		get
		{
			return KDFKKIHMFHF;
		}
		set
		{
			KDFKKIHMFHF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBIKGGENPDJ
	{
		get
		{
			return ONNOBKFGFEI;
		}
		set
		{
			ONNOBKFGFEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BELLIDHCMAE
	{
		get
		{
			return GEGLBKONCEJ;
		}
		set
		{
			GEGLBKONCEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> KMECMEPCEJO => BCDPMALBJFF;

	[DebuggerNonUserCode]
	public uint KMNPHIFAIJD
	{
		get
		{
			return FHDNHAMMIJB;
		}
		set
		{
			FHDNHAMMIJB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MPOHPHDMMMG => HKBIMMNMOHJ;

	[DebuggerNonUserCode]
	public uint OFECINKCBKB
	{
		get
		{
			return HPCCOAGJIJL;
		}
		set
		{
			HPCCOAGJIJL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IJFAIBMKFON
	{
		get
		{
			return KDJPPPGFPPA;
		}
		set
		{
			KDJPPPGFPPA = value;
		}
	}

	[DebuggerNonUserCode]
	public string OGKDHEMIEJF
	{
		get
		{
			return BGMBKBMHMMK;
		}
		set
		{
			BGMBKBMHMMK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DGLOGOGKFGM
	{
		get
		{
			return HDKEGHJEGBB;
		}
		set
		{
			HDKEGHJEGBB = value;
		}
	}

	[DebuggerNonUserCode]
	public string NEDBBGAOECI
	{
		get
		{
			return CHGDDOJABAH;
		}
		set
		{
			CHGDDOJABAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FHGLOLFDHKL
	{
		get
		{
			return BMPLINJNOBH;
		}
		set
		{
			BMPLINJNOBH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FNKAKJKHCPO
	{
		get
		{
			return BLEAOKJFLEO;
		}
		set
		{
			BLEAOKJFLEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DCLLLNECGAF
	{
		get
		{
			return ICPDPEOMDGF;
		}
		set
		{
			ICPDPEOMDGF = value;
		}
	}

	[DebuggerNonUserCode]
	public string HEOFDMEHPPM
	{
		get
		{
			return OJGAAGICEOL;
		}
		set
		{
			OJGAAGICEOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MPNDFBMNJJM => DHNMIOPANOK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JLLIDIDKLPH => GNKMKNBFPHC;

	public uint MFELGFLODNB => IKNMBIBJHJA;

	public uint LFPFFGCFDNE => OOFFALCJILM;

	public uint LBLJNPEOHDL => IHGAOOKGOPN;

	public uint GMNGOOBAOJO => ABDMKENKDID;

	public uint EDCNPHDMHKE => ODMHOOIIDIA;

	public bool IIEKCBPJCFN => GDEPLHGEMOJ;

	public uint LJIFBBHBJIF => DDOLCFACFCM;

	public uint LHBLKHLBIFI => DKLHFNDMEEF;

	public uint IGINOMOINPC => PBIKGGENPDJ;

	public uint IDNIHLAGNGH => BELLIDHCMAE;

	public MapField<uint, uint> CNAMBGPKHEP => KMECMEPCEJO;

	public uint NEDDNEEDONC => KMNPHIFAIJD;

	public MapField<uint, uint> IIJFJJBAKIH => MPOHPHDMMMG;

	public uint ECBKMINKMJP => OFECINKCBKB;

	public JPKBLHJDOAI LGPNMPFBMBD => IJFAIBMKFON;

	public string LGJGKAKMBFM => OGKDHEMIEJF;

	public JPKBLHJDOAI GDCLEPDFNOI => DGLOGOGKFGM;

	public string BHBKPBFEADJ => NEDBBGAOECI;

	public JPKBLHJDOAI CJEHJDFHPEG => FHGLOLFDHKL;

	public string LGDNNCCOFME => FNKAKJKHCPO;

	public JPKBLHJDOAI DJPBJJNEIFA => DCLLLNECGAF;

	public string ALLKDKOHMOI => HEOFDMEHPPM;

	public RepeatedField<uint> BOEGKACKIHP => MPNDFBMNJJM;

	[DebuggerNonUserCode]
	public bool Equals(NNIFMKEMEAC FAGMGGJEEDO)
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
		if (GNKMKNBFPHC != FAGMGGJEEDO.GNKMKNBFPHC)
		{
			return false;
		}
		if (IKNMBIBJHJA != FAGMGGJEEDO.IKNMBIBJHJA)
		{
			return false;
		}
		if (OOFFALCJILM != FAGMGGJEEDO.OOFFALCJILM)
		{
			return false;
		}
		if (IHGAOOKGOPN != FAGMGGJEEDO.IHGAOOKGOPN)
		{
			return false;
		}
		if (ABDMKENKDID != FAGMGGJEEDO.ABDMKENKDID)
		{
			return false;
		}
		if (ODMHOOIIDIA != FAGMGGJEEDO.ODMHOOIIDIA)
		{
			return false;
		}
		if (GDEPLHGEMOJ != FAGMGGJEEDO.GDEPLHGEMOJ)
		{
			return false;
		}
		if (DDOLCFACFCM != FAGMGGJEEDO.DDOLCFACFCM)
		{
			return false;
		}
		if (DKLHFNDMEEF != FAGMGGJEEDO.DKLHFNDMEEF)
		{
			return false;
		}
		if (PBIKGGENPDJ != FAGMGGJEEDO.PBIKGGENPDJ)
		{
			return false;
		}
		if (BELLIDHCMAE != FAGMGGJEEDO.BELLIDHCMAE)
		{
			return false;
		}
		if (!KMECMEPCEJO.Equals(FAGMGGJEEDO.KMECMEPCEJO))
		{
			return false;
		}
		if (KMNPHIFAIJD != FAGMGGJEEDO.KMNPHIFAIJD)
		{
			return false;
		}
		if (!MPOHPHDMMMG.Equals(FAGMGGJEEDO.MPOHPHDMMMG))
		{
			return false;
		}
		if (OFECINKCBKB != FAGMGGJEEDO.OFECINKCBKB)
		{
			return false;
		}
		if (!object.Equals(IJFAIBMKFON, FAGMGGJEEDO.IJFAIBMKFON))
		{
			return false;
		}
		if (OGKDHEMIEJF != FAGMGGJEEDO.OGKDHEMIEJF)
		{
			return false;
		}
		if (!object.Equals(DGLOGOGKFGM, FAGMGGJEEDO.DGLOGOGKFGM))
		{
			return false;
		}
		if (NEDBBGAOECI != FAGMGGJEEDO.NEDBBGAOECI)
		{
			return false;
		}
		if (!object.Equals(FHGLOLFDHKL, FAGMGGJEEDO.FHGLOLFDHKL))
		{
			return false;
		}
		if (FNKAKJKHCPO != FAGMGGJEEDO.FNKAKJKHCPO)
		{
			return false;
		}
		if (!object.Equals(DCLLLNECGAF, FAGMGGJEEDO.DCLLLNECGAF))
		{
			return false;
		}
		if (HEOFDMEHPPM != FAGMGGJEEDO.HEOFDMEHPPM)
		{
			return false;
		}
		if (!DHNMIOPANOK.Equals(FAGMGGJEEDO.DHNMIOPANOK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GNKMKNBFPHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GNKMKNBFPHC);
		}
		if (IKNMBIBJHJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IKNMBIBJHJA);
		}
		if (OOFFALCJILM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOFFALCJILM);
		}
		if (IHGAOOKGOPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IHGAOOKGOPN);
		}
		if (ABDMKENKDID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ABDMKENKDID);
		}
		if (ODMHOOIIDIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ODMHOOIIDIA);
		}
		if (GDEPLHGEMOJ)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(GDEPLHGEMOJ);
		}
		if (DDOLCFACFCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DDOLCFACFCM);
		}
		if (DKLHFNDMEEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DKLHFNDMEEF);
		}
		if (PBIKGGENPDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PBIKGGENPDJ);
		}
		if (BELLIDHCMAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BELLIDHCMAE);
		}
		BCDPMALBJFF.WriteTo(PIDKCNDGKEF, BDEFDDCBJAE);
		if (KMNPHIFAIJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(KMNPHIFAIJD);
		}
		HKBIMMNMOHJ.WriteTo(PIDKCNDGKEF, LEAMEPHKMHJ);
		if (OFECINKCBKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(OFECINKCBKB);
		}
		if (KDJPPPGFPPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(IJFAIBMKFON);
		}
		if (OGKDHEMIEJF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(OGKDHEMIEJF);
		}
		if (HDKEGHJEGBB != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(DGLOGOGKFGM);
		}
		if (NEDBBGAOECI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(NEDBBGAOECI);
		}
		if (BMPLINJNOBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(FHGLOLFDHKL);
		}
		if (FNKAKJKHCPO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(FNKAKJKHCPO);
		}
		if (ICPDPEOMDGF != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(DCLLLNECGAF);
		}
		if (HEOFDMEHPPM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteString(HEOFDMEHPPM);
		}
		DHNMIOPANOK.WriteTo(PIDKCNDGKEF, MENBOBMMOEP);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNIFMKEMEAC);
	}

	[DebuggerNonUserCode]
	public NNIFMKEMEAC()
	{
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
				GNKMKNBFPHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IKNMBIBJHJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOFFALCJILM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IHGAOOKGOPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ABDMKENKDID = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ODMHOOIIDIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GDEPLHGEMOJ = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				DDOLCFACFCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DKLHFNDMEEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PBIKGGENPDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BELLIDHCMAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				BCDPMALBJFF.AddEntriesFrom(NJLELAOLJLP, BDEFDDCBJAE);
				break;
			case 112u:
				KMNPHIFAIJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				HKBIMMNMOHJ.AddEntriesFrom(NJLELAOLJLP, LEAMEPHKMHJ);
				break;
			case 128u:
				OFECINKCBKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				if (KDJPPPGFPPA == null)
				{
					KDJPPPGFPPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KDJPPPGFPPA);
				break;
			case 146u:
				OGKDHEMIEJF = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				if (HDKEGHJEGBB == null)
				{
					HDKEGHJEGBB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HDKEGHJEGBB);
				break;
			case 162u:
				NEDBBGAOECI = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				if (BMPLINJNOBH == null)
				{
					BMPLINJNOBH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BMPLINJNOBH);
				break;
			case 178u:
				FNKAKJKHCPO = NJLELAOLJLP.ReadString();
				break;
			case 186u:
				if (ICPDPEOMDGF == null)
				{
					ICPDPEOMDGF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ICPDPEOMDGF);
				break;
			case 194u:
				HEOFDMEHPPM = NJLELAOLJLP.ReadString();
				break;
			case 200u:
			case 202u:
				DHNMIOPANOK.AddEntriesFrom(NJLELAOLJLP, MENBOBMMOEP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NNIFMKEMEAC(NNIFMKEMEAC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PLJBNPOANLH = FAGMGGJEEDO.PLJBNPOANLH;
		FLDJGMHIJOI = FAGMGGJEEDO.FLDJGMHIJOI;
		LIOBGDCJINP = FAGMGGJEEDO.LIOBGDCJINP;
		EPFPCCDBOOC = FAGMGGJEEDO.EPFPCCDBOOC;
		GAOFJIDBONG = FAGMGGJEEDO.GAOFJIDBONG;
		MAFIFHGOPGG = FAGMGGJEEDO.MAFIFHGOPGG;
		AJMEBGHONOJ = FAGMGGJEEDO.AJMEBGHONOJ;
		MIDDFIMMHPI = FAGMGGJEEDO.MIDDFIMMHPI;
		KDFKKIHMFHF = FAGMGGJEEDO.KDFKKIHMFHF;
		ONNOBKFGFEI = FAGMGGJEEDO.ONNOBKFGFEI;
		GEGLBKONCEJ = FAGMGGJEEDO.GEGLBKONCEJ;
		BCDPMALBJFF = FAGMGGJEEDO.BCDPMALBJFF.Clone();
		FHDNHAMMIJB = FAGMGGJEEDO.FHDNHAMMIJB;
		HKBIMMNMOHJ = FAGMGGJEEDO.HKBIMMNMOHJ.Clone();
		HPCCOAGJIJL = FAGMGGJEEDO.HPCCOAGJIJL;
		IJFAIBMKFON = ((FAGMGGJEEDO.KDJPPPGFPPA != null) ? FAGMGGJEEDO.IJFAIBMKFON.Clone() : null);
		BGMBKBMHMMK = FAGMGGJEEDO.BGMBKBMHMMK;
		DGLOGOGKFGM = ((FAGMGGJEEDO.HDKEGHJEGBB != null) ? FAGMGGJEEDO.DGLOGOGKFGM.Clone() : null);
		CHGDDOJABAH = FAGMGGJEEDO.CHGDDOJABAH;
		FHGLOLFDHKL = ((FAGMGGJEEDO.BMPLINJNOBH != null) ? FAGMGGJEEDO.FHGLOLFDHKL.Clone() : null);
		BLEAOKJFLEO = FAGMGGJEEDO.BLEAOKJFLEO;
		DCLLLNECGAF = ((FAGMGGJEEDO.ICPDPEOMDGF != null) ? FAGMGGJEEDO.DCLLLNECGAF.Clone() : null);
		OJGAAGICEOL = FAGMGGJEEDO.OJGAAGICEOL;
		DHNMIOPANOK = FAGMGGJEEDO.DHNMIOPANOK.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GNKMKNBFPHC != 0)
		{
			num ^= GNKMKNBFPHC.GetHashCode();
		}
		if (IKNMBIBJHJA != 0)
		{
			num ^= IKNMBIBJHJA.GetHashCode();
		}
		if (OOFFALCJILM != 0)
		{
			num ^= OOFFALCJILM.GetHashCode();
		}
		if (IHGAOOKGOPN != 0)
		{
			num ^= IHGAOOKGOPN.GetHashCode();
		}
		if (ABDMKENKDID != 0)
		{
			num ^= ABDMKENKDID.GetHashCode();
		}
		if (ODMHOOIIDIA != 0)
		{
			num ^= ODMHOOIIDIA.GetHashCode();
		}
		if (GDEPLHGEMOJ)
		{
			num ^= GDEPLHGEMOJ.GetHashCode();
		}
		if (DDOLCFACFCM != 0)
		{
			num ^= DDOLCFACFCM.GetHashCode();
		}
		if (DKLHFNDMEEF != 0)
		{
			num ^= DKLHFNDMEEF.GetHashCode();
		}
		if (PBIKGGENPDJ != 0)
		{
			num ^= PBIKGGENPDJ.GetHashCode();
		}
		if (BELLIDHCMAE != 0)
		{
			num ^= BELLIDHCMAE.GetHashCode();
		}
		num ^= KMECMEPCEJO.GetHashCode();
		if (KMNPHIFAIJD != 0)
		{
			num ^= KMNPHIFAIJD.GetHashCode();
		}
		num ^= MPOHPHDMMMG.GetHashCode();
		if (OFECINKCBKB != 0)
		{
			num ^= OFECINKCBKB.GetHashCode();
		}
		if (KDJPPPGFPPA != null)
		{
			num ^= IJFAIBMKFON.GetHashCode();
		}
		if (OGKDHEMIEJF.Length != 0)
		{
			num ^= OGKDHEMIEJF.GetHashCode();
		}
		if (HDKEGHJEGBB != null)
		{
			num ^= DGLOGOGKFGM.GetHashCode();
		}
		if (NEDBBGAOECI.Length != 0)
		{
			num ^= NEDBBGAOECI.GetHashCode();
		}
		if (BMPLINJNOBH != null)
		{
			num ^= FHGLOLFDHKL.GetHashCode();
		}
		if (FNKAKJKHCPO.Length != 0)
		{
			num ^= FNKAKJKHCPO.GetHashCode();
		}
		if (ICPDPEOMDGF != null)
		{
			num ^= DCLLLNECGAF.GetHashCode();
		}
		if (HEOFDMEHPPM.Length != 0)
		{
			num ^= HEOFDMEHPPM.GetHashCode();
		}
		return num ^ DHNMIOPANOK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NNIFMKEMEAC Clone()
	{
		return new NNIFMKEMEAC(this);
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
		if (GNKMKNBFPHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNKMKNBFPHC);
		}
		if (IKNMBIBJHJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKNMBIBJHJA);
		}
		if (OOFFALCJILM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOFFALCJILM);
		}
		if (IHGAOOKGOPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHGAOOKGOPN);
		}
		if (ABDMKENKDID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABDMKENKDID);
		}
		if (ODMHOOIIDIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODMHOOIIDIA);
		}
		if (GDEPLHGEMOJ)
		{
			num += 2;
		}
		if (DDOLCFACFCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDOLCFACFCM);
		}
		if (DKLHFNDMEEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKLHFNDMEEF);
		}
		if (PBIKGGENPDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBIKGGENPDJ);
		}
		if (BELLIDHCMAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BELLIDHCMAE);
		}
		num += BCDPMALBJFF.CalculateSize(BDEFDDCBJAE);
		if (KMNPHIFAIJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMNPHIFAIJD);
		}
		num += HKBIMMNMOHJ.CalculateSize(LEAMEPHKMHJ);
		if (OFECINKCBKB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OFECINKCBKB);
		}
		if (KDJPPPGFPPA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IJFAIBMKFON);
		}
		if (OGKDHEMIEJF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OGKDHEMIEJF);
		}
		if (HDKEGHJEGBB != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DGLOGOGKFGM);
		}
		if (NEDBBGAOECI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NEDBBGAOECI);
		}
		if (BMPLINJNOBH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FHGLOLFDHKL);
		}
		if (FNKAKJKHCPO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FNKAKJKHCPO);
		}
		if (ICPDPEOMDGF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DCLLLNECGAF);
		}
		if (HEOFDMEHPPM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HEOFDMEHPPM);
		}
		return num + DHNMIOPANOK.CalculateSize(MENBOBMMOEP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNIFMKEMEAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GNKMKNBFPHC != 0)
		{
			GNKMKNBFPHC = FAGMGGJEEDO.GNKMKNBFPHC;
		}
		if (FAGMGGJEEDO.IKNMBIBJHJA != 0)
		{
			IKNMBIBJHJA = FAGMGGJEEDO.IKNMBIBJHJA;
		}
		if (FAGMGGJEEDO.OOFFALCJILM != 0)
		{
			OOFFALCJILM = FAGMGGJEEDO.OOFFALCJILM;
		}
		if (FAGMGGJEEDO.IHGAOOKGOPN != 0)
		{
			IHGAOOKGOPN = FAGMGGJEEDO.IHGAOOKGOPN;
		}
		if (FAGMGGJEEDO.ABDMKENKDID != 0)
		{
			ABDMKENKDID = FAGMGGJEEDO.ABDMKENKDID;
		}
		if (FAGMGGJEEDO.ODMHOOIIDIA != 0)
		{
			ODMHOOIIDIA = FAGMGGJEEDO.ODMHOOIIDIA;
		}
		if (FAGMGGJEEDO.GDEPLHGEMOJ)
		{
			GDEPLHGEMOJ = FAGMGGJEEDO.GDEPLHGEMOJ;
		}
		if (FAGMGGJEEDO.DDOLCFACFCM != 0)
		{
			DDOLCFACFCM = FAGMGGJEEDO.DDOLCFACFCM;
		}
		if (FAGMGGJEEDO.DKLHFNDMEEF != 0)
		{
			DKLHFNDMEEF = FAGMGGJEEDO.DKLHFNDMEEF;
		}
		if (FAGMGGJEEDO.PBIKGGENPDJ != 0)
		{
			PBIKGGENPDJ = FAGMGGJEEDO.PBIKGGENPDJ;
		}
		if (FAGMGGJEEDO.BELLIDHCMAE != 0)
		{
			BELLIDHCMAE = FAGMGGJEEDO.BELLIDHCMAE;
		}
		BCDPMALBJFF.Add(FAGMGGJEEDO.BCDPMALBJFF);
		if (FAGMGGJEEDO.KMNPHIFAIJD != 0)
		{
			KMNPHIFAIJD = FAGMGGJEEDO.KMNPHIFAIJD;
		}
		HKBIMMNMOHJ.Add(FAGMGGJEEDO.HKBIMMNMOHJ);
		if (FAGMGGJEEDO.OFECINKCBKB != 0)
		{
			OFECINKCBKB = FAGMGGJEEDO.OFECINKCBKB;
		}
		if (FAGMGGJEEDO.KDJPPPGFPPA != null)
		{
			if (KDJPPPGFPPA == null)
			{
				KDJPPPGFPPA = new JPKBLHJDOAI();
			}
			IJFAIBMKFON.MergeFrom(FAGMGGJEEDO.IJFAIBMKFON);
		}
		if (FAGMGGJEEDO.OGKDHEMIEJF.Length != 0)
		{
			OGKDHEMIEJF = FAGMGGJEEDO.OGKDHEMIEJF;
		}
		if (FAGMGGJEEDO.HDKEGHJEGBB != null)
		{
			if (HDKEGHJEGBB == null)
			{
				HDKEGHJEGBB = new JPKBLHJDOAI();
			}
			DGLOGOGKFGM.MergeFrom(FAGMGGJEEDO.DGLOGOGKFGM);
		}
		if (FAGMGGJEEDO.NEDBBGAOECI.Length != 0)
		{
			NEDBBGAOECI = FAGMGGJEEDO.NEDBBGAOECI;
		}
		if (FAGMGGJEEDO.BMPLINJNOBH != null)
		{
			if (BMPLINJNOBH == null)
			{
				BMPLINJNOBH = new JPKBLHJDOAI();
			}
			FHGLOLFDHKL.MergeFrom(FAGMGGJEEDO.FHGLOLFDHKL);
		}
		if (FAGMGGJEEDO.FNKAKJKHCPO.Length != 0)
		{
			FNKAKJKHCPO = FAGMGGJEEDO.FNKAKJKHCPO;
		}
		if (FAGMGGJEEDO.ICPDPEOMDGF != null)
		{
			if (ICPDPEOMDGF == null)
			{
				ICPDPEOMDGF = new JPKBLHJDOAI();
			}
			DCLLLNECGAF.MergeFrom(FAGMGGJEEDO.DCLLLNECGAF);
		}
		if (FAGMGGJEEDO.HEOFDMEHPPM.Length != 0)
		{
			HEOFDMEHPPM = FAGMGGJEEDO.HEOFDMEHPPM;
		}
		DHNMIOPANOK.Add(FAGMGGJEEDO.DHNMIOPANOK);
	}
}
