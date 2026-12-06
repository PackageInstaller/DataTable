using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBEHJGBBNDB : FNJFJGIKAEC, IMessage<HBEHJGBBNDB>, IMessage, IEquatable<HBEHJGBBNDB>, IDeepCloneable<HBEHJGBBNDB>
{
	private static readonly MessageParser<HBEHJGBBNDB> MMNJJHHIGGP = new MessageParser<HBEHJGBBNDB>(() => new HBEHJGBBNDB());

	public const int LHGPHGCBADB = 1;

	private uint JOOJFPNGENP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HBEHJGBBNDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProductRecommendReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public bool Equals(HBEHJGBBNDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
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
	public HBEHJGBBNDB()
	{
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
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBEHJGBBNDB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HBEHJGBBNDB(HBEHJGBBNDB FAGMGGJEEDO)
		: this()
	{
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return LHDBHFGNLEJ;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBEHJGBBNDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
			{
				LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public HBEHJGBBNDB Clone()
	{
		return new HBEHJGBBNDB(this);
	}
}
