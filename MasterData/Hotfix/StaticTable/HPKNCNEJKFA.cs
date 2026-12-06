using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HPKNCNEJKFA : FNJFJGIKAEC, IMessage<HPKNCNEJKFA>, IMessage, IEquatable<HPKNCNEJKFA>, IDeepCloneable<HPKNCNEJKFA>
{
	private static readonly MessageParser<HPKNCNEJKFA> MMNJJHHIGGP = new MessageParser<HPKNCNEJKFA>(() => new HPKNCNEJKFA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int DPFHIFBOMON = 3;

	private uint MPDGFGNCCCF;

	public const int KHJEMHJPNEA = 4;

	private bool LHGAEIEAAFD;

	public const int GOELHFAKFEE = 5;

	private bool LGCMIGHDNNF;

	public const int MDLGBJKNMMK = 6;

	private uint COJCBFKACCD;

	public const int FFDGBFNLDNE = 7;

	private static readonly MapField<int, uint>.Codec IMKOAMMDNCH = new MapField<int, uint>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<int, uint> DBEBALPKLMK = new MapField<int, uint>();

	public const int PGFMLLDIKBF = 8;

	private uint FOEILAFPMGH;

	public const int PLGJECIAJIG = 9;

	private static readonly MapField<uint, uint>.Codec IMDNLAGKDDN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> GJFGPIHOOII = new MapField<uint, uint>();

	public const int HKHMBGLMDGE = 10;

	private uint HFFPFCCNKJH;

	public const int CFAAIIKOJEH = 11;

	private string PPOLGBNKAKJ = "";

	public const int OBBEAGOGJCL = 12;

	private bool DDEHKAJLPEG;

	[DebuggerNonUserCode]
	public static MessageParser<HPKNCNEJKFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TicketRaidStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JHPBPHNNDNB
	{
		get
		{
			return LHGAEIEAAFD;
		}
		set
		{
			LHGAEIEAAFD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IBALENIOMEH
	{
		get
		{
			return LGCMIGHDNNF;
		}
		set
		{
			LGCMIGHDNNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFCKCGOPEPP
	{
		get
		{
			return COJCBFKACCD;
		}
		set
		{
			COJCBFKACCD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, uint> OKPIFHHGFAN => DBEBALPKLMK;

	[DebuggerNonUserCode]
	public uint EDBBLLNKIPI
	{
		get
		{
			return FOEILAFPMGH;
		}
		set
		{
			FOEILAFPMGH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JHMDPFGBALN => GJFGPIHOOII;

	[DebuggerNonUserCode]
	public uint AKPJPCPAPMN
	{
		get
		{
			return HFFPFCCNKJH;
		}
		set
		{
			HFFPFCCNKJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FCKAPIGBOJE
	{
		get
		{
			return PPOLGBNKAKJ;
		}
		set
		{
			PPOLGBNKAKJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool KPLHLNNKCOG
	{
		get
		{
			return DDEHKAJLPEG;
		}
		set
		{
			DDEHKAJLPEG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public bool NMBFAHLNFFF => JHPBPHNNDNB;

	public bool MIIAAFPGIIP => IBALENIOMEH;

	public uint AFIBIPACKNA => AFCKCGOPEPP;

	public MapField<int, uint> HHBFCFFGAPI => OKPIFHHGFAN;

	public uint DALLMCGEONP => EDBBLLNKIPI;

	public MapField<uint, uint> NAOLMOFALGM => JHMDPFGBALN;

	public uint AOILNOHCNJL => AKPJPCPAPMN;

	public string IDBJNEMDBJK => FCKAPIGBOJE;

	public bool NBJEEKMBDAH => KPLHLNNKCOG;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (JHPBPHNNDNB)
		{
			num ^= JHPBPHNNDNB.GetHashCode();
		}
		if (IBALENIOMEH)
		{
			num ^= IBALENIOMEH.GetHashCode();
		}
		if (AFCKCGOPEPP != 0)
		{
			num ^= AFCKCGOPEPP.GetHashCode();
		}
		num ^= OKPIFHHGFAN.GetHashCode();
		if (EDBBLLNKIPI != 0)
		{
			num ^= EDBBLLNKIPI.GetHashCode();
		}
		num ^= JHMDPFGBALN.GetHashCode();
		if (AKPJPCPAPMN != 0)
		{
			num ^= AKPJPCPAPMN.GetHashCode();
		}
		if (FCKAPIGBOJE.Length != 0)
		{
			num ^= FCKAPIGBOJE.GetHashCode();
		}
		if (KPLHLNNKCOG)
		{
			num ^= KPLHLNNKCOG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HPKNCNEJKFA Clone()
	{
		return new HPKNCNEJKFA(this);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JHPBPHNNDNB = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				IBALENIOMEH = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				AFCKCGOPEPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				DBEBALPKLMK.AddEntriesFrom(NJLELAOLJLP, IMKOAMMDNCH);
				break;
			case 64u:
				EDBBLLNKIPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				GJFGPIHOOII.AddEntriesFrom(NJLELAOLJLP, IMDNLAGKDDN);
				break;
			case 80u:
				AKPJPCPAPMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				FCKAPIGBOJE = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				KPLHLNNKCOG = NJLELAOLJLP.ReadBool();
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
	public HPKNCNEJKFA(HPKNCNEJKFA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		LHGAEIEAAFD = FAGMGGJEEDO.LHGAEIEAAFD;
		LGCMIGHDNNF = FAGMGGJEEDO.LGCMIGHDNNF;
		COJCBFKACCD = FAGMGGJEEDO.COJCBFKACCD;
		DBEBALPKLMK = FAGMGGJEEDO.DBEBALPKLMK.Clone();
		FOEILAFPMGH = FAGMGGJEEDO.FOEILAFPMGH;
		GJFGPIHOOII = FAGMGGJEEDO.GJFGPIHOOII.Clone();
		HFFPFCCNKJH = FAGMGGJEEDO.HFFPFCCNKJH;
		PPOLGBNKAKJ = FAGMGGJEEDO.PPOLGBNKAKJ;
		DDEHKAJLPEG = FAGMGGJEEDO.DDEHKAJLPEG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (JHPBPHNNDNB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JHPBPHNNDNB);
		}
		if (IBALENIOMEH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(IBALENIOMEH);
		}
		if (AFCKCGOPEPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AFCKCGOPEPP);
		}
		DBEBALPKLMK.WriteTo(PIDKCNDGKEF, IMKOAMMDNCH);
		if (EDBBLLNKIPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EDBBLLNKIPI);
		}
		GJFGPIHOOII.WriteTo(PIDKCNDGKEF, IMDNLAGKDDN);
		if (AKPJPCPAPMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AKPJPCPAPMN);
		}
		if (FCKAPIGBOJE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(FCKAPIGBOJE);
		}
		if (KPLHLNNKCOG)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(KPLHLNNKCOG);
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
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (JHPBPHNNDNB)
		{
			num += 2;
		}
		if (IBALENIOMEH)
		{
			num += 2;
		}
		if (AFCKCGOPEPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFCKCGOPEPP);
		}
		num += DBEBALPKLMK.CalculateSize(IMKOAMMDNCH);
		if (EDBBLLNKIPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDBBLLNKIPI);
		}
		num += GJFGPIHOOII.CalculateSize(IMDNLAGKDDN);
		if (AKPJPCPAPMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKPJPCPAPMN);
		}
		if (FCKAPIGBOJE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCKAPIGBOJE);
		}
		if (KPLHLNNKCOG)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPKNCNEJKFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.JHPBPHNNDNB)
			{
				JHPBPHNNDNB = FAGMGGJEEDO.JHPBPHNNDNB;
			}
			if (FAGMGGJEEDO.IBALENIOMEH)
			{
				IBALENIOMEH = FAGMGGJEEDO.IBALENIOMEH;
			}
			if (FAGMGGJEEDO.AFCKCGOPEPP != 0)
			{
				AFCKCGOPEPP = FAGMGGJEEDO.AFCKCGOPEPP;
			}
			DBEBALPKLMK.Add(FAGMGGJEEDO.DBEBALPKLMK);
			if (FAGMGGJEEDO.EDBBLLNKIPI != 0)
			{
				EDBBLLNKIPI = FAGMGGJEEDO.EDBBLLNKIPI;
			}
			GJFGPIHOOII.Add(FAGMGGJEEDO.GJFGPIHOOII);
			if (FAGMGGJEEDO.AKPJPCPAPMN != 0)
			{
				AKPJPCPAPMN = FAGMGGJEEDO.AKPJPCPAPMN;
			}
			if (FAGMGGJEEDO.FCKAPIGBOJE.Length != 0)
			{
				FCKAPIGBOJE = FAGMGGJEEDO.FCKAPIGBOJE;
			}
			if (FAGMGGJEEDO.KPLHLNNKCOG)
			{
				KPLHLNNKCOG = FAGMGGJEEDO.KPLHLNNKCOG;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HPKNCNEJKFA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HPKNCNEJKFA FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (JHPBPHNNDNB != FAGMGGJEEDO.JHPBPHNNDNB)
		{
			return false;
		}
		if (IBALENIOMEH != FAGMGGJEEDO.IBALENIOMEH)
		{
			return false;
		}
		if (AFCKCGOPEPP != FAGMGGJEEDO.AFCKCGOPEPP)
		{
			return false;
		}
		if (!OKPIFHHGFAN.Equals(FAGMGGJEEDO.OKPIFHHGFAN))
		{
			return false;
		}
		if (EDBBLLNKIPI != FAGMGGJEEDO.EDBBLLNKIPI)
		{
			return false;
		}
		if (!JHMDPFGBALN.Equals(FAGMGGJEEDO.JHMDPFGBALN))
		{
			return false;
		}
		if (AKPJPCPAPMN != FAGMGGJEEDO.AKPJPCPAPMN)
		{
			return false;
		}
		if (FCKAPIGBOJE != FAGMGGJEEDO.FCKAPIGBOJE)
		{
			return false;
		}
		if (KPLHLNNKCOG != FAGMGGJEEDO.KPLHLNNKCOG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPKNCNEJKFA);
	}
}
