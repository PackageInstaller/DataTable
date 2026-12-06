using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHFFBIKGGHF : FNJFJGIKAEC, IMessage<DHFFBIKGGHF>, IMessage, IEquatable<DHFFBIKGGHF>, IDeepCloneable<DHFFBIKGGHF>
{
	private static readonly MessageParser<DHFFBIKGGHF> MMNJJHHIGGP = new MessageParser<DHFFBIKGGHF>(() => new DHFFBIKGGHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int OMGIHBDPKLA = 4;

	private string HNJNDOOFJEO = "";

	public const int LGCIIKKHKBE = 5;

	private string BMIFODPKCIO = "";

	public const int EHJKECKCPCP = 6;

	private uint IEEGLALKCEP;

	public const int LGJGEALGIBK = 7;

	private uint JCGGNJMJEHE;

	public const int BHPKEFCGCLK = 8;

	private uint BPJMLFLHJJI;

	public const int MJOJOCCODOF = 9;

	private uint OKCIGEFNANL;

	public const int KJPGBKDBGPL = 10;

	private static readonly MapField<uint, uint>.Codec BAPPGBBBJPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> GDKAJECBJKI = new MapField<uint, uint>();

	public const int HGPKKHGFDGN = 11;

	private uint LDMLFOCOBOO;

	[DebuggerNonUserCode]
	public static MessageParser<DHFFBIKGGHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMonsterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JCDGDONLOIF
	{
		get
		{
			return BMIFODPKCIO;
		}
		set
		{
			BMIFODPKCIO = ProtoPreconditions.CheckNotNull(value, "value");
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

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEEJPOONKEC
	{
		get
		{
			return BPJMLFLHJJI;
		}
		set
		{
			BPJMLFLHJJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEJFPFDIBJB => GDKAJECBJKI;

	[DebuggerNonUserCode]
	public uint GMLPFFILDFK
	{
		get
		{
			return LDMLFOCOBOO;
		}
		set
		{
			LDMLFOCOBOO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public string JJEDAIIKCFB => JCDGDONLOIF;

	public uint BLJABADIBLL => EIBILALLMAF;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint ONJABLODIBF => FEEJPOONKEC;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public MapField<uint, uint> IFHHLMKLJNI => GEJFPFDIBJB;

	public uint BEEEBCFONMP => GMLPFFILDFK;

	[DebuggerNonUserCode]
	public DHFFBIKGGHF Clone()
	{
		return new DHFFBIKGGHF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHFFBIKGGHF);
	}

	[DebuggerNonUserCode]
	public DHFFBIKGGHF(DHFFBIKGGHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		BMIFODPKCIO = FAGMGGJEEDO.BMIFODPKCIO;
		IEEGLALKCEP = FAGMGGJEEDO.IEEGLALKCEP;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		BPJMLFLHJJI = FAGMGGJEEDO.BPJMLFLHJJI;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		GDKAJECBJKI = FAGMGGJEEDO.GDKAJECBJKI.Clone();
		LDMLFOCOBOO = FAGMGGJEEDO.LDMLFOCOBOO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHFFBIKGGHF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
		{
			PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
		}
		if (FAGMGGJEEDO.JCDGDONLOIF.Length != 0)
		{
			JCDGDONLOIF = FAGMGGJEEDO.JCDGDONLOIF;
		}
		if (FAGMGGJEEDO.EIBILALLMAF != 0)
		{
			EIBILALLMAF = FAGMGGJEEDO.EIBILALLMAF;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.FEEJPOONKEC != 0)
		{
			FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC;
		}
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		GDKAJECBJKI.Add(FAGMGGJEEDO.GDKAJECBJKI);
		if (FAGMGGJEEDO.GMLPFFILDFK != 0)
		{
			GMLPFFILDFK = FAGMGGJEEDO.GMLPFFILDFK;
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				JCDGDONLOIF = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				EIBILALLMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FEEJPOONKEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				GDKAJECBJKI.AddEntriesFrom(NJLELAOLJLP, BAPPGBBBJPD);
				break;
			case 88u:
				GMLPFFILDFK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHFFBIKGGHF FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (JCDGDONLOIF != FAGMGGJEEDO.JCDGDONLOIF)
		{
			return false;
		}
		if (EIBILALLMAF != FAGMGGJEEDO.EIBILALLMAF)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (FEEJPOONKEC != FAGMGGJEEDO.FEEJPOONKEC)
		{
			return false;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (!GEJFPFDIBJB.Equals(FAGMGGJEEDO.GEJFPFDIBJB))
		{
			return false;
		}
		if (GMLPFFILDFK != FAGMGGJEEDO.GMLPFFILDFK)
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (JCDGDONLOIF.Length != 0)
		{
			num ^= JCDGDONLOIF.GetHashCode();
		}
		if (EIBILALLMAF != 0)
		{
			num ^= EIBILALLMAF.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (FEEJPOONKEC != 0)
		{
			num ^= FEEJPOONKEC.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		num ^= GEJFPFDIBJB.GetHashCode();
		if (GMLPFFILDFK != 0)
		{
			num ^= GMLPFFILDFK.GetHashCode();
		}
		return num;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (JCDGDONLOIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JCDGDONLOIF);
		}
		if (EIBILALLMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EIBILALLMAF);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (FEEJPOONKEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FEEJPOONKEC);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		GDKAJECBJKI.WriteTo(PIDKCNDGKEF, BAPPGBBBJPD);
		if (GMLPFFILDFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GMLPFFILDFK);
		}
	}

	[DebuggerNonUserCode]
	public DHFFBIKGGHF()
	{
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (JCDGDONLOIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JCDGDONLOIF);
		}
		if (EIBILALLMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIBILALLMAF);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (FEEJPOONKEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEEJPOONKEC);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		num += GDKAJECBJKI.CalculateSize(BAPPGBBBJPD);
		if (GMLPFFILDFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMLPFFILDFK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
