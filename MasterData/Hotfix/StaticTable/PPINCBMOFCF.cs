using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PPINCBMOFCF : FNJFJGIKAEC, IMessage<PPINCBMOFCF>, IMessage, IEquatable<PPINCBMOFCF>, IDeepCloneable<PPINCBMOFCF>
{
	private static readonly MessageParser<PPINCBMOFCF> MMNJJHHIGGP = new MessageParser<PPINCBMOFCF>(() => new PPINCBMOFCF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OHANCGINIIJ = 2;

	private uint ECEDMPNIKGA;

	public const int IPJALCGCCNN = 3;

	private JHCFGJPMEPJ MGFLFBDHIIC;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBBHJFHAKJN = 5;

	private uint DLANGPBBGDD;

	public const int BBDJJICJJPA = 6;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 7;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 8;

	private int LJECEHADFGE;

	public const int BHFJEENIMAH = 9;

	private int BHDNJECHABP;

	public const int PFPBEEMBPMA = 10;

	private int KJMAHCLANJM;

	public const int CKOMCLJOJFI = 11;

	private int KGDMOLJLJHB;

	public const int ENEPLLHODIB = 12;

	private uint NBNBKLJFLCJ;

	public const int HGMLOGLEBBM = 13;

	private uint JNBAFEFKGLN;

	[DebuggerNonUserCode]
	public static MessageParser<PPINCBMOFCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RubyTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HMMNLNCAAOB
	{
		get
		{
			return ECEDMPNIKGA;
		}
		set
		{
			ECEDMPNIKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ OHFFKFNEOPP
	{
		get
		{
			return MGFLFBDHIIC;
		}
		set
		{
			MGFLFBDHIIC = value;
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
	public uint CLDLIGCIGFA
	{
		get
		{
			return DLANGPBBGDD;
		}
		set
		{
			DLANGPBBGDD = value;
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
	public int HEGBFAIENNA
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
	public int IJIGKJONFIF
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IOCFGHHEOEM => HMMNLNCAAOB;

	public JHCFGJPMEPJ BNILCAFJPPH => OHFFKFNEOPP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint DMJJLPHPDGF => CLDLIGCIGFA;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public int KCPPDJDPNHJ => OKDAGLLAMKB;

	public int NMILCOEHABC => AEPHFEFIGGM;

	public int GGJKEBCKKLP => HEGBFAIENNA;

	public int DOFMPDKOKCL => IJIGKJONFIF;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HMMNLNCAAOB != 0)
		{
			num ^= HMMNLNCAAOB.GetHashCode();
		}
		if (MGFLFBDHIIC != null)
		{
			num ^= OHFFKFNEOPP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CLDLIGCIGFA != 0)
		{
			num ^= CLDLIGCIGFA.GetHashCode();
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
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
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
		if (HMMNLNCAAOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMMNLNCAAOB);
		}
		if (MGFLFBDHIIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OHFFKFNEOPP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CLDLIGCIGFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLDLIGCIGFA);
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
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPINCBMOFCF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HMMNLNCAAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMMNLNCAAOB);
		}
		if (MGFLFBDHIIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OHFFKFNEOPP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CLDLIGCIGFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CLDLIGCIGFA);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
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
				HMMNLNCAAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (MGFLFBDHIIC == null)
				{
					MGFLFBDHIIC = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(MGFLFBDHIIC);
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
				CLDLIGCIGFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				HEGBFAIENNA = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				IJIGKJONFIF = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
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
	public PPINCBMOFCF Clone()
	{
		return new PPINCBMOFCF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPINCBMOFCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HMMNLNCAAOB != 0)
		{
			HMMNLNCAAOB = FAGMGGJEEDO.HMMNLNCAAOB;
		}
		if (FAGMGGJEEDO.MGFLFBDHIIC != null)
		{
			if (MGFLFBDHIIC == null)
			{
				MGFLFBDHIIC = new JHCFGJPMEPJ();
			}
			OHFFKFNEOPP.MergeFrom(FAGMGGJEEDO.OHFFKFNEOPP);
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CLDLIGCIGFA != 0)
		{
			CLDLIGCIGFA = FAGMGGJEEDO.CLDLIGCIGFA;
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
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
		}
	}

	[DebuggerNonUserCode]
	public PPINCBMOFCF(PPINCBMOFCF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECEDMPNIKGA = FAGMGGJEEDO.ECEDMPNIKGA;
		OHFFKFNEOPP = ((FAGMGGJEEDO.MGFLFBDHIIC != null) ? FAGMGGJEEDO.OHFFKFNEOPP.Clone() : null);
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DLANGPBBGDD = FAGMGGJEEDO.DLANGPBBGDD;
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PPINCBMOFCF FAGMGGJEEDO)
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
		if (HMMNLNCAAOB != FAGMGGJEEDO.HMMNLNCAAOB)
		{
			return false;
		}
		if (!object.Equals(OHFFKFNEOPP, FAGMGGJEEDO.OHFFKFNEOPP))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CLDLIGCIGFA != FAGMGGJEEDO.CLDLIGCIGFA)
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
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (OONHIKJGODG != FAGMGGJEEDO.OONHIKJGODG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PPINCBMOFCF()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
