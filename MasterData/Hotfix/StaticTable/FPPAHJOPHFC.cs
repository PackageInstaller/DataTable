using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPPAHJOPHFC : FNJFJGIKAEC, IMessage<FPPAHJOPHFC>, IMessage, IEquatable<FPPAHJOPHFC>, IDeepCloneable<FPPAHJOPHFC>
{
	private static readonly MessageParser<FPPAHJOPHFC> MMNJJHHIGGP = new MessageParser<FPPAHJOPHFC>(() => new FPPAHJOPHFC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OJNPGFMNPLA = 2;

	private uint MCDFELOGJKC;

	public const int IGMLGCECCOA = 3;

	private double NAPLFKBFMPO;

	public const int HKHJNIBFHPN = 4;

	private uint OLEFIMCKDBD;

	public const int MEEOMIFPMJP = 5;

	private uint NHCPDCGECDC;

	public const int CEOJOHAHDAF = 6;

	private static readonly FieldCodec<uint> ELAPEMHNKCC = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LIMFDLEDJNF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FPPAHJOPHFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemyAiReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IJNKMELAMPO
	{
		get
		{
			return MCDFELOGJKC;
		}
		set
		{
			MCDFELOGJKC = value;
		}
	}

	[DebuggerNonUserCode]
	public double DCDCHMGMMIE
	{
		get
		{
			return NAPLFKBFMPO;
		}
		set
		{
			NAPLFKBFMPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ENMOJNBAENO
	{
		get
		{
			return OLEFIMCKDBD;
		}
		set
		{
			OLEFIMCKDBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJAPHOMJOIN
	{
		get
		{
			return NHCPDCGECDC;
		}
		set
		{
			NHCPDCGECDC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CEPBPJBAPDO => LIMFDLEDJNF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CMANGIJMOKN => IJNKMELAMPO;

	public double JIDFGOOKEEN => DCDCHMGMMIE;

	public uint HLCBNHOOMJD => ENMOJNBAENO;

	public uint MNEECIJDKKK => FJAPHOMJOIN;

	public RepeatedField<uint> PDAMLPIOGEO => CEPBPJBAPDO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IJNKMELAMPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IJNKMELAMPO);
		}
		if (DCDCHMGMMIE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(DCDCHMGMMIE);
		}
		if (ENMOJNBAENO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ENMOJNBAENO);
		}
		if (FJAPHOMJOIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FJAPHOMJOIN);
		}
		LIMFDLEDJNF.WriteTo(PIDKCNDGKEF, ELAPEMHNKCC);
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
		if (IJNKMELAMPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJNKMELAMPO);
		}
		if (DCDCHMGMMIE != 0.0)
		{
			num += 9;
		}
		if (ENMOJNBAENO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENMOJNBAENO);
		}
		if (FJAPHOMJOIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJAPHOMJOIN);
		}
		return num + LIMFDLEDJNF.CalculateSize(ELAPEMHNKCC);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPPAHJOPHFC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IJNKMELAMPO != 0)
		{
			num ^= IJNKMELAMPO.GetHashCode();
		}
		if (DCDCHMGMMIE != 0.0)
		{
			num ^= DCDCHMGMMIE.GetHashCode();
		}
		if (ENMOJNBAENO != 0)
		{
			num ^= ENMOJNBAENO.GetHashCode();
		}
		if (FJAPHOMJOIN != 0)
		{
			num ^= FJAPHOMJOIN.GetHashCode();
		}
		return num ^ LIMFDLEDJNF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FPPAHJOPHFC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPPAHJOPHFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IJNKMELAMPO != 0)
			{
				IJNKMELAMPO = FAGMGGJEEDO.IJNKMELAMPO;
			}
			if (FAGMGGJEEDO.DCDCHMGMMIE != 0.0)
			{
				DCDCHMGMMIE = FAGMGGJEEDO.DCDCHMGMMIE;
			}
			if (FAGMGGJEEDO.ENMOJNBAENO != 0)
			{
				ENMOJNBAENO = FAGMGGJEEDO.ENMOJNBAENO;
			}
			if (FAGMGGJEEDO.FJAPHOMJOIN != 0)
			{
				FJAPHOMJOIN = FAGMGGJEEDO.FJAPHOMJOIN;
			}
			LIMFDLEDJNF.Add(FAGMGGJEEDO.LIMFDLEDJNF);
		}
	}

	[DebuggerNonUserCode]
	public FPPAHJOPHFC(FPPAHJOPHFC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MCDFELOGJKC = FAGMGGJEEDO.MCDFELOGJKC;
		NAPLFKBFMPO = FAGMGGJEEDO.NAPLFKBFMPO;
		OLEFIMCKDBD = FAGMGGJEEDO.OLEFIMCKDBD;
		NHCPDCGECDC = FAGMGGJEEDO.NHCPDCGECDC;
		LIMFDLEDJNF = FAGMGGJEEDO.LIMFDLEDJNF.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FPPAHJOPHFC FAGMGGJEEDO)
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
		if (IJNKMELAMPO != FAGMGGJEEDO.IJNKMELAMPO)
		{
			return false;
		}
		if (DCDCHMGMMIE != FAGMGGJEEDO.DCDCHMGMMIE)
		{
			return false;
		}
		if (ENMOJNBAENO != FAGMGGJEEDO.ENMOJNBAENO)
		{
			return false;
		}
		if (FJAPHOMJOIN != FAGMGGJEEDO.FJAPHOMJOIN)
		{
			return false;
		}
		if (!LIMFDLEDJNF.Equals(FAGMGGJEEDO.LIMFDLEDJNF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FPPAHJOPHFC Clone()
	{
		return new FPPAHJOPHFC(this);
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
				IJNKMELAMPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 25u:
				DCDCHMGMMIE = NJLELAOLJLP.ReadDouble();
				break;
			case 32u:
				ENMOJNBAENO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FJAPHOMJOIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				LIMFDLEDJNF.AddEntriesFrom(NJLELAOLJLP, ELAPEMHNKCC);
				break;
			}
		}
	}
}
