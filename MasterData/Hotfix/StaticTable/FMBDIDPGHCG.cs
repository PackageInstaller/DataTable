using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMBDIDPGHCG : FNJFJGIKAEC, IMessage<FMBDIDPGHCG>, IMessage, IEquatable<FMBDIDPGHCG>, IDeepCloneable<FMBDIDPGHCG>
{
	private static readonly MessageParser<FMBDIDPGHCG> MMNJJHHIGGP = new MessageParser<FMBDIDPGHCG>(() => new FMBDIDPGHCG());

	public const int NGJFBIHNBGI = 1;

	private uint MDLGOCBEDMD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FMBDIDPGHCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareRewardGoReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BDIADAMEEDL
	{
		get
		{
			return MDLGOCBEDMD;
		}
		set
		{
			MDLGOCBEDMD = value;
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
	public bool Equals(FMBDIDPGHCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDIADAMEEDL != FAGMGGJEEDO.BDIADAMEEDL)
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
		if (BDIADAMEEDL != 0)
		{
			num ^= BDIADAMEEDL.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMBDIDPGHCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDIADAMEEDL != 0)
			{
				BDIADAMEEDL = FAGMGGJEEDO.BDIADAMEEDL;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public FMBDIDPGHCG()
	{
	}

	[DebuggerNonUserCode]
	public FMBDIDPGHCG Clone()
	{
		return new FMBDIDPGHCG(this);
	}

	public override long GetID()
	{
		return BDIADAMEEDL;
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
				BDIADAMEEDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BDIADAMEEDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BDIADAMEEDL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public FMBDIDPGHCG(FMBDIDPGHCG FAGMGGJEEDO)
		: this()
	{
		MDLGOCBEDMD = FAGMGGJEEDO.MDLGOCBEDMD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDIADAMEEDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDIADAMEEDL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMBDIDPGHCG);
	}
}
