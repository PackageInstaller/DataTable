using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKEBODDLBDL : FNJFJGIKAEC, IMessage<JKEBODDLBDL>, IMessage, IEquatable<JKEBODDLBDL>, IDeepCloneable<JKEBODDLBDL>
{
	private static readonly MessageParser<JKEBODDLBDL> MMNJJHHIGGP = new MessageParser<JKEBODDLBDL>(() => new JKEBODDLBDL());

	public const int IDOMFJAEKEJ = 1;

	private uint FLGIAJCMGGK;

	public const int AGGOEAKDMHO = 2;

	private static readonly FieldCodec<uint> PNDDCFEHJIH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DHHNBFIEKMD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JKEBODDLBDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructurePositionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ICBLDAHKEAP
	{
		get
		{
			return FLGIAJCMGGK;
		}
		set
		{
			FLGIAJCMGGK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LHFNJANHFHF => DHHNBFIEKMD;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKEBODDLBDL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JKEBODDLBDL(JKEBODDLBDL FAGMGGJEEDO)
		: this()
	{
		FLGIAJCMGGK = FAGMGGJEEDO.FLGIAJCMGGK;
		DHHNBFIEKMD = FAGMGGJEEDO.DHHNBFIEKMD.Clone();
	}

	[DebuggerNonUserCode]
	public JKEBODDLBDL Clone()
	{
		return new JKEBODDLBDL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ICBLDAHKEAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ICBLDAHKEAP);
		}
		DHHNBFIEKMD.WriteTo(PIDKCNDGKEF, PNDDCFEHJIH);
	}

	[DebuggerNonUserCode]
	public JKEBODDLBDL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ICBLDAHKEAP != 0)
		{
			num ^= ICBLDAHKEAP.GetHashCode();
		}
		return num ^ DHHNBFIEKMD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKEBODDLBDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ICBLDAHKEAP != 0)
			{
				ICBLDAHKEAP = FAGMGGJEEDO.ICBLDAHKEAP;
			}
			DHHNBFIEKMD.Add(FAGMGGJEEDO.DHHNBFIEKMD);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ICBLDAHKEAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICBLDAHKEAP);
		}
		return num + DHHNBFIEKMD.CalculateSize(PNDDCFEHJIH);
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
				ICBLDAHKEAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DHHNBFIEKMD.AddEntriesFrom(NJLELAOLJLP, PNDDCFEHJIH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JKEBODDLBDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ICBLDAHKEAP != FAGMGGJEEDO.ICBLDAHKEAP)
		{
			return false;
		}
		if (!DHHNBFIEKMD.Equals(FAGMGGJEEDO.DHHNBFIEKMD))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return ICBLDAHKEAP;
	}
}
