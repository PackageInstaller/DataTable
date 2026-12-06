using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KMLIAFHDACG : FNJFJGIKAEC, IMessage<KMLIAFHDACG>, IMessage, IEquatable<KMLIAFHDACG>, IDeepCloneable<KMLIAFHDACG>
{
	private static readonly MessageParser<KMLIAFHDACG> MMNJJHHIGGP = new MessageParser<KMLIAFHDACG>(() => new KMLIAFHDACG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int COFKAKMLFGO = 2;

	private uint PBJMDGGFMAC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int BBDJJICJJPA = 4;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 5;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 6;

	private int LJECEHADFGE;

	public const int BHFJEENIMAH = 7;

	private int BHDNJECHABP;

	public const int ENEPLLHODIB = 8;

	private uint NBNBKLJFLCJ;

	public const int OKMLHDAHKMB = 9;

	private JHCFGJPMEPJ NGCHFKAFNBN;

	public const int NGMDNOPHODH = 10;

	private uint CNEFFCAOPGF;

	[DebuggerNonUserCode]
	public static MessageParser<KMLIAFHDACG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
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
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public int OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public int AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ CDLGLPAMBLK
	{
		get
		{
			return NGCHFKAFNBN;
		}
		set
		{
			NGCHFKAFNBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEMDPCHAABF
	{
		get
		{
			return CNEFFCAOPGF;
		}
		set
		{
			CNEFFCAOPGF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JLBPPCKLMMJ => PPKCPCNMHNA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public int KCPPDJDPNHJ => OKDAGLLAMKB;

	public int NMILCOEHABC => AEPHFEFIGGM;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public JHCFGJPMEPJ MJBEIBBKNIN => CDLGLPAMBLK;

	public uint JBNHCMFEPCG => HEMDPCHAABF;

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
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (NGCHFKAFNBN == null)
				{
					NGCHFKAFNBN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NGCHFKAFNBN);
				break;
			case 80u:
				HEMDPCHAABF = NJLELAOLJLP.ReadUInt32();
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
	public KMLIAFHDACG Clone()
	{
		return new KMLIAFHDACG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KMLIAFHDACG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
		{
			OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
		}
		if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
		{
			AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.NGCHFKAFNBN != null)
		{
			if (NGCHFKAFNBN == null)
			{
				NGCHFKAFNBN = new JHCFGJPMEPJ();
			}
			CDLGLPAMBLK.MergeFrom(FAGMGGJEEDO.CDLGLPAMBLK);
		}
		if (FAGMGGJEEDO.HEMDPCHAABF != 0)
		{
			HEMDPCHAABF = FAGMGGJEEDO.HEMDPCHAABF;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMLIAFHDACG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(AEPHFEFIGGM);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (NGCHFKAFNBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CDLGLPAMBLK);
		}
		if (HEMDPCHAABF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HEMDPCHAABF);
		}
	}

	[DebuggerNonUserCode]
	public KMLIAFHDACG(KMLIAFHDACG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		CDLGLPAMBLK = ((FAGMGGJEEDO.NGCHFKAFNBN != null) ? FAGMGGJEEDO.CDLGLPAMBLK.Clone() : null);
		CNEFFCAOPGF = FAGMGGJEEDO.CNEFFCAOPGF;
	}

	[DebuggerNonUserCode]
	public KMLIAFHDACG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (NGCHFKAFNBN != null)
		{
			num ^= CDLGLPAMBLK.GetHashCode();
		}
		if (HEMDPCHAABF != 0)
		{
			num ^= HEMDPCHAABF.GetHashCode();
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
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AEPHFEFIGGM);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (NGCHFKAFNBN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDLGLPAMBLK);
		}
		if (HEMDPCHAABF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEMDPCHAABF);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KMLIAFHDACG FAGMGGJEEDO)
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
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (!object.Equals(CDLGLPAMBLK, FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (HEMDPCHAABF != FAGMGGJEEDO.HEMDPCHAABF)
		{
			return false;
		}
		return true;
	}
}
