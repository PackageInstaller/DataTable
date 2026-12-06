using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBOIADEPIHP : FNJFJGIKAEC, IMessage<EBOIADEPIHP>, IMessage, IEquatable<EBOIADEPIHP>, IDeepCloneable<EBOIADEPIHP>
{
	private static readonly MessageParser<EBOIADEPIHP> MMNJJHHIGGP = new MessageParser<EBOIADEPIHP>(() => new EBOIADEPIHP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int ENEPLLHODIB = 3;

	private uint NBNBKLJFLCJ;

	public const int KLMBHFGGBGL = 4;

	private uint ILMJGEDPJPN;

	public const int BHFJEENIMAH = 5;

	private int BHDNJECHABP;

	public const int HGMLOGLEBBM = 6;

	private uint JNBAFEFKGLN;

	public const int HEJDNPFJAJD = 7;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int GGOECJMOCLC = 8;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 9;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int DMCGOGCKIDC = 10;

	private string JOMIIHHNDNJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<EBOIADEPIHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaMissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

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
	public string BJBLOBBCEGB
	{
		get
		{
			return JOMIIHHNDNJ;
		}
		set
		{
			JOMIIHHNDNJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public int NMILCOEHABC => AEPHFEFIGGM;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string APKMJPFEBGN => BJBLOBBCEGB;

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
			case 24u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 66u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 74u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 82u:
				BJBLOBBCEGB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBOIADEPIHP);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EBOIADEPIHP()
	{
	}

	[DebuggerNonUserCode]
	public EBOIADEPIHP(EBOIADEPIHP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		JOMIIHHNDNJ = FAGMGGJEEDO.JOMIIHHNDNJ;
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
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AEPHFEFIGGM);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (BJBLOBBCEGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJBLOBBCEGB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBOIADEPIHP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
		{
			AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
		}
		OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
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
		if (FAGMGGJEEDO.BJBLOBBCEGB.Length != 0)
		{
			BJBLOBBCEGB = FAGMGGJEEDO.BJBLOBBCEGB;
		}
	}

	[DebuggerNonUserCode]
	public EBOIADEPIHP Clone()
	{
		return new EBOIADEPIHP(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (BJBLOBBCEGB.Length != 0)
		{
			num ^= BJBLOBBCEGB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EBOIADEPIHP FAGMGGJEEDO)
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
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (OONHIKJGODG != FAGMGGJEEDO.OONHIKJGODG)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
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
		if (BJBLOBBCEGB != FAGMGGJEEDO.BJBLOBBCEGB)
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
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(AEPHFEFIGGM);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (BJBLOBBCEGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BJBLOBBCEGB);
		}
	}
}
