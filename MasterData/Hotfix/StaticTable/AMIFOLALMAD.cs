using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMIFOLALMAD : FNJFJGIKAEC, IMessage<AMIFOLALMAD>, IMessage, IEquatable<AMIFOLALMAD>, IDeepCloneable<AMIFOLALMAD>
{
	private static readonly MessageParser<AMIFOLALMAD> MMNJJHHIGGP = new MessageParser<AMIFOLALMAD>(() => new AMIFOLALMAD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IAFFMLBBAEC = 3;

	private uint KFCBPFLPOJO;

	public const int NLMIPDHFFCP = 4;

	private static readonly FieldCodec<uint> KBHODJGLGCN = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JPJDKHFKGNG = new RepeatedField<uint>();

	public const int JDLDKLKNKOC = 5;

	private EDGAMNNDCHF JHKDLEKAJKO;

	public const int IIKELDLOOFM = 6;

	private int IHHBEMMENOH;

	public const int KJHBGDILBAP = 7;

	private uint ECNGOEAFOEC;

	public const int KHJLDEGMBPK = 8;

	private uint NONADLJIBJH;

	public const int EKKDKBDEMCM = 9;

	private long GFILHINHPKD;

	public const int PGMKJJLIDKN = 10;

	private long NCMKPEIOGBH;

	public const int ODKOJNGEOPC = 11;

	private bool MHBENLJHMCO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint MEPOINDCEPE => JABNBEOGMJE;

	public RepeatedField<uint> OINKMJNEJLD => GOEBBCOMNFP;

	public EDGAMNNDCHF LKLPMOHMOJM => CCOJLPCHDJC;

	public int AKJFLNJEBCF => IDHNKHMOEHN;

	public uint CCPAKCDCOGK => JBALMEAODIK;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public long MNHAHNPNCGH => KAAJGHLDADN;

	public long DPNEGCDHJHI => ONICPOLHFEP;

	public bool MDDMEIPDLPC => EICEDDJLIED;

	[DebuggerNonUserCode]
	public static MessageParser<AMIFOLALMAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoresidetagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JABNBEOGMJE
	{
		get
		{
			return KFCBPFLPOJO;
		}
		set
		{
			KFCBPFLPOJO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GOEBBCOMNFP => JPJDKHFKGNG;

	[DebuggerNonUserCode]
	public EDGAMNNDCHF CCOJLPCHDJC
	{
		get
		{
			return JHKDLEKAJKO;
		}
		set
		{
			JHKDLEKAJKO = value;
		}
	}

	[DebuggerNonUserCode]
	public int IDHNKHMOEHN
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
	public uint JBALMEAODIK
	{
		get
		{
			return ECNGOEAFOEC;
		}
		set
		{
			ECNGOEAFOEC = value;
		}
	}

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
	public long KAAJGHLDADN
	{
		get
		{
			return GFILHINHPKD;
		}
		set
		{
			GFILHINHPKD = value;
		}
	}

	[DebuggerNonUserCode]
	public long ONICPOLHFEP
	{
		get
		{
			return NCMKPEIOGBH;
		}
		set
		{
			NCMKPEIOGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EICEDDJLIED
	{
		get
		{
			return MHBENLJHMCO;
		}
		set
		{
			MHBENLJHMCO = value;
		}
	}

	[DebuggerNonUserCode]
	public AMIFOLALMAD Clone()
	{
		return new AMIFOLALMAD(this);
	}

	[DebuggerNonUserCode]
	public AMIFOLALMAD()
	{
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
		if (JABNBEOGMJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JABNBEOGMJE);
		}
		JPJDKHFKGNG.WriteTo(PIDKCNDGKEF, KBHODJGLGCN);
		if (CCOJLPCHDJC != EDGAMNNDCHF.None)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)CCOJLPCHDJC);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IDHNKHMOEHN);
		}
		if (JBALMEAODIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JBALMEAODIK);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (KAAJGHLDADN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(KAAJGHLDADN);
		}
		if (ONICPOLHFEP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt64(ONICPOLHFEP);
		}
		if (EICEDDJLIED)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(EICEDDJLIED);
		}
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				JABNBEOGMJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				JPJDKHFKGNG.AddEntriesFrom(NJLELAOLJLP, KBHODJGLGCN);
				break;
			case 40u:
				JHKDLEKAJKO = (EDGAMNNDCHF)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				JBALMEAODIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KAAJGHLDADN = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				ONICPOLHFEP = NJLELAOLJLP.ReadInt64();
				break;
			case 88u:
				EICEDDJLIED = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AMIFOLALMAD(AMIFOLALMAD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KFCBPFLPOJO = FAGMGGJEEDO.KFCBPFLPOJO;
		JPJDKHFKGNG = FAGMGGJEEDO.JPJDKHFKGNG.Clone();
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		ECNGOEAFOEC = FAGMGGJEEDO.ECNGOEAFOEC;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		GFILHINHPKD = FAGMGGJEEDO.GFILHINHPKD;
		NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
		MHBENLJHMCO = FAGMGGJEEDO.MHBENLJHMCO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMIFOLALMAD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.JABNBEOGMJE != 0)
		{
			JABNBEOGMJE = FAGMGGJEEDO.JABNBEOGMJE;
		}
		JPJDKHFKGNG.Add(FAGMGGJEEDO.JPJDKHFKGNG);
		if (FAGMGGJEEDO.CCOJLPCHDJC != EDGAMNNDCHF.None)
		{
			CCOJLPCHDJC = FAGMGGJEEDO.CCOJLPCHDJC;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.JBALMEAODIK != 0)
		{
			JBALMEAODIK = FAGMGGJEEDO.JBALMEAODIK;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.KAAJGHLDADN != 0L)
		{
			KAAJGHLDADN = FAGMGGJEEDO.KAAJGHLDADN;
		}
		if (FAGMGGJEEDO.ONICPOLHFEP != 0L)
		{
			ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
		}
		if (FAGMGGJEEDO.EICEDDJLIED)
		{
			EICEDDJLIED = FAGMGGJEEDO.EICEDDJLIED;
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
		if (JABNBEOGMJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JABNBEOGMJE);
		}
		num += JPJDKHFKGNG.CalculateSize(KBHODJGLGCN);
		if (CCOJLPCHDJC != EDGAMNNDCHF.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CCOJLPCHDJC);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDHNKHMOEHN);
		}
		if (JBALMEAODIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBALMEAODIK);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (KAAJGHLDADN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KAAJGHLDADN);
		}
		if (ONICPOLHFEP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ONICPOLHFEP);
		}
		if (EICEDDJLIED)
		{
			num += 2;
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
		if (JABNBEOGMJE != 0)
		{
			num ^= JABNBEOGMJE.GetHashCode();
		}
		num ^= JPJDKHFKGNG.GetHashCode();
		if (CCOJLPCHDJC != EDGAMNNDCHF.None)
		{
			num ^= CCOJLPCHDJC.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JBALMEAODIK != 0)
		{
			num ^= JBALMEAODIK.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (KAAJGHLDADN != 0L)
		{
			num ^= KAAJGHLDADN.GetHashCode();
		}
		if (ONICPOLHFEP != 0L)
		{
			num ^= ONICPOLHFEP.GetHashCode();
		}
		if (EICEDDJLIED)
		{
			num ^= EICEDDJLIED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMIFOLALMAD);
	}

	[DebuggerNonUserCode]
	public bool Equals(AMIFOLALMAD FAGMGGJEEDO)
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
		if (JABNBEOGMJE != FAGMGGJEEDO.JABNBEOGMJE)
		{
			return false;
		}
		if (!JPJDKHFKGNG.Equals(FAGMGGJEEDO.JPJDKHFKGNG))
		{
			return false;
		}
		if (CCOJLPCHDJC != FAGMGGJEEDO.CCOJLPCHDJC)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JBALMEAODIK != FAGMGGJEEDO.JBALMEAODIK)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (KAAJGHLDADN != FAGMGGJEEDO.KAAJGHLDADN)
		{
			return false;
		}
		if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
		{
			return false;
		}
		if (EICEDDJLIED != FAGMGGJEEDO.EICEDDJLIED)
		{
			return false;
		}
		return true;
	}
}
