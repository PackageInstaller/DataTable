using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DIHEHJOJCCG : FNJFJGIKAEC, IMessage<DIHEHJOJCCG>, IMessage, IEquatable<DIHEHJOJCCG>, IDeepCloneable<DIHEHJOJCCG>
{
	private static readonly MessageParser<DIHEHJOJCCG> MMNJJHHIGGP = new MessageParser<DIHEHJOJCCG>(() => new DIHEHJOJCCG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int HCADNPFCBOA = 3;

	private uint KJHDPMEKIEL;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 5;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int BBDJJICJJPA = 6;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 7;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 8;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 9;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 10;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 11;

	private uint KGDMOLJLJHB;

	public const int ENEPLLHODIB = 12;

	private uint NBNBKLJFLCJ;

	public const int HGMLOGLEBBM = 13;

	private uint JNBAFEFKGLN;

	public const int KDNDIOKOEIB = 14;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 114u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int ECKECIBJHCI = 15;

	private long BJDMHGMOCKL;

	[DebuggerNonUserCode]
	public static MessageParser<DIHEHJOJCCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyBedroomTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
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

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public long FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DOFMPDKOKCL => IJIGKJONFIF;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public long LMPKNNDBFFF => FJGEBJEBPJG;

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
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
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
		num ^= NLDIEBOKMDP.GetHashCode();
		if (FJGEBJEBPJG != 0L)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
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
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (FJGEBJEBPJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FJGEBJEBPJG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DIHEHJOJCCG()
	{
	}

	[DebuggerNonUserCode]
	public DIHEHJOJCCG(DIHEHJOJCCG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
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
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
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
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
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
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (FJGEBJEBPJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt64(FJGEBJEBPJG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DIHEHJOJCCG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
		{
			NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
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
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.FJGEBJEBPJG != 0L)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DIHEHJOJCCG FAGMGGJEEDO)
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
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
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
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 24u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 48u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 120u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DIHEHJOJCCG Clone()
	{
		return new DIHEHJOJCCG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DIHEHJOJCCG);
	}
}
