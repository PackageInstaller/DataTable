using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBAPBOIAFCH : FNJFJGIKAEC, IMessage<BBAPBOIAFCH>, IMessage, IEquatable<BBAPBOIAFCH>, IDeepCloneable<BBAPBOIAFCH>
{
	private static readonly MessageParser<BBAPBOIAFCH> MMNJJHHIGGP = new MessageParser<BBAPBOIAFCH>(() => new BBAPBOIAFCH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ANCKBDDLBAH = 2;

	private uint HCPDBCCPBPA;

	public const int INLJKCACOON = 3;

	private static readonly FieldCodec<uint> DNLJCFFPLIH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KJOKKEGJIPE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BBAPBOIAFCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FunctionsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NHOAKENJFEN => KJOKKEGJIPE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IJGFEIPLPLK => PGGIPMNNIKI;

	public RepeatedField<uint> IMCOPKMBICI => NHOAKENJFEN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBAPBOIAFCH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PGGIPMNNIKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGGIPMNNIKI);
		}
		return num + KJOKKEGJIPE.CalculateSize(DNLJCFFPLIH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BBAPBOIAFCH(BBAPBOIAFCH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		KJOKKEGJIPE = FAGMGGJEEDO.KJOKKEGJIPE.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBAPBOIAFCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PGGIPMNNIKI != 0)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			KJOKKEGJIPE.Add(FAGMGGJEEDO.KJOKKEGJIPE);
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
		if (PGGIPMNNIKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGGIPMNNIKI);
		}
		KJOKKEGJIPE.WriteTo(PIDKCNDGKEF, DNLJCFFPLIH);
	}

	[DebuggerNonUserCode]
	public BBAPBOIAFCH Clone()
	{
		return new BBAPBOIAFCH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BBAPBOIAFCH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PGGIPMNNIKI != 0)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		return num ^ KJOKKEGJIPE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BBAPBOIAFCH FAGMGGJEEDO)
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
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
		{
			return false;
		}
		if (!KJOKKEGJIPE.Equals(FAGMGGJEEDO.KJOKKEGJIPE))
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PGGIPMNNIKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				KJOKKEGJIPE.AddEntriesFrom(NJLELAOLJLP, DNLJCFFPLIH);
				break;
			}
		}
	}
}
