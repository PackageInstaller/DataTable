using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BNJEOLEENIB : FNJFJGIKAEC, IMessage<BNJEOLEENIB>, IMessage, IEquatable<BNJEOLEENIB>, IDeepCloneable<BNJEOLEENIB>
{
	private static readonly MessageParser<BNJEOLEENIB> MMNJJHHIGGP = new MessageParser<BNJEOLEENIB>(() => new BNJEOLEENIB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int COFKAKMLFGO = 3;

	private uint PBJMDGGFMAC;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 5;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int BBDJJICJJPA = 6;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 7;

	private uint ILMJGEDPJPN;

	public const int HEJDNPFJAJD = 8;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	public const int EPBDAEEPCFI = 9;

	private uint BIOILIGIILM;

	public const int KFEHIMLDCOB = 10;

	private uint AKBMDLNEGAB;

	public const int JNLMBFCNNLI = 11;

	private uint IEJINBIPDOP;

	[DebuggerNonUserCode]
	public static MessageParser<BNJEOLEENIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonQuestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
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

	[DebuggerNonUserCode]
	public uint EIDEBDPIJAA
	{
		get
		{
			return BIOILIGIILM;
		}
		set
		{
			BIOILIGIILM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJNCKKDGAIF
	{
		get
		{
			return AKBMDLNEGAB;
		}
		set
		{
			AKBMDLNEGAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLPJGEBEKOJ
	{
		get
		{
			return IEJINBIPDOP;
		}
		set
		{
			IEJINBIPDOP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint JLBPPCKLMMJ => PPKCPCNMHNA;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	public uint BLPCEFEAONF => EIDEBDPIJAA;

	public uint DECHMIMLPAC => KJNCKKDGAIF;

	public uint CJEEBPIAIHK => FLPJGEBEKOJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNJEOLEENIB);
	}

	[DebuggerNonUserCode]
	public BNJEOLEENIB Clone()
	{
		return new BNJEOLEENIB(this);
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
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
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
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
		if (EIDEBDPIJAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EIDEBDPIJAA);
		}
		if (KJNCKKDGAIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KJNCKKDGAIF);
		}
		if (FLPJGEBEKOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FLPJGEBEKOJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNJEOLEENIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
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
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
		if (FAGMGGJEEDO.EIDEBDPIJAA != 0)
		{
			EIDEBDPIJAA = FAGMGGJEEDO.EIDEBDPIJAA;
		}
		if (FAGMGGJEEDO.KJNCKKDGAIF != 0)
		{
			KJNCKKDGAIF = FAGMGGJEEDO.KJNCKKDGAIF;
		}
		if (FAGMGGJEEDO.FLPJGEBEKOJ != 0)
		{
			FLPJGEBEKOJ = FAGMGGJEEDO.FLPJGEBEKOJ;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BNJEOLEENIB FAGMGGJEEDO)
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
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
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
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (EIDEBDPIJAA != FAGMGGJEEDO.EIDEBDPIJAA)
		{
			return false;
		}
		if (KJNCKKDGAIF != FAGMGGJEEDO.KJNCKKDGAIF)
		{
			return false;
		}
		if (FLPJGEBEKOJ != FAGMGGJEEDO.FLPJGEBEKOJ)
		{
			return false;
		}
		return true;
	}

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
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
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
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		if (EIDEBDPIJAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIDEBDPIJAA);
		}
		if (KJNCKKDGAIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJNCKKDGAIF);
		}
		if (FLPJGEBEKOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLPJGEBEKOJ);
		}
		return num;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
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
			case 66u:
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			case 72u:
				EIDEBDPIJAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KJNCKKDGAIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				FLPJGEBEKOJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BNJEOLEENIB()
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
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
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		if (EIDEBDPIJAA != 0)
		{
			num ^= EIDEBDPIJAA.GetHashCode();
		}
		if (KJNCKKDGAIF != 0)
		{
			num ^= KJNCKKDGAIF.GetHashCode();
		}
		if (FLPJGEBEKOJ != 0)
		{
			num ^= FLPJGEBEKOJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BNJEOLEENIB(BNJEOLEENIB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
		BIOILIGIILM = FAGMGGJEEDO.BIOILIGIILM;
		AKBMDLNEGAB = FAGMGGJEEDO.AKBMDLNEGAB;
		IEJINBIPDOP = FAGMGGJEEDO.IEJINBIPDOP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
