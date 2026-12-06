using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIGMLFHLNDF : FNJFJGIKAEC, IMessage<EIGMLFHLNDF>, IMessage, IEquatable<EIGMLFHLNDF>, IDeepCloneable<EIGMLFHLNDF>
{
	private static readonly MessageParser<EIGMLFHLNDF> MMNJJHHIGGP = new MessageParser<EIGMLFHLNDF>(() => new EIGMLFHLNDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int OELLHMGGHEP = 3;

	private static readonly MapField<uint, uint>.Codec DLMDENKFDEF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> NDDCOGAEFBJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EIGMLFHLNDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSevendayMainTableReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EJNCHFOAJCP => NDDCOGAEFBJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public MapField<uint, uint> AOMCIGNFIID => EJNCHFOAJCP;

	[DebuggerNonUserCode]
	public EIGMLFHLNDF(EIGMLFHLNDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		NDDCOGAEFBJ = FAGMGGJEEDO.NDDCOGAEFBJ.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EIGMLFHLNDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!EJNCHFOAJCP.Equals(FAGMGGJEEDO.EJNCHFOAJCP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIGMLFHLNDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			NDDCOGAEFBJ.Add(FAGMGGJEEDO.NDDCOGAEFBJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EIGMLFHLNDF()
	{
	}

	[DebuggerNonUserCode]
	public EIGMLFHLNDF Clone()
	{
		return new EIGMLFHLNDF(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NDDCOGAEFBJ.AddEntriesFrom(NJLELAOLJLP, DLMDENKFDEF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		return num ^ EJNCHFOAJCP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIGMLFHLNDF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		return num + NDDCOGAEFBJ.CalculateSize(DLMDENKFDEF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		NDDCOGAEFBJ.WriteTo(PIDKCNDGKEF, DLMDENKFDEF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
