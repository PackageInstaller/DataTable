using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGLKFGFPMDD : FNJFJGIKAEC, IMessage<FGLKFGFPMDD>, IMessage, IEquatable<FGLKFGFPMDD>, IDeepCloneable<FGLKFGFPMDD>
{
	private static readonly MessageParser<FGLKFGFPMDD> MMNJJHHIGGP = new MessageParser<FGLKFGFPMDD>(() => new FGLKFGFPMDD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CBDOLPMDMBL = 2;

	private static readonly FieldCodec<uint> IAFPABLIJAL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FDMGNBGPNKB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FGLKFGFPMDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueBuffPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> LNACJKKBFCK => FDMGNBGPNKB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> AIGDKNCFJMJ => LNACJKKBFCK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGLKFGFPMDD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
	}

	[DebuggerNonUserCode]
	public FGLKFGFPMDD()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGLKFGFPMDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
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
		return num ^ FDMGNBGPNKB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FGLKFGFPMDD Clone()
	{
		return new FGLKFGFPMDD(this);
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
			case 18u:
				FDMGNBGPNKB.AddEntriesFrom(NJLELAOLJLP, IAFPABLIJAL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FGLKFGFPMDD(FGLKFGFPMDD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FDMGNBGPNKB.WriteTo(PIDKCNDGKEF, IAFPABLIJAL);
	}

	[DebuggerNonUserCode]
	public bool Equals(FGLKFGFPMDD FAGMGGJEEDO)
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
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		return true;
	}
}
