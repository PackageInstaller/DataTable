using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKMOGDHAEGO : FNJFJGIKAEC, IMessage<MKMOGDHAEGO>, IMessage, IEquatable<MKMOGDHAEGO>, IDeepCloneable<MKMOGDHAEGO>
{
	private static readonly MessageParser<MKMOGDHAEGO> MMNJJHHIGGP = new MessageParser<MKMOGDHAEGO>(() => new MKMOGDHAEGO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CICHJNCNFKI = 2;

	private uint KFCLLHPGIHB;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ACGCAOENABI = 4;

	private string MGIDIFMJIBP = "";

	public const int INGCJGFCBAA = 5;

	private uint AODDBLAIDHL;

	public const int HCADNPFCBOA = 6;

	private uint KJHDPMEKIEL;

	public const int IDJHJFOFAGA = 7;

	private uint BJNGJICDPDE;

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	public const int OIOIAIJKDPD = 9;

	private static readonly MapField<uint, uint>.Codec DJPIEEKCEPK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> PBIAOLFIJOP = new MapField<uint, uint>();

	public const int FIEHLODOCLK = 10;

	private uint KFNKIEGMPGH;

	public const int LAJALFJENKH = 11;

	private int PIHDDFKBLJN;

	public const int MBKDANLEPDK = 12;

	private uint GCMIOPOCHGH;

	public const int NOMLOFEHAPB = 13;

	private uint FHNHJIAGHHC;

	public const int DFANBHCBACN = 14;

	private string AJNDMHMKELE = "";

	public const int CMDDFJEANBJ = 15;

	private uint LKDAEEJAEFM;

	public const int GHJLLNAMMEL = 16;

	private uint ALLILNKMOCA;

	public const int NBFGKJIKNMN = 17;

	private bool OHLOCBFJNHA;

	public const int CCBOBJKIHAN = 18;

	private bool HMELEGPDAPJ;

	public const int HDNHGKJFNOL = 19;

	private uint PHJPKGBDBKD;

	public const int NJJKKGFHHHB = 20;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int HBGNJAABBHD = 21;

	private bool MAKKHFDLMIE;

	public const int FHFFKACOPEI = 22;

	private string JJNIFALOBBE = "";

	[DebuggerNonUserCode]
	public static MessageParser<MKMOGDHAEGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSkinReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KGLNODDBMAF
	{
		get
		{
			return KFCLLHPGIHB;
		}
		set
		{
			KFCLLHPGIHB = value;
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
	public string KDBGIKLFMGB
	{
		get
		{
			return MGIDIFMJIBP;
		}
		set
		{
			MGIDIFMJIBP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JCNGOJPEOHD
	{
		get
		{
			return AODDBLAIDHL;
		}
		set
		{
			AODDBLAIDHL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEFPCADDDLG
	{
		get
		{
			return BJNGJICDPDE;
		}
		set
		{
			BJNGJICDPDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HFECNFHCGGM => PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public uint KAGCMEKLHIP
	{
		get
		{
			return KFNKIEGMPGH;
		}
		set
		{
			KFNKIEGMPGH = value;
		}
	}

	[DebuggerNonUserCode]
	public int IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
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
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCHBLPNDOLC
	{
		get
		{
			return AJNDMHMKELE;
		}
		set
		{
			AJNDMHMKELE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GOEGBJCGKHM
	{
		get
		{
			return LKDAEEJAEFM;
		}
		set
		{
			LKDAEEJAEFM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMJAFMEFGBD
	{
		get
		{
			return ALLILNKMOCA;
		}
		set
		{
			ALLILNKMOCA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GLGAOEHNDPB
	{
		get
		{
			return OHLOCBFJNHA;
		}
		set
		{
			OHLOCBFJNHA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKCKMFIFDGD
	{
		get
		{
			return PHJPKGBDBKD;
		}
		set
		{
			PHJPKGBDBKD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IICELMMHJHB
	{
		get
		{
			return MAKKHFDLMIE;
		}
		set
		{
			MAKKHFDLMIE = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHKPNICICFJ
	{
		get
		{
			return JJNIFALOBBE;
		}
		set
		{
			JJNIFALOBBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OMOIMIHMAFF => KGLNODDBMAF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string FIAOJMDJJBH => KDBGIKLFMGB;

	public uint OHJLECHDIDJ => JCNGOJPEOHD;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public uint PLHCMMLOBOE => FEFPCADDDLG;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public MapField<uint, uint> CICBJAGANKJ => HFECNFHCGGM;

	public uint FABHGKBLCDP => KAGCMEKLHIP;

	public int LLHOLOLDGHL => IILPPJKCLIO;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CHNGIMPJNKH => HOHEFNPLCLH;

	public string DMLMEKCKICG => GCHBLPNDOLC;

	public uint ALDPPDAJBDK => GOEGBJCGKHM;

	public uint AHCNJPPPHFH => JMJAFMEFGBD;

	public bool KOFHBELEBAE => GLGAOEHNDPB;

	public bool BDOACHPHOKE => PGFBCNEONGP;

	public uint PIBBACCGMAL => FKCKMFIFDGD;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public bool GEELFIJMOKP => IICELMMHJHB;

	public string MLBCNIFLDOB => BHKPNICICFJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KGLNODDBMAF != 0)
		{
			num ^= KGLNODDBMAF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KDBGIKLFMGB.Length != 0)
		{
			num ^= KDBGIKLFMGB.GetHashCode();
		}
		if (JCNGOJPEOHD != 0)
		{
			num ^= JCNGOJPEOHD.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (FEFPCADDDLG != 0)
		{
			num ^= FEFPCADDDLG.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= HFECNFHCGGM.GetHashCode();
		if (KAGCMEKLHIP != 0)
		{
			num ^= KAGCMEKLHIP.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num ^= GCHBLPNDOLC.GetHashCode();
		}
		if (GOEGBJCGKHM != 0)
		{
			num ^= GOEGBJCGKHM.GetHashCode();
		}
		if (JMJAFMEFGBD != 0)
		{
			num ^= JMJAFMEFGBD.GetHashCode();
		}
		if (GLGAOEHNDPB)
		{
			num ^= GLGAOEHNDPB.GetHashCode();
		}
		if (PGFBCNEONGP)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		if (FKCKMFIFDGD != 0)
		{
			num ^= FKCKMFIFDGD.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (IICELMMHJHB)
		{
			num ^= IICELMMHJHB.GetHashCode();
		}
		if (BHKPNICICFJ.Length != 0)
		{
			num ^= BHKPNICICFJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MKMOGDHAEGO(MKMOGDHAEGO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KFCLLHPGIHB = FAGMGGJEEDO.KFCLLHPGIHB;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		MGIDIFMJIBP = FAGMGGJEEDO.MGIDIFMJIBP;
		AODDBLAIDHL = FAGMGGJEEDO.AODDBLAIDHL;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		BJNGJICDPDE = FAGMGGJEEDO.BJNGJICDPDE;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
		KFNKIEGMPGH = FAGMGGJEEDO.KFNKIEGMPGH;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		AJNDMHMKELE = FAGMGGJEEDO.AJNDMHMKELE;
		LKDAEEJAEFM = FAGMGGJEEDO.LKDAEEJAEFM;
		ALLILNKMOCA = FAGMGGJEEDO.ALLILNKMOCA;
		OHLOCBFJNHA = FAGMGGJEEDO.OHLOCBFJNHA;
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
		PHJPKGBDBKD = FAGMGGJEEDO.PHJPKGBDBKD;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		MAKKHFDLMIE = FAGMGGJEEDO.MAKKHFDLMIE;
		JJNIFALOBBE = FAGMGGJEEDO.JJNIFALOBBE;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MKMOGDHAEGO FAGMGGJEEDO)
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
		if (KGLNODDBMAF != FAGMGGJEEDO.KGLNODDBMAF)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (KDBGIKLFMGB != FAGMGGJEEDO.KDBGIKLFMGB)
		{
			return false;
		}
		if (JCNGOJPEOHD != FAGMGGJEEDO.JCNGOJPEOHD)
		{
			return false;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (FEFPCADDDLG != FAGMGGJEEDO.FEFPCADDDLG)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!HFECNFHCGGM.Equals(FAGMGGJEEDO.HFECNFHCGGM))
		{
			return false;
		}
		if (KAGCMEKLHIP != FAGMGGJEEDO.KAGCMEKLHIP)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (GCHBLPNDOLC != FAGMGGJEEDO.GCHBLPNDOLC)
		{
			return false;
		}
		if (GOEGBJCGKHM != FAGMGGJEEDO.GOEGBJCGKHM)
		{
			return false;
		}
		if (JMJAFMEFGBD != FAGMGGJEEDO.JMJAFMEFGBD)
		{
			return false;
		}
		if (GLGAOEHNDPB != FAGMGGJEEDO.GLGAOEHNDPB)
		{
			return false;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		if (FKCKMFIFDGD != FAGMGGJEEDO.FKCKMFIFDGD)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (IICELMMHJHB != FAGMGGJEEDO.IICELMMHJHB)
		{
			return false;
		}
		if (BHKPNICICFJ != FAGMGGJEEDO.BHKPNICICFJ)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKMOGDHAEGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KGLNODDBMAF != 0)
		{
			KGLNODDBMAF = FAGMGGJEEDO.KGLNODDBMAF;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KDBGIKLFMGB.Length != 0)
		{
			KDBGIKLFMGB = FAGMGGJEEDO.KDBGIKLFMGB;
		}
		if (FAGMGGJEEDO.JCNGOJPEOHD != 0)
		{
			JCNGOJPEOHD = FAGMGGJEEDO.JCNGOJPEOHD;
		}
		if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
		{
			NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
		}
		if (FAGMGGJEEDO.FEFPCADDDLG != 0)
		{
			FEFPCADDDLG = FAGMGGJEEDO.FEFPCADDDLG;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
		if (FAGMGGJEEDO.KAGCMEKLHIP != 0)
		{
			KAGCMEKLHIP = FAGMGGJEEDO.KAGCMEKLHIP;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		if (FAGMGGJEEDO.GCHBLPNDOLC.Length != 0)
		{
			GCHBLPNDOLC = FAGMGGJEEDO.GCHBLPNDOLC;
		}
		if (FAGMGGJEEDO.GOEGBJCGKHM != 0)
		{
			GOEGBJCGKHM = FAGMGGJEEDO.GOEGBJCGKHM;
		}
		if (FAGMGGJEEDO.JMJAFMEFGBD != 0)
		{
			JMJAFMEFGBD = FAGMGGJEEDO.JMJAFMEFGBD;
		}
		if (FAGMGGJEEDO.GLGAOEHNDPB)
		{
			GLGAOEHNDPB = FAGMGGJEEDO.GLGAOEHNDPB;
		}
		if (FAGMGGJEEDO.PGFBCNEONGP)
		{
			PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
		}
		if (FAGMGGJEEDO.FKCKMFIFDGD != 0)
		{
			FKCKMFIFDGD = FAGMGGJEEDO.FKCKMFIFDGD;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.IICELMMHJHB)
		{
			IICELMMHJHB = FAGMGGJEEDO.IICELMMHJHB;
		}
		if (FAGMGGJEEDO.BHKPNICICFJ.Length != 0)
		{
			BHKPNICICFJ = FAGMGGJEEDO.BHKPNICICFJ;
		}
	}

	[DebuggerNonUserCode]
	public MKMOGDHAEGO()
	{
	}

	[DebuggerNonUserCode]
	public MKMOGDHAEGO Clone()
	{
		return new MKMOGDHAEGO(this);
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
				KGLNODDBMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				KDBGIKLFMGB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				JCNGOJPEOHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FEFPCADDDLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, DJPIEEKCEPK);
				break;
			case 80u:
				KAGCMEKLHIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				GCHBLPNDOLC = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				GOEGBJCGKHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				JMJAFMEFGBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				GLGAOEHNDPB = NJLELAOLJLP.ReadBool();
				break;
			case 144u:
				PGFBCNEONGP = NJLELAOLJLP.ReadBool();
				break;
			case 152u:
				FKCKMFIFDGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 168u:
				IICELMMHJHB = NJLELAOLJLP.ReadBool();
				break;
			case 178u:
				BHKPNICICFJ = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (KGLNODDBMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGLNODDBMAF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KDBGIKLFMGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDBGIKLFMGB);
		}
		if (JCNGOJPEOHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCNGOJPEOHD);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (FEFPCADDDLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEFPCADDDLG);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		num += PBIAOLFIJOP.CalculateSize(DJPIEEKCEPK);
		if (KAGCMEKLHIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAGCMEKLHIP);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCHBLPNDOLC);
		}
		if (GOEGBJCGKHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOEGBJCGKHM);
		}
		if (JMJAFMEFGBD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JMJAFMEFGBD);
		}
		if (GLGAOEHNDPB)
		{
			num += 3;
		}
		if (PGFBCNEONGP)
		{
			num += 3;
		}
		if (FKCKMFIFDGD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FKCKMFIFDGD);
		}
		if (IGLOPHALBEO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (IICELMMHJHB)
		{
			num += 3;
		}
		if (BHKPNICICFJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BHKPNICICFJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKMOGDHAEGO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KGLNODDBMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KGLNODDBMAF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KDBGIKLFMGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KDBGIKLFMGB);
		}
		if (JCNGOJPEOHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JCNGOJPEOHD);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (FEFPCADDDLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FEFPCADDDLG);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, DJPIEEKCEPK);
		if (KAGCMEKLHIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KAGCMEKLHIP);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(GCHBLPNDOLC);
		}
		if (GOEGBJCGKHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(GOEGBJCGKHM);
		}
		if (JMJAFMEFGBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(JMJAFMEFGBD);
		}
		if (GLGAOEHNDPB)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(GLGAOEHNDPB);
		}
		if (PGFBCNEONGP)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteBool(PGFBCNEONGP);
		}
		if (FKCKMFIFDGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(FKCKMFIFDGD);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (IICELMMHJHB)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteBool(IICELMMHJHB);
		}
		if (BHKPNICICFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(BHKPNICICFJ);
		}
	}
}
