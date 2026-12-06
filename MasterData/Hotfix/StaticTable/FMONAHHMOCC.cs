using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMONAHHMOCC : FNJFJGIKAEC, IMessage<FMONAHHMOCC>, IMessage, IEquatable<FMONAHHMOCC>, IDeepCloneable<FMONAHHMOCC>
{
	private static readonly MessageParser<FMONAHHMOCC> MMNJJHHIGGP = new MessageParser<FMONAHHMOCC>(() => new FMONAHHMOCC());

	public const int OIJOINHOAEP = 1;

	private uint CKKFMKAEJGF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FMONAHHMOCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventNewSystemTaskListReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PGJEHBOICMI
	{
		get
		{
			return CKKFMKAEJGF;
		}
		set
		{
			CKKFMKAEJGF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PGJEHBOICMI != 0)
		{
			num ^= PGJEHBOICMI.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(FMONAHHMOCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PGJEHBOICMI != FAGMGGJEEDO.PGJEHBOICMI)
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
		return Equals(FAGMGGJEEDO as FMONAHHMOCC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PGJEHBOICMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGJEHBOICMI);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PGJEHBOICMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PGJEHBOICMI);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMONAHHMOCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PGJEHBOICMI != 0)
			{
				PGJEHBOICMI = FAGMGGJEEDO.PGJEHBOICMI;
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
				PGJEHBOICMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FMONAHHMOCC(FMONAHHMOCC FAGMGGJEEDO)
		: this()
	{
		CKKFMKAEJGF = FAGMGGJEEDO.CKKFMKAEJGF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return PGJEHBOICMI;
	}

	[DebuggerNonUserCode]
	public FMONAHHMOCC()
	{
	}

	[DebuggerNonUserCode]
	public FMONAHHMOCC Clone()
	{
		return new FMONAHHMOCC(this);
	}
}
