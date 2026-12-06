using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOJHPAKEMGD : FNJFJGIKAEC, IMessage<FOJHPAKEMGD>, IMessage, IEquatable<FOJHPAKEMGD>, IDeepCloneable<FOJHPAKEMGD>
{
	private static readonly MessageParser<FOJHPAKEMGD> MMNJJHHIGGP = new MessageParser<FOJHPAKEMGD>(() => new FOJHPAKEMGD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LHGPHGCBADB = 2;

	private uint JOOJFPNGENP;

	public const int CHJLIEMIOEH = 3;

	private uint GNNCFECACID;

	public const int KHJLDEGMBPK = 4;

	private uint NONADLJIBJH;

	public const int EHMGDBJBADD = 5;

	private long LEGHPOFNCCE;

	public const int HFHNEBICPML = 6;

	private long ILNECKEJFMM;

	public const int HPKLPCMHADO = 7;

	private static readonly FieldCodec<uint> MPGDGAGIKCA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> OCONJNBAEKA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FOJHPAKEMGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProductRecommendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FPLAAHCJOOB
	{
		get
		{
			return GNNCFECACID;
		}
		set
		{
			GNNCFECACID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public long MACDBCOMCLN
	{
		get
		{
			return LEGHPOFNCCE;
		}
		set
		{
			LEGHPOFNCCE = value;
		}
	}

	[DebuggerNonUserCode]
	public long LKHOJFPFBAF
	{
		get
		{
			return ILNECKEJFMM;
		}
		set
		{
			ILNECKEJFMM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NOAGLLCDIBJ => OCONJNBAEKA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public uint LNBOMMMIEAB => FPLAAHCJOOB;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public long MOJBCELMCFH => MACDBCOMCLN;

	public long FAGLEFNDPLG => LKHOJFPFBAF;

	public RepeatedField<uint> LAPKOJBNKMH => NOAGLLCDIBJ;

	[DebuggerNonUserCode]
	public bool Equals(FOJHPAKEMGD FAGMGGJEEDO)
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
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		if (FPLAAHCJOOB != FAGMGGJEEDO.FPLAAHCJOOB)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (MACDBCOMCLN != FAGMGGJEEDO.MACDBCOMCLN)
		{
			return false;
		}
		if (LKHOJFPFBAF != FAGMGGJEEDO.LKHOJFPFBAF)
		{
			return false;
		}
		if (!OCONJNBAEKA.Equals(FAGMGGJEEDO.OCONJNBAEKA))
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
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FPLAAHCJOOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MACDBCOMCLN = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				LKHOJFPFBAF = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
			case 58u:
				OCONJNBAEKA.AddEntriesFrom(NJLELAOLJLP, MPGDGAGIKCA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		if (FPLAAHCJOOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPLAAHCJOOB);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (MACDBCOMCLN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LKHOJFPFBAF);
		}
		return num + OCONJNBAEKA.CalculateSize(MPGDGAGIKCA);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOJHPAKEMGD);
	}

	[DebuggerNonUserCode]
	public FOJHPAKEMGD Clone()
	{
		return new FOJHPAKEMGD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FOJHPAKEMGD()
	{
	}

	[DebuggerNonUserCode]
	public FOJHPAKEMGD(FOJHPAKEMGD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		GNNCFECACID = FAGMGGJEEDO.GNNCFECACID;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		LEGHPOFNCCE = FAGMGGJEEDO.LEGHPOFNCCE;
		ILNECKEJFMM = FAGMGGJEEDO.ILNECKEJFMM;
		OCONJNBAEKA = FAGMGGJEEDO.OCONJNBAEKA.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		if (FPLAAHCJOOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPLAAHCJOOB);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (MACDBCOMCLN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(LKHOJFPFBAF);
		}
		OCONJNBAEKA.WriteTo(PIDKCNDGKEF, MPGDGAGIKCA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOJHPAKEMGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
			{
				LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
			}
			if (FAGMGGJEEDO.FPLAAHCJOOB != 0)
			{
				FPLAAHCJOOB = FAGMGGJEEDO.FPLAAHCJOOB;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
			if (FAGMGGJEEDO.MACDBCOMCLN != 0L)
			{
				MACDBCOMCLN = FAGMGGJEEDO.MACDBCOMCLN;
			}
			if (FAGMGGJEEDO.LKHOJFPFBAF != 0L)
			{
				LKHOJFPFBAF = FAGMGGJEEDO.LKHOJFPFBAF;
			}
			OCONJNBAEKA.Add(FAGMGGJEEDO.OCONJNBAEKA);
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
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (FPLAAHCJOOB != 0)
		{
			num ^= FPLAAHCJOOB.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (MACDBCOMCLN != 0L)
		{
			num ^= MACDBCOMCLN.GetHashCode();
		}
		if (LKHOJFPFBAF != 0L)
		{
			num ^= LKHOJFPFBAF.GetHashCode();
		}
		return num ^ OCONJNBAEKA.GetHashCode();
	}
}
