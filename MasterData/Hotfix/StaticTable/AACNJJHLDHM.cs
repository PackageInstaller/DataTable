using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AACNJJHLDHM : FNJFJGIKAEC, IMessage<AACNJJHLDHM>, IMessage, IEquatable<AACNJJHLDHM>, IDeepCloneable<AACNJJHLDHM>
{
	private static readonly MessageParser<AACNJJHLDHM> MMNJJHHIGGP = new MessageParser<AACNJJHLDHM>(() => new AACNJJHLDHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int AFDLJKJACPF = 3;

	private uint ENKHHFMNEDH;

	public const int HGDPAEDOMCG = 4;

	private int NPLJLMHKGDE;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 6;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int JPINMEHJGPM = 8;

	private uint CGCOKGCHIBK;

	public const int MHEGMEFJIHE = 9;

	private JPKBLHJDOAI NKMLKEPJONH;

	public const int PIFOHCLBJGF = 10;

	private bool MHJJIDKKMGD;

	public const int AEFLNCGNPNG = 11;

	private uint KFFNMHBEAIC;

	[DebuggerNonUserCode]
	public static MessageParser<AACNJJHLDHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanIngameBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public int OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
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
	public uint GNDNFOOIMFD
	{
		get
		{
			return CGCOKGCHIBK;
		}
		set
		{
			CGCOKGCHIBK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AGLFKHJIKLJ
	{
		get
		{
			return NKMLKEPJONH;
		}
		set
		{
			NKMLKEPJONH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGHHDPMHDAG
	{
		get
		{
			return KFFNMHBEAIC;
		}
		set
		{
			KFFNMHBEAIC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint OCHPJOOGPJG => JECALPKCGAH;

	public int HKBKMKOIBMD => OIHOGHDOJED;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint KIAJINHPELL => GNDNFOOIMFD;

	public JPKBLHJDOAI IPKLIIIABPE => AGLFKHJIKLJ;

	public bool KKPPGNAGBME => AOJLKMGGJCD;

	public uint NMNEGHKEJHB => DGHHDPMHDAG;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (JECALPKCGAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
		}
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
		if (GNDNFOOIMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNDNFOOIMFD);
		}
		if (NKMLKEPJONH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AGLFKHJIKLJ);
		}
		if (AOJLKMGGJCD)
		{
			num += 2;
		}
		if (DGHHDPMHDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGHHDPMHDAG);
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
			case 16u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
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
			case 64u:
				GNDNFOOIMFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (NKMLKEPJONH == null)
				{
					NKMLKEPJONH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NKMLKEPJONH);
				break;
			case 80u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				DGHHDPMHDAG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AACNJJHLDHM(AACNJJHLDHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		CGCOKGCHIBK = FAGMGGJEEDO.CGCOKGCHIBK;
		AGLFKHJIKLJ = ((FAGMGGJEEDO.NKMLKEPJONH != null) ? FAGMGGJEEDO.AGLFKHJIKLJ.Clone() : null);
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		KFFNMHBEAIC = FAGMGGJEEDO.KFFNMHBEAIC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AACNJJHLDHM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AACNJJHLDHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.JECALPKCGAH != 0)
		{
			JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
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
		if (FAGMGGJEEDO.GNDNFOOIMFD != 0)
		{
			GNDNFOOIMFD = FAGMGGJEEDO.GNDNFOOIMFD;
		}
		if (FAGMGGJEEDO.NKMLKEPJONH != null)
		{
			if (NKMLKEPJONH == null)
			{
				NKMLKEPJONH = new JPKBLHJDOAI();
			}
			AGLFKHJIKLJ.MergeFrom(FAGMGGJEEDO.AGLFKHJIKLJ);
		}
		if (FAGMGGJEEDO.AOJLKMGGJCD)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.DGHHDPMHDAG != 0)
		{
			DGHHDPMHDAG = FAGMGGJEEDO.DGHHDPMHDAG;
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
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (JECALPKCGAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
		}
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
		if (GNDNFOOIMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GNDNFOOIMFD);
		}
		if (NKMLKEPJONH != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(AGLFKHJIKLJ);
		}
		if (AOJLKMGGJCD)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(AOJLKMGGJCD);
		}
		if (DGHHDPMHDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DGHHDPMHDAG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AACNJJHLDHM FAGMGGJEEDO)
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
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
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
		if (GNDNFOOIMFD != FAGMGGJEEDO.GNDNFOOIMFD)
		{
			return false;
		}
		if (!object.Equals(AGLFKHJIKLJ, FAGMGGJEEDO.AGLFKHJIKLJ))
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (DGHHDPMHDAG != FAGMGGJEEDO.DGHHDPMHDAG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (JECALPKCGAH != 0)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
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
		if (GNDNFOOIMFD != 0)
		{
			num ^= GNDNFOOIMFD.GetHashCode();
		}
		if (NKMLKEPJONH != null)
		{
			num ^= AGLFKHJIKLJ.GetHashCode();
		}
		if (AOJLKMGGJCD)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (DGHHDPMHDAG != 0)
		{
			num ^= DGHHDPMHDAG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AACNJJHLDHM()
	{
	}

	[DebuggerNonUserCode]
	public AACNJJHLDHM Clone()
	{
		return new AACNJJHLDHM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
