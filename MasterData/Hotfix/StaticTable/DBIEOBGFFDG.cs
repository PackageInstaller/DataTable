using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBIEOBGFFDG : FNJFJGIKAEC, IMessage<DBIEOBGFFDG>, IMessage, IEquatable<DBIEOBGFFDG>, IDeepCloneable<DBIEOBGFFDG>
{
	private static readonly MessageParser<DBIEOBGFFDG> MMNJJHHIGGP = new MessageParser<DBIEOBGFFDG>(() => new DBIEOBGFFDG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOJHGJDIOPE = 2;

	private uint HIPAGHDILGI;

	public const int BCLEBPNDPHO = 3;

	private uint AJBKAKELCME;

	public const int DLIDOPPJGDH = 4;

	private static readonly FieldCodec<double> OLDJNFCDIOE = FieldCodec.ForDouble(34u);

	private readonly RepeatedField<double> HCBJODBMHIK = new RepeatedField<double>();

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 6;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int HMNCAPPDOFE = 8;

	private string NKHFFDAHEKF = "";

	public const int PHPFGHFMMCF = 9;

	private uint BEFOMCHIAHB;

	public const int BHJJDDJODEF = 10;

	private uint ONDELBKMKPM;

	public const int IIKELDLOOFM = 11;

	private uint IHHBEMMENOH;

	[DebuggerNonUserCode]
	public static MessageParser<DBIEOBGFFDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HBLOAPNMMHD
	{
		get
		{
			return AJBKAKELCME;
		}
		set
		{
			AJBKAKELCME = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> DDFILLABJKL => HCBJODBMHIK;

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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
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
	public string IJOFAHOPMDB
	{
		get
		{
			return NKHFFDAHEKF;
		}
		set
		{
			NKHFFDAHEKF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JDEJHDFJKHL
	{
		get
		{
			return BEFOMCHIAHB;
		}
		set
		{
			BEFOMCHIAHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PNCLEIDMINL
	{
		get
		{
			return ONDELBKMKPM;
		}
		set
		{
			ONDELBKMKPM = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HEOMBCLODDG => PLAOHFKOBNC;

	public uint ADEMDFIGFHB => HBLOAPNMMHD;

	public RepeatedField<double> BLBAOLKJKLI => DDFILLABJKL;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string CJAIBODBONG => IJOFAHOPMDB;

	public uint CDGJHGFFKEB => JDEJHDFJKHL;

	public uint EOKJPKGMDDH => PNCLEIDMINL;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBIEOBGFFDG);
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
		if (HBLOAPNMMHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLOAPNMMHD);
		}
		num += HCBJODBMHIK.CalculateSize(OLDJNFCDIOE);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IJOFAHOPMDB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJOFAHOPMDB);
		}
		if (JDEJHDFJKHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDEJHDFJKHL);
		}
		if (PNCLEIDMINL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNCLEIDMINL);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DBIEOBGFFDG FAGMGGJEEDO)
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
		if (HBLOAPNMMHD != FAGMGGJEEDO.HBLOAPNMMHD)
		{
			return false;
		}
		if (!HCBJODBMHIK.Equals(FAGMGGJEEDO.HCBJODBMHIK))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IJOFAHOPMDB != FAGMGGJEEDO.IJOFAHOPMDB)
		{
			return false;
		}
		if (JDEJHDFJKHL != FAGMGGJEEDO.JDEJHDFJKHL)
		{
			return false;
		}
		if (PNCLEIDMINL != FAGMGGJEEDO.PNCLEIDMINL)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		return true;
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
				HBLOAPNMMHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 33u:
			case 34u:
				HCBJODBMHIK.AddEntriesFrom(NJLELAOLJLP, OLDJNFCDIOE);
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				IJOFAHOPMDB = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JDEJHDFJKHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PNCLEIDMINL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DBIEOBGFFDG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBIEOBGFFDG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.HBLOAPNMMHD != 0)
		{
			HBLOAPNMMHD = FAGMGGJEEDO.HBLOAPNMMHD;
		}
		HCBJODBMHIK.Add(FAGMGGJEEDO.HCBJODBMHIK);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.IJOFAHOPMDB.Length != 0)
		{
			IJOFAHOPMDB = FAGMGGJEEDO.IJOFAHOPMDB;
		}
		if (FAGMGGJEEDO.JDEJHDFJKHL != 0)
		{
			JDEJHDFJKHL = FAGMGGJEEDO.JDEJHDFJKHL;
		}
		if (FAGMGGJEEDO.PNCLEIDMINL != 0)
		{
			PNCLEIDMINL = FAGMGGJEEDO.PNCLEIDMINL;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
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
		if (HBLOAPNMMHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HBLOAPNMMHD);
		}
		HCBJODBMHIK.WriteTo(PIDKCNDGKEF, OLDJNFCDIOE);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IJOFAHOPMDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IJOFAHOPMDB);
		}
		if (JDEJHDFJKHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JDEJHDFJKHL);
		}
		if (PNCLEIDMINL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PNCLEIDMINL);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
	}

	[DebuggerNonUserCode]
	public DBIEOBGFFDG Clone()
	{
		return new DBIEOBGFFDG(this);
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
		if (HBLOAPNMMHD != 0)
		{
			num ^= HBLOAPNMMHD.GetHashCode();
		}
		num ^= HCBJODBMHIK.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IJOFAHOPMDB.Length != 0)
		{
			num ^= IJOFAHOPMDB.GetHashCode();
		}
		if (JDEJHDFJKHL != 0)
		{
			num ^= JDEJHDFJKHL.GetHashCode();
		}
		if (PNCLEIDMINL != 0)
		{
			num ^= PNCLEIDMINL.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		return num;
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
	public DBIEOBGFFDG(DBIEOBGFFDG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HIPAGHDILGI = FAGMGGJEEDO.HIPAGHDILGI;
		AJBKAKELCME = FAGMGGJEEDO.AJBKAKELCME;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		NKHFFDAHEKF = FAGMGGJEEDO.NKHFFDAHEKF;
		BEFOMCHIAHB = FAGMGGJEEDO.BEFOMCHIAHB;
		ONDELBKMKPM = FAGMGGJEEDO.ONDELBKMKPM;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
	}
}
