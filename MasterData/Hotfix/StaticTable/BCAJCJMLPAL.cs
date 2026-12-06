using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BCAJCJMLPAL : FNJFJGIKAEC, IMessage<BCAJCJMLPAL>, IMessage, IEquatable<BCAJCJMLPAL>, IDeepCloneable<BCAJCJMLPAL>
{
	private static readonly MessageParser<BCAJCJMLPAL> MMNJJHHIGGP = new MessageParser<BCAJCJMLPAL>(() => new BCAJCJMLPAL());

	public const int BLGIOEPJMLE = 1;

	private uint BPBBLPLHEPD;

	public const int OBOKMIDMNPG = 2;

	private static readonly FieldCodec<uint> JNDOELNOEDG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FJLGPGPDEOK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BCAJCJMLPAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningCharReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BOCPBINFJGC
	{
		get
		{
			return BPBBLPLHEPD;
		}
		set
		{
			BPBBLPLHEPD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NKIOECJDMFF => FJLGPGPDEOK;

	public uint ENLDIPPLOOI => BOCPBINFJGC;

	public RepeatedField<uint> OBKGDHPJEOC => NKIOECJDMFF;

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
				BOCPBINFJGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FJLGPGPDEOK.AddEntriesFrom(NJLELAOLJLP, JNDOELNOEDG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BCAJCJMLPAL(BCAJCJMLPAL FAGMGGJEEDO)
		: this()
	{
		BPBBLPLHEPD = FAGMGGJEEDO.BPBBLPLHEPD;
		FJLGPGPDEOK = FAGMGGJEEDO.FJLGPGPDEOK.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BOCPBINFJGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOCPBINFJGC);
		}
		FJLGPGPDEOK.WriteTo(PIDKCNDGKEF, JNDOELNOEDG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOCPBINFJGC != 0)
		{
			num ^= BOCPBINFJGC.GetHashCode();
		}
		return num ^ FJLGPGPDEOK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BCAJCJMLPAL Clone()
	{
		return new BCAJCJMLPAL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BOCPBINFJGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOCPBINFJGC);
		}
		return num + FJLGPGPDEOK.CalculateSize(JNDOELNOEDG);
	}

	[DebuggerNonUserCode]
	public BCAJCJMLPAL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCAJCJMLPAL);
	}

	[DebuggerNonUserCode]
	public bool Equals(BCAJCJMLPAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOCPBINFJGC != FAGMGGJEEDO.BOCPBINFJGC)
		{
			return false;
		}
		if (!FJLGPGPDEOK.Equals(FAGMGGJEEDO.FJLGPGPDEOK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BCAJCJMLPAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOCPBINFJGC != 0)
			{
				BOCPBINFJGC = FAGMGGJEEDO.BOCPBINFJGC;
			}
			FJLGPGPDEOK.Add(FAGMGGJEEDO.FJLGPGPDEOK);
		}
	}

	public override long GetID()
	{
		return BOCPBINFJGC;
	}
}
