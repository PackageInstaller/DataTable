using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCDAEJGNEIG : FNJFJGIKAEC, IMessage<NCDAEJGNEIG>, IMessage, IEquatable<NCDAEJGNEIG>, IDeepCloneable<NCDAEJGNEIG>
{
	private static readonly MessageParser<NCDAEJGNEIG> MMNJJHHIGGP = new MessageParser<NCDAEJGNEIG>(() => new NCDAEJGNEIG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFADHNBDPJG = 2;

	private uint JNICIMIGKBB;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int MIEBABELOLP = 4;

	private string PKFGLLHOABE = "";

	public const int LHJHACECOLI = 5;

	private string LHHAJFIJJEM = "";

	public const int BKLKHNPLBJN = 6;

	private static readonly MapField<uint, uint>.Codec HODJKKNCCPC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CGFFHJIADMH = new MapField<uint, uint>();

	public const int MKNJPPLDPLJ = 7;

	private string POBOEEDFEMM = "";

	public const int FJFBFCGEGBH = 8;

	private uint LPEOAKDGOMC;

	public const int MELLACLEJDC = 9;

	private uint EINHOMMAFMK;

	public const int OFKJFHPCGIK = 10;

	private uint FLNBBFMKILD;

	public const int EBDMDAFDAEH = 11;

	private uint FCNCGLLDJGO;

	[DebuggerNonUserCode]
	public static MessageParser<NCDAEJGNEIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AppointmentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LGBMOCKHPPK
	{
		get
		{
			return JNICIMIGKBB;
		}
		set
		{
			JNICIMIGKBB = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFLDMCBPHEA
	{
		get
		{
			return PKFGLLHOABE;
		}
		set
		{
			PKFGLLHOABE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MCBCOCPFDOG
	{
		get
		{
			return LHHAJFIJJEM;
		}
		set
		{
			LHHAJFIJJEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PPELGCHPAEG => CGFFHJIADMH;

	[DebuggerNonUserCode]
	public string EKKMOGACKGD
	{
		get
		{
			return POBOEEDFEMM;
		}
		set
		{
			POBOEEDFEMM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PCLLBENBLEK
	{
		get
		{
			return LPEOAKDGOMC;
		}
		set
		{
			LPEOAKDGOMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BIFKNLHBEGJ
	{
		get
		{
			return EINHOMMAFMK;
		}
		set
		{
			EINHOMMAFMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLONONMPEDJ
	{
		get
		{
			return FLNBBFMKILD;
		}
		set
		{
			FLNBBFMKILD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKHKCIHDACJ
	{
		get
		{
			return FCNCGLLDJGO;
		}
		set
		{
			FCNCGLLDJGO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FOGDIBMDJPB => LGBMOCKHPPK;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string KAJOOPAHFKE => AFLDMCBPHEA;

	public string PNPJOMIPCBD => MCBCOCPFDOG;

	public MapField<uint, uint> CEMLGMDFJJK => PPELGCHPAEG;

	public string NCJCMIBPDLF => EKKMOGACKGD;

	public uint OLCDDAIOBHC => PCLLBENBLEK;

	public uint HIPFOIAGPJF => BIFKNLHBEGJ;

	public uint AGELEMNMBKM => HLONONMPEDJ;

	public uint GHGBLEMDDIL => DKHKCIHDACJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NCDAEJGNEIG()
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
				LGBMOCKHPPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				AFLDMCBPHEA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MCBCOCPFDOG = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CGFFHJIADMH.AddEntriesFrom(NJLELAOLJLP, HODJKKNCCPC);
				break;
			case 58u:
				EKKMOGACKGD = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				PCLLBENBLEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BIFKNLHBEGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HLONONMPEDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				DKHKCIHDACJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NCDAEJGNEIG FAGMGGJEEDO)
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
		if (LGBMOCKHPPK != FAGMGGJEEDO.LGBMOCKHPPK)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (AFLDMCBPHEA != FAGMGGJEEDO.AFLDMCBPHEA)
		{
			return false;
		}
		if (MCBCOCPFDOG != FAGMGGJEEDO.MCBCOCPFDOG)
		{
			return false;
		}
		if (!PPELGCHPAEG.Equals(FAGMGGJEEDO.PPELGCHPAEG))
		{
			return false;
		}
		if (EKKMOGACKGD != FAGMGGJEEDO.EKKMOGACKGD)
		{
			return false;
		}
		if (PCLLBENBLEK != FAGMGGJEEDO.PCLLBENBLEK)
		{
			return false;
		}
		if (BIFKNLHBEGJ != FAGMGGJEEDO.BIFKNLHBEGJ)
		{
			return false;
		}
		if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
		{
			return false;
		}
		if (DKHKCIHDACJ != FAGMGGJEEDO.DKHKCIHDACJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NCDAEJGNEIG(NCDAEJGNEIG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JNICIMIGKBB = FAGMGGJEEDO.JNICIMIGKBB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		PKFGLLHOABE = FAGMGGJEEDO.PKFGLLHOABE;
		LHHAJFIJJEM = FAGMGGJEEDO.LHHAJFIJJEM;
		CGFFHJIADMH = FAGMGGJEEDO.CGFFHJIADMH.Clone();
		POBOEEDFEMM = FAGMGGJEEDO.POBOEEDFEMM;
		LPEOAKDGOMC = FAGMGGJEEDO.LPEOAKDGOMC;
		EINHOMMAFMK = FAGMGGJEEDO.EINHOMMAFMK;
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
		FCNCGLLDJGO = FAGMGGJEEDO.FCNCGLLDJGO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LGBMOCKHPPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LGBMOCKHPPK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (AFLDMCBPHEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AFLDMCBPHEA);
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MCBCOCPFDOG);
		}
		CGFFHJIADMH.WriteTo(PIDKCNDGKEF, HODJKKNCCPC);
		if (EKKMOGACKGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(EKKMOGACKGD);
		}
		if (PCLLBENBLEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PCLLBENBLEK);
		}
		if (BIFKNLHBEGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BIFKNLHBEGJ);
		}
		if (HLONONMPEDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HLONONMPEDJ);
		}
		if (DKHKCIHDACJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DKHKCIHDACJ);
		}
	}

	[DebuggerNonUserCode]
	public NCDAEJGNEIG Clone()
	{
		return new NCDAEJGNEIG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCDAEJGNEIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LGBMOCKHPPK != 0)
			{
				LGBMOCKHPPK = FAGMGGJEEDO.LGBMOCKHPPK;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.AFLDMCBPHEA.Length != 0)
			{
				AFLDMCBPHEA = FAGMGGJEEDO.AFLDMCBPHEA;
			}
			if (FAGMGGJEEDO.MCBCOCPFDOG.Length != 0)
			{
				MCBCOCPFDOG = FAGMGGJEEDO.MCBCOCPFDOG;
			}
			CGFFHJIADMH.Add(FAGMGGJEEDO.CGFFHJIADMH);
			if (FAGMGGJEEDO.EKKMOGACKGD.Length != 0)
			{
				EKKMOGACKGD = FAGMGGJEEDO.EKKMOGACKGD;
			}
			if (FAGMGGJEEDO.PCLLBENBLEK != 0)
			{
				PCLLBENBLEK = FAGMGGJEEDO.PCLLBENBLEK;
			}
			if (FAGMGGJEEDO.BIFKNLHBEGJ != 0)
			{
				BIFKNLHBEGJ = FAGMGGJEEDO.BIFKNLHBEGJ;
			}
			if (FAGMGGJEEDO.HLONONMPEDJ != 0)
			{
				HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
			}
			if (FAGMGGJEEDO.DKHKCIHDACJ != 0)
			{
				DKHKCIHDACJ = FAGMGGJEEDO.DKHKCIHDACJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LGBMOCKHPPK != 0)
		{
			num ^= LGBMOCKHPPK.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (AFLDMCBPHEA.Length != 0)
		{
			num ^= AFLDMCBPHEA.GetHashCode();
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			num ^= MCBCOCPFDOG.GetHashCode();
		}
		num ^= PPELGCHPAEG.GetHashCode();
		if (EKKMOGACKGD.Length != 0)
		{
			num ^= EKKMOGACKGD.GetHashCode();
		}
		if (PCLLBENBLEK != 0)
		{
			num ^= PCLLBENBLEK.GetHashCode();
		}
		if (BIFKNLHBEGJ != 0)
		{
			num ^= BIFKNLHBEGJ.GetHashCode();
		}
		if (HLONONMPEDJ != 0)
		{
			num ^= HLONONMPEDJ.GetHashCode();
		}
		if (DKHKCIHDACJ != 0)
		{
			num ^= DKHKCIHDACJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LGBMOCKHPPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGBMOCKHPPK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (AFLDMCBPHEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFLDMCBPHEA);
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCBCOCPFDOG);
		}
		num += CGFFHJIADMH.CalculateSize(HODJKKNCCPC);
		if (EKKMOGACKGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKKMOGACKGD);
		}
		if (PCLLBENBLEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCLLBENBLEK);
		}
		if (BIFKNLHBEGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIFKNLHBEGJ);
		}
		if (HLONONMPEDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLONONMPEDJ);
		}
		if (DKHKCIHDACJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKHKCIHDACJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCDAEJGNEIG);
	}
}
