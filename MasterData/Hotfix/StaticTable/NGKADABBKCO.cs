using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGKADABBKCO : FNJFJGIKAEC, IMessage<NGKADABBKCO>, IMessage, IEquatable<NGKADABBKCO>, IDeepCloneable<NGKADABBKCO>
{
	private static readonly MessageParser<NGKADABBKCO> MMNJJHHIGGP = new MessageParser<NGKADABBKCO>(() => new NGKADABBKCO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HGOLGFCOOKH = 2;

	private uint FPHBNDHAMDP;

	public const int KFDMBOGKPAG = 3;

	private uint FLBKMPHKMMK;

	public const int FMPIBHLABBL = 4;

	private string CPEFDPAHJKL = "";

	public const int HGPGCIKMFAH = 5;

	private uint CDJLABMLHMA;

	public const int MBCCAKIALGF = 6;

	private static readonly FieldCodec<uint> CBMKPFGAIPB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> ENNNELMPAPF = new RepeatedField<uint>();

	public const int JKHJLBFFHIJ = 7;

	private static readonly MapField<uint, uint>.Codec DJGMOMGLKNN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> DOGGFHGJDEB = new MapField<uint, uint>();

	public const int HLLKLPJGKMB = 8;

	private bool CMDEOJFBHAI;

	[DebuggerNonUserCode]
	public static MessageParser<NGKADABBKCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CashGradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MEKHAMLBICP
	{
		get
		{
			return FPHBNDHAMDP;
		}
		set
		{
			FPHBNDHAMDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public string MLGDDLNOKAI
	{
		get
		{
			return CPEFDPAHJKL;
		}
		set
		{
			CPEFDPAHJKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DEKOOBFMHFD
	{
		get
		{
			return CDJLABMLHMA;
		}
		set
		{
			CDJLABMLHMA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLHBPGDKADP => ENNNELMPAPF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> EKKFPCDLFFP => DOGGFHGJDEB;

	[DebuggerNonUserCode]
	public bool MMNOOHJPGEG
	{
		get
		{
			return CMDEOJFBHAI;
		}
		set
		{
			CMDEOJFBHAI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BIHLIIBIOGJ => MEKHAMLBICP;

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public string HEKAPLDLAML => MLGDDLNOKAI;

	public uint DNFOLBANAFI => DEKOOBFMHFD;

	public RepeatedField<uint> KPDMNNGIGJH => NLHBPGDKADP;

	public MapField<uint, uint> JJHIEBOLPIE => EKKFPCDLFFP;

	public bool GPFPHACMACH => MMNOOHJPGEG;

	[DebuggerNonUserCode]
	public NGKADABBKCO Clone()
	{
		return new NGKADABBKCO(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MEKHAMLBICP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MEKHAMLBICP);
		}
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MLGDDLNOKAI);
		}
		if (DEKOOBFMHFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DEKOOBFMHFD);
		}
		ENNNELMPAPF.WriteTo(PIDKCNDGKEF, CBMKPFGAIPB);
		DOGGFHGJDEB.WriteTo(PIDKCNDGKEF, DJGMOMGLKNN);
		if (MMNOOHJPGEG)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(MMNOOHJPGEG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGKADABBKCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MEKHAMLBICP != 0)
			{
				MEKHAMLBICP = FAGMGGJEEDO.MEKHAMLBICP;
			}
			if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
			{
				OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
			}
			if (FAGMGGJEEDO.MLGDDLNOKAI.Length != 0)
			{
				MLGDDLNOKAI = FAGMGGJEEDO.MLGDDLNOKAI;
			}
			if (FAGMGGJEEDO.DEKOOBFMHFD != 0)
			{
				DEKOOBFMHFD = FAGMGGJEEDO.DEKOOBFMHFD;
			}
			ENNNELMPAPF.Add(FAGMGGJEEDO.ENNNELMPAPF);
			DOGGFHGJDEB.Add(FAGMGGJEEDO.DOGGFHGJDEB);
			if (FAGMGGJEEDO.MMNOOHJPGEG)
			{
				MMNOOHJPGEG = FAGMGGJEEDO.MMNOOHJPGEG;
			}
		}
	}

	[DebuggerNonUserCode]
	public NGKADABBKCO(NGKADABBKCO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FPHBNDHAMDP = FAGMGGJEEDO.FPHBNDHAMDP;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		CPEFDPAHJKL = FAGMGGJEEDO.CPEFDPAHJKL;
		CDJLABMLHMA = FAGMGGJEEDO.CDJLABMLHMA;
		ENNNELMPAPF = FAGMGGJEEDO.ENNNELMPAPF.Clone();
		DOGGFHGJDEB = FAGMGGJEEDO.DOGGFHGJDEB.Clone();
		CMDEOJFBHAI = FAGMGGJEEDO.CMDEOJFBHAI;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MEKHAMLBICP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEKHAMLBICP);
		}
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MLGDDLNOKAI);
		}
		if (DEKOOBFMHFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEKOOBFMHFD);
		}
		num += ENNNELMPAPF.CalculateSize(CBMKPFGAIPB);
		num += DOGGFHGJDEB.CalculateSize(DJGMOMGLKNN);
		if (MMNOOHJPGEG)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MEKHAMLBICP != 0)
		{
			num ^= MEKHAMLBICP.GetHashCode();
		}
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num ^= MLGDDLNOKAI.GetHashCode();
		}
		if (DEKOOBFMHFD != 0)
		{
			num ^= DEKOOBFMHFD.GetHashCode();
		}
		num ^= ENNNELMPAPF.GetHashCode();
		num ^= EKKFPCDLFFP.GetHashCode();
		if (MMNOOHJPGEG)
		{
			num ^= MMNOOHJPGEG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGKADABBKCO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGKADABBKCO);
	}

	[DebuggerNonUserCode]
	public bool Equals(NGKADABBKCO FAGMGGJEEDO)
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
		if (MEKHAMLBICP != FAGMGGJEEDO.MEKHAMLBICP)
		{
			return false;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (MLGDDLNOKAI != FAGMGGJEEDO.MLGDDLNOKAI)
		{
			return false;
		}
		if (DEKOOBFMHFD != FAGMGGJEEDO.DEKOOBFMHFD)
		{
			return false;
		}
		if (!ENNNELMPAPF.Equals(FAGMGGJEEDO.ENNNELMPAPF))
		{
			return false;
		}
		if (!EKKFPCDLFFP.Equals(FAGMGGJEEDO.EKKFPCDLFFP))
		{
			return false;
		}
		if (MMNOOHJPGEG != FAGMGGJEEDO.MMNOOHJPGEG)
		{
			return false;
		}
		return true;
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
				MEKHAMLBICP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MLGDDLNOKAI = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				DEKOOBFMHFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				ENNNELMPAPF.AddEntriesFrom(NJLELAOLJLP, CBMKPFGAIPB);
				break;
			case 58u:
				DOGGFHGJDEB.AddEntriesFrom(NJLELAOLJLP, DJGMOMGLKNN);
				break;
			case 64u:
				MMNOOHJPGEG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
