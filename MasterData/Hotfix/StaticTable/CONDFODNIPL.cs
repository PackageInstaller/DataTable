using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CONDFODNIPL : FNJFJGIKAEC, IMessage<CONDFODNIPL>, IMessage, IEquatable<CONDFODNIPL>, IDeepCloneable<CONDFODNIPL>
{
	private static readonly MessageParser<CONDFODNIPL> MMNJJHHIGGP = new MessageParser<CONDFODNIPL>(() => new CONDFODNIPL());

	public const int ACGHGLLJJJP = 1;

	private uint LNHPJJNENCC;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int EKJEKMCIOOH = 3;

	private uint LIIHLGMNBHJ;

	public const int GPPAGIMFGCF = 4;

	private uint HIOLBIDDNIN;

	public const int LPGBBNAJJDI = 5;

	private uint GHGICCKKGLJ;

	public const int EEABBPNOLIF = 6;

	private uint APNMACGAGIP;

	public const int FKHFKNKEPBA = 7;

	private string CADNBJHONGA = "";

	public const int HLMNPMHONAK = 8;

	private uint LEDNNKIBEEK;

	public const int NBBGAFAJBKH = 9;

	private JPKBLHJDOAI IOMIFDLEFPJ;

	public const int JHJPIKKMKGC = 10;

	private string OLLOHHGAICI = "";

	public const int FPGLIJLHLAI = 11;

	private string FNAFGHOPALC = "";

	public const int OIHINDEBCKG = 12;

	private string AAKFIILBGDK = "";

	public const int BCMDDHCBFMP = 13;

	private string KCLKHOEPGHC = "";

	public const int EJHIGEIJKDK = 14;

	private uint BOLKGHMIINA;

	public const int HJGAMILCFKD = 15;

	private uint PHKICILMGIO;

	public const int MGOBGABJPAH = 16;

	private uint ECDFHGINCPC;

	public const int OFBJPNLLDHP = 17;

	private uint AKOMHHLPDNB;

	public const int OIMEDAIIGBC = 18;

	private bool DGHIABGMADP;

	public const int DCNDJGAPOPP = 19;

	private uint JLOCOKODJHE;

	public const int OICCEKHADPN = 20;

	private bool KLKBFGHPHPA;

	public const int IIFHKAJBLIC = 21;

	private string PPPDHJNNICF = "";

	public const int PJMDAACLLLI = 22;

	private static readonly FieldCodec<uint> GNFKKOHJGNC = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> BOIFIBIGJHD = new RepeatedField<uint>();

	public const int GPILNIGKAJI = 23;

	private uint OPIBOPDFKGH;

	[DebuggerNonUserCode]
	public static MessageParser<CONDFODNIPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBNANIEIDMO
	{
		get
		{
			return LNHPJJNENCC;
		}
		set
		{
			LNHPJJNENCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDMKPKOJOFD
	{
		get
		{
			return LIIHLGMNBHJ;
		}
		set
		{
			LIIHLGMNBHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPOMIMKADIJ
	{
		get
		{
			return GHGICCKKGLJ;
		}
		set
		{
			GHGICCKKGLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EBJGCMPOIJF
	{
		get
		{
			return APNMACGAGIP;
		}
		set
		{
			APNMACGAGIP = value;
		}
	}

	[DebuggerNonUserCode]
	public string EJEIENPAEBF
	{
		get
		{
			return CADNBJHONGA;
		}
		set
		{
			CADNBJHONGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FJGOCENGNIK
	{
		get
		{
			return LEDNNKIBEEK;
		}
		set
		{
			LEDNNKIBEEK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LEHCALFJDDD
	{
		get
		{
			return IOMIFDLEFPJ;
		}
		set
		{
			IOMIFDLEFPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AKLKPPIALOH
	{
		get
		{
			return OLLOHHGAICI;
		}
		set
		{
			OLLOHHGAICI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KDOPFNKEOGG
	{
		get
		{
			return FNAFGHOPALC;
		}
		set
		{
			FNAFGHOPALC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JAJDKONEIDL
	{
		get
		{
			return AAKFIILBGDK;
		}
		set
		{
			AAKFIILBGDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LKDIPLAOLLL
	{
		get
		{
			return KCLKHOEPGHC;
		}
		set
		{
			KCLKHOEPGHC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GLDNBCBEKBC
	{
		get
		{
			return BOLKGHMIINA;
		}
		set
		{
			BOLKGHMIINA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FODBJDFHHJC
	{
		get
		{
			return DGHIABGMADP;
		}
		set
		{
			DGHIABGMADP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJOBGKLECLP
	{
		get
		{
			return JLOCOKODJHE;
		}
		set
		{
			JLOCOKODJHE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EOOJBMFEGHC
	{
		get
		{
			return KLKBFGHPHPA;
		}
		set
		{
			KLKBFGHPHPA = value;
		}
	}

	[DebuggerNonUserCode]
	public string MBNCBEAPHDN
	{
		get
		{
			return PPPDHJNNICF;
		}
		set
		{
			PPPDHJNNICF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CDMPNDFNAMH => BOIFIBIGJHD;

	[DebuggerNonUserCode]
	public uint MJBEKFJIPFP
	{
		get
		{
			return OPIBOPDFKGH;
		}
		set
		{
			OPIBOPDFKGH = value;
		}
	}

	public uint HNIDJCFPKDO => CBNANIEIDMO;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint EBGDFPKGDBA => PDMKPKOJOFD;

	public uint LEJCBAAFINL => LAFAKKGLMGN;

	public uint PHKLLBNJFEF => PPOMIMKADIJ;

	public uint EDCONHJIDOF => EBJGCMPOIJF;

	public string MHBGAFJPDDE => EJEIENPAEBF;

	public uint EKELIBABPCL => FJGOCENGNIK;

	public JPKBLHJDOAI LMDHNAECLDI => LEHCALFJDDD;

	public string EHPDAKJDAPA => AKLKPPIALOH;

	public string FAJGLAIKEKK => KDOPFNKEOGG;

	public string FHIBFKPEFOG => JAJDKONEIDL;

	public string HOMCBAJLLJF => LKDIPLAOLLL;

	public uint EJAINCBCOHJ => GLDNBCBEKBC;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint MICLJJNHJEA => OCIPEFDNGOB;

	public bool HCCDMFNPANN => FODBJDFHHJC;

	public uint HCBJALJEOII => OJOBGKLECLP;

	public bool MMHFDJOJMJC => EOOJBMFEGHC;

	public string LMKMHOIBEMB => MBNCBEAPHDN;

	public RepeatedField<uint> EJPAFNHIGIC => CDMPNDFNAMH;

	public uint ICHENGEAMGJ => MJBEKFJIPFP;

	public override long GetID()
	{
		return CBNANIEIDMO;
	}

	[DebuggerNonUserCode]
	public bool Equals(CONDFODNIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBNANIEIDMO != FAGMGGJEEDO.CBNANIEIDMO)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (PDMKPKOJOFD != FAGMGGJEEDO.PDMKPKOJOFD)
		{
			return false;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		if (PPOMIMKADIJ != FAGMGGJEEDO.PPOMIMKADIJ)
		{
			return false;
		}
		if (EBJGCMPOIJF != FAGMGGJEEDO.EBJGCMPOIJF)
		{
			return false;
		}
		if (EJEIENPAEBF != FAGMGGJEEDO.EJEIENPAEBF)
		{
			return false;
		}
		if (FJGOCENGNIK != FAGMGGJEEDO.FJGOCENGNIK)
		{
			return false;
		}
		if (!object.Equals(LEHCALFJDDD, FAGMGGJEEDO.LEHCALFJDDD))
		{
			return false;
		}
		if (AKLKPPIALOH != FAGMGGJEEDO.AKLKPPIALOH)
		{
			return false;
		}
		if (KDOPFNKEOGG != FAGMGGJEEDO.KDOPFNKEOGG)
		{
			return false;
		}
		if (JAJDKONEIDL != FAGMGGJEEDO.JAJDKONEIDL)
		{
			return false;
		}
		if (LKDIPLAOLLL != FAGMGGJEEDO.LKDIPLAOLLL)
		{
			return false;
		}
		if (GLDNBCBEKBC != FAGMGGJEEDO.GLDNBCBEKBC)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (FODBJDFHHJC != FAGMGGJEEDO.FODBJDFHHJC)
		{
			return false;
		}
		if (OJOBGKLECLP != FAGMGGJEEDO.OJOBGKLECLP)
		{
			return false;
		}
		if (EOOJBMFEGHC != FAGMGGJEEDO.EOOJBMFEGHC)
		{
			return false;
		}
		if (MBNCBEAPHDN != FAGMGGJEEDO.MBNCBEAPHDN)
		{
			return false;
		}
		if (!BOIFIBIGJHD.Equals(FAGMGGJEEDO.BOIFIBIGJHD))
		{
			return false;
		}
		if (MJBEKFJIPFP != FAGMGGJEEDO.MJBEKFJIPFP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBNANIEIDMO != 0)
		{
			num ^= CBNANIEIDMO.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (PDMKPKOJOFD != 0)
		{
			num ^= PDMKPKOJOFD.GetHashCode();
		}
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		if (PPOMIMKADIJ != 0)
		{
			num ^= PPOMIMKADIJ.GetHashCode();
		}
		if (EBJGCMPOIJF != 0)
		{
			num ^= EBJGCMPOIJF.GetHashCode();
		}
		if (EJEIENPAEBF.Length != 0)
		{
			num ^= EJEIENPAEBF.GetHashCode();
		}
		if (FJGOCENGNIK != 0)
		{
			num ^= FJGOCENGNIK.GetHashCode();
		}
		if (IOMIFDLEFPJ != null)
		{
			num ^= LEHCALFJDDD.GetHashCode();
		}
		if (AKLKPPIALOH.Length != 0)
		{
			num ^= AKLKPPIALOH.GetHashCode();
		}
		if (KDOPFNKEOGG.Length != 0)
		{
			num ^= KDOPFNKEOGG.GetHashCode();
		}
		if (JAJDKONEIDL.Length != 0)
		{
			num ^= JAJDKONEIDL.GetHashCode();
		}
		if (LKDIPLAOLLL.Length != 0)
		{
			num ^= LKDIPLAOLLL.GetHashCode();
		}
		if (GLDNBCBEKBC != 0)
		{
			num ^= GLDNBCBEKBC.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (OCIPEFDNGOB != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		if (FODBJDFHHJC)
		{
			num ^= FODBJDFHHJC.GetHashCode();
		}
		if (OJOBGKLECLP != 0)
		{
			num ^= OJOBGKLECLP.GetHashCode();
		}
		if (EOOJBMFEGHC)
		{
			num ^= EOOJBMFEGHC.GetHashCode();
		}
		if (MBNCBEAPHDN.Length != 0)
		{
			num ^= MBNCBEAPHDN.GetHashCode();
		}
		num ^= BOIFIBIGJHD.GetHashCode();
		if (MJBEKFJIPFP != 0)
		{
			num ^= MJBEKFJIPFP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBNANIEIDMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNANIEIDMO);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (PDMKPKOJOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDMKPKOJOFD);
		}
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		if (PPOMIMKADIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPOMIMKADIJ);
		}
		if (EBJGCMPOIJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBJGCMPOIJF);
		}
		if (EJEIENPAEBF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EJEIENPAEBF);
		}
		if (FJGOCENGNIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGOCENGNIK);
		}
		if (IOMIFDLEFPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LEHCALFJDDD);
		}
		if (AKLKPPIALOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AKLKPPIALOH);
		}
		if (KDOPFNKEOGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDOPFNKEOGG);
		}
		if (JAJDKONEIDL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JAJDKONEIDL);
		}
		if (LKDIPLAOLLL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LKDIPLAOLLL);
		}
		if (GLDNBCBEKBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLDNBCBEKBC);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (OCIPEFDNGOB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OCIPEFDNGOB);
		}
		if (FODBJDFHHJC)
		{
			num += 3;
		}
		if (OJOBGKLECLP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OJOBGKLECLP);
		}
		if (EOOJBMFEGHC)
		{
			num += 3;
		}
		if (MBNCBEAPHDN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MBNCBEAPHDN);
		}
		num += BOIFIBIGJHD.CalculateSize(GNFKKOHJGNC);
		if (MJBEKFJIPFP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MJBEKFJIPFP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CONDFODNIPL Clone()
	{
		return new CONDFODNIPL(this);
	}

	[DebuggerNonUserCode]
	public CONDFODNIPL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CONDFODNIPL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				CBNANIEIDMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PDMKPKOJOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PPOMIMKADIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EBJGCMPOIJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				EJEIENPAEBF = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				FJGOCENGNIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (IOMIFDLEFPJ == null)
				{
					IOMIFDLEFPJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IOMIFDLEFPJ);
				break;
			case 82u:
				AKLKPPIALOH = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				KDOPFNKEOGG = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				JAJDKONEIDL = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				LKDIPLAOLLL = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				GLDNBCBEKBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				FODBJDFHHJC = NJLELAOLJLP.ReadBool();
				break;
			case 152u:
				OJOBGKLECLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				EOOJBMFEGHC = NJLELAOLJLP.ReadBool();
				break;
			case 170u:
				MBNCBEAPHDN = NJLELAOLJLP.ReadString();
				break;
			case 176u:
			case 178u:
				BOIFIBIGJHD.AddEntriesFrom(NJLELAOLJLP, GNFKKOHJGNC);
				break;
			case 184u:
				MJBEKFJIPFP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBNANIEIDMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (PDMKPKOJOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PDMKPKOJOFD);
		}
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
		if (PPOMIMKADIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PPOMIMKADIJ);
		}
		if (EBJGCMPOIJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EBJGCMPOIJF);
		}
		if (EJEIENPAEBF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(EJEIENPAEBF);
		}
		if (FJGOCENGNIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FJGOCENGNIK);
		}
		if (IOMIFDLEFPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(LEHCALFJDDD);
		}
		if (AKLKPPIALOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(AKLKPPIALOH);
		}
		if (KDOPFNKEOGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(KDOPFNKEOGG);
		}
		if (JAJDKONEIDL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(JAJDKONEIDL);
		}
		if (LKDIPLAOLLL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(LKDIPLAOLLL);
		}
		if (GLDNBCBEKBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GLDNBCBEKBC);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (OCIPEFDNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(OCIPEFDNGOB);
		}
		if (FODBJDFHHJC)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteBool(FODBJDFHHJC);
		}
		if (OJOBGKLECLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(OJOBGKLECLP);
		}
		if (EOOJBMFEGHC)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteBool(EOOJBMFEGHC);
		}
		if (MBNCBEAPHDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(MBNCBEAPHDN);
		}
		BOIFIBIGJHD.WriteTo(PIDKCNDGKEF, GNFKKOHJGNC);
		if (MJBEKFJIPFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(MJBEKFJIPFP);
		}
	}

	[DebuggerNonUserCode]
	public CONDFODNIPL(CONDFODNIPL FAGMGGJEEDO)
		: this()
	{
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		LIIHLGMNBHJ = FAGMGGJEEDO.LIIHLGMNBHJ;
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
		GHGICCKKGLJ = FAGMGGJEEDO.GHGICCKKGLJ;
		APNMACGAGIP = FAGMGGJEEDO.APNMACGAGIP;
		CADNBJHONGA = FAGMGGJEEDO.CADNBJHONGA;
		LEDNNKIBEEK = FAGMGGJEEDO.LEDNNKIBEEK;
		LEHCALFJDDD = ((FAGMGGJEEDO.IOMIFDLEFPJ != null) ? FAGMGGJEEDO.LEHCALFJDDD.Clone() : null);
		OLLOHHGAICI = FAGMGGJEEDO.OLLOHHGAICI;
		FNAFGHOPALC = FAGMGGJEEDO.FNAFGHOPALC;
		AAKFIILBGDK = FAGMGGJEEDO.AAKFIILBGDK;
		KCLKHOEPGHC = FAGMGGJEEDO.KCLKHOEPGHC;
		BOLKGHMIINA = FAGMGGJEEDO.BOLKGHMIINA;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		DGHIABGMADP = FAGMGGJEEDO.DGHIABGMADP;
		JLOCOKODJHE = FAGMGGJEEDO.JLOCOKODJHE;
		KLKBFGHPHPA = FAGMGGJEEDO.KLKBFGHPHPA;
		PPPDHJNNICF = FAGMGGJEEDO.PPPDHJNNICF;
		BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD.Clone();
		OPIBOPDFKGH = FAGMGGJEEDO.OPIBOPDFKGH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CONDFODNIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBNANIEIDMO != 0)
		{
			CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.PDMKPKOJOFD != 0)
		{
			PDMKPKOJOFD = FAGMGGJEEDO.PDMKPKOJOFD;
		}
		if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
		{
			LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
		}
		if (FAGMGGJEEDO.PPOMIMKADIJ != 0)
		{
			PPOMIMKADIJ = FAGMGGJEEDO.PPOMIMKADIJ;
		}
		if (FAGMGGJEEDO.EBJGCMPOIJF != 0)
		{
			EBJGCMPOIJF = FAGMGGJEEDO.EBJGCMPOIJF;
		}
		if (FAGMGGJEEDO.EJEIENPAEBF.Length != 0)
		{
			EJEIENPAEBF = FAGMGGJEEDO.EJEIENPAEBF;
		}
		if (FAGMGGJEEDO.FJGOCENGNIK != 0)
		{
			FJGOCENGNIK = FAGMGGJEEDO.FJGOCENGNIK;
		}
		if (FAGMGGJEEDO.IOMIFDLEFPJ != null)
		{
			if (IOMIFDLEFPJ == null)
			{
				IOMIFDLEFPJ = new JPKBLHJDOAI();
			}
			LEHCALFJDDD.MergeFrom(FAGMGGJEEDO.LEHCALFJDDD);
		}
		if (FAGMGGJEEDO.AKLKPPIALOH.Length != 0)
		{
			AKLKPPIALOH = FAGMGGJEEDO.AKLKPPIALOH;
		}
		if (FAGMGGJEEDO.KDOPFNKEOGG.Length != 0)
		{
			KDOPFNKEOGG = FAGMGGJEEDO.KDOPFNKEOGG;
		}
		if (FAGMGGJEEDO.JAJDKONEIDL.Length != 0)
		{
			JAJDKONEIDL = FAGMGGJEEDO.JAJDKONEIDL;
		}
		if (FAGMGGJEEDO.LKDIPLAOLLL.Length != 0)
		{
			LKDIPLAOLLL = FAGMGGJEEDO.LKDIPLAOLLL;
		}
		if (FAGMGGJEEDO.GLDNBCBEKBC != 0)
		{
			GLDNBCBEKBC = FAGMGGJEEDO.GLDNBCBEKBC;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.OCIPEFDNGOB != 0)
		{
			OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
		}
		if (FAGMGGJEEDO.FODBJDFHHJC)
		{
			FODBJDFHHJC = FAGMGGJEEDO.FODBJDFHHJC;
		}
		if (FAGMGGJEEDO.OJOBGKLECLP != 0)
		{
			OJOBGKLECLP = FAGMGGJEEDO.OJOBGKLECLP;
		}
		if (FAGMGGJEEDO.EOOJBMFEGHC)
		{
			EOOJBMFEGHC = FAGMGGJEEDO.EOOJBMFEGHC;
		}
		if (FAGMGGJEEDO.MBNCBEAPHDN.Length != 0)
		{
			MBNCBEAPHDN = FAGMGGJEEDO.MBNCBEAPHDN;
		}
		BOIFIBIGJHD.Add(FAGMGGJEEDO.BOIFIBIGJHD);
		if (FAGMGGJEEDO.MJBEKFJIPFP != 0)
		{
			MJBEKFJIPFP = FAGMGGJEEDO.MJBEKFJIPFP;
		}
	}
}
