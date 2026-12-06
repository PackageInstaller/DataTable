using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFBECJBBAEM : FNJFJGIKAEC, IMessage<DFBECJBBAEM>, IMessage, IEquatable<DFBECJBBAEM>, IDeepCloneable<DFBECJBBAEM>
{
	private static readonly MessageParser<DFBECJBBAEM> MMNJJHHIGGP = new MessageParser<DFBECJBBAEM>(() => new DFBECJBBAEM());

	public const int IDCHNCFACIO = 1;

	private uint PBHBHOMAMPN;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DFBECJBBAEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonMapReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FJIHPPGMJMA
	{
		get
		{
			return PBHBHOMAMPN;
		}
		set
		{
			PBHBHOMAMPN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public DFBECJBBAEM(DFBECJBBAEM FAGMGGJEEDO)
		: this()
	{
		PBHBHOMAMPN = FAGMGGJEEDO.PBHBHOMAMPN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public DFBECJBBAEM Clone()
	{
		return new DFBECJBBAEM(this);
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
				FJIHPPGMJMA = NJLELAOLJLP.ReadUInt32();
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
		if (FJIHPPGMJMA != 0)
		{
			num ^= FJIHPPGMJMA.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return FJIHPPGMJMA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFBECJBBAEM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FJIHPPGMJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJIHPPGMJMA);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public DFBECJBBAEM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DFBECJBBAEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FJIHPPGMJMA != FAGMGGJEEDO.FJIHPPGMJMA)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FJIHPPGMJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FJIHPPGMJMA);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFBECJBBAEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FJIHPPGMJMA != 0)
			{
				FJIHPPGMJMA = FAGMGGJEEDO.FJIHPPGMJMA;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
