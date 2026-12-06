using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AMBOBCBHDLA : FNJFJGIKAEC, IMessage<AMBOBCBHDLA>, IMessage, IEquatable<AMBOBCBHDLA>, IDeepCloneable<AMBOBCBHDLA>
{
	private static readonly MessageParser<AMBOBCBHDLA> MMNJJHHIGGP = new MessageParser<AMBOBCBHDLA>(() => new AMBOBCBHDLA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int DEPLMFEJPIN = 3;

	private string JIIJEHJOACL = "";

	public const int LOKJDLNMGME = 4;

	private string FAPELGCMILD = "";

	public const int PHNCBOKILEF = 5;

	private string ICEJGMCDNAD = "";

	public const int CDHAHFHMKMJ = 6;

	private string KAEDFKPDEKH = "";

	public const int OGPGKMDBDAD = 7;

	private string PKHNKEIKNFC = "";

	public const int APBOAEBEOGB = 8;

	private string PFBJECDJJGG = "";

	public const int LLMJCBECOLP = 9;

	private string EMCFGGHMOND = "";

	public const int KKNGHPDOJJP = 10;

	private string HFCHPDOGCFG = "";

	public const int PPFFKHEMNHK = 11;

	private string LLCBPIHHKBD = "";

	[DebuggerNonUserCode]
	public static MessageParser<AMBOBCBHDLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MapResourceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EAIHBDNBJDF
	{
		get
		{
			return JIIJEHJOACL;
		}
		set
		{
			JIIJEHJOACL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DLDENPJKBFL
	{
		get
		{
			return FAPELGCMILD;
		}
		set
		{
			FAPELGCMILD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string AILGAHHGJLM
	{
		get
		{
			return PKHNKEIKNFC;
		}
		set
		{
			PKHNKEIKNFC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IFPELGCADJL
	{
		get
		{
			return PFBJECDJJGG;
		}
		set
		{
			PFBJECDJJGG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IEDCOHHHLFK
	{
		get
		{
			return HFCHPDOGCFG;
		}
		set
		{
			HFCHPDOGCFG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DBDIEAPNOIE
	{
		get
		{
			return LLCBPIHHKBD;
		}
		set
		{
			LLCBPIHHKBD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string LOBIOAGBILB => EAIHBDNBJDF;

	public string GKGCJCCEELN => DLDENPJKBFL;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public string PJMEDMDCHGC => AILGAHHGJLM;

	public string GHBICGJGOAE => IFPELGCADJL;

	public string FEEFMPNHIOM => BGNGHDPGLFL;

	public string GBHHJDCNCLH => IEDCOHHHLFK;

	public string MAHJLANKDOE => DBDIEAPNOIE;

	[DebuggerNonUserCode]
	public AMBOBCBHDLA Clone()
	{
		return new AMBOBCBHDLA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMBOBCBHDLA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AMBOBCBHDLA(AMBOBCBHDLA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		JIIJEHJOACL = FAGMGGJEEDO.JIIJEHJOACL;
		FAPELGCMILD = FAGMGGJEEDO.FAPELGCMILD;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		PKHNKEIKNFC = FAGMGGJEEDO.PKHNKEIKNFC;
		PFBJECDJJGG = FAGMGGJEEDO.PFBJECDJJGG;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		HFCHPDOGCFG = FAGMGGJEEDO.HFCHPDOGCFG;
		LLCBPIHHKBD = FAGMGGJEEDO.LLCBPIHHKBD;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (EAIHBDNBJDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EAIHBDNBJDF);
		}
		if (DLDENPJKBFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLDENPJKBFL);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (AILGAHHGJLM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AILGAHHGJLM);
		}
		if (IFPELGCADJL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFPELGCADJL);
		}
		if (BGNGHDPGLFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGNGHDPGLFL);
		}
		if (IEDCOHHHLFK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEDCOHHHLFK);
		}
		if (DBDIEAPNOIE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DBDIEAPNOIE);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AMBOBCBHDLA()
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
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				EAIHBDNBJDF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				DLDENPJKBFL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				AILGAHHGJLM = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				IFPELGCADJL = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				IEDCOHHHLFK = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				DBDIEAPNOIE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMBOBCBHDLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.EAIHBDNBJDF.Length != 0)
			{
				EAIHBDNBJDF = FAGMGGJEEDO.EAIHBDNBJDF;
			}
			if (FAGMGGJEEDO.DLDENPJKBFL.Length != 0)
			{
				DLDENPJKBFL = FAGMGGJEEDO.DLDENPJKBFL;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.AILGAHHGJLM.Length != 0)
			{
				AILGAHHGJLM = FAGMGGJEEDO.AILGAHHGJLM;
			}
			if (FAGMGGJEEDO.IFPELGCADJL.Length != 0)
			{
				IFPELGCADJL = FAGMGGJEEDO.IFPELGCADJL;
			}
			if (FAGMGGJEEDO.BGNGHDPGLFL.Length != 0)
			{
				BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
			}
			if (FAGMGGJEEDO.IEDCOHHHLFK.Length != 0)
			{
				IEDCOHHHLFK = FAGMGGJEEDO.IEDCOHHHLFK;
			}
			if (FAGMGGJEEDO.DBDIEAPNOIE.Length != 0)
			{
				DBDIEAPNOIE = FAGMGGJEEDO.DBDIEAPNOIE;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AMBOBCBHDLA FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (EAIHBDNBJDF != FAGMGGJEEDO.EAIHBDNBJDF)
		{
			return false;
		}
		if (DLDENPJKBFL != FAGMGGJEEDO.DLDENPJKBFL)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (AILGAHHGJLM != FAGMGGJEEDO.AILGAHHGJLM)
		{
			return false;
		}
		if (IFPELGCADJL != FAGMGGJEEDO.IFPELGCADJL)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (IEDCOHHHLFK != FAGMGGJEEDO.IEDCOHHHLFK)
		{
			return false;
		}
		if (DBDIEAPNOIE != FAGMGGJEEDO.DBDIEAPNOIE)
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (EAIHBDNBJDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EAIHBDNBJDF);
		}
		if (DLDENPJKBFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DLDENPJKBFL);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (AILGAHHGJLM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AILGAHHGJLM);
		}
		if (IFPELGCADJL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IFPELGCADJL);
		}
		if (BGNGHDPGLFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(BGNGHDPGLFL);
		}
		if (IEDCOHHHLFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(IEDCOHHHLFK);
		}
		if (DBDIEAPNOIE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(DBDIEAPNOIE);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (EAIHBDNBJDF.Length != 0)
		{
			num ^= EAIHBDNBJDF.GetHashCode();
		}
		if (DLDENPJKBFL.Length != 0)
		{
			num ^= DLDENPJKBFL.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (AILGAHHGJLM.Length != 0)
		{
			num ^= AILGAHHGJLM.GetHashCode();
		}
		if (IFPELGCADJL.Length != 0)
		{
			num ^= IFPELGCADJL.GetHashCode();
		}
		if (BGNGHDPGLFL.Length != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (IEDCOHHHLFK.Length != 0)
		{
			num ^= IEDCOHHHLFK.GetHashCode();
		}
		if (DBDIEAPNOIE.Length != 0)
		{
			num ^= DBDIEAPNOIE.GetHashCode();
		}
		return num;
	}
}
