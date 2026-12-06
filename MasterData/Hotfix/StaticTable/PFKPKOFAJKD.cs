using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFKPKOFAJKD : FNJFJGIKAEC, IMessage<PFKPKOFAJKD>, IMessage, IEquatable<PFKPKOFAJKD>, IDeepCloneable<PFKPKOFAJKD>
{
	private static readonly MessageParser<PFKPKOFAJKD> MMNJJHHIGGP = new MessageParser<PFKPKOFAJKD>(() => new PFKPKOFAJKD());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int EKKEDBFIKGE = 3;

	private string NMCKHHEHOPN = "";

	public const int MMHNFDCMKDN = 4;

	private string CMBOJOHOIEB = "";

	public const int KEIKMOLJBIH = 5;

	private string DEKCGOBKGFH = "";

	public const int JEBDKBOCPML = 6;

	private string KKMIFIJCNMD = "";

	public const int OHDLDDKACKN = 7;

	private static readonly FieldCodec<int> ABKHCAMOHPO = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> OHEKKFEFIIN = new RepeatedField<int>();

	public const int PHNCBOKILEF = 8;

	private string ICEJGMCDNAD = "";

	public const int LHFBCFLANGA = 9;

	private string OCJHPGMHDAP = "";

	public const int PNDDKLPIDGB = 10;

	private string JIMJGLLFHHO = "";

	public const int FFFFCGNCPPF = 11;

	private static readonly FieldCodec<int> BAEBEMKOGJD = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> GNLDBOBBHFM = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PFKPKOFAJKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessProjectileReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public string LGEPJHGGNLH
	{
		get
		{
			return NMCKHHEHOPN;
		}
		set
		{
			NMCKHHEHOPN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BEDLJENLOCG
	{
		get
		{
			return CMBOJOHOIEB;
		}
		set
		{
			CMBOJOHOIEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IMHBNKDKDFL
	{
		get
		{
			return DEKCGOBKGFH;
		}
		set
		{
			DEKCGOBKGFH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BNJHIKKMALF
	{
		get
		{
			return KKMIFIJCNMD;
		}
		set
		{
			KKMIFIJCNMD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KMJFHKHIHJC => OHEKKFEFIIN;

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
	public string IMLIPDGHFHP
	{
		get
		{
			return OCJHPGMHDAP;
		}
		set
		{
			OCJHPGMHDAP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PHPCNPINBJH
	{
		get
		{
			return JIMJGLLFHHO;
		}
		set
		{
			JIMJGLLFHHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OMMBBHCEIFH => GNLDBOBBHFM;

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string CPJMFGEGKHN => LGEPJHGGNLH;

	public string EGBOLOJFMBE => BEDLJENLOCG;

	public string HIKEFEFCJAK => IMHBNKDKDFL;

	public string PDAIPEAGPHG => BNJHIKKMALF;

	public RepeatedField<int> PLDNADKNAIA => KMJFHKHIHJC;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public string CDNLFPDIFLL => IMLIPDGHFHP;

	public string GIGNOPBPEEJ => PHPCNPINBJH;

	public RepeatedField<int> NANJCPFMICD => OMMBBHCEIFH;

	[DebuggerNonUserCode]
	public PFKPKOFAJKD Clone()
	{
		return new PFKPKOFAJKD(this);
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
	public PFKPKOFAJKD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PFKPKOFAJKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.LGEPJHGGNLH.Length != 0)
			{
				LGEPJHGGNLH = FAGMGGJEEDO.LGEPJHGGNLH;
			}
			if (FAGMGGJEEDO.BEDLJENLOCG.Length != 0)
			{
				BEDLJENLOCG = FAGMGGJEEDO.BEDLJENLOCG;
			}
			if (FAGMGGJEEDO.IMHBNKDKDFL.Length != 0)
			{
				IMHBNKDKDFL = FAGMGGJEEDO.IMHBNKDKDFL;
			}
			if (FAGMGGJEEDO.BNJHIKKMALF.Length != 0)
			{
				BNJHIKKMALF = FAGMGGJEEDO.BNJHIKKMALF;
			}
			OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.IMLIPDGHFHP.Length != 0)
			{
				IMLIPDGHFHP = FAGMGGJEEDO.IMLIPDGHFHP;
			}
			if (FAGMGGJEEDO.PHPCNPINBJH.Length != 0)
			{
				PHPCNPINBJH = FAGMGGJEEDO.PHPCNPINBJH;
			}
			GNLDBOBBHFM.Add(FAGMGGJEEDO.GNLDBOBBHFM);
		}
	}

	[DebuggerNonUserCode]
	public PFKPKOFAJKD(PFKPKOFAJKD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		NMCKHHEHOPN = FAGMGGJEEDO.NMCKHHEHOPN;
		CMBOJOHOIEB = FAGMGGJEEDO.CMBOJOHOIEB;
		DEKCGOBKGFH = FAGMGGJEEDO.DEKCGOBKGFH;
		KKMIFIJCNMD = FAGMGGJEEDO.KKMIFIJCNMD;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		OCJHPGMHDAP = FAGMGGJEEDO.OCJHPGMHDAP;
		JIMJGLLFHHO = FAGMGGJEEDO.JIMJGLLFHHO;
		GNLDBOBBHFM = FAGMGGJEEDO.GNLDBOBBHFM.Clone();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				LGEPJHGGNLH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BEDLJENLOCG = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				IMHBNKDKDFL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BNJHIKKMALF = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 66u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				IMLIPDGHFHP = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				PHPCNPINBJH = NJLELAOLJLP.ReadString();
				break;
			case 88u:
			case 90u:
				GNLDBOBBHFM.AddEntriesFrom(NJLELAOLJLP, BAEBEMKOGJD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFKPKOFAJKD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (LGEPJHGGNLH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LGEPJHGGNLH);
		}
		if (BEDLJENLOCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BEDLJENLOCG);
		}
		if (IMHBNKDKDFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMHBNKDKDFL);
		}
		if (BNJHIKKMALF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BNJHIKKMALF);
		}
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (IMLIPDGHFHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMLIPDGHFHP);
		}
		if (PHPCNPINBJH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PHPCNPINBJH);
		}
		return num + GNLDBOBBHFM.CalculateSize(BAEBEMKOGJD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (LGEPJHGGNLH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LGEPJHGGNLH);
		}
		if (BEDLJENLOCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BEDLJENLOCG);
		}
		if (IMHBNKDKDFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IMHBNKDKDFL);
		}
		if (BNJHIKKMALF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BNJHIKKMALF);
		}
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (IMLIPDGHFHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(IMLIPDGHFHP);
		}
		if (PHPCNPINBJH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(PHPCNPINBJH);
		}
		GNLDBOBBHFM.WriteTo(PIDKCNDGKEF, BAEBEMKOGJD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (LGEPJHGGNLH.Length != 0)
		{
			num ^= LGEPJHGGNLH.GetHashCode();
		}
		if (BEDLJENLOCG.Length != 0)
		{
			num ^= BEDLJENLOCG.GetHashCode();
		}
		if (IMHBNKDKDFL.Length != 0)
		{
			num ^= IMHBNKDKDFL.GetHashCode();
		}
		if (BNJHIKKMALF.Length != 0)
		{
			num ^= BNJHIKKMALF.GetHashCode();
		}
		num ^= OHEKKFEFIIN.GetHashCode();
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (IMLIPDGHFHP.Length != 0)
		{
			num ^= IMLIPDGHFHP.GetHashCode();
		}
		if (PHPCNPINBJH.Length != 0)
		{
			num ^= PHPCNPINBJH.GetHashCode();
		}
		return num ^ GNLDBOBBHFM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PFKPKOFAJKD FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (LGEPJHGGNLH != FAGMGGJEEDO.LGEPJHGGNLH)
		{
			return false;
		}
		if (BEDLJENLOCG != FAGMGGJEEDO.BEDLJENLOCG)
		{
			return false;
		}
		if (IMHBNKDKDFL != FAGMGGJEEDO.IMHBNKDKDFL)
		{
			return false;
		}
		if (BNJHIKKMALF != FAGMGGJEEDO.BNJHIKKMALF)
		{
			return false;
		}
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (IMLIPDGHFHP != FAGMGGJEEDO.IMLIPDGHFHP)
		{
			return false;
		}
		if (PHPCNPINBJH != FAGMGGJEEDO.PHPCNPINBJH)
		{
			return false;
		}
		if (!GNLDBOBBHFM.Equals(FAGMGGJEEDO.GNLDBOBBHFM))
		{
			return false;
		}
		return true;
	}
}
