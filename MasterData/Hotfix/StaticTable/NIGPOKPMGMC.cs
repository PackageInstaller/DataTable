using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIGPOKPMGMC : FNJFJGIKAEC, IMessage<NIGPOKPMGMC>, IMessage, IEquatable<NIGPOKPMGMC>, IDeepCloneable<NIGPOKPMGMC>
{
	private static readonly MessageParser<NIGPOKPMGMC> MMNJJHHIGGP = new MessageParser<NIGPOKPMGMC>(() => new NIGPOKPMGMC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OJKCBPEPKAH = 2;

	private uint GBOELKHEBEK;

	public const int FDDMNANOMMD = 3;

	private static readonly FieldCodec<uint> GGGDNDPIDIN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HMPHOBEOMKM = new RepeatedField<uint>();

	public const int PLPHHLANONE = 4;

	private uint HHGPMCPFEOL;

	public const int IDIGJPNEADG = 5;

	private uint NJFKEGANEGC;

	public const int BAHFOGLEGJF = 6;

	private static readonly FieldCodec<uint> FANKEMBPBOJ = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> NJENLKDGIKC = new RepeatedField<uint>();

	public const int KPBJLPOALOH = 7;

	private static readonly FieldCodec<uint> DOIIPGIIPNH = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> JKPPCLGHOOP = new RepeatedField<uint>();

	public const int KNMDODEBCAA = 8;

	private uint AFPJDHDOOMF;

	[DebuggerNonUserCode]
	public static MessageParser<NIGPOKPMGMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEquipReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IEIJOLKIAKN
	{
		get
		{
			return GBOELKHEBEK;
		}
		set
		{
			GBOELKHEBEK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFAECKGCPLD => HMPHOBEOMKM;

	[DebuggerNonUserCode]
	public uint NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LKNNBLCGBMF
	{
		get
		{
			return NJFKEGANEGC;
		}
		set
		{
			NJFKEGANEGC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HJJKLHIKOLC => NJENLKDGIKC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CMPPNBJHLLP => JKPPCLGHOOP;

	[DebuggerNonUserCode]
	public uint FBBGFGHFAOE
	{
		get
		{
			return AFPJDHDOOMF;
		}
		set
		{
			AFPJDHDOOMF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GMKEGPMINED => IEIJOLKIAKN;

	public RepeatedField<uint> OBGOLBIJEMB => JFAECKGCPLD;

	public uint NPHIFIMDPEA => NFFKJPBFJEF;

	public uint DCBGMHJMCCM => LKNNBLCGBMF;

	public RepeatedField<uint> JNLACGHAKGH => HJJKLHIKOLC;

	public RepeatedField<uint> MGGLMBMIOLE => CMPPNBJHLLP;

	public uint OMBEIANENBB => FBBGFGHFAOE;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IEIJOLKIAKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEIJOLKIAKN);
		}
		HMPHOBEOMKM.WriteTo(PIDKCNDGKEF, GGGDNDPIDIN);
		if (NFFKJPBFJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NFFKJPBFJEF);
		}
		if (LKNNBLCGBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LKNNBLCGBMF);
		}
		NJENLKDGIKC.WriteTo(PIDKCNDGKEF, FANKEMBPBOJ);
		JKPPCLGHOOP.WriteTo(PIDKCNDGKEF, DOIIPGIIPNH);
		if (FBBGFGHFAOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FBBGFGHFAOE);
		}
	}

	[DebuggerNonUserCode]
	public NIGPOKPMGMC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIGPOKPMGMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IEIJOLKIAKN != 0)
			{
				IEIJOLKIAKN = FAGMGGJEEDO.IEIJOLKIAKN;
			}
			HMPHOBEOMKM.Add(FAGMGGJEEDO.HMPHOBEOMKM);
			if (FAGMGGJEEDO.NFFKJPBFJEF != 0)
			{
				NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
			}
			if (FAGMGGJEEDO.LKNNBLCGBMF != 0)
			{
				LKNNBLCGBMF = FAGMGGJEEDO.LKNNBLCGBMF;
			}
			NJENLKDGIKC.Add(FAGMGGJEEDO.NJENLKDGIKC);
			JKPPCLGHOOP.Add(FAGMGGJEEDO.JKPPCLGHOOP);
			if (FAGMGGJEEDO.FBBGFGHFAOE != 0)
			{
				FBBGFGHFAOE = FAGMGGJEEDO.FBBGFGHFAOE;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NIGPOKPMGMC FAGMGGJEEDO)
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
		if (IEIJOLKIAKN != FAGMGGJEEDO.IEIJOLKIAKN)
		{
			return false;
		}
		if (!HMPHOBEOMKM.Equals(FAGMGGJEEDO.HMPHOBEOMKM))
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (LKNNBLCGBMF != FAGMGGJEEDO.LKNNBLCGBMF)
		{
			return false;
		}
		if (!NJENLKDGIKC.Equals(FAGMGGJEEDO.NJENLKDGIKC))
		{
			return false;
		}
		if (!JKPPCLGHOOP.Equals(FAGMGGJEEDO.JKPPCLGHOOP))
		{
			return false;
		}
		if (FBBGFGHFAOE != FAGMGGJEEDO.FBBGFGHFAOE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NIGPOKPMGMC Clone()
	{
		return new NIGPOKPMGMC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NIGPOKPMGMC(NIGPOKPMGMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GBOELKHEBEK = FAGMGGJEEDO.GBOELKHEBEK;
		HMPHOBEOMKM = FAGMGGJEEDO.HMPHOBEOMKM.Clone();
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		NJFKEGANEGC = FAGMGGJEEDO.NJFKEGANEGC;
		NJENLKDGIKC = FAGMGGJEEDO.NJENLKDGIKC.Clone();
		JKPPCLGHOOP = FAGMGGJEEDO.JKPPCLGHOOP.Clone();
		AFPJDHDOOMF = FAGMGGJEEDO.AFPJDHDOOMF;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IEIJOLKIAKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEIJOLKIAKN);
		}
		num += HMPHOBEOMKM.CalculateSize(GGGDNDPIDIN);
		if (NFFKJPBFJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFKJPBFJEF);
		}
		if (LKNNBLCGBMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKNNBLCGBMF);
		}
		num += NJENLKDGIKC.CalculateSize(FANKEMBPBOJ);
		num += JKPPCLGHOOP.CalculateSize(DOIIPGIIPNH);
		if (FBBGFGHFAOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBBGFGHFAOE);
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
		if (IEIJOLKIAKN != 0)
		{
			num ^= IEIJOLKIAKN.GetHashCode();
		}
		num ^= HMPHOBEOMKM.GetHashCode();
		if (NFFKJPBFJEF != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (LKNNBLCGBMF != 0)
		{
			num ^= LKNNBLCGBMF.GetHashCode();
		}
		num ^= NJENLKDGIKC.GetHashCode();
		num ^= JKPPCLGHOOP.GetHashCode();
		if (FBBGFGHFAOE != 0)
		{
			num ^= FBBGFGHFAOE.GetHashCode();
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
				IEIJOLKIAKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HMPHOBEOMKM.AddEntriesFrom(NJLELAOLJLP, GGGDNDPIDIN);
				break;
			case 32u:
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LKNNBLCGBMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				NJENLKDGIKC.AddEntriesFrom(NJLELAOLJLP, FANKEMBPBOJ);
				break;
			case 56u:
			case 58u:
				JKPPCLGHOOP.AddEntriesFrom(NJLELAOLJLP, DOIIPGIIPNH);
				break;
			case 64u:
				FBBGFGHFAOE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIGPOKPMGMC);
	}
}
