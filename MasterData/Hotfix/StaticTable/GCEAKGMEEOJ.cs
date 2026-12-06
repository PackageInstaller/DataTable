using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCEAKGMEEOJ : FNJFJGIKAEC, IMessage<GCEAKGMEEOJ>, IMessage, IEquatable<GCEAKGMEEOJ>, IDeepCloneable<GCEAKGMEEOJ>
{
	private static readonly MessageParser<GCEAKGMEEOJ> MMNJJHHIGGP = new MessageParser<GCEAKGMEEOJ>(() => new GCEAKGMEEOJ());

	public const int OKJPPINEAMP = 1;

	private uint CCICKBLGEAL;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GCEAKGMEEOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModCalibrationAttributeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FHPABOCNDOP
	{
		get
		{
			return CCICKBLGEAL;
		}
		set
		{
			CCICKBLGEAL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public GCEAKGMEEOJ(GCEAKGMEEOJ FAGMGGJEEDO)
		: this()
	{
		CCICKBLGEAL = FAGMGGJEEDO.CCICKBLGEAL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCEAKGMEEOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHPABOCNDOP != 0)
			{
				FHPABOCNDOP = FAGMGGJEEDO.FHPABOCNDOP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHPABOCNDOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHPABOCNDOP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHPABOCNDOP != 0)
		{
			num ^= FHPABOCNDOP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FHPABOCNDOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHPABOCNDOP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public GCEAKGMEEOJ Clone()
	{
		return new GCEAKGMEEOJ(this);
	}

	[DebuggerNonUserCode]
	public GCEAKGMEEOJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCEAKGMEEOJ);
	}

	public override long GetID()
	{
		return FHPABOCNDOP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GCEAKGMEEOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHPABOCNDOP != FAGMGGJEEDO.FHPABOCNDOP)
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
				FHPABOCNDOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
