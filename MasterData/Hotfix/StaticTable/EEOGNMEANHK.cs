using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EEOGNMEANHK : FNJFJGIKAEC, IMessage<EEOGNMEANHK>, IMessage, IEquatable<EEOGNMEANHK>, IDeepCloneable<EEOGNMEANHK>
{
	private static readonly MessageParser<EEOGNMEANHK> MMNJJHHIGGP = new MessageParser<EEOGNMEANHK>(() => new EEOGNMEANHK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int BBDJJICJJPA = 3;

	private string NEMJJPOCKBM = "";

	public const int KLMBHFGGBGL = 4;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 5;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 6;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 7;

	private uint KJMAHCLANJM;

	public const int HGMLOGLEBBM = 8;

	private uint JNBAFEFKGLN;

	public const int ENEPLLHODIB = 9;

	private uint NBNBKLJFLCJ;

	public const int ENKEAJJFBOI = 10;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int OKMLHDAHKMB = 11;

	private string NGCHFKAFNBN = "";

	public const int NGMDNOPHODH = 12;

	private uint CNEFFCAOPGF;

	[DebuggerNonUserCode]
	public static MessageParser<EEOGNMEANHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public string CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint OKDAGLLAMKB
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
	public uint AEPHFEFIGGM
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
	public uint HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OONHIKJGODG
	{
		get
		{
			return JNBAFEFKGLN;
		}
		set
		{
			JNBAFEFKGLN = value;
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
	public string CDLGLPAMBLK
	{
		get
		{
			return NGCHFKAFNBN;
		}
		set
		{
			NGCHFKAFNBN = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string MJBEIBBKNIN => CDLGLPAMBLK;

	public uint JBNHCMFEPCG => HEMDPCHAABF;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(EEOGNMEANHK FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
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
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (OONHIKJGODG != FAGMGGJEEDO.OONHIKJGODG)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (CDLGLPAMBLK != FAGMGGJEEDO.CDLGLPAMBLK)
		{
			return false;
		}
		if (HEMDPCHAABF != FAGMGGJEEDO.HEMDPCHAABF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEOGNMEANHK);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 90u:
				CDLGLPAMBLK = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				HEMDPCHAABF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEOGNMEANHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ.Length != 0)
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
		if (FAGMGGJEEDO.HEGBFAIENNA != 0)
		{
			HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.CDLGLPAMBLK.Length != 0)
		{
			CDLGLPAMBLK = FAGMGGJEEDO.CDLGLPAMBLK;
		}
		if (FAGMGGJEEDO.HEMDPCHAABF != 0)
		{
			HEMDPCHAABF = FAGMGGJEEDO.HEMDPCHAABF;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EEOGNMEANHK()
	{
	}

	[DebuggerNonUserCode]
	public EEOGNMEANHK(EEOGNMEANHK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN;
		CNEFFCAOPGF = FAGMGGJEEDO.CNEFFCAOPGF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CIBOJMJBJNJ.Length != 0)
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
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (CDLGLPAMBLK.Length != 0)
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
	public EEOGNMEANHK Clone()
	{
		return new EEOGNMEANHK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CIBOJMJBJNJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (CDLGLPAMBLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(CDLGLPAMBLK);
		}
		if (HEMDPCHAABF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HEMDPCHAABF);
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CIBOJMJBJNJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEGBFAIENNA);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (CDLGLPAMBLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDLGLPAMBLK);
		}
		if (HEMDPCHAABF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEMDPCHAABF);
		}
		return num;
	}
}
