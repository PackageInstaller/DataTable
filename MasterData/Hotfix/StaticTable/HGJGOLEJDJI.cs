using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGJGOLEJDJI : FNJFJGIKAEC, IMessage<HGJGOLEJDJI>, IMessage, IEquatable<HGJGOLEJDJI>, IDeepCloneable<HGJGOLEJDJI>
{
	private static readonly MessageParser<HGJGOLEJDJI> MMNJJHHIGGP = new MessageParser<HGJGOLEJDJI>(() => new HGJGOLEJDJI());

	public const int IGIIALPCKFP = 1;

	private uint NCIBKMPHCCF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HGJGOLEJDJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormFormationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HAKPFKNONAH
	{
		get
		{
			return NCIBKMPHCCF;
		}
		set
		{
			NCIBKMPHCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HAKPFKNONAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKPFKNONAH);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public HGJGOLEJDJI(HGJGOLEJDJI FAGMGGJEEDO)
		: this()
	{
		NCIBKMPHCCF = FAGMGGJEEDO.NCIBKMPHCCF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public HGJGOLEJDJI Clone()
	{
		return new HGJGOLEJDJI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGJGOLEJDJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HAKPFKNONAH != 0)
			{
				HAKPFKNONAH = FAGMGGJEEDO.HAKPFKNONAH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGJGOLEJDJI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HAKPFKNONAH != 0)
		{
			num ^= HAKPFKNONAH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return HAKPFKNONAH;
	}

	[DebuggerNonUserCode]
	public HGJGOLEJDJI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HGJGOLEJDJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HAKPFKNONAH != FAGMGGJEEDO.HAKPFKNONAH)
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
				HAKPFKNONAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HAKPFKNONAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HAKPFKNONAH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
