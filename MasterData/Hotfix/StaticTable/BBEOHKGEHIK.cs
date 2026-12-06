using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBEOHKGEHIK : FNJFJGIKAEC, IMessage<BBEOHKGEHIK>, IMessage, IEquatable<BBEOHKGEHIK>, IDeepCloneable<BBEOHKGEHIK>
{
	private static readonly MessageParser<BBEOHKGEHIK> MMNJJHHIGGP = new MessageParser<BBEOHKGEHIK>(() => new BBEOHKGEHIK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int EGIAKJGGBBB = 4;

	private bool GKBONIBNDGM;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int KNDINMILCII = 6;

	private string FFDJNOBDDCP = "";

	public const int FJMDEAPJPKJ = 7;

	private string BGFMBICFADL = "";

	public const int DIALLLCNGCD = 8;

	private static readonly FieldCodec<string> BIMGNFENKLH = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> BIMJGCACFJO = new RepeatedField<string>();

	public const int JBBNGGAIBFK = 9;

	private static readonly FieldCodec<string> AJBDFLEACPL = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> EMFHKNCHEKC = new RepeatedField<string>();

	public const int COHINFEDOFC = 10;

	private static readonly FieldCodec<uint> OFHFOFDDDPL = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> IKKIDILFFKF = new RepeatedField<uint>();

	public const int EJLCEFFNIAO = 11;

	private static readonly FieldCodec<uint> HMOFKCMMCOC = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> NGAEAAAGMCB = new RepeatedField<uint>();

	public const int JHNFLJGMLJN = 12;

	private static readonly FieldCodec<uint> COFJKPPEBCD = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> OCCELBOOKHD = new RepeatedField<uint>();

	public const int IIMCGKFPPBE = 13;

	private static readonly FieldCodec<uint> AKGFDJOHLFK = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> AOIADCKECLD = new RepeatedField<uint>();

	public const int HGDPAEDOMCG = 14;

	private static readonly FieldCodec<uint> OMOENGCFOMH = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> NPLJLMHKGDE = new RepeatedField<uint>();

	public const int ECAIIFFHGKB = 15;

	private uint PCBKOEMFCAH;

	[DebuggerNonUserCode]
	public static MessageParser<BBEOHKGEHIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovWeatherReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool JHJGNEGIBHF
	{
		get
		{
			return GKBONIBNDGM;
		}
		set
		{
			GKBONIBNDGM = value;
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
	public string JIEHPCAJDFJ
	{
		get
		{
			return FFDJNOBDDCP;
		}
		set
		{
			FFDJNOBDDCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FJCNJAFFBFO
	{
		get
		{
			return BGFMBICFADL;
		}
		set
		{
			BGFMBICFADL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> CMOCAPHKLIG => BIMJGCACFJO;

	[DebuggerNonUserCode]
	public RepeatedField<string> JBLHGHLEKLJ => EMFHKNCHEKC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CPODMGFBJJD => IKKIDILFFKF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LPIBKMGPEIM => NGAEAAAGMCB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FHGFCABIMMN => OCCELBOOKHD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GELHDHBHPED => AOIADCKECLD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OIHOGHDOJED => NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public uint KGFHPBMADND
	{
		get
		{
			return PCBKOEMFCAH;
		}
		set
		{
			PCBKOEMFCAH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public bool AAFNCIOBILO => JHJGNEGIBHF;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string MCLGABEEMAF => JIEHPCAJDFJ;

	public string OONFNEJFMIG => FJCNJAFFBFO;

	public RepeatedField<string> MCKBJFEHOHB => CMOCAPHKLIG;

	public RepeatedField<string> HPHPAHOKCIE => JBLHGHLEKLJ;

	public RepeatedField<uint> AGBDOHIGMLF => CPODMGFBJJD;

	public RepeatedField<uint> OHOGOGKPOKB => LPIBKMGPEIM;

	public RepeatedField<uint> MKLGCENPBKL => FHGFCABIMMN;

	public RepeatedField<uint> HJJGFLPGGFG => GELHDHBHPED;

	public RepeatedField<uint> HKBKMKOIBMD => OIHOGHDOJED;

	public uint IGFMMBDNPIB => KGFHPBMADND;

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
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (JHJGNEGIBHF)
		{
			num += 2;
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (JIEHPCAJDFJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JIEHPCAJDFJ);
		}
		if (FJCNJAFFBFO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJCNJAFFBFO);
		}
		num += BIMJGCACFJO.CalculateSize(BIMGNFENKLH);
		num += EMFHKNCHEKC.CalculateSize(AJBDFLEACPL);
		num += IKKIDILFFKF.CalculateSize(OFHFOFDDDPL);
		num += NGAEAAAGMCB.CalculateSize(HMOFKCMMCOC);
		num += OCCELBOOKHD.CalculateSize(COFJKPPEBCD);
		num += AOIADCKECLD.CalculateSize(AKGFDJOHLFK);
		num += NPLJLMHKGDE.CalculateSize(OMOENGCFOMH);
		if (KGFHPBMADND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGFHPBMADND);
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
			case 26u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				JHJGNEGIBHF = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				JIEHPCAJDFJ = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				FJCNJAFFBFO = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				BIMJGCACFJO.AddEntriesFrom(NJLELAOLJLP, BIMGNFENKLH);
				break;
			case 74u:
				EMFHKNCHEKC.AddEntriesFrom(NJLELAOLJLP, AJBDFLEACPL);
				break;
			case 80u:
			case 82u:
				IKKIDILFFKF.AddEntriesFrom(NJLELAOLJLP, OFHFOFDDDPL);
				break;
			case 88u:
			case 90u:
				NGAEAAAGMCB.AddEntriesFrom(NJLELAOLJLP, HMOFKCMMCOC);
				break;
			case 96u:
			case 98u:
				OCCELBOOKHD.AddEntriesFrom(NJLELAOLJLP, COFJKPPEBCD);
				break;
			case 104u:
			case 106u:
				AOIADCKECLD.AddEntriesFrom(NJLELAOLJLP, AKGFDJOHLFK);
				break;
			case 112u:
			case 114u:
				NPLJLMHKGDE.AddEntriesFrom(NJLELAOLJLP, OMOENGCFOMH);
				break;
			case 120u:
				KGFHPBMADND = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBEOHKGEHIK);
	}

	[DebuggerNonUserCode]
	public bool Equals(BBEOHKGEHIK FAGMGGJEEDO)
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
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (JHJGNEGIBHF != FAGMGGJEEDO.JHJGNEGIBHF)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (JIEHPCAJDFJ != FAGMGGJEEDO.JIEHPCAJDFJ)
		{
			return false;
		}
		if (FJCNJAFFBFO != FAGMGGJEEDO.FJCNJAFFBFO)
		{
			return false;
		}
		if (!BIMJGCACFJO.Equals(FAGMGGJEEDO.BIMJGCACFJO))
		{
			return false;
		}
		if (!EMFHKNCHEKC.Equals(FAGMGGJEEDO.EMFHKNCHEKC))
		{
			return false;
		}
		if (!IKKIDILFFKF.Equals(FAGMGGJEEDO.IKKIDILFFKF))
		{
			return false;
		}
		if (!NGAEAAAGMCB.Equals(FAGMGGJEEDO.NGAEAAAGMCB))
		{
			return false;
		}
		if (!OCCELBOOKHD.Equals(FAGMGGJEEDO.OCCELBOOKHD))
		{
			return false;
		}
		if (!AOIADCKECLD.Equals(FAGMGGJEEDO.AOIADCKECLD))
		{
			return false;
		}
		if (!NPLJLMHKGDE.Equals(FAGMGGJEEDO.NPLJLMHKGDE))
		{
			return false;
		}
		if (KGFHPBMADND != FAGMGGJEEDO.KGFHPBMADND)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BBEOHKGEHIK(BBEOHKGEHIK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		GKBONIBNDGM = FAGMGGJEEDO.GKBONIBNDGM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		FFDJNOBDDCP = FAGMGGJEEDO.FFDJNOBDDCP;
		BGFMBICFADL = FAGMGGJEEDO.BGFMBICFADL;
		BIMJGCACFJO = FAGMGGJEEDO.BIMJGCACFJO.Clone();
		EMFHKNCHEKC = FAGMGGJEEDO.EMFHKNCHEKC.Clone();
		IKKIDILFFKF = FAGMGGJEEDO.IKKIDILFFKF.Clone();
		NGAEAAAGMCB = FAGMGGJEEDO.NGAEAAAGMCB.Clone();
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD.Clone();
		AOIADCKECLD = FAGMGGJEEDO.AOIADCKECLD.Clone();
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE.Clone();
		PCBKOEMFCAH = FAGMGGJEEDO.PCBKOEMFCAH;
	}

	[DebuggerNonUserCode]
	public BBEOHKGEHIK Clone()
	{
		return new BBEOHKGEHIK(this);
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
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (JHJGNEGIBHF)
		{
			num ^= JHJGNEGIBHF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (JIEHPCAJDFJ.Length != 0)
		{
			num ^= JIEHPCAJDFJ.GetHashCode();
		}
		if (FJCNJAFFBFO.Length != 0)
		{
			num ^= FJCNJAFFBFO.GetHashCode();
		}
		num ^= BIMJGCACFJO.GetHashCode();
		num ^= EMFHKNCHEKC.GetHashCode();
		num ^= IKKIDILFFKF.GetHashCode();
		num ^= NGAEAAAGMCB.GetHashCode();
		num ^= OCCELBOOKHD.GetHashCode();
		num ^= AOIADCKECLD.GetHashCode();
		num ^= NPLJLMHKGDE.GetHashCode();
		if (KGFHPBMADND != 0)
		{
			num ^= KGFHPBMADND.GetHashCode();
		}
		return num;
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
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (JHJGNEGIBHF)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JHJGNEGIBHF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (JIEHPCAJDFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JIEHPCAJDFJ);
		}
		if (FJCNJAFFBFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(FJCNJAFFBFO);
		}
		BIMJGCACFJO.WriteTo(PIDKCNDGKEF, BIMGNFENKLH);
		EMFHKNCHEKC.WriteTo(PIDKCNDGKEF, AJBDFLEACPL);
		IKKIDILFFKF.WriteTo(PIDKCNDGKEF, OFHFOFDDDPL);
		NGAEAAAGMCB.WriteTo(PIDKCNDGKEF, HMOFKCMMCOC);
		OCCELBOOKHD.WriteTo(PIDKCNDGKEF, COFJKPPEBCD);
		AOIADCKECLD.WriteTo(PIDKCNDGKEF, AKGFDJOHLFK);
		NPLJLMHKGDE.WriteTo(PIDKCNDGKEF, OMOENGCFOMH);
		if (KGFHPBMADND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(KGFHPBMADND);
		}
	}

	[DebuggerNonUserCode]
	public BBEOHKGEHIK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBEOHKGEHIK FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.JHJGNEGIBHF)
		{
			JHJGNEGIBHF = FAGMGGJEEDO.JHJGNEGIBHF;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.JIEHPCAJDFJ.Length != 0)
		{
			JIEHPCAJDFJ = FAGMGGJEEDO.JIEHPCAJDFJ;
		}
		if (FAGMGGJEEDO.FJCNJAFFBFO.Length != 0)
		{
			FJCNJAFFBFO = FAGMGGJEEDO.FJCNJAFFBFO;
		}
		BIMJGCACFJO.Add(FAGMGGJEEDO.BIMJGCACFJO);
		EMFHKNCHEKC.Add(FAGMGGJEEDO.EMFHKNCHEKC);
		IKKIDILFFKF.Add(FAGMGGJEEDO.IKKIDILFFKF);
		NGAEAAAGMCB.Add(FAGMGGJEEDO.NGAEAAAGMCB);
		OCCELBOOKHD.Add(FAGMGGJEEDO.OCCELBOOKHD);
		AOIADCKECLD.Add(FAGMGGJEEDO.AOIADCKECLD);
		NPLJLMHKGDE.Add(FAGMGGJEEDO.NPLJLMHKGDE);
		if (FAGMGGJEEDO.KGFHPBMADND != 0)
		{
			KGFHPBMADND = FAGMGGJEEDO.KGFHPBMADND;
		}
	}
}
