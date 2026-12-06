using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKBMBPGPPOH : FNJFJGIKAEC, IMessage<AKBMBPGPPOH>, IMessage, IEquatable<AKBMBPGPPOH>, IDeepCloneable<AKBMBPGPPOH>
{
	private static readonly MessageParser<AKBMBPGPPOH> MMNJJHHIGGP = new MessageParser<AKBMBPGPPOH>(() => new AKBMBPGPPOH());

	public const int KHEMIOKOCDO = 1;

	private uint DKDBIFLIGAH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AKBMBPGPPOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreChipBreakReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EFAPDNEDEAF
	{
		get
		{
			return DKDBIFLIGAH;
		}
		set
		{
			DKDBIFLIGAH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public AKBMBPGPPOH(AKBMBPGPPOH FAGMGGJEEDO)
		: this()
	{
		DKDBIFLIGAH = FAGMGGJEEDO.DKDBIFLIGAH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKBMBPGPPOH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EFAPDNEDEAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EFAPDNEDEAF);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public AKBMBPGPPOH Clone()
	{
		return new AKBMBPGPPOH(this);
	}

	[DebuggerNonUserCode]
	public AKBMBPGPPOH()
	{
	}

	public override long GetID()
	{
		return EFAPDNEDEAF;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AKBMBPGPPOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EFAPDNEDEAF != FAGMGGJEEDO.EFAPDNEDEAF)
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
		if (EFAPDNEDEAF != 0)
		{
			num ^= EFAPDNEDEAF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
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
				EFAPDNEDEAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EFAPDNEDEAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFAPDNEDEAF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKBMBPGPPOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EFAPDNEDEAF != 0)
			{
				EFAPDNEDEAF = FAGMGGJEEDO.EFAPDNEDEAF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
