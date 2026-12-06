using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MACEAPGDEPD : FNJFJGIKAEC, IMessage<MACEAPGDEPD>, IMessage, IEquatable<MACEAPGDEPD>, IDeepCloneable<MACEAPGDEPD>
{
	private static readonly MessageParser<MACEAPGDEPD> MMNJJHHIGGP = new MessageParser<MACEAPGDEPD>(() => new MACEAPGDEPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MKPAPACKILN = 2;

	private int NJJJMMKLFCK;

	public const int GIDNCIPMCML = 3;

	private uint MAIEIOOCLAG;

	public const int IKDBDOHGAGO = 4;

	private static readonly FieldCodec<uint> DBOGJDIKLDF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HBJGGEINBKN = new RepeatedField<uint>();

	public const int KCHAHOHEEEM = 5;

	private static readonly FieldCodec<string> OEPEAJMJDEC = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> KAELKLGMDOC = new RepeatedField<string>();

	public const int BODGNEFGALE = 6;

	private string DEBHCAPEHGH = "";

	public const int CCJCFAFDGNP = 7;

	private uint JJEAOMBBFED;

	public const int EMMLKCHMCCO = 8;

	private static readonly FieldCodec<uint> NIKPKPNBPOH = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> FJOGJGODAFJ = new RepeatedField<uint>();

	public const int DMGNLOKKPKB = 9;

	private uint IPGBPGPCANC;

	public const int NBOAKPJJKFB = 10;

	private uint KEBFINHJHCP;

	[DebuggerNonUserCode]
	public static MessageParser<MACEAPGDEPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAreaConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MMBJPNLJEAN
	{
		get
		{
			return NJJJMMKLFCK;
		}
		set
		{
			NJJJMMKLFCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CADLAMMEJAC
	{
		get
		{
			return MAIEIOOCLAG;
		}
		set
		{
			MAIEIOOCLAG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ADAGNGHNOHL => HBJGGEINBKN;

	[DebuggerNonUserCode]
	public RepeatedField<string> HCGOICAFHMJ => KAELKLGMDOC;

	[DebuggerNonUserCode]
	public string IPJGEMPJICC
	{
		get
		{
			return DEBHCAPEHGH;
		}
		set
		{
			DEBHCAPEHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IKNMNCMPEJI
	{
		get
		{
			return JJEAOMBBFED;
		}
		set
		{
			JJEAOMBBFED = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LILPAONBNFH => FJOGJGODAFJ;

	[DebuggerNonUserCode]
	public uint FIFIEPHLCOB
	{
		get
		{
			return IPGBPGPCANC;
		}
		set
		{
			IPGBPGPCANC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JEFFMDICBHP
	{
		get
		{
			return KEBFINHJHCP;
		}
		set
		{
			KEBFINHJHCP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int IIHOOPNILOB => MMBJPNLJEAN;

	public uint PMLJDKFKFDC => CADLAMMEJAC;

	public RepeatedField<uint> KALNLLCLIMH => ADAGNGHNOHL;

	public RepeatedField<string> HCPEGCJLEOB => HCGOICAFHMJ;

	public string JMDKKAMADDJ => IPJGEMPJICC;

	public uint MMPKIBMDAFH => IKNMNCMPEJI;

	public RepeatedField<uint> AAJKFPIHOLH => LILPAONBNFH;

	public uint IELGDMCCFJG => FIFIEPHLCOB;

	public uint FLOBFGAPDLL => JEFFMDICBHP;

	[DebuggerNonUserCode]
	public void MergeFrom(MACEAPGDEPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MMBJPNLJEAN != 0)
			{
				MMBJPNLJEAN = FAGMGGJEEDO.MMBJPNLJEAN;
			}
			if (FAGMGGJEEDO.CADLAMMEJAC != 0)
			{
				CADLAMMEJAC = FAGMGGJEEDO.CADLAMMEJAC;
			}
			HBJGGEINBKN.Add(FAGMGGJEEDO.HBJGGEINBKN);
			KAELKLGMDOC.Add(FAGMGGJEEDO.KAELKLGMDOC);
			if (FAGMGGJEEDO.IPJGEMPJICC.Length != 0)
			{
				IPJGEMPJICC = FAGMGGJEEDO.IPJGEMPJICC;
			}
			if (FAGMGGJEEDO.IKNMNCMPEJI != 0)
			{
				IKNMNCMPEJI = FAGMGGJEEDO.IKNMNCMPEJI;
			}
			FJOGJGODAFJ.Add(FAGMGGJEEDO.FJOGJGODAFJ);
			if (FAGMGGJEEDO.FIFIEPHLCOB != 0)
			{
				FIFIEPHLCOB = FAGMGGJEEDO.FIFIEPHLCOB;
			}
			if (FAGMGGJEEDO.JEFFMDICBHP != 0)
			{
				JEFFMDICBHP = FAGMGGJEEDO.JEFFMDICBHP;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MMBJPNLJEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMBJPNLJEAN);
		}
		if (CADLAMMEJAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CADLAMMEJAC);
		}
		num += HBJGGEINBKN.CalculateSize(DBOGJDIKLDF);
		num += KAELKLGMDOC.CalculateSize(OEPEAJMJDEC);
		if (IPJGEMPJICC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IPJGEMPJICC);
		}
		if (IKNMNCMPEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKNMNCMPEJI);
		}
		num += FJOGJGODAFJ.CalculateSize(NIKPKPNBPOH);
		if (FIFIEPHLCOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIFIEPHLCOB);
		}
		if (JEFFMDICBHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEFFMDICBHP);
		}
		return num;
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
				MMBJPNLJEAN = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CADLAMMEJAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HBJGGEINBKN.AddEntriesFrom(NJLELAOLJLP, DBOGJDIKLDF);
				break;
			case 42u:
				KAELKLGMDOC.AddEntriesFrom(NJLELAOLJLP, OEPEAJMJDEC);
				break;
			case 50u:
				IPJGEMPJICC = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				IKNMNCMPEJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				FJOGJGODAFJ.AddEntriesFrom(NJLELAOLJLP, NIKPKPNBPOH);
				break;
			case 72u:
				FIFIEPHLCOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JEFFMDICBHP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MACEAPGDEPD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MMBJPNLJEAN != 0)
		{
			num ^= MMBJPNLJEAN.GetHashCode();
		}
		if (CADLAMMEJAC != 0)
		{
			num ^= CADLAMMEJAC.GetHashCode();
		}
		num ^= HBJGGEINBKN.GetHashCode();
		num ^= KAELKLGMDOC.GetHashCode();
		if (IPJGEMPJICC.Length != 0)
		{
			num ^= IPJGEMPJICC.GetHashCode();
		}
		if (IKNMNCMPEJI != 0)
		{
			num ^= IKNMNCMPEJI.GetHashCode();
		}
		num ^= FJOGJGODAFJ.GetHashCode();
		if (FIFIEPHLCOB != 0)
		{
			num ^= FIFIEPHLCOB.GetHashCode();
		}
		if (JEFFMDICBHP != 0)
		{
			num ^= JEFFMDICBHP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MACEAPGDEPD()
	{
	}

	[DebuggerNonUserCode]
	public MACEAPGDEPD(MACEAPGDEPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NJJJMMKLFCK = FAGMGGJEEDO.NJJJMMKLFCK;
		MAIEIOOCLAG = FAGMGGJEEDO.MAIEIOOCLAG;
		HBJGGEINBKN = FAGMGGJEEDO.HBJGGEINBKN.Clone();
		KAELKLGMDOC = FAGMGGJEEDO.KAELKLGMDOC.Clone();
		DEBHCAPEHGH = FAGMGGJEEDO.DEBHCAPEHGH;
		JJEAOMBBFED = FAGMGGJEEDO.JJEAOMBBFED;
		FJOGJGODAFJ = FAGMGGJEEDO.FJOGJGODAFJ.Clone();
		IPGBPGPCANC = FAGMGGJEEDO.IPGBPGPCANC;
		KEBFINHJHCP = FAGMGGJEEDO.KEBFINHJHCP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MMBJPNLJEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MMBJPNLJEAN);
		}
		if (CADLAMMEJAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CADLAMMEJAC);
		}
		HBJGGEINBKN.WriteTo(PIDKCNDGKEF, DBOGJDIKLDF);
		KAELKLGMDOC.WriteTo(PIDKCNDGKEF, OEPEAJMJDEC);
		if (IPJGEMPJICC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IPJGEMPJICC);
		}
		if (IKNMNCMPEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IKNMNCMPEJI);
		}
		FJOGJGODAFJ.WriteTo(PIDKCNDGKEF, NIKPKPNBPOH);
		if (FIFIEPHLCOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FIFIEPHLCOB);
		}
		if (JEFFMDICBHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JEFFMDICBHP);
		}
	}

	[DebuggerNonUserCode]
	public MACEAPGDEPD Clone()
	{
		return new MACEAPGDEPD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MACEAPGDEPD FAGMGGJEEDO)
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
		if (MMBJPNLJEAN != FAGMGGJEEDO.MMBJPNLJEAN)
		{
			return false;
		}
		if (CADLAMMEJAC != FAGMGGJEEDO.CADLAMMEJAC)
		{
			return false;
		}
		if (!HBJGGEINBKN.Equals(FAGMGGJEEDO.HBJGGEINBKN))
		{
			return false;
		}
		if (!KAELKLGMDOC.Equals(FAGMGGJEEDO.KAELKLGMDOC))
		{
			return false;
		}
		if (IPJGEMPJICC != FAGMGGJEEDO.IPJGEMPJICC)
		{
			return false;
		}
		if (IKNMNCMPEJI != FAGMGGJEEDO.IKNMNCMPEJI)
		{
			return false;
		}
		if (!FJOGJGODAFJ.Equals(FAGMGGJEEDO.FJOGJGODAFJ))
		{
			return false;
		}
		if (FIFIEPHLCOB != FAGMGGJEEDO.FIFIEPHLCOB)
		{
			return false;
		}
		if (JEFFMDICBHP != FAGMGGJEEDO.JEFFMDICBHP)
		{
			return false;
		}
		return true;
	}
}
