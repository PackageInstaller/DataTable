using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JNPMBMOANCH : FNJFJGIKAEC, IMessage<JNPMBMOANCH>, IMessage, IEquatable<JNPMBMOANCH>, IDeepCloneable<JNPMBMOANCH>
{
	private static readonly MessageParser<JNPMBMOANCH> MMNJJHHIGGP = new MessageParser<JNPMBMOANCH>(() => new JNPMBMOANCH());

	public const int CAPHNECNMFL = 1;

	private uint NALAPEHBBNJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JNPMBMOANCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlanFunctionsReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJFDOJOFELG
	{
		get
		{
			return NALAPEHBBNJ;
		}
		set
		{
			NALAPEHBBNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				BJFDOJOFELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JNPMBMOANCH()
	{
	}

	[DebuggerNonUserCode]
	public JNPMBMOANCH(JNPMBMOANCH FAGMGGJEEDO)
		: this()
	{
		NALAPEHBBNJ = FAGMGGJEEDO.NALAPEHBBNJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJFDOJOFELG != 0)
		{
			num ^= BJFDOJOFELG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JNPMBMOANCH Clone()
	{
		return new JNPMBMOANCH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNPMBMOANCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJFDOJOFELG != 0)
			{
				BJFDOJOFELG = FAGMGGJEEDO.BJFDOJOFELG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJFDOJOFELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJFDOJOFELG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(JNPMBMOANCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJFDOJOFELG != FAGMGGJEEDO.BJFDOJOFELG)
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
		return BJFDOJOFELG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNPMBMOANCH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJFDOJOFELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJFDOJOFELG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
