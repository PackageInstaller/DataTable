using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KBAHJBOMBKH : FNJFJGIKAEC, IMessage<KBAHJBOMBKH>, IMessage, IEquatable<KBAHJBOMBKH>, IDeepCloneable<KBAHJBOMBKH>, OCKHJIPBLAO
{
	private static readonly MessageParser<KBAHJBOMBKH> MMNJJHHIGGP = new MessageParser<KBAHJBOMBKH>(() => new KBAHJBOMBKH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private int GCMIOPOCHGH;

	public const int ENKEAJJFBOI = 3;

	private string LMEHGECIPPP = "";

	public const int FIJKEADNJBO = 4;

	private string AGFPKLOIAOG = "";

	public const int PCKCPNDBNHK = 5;

	private string FOKDHFKODLH = "";

	public const int DKFIAJDJHCL = 6;

	private string PANLKIMIMGJ = "";

	public const int KLFMELOOHKA = 7;

	private uint KNNHIHCMPNA;

	public const int BLPCLJOMIFF = 8;

	private uint GOANGODKIFA;

	public const int HGDPAEDOMCG = 9;

	private uint NPLJLMHKGDE;

	public const int CDHAHFHMKMJ = 10;

	private string KAEDFKPDEKH = "";

	public const int IIKELDLOOFM = 11;

	private int IHHBEMMENOH;

	public const int KPKNHBOFNKJ = 12;

	private string ICBMAKDANBF = "";

	public const int PMIFJLKFFFP = 13;

	private uint BKMMHCIFCLD;

	[DebuggerNonUserCode]
	public static MessageParser<KBAHJBOMBKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AdjutantConversationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NLCEOGLCJCH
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
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OCLGAMHMAMM
	{
		get
		{
			return AGFPKLOIAOG;
		}
		set
		{
			AGFPKLOIAOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EBPJAOCPGBJ
	{
		get
		{
			return FOKDHFKODLH;
		}
		set
		{
			FOKDHFKODLH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CGCDJOMIFGI
	{
		get
		{
			return PANLKIMIMGJ;
		}
		set
		{
			PANLKIMIMGJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GHBNDDGOCID
	{
		get
		{
			return KNNHIHCMPNA;
		}
		set
		{
			KNNHIHCMPNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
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
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KEICILLHIPD
	{
		get
		{
			return BKMMHCIFCLD;
		}
		set
		{
			BKMMHCIFCLD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string GODFIOMHMEF => OCLGAMHMAMM;

	public string ADIPGJBKMOP => EBPJAOCPGBJ;

	public string FJLELIJPHCB => CGCDJOMIFGI;

	public uint LJEMAIMNAII => GHBNDDGOCID;

	public uint EJEAFLAIJLG => JODMODJEBCG;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public int AKJFLNJEBCF => IDHNKHMOEHN;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public uint LBKFBNMGOPL => KEICILLHIPD;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (OCLGAMHMAMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCLGAMHMAMM);
		}
		if (EBPJAOCPGBJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBPJAOCPGBJ);
		}
		if (CGCDJOMIFGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGCDJOMIFGI);
		}
		if (GHBNDDGOCID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHBNDDGOCID);
		}
		if (JODMODJEBCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODMODJEBCG);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDHNKHMOEHN);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		if (KEICILLHIPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEICILLHIPD);
		}
		return num;
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBAHJBOMBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.OCLGAMHMAMM.Length != 0)
			{
				OCLGAMHMAMM = FAGMGGJEEDO.OCLGAMHMAMM;
			}
			if (FAGMGGJEEDO.EBPJAOCPGBJ.Length != 0)
			{
				EBPJAOCPGBJ = FAGMGGJEEDO.EBPJAOCPGBJ;
			}
			if (FAGMGGJEEDO.CGCDJOMIFGI.Length != 0)
			{
				CGCDJOMIFGI = FAGMGGJEEDO.CGCDJOMIFGI;
			}
			if (FAGMGGJEEDO.GHBNDDGOCID != 0)
			{
				GHBNDDGOCID = FAGMGGJEEDO.GHBNDDGOCID;
			}
			if (FAGMGGJEEDO.JODMODJEBCG != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
			{
				IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
			if (FAGMGGJEEDO.KEICILLHIPD != 0)
			{
				KEICILLHIPD = FAGMGGJEEDO.KEICILLHIPD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBAHJBOMBKH);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KBAHJBOMBKH(KBAHJBOMBKH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		AGFPKLOIAOG = FAGMGGJEEDO.AGFPKLOIAOG;
		FOKDHFKODLH = FAGMGGJEEDO.FOKDHFKODLH;
		PANLKIMIMGJ = FAGMGGJEEDO.PANLKIMIMGJ;
		KNNHIHCMPNA = FAGMGGJEEDO.KNNHIHCMPNA;
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		BKMMHCIFCLD = FAGMGGJEEDO.BKMMHCIFCLD;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				OCLGAMHMAMM = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				EBPJAOCPGBJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CGCDJOMIFGI = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				GHBNDDGOCID = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JODMODJEBCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadInt32();
				break;
			case 98u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 104u:
				KEICILLHIPD = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (OCLGAMHMAMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OCLGAMHMAMM);
		}
		if (EBPJAOCPGBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(EBPJAOCPGBJ);
		}
		if (CGCDJOMIFGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CGCDJOMIFGI);
		}
		if (GHBNDDGOCID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GHBNDDGOCID);
		}
		if (JODMODJEBCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JODMODJEBCG);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(IDHNKHMOEHN);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		if (KEICILLHIPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(KEICILLHIPD);
		}
	}

	[DebuggerNonUserCode]
	public KBAHJBOMBKH()
	{
	}

	[DebuggerNonUserCode]
	public KBAHJBOMBKH Clone()
	{
		return new KBAHJBOMBKH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (OCLGAMHMAMM.Length != 0)
		{
			num ^= OCLGAMHMAMM.GetHashCode();
		}
		if (EBPJAOCPGBJ.Length != 0)
		{
			num ^= EBPJAOCPGBJ.GetHashCode();
		}
		if (CGCDJOMIFGI.Length != 0)
		{
			num ^= CGCDJOMIFGI.GetHashCode();
		}
		if (GHBNDDGOCID != 0)
		{
			num ^= GHBNDDGOCID.GetHashCode();
		}
		if (JODMODJEBCG != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (KEICILLHIPD != 0)
		{
			num ^= KEICILLHIPD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBAHJBOMBKH FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (OCLGAMHMAMM != FAGMGGJEEDO.OCLGAMHMAMM)
		{
			return false;
		}
		if (EBPJAOCPGBJ != FAGMGGJEEDO.EBPJAOCPGBJ)
		{
			return false;
		}
		if (CGCDJOMIFGI != FAGMGGJEEDO.CGCDJOMIFGI)
		{
			return false;
		}
		if (GHBNDDGOCID != FAGMGGJEEDO.GHBNDDGOCID)
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (KEICILLHIPD != FAGMGGJEEDO.KEICILLHIPD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
