using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FFJJNEONBLD : FNJFJGIKAEC, IMessage<FFJJNEONBLD>, IMessage, IEquatable<FFJJNEONBLD>, IDeepCloneable<FFJJNEONBLD>
{
	private static readonly MessageParser<FFJJNEONBLD> MMNJJHHIGGP = new MessageParser<FFJJNEONBLD>(() => new FFJJNEONBLD());

	public const int CIOPFFLEHGG = 1;

	private uint JFMOFMFFALJ;

	public const int LOKIHLOOAMH = 2;

	private uint GCCDKFEGDIH;

	public const int CLILHAMIFAB = 3;

	private uint DCBBCJIIDCN;

	public const int BEOAMKFKLEP = 4;

	private uint AHJBMIDIICP;

	public const int IKNBGPJEICO = 5;

	private uint MHFCHMELGHB;

	public const int LONKEKAPPOI = 6;

	private uint NBAPJJGEFNG;

	public const int BIOJIEJHLJB = 7;

	private uint OCAPAMMDJAB;

	public const int NNOKOGHMFCF = 8;

	private uint MHLLLBCPCEL;

	public const int AKHCGEEBGAM = 9;

	private uint JMNDAFAGCGB;

	public const int PKBFCBGCPAO = 10;

	private static readonly MapField<uint, uint>.Codec JCDPDHOJKCJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> BPPCLBOLBEJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FFJJNEONBLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IEGAJMOONLF
	{
		get
		{
			return DCBBCJIIDCN;
		}
		set
		{
			DCBBCJIIDCN = value;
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
	public uint PJIIEPNFMIB
	{
		get
		{
			return MHFCHMELGHB;
		}
		set
		{
			MHFCHMELGHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBKGJNEOIGK
	{
		get
		{
			return NBAPJJGEFNG;
		}
		set
		{
			NBAPJJGEFNG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKMGLDEPLLK
	{
		get
		{
			return OCAPAMMDJAB;
		}
		set
		{
			OCAPAMMDJAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOKCNCEMFNL
	{
		get
		{
			return MHLLLBCPCEL;
		}
		set
		{
			MHLLLBCPCEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HHLIIOFCJDL
	{
		get
		{
			return JMNDAFAGCGB;
		}
		set
		{
			JMNDAFAGCGB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PMKEOLFIDEI => BPPCLBOLBEJ;

	[DebuggerNonUserCode]
	public bool Equals(FFJJNEONBLD FAGMGGJEEDO)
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
		if (IEGAJMOONLF != FAGMGGJEEDO.IEGAJMOONLF)
		{
			return false;
		}
		if (JEFMOHBLKHP != FAGMGGJEEDO.JEFMOHBLKHP)
		{
			return false;
		}
		if (PJIIEPNFMIB != FAGMGGJEEDO.PJIIEPNFMIB)
		{
			return false;
		}
		if (HBKGJNEOIGK != FAGMGGJEEDO.HBKGJNEOIGK)
		{
			return false;
		}
		if (KKMGLDEPLLK != FAGMGGJEEDO.KKMGLDEPLLK)
		{
			return false;
		}
		if (AOKCNCEMFNL != FAGMGGJEEDO.AOKCNCEMFNL)
		{
			return false;
		}
		if (HHLIIOFCJDL != FAGMGGJEEDO.HHLIIOFCJDL)
		{
			return false;
		}
		if (!PMKEOLFIDEI.Equals(FAGMGGJEEDO.PMKEOLFIDEI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFJJNEONBLD FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.IEGAJMOONLF != 0)
			{
				IEGAJMOONLF = FAGMGGJEEDO.IEGAJMOONLF;
			}
			if (FAGMGGJEEDO.JEFMOHBLKHP != 0)
			{
				JEFMOHBLKHP = FAGMGGJEEDO.JEFMOHBLKHP;
			}
			if (FAGMGGJEEDO.PJIIEPNFMIB != 0)
			{
				PJIIEPNFMIB = FAGMGGJEEDO.PJIIEPNFMIB;
			}
			if (FAGMGGJEEDO.HBKGJNEOIGK != 0)
			{
				HBKGJNEOIGK = FAGMGGJEEDO.HBKGJNEOIGK;
			}
			if (FAGMGGJEEDO.KKMGLDEPLLK != 0)
			{
				KKMGLDEPLLK = FAGMGGJEEDO.KKMGLDEPLLK;
			}
			if (FAGMGGJEEDO.AOKCNCEMFNL != 0)
			{
				AOKCNCEMFNL = FAGMGGJEEDO.AOKCNCEMFNL;
			}
			if (FAGMGGJEEDO.HHLIIOFCJDL != 0)
			{
				HHLIIOFCJDL = FAGMGGJEEDO.HHLIIOFCJDL;
			}
			BPPCLBOLBEJ.Add(FAGMGGJEEDO.BPPCLBOLBEJ);
		}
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
		if (IEGAJMOONLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEGAJMOONLF);
		}
		if (JEFMOHBLKHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEFMOHBLKHP);
		}
		if (PJIIEPNFMIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJIIEPNFMIB);
		}
		if (HBKGJNEOIGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBKGJNEOIGK);
		}
		if (KKMGLDEPLLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKMGLDEPLLK);
		}
		if (AOKCNCEMFNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOKCNCEMFNL);
		}
		if (HHLIIOFCJDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHLIIOFCJDL);
		}
		return num + BPPCLBOLBEJ.CalculateSize(JCDPDHOJKCJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFJJNEONBLD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				IEGAJMOONLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JEFMOHBLKHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PJIIEPNFMIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HBKGJNEOIGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KKMGLDEPLLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				AOKCNCEMFNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HHLIIOFCJDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				BPPCLBOLBEJ.AddEntriesFrom(NJLELAOLJLP, JCDPDHOJKCJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FFJJNEONBLD(FFJJNEONBLD FAGMGGJEEDO)
		: this()
	{
		JFMOFMFFALJ = FAGMGGJEEDO.JFMOFMFFALJ;
		GCCDKFEGDIH = FAGMGGJEEDO.GCCDKFEGDIH;
		DCBBCJIIDCN = FAGMGGJEEDO.DCBBCJIIDCN;
		AHJBMIDIICP = FAGMGGJEEDO.AHJBMIDIICP;
		MHFCHMELGHB = FAGMGGJEEDO.MHFCHMELGHB;
		NBAPJJGEFNG = FAGMGGJEEDO.NBAPJJGEFNG;
		OCAPAMMDJAB = FAGMGGJEEDO.OCAPAMMDJAB;
		MHLLLBCPCEL = FAGMGGJEEDO.MHLLLBCPCEL;
		JMNDAFAGCGB = FAGMGGJEEDO.JMNDAFAGCGB;
		BPPCLBOLBEJ = FAGMGGJEEDO.BPPCLBOLBEJ.Clone();
	}

	[DebuggerNonUserCode]
	public FFJJNEONBLD Clone()
	{
		return new FFJJNEONBLD(this);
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
		if (IEGAJMOONLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEGAJMOONLF);
		}
		if (JEFMOHBLKHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JEFMOHBLKHP);
		}
		if (PJIIEPNFMIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PJIIEPNFMIB);
		}
		if (HBKGJNEOIGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HBKGJNEOIGK);
		}
		if (KKMGLDEPLLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KKMGLDEPLLK);
		}
		if (AOKCNCEMFNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AOKCNCEMFNL);
		}
		if (HHLIIOFCJDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HHLIIOFCJDL);
		}
		BPPCLBOLBEJ.WriteTo(PIDKCNDGKEF, JCDPDHOJKCJ);
	}

	public override long GetID()
	{
		return 0L;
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
		if (IEGAJMOONLF != 0)
		{
			num ^= IEGAJMOONLF.GetHashCode();
		}
		if (JEFMOHBLKHP != 0)
		{
			num ^= JEFMOHBLKHP.GetHashCode();
		}
		if (PJIIEPNFMIB != 0)
		{
			num ^= PJIIEPNFMIB.GetHashCode();
		}
		if (HBKGJNEOIGK != 0)
		{
			num ^= HBKGJNEOIGK.GetHashCode();
		}
		if (KKMGLDEPLLK != 0)
		{
			num ^= KKMGLDEPLLK.GetHashCode();
		}
		if (AOKCNCEMFNL != 0)
		{
			num ^= AOKCNCEMFNL.GetHashCode();
		}
		if (HHLIIOFCJDL != 0)
		{
			num ^= HHLIIOFCJDL.GetHashCode();
		}
		return num ^ PMKEOLFIDEI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FFJJNEONBLD()
	{
	}
}
