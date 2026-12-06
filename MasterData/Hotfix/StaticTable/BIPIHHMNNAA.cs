using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIPIHHMNNAA : FNJFJGIKAEC, IMessage<BIPIHHMNNAA>, IMessage, IEquatable<BIPIHHMNNAA>, IDeepCloneable<BIPIHHMNNAA>
{
	private static readonly MessageParser<BIPIHHMNNAA> MMNJJHHIGGP = new MessageParser<BIPIHHMNNAA>(() => new BIPIHHMNNAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int ECLHHJMNBAA = 3;

	private string KLBLOBEFHED = "";

	public const int FGHBIEJGPAL = 4;

	private JPKBLHJDOAI PNAEENDMOFE;

	public const int ONHOJBODHAD = 5;

	private static readonly MapField<uint, uint>.Codec IIGKMOLJHDC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> FLNMDFEEGFI = new MapField<uint, uint>();

	public const int MLKOHBLCGIC = 6;

	private int GJBECJIKFOK;

	public const int CKKEPCIBJCP = 7;

	private string PIEBPJMCLLE = "";

	public const int HLOKBDONMDM = 8;

	private string OLBJBPCFKBG = "";

	public const int FCFHNHEFDCB = 9;

	private bool KGNKFBJLCMM;

	public const int ACLNOOLCHJP = 10;

	private uint ILCLPGBKKAG;

	public const int BBDKAJJOBMD = 11;

	private JPKBLHJDOAI AHFOEFMJCKO;

	[DebuggerNonUserCode]
	public static MessageParser<BIPIHHMNNAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MailTempReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public string OEDBMKNOLAF
	{
		get
		{
			return KLBLOBEFHED;
		}
		set
		{
			KLBLOBEFHED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IMCLALOFABK => FLNMDFEEGFI;

	[DebuggerNonUserCode]
	public int PGPKOMJJPLB
	{
		get
		{
			return GJBECJIKFOK;
		}
		set
		{
			GJBECJIKFOK = value;
		}
	}

	[DebuggerNonUserCode]
	public string ODGGPMNDPEG
	{
		get
		{
			return PIEBPJMCLLE;
		}
		set
		{
			PIEBPJMCLLE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AKGFNOFALIE
	{
		get
		{
			return OLBJBPCFKBG;
		}
		set
		{
			OLBJBPCFKBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool CIJDKNMHBAE
	{
		get
		{
			return KGNKFBJLCMM;
		}
		set
		{
			KGNKFBJLCMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FOPEJILNGMH
	{
		get
		{
			return ILCLPGBKKAG;
		}
		set
		{
			ILCLPGBKKAG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NBHANCLADBI
	{
		get
		{
			return AHFOEFMJCKO;
		}
		set
		{
			AHFOEFMJCKO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public string GIMFCCCJFAN => OEDBMKNOLAF;

	public JPKBLHJDOAI FCMKJABEDAA => NGKDJOAJPGD;

	public MapField<uint, uint> FCDIMIOGFEM => IMCLALOFABK;

	public int DIKIBEMMLJP => PGPKOMJJPLB;

	public string FCPIKHKANKK => ODGGPMNDPEG;

	public string CHLNGMOCKIA => AKGFNOFALIE;

	public bool FFJBOGEOBDL => CIJDKNMHBAE;

	public uint BADPODNCINP => FOPEJILNGMH;

	public JPKBLHJDOAI AHFPLHOBFHB => NBHANCLADBI;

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
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 26u:
				OEDBMKNOLAF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (PNAEENDMOFE == null)
				{
					PNAEENDMOFE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PNAEENDMOFE);
				break;
			case 42u:
				FLNMDFEEGFI.AddEntriesFrom(NJLELAOLJLP, IIGKMOLJHDC);
				break;
			case 48u:
				PGPKOMJJPLB = NJLELAOLJLP.ReadInt32();
				break;
			case 58u:
				ODGGPMNDPEG = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				AKGFNOFALIE = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				CIJDKNMHBAE = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				FOPEJILNGMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				if (AHFOEFMJCKO == null)
				{
					AHFOEFMJCKO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AHFOEFMJCKO);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (OEDBMKNOLAF.Length != 0)
		{
			num ^= OEDBMKNOLAF.GetHashCode();
		}
		if (PNAEENDMOFE != null)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		num ^= IMCLALOFABK.GetHashCode();
		if (PGPKOMJJPLB != 0)
		{
			num ^= PGPKOMJJPLB.GetHashCode();
		}
		if (ODGGPMNDPEG.Length != 0)
		{
			num ^= ODGGPMNDPEG.GetHashCode();
		}
		if (AKGFNOFALIE.Length != 0)
		{
			num ^= AKGFNOFALIE.GetHashCode();
		}
		if (CIJDKNMHBAE)
		{
			num ^= CIJDKNMHBAE.GetHashCode();
		}
		if (FOPEJILNGMH != 0)
		{
			num ^= FOPEJILNGMH.GetHashCode();
		}
		if (AHFOEFMJCKO != null)
		{
			num ^= NBHANCLADBI.GetHashCode();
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
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (OEDBMKNOLAF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OEDBMKNOLAF);
		}
		if (PNAEENDMOFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NGKDJOAJPGD);
		}
		FLNMDFEEGFI.WriteTo(PIDKCNDGKEF, IIGKMOLJHDC);
		if (PGPKOMJJPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(PGPKOMJJPLB);
		}
		if (ODGGPMNDPEG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ODGGPMNDPEG);
		}
		if (AKGFNOFALIE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AKGFNOFALIE);
		}
		if (CIJDKNMHBAE)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(CIJDKNMHBAE);
		}
		if (FOPEJILNGMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FOPEJILNGMH);
		}
		if (AHFOEFMJCKO != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(NBHANCLADBI);
		}
	}

	[DebuggerNonUserCode]
	public BIPIHHMNNAA()
	{
	}

	[DebuggerNonUserCode]
	public BIPIHHMNNAA Clone()
	{
		return new BIPIHHMNNAA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BIPIHHMNNAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.OEDBMKNOLAF.Length != 0)
		{
			OEDBMKNOLAF = FAGMGGJEEDO.OEDBMKNOLAF;
		}
		if (FAGMGGJEEDO.PNAEENDMOFE != null)
		{
			if (PNAEENDMOFE == null)
			{
				PNAEENDMOFE = new JPKBLHJDOAI();
			}
			NGKDJOAJPGD.MergeFrom(FAGMGGJEEDO.NGKDJOAJPGD);
		}
		FLNMDFEEGFI.Add(FAGMGGJEEDO.FLNMDFEEGFI);
		if (FAGMGGJEEDO.PGPKOMJJPLB != 0)
		{
			PGPKOMJJPLB = FAGMGGJEEDO.PGPKOMJJPLB;
		}
		if (FAGMGGJEEDO.ODGGPMNDPEG.Length != 0)
		{
			ODGGPMNDPEG = FAGMGGJEEDO.ODGGPMNDPEG;
		}
		if (FAGMGGJEEDO.AKGFNOFALIE.Length != 0)
		{
			AKGFNOFALIE = FAGMGGJEEDO.AKGFNOFALIE;
		}
		if (FAGMGGJEEDO.CIJDKNMHBAE)
		{
			CIJDKNMHBAE = FAGMGGJEEDO.CIJDKNMHBAE;
		}
		if (FAGMGGJEEDO.FOPEJILNGMH != 0)
		{
			FOPEJILNGMH = FAGMGGJEEDO.FOPEJILNGMH;
		}
		if (FAGMGGJEEDO.AHFOEFMJCKO != null)
		{
			if (AHFOEFMJCKO == null)
			{
				AHFOEFMJCKO = new JPKBLHJDOAI();
			}
			NBHANCLADBI.MergeFrom(FAGMGGJEEDO.NBHANCLADBI);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BIPIHHMNNAA(BIPIHHMNNAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		KLBLOBEFHED = FAGMGGJEEDO.KLBLOBEFHED;
		NGKDJOAJPGD = ((FAGMGGJEEDO.PNAEENDMOFE != null) ? FAGMGGJEEDO.NGKDJOAJPGD.Clone() : null);
		FLNMDFEEGFI = FAGMGGJEEDO.FLNMDFEEGFI.Clone();
		GJBECJIKFOK = FAGMGGJEEDO.GJBECJIKFOK;
		PIEBPJMCLLE = FAGMGGJEEDO.PIEBPJMCLLE;
		OLBJBPCFKBG = FAGMGGJEEDO.OLBJBPCFKBG;
		KGNKFBJLCMM = FAGMGGJEEDO.KGNKFBJLCMM;
		ILCLPGBKKAG = FAGMGGJEEDO.ILCLPGBKKAG;
		NBHANCLADBI = ((FAGMGGJEEDO.AHFOEFMJCKO != null) ? FAGMGGJEEDO.NBHANCLADBI.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(BIPIHHMNNAA FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (OEDBMKNOLAF != FAGMGGJEEDO.OEDBMKNOLAF)
		{
			return false;
		}
		if (!object.Equals(NGKDJOAJPGD, FAGMGGJEEDO.NGKDJOAJPGD))
		{
			return false;
		}
		if (!IMCLALOFABK.Equals(FAGMGGJEEDO.IMCLALOFABK))
		{
			return false;
		}
		if (PGPKOMJJPLB != FAGMGGJEEDO.PGPKOMJJPLB)
		{
			return false;
		}
		if (ODGGPMNDPEG != FAGMGGJEEDO.ODGGPMNDPEG)
		{
			return false;
		}
		if (AKGFNOFALIE != FAGMGGJEEDO.AKGFNOFALIE)
		{
			return false;
		}
		if (CIJDKNMHBAE != FAGMGGJEEDO.CIJDKNMHBAE)
		{
			return false;
		}
		if (FOPEJILNGMH != FAGMGGJEEDO.FOPEJILNGMH)
		{
			return false;
		}
		if (!object.Equals(NBHANCLADBI, FAGMGGJEEDO.NBHANCLADBI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIPIHHMNNAA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (OEDBMKNOLAF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OEDBMKNOLAF);
		}
		if (PNAEENDMOFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGKDJOAJPGD);
		}
		num += FLNMDFEEGFI.CalculateSize(IIGKMOLJHDC);
		if (PGPKOMJJPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PGPKOMJJPLB);
		}
		if (ODGGPMNDPEG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODGGPMNDPEG);
		}
		if (AKGFNOFALIE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AKGFNOFALIE);
		}
		if (CIJDKNMHBAE)
		{
			num += 2;
		}
		if (FOPEJILNGMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOPEJILNGMH);
		}
		if (AHFOEFMJCKO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBHANCLADBI);
		}
		return num;
	}
}
