using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ACDPFJPNBIJ : FNJFJGIKAEC, IMessage<ACDPFJPNBIJ>, IMessage, IEquatable<ACDPFJPNBIJ>, IDeepCloneable<ACDPFJPNBIJ>
{
	private static readonly MessageParser<ACDPFJPNBIJ> MMNJJHHIGGP = new MessageParser<ACDPFJPNBIJ>(() => new ACDPFJPNBIJ());

	public const int PMLFBHCIGCP = 1;

	private uint JHIJJAHMBNM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ACDPFJPNBIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsBaseReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MANKKAENDCP
	{
		get
		{
			return JHIJJAHMBNM;
		}
		set
		{
			JHIJJAHMBNM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MANKKAENDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MANKKAENDCP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(ACDPFJPNBIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MANKKAENDCP != FAGMGGJEEDO.MANKKAENDCP)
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
	public ACDPFJPNBIJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MANKKAENDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MANKKAENDCP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACDPFJPNBIJ);
	}

	[DebuggerNonUserCode]
	public ACDPFJPNBIJ Clone()
	{
		return new ACDPFJPNBIJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ACDPFJPNBIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MANKKAENDCP != 0)
			{
				MANKKAENDCP = FAGMGGJEEDO.MANKKAENDCP;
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
				MANKKAENDCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MANKKAENDCP != 0)
		{
			num ^= MANKKAENDCP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ACDPFJPNBIJ(ACDPFJPNBIJ FAGMGGJEEDO)
		: this()
	{
		JHIJJAHMBNM = FAGMGGJEEDO.JHIJJAHMBNM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return MANKKAENDCP;
	}
}
