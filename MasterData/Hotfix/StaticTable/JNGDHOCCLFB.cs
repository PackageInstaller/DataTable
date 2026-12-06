using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JNGDHOCCLFB : FNJFJGIKAEC, IMessage<JNGDHOCCLFB>, IMessage, IEquatable<JNGDHOCCLFB>, IDeepCloneable<JNGDHOCCLFB>
{
	private static readonly MessageParser<JNGDHOCCLFB> MMNJJHHIGGP = new MessageParser<JNGDHOCCLFB>(() => new JNGDHOCCLFB());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int DLGLBLBPFNP = 2;

	private uint HLOHLCDGMDN;

	public const int FJBHCLIAENE = 3;

	private static readonly FieldCodec<uint> IPNPLCAKCAO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LNJJJGLIPBI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JNGDHOCCLFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueStageCofigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OLGOHDKAGKM => LNJJJGLIPBI;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint CNIAKPFKFJF => MMDABBJGEAC;

	public RepeatedField<uint> CMPMMFCGJBJ => OLGOHDKAGKM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		LNJJJGLIPBI.WriteTo(PIDKCNDGKEF, IPNPLCAKCAO);
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNGDHOCCLFB);
	}

	[DebuggerNonUserCode]
	public JNGDHOCCLFB Clone()
	{
		return new JNGDHOCCLFB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNGDHOCCLFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			LNJJJGLIPBI.Add(FAGMGGJEEDO.LNJJJGLIPBI);
		}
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		return num ^ LNJJJGLIPBI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JNGDHOCCLFB(JNGDHOCCLFB FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		LNJJJGLIPBI = FAGMGGJEEDO.LNJJJGLIPBI.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JNGDHOCCLFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!LNJJJGLIPBI.Equals(FAGMGGJEEDO.LNJJJGLIPBI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		return num + LNJJJGLIPBI.CalculateSize(IPNPLCAKCAO);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LNJJJGLIPBI.AddEntriesFrom(NJLELAOLJLP, IPNPLCAKCAO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JNGDHOCCLFB()
	{
	}
}
