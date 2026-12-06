using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKHDEFPBLHN : FNJFJGIKAEC, IMessage<PKHDEFPBLHN>, IMessage, IEquatable<PKHDEFPBLHN>, IDeepCloneable<PKHDEFPBLHN>
{
	private static readonly MessageParser<PKHDEFPBLHN> MMNJJHHIGGP = new MessageParser<PKHDEFPBLHN>(() => new PKHDEFPBLHN());

	public const int MNEPODNEFBP = 1;

	private uint FHIGLDEHKGB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PKHDEFPBLHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPowerReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BCEFHHGKEGD
	{
		get
		{
			return FHIGLDEHKGB;
		}
		set
		{
			FHIGLDEHKGB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public bool Equals(PKHDEFPBLHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCEFHHGKEGD != FAGMGGJEEDO.BCEFHHGKEGD)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKHDEFPBLHN);
	}

	[DebuggerNonUserCode]
	public PKHDEFPBLHN(PKHDEFPBLHN FAGMGGJEEDO)
		: this()
	{
		FHIGLDEHKGB = FAGMGGJEEDO.FHIGLDEHKGB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				BCEFHHGKEGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKHDEFPBLHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCEFHHGKEGD != 0)
			{
				BCEFHHGKEGD = FAGMGGJEEDO.BCEFHHGKEGD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCEFHHGKEGD != 0)
		{
			num ^= BCEFHHGKEGD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PKHDEFPBLHN Clone()
	{
		return new PKHDEFPBLHN(this);
	}

	public override long GetID()
	{
		return BCEFHHGKEGD;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BCEFHHGKEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BCEFHHGKEGD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public PKHDEFPBLHN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BCEFHHGKEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCEFHHGKEGD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
