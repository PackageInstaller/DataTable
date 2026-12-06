using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HALAGPGGAAO : FNJFJGIKAEC, IMessage<HALAGPGGAAO>, IMessage, IEquatable<HALAGPGGAAO>, IDeepCloneable<HALAGPGGAAO>
{
	private static readonly MessageParser<HALAGPGGAAO> MMNJJHHIGGP = new MessageParser<HALAGPGGAAO>(() => new HALAGPGGAAO());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int GCDPNIAGFDI = 3;

	private string OFPHJABODPE = "";

	public const int LCDIHNNMOBD = 4;

	private double AHOHOOGLIEA;

	public const int CNIENCLALDL = 5;

	private string NFLIBCHKOEM = "";

	public const int KBFMKLNAMII = 6;

	private int LJENLHMGNCG;

	public const int BPNOIPFBALI = 7;

	private int IMFNGJDFPGM;

	public const int JCPFIHABGJF = 8;

	private string EBCFFIJJPBG = "";

	[DebuggerNonUserCode]
	public static MessageParser<HALAGPGGAAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double ELPMPHMDBCO
	{
		get
		{
			return AHOHOOGLIEA;
		}
		set
		{
			AHOHOOGLIEA = value;
		}
	}

	[DebuggerNonUserCode]
	public string OJCMHBFMPAM
	{
		get
		{
			return NFLIBCHKOEM;
		}
		set
		{
			NFLIBCHKOEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OMFHPCBLGAA
	{
		get
		{
			return LJENLHMGNCG;
		}
		set
		{
			LJENLHMGNCG = value;
		}
	}

	[DebuggerNonUserCode]
	public int HPIHCGIDDIL
	{
		get
		{
			return IMFNGJDFPGM;
		}
		set
		{
			IMFNGJDFPGM = value;
		}
	}

	[DebuggerNonUserCode]
	public string FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public double JJBGBNHILAD => ELPMPHMDBCO;

	public string NLEPJEHDPIN => OJCMHBFMPAM;

	public int ECOAIAMODHN => OMFHPCBLGAA;

	public int PNENHJNNDGN => HPIHCGIDDIL;

	public string PLBJLNMMDCI => FMGBEOFMIDM;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HALAGPGGAAO);
	}

	[DebuggerNonUserCode]
	public bool Equals(HALAGPGGAAO FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (ELPMPHMDBCO != FAGMGGJEEDO.ELPMPHMDBCO)
		{
			return false;
		}
		if (OJCMHBFMPAM != FAGMGGJEEDO.OJCMHBFMPAM)
		{
			return false;
		}
		if (OMFHPCBLGAA != FAGMGGJEEDO.OMFHPCBLGAA)
		{
			return false;
		}
		if (HPIHCGIDDIL != FAGMGGJEEDO.HPIHCGIDDIL)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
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
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (ELPMPHMDBCO != 0.0)
		{
			num ^= ELPMPHMDBCO.GetHashCode();
		}
		if (OJCMHBFMPAM.Length != 0)
		{
			num ^= OJCMHBFMPAM.GetHashCode();
		}
		if (OMFHPCBLGAA != 0)
		{
			num ^= OMFHPCBLGAA.GetHashCode();
		}
		if (HPIHCGIDDIL != 0)
		{
			num ^= HPIHCGIDDIL.GetHashCode();
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HALAGPGGAAO(HALAGPGGAAO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		AHOHOOGLIEA = FAGMGGJEEDO.AHOHOOGLIEA;
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM;
		LJENLHMGNCG = FAGMGGJEEDO.LJENLHMGNCG;
		IMFNGJDFPGM = FAGMGGJEEDO.IMFNGJDFPGM;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (ELPMPHMDBCO != 0.0)
		{
			num += 9;
		}
		if (OJCMHBFMPAM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJCMHBFMPAM);
		}
		if (OMFHPCBLGAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OMFHPCBLGAA);
		}
		if (HPIHCGIDDIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPIHCGIDDIL);
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMGBEOFMIDM);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 26u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 33u:
				ELPMPHMDBCO = NJLELAOLJLP.ReadDouble();
				break;
			case 42u:
				OJCMHBFMPAM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				OMFHPCBLGAA = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				HPIHCGIDDIL = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadString();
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
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (ELPMPHMDBCO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(ELPMPHMDBCO);
		}
		if (OJCMHBFMPAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OJCMHBFMPAM);
		}
		if (OMFHPCBLGAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(OMFHPCBLGAA);
		}
		if (HPIHCGIDDIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(HPIHCGIDDIL);
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(FMGBEOFMIDM);
		}
	}

	[DebuggerNonUserCode]
	public HALAGPGGAAO Clone()
	{
		return new HALAGPGGAAO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HALAGPGGAAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
		{
			BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
		}
		if (FAGMGGJEEDO.ELPMPHMDBCO != 0.0)
		{
			ELPMPHMDBCO = FAGMGGJEEDO.ELPMPHMDBCO;
		}
		if (FAGMGGJEEDO.OJCMHBFMPAM.Length != 0)
		{
			OJCMHBFMPAM = FAGMGGJEEDO.OJCMHBFMPAM;
		}
		if (FAGMGGJEEDO.OMFHPCBLGAA != 0)
		{
			OMFHPCBLGAA = FAGMGGJEEDO.OMFHPCBLGAA;
		}
		if (FAGMGGJEEDO.HPIHCGIDDIL != 0)
		{
			HPIHCGIDDIL = FAGMGGJEEDO.HPIHCGIDDIL;
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM.Length != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
	}

	[DebuggerNonUserCode]
	public HALAGPGGAAO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
