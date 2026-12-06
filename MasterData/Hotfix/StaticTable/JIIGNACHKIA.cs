using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIIGNACHKIA : FNJFJGIKAEC, IMessage<JIIGNACHKIA>, IMessage, IEquatable<JIIGNACHKIA>, IDeepCloneable<JIIGNACHKIA>
{
	private static readonly MessageParser<JIIGNACHKIA> MMNJJHHIGGP = new MessageParser<JIIGNACHKIA>(() => new JIIGNACHKIA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int MHMKHLLBLAG = 3;

	private uint BBFMEGMPIEK;

	public const int CDHAHFHMKMJ = 4;

	private static readonly MapField<uint, uint>.Codec BBGFKPAMCGL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> KAEDFKPDEKH = new MapField<uint, uint>();

	public const int KJGBKMGHIFO = 5;

	private string APFNJHDFIKG = "";

	public const int IOKIFDKIJHA = 6;

	private string FJLLDGDJMOG = "";

	public const int HNMGGEKKIDI = 7;

	private static readonly MapField<uint, uint>.Codec BOIPHMMBMNA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> OMKEGKALLKP = new MapField<uint, uint>();

	public const int DNAIMLJAGGB = 8;

	private uint BFJEPCCJKCH;

	[DebuggerNonUserCode]
	public static MessageParser<JIIGNACHKIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerSpBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OJBADDCFKGM => KAEDFKPDEKH;

	[DebuggerNonUserCode]
	public string DOBHDOINNNI
	{
		get
		{
			return APFNJHDFIKG;
		}
		set
		{
			APFNJHDFIKG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FPNFDNFILNG
	{
		get
		{
			return FJLLDGDJMOG;
		}
		set
		{
			FJLLDGDJMOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AHPHLIONHMJ => OMKEGKALLKP;

	[DebuggerNonUserCode]
	public uint KPOEMBNNKPI
	{
		get
		{
			return BFJEPCCJKCH;
		}
		set
		{
			BFJEPCCJKCH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public MapField<uint, uint> OEHBJHOIKDN => OJBADDCFKGM;

	public string COOCMCOLMHG => DOBHDOINNNI;

	public string FIILNKJJGHK => FPNFDNFILNG;

	public MapField<uint, uint> ECKKJAEANAE => AHPHLIONHMJ;

	public uint JMPFMDJJLEG => KPOEMBNNKPI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JIIGNACHKIA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JIIGNACHKIA FAGMGGJEEDO)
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
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (!OJBADDCFKGM.Equals(FAGMGGJEEDO.OJBADDCFKGM))
		{
			return false;
		}
		if (DOBHDOINNNI != FAGMGGJEEDO.DOBHDOINNNI)
		{
			return false;
		}
		if (FPNFDNFILNG != FAGMGGJEEDO.FPNFDNFILNG)
		{
			return false;
		}
		if (!AHPHLIONHMJ.Equals(FAGMGGJEEDO.AHPHLIONHMJ))
		{
			return false;
		}
		if (KPOEMBNNKPI != FAGMGGJEEDO.KPOEMBNNKPI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JIIGNACHKIA(JIIGNACHKIA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH.Clone();
		APFNJHDFIKG = FAGMGGJEEDO.APFNJHDFIKG;
		FJLLDGDJMOG = FAGMGGJEEDO.FJLLDGDJMOG;
		OMKEGKALLKP = FAGMGGJEEDO.OMKEGKALLKP.Clone();
		BFJEPCCJKCH = FAGMGGJEEDO.BFJEPCCJKCH;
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
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		num ^= OJBADDCFKGM.GetHashCode();
		if (DOBHDOINNNI.Length != 0)
		{
			num ^= DOBHDOINNNI.GetHashCode();
		}
		if (FPNFDNFILNG.Length != 0)
		{
			num ^= FPNFDNFILNG.GetHashCode();
		}
		num ^= AHPHLIONHMJ.GetHashCode();
		if (KPOEMBNNKPI != 0)
		{
			num ^= KPOEMBNNKPI.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		num += KAEDFKPDEKH.CalculateSize(BBGFKPAMCGL);
		if (DOBHDOINNNI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DOBHDOINNNI);
		}
		if (FPNFDNFILNG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FPNFDNFILNG);
		}
		num += OMKEGKALLKP.CalculateSize(BOIPHMMBMNA);
		if (KPOEMBNNKPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPOEMBNNKPI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIIGNACHKIA);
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
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				KAEDFKPDEKH.AddEntriesFrom(NJLELAOLJLP, BBGFKPAMCGL);
				break;
			case 42u:
				DOBHDOINNNI = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FPNFDNFILNG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				OMKEGKALLKP.AddEntriesFrom(NJLELAOLJLP, BOIPHMMBMNA);
				break;
			case 64u:
				KPOEMBNNKPI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		KAEDFKPDEKH.WriteTo(PIDKCNDGKEF, BBGFKPAMCGL);
		if (DOBHDOINNNI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DOBHDOINNNI);
		}
		if (FPNFDNFILNG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FPNFDNFILNG);
		}
		OMKEGKALLKP.WriteTo(PIDKCNDGKEF, BOIPHMMBMNA);
		if (KPOEMBNNKPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KPOEMBNNKPI);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIIGNACHKIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
			{
				KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
			}
			KAEDFKPDEKH.Add(FAGMGGJEEDO.KAEDFKPDEKH);
			if (FAGMGGJEEDO.DOBHDOINNNI.Length != 0)
			{
				DOBHDOINNNI = FAGMGGJEEDO.DOBHDOINNNI;
			}
			if (FAGMGGJEEDO.FPNFDNFILNG.Length != 0)
			{
				FPNFDNFILNG = FAGMGGJEEDO.FPNFDNFILNG;
			}
			OMKEGKALLKP.Add(FAGMGGJEEDO.OMKEGKALLKP);
			if (FAGMGGJEEDO.KPOEMBNNKPI != 0)
			{
				KPOEMBNNKPI = FAGMGGJEEDO.KPOEMBNNKPI;
			}
		}
	}

	[DebuggerNonUserCode]
	public JIIGNACHKIA Clone()
	{
		return new JIIGNACHKIA(this);
	}
}
