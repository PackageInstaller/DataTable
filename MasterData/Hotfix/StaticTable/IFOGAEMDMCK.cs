using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IFOGAEMDMCK : FNJFJGIKAEC, IMessage<IFOGAEMDMCK>, IMessage, IEquatable<IFOGAEMDMCK>, IDeepCloneable<IFOGAEMDMCK>
{
	private static readonly MessageParser<IFOGAEMDMCK> MMNJJHHIGGP = new MessageParser<IFOGAEMDMCK>(() => new IFOGAEMDMCK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int BBDJJICJJPA = 4;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 5;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 6;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 7;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 8;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 9;

	private uint KGDMOLJLJHB;

	public const int HGMLOGLEBBM = 10;

	private uint JNBAFEFKGLN;

	public const int ENEPLLHODIB = 11;

	private uint NBNBKLJFLCJ;

	public const int HEJDNPFJAJD = 12;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public static MessageParser<IFOGAEMDMCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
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
	public uint IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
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
	public JHCFGJPMEPJ BAAFFGEDLBK
	{
		get
		{
			return OMGJGEFHFGD;
		}
		set
		{
			OMGJGEFHFGD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DOFMPDKOKCL => IJIGKJONFIF;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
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
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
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
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IFOGAEMDMCK(IFOGAEMDMCK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFOGAEMDMCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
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
		if (FAGMGGJEEDO.HEGBFAIENNA != 0)
		{
			HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
		}
		if (FAGMGGJEEDO.IJIGKJONFIF != 0)
		{
			IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
	}

	[DebuggerNonUserCode]
	public IFOGAEMDMCK Clone()
	{
		return new IFOGAEMDMCK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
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
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJIGKJONFIF);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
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
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IFOGAEMDMCK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IFOGAEMDMCK FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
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
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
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
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFOGAEMDMCK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
