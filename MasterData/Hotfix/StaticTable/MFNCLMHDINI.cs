using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFNCLMHDINI : FNJFJGIKAEC, IMessage<MFNCLMHDINI>, IMessage, IEquatable<MFNCLMHDINI>, IDeepCloneable<MFNCLMHDINI>
{
	private static readonly MessageParser<MFNCLMHDINI> MMNJJHHIGGP = new MessageParser<MFNCLMHDINI>(() => new MFNCLMHDINI());

	public const int KJDGCMPNEGF = 1;

	private int DLCJDMPHCIK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MFNCLMHDINI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneModeScheduleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int HPFJDJLMIGD
	{
		get
		{
			return DLCJDMPHCIK;
		}
		set
		{
			DLCJDMPHCIK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(MFNCLMHDINI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HPFJDJLMIGD != 0)
			{
				HPFJDJLMIGD = FAGMGGJEEDO.HPFJDJLMIGD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFNCLMHDINI);
	}

	[DebuggerNonUserCode]
	public MFNCLMHDINI(MFNCLMHDINI FAGMGGJEEDO)
		: this()
	{
		DLCJDMPHCIK = FAGMGGJEEDO.DLCJDMPHCIK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MFNCLMHDINI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HPFJDJLMIGD != FAGMGGJEEDO.HPFJDJLMIGD)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return HPFJDJLMIGD;
	}

	[DebuggerNonUserCode]
	public MFNCLMHDINI Clone()
	{
		return new MFNCLMHDINI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HPFJDJLMIGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPFJDJLMIGD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MFNCLMHDINI()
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
				HPFJDJLMIGD = NJLELAOLJLP.ReadInt32();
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
		if (HPFJDJLMIGD != 0)
		{
			num ^= HPFJDJLMIGD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HPFJDJLMIGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HPFJDJLMIGD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
