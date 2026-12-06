using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPGMDFDINKE : FNJFJGIKAEC, IMessage<BPGMDFDINKE>, IMessage, IEquatable<BPGMDFDINKE>, IDeepCloneable<BPGMDFDINKE>
{
	private static readonly MessageParser<BPGMDFDINKE> MMNJJHHIGGP = new MessageParser<BPGMDFDINKE>(() => new BPGMDFDINKE());

	public const int FLJFBAMIOAL = 1;

	private uint LCNNLAHCKDP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BPGMDFDINKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardIndexReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HNCNAKNBDGO
	{
		get
		{
			return LCNNLAHCKDP;
		}
		set
		{
			LCNNLAHCKDP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(BPGMDFDINKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HNCNAKNBDGO != 0)
			{
				HNCNAKNBDGO = FAGMGGJEEDO.HNCNAKNBDGO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public BPGMDFDINKE Clone()
	{
		return new BPGMDFDINKE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BPGMDFDINKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HNCNAKNBDGO != FAGMGGJEEDO.HNCNAKNBDGO)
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
		return HNCNAKNBDGO;
	}

	[DebuggerNonUserCode]
	public BPGMDFDINKE()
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
				HNCNAKNBDGO = NJLELAOLJLP.ReadUInt32();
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
		if (HNCNAKNBDGO != 0)
		{
			num ^= HNCNAKNBDGO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPGMDFDINKE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HNCNAKNBDGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HNCNAKNBDGO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HNCNAKNBDGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNCNAKNBDGO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public BPGMDFDINKE(BPGMDFDINKE FAGMGGJEEDO)
		: this()
	{
		LCNNLAHCKDP = FAGMGGJEEDO.LCNNLAHCKDP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}
}
