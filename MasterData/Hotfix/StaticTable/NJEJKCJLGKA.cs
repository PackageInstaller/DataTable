using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJEJKCJLGKA : FNJFJGIKAEC, IMessage<NJEJKCJLGKA>, IMessage, IEquatable<NJEJKCJLGKA>, IDeepCloneable<NJEJKCJLGKA>
{
	private static readonly MessageParser<NJEJKCJLGKA> MMNJJHHIGGP = new MessageParser<NJEJKCJLGKA>(() => new NJEJKCJLGKA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PIDPMFPMCMN = 2;

	private uint CIABCFFILML;

	public const int JAMFBGDJJNC = 3;

	private uint MKCBABGIMHC;

	public const int KIEEPKHDNFG = 4;

	private uint FLNEEFJBKHE;

	public const int DNJFCCEFLGO = 5;

	private uint EMMHMAKDJEA;

	public const int BINPOJIADDC = 6;

	private static readonly FieldCodec<uint> JEHGLJNHJIC = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> DBFFOJJDOID = new RepeatedField<uint>();

	public const int PGEEPEAAPMB = 7;

	private static readonly FieldCodec<uint> PJLFMJGMLJI = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> MNHPMLDNJAI = new RepeatedField<uint>();

	public const int AEAFGPOMLGN = 8;

	private static readonly FieldCodec<uint> GLLKMKJPPDH = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JIIPHCJDNIB = new RepeatedField<uint>();

	public const int AFAEPOOPEBL = 9;

	private static readonly FieldCodec<uint> EIENOIKEEJI = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> MHDCBHFPNKC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NJEJKCJLGKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyLevelGroupConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NCDDOALNMOE
	{
		get
		{
			return CIABCFFILML;
		}
		set
		{
			CIABCFFILML = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPBHCECOEDL
	{
		get
		{
			return MKCBABGIMHC;
		}
		set
		{
			MKCBABGIMHC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGEGEFAMNJP
	{
		get
		{
			return FLNEEFJBKHE;
		}
		set
		{
			FLNEEFJBKHE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CNKAPIOBDKI
	{
		get
		{
			return EMMHMAKDJEA;
		}
		set
		{
			EMMHMAKDJEA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JKGMEIFDGFH => DBFFOJJDOID;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IMNDMHLAIHM => MNHPMLDNJAI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LDCMIIHGPFC => JIIPHCJDNIB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ELJAPKJGCEB => MHDCBHFPNKC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LBBIJACAJBE => NCDDOALNMOE;

	public uint ECDKBGDEBBK => EPBHCECOEDL;

	public uint IFNNONALBMP => HGEGEFAMNJP;

	public uint EOOJNLOIJMP => CNKAPIOBDKI;

	public RepeatedField<uint> MMOHAPEIIKD => JKGMEIFDGFH;

	public RepeatedField<uint> MGBGINBLPBL => IMNDMHLAIHM;

	public RepeatedField<uint> GMEMOMKDMGE => LDCMIIHGPFC;

	public RepeatedField<uint> LGPNGBGILBJ => ELJAPKJGCEB;

	[DebuggerNonUserCode]
	public NJEJKCJLGKA(NJEJKCJLGKA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CIABCFFILML = FAGMGGJEEDO.CIABCFFILML;
		MKCBABGIMHC = FAGMGGJEEDO.MKCBABGIMHC;
		FLNEEFJBKHE = FAGMGGJEEDO.FLNEEFJBKHE;
		EMMHMAKDJEA = FAGMGGJEEDO.EMMHMAKDJEA;
		DBFFOJJDOID = FAGMGGJEEDO.DBFFOJJDOID.Clone();
		MNHPMLDNJAI = FAGMGGJEEDO.MNHPMLDNJAI.Clone();
		JIIPHCJDNIB = FAGMGGJEEDO.JIIPHCJDNIB.Clone();
		MHDCBHFPNKC = FAGMGGJEEDO.MHDCBHFPNKC.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NCDDOALNMOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCDDOALNMOE);
		}
		if (EPBHCECOEDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPBHCECOEDL);
		}
		if (HGEGEFAMNJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGEGEFAMNJP);
		}
		if (CNKAPIOBDKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNKAPIOBDKI);
		}
		num += DBFFOJJDOID.CalculateSize(JEHGLJNHJIC);
		num += MNHPMLDNJAI.CalculateSize(PJLFMJGMLJI);
		num += JIIPHCJDNIB.CalculateSize(GLLKMKJPPDH);
		return num + MHDCBHFPNKC.CalculateSize(EIENOIKEEJI);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJEJKCJLGKA);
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
		if (NCDDOALNMOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NCDDOALNMOE);
		}
		if (EPBHCECOEDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EPBHCECOEDL);
		}
		if (HGEGEFAMNJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HGEGEFAMNJP);
		}
		if (CNKAPIOBDKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CNKAPIOBDKI);
		}
		DBFFOJJDOID.WriteTo(PIDKCNDGKEF, JEHGLJNHJIC);
		MNHPMLDNJAI.WriteTo(PIDKCNDGKEF, PJLFMJGMLJI);
		JIIPHCJDNIB.WriteTo(PIDKCNDGKEF, GLLKMKJPPDH);
		MHDCBHFPNKC.WriteTo(PIDKCNDGKEF, EIENOIKEEJI);
	}

	[DebuggerNonUserCode]
	public NJEJKCJLGKA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NJEJKCJLGKA FAGMGGJEEDO)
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
		if (NCDDOALNMOE != FAGMGGJEEDO.NCDDOALNMOE)
		{
			return false;
		}
		if (EPBHCECOEDL != FAGMGGJEEDO.EPBHCECOEDL)
		{
			return false;
		}
		if (HGEGEFAMNJP != FAGMGGJEEDO.HGEGEFAMNJP)
		{
			return false;
		}
		if (CNKAPIOBDKI != FAGMGGJEEDO.CNKAPIOBDKI)
		{
			return false;
		}
		if (!DBFFOJJDOID.Equals(FAGMGGJEEDO.DBFFOJJDOID))
		{
			return false;
		}
		if (!MNHPMLDNJAI.Equals(FAGMGGJEEDO.MNHPMLDNJAI))
		{
			return false;
		}
		if (!JIIPHCJDNIB.Equals(FAGMGGJEEDO.JIIPHCJDNIB))
		{
			return false;
		}
		if (!MHDCBHFPNKC.Equals(FAGMGGJEEDO.MHDCBHFPNKC))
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
				NCDDOALNMOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EPBHCECOEDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HGEGEFAMNJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CNKAPIOBDKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				DBFFOJJDOID.AddEntriesFrom(NJLELAOLJLP, JEHGLJNHJIC);
				break;
			case 56u:
			case 58u:
				MNHPMLDNJAI.AddEntriesFrom(NJLELAOLJLP, PJLFMJGMLJI);
				break;
			case 64u:
			case 66u:
				JIIPHCJDNIB.AddEntriesFrom(NJLELAOLJLP, GLLKMKJPPDH);
				break;
			case 72u:
			case 74u:
				MHDCBHFPNKC.AddEntriesFrom(NJLELAOLJLP, EIENOIKEEJI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NJEJKCJLGKA Clone()
	{
		return new NJEJKCJLGKA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJEJKCJLGKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NCDDOALNMOE != 0)
			{
				NCDDOALNMOE = FAGMGGJEEDO.NCDDOALNMOE;
			}
			if (FAGMGGJEEDO.EPBHCECOEDL != 0)
			{
				EPBHCECOEDL = FAGMGGJEEDO.EPBHCECOEDL;
			}
			if (FAGMGGJEEDO.HGEGEFAMNJP != 0)
			{
				HGEGEFAMNJP = FAGMGGJEEDO.HGEGEFAMNJP;
			}
			if (FAGMGGJEEDO.CNKAPIOBDKI != 0)
			{
				CNKAPIOBDKI = FAGMGGJEEDO.CNKAPIOBDKI;
			}
			DBFFOJJDOID.Add(FAGMGGJEEDO.DBFFOJJDOID);
			MNHPMLDNJAI.Add(FAGMGGJEEDO.MNHPMLDNJAI);
			JIIPHCJDNIB.Add(FAGMGGJEEDO.JIIPHCJDNIB);
			MHDCBHFPNKC.Add(FAGMGGJEEDO.MHDCBHFPNKC);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NCDDOALNMOE != 0)
		{
			num ^= NCDDOALNMOE.GetHashCode();
		}
		if (EPBHCECOEDL != 0)
		{
			num ^= EPBHCECOEDL.GetHashCode();
		}
		if (HGEGEFAMNJP != 0)
		{
			num ^= HGEGEFAMNJP.GetHashCode();
		}
		if (CNKAPIOBDKI != 0)
		{
			num ^= CNKAPIOBDKI.GetHashCode();
		}
		num ^= DBFFOJJDOID.GetHashCode();
		num ^= MNHPMLDNJAI.GetHashCode();
		num ^= JIIPHCJDNIB.GetHashCode();
		return num ^ MHDCBHFPNKC.GetHashCode();
	}
}
