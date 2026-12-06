using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDKJEBJKKFJ : FNJFJGIKAEC, IMessage<PDKJEBJKKFJ>, IMessage, IEquatable<PDKJEBJKKFJ>, IDeepCloneable<PDKJEBJKKFJ>
{
	private static readonly MessageParser<PDKJEBJKKFJ> MMNJJHHIGGP = new MessageParser<PDKJEBJKKFJ>(() => new PDKJEBJKKFJ());

	public const int HPCDDBJNPMP = 1;

	private uint JGHCFHEEODI;

	public const int EKJEKMCIOOH = 2;

	private static readonly FieldCodec<uint> LFPCNLILOFN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LIIHLGMNBHJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PDKJEBJKKFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitComboSubReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KGBNGNFPNGB
	{
		get
		{
			return JGHCFHEEODI;
		}
		set
		{
			JGHCFHEEODI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PDMKPKOJOFD => LIIHLGMNBHJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PDKJEBJKKFJ Clone()
	{
		return new PDKJEBJKKFJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDKJEBJKKFJ);
	}

	[DebuggerNonUserCode]
	public PDKJEBJKKFJ(PDKJEBJKKFJ FAGMGGJEEDO)
		: this()
	{
		JGHCFHEEODI = FAGMGGJEEDO.JGHCFHEEODI;
		LIIHLGMNBHJ = FAGMGGJEEDO.LIIHLGMNBHJ.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PDKJEBJKKFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KGBNGNFPNGB != 0)
			{
				KGBNGNFPNGB = FAGMGGJEEDO.KGBNGNFPNGB;
			}
			LIIHLGMNBHJ.Add(FAGMGGJEEDO.LIIHLGMNBHJ);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KGBNGNFPNGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGBNGNFPNGB);
		}
		return num + LIIHLGMNBHJ.CalculateSize(LFPCNLILOFN);
	}

	public override long GetID()
	{
		return KGBNGNFPNGB;
	}

	[DebuggerNonUserCode]
	public PDKJEBJKKFJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PDKJEBJKKFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KGBNGNFPNGB != FAGMGGJEEDO.KGBNGNFPNGB)
		{
			return false;
		}
		if (!LIIHLGMNBHJ.Equals(FAGMGGJEEDO.LIIHLGMNBHJ))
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
				KGBNGNFPNGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LIIHLGMNBHJ.AddEntriesFrom(NJLELAOLJLP, LFPCNLILOFN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KGBNGNFPNGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KGBNGNFPNGB);
		}
		LIIHLGMNBHJ.WriteTo(PIDKCNDGKEF, LFPCNLILOFN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KGBNGNFPNGB != 0)
		{
			num ^= KGBNGNFPNGB.GetHashCode();
		}
		return num ^ LIIHLGMNBHJ.GetHashCode();
	}
}
