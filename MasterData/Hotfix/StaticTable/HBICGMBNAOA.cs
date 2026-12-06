using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBICGMBNAOA : FNJFJGIKAEC, IMessage<HBICGMBNAOA>, IMessage, IEquatable<HBICGMBNAOA>, IDeepCloneable<HBICGMBNAOA>
{
	private static readonly MessageParser<HBICGMBNAOA> MMNJJHHIGGP = new MessageParser<HBICGMBNAOA>(() => new HBICGMBNAOA());

	public const int NDKIBDCNJAI = 1;

	private uint PLJBNPOANLH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HBICGMBNAOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimDrinkReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GNKMKNBFPHC
	{
		get
		{
			return PLJBNPOANLH;
		}
		set
		{
			PLJBNPOANLH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				GNKMKNBFPHC = NJLELAOLJLP.ReadUInt32();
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
		if (GNKMKNBFPHC != 0)
		{
			num ^= GNKMKNBFPHC.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HBICGMBNAOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GNKMKNBFPHC != FAGMGGJEEDO.GNKMKNBFPHC)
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
	public HBICGMBNAOA Clone()
	{
		return new HBICGMBNAOA(this);
	}

	public override long GetID()
	{
		return GNKMKNBFPHC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBICGMBNAOA);
	}

	[DebuggerNonUserCode]
	public HBICGMBNAOA(HBICGMBNAOA FAGMGGJEEDO)
		: this()
	{
		PLJBNPOANLH = FAGMGGJEEDO.PLJBNPOANLH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GNKMKNBFPHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GNKMKNBFPHC);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public HBICGMBNAOA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GNKMKNBFPHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNKMKNBFPHC);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBICGMBNAOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GNKMKNBFPHC != 0)
			{
				GNKMKNBFPHC = FAGMGGJEEDO.GNKMKNBFPHC;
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
