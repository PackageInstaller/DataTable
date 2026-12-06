using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKMMEGDGHBF : FNJFJGIKAEC, IMessage<FKMMEGDGHBF>, IMessage, IEquatable<FKMMEGDGHBF>, IDeepCloneable<FKMMEGDGHBF>
{
	private static readonly MessageParser<FKMMEGDGHBF> MMNJJHHIGGP = new MessageParser<FKMMEGDGHBF>(() => new FKMMEGDGHBF());

	public const int PMLFBHCIGCP = 1;

	private uint JHIJJAHMBNM;

	public const int OIOIAIJKDPD = 2;

	private static readonly FieldCodec<uint> HEMGOHMMKFO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PBIAOLFIJOP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FKMMEGDGHBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityEscortExchangeReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> HFECNFHCGGM => PBIAOLFIJOP;

	public override long GetID()
	{
		return MANKKAENDCP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MANKKAENDCP != 0)
		{
			num ^= MANKKAENDCP.GetHashCode();
		}
		return num ^ PBIAOLFIJOP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKMMEGDGHBF);
	}

	[DebuggerNonUserCode]
	public FKMMEGDGHBF Clone()
	{
		return new FKMMEGDGHBF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FKMMEGDGHBF FAGMGGJEEDO)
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
		if (!PBIAOLFIJOP.Equals(FAGMGGJEEDO.PBIAOLFIJOP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FKMMEGDGHBF(FKMMEGDGHBF FAGMGGJEEDO)
		: this()
	{
		JHIJJAHMBNM = FAGMGGJEEDO.JHIJJAHMBNM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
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
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, HEMGOHMMKFO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FKMMEGDGHBF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MANKKAENDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MANKKAENDCP);
		}
		return num + PBIAOLFIJOP.CalculateSize(HEMGOHMMKFO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MANKKAENDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MANKKAENDCP);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, HEMGOHMMKFO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKMMEGDGHBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MANKKAENDCP != 0)
			{
				MANKKAENDCP = FAGMGGJEEDO.MANKKAENDCP;
			}
			PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
		}
	}
}
