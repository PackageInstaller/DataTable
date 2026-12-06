using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGHLEDCLKFP : FNJFJGIKAEC, IMessage<KGHLEDCLKFP>, IMessage, IEquatable<KGHLEDCLKFP>, IDeepCloneable<KGHLEDCLKFP>
{
	private static readonly MessageParser<KGHLEDCLKFP> MMNJJHHIGGP = new MessageParser<KGHLEDCLKFP>(() => new KGHLEDCLKFP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CJNAAJNBDDD = 2;

	private uint NIIEPDKCAGH;

	public const int BNKKNAFEJLO = 3;

	private uint ICFBKCJAPOK;

	public const int IIKELDLOOFM = 4;

	private uint IHHBEMMENOH;

	public const int OOHHPNGMAJH = 5;

	private static readonly MapField<uint, uint>.Codec EKOFHIJHFOC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> EKCPKCLHPOP = new MapField<uint, uint>();

	public const int IDDCCEEDIKK = 6;

	private static readonly FieldCodec<uint> IKPNCABBBFP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JMGDKMOLFMP = new RepeatedField<uint>();

	public const int GCPIGCIAAAD = 7;

	private static readonly FieldCodec<uint> NHMCBFGJHFJ = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> PPDHPIAJNPM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KGHLEDCLKFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OCNCJAOJOKJ => EKCPKCLHPOP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BNNPIGHEGDI => JMGDKMOLFMP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMHBAMBLBGD => PPDHPIAJNPM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public MapField<uint, uint> FLJLLILPOHI => OCNCJAOJOKJ;

	public RepeatedField<uint> MLDLIHPEINM => BNNPIGHEGDI;

	public RepeatedField<uint> OPAHOKGLBAB => AMHBAMBLBGD;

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
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				EKCPKCLHPOP.AddEntriesFrom(NJLELAOLJLP, EKOFHIJHFOC);
				break;
			case 48u:
			case 50u:
				JMGDKMOLFMP.AddEntriesFrom(NJLELAOLJLP, IKPNCABBBFP);
				break;
			case 56u:
			case 58u:
				PPDHPIAJNPM.AddEntriesFrom(NJLELAOLJLP, NHMCBFGJHFJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KGHLEDCLKFP FAGMGGJEEDO)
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
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!OCNCJAOJOKJ.Equals(FAGMGGJEEDO.OCNCJAOJOKJ))
		{
			return false;
		}
		if (!JMGDKMOLFMP.Equals(FAGMGGJEEDO.JMGDKMOLFMP))
		{
			return false;
		}
		if (!PPDHPIAJNPM.Equals(FAGMGGJEEDO.PPDHPIAJNPM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGHLEDCLKFP);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KGHLEDCLKFP Clone()
	{
		return new KGHLEDCLKFP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= OCNCJAOJOKJ.GetHashCode();
		num ^= JMGDKMOLFMP.GetHashCode();
		return num ^ PPDHPIAJNPM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGHLEDCLKFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JIIEFKICIIB != 0)
			{
				JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
			{
				IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
			}
			EKCPKCLHPOP.Add(FAGMGGJEEDO.EKCPKCLHPOP);
			JMGDKMOLFMP.Add(FAGMGGJEEDO.JMGDKMOLFMP);
			PPDHPIAJNPM.Add(FAGMGGJEEDO.PPDHPIAJNPM);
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
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		EKCPKCLHPOP.WriteTo(PIDKCNDGKEF, EKOFHIJHFOC);
		JMGDKMOLFMP.WriteTo(PIDKCNDGKEF, IKPNCABBBFP);
		PPDHPIAJNPM.WriteTo(PIDKCNDGKEF, NHMCBFGJHFJ);
	}

	[DebuggerNonUserCode]
	public KGHLEDCLKFP()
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
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		num += EKCPKCLHPOP.CalculateSize(EKOFHIJHFOC);
		num += JMGDKMOLFMP.CalculateSize(IKPNCABBBFP);
		return num + PPDHPIAJNPM.CalculateSize(NHMCBFGJHFJ);
	}

	[DebuggerNonUserCode]
	public KGHLEDCLKFP(KGHLEDCLKFP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		EKCPKCLHPOP = FAGMGGJEEDO.EKCPKCLHPOP.Clone();
		JMGDKMOLFMP = FAGMGGJEEDO.JMGDKMOLFMP.Clone();
		PPDHPIAJNPM = FAGMGGJEEDO.PPDHPIAJNPM.Clone();
	}
}
