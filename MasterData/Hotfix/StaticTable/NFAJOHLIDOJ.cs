using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NFAJOHLIDOJ : FNJFJGIKAEC, IMessage<NFAJOHLIDOJ>, IMessage, IEquatable<NFAJOHLIDOJ>, IDeepCloneable<NFAJOHLIDOJ>
{
	private static readonly MessageParser<NFAJOHLIDOJ> MMNJJHHIGGP = new MessageParser<NFAJOHLIDOJ>(() => new NFAJOHLIDOJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MHMKHLLBLAG = 2;

	private uint BBFMEGMPIEK;

	public const int DOGNGHCJEIM = 3;

	private uint JKHGLFBGMDF;

	public const int DNBEMJFHGLB = 4;

	private static readonly FieldCodec<int> KBIEBBLEOHF = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> EJNLGPOEKDO = new RepeatedField<int>();

	public const int IAILICCHEFF = 5;

	private static readonly FieldCodec<int> NICNCNKLEJO = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> DIGNMPALKCH = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<NFAJOHLIDOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NPPAMLKFKNA
	{
		get
		{
			return JKHGLFBGMDF;
		}
		set
		{
			JKHGLFBGMDF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HMBAIKJEIPK => EJNLGPOEKDO;

	[DebuggerNonUserCode]
	public RepeatedField<int> LKGMJCGBIEG => DIGNMPALKCH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public uint OLNCLMIIDAK => NPPAMLKFKNA;

	public RepeatedField<int> PLPJIDFANEB => HMBAIKJEIPK;

	public RepeatedField<int> HJHLJDCDJKL => LKGMJCGBIEG;

	[DebuggerNonUserCode]
	public NFAJOHLIDOJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		if (NPPAMLKFKNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NPPAMLKFKNA);
		}
		EJNLGPOEKDO.WriteTo(PIDKCNDGKEF, KBIEBBLEOHF);
		DIGNMPALKCH.WriteTo(PIDKCNDGKEF, NICNCNKLEJO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NFAJOHLIDOJ Clone()
	{
		return new NFAJOHLIDOJ(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(NFAJOHLIDOJ FAGMGGJEEDO)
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
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (NPPAMLKFKNA != FAGMGGJEEDO.NPPAMLKFKNA)
		{
			return false;
		}
		if (!EJNLGPOEKDO.Equals(FAGMGGJEEDO.EJNLGPOEKDO))
		{
			return false;
		}
		if (!DIGNMPALKCH.Equals(FAGMGGJEEDO.DIGNMPALKCH))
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
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NPPAMLKFKNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				EJNLGPOEKDO.AddEntriesFrom(NJLELAOLJLP, KBIEBBLEOHF);
				break;
			case 40u:
			case 42u:
				DIGNMPALKCH.AddEntriesFrom(NJLELAOLJLP, NICNCNKLEJO);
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
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		if (NPPAMLKFKNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NPPAMLKFKNA);
		}
		num += EJNLGPOEKDO.CalculateSize(KBIEBBLEOHF);
		return num + DIGNMPALKCH.CalculateSize(NICNCNKLEJO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFAJOHLIDOJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		if (NPPAMLKFKNA != 0)
		{
			num ^= NPPAMLKFKNA.GetHashCode();
		}
		num ^= EJNLGPOEKDO.GetHashCode();
		return num ^ DIGNMPALKCH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NFAJOHLIDOJ(NFAJOHLIDOJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		JKHGLFBGMDF = FAGMGGJEEDO.JKHGLFBGMDF;
		EJNLGPOEKDO = FAGMGGJEEDO.EJNLGPOEKDO.Clone();
		DIGNMPALKCH = FAGMGGJEEDO.DIGNMPALKCH.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NFAJOHLIDOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
			{
				KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
			}
			if (FAGMGGJEEDO.NPPAMLKFKNA != 0)
			{
				NPPAMLKFKNA = FAGMGGJEEDO.NPPAMLKFKNA;
			}
			EJNLGPOEKDO.Add(FAGMGGJEEDO.EJNLGPOEKDO);
			DIGNMPALKCH.Add(FAGMGGJEEDO.DIGNMPALKCH);
		}
	}
}
