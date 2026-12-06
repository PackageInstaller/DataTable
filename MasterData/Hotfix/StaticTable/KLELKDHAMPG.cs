using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KLELKDHAMPG : FNJFJGIKAEC, IMessage<KLELKDHAMPG>, IMessage, IEquatable<KLELKDHAMPG>, IDeepCloneable<KLELKDHAMPG>
{
	private static readonly MessageParser<KLELKDHAMPG> MMNJJHHIGGP = new MessageParser<KLELKDHAMPG>(() => new KLELKDHAMPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HNPGJLBJCIO = 2;

	private static readonly MapField<uint, uint>.Codec IEGIEHDPBKB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> FDFLNENFINM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KLELKDHAMPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossTicketPriceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> FDGIKCFGPLB => FDFLNENFINM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> LJIKGLFJAPD => FDGIKCFGPLB;

	[DebuggerNonUserCode]
	public KLELKDHAMPG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + FDFLNENFINM.CalculateSize(IEGIEHDPBKB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KLELKDHAMPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FDFLNENFINM.Add(FAGMGGJEEDO.FDFLNENFINM);
		}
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
			case 18u:
				FDFLNENFINM.AddEntriesFrom(NJLELAOLJLP, IEGIEHDPBKB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FDFLNENFINM.WriteTo(PIDKCNDGKEF, IEGIEHDPBKB);
	}

	[DebuggerNonUserCode]
	public KLELKDHAMPG(KLELKDHAMPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KLELKDHAMPG FAGMGGJEEDO)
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
		if (!FDGIKCFGPLB.Equals(FAGMGGJEEDO.FDGIKCFGPLB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KLELKDHAMPG Clone()
	{
		return new KLELKDHAMPG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ FDGIKCFGPLB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLELKDHAMPG);
	}
}
