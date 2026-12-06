using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EHNKCJFKNHE : FNJFJGIKAEC, IMessage<EHNKCJFKNHE>, IMessage, IEquatable<EHNKCJFKNHE>, IDeepCloneable<EHNKCJFKNHE>
{
	private static readonly MessageParser<EHNKCJFKNHE> MMNJJHHIGGP = new MessageParser<EHNKCJFKNHE>(() => new EHNKCJFKNHE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BCLMDBKAKBM = 2;

	private static readonly FieldCodec<uint> AIOPAGDNEGI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NBDHHPHBPOL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EHNKCJFKNHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsTypeListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> LGEEEPBGCFA => NBDHHPHBPOL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> AIEEGPKOEJE => LGEEEPBGCFA;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + NBDHHPHBPOL.CalculateSize(AIOPAGDNEGI);
	}

	[DebuggerNonUserCode]
	public EHNKCJFKNHE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		NBDHHPHBPOL.WriteTo(PIDKCNDGKEF, AIOPAGDNEGI);
	}

	[DebuggerNonUserCode]
	public EHNKCJFKNHE(EHNKCJFKNHE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NBDHHPHBPOL = FAGMGGJEEDO.NBDHHPHBPOL.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EHNKCJFKNHE FAGMGGJEEDO)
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
		if (!NBDHHPHBPOL.Equals(FAGMGGJEEDO.NBDHHPHBPOL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHNKCJFKNHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			NBDHHPHBPOL.Add(FAGMGGJEEDO.NBDHHPHBPOL);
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
			case 18u:
				NBDHHPHBPOL.AddEntriesFrom(NJLELAOLJLP, AIOPAGDNEGI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EHNKCJFKNHE Clone()
	{
		return new EHNKCJFKNHE(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHNKCJFKNHE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ NBDHHPHBPOL.GetHashCode();
	}
}
