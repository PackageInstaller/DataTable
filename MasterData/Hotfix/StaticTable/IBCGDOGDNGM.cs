using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBCGDOGDNGM : FNJFJGIKAEC, IMessage<IBCGDOGDNGM>, IMessage, IEquatable<IBCGDOGDNGM>, IDeepCloneable<IBCGDOGDNGM>
{
	private static readonly MessageParser<IBCGDOGDNGM> MMNJJHHIGGP = new MessageParser<IBCGDOGDNGM>(() => new IBCGDOGDNGM());

	public const int CKMGOBBNOAH = 1;

	private uint OEJJNBADLNK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IBCGDOGDNGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MHKODMDMAPH
	{
		get
		{
			return OEJJNBADLNK;
		}
		set
		{
			OEJJNBADLNK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public IBCGDOGDNGM(IBCGDOGDNGM FAGMGGJEEDO)
		: this()
	{
		OEJJNBADLNK = FAGMGGJEEDO.OEJJNBADLNK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public IBCGDOGDNGM Clone()
	{
		return new IBCGDOGDNGM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MHKODMDMAPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MHKODMDMAPH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MHKODMDMAPH != 0)
		{
			num ^= MHKODMDMAPH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBCGDOGDNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MHKODMDMAPH != 0)
			{
				MHKODMDMAPH = FAGMGGJEEDO.MHKODMDMAPH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MHKODMDMAPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHKODMDMAPH);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(IBCGDOGDNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MHKODMDMAPH != FAGMGGJEEDO.MHKODMDMAPH)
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
				MHKODMDMAPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IBCGDOGDNGM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBCGDOGDNGM);
	}

	public override long GetID()
	{
		return MHKODMDMAPH;
	}
}
