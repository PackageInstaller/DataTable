using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NKIPIDONODB : FNJFJGIKAEC, IMessage<NKIPIDONODB>, IMessage, IEquatable<NKIPIDONODB>, IDeepCloneable<NKIPIDONODB>
{
	private static readonly MessageParser<NKIPIDONODB> MMNJJHHIGGP = new MessageParser<NKIPIDONODB>(() => new NKIPIDONODB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int OPMBHHNPJKE = 4;

	private JPKBLHJDOAI MBGNDOJCION;

	public const int HJOACOGCLKJ = 5;

	private string MECHFPFKBPB = "";

	public const int IMIAMCABKCB = 6;

	private JPKBLHJDOAI BHBMOKPHJNJ;

	public const int MBKDANLEPDK = 7;

	private uint GCMIOPOCHGH;

	public const int HFNEDOLDPOE = 8;

	private uint JCJCNHJNLHA;

	public const int BPNOIPFBALI = 9;

	private uint IMFNGJDFPGM;

	public const int EBBJPDBBFPL = 10;

	private uint PBMCNJAFJFJ;

	public const int IFDGBIKAIDP = 11;

	private uint ECGNGHNHPJI;

	public const int EHJKECKCPCP = 12;

	private uint IEEGLALKCEP;

	[DebuggerNonUserCode]
	public static MessageParser<NKIPIDONODB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FeaturesEntryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DJALINLLLHN
	{
		get
		{
			return MBGNDOJCION;
		}
		set
		{
			MBGNDOJCION = value;
		}
	}

	[DebuggerNonUserCode]
	public string OOEEBDENFKE
	{
		get
		{
			return MECHFPFKBPB;
		}
		set
		{
			MECHFPFKBPB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BHPNNBKIKDN
	{
		get
		{
			return BHBMOKPHJNJ;
		}
		set
		{
			BHBMOKPHJNJ = value;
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
	public uint HPIHCGIDDIL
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
	public uint PKCGOFDNHPM
	{
		get
		{
			return PBMCNJAFJFJ;
		}
		set
		{
			PBMCNJAFJFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIBILALLMAF
	{
		get
		{
			return IEEGLALKCEP;
		}
		set
		{
			IEEGLALKCEP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI NKJEENJHGMG => DJALINLLLHN;

	public string BLLCDKMMMCF => OOEEBDENFKE;

	public JPKBLHJDOAI NFOGIEGKJFN => BHPNNBKIKDN;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PNENHJNNDGN => HPIHCGIDDIL;

	public uint LHJCAHEMOJK => PKCGOFDNHPM;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint BLJABADIBLL => EIBILALLMAF;

	[DebuggerNonUserCode]
	public NKIPIDONODB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (MBGNDOJCION != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DJALINLLLHN);
		}
		if (OOEEBDENFKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OOEEBDENFKE);
		}
		if (BHBMOKPHJNJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BHPNNBKIKDN);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (HPIHCGIDDIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HPIHCGIDDIL);
		}
		if (PKCGOFDNHPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PKCGOFDNHPM);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (EIBILALLMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(EIBILALLMAF);
		}
	}

	[DebuggerNonUserCode]
	public NKIPIDONODB(NKIPIDONODB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		DJALINLLLHN = ((FAGMGGJEEDO.MBGNDOJCION != null) ? FAGMGGJEEDO.DJALINLLLHN.Clone() : null);
		MECHFPFKBPB = FAGMGGJEEDO.MECHFPFKBPB;
		BHPNNBKIKDN = ((FAGMGGJEEDO.BHBMOKPHJNJ != null) ? FAGMGGJEEDO.BHPNNBKIKDN.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		IMFNGJDFPGM = FAGMGGJEEDO.IMFNGJDFPGM;
		PBMCNJAFJFJ = FAGMGGJEEDO.PBMCNJAFJFJ;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		IEEGLALKCEP = FAGMGGJEEDO.IEEGLALKCEP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKIPIDONODB);
	}

	[DebuggerNonUserCode]
	public NKIPIDONODB Clone()
	{
		return new NKIPIDONODB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NKIPIDONODB FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(DJALINLLLHN, FAGMGGJEEDO.DJALINLLLHN))
		{
			return false;
		}
		if (OOEEBDENFKE != FAGMGGJEEDO.OOEEBDENFKE)
		{
			return false;
		}
		if (!object.Equals(BHPNNBKIKDN, FAGMGGJEEDO.BHPNNBKIKDN))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (HPIHCGIDDIL != FAGMGGJEEDO.HPIHCGIDDIL)
		{
			return false;
		}
		if (PKCGOFDNHPM != FAGMGGJEEDO.PKCGOFDNHPM)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (EIBILALLMAF != FAGMGGJEEDO.EIBILALLMAF)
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				if (MBGNDOJCION == null)
				{
					MBGNDOJCION = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MBGNDOJCION);
				break;
			case 42u:
				OOEEBDENFKE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (BHBMOKPHJNJ == null)
				{
					BHBMOKPHJNJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BHBMOKPHJNJ);
				break;
			case 56u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HPIHCGIDDIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PKCGOFDNHPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				EIBILALLMAF = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (MBGNDOJCION != null)
		{
			num ^= DJALINLLLHN.GetHashCode();
		}
		if (OOEEBDENFKE.Length != 0)
		{
			num ^= OOEEBDENFKE.GetHashCode();
		}
		if (BHBMOKPHJNJ != null)
		{
			num ^= BHPNNBKIKDN.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (HPIHCGIDDIL != 0)
		{
			num ^= HPIHCGIDDIL.GetHashCode();
		}
		if (PKCGOFDNHPM != 0)
		{
			num ^= PKCGOFDNHPM.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (EIBILALLMAF != 0)
		{
			num ^= EIBILALLMAF.GetHashCode();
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (MBGNDOJCION != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DJALINLLLHN);
		}
		if (OOEEBDENFKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOEEBDENFKE);
		}
		if (BHBMOKPHJNJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BHPNNBKIKDN);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (HPIHCGIDDIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPIHCGIDDIL);
		}
		if (PKCGOFDNHPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKCGOFDNHPM);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (EIBILALLMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIBILALLMAF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKIPIDONODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.MBGNDOJCION != null)
		{
			if (MBGNDOJCION == null)
			{
				MBGNDOJCION = new JPKBLHJDOAI();
			}
			DJALINLLLHN.MergeFrom(FAGMGGJEEDO.DJALINLLLHN);
		}
		if (FAGMGGJEEDO.OOEEBDENFKE.Length != 0)
		{
			OOEEBDENFKE = FAGMGGJEEDO.OOEEBDENFKE;
		}
		if (FAGMGGJEEDO.BHBMOKPHJNJ != null)
		{
			if (BHBMOKPHJNJ == null)
			{
				BHBMOKPHJNJ = new JPKBLHJDOAI();
			}
			BHPNNBKIKDN.MergeFrom(FAGMGGJEEDO.BHPNNBKIKDN);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.HPIHCGIDDIL != 0)
		{
			HPIHCGIDDIL = FAGMGGJEEDO.HPIHCGIDDIL;
		}
		if (FAGMGGJEEDO.PKCGOFDNHPM != 0)
		{
			PKCGOFDNHPM = FAGMGGJEEDO.PKCGOFDNHPM;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		if (FAGMGGJEEDO.EIBILALLMAF != 0)
		{
			EIBILALLMAF = FAGMGGJEEDO.EIBILALLMAF;
		}
	}
}
