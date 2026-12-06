using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIHGECKMCPF : FNJFJGIKAEC, IMessage<NIHGECKMCPF>, IMessage, IEquatable<NIHGECKMCPF>, IDeepCloneable<NIHGECKMCPF>
{
	private static readonly MessageParser<NIHGECKMCPF> MMNJJHHIGGP = new MessageParser<NIHGECKMCPF>(() => new NIHGECKMCPF());

	public const int NLNLEDAPLCD = 1;

	private uint LEJHEOIAFBA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NIHGECKMCPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PLGKAFHKBCB
	{
		get
		{
			return LEJHEOIAFBA;
		}
		set
		{
			LEJHEOIAFBA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIHGECKMCPF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PLGKAFHKBCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLGKAFHKBCB);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return PLGKAFHKBCB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PLGKAFHKBCB != 0)
		{
			num ^= PLGKAFHKBCB.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NIHGECKMCPF Clone()
	{
		return new NIHGECKMCPF(this);
	}

	[DebuggerNonUserCode]
	public NIHGECKMCPF(NIHGECKMCPF FAGMGGJEEDO)
		: this()
	{
		LEJHEOIAFBA = FAGMGGJEEDO.LEJHEOIAFBA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NIHGECKMCPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PLGKAFHKBCB != FAGMGGJEEDO.PLGKAFHKBCB)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PLGKAFHKBCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PLGKAFHKBCB);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIHGECKMCPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PLGKAFHKBCB != 0)
			{
				PLGKAFHKBCB = FAGMGGJEEDO.PLGKAFHKBCB;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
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
				PLGKAFHKBCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NIHGECKMCPF()
	{
	}
}
