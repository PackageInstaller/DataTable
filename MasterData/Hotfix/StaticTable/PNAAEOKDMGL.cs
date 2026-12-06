using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNAAEOKDMGL : FNJFJGIKAEC, IMessage<PNAAEOKDMGL>, IMessage, IEquatable<PNAAEOKDMGL>, IDeepCloneable<PNAAEOKDMGL>
{
	private static readonly MessageParser<PNAAEOKDMGL> MMNJJHHIGGP = new MessageParser<PNAAEOKDMGL>(() => new PNAAEOKDMGL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KAPFELDFKDJ = 2;

	private static readonly FieldCodec<uint> DHDEMBHFBNK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JDOIILFFFHC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PNAAEOKDMGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTaskListReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> EFKMDBBEEEG => JDOIILFFFHC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNAAEOKDMGL);
	}

	[DebuggerNonUserCode]
	public PNAAEOKDMGL(PNAAEOKDMGL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JDOIILFFFHC = FAGMGGJEEDO.JDOIILFFFHC.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JDOIILFFFHC.WriteTo(PIDKCNDGKEF, DHDEMBHFBNK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + JDOIILFFFHC.CalculateSize(DHDEMBHFBNK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ JDOIILFFFHC.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PNAAEOKDMGL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PNAAEOKDMGL FAGMGGJEEDO)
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
		if (!JDOIILFFFHC.Equals(FAGMGGJEEDO.JDOIILFFFHC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNAAEOKDMGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JDOIILFFFHC.Add(FAGMGGJEEDO.JDOIILFFFHC);
		}
	}

	[DebuggerNonUserCode]
	public PNAAEOKDMGL Clone()
	{
		return new PNAAEOKDMGL(this);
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
				JDOIILFFFHC.AddEntriesFrom(NJLELAOLJLP, DHDEMBHFBNK);
				break;
			}
		}
	}
}
