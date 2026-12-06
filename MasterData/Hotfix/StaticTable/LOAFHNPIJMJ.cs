using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOAFHNPIJMJ : FNJFJGIKAEC, IMessage<LOAFHNPIJMJ>, IMessage, IEquatable<LOAFHNPIJMJ>, IDeepCloneable<LOAFHNPIJMJ>
{
	private static readonly MessageParser<LOAFHNPIJMJ> MMNJJHHIGGP = new MessageParser<LOAFHNPIJMJ>(() => new LOAFHNPIJMJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KBGNKANFIHG = 2;

	private uint MLGKNPPGPDD;

	public const int DPHNMAENKNN = 3;

	private string EDIBCJPAIDI = "";

	public const int FEEMCFNMODO = 4;

	private uint MKDPCOEMPIF;

	public const int PIGIHGLGGCC = 5;

	private static readonly MapField<uint, uint>.Codec MLKEMHOPFGC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> PNNEDOHMOLF = new MapField<uint, uint>();

	public const int LFAGDEDGLFK = 6;

	private uint DDPJPPNOPKI;

	public const int PJBAOJELACO = 7;

	private uint CPODOBPBEGM;

	public const int LNALPLINMAC = 8;

	private string MGJNPELIBCP = "";

	public const int OIOIAIJKDPD = 9;

	private static readonly FieldCodec<uint> HEMGOHMMKFO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> PBIAOLFIJOP = new RepeatedField<uint>();

	public const int NEKJIMHHIAN = 10;

	private static readonly FieldCodec<uint> JNGLKDHBIHH = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> GFCDFCAEKKL = new RepeatedField<uint>();

	public const int OIGBBHMLMPH = 11;

	private static readonly FieldCodec<uint> PMAKMJCHHAJ = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> NHFFLPOMOLH = new RepeatedField<uint>();

	public const int ONDBDMNBJLM = 12;

	private static readonly MapField<uint, uint>.Codec OPFFGKFPCIB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> KJNLHPJOIAL = new MapField<uint, uint>();

	public const int GOPNJIILJJM = 13;

	private static readonly FieldCodec<uint> OJGLIAGABDP = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> HCKDKLGKIKN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LOAFHNPIJMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DPlotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GINJEDEPCKP
	{
		get
		{
			return MLGKNPPGPDD;
		}
		set
		{
			MLGKNPPGPDD = value;
		}
	}

	[DebuggerNonUserCode]
	public string PGOIBKFGLIA
	{
		get
		{
			return EDIBCJPAIDI;
		}
		set
		{
			EDIBCJPAIDI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JJINCDFKCJL
	{
		get
		{
			return MKDPCOEMPIF;
		}
		set
		{
			MKDPCOEMPIF = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HICCGMJOEAA => PNNEDOHMOLF;

	[DebuggerNonUserCode]
	public uint LOEOMNFDFAB
	{
		get
		{
			return DDPJPPNOPKI;
		}
		set
		{
			DDPJPPNOPKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACKJBOEOCOA
	{
		get
		{
			return CPODOBPBEGM;
		}
		set
		{
			CPODOBPBEGM = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPEKJDPNFKE
	{
		get
		{
			return MGJNPELIBCP;
		}
		set
		{
			MGJNPELIBCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFECNFHCGGM => PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EIPABHBOBCJ => GFCDFCAEKKL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLPKHAFLOGH => NHFFLPOMOLH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GIJACPNFDLI => KJNLHPJOIAL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IHHHOCCAIJI => HCKDKLGKIKN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EDKNBJJFOAC => GINJEDEPCKP;

	public string DJAJFGJAAFC => PGOIBKFGLIA;

	public uint POEAKFJMHPM => JJINCDFKCJL;

	public MapField<uint, uint> BFJEKCGNOEN => HICCGMJOEAA;

	public uint DNBHFCDNMDE => LOEOMNFDFAB;

	public uint PODFAGDDACG => ACKJBOEOCOA;

	public string DGGEHBFKFJN => GPEKJDPNFKE;

	public RepeatedField<uint> CICBJAGANKJ => HFECNFHCGGM;

	public RepeatedField<uint> MPIMILPMCJD => EIPABHBOBCJ;

	public RepeatedField<uint> BCJFPFLHNAE => BLPKHAFLOGH;

	public MapField<uint, uint> AOILIMPLLND => GIJACPNFDLI;

	public RepeatedField<uint> JGMKCPEBDAK => IHHHOCCAIJI;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOAFHNPIJMJ);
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
				GINJEDEPCKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PGOIBKFGLIA = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				JJINCDFKCJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				PNNEDOHMOLF.AddEntriesFrom(NJLELAOLJLP, MLKEMHOPFGC);
				break;
			case 48u:
				LOEOMNFDFAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ACKJBOEOCOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				GPEKJDPNFKE = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, HEMGOHMMKFO);
				break;
			case 80u:
			case 82u:
				GFCDFCAEKKL.AddEntriesFrom(NJLELAOLJLP, JNGLKDHBIHH);
				break;
			case 88u:
			case 90u:
				NHFFLPOMOLH.AddEntriesFrom(NJLELAOLJLP, PMAKMJCHHAJ);
				break;
			case 98u:
				KJNLHPJOIAL.AddEntriesFrom(NJLELAOLJLP, OPFFGKFPCIB);
				break;
			case 104u:
			case 106u:
				HCKDKLGKIKN.AddEntriesFrom(NJLELAOLJLP, OJGLIAGABDP);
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
	public bool Equals(LOAFHNPIJMJ FAGMGGJEEDO)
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
		if (GINJEDEPCKP != FAGMGGJEEDO.GINJEDEPCKP)
		{
			return false;
		}
		if (PGOIBKFGLIA != FAGMGGJEEDO.PGOIBKFGLIA)
		{
			return false;
		}
		if (JJINCDFKCJL != FAGMGGJEEDO.JJINCDFKCJL)
		{
			return false;
		}
		if (!HICCGMJOEAA.Equals(FAGMGGJEEDO.HICCGMJOEAA))
		{
			return false;
		}
		if (LOEOMNFDFAB != FAGMGGJEEDO.LOEOMNFDFAB)
		{
			return false;
		}
		if (ACKJBOEOCOA != FAGMGGJEEDO.ACKJBOEOCOA)
		{
			return false;
		}
		if (GPEKJDPNFKE != FAGMGGJEEDO.GPEKJDPNFKE)
		{
			return false;
		}
		if (!PBIAOLFIJOP.Equals(FAGMGGJEEDO.PBIAOLFIJOP))
		{
			return false;
		}
		if (!GFCDFCAEKKL.Equals(FAGMGGJEEDO.GFCDFCAEKKL))
		{
			return false;
		}
		if (!NHFFLPOMOLH.Equals(FAGMGGJEEDO.NHFFLPOMOLH))
		{
			return false;
		}
		if (!GIJACPNFDLI.Equals(FAGMGGJEEDO.GIJACPNFDLI))
		{
			return false;
		}
		if (!HCKDKLGKIKN.Equals(FAGMGGJEEDO.HCKDKLGKIKN))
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
		if (GINJEDEPCKP != 0)
		{
			num ^= GINJEDEPCKP.GetHashCode();
		}
		if (PGOIBKFGLIA.Length != 0)
		{
			num ^= PGOIBKFGLIA.GetHashCode();
		}
		if (JJINCDFKCJL != 0)
		{
			num ^= JJINCDFKCJL.GetHashCode();
		}
		num ^= HICCGMJOEAA.GetHashCode();
		if (LOEOMNFDFAB != 0)
		{
			num ^= LOEOMNFDFAB.GetHashCode();
		}
		if (ACKJBOEOCOA != 0)
		{
			num ^= ACKJBOEOCOA.GetHashCode();
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			num ^= GPEKJDPNFKE.GetHashCode();
		}
		num ^= PBIAOLFIJOP.GetHashCode();
		num ^= GFCDFCAEKKL.GetHashCode();
		num ^= NHFFLPOMOLH.GetHashCode();
		num ^= GIJACPNFDLI.GetHashCode();
		return num ^ HCKDKLGKIKN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GINJEDEPCKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GINJEDEPCKP);
		}
		if (PGOIBKFGLIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PGOIBKFGLIA);
		}
		if (JJINCDFKCJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JJINCDFKCJL);
		}
		PNNEDOHMOLF.WriteTo(PIDKCNDGKEF, MLKEMHOPFGC);
		if (LOEOMNFDFAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LOEOMNFDFAB);
		}
		if (ACKJBOEOCOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ACKJBOEOCOA);
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPEKJDPNFKE);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, HEMGOHMMKFO);
		GFCDFCAEKKL.WriteTo(PIDKCNDGKEF, JNGLKDHBIHH);
		NHFFLPOMOLH.WriteTo(PIDKCNDGKEF, PMAKMJCHHAJ);
		KJNLHPJOIAL.WriteTo(PIDKCNDGKEF, OPFFGKFPCIB);
		HCKDKLGKIKN.WriteTo(PIDKCNDGKEF, OJGLIAGABDP);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LOAFHNPIJMJ()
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
		if (GINJEDEPCKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GINJEDEPCKP);
		}
		if (PGOIBKFGLIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGOIBKFGLIA);
		}
		if (JJINCDFKCJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJINCDFKCJL);
		}
		num += PNNEDOHMOLF.CalculateSize(MLKEMHOPFGC);
		if (LOEOMNFDFAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOEOMNFDFAB);
		}
		if (ACKJBOEOCOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACKJBOEOCOA);
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPEKJDPNFKE);
		}
		num += PBIAOLFIJOP.CalculateSize(HEMGOHMMKFO);
		num += GFCDFCAEKKL.CalculateSize(JNGLKDHBIHH);
		num += NHFFLPOMOLH.CalculateSize(PMAKMJCHHAJ);
		num += KJNLHPJOIAL.CalculateSize(OPFFGKFPCIB);
		return num + HCKDKLGKIKN.CalculateSize(OJGLIAGABDP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOAFHNPIJMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GINJEDEPCKP != 0)
			{
				GINJEDEPCKP = FAGMGGJEEDO.GINJEDEPCKP;
			}
			if (FAGMGGJEEDO.PGOIBKFGLIA.Length != 0)
			{
				PGOIBKFGLIA = FAGMGGJEEDO.PGOIBKFGLIA;
			}
			if (FAGMGGJEEDO.JJINCDFKCJL != 0)
			{
				JJINCDFKCJL = FAGMGGJEEDO.JJINCDFKCJL;
			}
			PNNEDOHMOLF.Add(FAGMGGJEEDO.PNNEDOHMOLF);
			if (FAGMGGJEEDO.LOEOMNFDFAB != 0)
			{
				LOEOMNFDFAB = FAGMGGJEEDO.LOEOMNFDFAB;
			}
			if (FAGMGGJEEDO.ACKJBOEOCOA != 0)
			{
				ACKJBOEOCOA = FAGMGGJEEDO.ACKJBOEOCOA;
			}
			if (FAGMGGJEEDO.GPEKJDPNFKE.Length != 0)
			{
				GPEKJDPNFKE = FAGMGGJEEDO.GPEKJDPNFKE;
			}
			PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
			GFCDFCAEKKL.Add(FAGMGGJEEDO.GFCDFCAEKKL);
			NHFFLPOMOLH.Add(FAGMGGJEEDO.NHFFLPOMOLH);
			KJNLHPJOIAL.Add(FAGMGGJEEDO.KJNLHPJOIAL);
			HCKDKLGKIKN.Add(FAGMGGJEEDO.HCKDKLGKIKN);
		}
	}

	[DebuggerNonUserCode]
	public LOAFHNPIJMJ(LOAFHNPIJMJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MLGKNPPGPDD = FAGMGGJEEDO.MLGKNPPGPDD;
		EDIBCJPAIDI = FAGMGGJEEDO.EDIBCJPAIDI;
		MKDPCOEMPIF = FAGMGGJEEDO.MKDPCOEMPIF;
		PNNEDOHMOLF = FAGMGGJEEDO.PNNEDOHMOLF.Clone();
		DDPJPPNOPKI = FAGMGGJEEDO.DDPJPPNOPKI;
		CPODOBPBEGM = FAGMGGJEEDO.CPODOBPBEGM;
		MGJNPELIBCP = FAGMGGJEEDO.MGJNPELIBCP;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
		GFCDFCAEKKL = FAGMGGJEEDO.GFCDFCAEKKL.Clone();
		NHFFLPOMOLH = FAGMGGJEEDO.NHFFLPOMOLH.Clone();
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL.Clone();
		HCKDKLGKIKN = FAGMGGJEEDO.HCKDKLGKIKN.Clone();
	}

	[DebuggerNonUserCode]
	public LOAFHNPIJMJ Clone()
	{
		return new LOAFHNPIJMJ(this);
	}
}
