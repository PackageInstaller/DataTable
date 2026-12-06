using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LONAPOBHLPB : FNJFJGIKAEC, IMessage<LONAPOBHLPB>, IMessage, IEquatable<LONAPOBHLPB>, IDeepCloneable<LONAPOBHLPB>
{
	private static readonly MessageParser<LONAPOBHLPB> MMNJJHHIGGP = new MessageParser<LONAPOBHLPB>(() => new LONAPOBHLPB());

	public const int ONMOAAHLCIE = 1;

	private uint HELHBBECKDJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LONAPOBHLPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonScoreReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MIBKEJFONMD
	{
		get
		{
			return HELHBBECKDJ;
		}
		set
		{
			HELHBBECKDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public LONAPOBHLPB Clone()
	{
		return new LONAPOBHLPB(this);
	}

	[DebuggerNonUserCode]
	public LONAPOBHLPB()
	{
	}

	public override long GetID()
	{
		return MIBKEJFONMD;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MIBKEJFONMD != 0)
		{
			num ^= MIBKEJFONMD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LONAPOBHLPB);
	}

	[DebuggerNonUserCode]
	public LONAPOBHLPB(LONAPOBHLPB FAGMGGJEEDO)
		: this()
	{
		HELHBBECKDJ = FAGMGGJEEDO.HELHBBECKDJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MIBKEJFONMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIBKEJFONMD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(LONAPOBHLPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIBKEJFONMD != FAGMGGJEEDO.MIBKEJFONMD)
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
				MIBKEJFONMD = NJLELAOLJLP.ReadUInt32();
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
		if (MIBKEJFONMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIBKEJFONMD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LONAPOBHLPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MIBKEJFONMD != 0)
			{
				MIBKEJFONMD = FAGMGGJEEDO.MIBKEJFONMD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
