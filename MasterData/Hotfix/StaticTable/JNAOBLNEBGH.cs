using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JNAOBLNEBGH : FNJFJGIKAEC, IMessage<JNAOBLNEBGH>, IMessage, IEquatable<JNAOBLNEBGH>, IDeepCloneable<JNAOBLNEBGH>
{
	private static readonly MessageParser<JNAOBLNEBGH> MMNJJHHIGGP = new MessageParser<JNAOBLNEBGH>(() => new JNAOBLNEBGH());

	public const int CCBFJGJCHBN = 1;

	private uint GMIPOBICKMA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JNAOBLNEBGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothpartRecommendReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AGGCOGFMJDJ
	{
		get
		{
			return GMIPOBICKMA;
		}
		set
		{
			GMIPOBICKMA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				AGGCOGFMJDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JNAOBLNEBGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AGGCOGFMJDJ != FAGMGGJEEDO.AGGCOGFMJDJ)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (AGGCOGFMJDJ != 0)
		{
			num ^= AGGCOGFMJDJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JNAOBLNEBGH Clone()
	{
		return new JNAOBLNEBGH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNAOBLNEBGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AGGCOGFMJDJ != 0)
			{
				AGGCOGFMJDJ = FAGMGGJEEDO.AGGCOGFMJDJ;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public JNAOBLNEBGH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNAOBLNEBGH);
	}

	[DebuggerNonUserCode]
	public JNAOBLNEBGH(JNAOBLNEBGH FAGMGGJEEDO)
		: this()
	{
		GMIPOBICKMA = FAGMGGJEEDO.GMIPOBICKMA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AGGCOGFMJDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGGCOGFMJDJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return AGGCOGFMJDJ;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AGGCOGFMJDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AGGCOGFMJDJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
