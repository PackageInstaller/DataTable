using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KALOCHMCOHF : FNJFJGIKAEC, IMessage<KALOCHMCOHF>, IMessage, IEquatable<KALOCHMCOHF>, IDeepCloneable<KALOCHMCOHF>
{
	private static readonly MessageParser<KALOCHMCOHF> MMNJJHHIGGP = new MessageParser<KALOCHMCOHF>(() => new KALOCHMCOHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GIMCMGBDADO = 3;

	private uint NAJGFJAGDGJ;

	public const int DIICMDLCMNF = 4;

	private uint FOLJPILPLHD;

	public const int PMLCLDEGOLH = 5;

	private static readonly MapField<uint, uint>.Codec PPGAAPKPGIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> MPPPJKIKKHK = new MapField<uint, uint>();

	public const int LGGHMEGCALN = 6;

	private uint MJLALMLBKDN;

	public const int KHLLKGABKOE = 7;

	private uint DCAHDIFBIOI;

	public const int JKICEIKGBEB = 8;

	private uint LHFNDCFJGNF;

	public const int HFMBNFIPEOJ = 9;

	private uint PBEPHCECAKO;

	public const int OFFIFIPFKHJ = 10;

	private uint BGFHCKGKCGD;

	public const int JGCGNPNEGIB = 11;

	private uint BKMIOHBJBGF;

	[DebuggerNonUserCode]
	public static MessageParser<KALOCHMCOHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionTurnReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOPAICMDPOL
	{
		get
		{
			return FOLJPILPLHD;
		}
		set
		{
			FOLJPILPLHD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GNJKGBELHGP => MPPPJKIKKHK;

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
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGKLCJDOCLJ
	{
		get
		{
			return LHFNDCFJGNF;
		}
		set
		{
			LHFNDCFJGNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGOPFNGEIFF
	{
		get
		{
			return PBEPHCECAKO;
		}
		set
		{
			PBEPHCECAKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIAPINLJFNK
	{
		get
		{
			return BGFHCKGKCGD;
		}
		set
		{
			BGFHCKGKCGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FPNKOKEIEKJ
	{
		get
		{
			return BKMIOHBJBGF;
		}
		set
		{
			BKMIOHBJBGF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint OJMENHBDBCD => BEILDEGLDFI;

	public uint IJFJONNIFFO => MOPAICMDPOL;

	public MapField<uint, uint> NBKKKPFOKHE => GNJKGBELHGP;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint HEBFFNLBPHH => NLFJFHKMJDB;

	public uint AJFDMNGKIFO => IGKLCJDOCLJ;

	public uint OENDJPILCKP => PGOPFNGEIFF;

	public uint OGPLOHPBBPM => CIAPINLJFNK;

	public uint OPDAENGABFO => FPNKOKEIEKJ;

	[DebuggerNonUserCode]
	public KALOCHMCOHF Clone()
	{
		return new KALOCHMCOHF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (BEILDEGLDFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BEILDEGLDFI);
		}
		if (MOPAICMDPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MOPAICMDPOL);
		}
		MPPPJKIKKHK.WriteTo(PIDKCNDGKEF, PPGAAPKPGIF);
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
		if (IGKLCJDOCLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IGKLCJDOCLJ);
		}
		if (PGOPFNGEIFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PGOPFNGEIFF);
		}
		if (CIAPINLJFNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CIAPINLJFNK);
		}
		if (FPNKOKEIEKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FPNKOKEIEKJ);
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
			case 16u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BEILDEGLDFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MOPAICMDPOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				MPPPJKIKKHK.AddEntriesFrom(NJLELAOLJLP, PPGAAPKPGIF);
				break;
			case 48u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IGKLCJDOCLJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PGOPFNGEIFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				CIAPINLJFNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				FPNKOKEIEKJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KALOCHMCOHF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (BEILDEGLDFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEILDEGLDFI);
		}
		if (MOPAICMDPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOPAICMDPOL);
		}
		num += MPPPJKIKKHK.CalculateSize(PPGAAPKPGIF);
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		if (IGKLCJDOCLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGKLCJDOCLJ);
		}
		if (PGOPFNGEIFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGOPFNGEIFF);
		}
		if (CIAPINLJFNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIAPINLJFNK);
		}
		if (FPNKOKEIEKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPNKOKEIEKJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KALOCHMCOHF FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (BEILDEGLDFI != FAGMGGJEEDO.BEILDEGLDFI)
		{
			return false;
		}
		if (MOPAICMDPOL != FAGMGGJEEDO.MOPAICMDPOL)
		{
			return false;
		}
		if (!GNJKGBELHGP.Equals(FAGMGGJEEDO.GNJKGBELHGP))
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		if (IGKLCJDOCLJ != FAGMGGJEEDO.IGKLCJDOCLJ)
		{
			return false;
		}
		if (PGOPFNGEIFF != FAGMGGJEEDO.PGOPFNGEIFF)
		{
			return false;
		}
		if (CIAPINLJFNK != FAGMGGJEEDO.CIAPINLJFNK)
		{
			return false;
		}
		if (FPNKOKEIEKJ != FAGMGGJEEDO.FPNKOKEIEKJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KALOCHMCOHF()
	{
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (BEILDEGLDFI != 0)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (MOPAICMDPOL != 0)
		{
			num ^= MOPAICMDPOL.GetHashCode();
		}
		num ^= GNJKGBELHGP.GetHashCode();
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		if (IGKLCJDOCLJ != 0)
		{
			num ^= IGKLCJDOCLJ.GetHashCode();
		}
		if (PGOPFNGEIFF != 0)
		{
			num ^= PGOPFNGEIFF.GetHashCode();
		}
		if (CIAPINLJFNK != 0)
		{
			num ^= CIAPINLJFNK.GetHashCode();
		}
		if (FPNKOKEIEKJ != 0)
		{
			num ^= FPNKOKEIEKJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KALOCHMCOHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.BEILDEGLDFI != 0)
			{
				BEILDEGLDFI = FAGMGGJEEDO.BEILDEGLDFI;
			}
			if (FAGMGGJEEDO.MOPAICMDPOL != 0)
			{
				MOPAICMDPOL = FAGMGGJEEDO.MOPAICMDPOL;
			}
			MPPPJKIKKHK.Add(FAGMGGJEEDO.MPPPJKIKKHK);
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
			{
				NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
			}
			if (FAGMGGJEEDO.IGKLCJDOCLJ != 0)
			{
				IGKLCJDOCLJ = FAGMGGJEEDO.IGKLCJDOCLJ;
			}
			if (FAGMGGJEEDO.PGOPFNGEIFF != 0)
			{
				PGOPFNGEIFF = FAGMGGJEEDO.PGOPFNGEIFF;
			}
			if (FAGMGGJEEDO.CIAPINLJFNK != 0)
			{
				CIAPINLJFNK = FAGMGGJEEDO.CIAPINLJFNK;
			}
			if (FAGMGGJEEDO.FPNKOKEIEKJ != 0)
			{
				FPNKOKEIEKJ = FAGMGGJEEDO.FPNKOKEIEKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public KALOCHMCOHF(KALOCHMCOHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ;
		FOLJPILPLHD = FAGMGGJEEDO.FOLJPILPLHD;
		MPPPJKIKKHK = FAGMGGJEEDO.MPPPJKIKKHK.Clone();
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
		LHFNDCFJGNF = FAGMGGJEEDO.LHFNDCFJGNF;
		PBEPHCECAKO = FAGMGGJEEDO.PBEPHCECAKO;
		BGFHCKGKCGD = FAGMGGJEEDO.BGFHCKGKCGD;
		BKMIOHBJBGF = FAGMGGJEEDO.BKMIOHBJBGF;
	}
}
