using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKEDKPEFFHM : FNJFJGIKAEC, IMessage<KKEDKPEFFHM>, IMessage, IEquatable<KKEDKPEFFHM>, IDeepCloneable<KKEDKPEFFHM>
{
	private static readonly MessageParser<KKEDKPEFFHM> MMNJJHHIGGP = new MessageParser<KKEDKPEFFHM>(() => new KKEDKPEFFHM());

	public const int HGOLGFCOOKH = 1;

	private uint FPHBNDHAMDP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KKEDKPEFFHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CashGradeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MEKHAMLBICP
	{
		get
		{
			return FPHBNDHAMDP;
		}
		set
		{
			FPHBNDHAMDP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEKHAMLBICP != 0)
		{
			num ^= MEKHAMLBICP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KKEDKPEFFHM Clone()
	{
		return new KKEDKPEFFHM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKEDKPEFFHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEKHAMLBICP != 0)
			{
				MEKHAMLBICP = FAGMGGJEEDO.MEKHAMLBICP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return MEKHAMLBICP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKEDKPEFFHM);
	}

	[DebuggerNonUserCode]
	public bool Equals(KKEDKPEFFHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEKHAMLBICP != FAGMGGJEEDO.MEKHAMLBICP)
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
	public KKEDKPEFFHM()
	{
	}

	[DebuggerNonUserCode]
	public KKEDKPEFFHM(KKEDKPEFFHM FAGMGGJEEDO)
		: this()
	{
		FPHBNDHAMDP = FAGMGGJEEDO.FPHBNDHAMDP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				MEKHAMLBICP = NJLELAOLJLP.ReadUInt32();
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
		if (MEKHAMLBICP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEKHAMLBICP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEKHAMLBICP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MEKHAMLBICP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
