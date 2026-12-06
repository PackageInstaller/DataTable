using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCPAKDMLEAM : FNJFJGIKAEC, IMessage<NCPAKDMLEAM>, IMessage, IEquatable<NCPAKDMLEAM>, IDeepCloneable<NCPAKDMLEAM>
{
	private static readonly MessageParser<NCPAKDMLEAM> MMNJJHHIGGP = new MessageParser<NCPAKDMLEAM>(() => new NCPAKDMLEAM());

	public const int CENJKBPCBFD = 1;

	private uint KAPNHCINFAJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NCPAKDMLEAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootGunAbilityReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JMBIOJIEAOP
	{
		get
		{
			return KAPNHCINFAJ;
		}
		set
		{
			KAPNHCINFAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public bool Equals(NCPAKDMLEAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JMBIOJIEAOP != FAGMGGJEEDO.JMBIOJIEAOP)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCPAKDMLEAM);
	}

	[DebuggerNonUserCode]
	public NCPAKDMLEAM Clone()
	{
		return new NCPAKDMLEAM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JMBIOJIEAOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JMBIOJIEAOP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				JMBIOJIEAOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NCPAKDMLEAM()
	{
	}

	[DebuggerNonUserCode]
	public NCPAKDMLEAM(NCPAKDMLEAM FAGMGGJEEDO)
		: this()
	{
		KAPNHCINFAJ = FAGMGGJEEDO.KAPNHCINFAJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JMBIOJIEAOP != 0)
		{
			num ^= JMBIOJIEAOP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCPAKDMLEAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JMBIOJIEAOP != 0)
			{
				JMBIOJIEAOP = FAGMGGJEEDO.JMBIOJIEAOP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JMBIOJIEAOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMBIOJIEAOP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return JMBIOJIEAOP;
	}
}
