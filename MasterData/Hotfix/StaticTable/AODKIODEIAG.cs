using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AODKIODEIAG : FNJFJGIKAEC, IMessage<AODKIODEIAG>, IMessage, IEquatable<AODKIODEIAG>, IDeepCloneable<AODKIODEIAG>
{
	private static readonly MessageParser<AODKIODEIAG> MMNJJHHIGGP = new MessageParser<AODKIODEIAG>(() => new AODKIODEIAG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int EMEFPKGMMKI = 3;

	private JPKBLHJDOAI GAEKPJBBIHG;

	public const int GFHKEJHMNLN = 4;

	private string LJJPNILODCJ = "";

	public const int BCBOADECJDF = 5;

	private string BCAMJNMHOOL = "";

	public const int NDGOFGHNOFG = 6;

	private uint OKPJFPILILG;

	public const int INBAFFLJPBL = 7;

	private JPKBLHJDOAI INOBOGDHJGP;

	public const int JKCCHOMCBGG = 8;

	private JPKBLHJDOAI NFFJKNKNJFO;

	public const int OLHGAEOKOFC = 9;

	private static readonly FieldCodec<uint> CICJNAHKJPA = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> OPEILNPJCOH = new RepeatedField<uint>();

	public const int CGNKHMFIMBK = 10;

	private JPKBLHJDOAI KDHPLEGAJOF;

	public const int FCCLBIFDEAD = 11;

	private JPKBLHJDOAI IINDJFLAJKA;

	public const int BEIOFOAAANP = 12;

	private string HHLFIPHDDII = "";

	public const int KDNDIOKOEIB = 13;

	private string CCBJIGCMCBH = "";

	public const int OBIJNEEFBCA = 14;

	private string JOOMKMPGJND = "";

	[DebuggerNonUserCode]
	public static MessageParser<AODKIODEIAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivitySubReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CJADEOHLBJK
	{
		get
		{
			return GAEKPJBBIHG;
		}
		set
		{
			GAEKPJBBIHG = value;
		}
	}

	[DebuggerNonUserCode]
	public string OHLLIMACAID
	{
		get
		{
			return LJJPNILODCJ;
		}
		set
		{
			LJJPNILODCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NMFABOJBEAO
	{
		get
		{
			return BCAMJNMHOOL;
		}
		set
		{
			BCAMJNMHOOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GFENACAENJO
	{
		get
		{
			return OKPJFPILILG;
		}
		set
		{
			OKPJFPILILG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JPLNIBLBCOI
	{
		get
		{
			return INOBOGDHJGP;
		}
		set
		{
			INOBOGDHJGP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IALEONHLMBI
	{
		get
		{
			return NFFJKNKNJFO;
		}
		set
		{
			NFFJKNKNJFO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFHGPAIMHEA => OPEILNPJCOH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AFCIHDJEGDC
	{
		get
		{
			return KDHPLEGAJOF;
		}
		set
		{
			KDHPLEGAJOF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JBCBCEFCIMI
	{
		get
		{
			return IINDJFLAJKA;
		}
		set
		{
			IINDJFLAJKA = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMKIAMGCGBO
	{
		get
		{
			return HHLFIPHDDII;
		}
		set
		{
			HHLFIPHDDII = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI DHHPFKEAOPE => CJADEOHLBJK;

	public string FHJMPGGIPKE => OHLLIMACAID;

	public string GDIPLJIOMPE => NMFABOJBEAO;

	public uint BLHPDIBIPOF => GFENACAENJO;

	public JPKBLHJDOAI PJBHCOIIBAN => JPLNIBLBCOI;

	public JPKBLHJDOAI IGAGFKDJOHD => IALEONHLMBI;

	public RepeatedField<uint> PBBLNJONGKH => JFHGPAIMHEA;

	public JPKBLHJDOAI JPNFBCHHAEP => AFCIHDJEGDC;

	public JPKBLHJDOAI COHDKHLEJFA => JBCBCEFCIMI;

	public string ANDBLMGOCOF => AMKIAMGCGBO;

	public string AGIAEBKPEIM => NLDIEBOKMDP;

	public string AONOBFFFPFK => EAFGFACGJOP;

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
		if (GAEKPJBBIHG != null)
		{
			num ^= CJADEOHLBJK.GetHashCode();
		}
		if (OHLLIMACAID.Length != 0)
		{
			num ^= OHLLIMACAID.GetHashCode();
		}
		if (NMFABOJBEAO.Length != 0)
		{
			num ^= NMFABOJBEAO.GetHashCode();
		}
		if (GFENACAENJO != 0)
		{
			num ^= GFENACAENJO.GetHashCode();
		}
		if (INOBOGDHJGP != null)
		{
			num ^= JPLNIBLBCOI.GetHashCode();
		}
		if (NFFJKNKNJFO != null)
		{
			num ^= IALEONHLMBI.GetHashCode();
		}
		num ^= OPEILNPJCOH.GetHashCode();
		if (KDHPLEGAJOF != null)
		{
			num ^= AFCIHDJEGDC.GetHashCode();
		}
		if (IINDJFLAJKA != null)
		{
			num ^= JBCBCEFCIMI.GetHashCode();
		}
		if (AMKIAMGCGBO.Length != 0)
		{
			num ^= AMKIAMGCGBO.GetHashCode();
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (EAFGFACGJOP.Length != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AODKIODEIAG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.GAEKPJBBIHG != null)
		{
			if (GAEKPJBBIHG == null)
			{
				GAEKPJBBIHG = new JPKBLHJDOAI();
			}
			CJADEOHLBJK.MergeFrom(FAGMGGJEEDO.CJADEOHLBJK);
		}
		if (FAGMGGJEEDO.OHLLIMACAID.Length != 0)
		{
			OHLLIMACAID = FAGMGGJEEDO.OHLLIMACAID;
		}
		if (FAGMGGJEEDO.NMFABOJBEAO.Length != 0)
		{
			NMFABOJBEAO = FAGMGGJEEDO.NMFABOJBEAO;
		}
		if (FAGMGGJEEDO.GFENACAENJO != 0)
		{
			GFENACAENJO = FAGMGGJEEDO.GFENACAENJO;
		}
		if (FAGMGGJEEDO.INOBOGDHJGP != null)
		{
			if (INOBOGDHJGP == null)
			{
				INOBOGDHJGP = new JPKBLHJDOAI();
			}
			JPLNIBLBCOI.MergeFrom(FAGMGGJEEDO.JPLNIBLBCOI);
		}
		if (FAGMGGJEEDO.NFFJKNKNJFO != null)
		{
			if (NFFJKNKNJFO == null)
			{
				NFFJKNKNJFO = new JPKBLHJDOAI();
			}
			IALEONHLMBI.MergeFrom(FAGMGGJEEDO.IALEONHLMBI);
		}
		OPEILNPJCOH.Add(FAGMGGJEEDO.OPEILNPJCOH);
		if (FAGMGGJEEDO.KDHPLEGAJOF != null)
		{
			if (KDHPLEGAJOF == null)
			{
				KDHPLEGAJOF = new JPKBLHJDOAI();
			}
			AFCIHDJEGDC.MergeFrom(FAGMGGJEEDO.AFCIHDJEGDC);
		}
		if (FAGMGGJEEDO.IINDJFLAJKA != null)
		{
			if (IINDJFLAJKA == null)
			{
				IINDJFLAJKA = new JPKBLHJDOAI();
			}
			JBCBCEFCIMI.MergeFrom(FAGMGGJEEDO.JBCBCEFCIMI);
		}
		if (FAGMGGJEEDO.AMKIAMGCGBO.Length != 0)
		{
			AMKIAMGCGBO = FAGMGGJEEDO.AMKIAMGCGBO;
		}
		if (FAGMGGJEEDO.NLDIEBOKMDP.Length != 0)
		{
			NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP.Length != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (GAEKPJBBIHG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CJADEOHLBJK);
		}
		if (OHLLIMACAID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OHLLIMACAID);
		}
		if (NMFABOJBEAO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NMFABOJBEAO);
		}
		if (GFENACAENJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GFENACAENJO);
		}
		if (INOBOGDHJGP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(JPLNIBLBCOI);
		}
		if (NFFJKNKNJFO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(IALEONHLMBI);
		}
		OPEILNPJCOH.WriteTo(PIDKCNDGKEF, CICJNAHKJPA);
		if (KDHPLEGAJOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(AFCIHDJEGDC);
		}
		if (IINDJFLAJKA != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(JBCBCEFCIMI);
		}
		if (AMKIAMGCGBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(AMKIAMGCGBO);
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(NLDIEBOKMDP);
		}
		if (EAFGFACGJOP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(EAFGFACGJOP);
		}
	}

	[DebuggerNonUserCode]
	public AODKIODEIAG(AODKIODEIAG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CJADEOHLBJK = ((FAGMGGJEEDO.GAEKPJBBIHG != null) ? FAGMGGJEEDO.CJADEOHLBJK.Clone() : null);
		LJJPNILODCJ = FAGMGGJEEDO.LJJPNILODCJ;
		BCAMJNMHOOL = FAGMGGJEEDO.BCAMJNMHOOL;
		OKPJFPILILG = FAGMGGJEEDO.OKPJFPILILG;
		JPLNIBLBCOI = ((FAGMGGJEEDO.INOBOGDHJGP != null) ? FAGMGGJEEDO.JPLNIBLBCOI.Clone() : null);
		IALEONHLMBI = ((FAGMGGJEEDO.NFFJKNKNJFO != null) ? FAGMGGJEEDO.IALEONHLMBI.Clone() : null);
		OPEILNPJCOH = FAGMGGJEEDO.OPEILNPJCOH.Clone();
		AFCIHDJEGDC = ((FAGMGGJEEDO.KDHPLEGAJOF != null) ? FAGMGGJEEDO.AFCIHDJEGDC.Clone() : null);
		JBCBCEFCIMI = ((FAGMGGJEEDO.IINDJFLAJKA != null) ? FAGMGGJEEDO.JBCBCEFCIMI.Clone() : null);
		HHLFIPHDDII = FAGMGGJEEDO.HHLFIPHDDII;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AODKIODEIAG);
	}

	[DebuggerNonUserCode]
	public AODKIODEIAG()
	{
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
				if (GAEKPJBBIHG == null)
				{
					GAEKPJBBIHG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GAEKPJBBIHG);
				break;
			case 34u:
				OHLLIMACAID = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NMFABOJBEAO = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				GFENACAENJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (INOBOGDHJGP == null)
				{
					INOBOGDHJGP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(INOBOGDHJGP);
				break;
			case 66u:
				if (NFFJKNKNJFO == null)
				{
					NFFJKNKNJFO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NFFJKNKNJFO);
				break;
			case 72u:
			case 74u:
				OPEILNPJCOH.AddEntriesFrom(NJLELAOLJLP, CICJNAHKJPA);
				break;
			case 82u:
				if (KDHPLEGAJOF == null)
				{
					KDHPLEGAJOF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KDHPLEGAJOF);
				break;
			case 90u:
				if (IINDJFLAJKA == null)
				{
					IINDJFLAJKA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IINDJFLAJKA);
				break;
			case 98u:
				AMKIAMGCGBO = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				NLDIEBOKMDP = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				EAFGFACGJOP = NJLELAOLJLP.ReadString();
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GAEKPJBBIHG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJADEOHLBJK);
		}
		if (OHLLIMACAID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OHLLIMACAID);
		}
		if (NMFABOJBEAO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NMFABOJBEAO);
		}
		if (GFENACAENJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFENACAENJO);
		}
		if (INOBOGDHJGP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPLNIBLBCOI);
		}
		if (NFFJKNKNJFO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IALEONHLMBI);
		}
		num += OPEILNPJCOH.CalculateSize(CICJNAHKJPA);
		if (KDHPLEGAJOF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFCIHDJEGDC);
		}
		if (IINDJFLAJKA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBCBCEFCIMI);
		}
		if (AMKIAMGCGBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMKIAMGCGBO);
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLDIEBOKMDP);
		}
		if (EAFGFACGJOP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EAFGFACGJOP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AODKIODEIAG FAGMGGJEEDO)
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
		if (!object.Equals(CJADEOHLBJK, FAGMGGJEEDO.CJADEOHLBJK))
		{
			return false;
		}
		if (OHLLIMACAID != FAGMGGJEEDO.OHLLIMACAID)
		{
			return false;
		}
		if (NMFABOJBEAO != FAGMGGJEEDO.NMFABOJBEAO)
		{
			return false;
		}
		if (GFENACAENJO != FAGMGGJEEDO.GFENACAENJO)
		{
			return false;
		}
		if (!object.Equals(JPLNIBLBCOI, FAGMGGJEEDO.JPLNIBLBCOI))
		{
			return false;
		}
		if (!object.Equals(IALEONHLMBI, FAGMGGJEEDO.IALEONHLMBI))
		{
			return false;
		}
		if (!OPEILNPJCOH.Equals(FAGMGGJEEDO.OPEILNPJCOH))
		{
			return false;
		}
		if (!object.Equals(AFCIHDJEGDC, FAGMGGJEEDO.AFCIHDJEGDC))
		{
			return false;
		}
		if (!object.Equals(JBCBCEFCIMI, FAGMGGJEEDO.JBCBCEFCIMI))
		{
			return false;
		}
		if (AMKIAMGCGBO != FAGMGGJEEDO.AMKIAMGCGBO)
		{
			return false;
		}
		if (NLDIEBOKMDP != FAGMGGJEEDO.NLDIEBOKMDP)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AODKIODEIAG Clone()
	{
		return new AODKIODEIAG(this);
	}
}
