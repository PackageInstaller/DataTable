using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOBCNDCKLBB : FNJFJGIKAEC, IMessage<JOBCNDCKLBB>, IMessage, IEquatable<JOBCNDCKLBB>, IDeepCloneable<JOBCNDCKLBB>
{
	private static readonly MessageParser<JOBCNDCKLBB> MMNJJHHIGGP = new MessageParser<JOBCNDCKLBB>(() => new JOBCNDCKLBB());

	public const int MCCANMHPFKO = 1;

	private uint AIMBCENHGIM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JOBCNDCKLBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleMonologueReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EINMCPJCGFG
	{
		get
		{
			return AIMBCENHGIM;
		}
		set
		{
			AIMBCENHGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EINMCPJCGFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EINMCPJCGFG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(JOBCNDCKLBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EINMCPJCGFG != FAGMGGJEEDO.EINMCPJCGFG)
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
	public JOBCNDCKLBB(JOBCNDCKLBB FAGMGGJEEDO)
		: this()
	{
		AIMBCENHGIM = FAGMGGJEEDO.AIMBCENHGIM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return EINMCPJCGFG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EINMCPJCGFG != 0)
		{
			num ^= EINMCPJCGFG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JOBCNDCKLBB()
	{
	}

	[DebuggerNonUserCode]
	public JOBCNDCKLBB Clone()
	{
		return new JOBCNDCKLBB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOBCNDCKLBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EINMCPJCGFG != 0)
			{
				EINMCPJCGFG = FAGMGGJEEDO.EINMCPJCGFG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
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
				EINMCPJCGFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOBCNDCKLBB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EINMCPJCGFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EINMCPJCGFG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
