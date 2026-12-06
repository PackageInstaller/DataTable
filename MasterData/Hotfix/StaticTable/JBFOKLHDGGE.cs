using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBFOKLHDGGE : FNJFJGIKAEC, IMessage<JBFOKLHDGGE>, IMessage, IEquatable<JBFOKLHDGGE>, IDeepCloneable<JBFOKLHDGGE>
{
	private static readonly MessageParser<JBFOKLHDGGE> MMNJJHHIGGP = new MessageParser<JBFOKLHDGGE>(() => new JBFOKLHDGGE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CIPMIFDHBIO = 2;

	private static readonly FieldCodec<uint> KJELMKNDKMM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LKCIJJBKPOI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JBFOKLHDGGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackInteractReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> CIGCKFPGGLN => LKCIJJBKPOI;

	[DebuggerNonUserCode]
	public void MergeFrom(JBFOKLHDGGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			LKCIJJBKPOI.Add(FAGMGGJEEDO.LKCIJJBKPOI);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		LKCIJJBKPOI.WriteTo(PIDKCNDGKEF, KJELMKNDKMM);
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
				LKCIJJBKPOI.AddEntriesFrom(NJLELAOLJLP, KJELMKNDKMM);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JBFOKLHDGGE()
	{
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ LKCIJJBKPOI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + LKCIJJBKPOI.CalculateSize(KJELMKNDKMM);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBFOKLHDGGE);
	}

	[DebuggerNonUserCode]
	public JBFOKLHDGGE(JBFOKLHDGGE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKCIJJBKPOI = FAGMGGJEEDO.LKCIJJBKPOI.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JBFOKLHDGGE FAGMGGJEEDO)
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
		if (!LKCIJJBKPOI.Equals(FAGMGGJEEDO.LKCIJJBKPOI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JBFOKLHDGGE Clone()
	{
		return new JBFOKLHDGGE(this);
	}
}
