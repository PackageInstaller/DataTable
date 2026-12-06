using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBMEDCABJMC : FNJFJGIKAEC, IMessage<JBMEDCABJMC>, IMessage, IEquatable<JBMEDCABJMC>, IDeepCloneable<JBMEDCABJMC>
{
	private static readonly MessageParser<JBMEDCABJMC> MMNJJHHIGGP = new MessageParser<JBMEDCABJMC>(() => new JBMEDCABJMC());

	public const int CCBOBJKIHAN = 1;

	private uint HMELEGPDAPJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JBMEDCABJMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossGunListAvailableReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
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
	public void MergeFrom(JBMEDCABJMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PGFBCNEONGP != 0)
			{
				PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PGFBCNEONGP != 0)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PGFBCNEONGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGFBCNEONGP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PGFBCNEONGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PGFBCNEONGP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public JBMEDCABJMC Clone()
	{
		return new JBMEDCABJMC(this);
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
				PGFBCNEONGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JBMEDCABJMC(JBMEDCABJMC FAGMGGJEEDO)
		: this()
	{
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBMEDCABJMC);
	}

	[DebuggerNonUserCode]
	public JBMEDCABJMC()
	{
	}

	public override long GetID()
	{
		return PGFBCNEONGP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JBMEDCABJMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}
}
