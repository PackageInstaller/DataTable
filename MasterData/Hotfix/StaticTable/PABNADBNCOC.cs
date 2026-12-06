using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PABNADBNCOC : FNJFJGIKAEC, IMessage<PABNADBNCOC>, IMessage, IEquatable<PABNADBNCOC>, IDeepCloneable<PABNADBNCOC>
{
	private static readonly MessageParser<PABNADBNCOC> MMNJJHHIGGP = new MessageParser<PABNADBNCOC>(() => new PABNADBNCOC());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int AFFACCAOKGF = 2;

	private static readonly MapField<uint, uint>.Codec HMCHNFBFPMF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> KJDKPBGECEE = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PABNADBNCOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookLoveReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public MapField<uint, uint> KEBPCGHDCNO => KJDKPBGECEE;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public MapField<uint, uint> EGNKMFPPLDL => KEBPCGHDCNO;

	[DebuggerNonUserCode]
	public PABNADBNCOC Clone()
	{
		return new PABNADBNCOC(this);
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public bool Equals(PABNADBNCOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!KEBPCGHDCNO.Equals(FAGMGGJEEDO.KEBPCGHDCNO))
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KJDKPBGECEE.AddEntriesFrom(NJLELAOLJLP, HMCHNFBFPMF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		return num + KJDKPBGECEE.CalculateSize(HMCHNFBFPMF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		return num ^ KEBPCGHDCNO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PABNADBNCOC(PABNADBNCOC FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		KJDKPBGECEE = FAGMGGJEEDO.KJDKPBGECEE.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PABNADBNCOC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PABNADBNCOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			KJDKPBGECEE.Add(FAGMGGJEEDO.KJDKPBGECEE);
		}
	}

	[DebuggerNonUserCode]
	public PABNADBNCOC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		KJDKPBGECEE.WriteTo(PIDKCNDGKEF, HMCHNFBFPMF);
	}
}
