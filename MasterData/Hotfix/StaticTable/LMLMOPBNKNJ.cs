using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMLMOPBNKNJ : FNJFJGIKAEC, IMessage<LMLMOPBNKNJ>, IMessage, IEquatable<LMLMOPBNKNJ>, IDeepCloneable<LMLMOPBNKNJ>
{
	private static readonly MessageParser<LMLMOPBNKNJ> MMNJJHHIGGP = new MessageParser<LMLMOPBNKNJ>(() => new LMLMOPBNKNJ());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int GJGIKAKFFKL = 2;

	private static readonly MapField<uint, uint>.Codec AGEFDMBOGEC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> KMPCMIFFAFK = new MapField<uint, uint>();

	public const int HJKBGMFCLLM = 3;

	private static readonly FieldCodec<uint> KIIMOPPMAHD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AAHLLHPNKKK = new RepeatedField<uint>();

	public const int IBFEOLINMNP = 4;

	private uint JNKNANBDHFD;

	[DebuggerNonUserCode]
	public static MessageParser<LMLMOPBNKNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunTransformCostReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> KMFHPLFLDHK => KMPCMIFFAFK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AFIHICKGBEG => AAHLLHPNKKK;

	[DebuggerNonUserCode]
	public uint APEGGBLCION
	{
		get
		{
			return JNKNANBDHFD;
		}
		set
		{
			JNKNANBDHFD = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public MapField<uint, uint> LLIBJDMNPEO => KMFHPLFLDHK;

	public RepeatedField<uint> LAHKCBFIDFA => AFIHICKGBEG;

	public uint OIANFCAIOMH => APEGGBLCION;

	[DebuggerNonUserCode]
	public void MergeFrom(LMLMOPBNKNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			KMPCMIFFAFK.Add(FAGMGGJEEDO.KMPCMIFFAFK);
			AAHLLHPNKKK.Add(FAGMGGJEEDO.AAHLLHPNKKK);
			if (FAGMGGJEEDO.APEGGBLCION != 0)
			{
				APEGGBLCION = FAGMGGJEEDO.APEGGBLCION;
			}
		}
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public LMLMOPBNKNJ Clone()
	{
		return new LMLMOPBNKNJ(this);
	}

	[DebuggerNonUserCode]
	public LMLMOPBNKNJ(LMLMOPBNKNJ FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KMPCMIFFAFK = FAGMGGJEEDO.KMPCMIFFAFK.Clone();
		AAHLLHPNKKK = FAGMGGJEEDO.AAHLLHPNKKK.Clone();
		JNKNANBDHFD = FAGMGGJEEDO.JNKNANBDHFD;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		KMPCMIFFAFK.WriteTo(PIDKCNDGKEF, AGEFDMBOGEC);
		AAHLLHPNKKK.WriteTo(PIDKCNDGKEF, KIIMOPPMAHD);
		if (APEGGBLCION != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(APEGGBLCION);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMLMOPBNKNJ);
	}

	[DebuggerNonUserCode]
	public LMLMOPBNKNJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= KMFHPLFLDHK.GetHashCode();
		num ^= AAHLLHPNKKK.GetHashCode();
		if (APEGGBLCION != 0)
		{
			num ^= APEGGBLCION.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMLMOPBNKNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!KMFHPLFLDHK.Equals(FAGMGGJEEDO.KMFHPLFLDHK))
		{
			return false;
		}
		if (!AAHLLHPNKKK.Equals(FAGMGGJEEDO.AAHLLHPNKKK))
		{
			return false;
		}
		if (APEGGBLCION != FAGMGGJEEDO.APEGGBLCION)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += KMPCMIFFAFK.CalculateSize(AGEFDMBOGEC);
		num += AAHLLHPNKKK.CalculateSize(KIIMOPPMAHD);
		if (APEGGBLCION != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APEGGBLCION);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KMPCMIFFAFK.AddEntriesFrom(NJLELAOLJLP, AGEFDMBOGEC);
				break;
			case 24u:
			case 26u:
				AAHLLHPNKKK.AddEntriesFrom(NJLELAOLJLP, KIIMOPPMAHD);
				break;
			case 32u:
				APEGGBLCION = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
