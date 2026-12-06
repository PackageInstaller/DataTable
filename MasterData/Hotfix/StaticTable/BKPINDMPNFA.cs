using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BKPINDMPNFA : FNJFJGIKAEC, IMessage<BKPINDMPNFA>, IMessage, IEquatable<BKPINDMPNFA>, IDeepCloneable<BKPINDMPNFA>
{
	private static readonly MessageParser<BKPINDMPNFA> MMNJJHHIGGP = new MessageParser<BKPINDMPNFA>(() => new BKPINDMPNFA());

	public const int HJGAMILCFKD = 1;

	private uint PHKICILMGIO;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BKPINDMPNFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsRecommendReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public BKPINDMPNFA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKPINDMPNFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
			{
				NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public BKPINDMPNFA Clone()
	{
		return new BKPINDMPNFA(this);
	}

	public override long GetID()
	{
		return NGLFBDAEJCB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKPINDMPNFA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public BKPINDMPNFA(BKPINDMPNFA FAGMGGJEEDO)
		: this()
	{
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BKPINDMPNFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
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
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
