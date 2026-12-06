using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DLDBAFBBOPO : FNJFJGIKAEC, IMessage<DLDBAFBBOPO>, IMessage, IEquatable<DLDBAFBBOPO>, IDeepCloneable<DLDBAFBBOPO>
{
	private static readonly MessageParser<DLDBAFBBOPO> MMNJJHHIGGP = new MessageParser<DLDBAFBBOPO>(() => new DLDBAFBBOPO());

	public const int CIOPFFLEHGG = 1;

	private uint JFMOFMFFALJ;

	public const int LOKIHLOOAMH = 2;

	private uint GCCDKFEGDIH;

	public const int BEOAMKFKLEP = 3;

	private uint AHJBMIDIICP;

	public const int AJLLJMDOFAN = 4;

	private static readonly FieldCodec<uint> NGIHLJCHKPN = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KBCMNOMFALP = new RepeatedField<uint>();

	public const int HEHNHDPELOH = 5;

	private static readonly FieldCodec<uint> MDBDILJPJII = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GGCEBKMCGJL = new RepeatedField<uint>();

	public const int FCJAEDLEMPE = 6;

	private uint DHDKGCHNJKL;

	public const int KMAPOKPKLCO = 7;

	private uint PHOECEIGIIN;

	public const int DMMBPCDNENK = 8;

	private uint MFDHKLEGMMO;

	public const int IMEPLHOBPIM = 9;

	private uint PIKAIMAJPJL;

	public const int CAMPPAEKIGJ = 10;

	private uint BJLHNBJNKGJ;

	public const int ALDCHADLABO = 11;

	private uint FONMBFCDELK;

	[DebuggerNonUserCode]
	public static MessageParser<DLDBAFBBOPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HJEIEMAONMA
	{
		get
		{
			return JFMOFMFFALJ;
		}
		set
		{
			JFMOFMFFALJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHJBFEOEGCI
	{
		get
		{
			return GCCDKFEGDIH;
		}
		set
		{
			GCCDKFEGDIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JEFMOHBLKHP
	{
		get
		{
			return AHJBMIDIICP;
		}
		set
		{
			AHJBMIDIICP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DDNHLNIOAKD => KBCMNOMFALP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JIBCFOOFJLB => GGCEBKMCGJL;

	[DebuggerNonUserCode]
	public uint BJKCLHMAGEO
	{
		get
		{
			return DHDKGCHNJKL;
		}
		set
		{
			DHDKGCHNJKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHLCHNIHNKL
	{
		get
		{
			return PHOECEIGIIN;
		}
		set
		{
			PHOECEIGIIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EBCHPGKNGHA
	{
		get
		{
			return MFDHKLEGMMO;
		}
		set
		{
			MFDHKLEGMMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCCJJODANIC
	{
		get
		{
			return PIKAIMAJPJL;
		}
		set
		{
			PIKAIMAJPJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GONHJBCAMDO
	{
		get
		{
			return BJLHNBJNKGJ;
		}
		set
		{
			BJLHNBJNKGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFNGEMKGEHL
	{
		get
		{
			return FONMBFCDELK;
		}
		set
		{
			FONMBFCDELK = value;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLDBAFBBOPO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HJEIEMAONMA != 0)
		{
			num ^= HJEIEMAONMA.GetHashCode();
		}
		if (FHJBFEOEGCI != 0)
		{
			num ^= FHJBFEOEGCI.GetHashCode();
		}
		if (JEFMOHBLKHP != 0)
		{
			num ^= JEFMOHBLKHP.GetHashCode();
		}
		num ^= KBCMNOMFALP.GetHashCode();
		num ^= GGCEBKMCGJL.GetHashCode();
		if (BJKCLHMAGEO != 0)
		{
			num ^= BJKCLHMAGEO.GetHashCode();
		}
		if (OHLCHNIHNKL != 0)
		{
			num ^= OHLCHNIHNKL.GetHashCode();
		}
		if (EBCHPGKNGHA != 0)
		{
			num ^= EBCHPGKNGHA.GetHashCode();
		}
		if (PCCJJODANIC != 0)
		{
			num ^= PCCJJODANIC.GetHashCode();
		}
		if (GONHJBCAMDO != 0)
		{
			num ^= GONHJBCAMDO.GetHashCode();
		}
		if (MFNGEMKGEHL != 0)
		{
			num ^= MFNGEMKGEHL.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public DLDBAFBBOPO Clone()
	{
		return new DLDBAFBBOPO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HJEIEMAONMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJEIEMAONMA);
		}
		if (FHJBFEOEGCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHJBFEOEGCI);
		}
		if (JEFMOHBLKHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEFMOHBLKHP);
		}
		num += KBCMNOMFALP.CalculateSize(NGIHLJCHKPN);
		num += GGCEBKMCGJL.CalculateSize(MDBDILJPJII);
		if (BJKCLHMAGEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJKCLHMAGEO);
		}
		if (OHLCHNIHNKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHLCHNIHNKL);
		}
		if (EBCHPGKNGHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBCHPGKNGHA);
		}
		if (PCCJJODANIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCCJJODANIC);
		}
		if (GONHJBCAMDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GONHJBCAMDO);
		}
		if (MFNGEMKGEHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFNGEMKGEHL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DLDBAFBBOPO(DLDBAFBBOPO FAGMGGJEEDO)
		: this()
	{
		JFMOFMFFALJ = FAGMGGJEEDO.JFMOFMFFALJ;
		GCCDKFEGDIH = FAGMGGJEEDO.GCCDKFEGDIH;
		AHJBMIDIICP = FAGMGGJEEDO.AHJBMIDIICP;
		KBCMNOMFALP = FAGMGGJEEDO.KBCMNOMFALP.Clone();
		GGCEBKMCGJL = FAGMGGJEEDO.GGCEBKMCGJL.Clone();
		DHDKGCHNJKL = FAGMGGJEEDO.DHDKGCHNJKL;
		PHOECEIGIIN = FAGMGGJEEDO.PHOECEIGIIN;
		MFDHKLEGMMO = FAGMGGJEEDO.MFDHKLEGMMO;
		PIKAIMAJPJL = FAGMGGJEEDO.PIKAIMAJPJL;
		BJLHNBJNKGJ = FAGMGGJEEDO.BJLHNBJNKGJ;
		FONMBFCDELK = FAGMGGJEEDO.FONMBFCDELK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HJEIEMAONMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HJEIEMAONMA);
		}
		if (FHJBFEOEGCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHJBFEOEGCI);
		}
		if (JEFMOHBLKHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JEFMOHBLKHP);
		}
		KBCMNOMFALP.WriteTo(PIDKCNDGKEF, NGIHLJCHKPN);
		GGCEBKMCGJL.WriteTo(PIDKCNDGKEF, MDBDILJPJII);
		if (BJKCLHMAGEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BJKCLHMAGEO);
		}
		if (OHLCHNIHNKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OHLCHNIHNKL);
		}
		if (EBCHPGKNGHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EBCHPGKNGHA);
		}
		if (PCCJJODANIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PCCJJODANIC);
		}
		if (GONHJBCAMDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(GONHJBCAMDO);
		}
		if (MFNGEMKGEHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MFNGEMKGEHL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DLDBAFBBOPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HJEIEMAONMA != FAGMGGJEEDO.HJEIEMAONMA)
		{
			return false;
		}
		if (FHJBFEOEGCI != FAGMGGJEEDO.FHJBFEOEGCI)
		{
			return false;
		}
		if (JEFMOHBLKHP != FAGMGGJEEDO.JEFMOHBLKHP)
		{
			return false;
		}
		if (!KBCMNOMFALP.Equals(FAGMGGJEEDO.KBCMNOMFALP))
		{
			return false;
		}
		if (!GGCEBKMCGJL.Equals(FAGMGGJEEDO.GGCEBKMCGJL))
		{
			return false;
		}
		if (BJKCLHMAGEO != FAGMGGJEEDO.BJKCLHMAGEO)
		{
			return false;
		}
		if (OHLCHNIHNKL != FAGMGGJEEDO.OHLCHNIHNKL)
		{
			return false;
		}
		if (EBCHPGKNGHA != FAGMGGJEEDO.EBCHPGKNGHA)
		{
			return false;
		}
		if (PCCJJODANIC != FAGMGGJEEDO.PCCJJODANIC)
		{
			return false;
		}
		if (GONHJBCAMDO != FAGMGGJEEDO.GONHJBCAMDO)
		{
			return false;
		}
		if (MFNGEMKGEHL != FAGMGGJEEDO.MFNGEMKGEHL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DLDBAFBBOPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HJEIEMAONMA != 0)
			{
				HJEIEMAONMA = FAGMGGJEEDO.HJEIEMAONMA;
			}
			if (FAGMGGJEEDO.FHJBFEOEGCI != 0)
			{
				FHJBFEOEGCI = FAGMGGJEEDO.FHJBFEOEGCI;
			}
			if (FAGMGGJEEDO.JEFMOHBLKHP != 0)
			{
				JEFMOHBLKHP = FAGMGGJEEDO.JEFMOHBLKHP;
			}
			KBCMNOMFALP.Add(FAGMGGJEEDO.KBCMNOMFALP);
			GGCEBKMCGJL.Add(FAGMGGJEEDO.GGCEBKMCGJL);
			if (FAGMGGJEEDO.BJKCLHMAGEO != 0)
			{
				BJKCLHMAGEO = FAGMGGJEEDO.BJKCLHMAGEO;
			}
			if (FAGMGGJEEDO.OHLCHNIHNKL != 0)
			{
				OHLCHNIHNKL = FAGMGGJEEDO.OHLCHNIHNKL;
			}
			if (FAGMGGJEEDO.EBCHPGKNGHA != 0)
			{
				EBCHPGKNGHA = FAGMGGJEEDO.EBCHPGKNGHA;
			}
			if (FAGMGGJEEDO.PCCJJODANIC != 0)
			{
				PCCJJODANIC = FAGMGGJEEDO.PCCJJODANIC;
			}
			if (FAGMGGJEEDO.GONHJBCAMDO != 0)
			{
				GONHJBCAMDO = FAGMGGJEEDO.GONHJBCAMDO;
			}
			if (FAGMGGJEEDO.MFNGEMKGEHL != 0)
			{
				MFNGEMKGEHL = FAGMGGJEEDO.MFNGEMKGEHL;
			}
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
				HJEIEMAONMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FHJBFEOEGCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JEFMOHBLKHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				KBCMNOMFALP.AddEntriesFrom(NJLELAOLJLP, NGIHLJCHKPN);
				break;
			case 40u:
			case 42u:
				GGCEBKMCGJL.AddEntriesFrom(NJLELAOLJLP, MDBDILJPJII);
				break;
			case 48u:
				BJKCLHMAGEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OHLCHNIHNKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EBCHPGKNGHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PCCJJODANIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				GONHJBCAMDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MFNGEMKGEHL = NJLELAOLJLP.ReadUInt32();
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
	public DLDBAFBBOPO()
	{
	}
}
