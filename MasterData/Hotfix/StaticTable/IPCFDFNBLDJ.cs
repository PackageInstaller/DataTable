using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPCFDFNBLDJ : FNJFJGIKAEC, IMessage<IPCFDFNBLDJ>, IMessage, IEquatable<IPCFDFNBLDJ>, IDeepCloneable<IPCFDFNBLDJ>
{
	private static readonly MessageParser<IPCFDFNBLDJ> MMNJJHHIGGP = new MessageParser<IPCFDFNBLDJ>(() => new IPCFDFNBLDJ());

	public const int HOEPNIHALAK = 1;

	private uint KGGBHOANLLM;

	public const int EJOHHBAHCEJ = 2;

	private static readonly FieldCodec<uint> LBGACHFDGJO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DPENDGLNNDG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IPCFDFNBLDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameParamReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CECECMINCFO
	{
		get
		{
			return KGGBHOANLLM;
		}
		set
		{
			KGGBHOANLLM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OENEJHIJDPC => DPENDGLNNDG;

	[DebuggerNonUserCode]
	public IPCFDFNBLDJ()
	{
	}

	[DebuggerNonUserCode]
	public IPCFDFNBLDJ Clone()
	{
		return new IPCFDFNBLDJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPCFDFNBLDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CECECMINCFO != 0)
			{
				CECECMINCFO = FAGMGGJEEDO.CECECMINCFO;
			}
			DPENDGLNNDG.Add(FAGMGGJEEDO.DPENDGLNNDG);
		}
	}

	[DebuggerNonUserCode]
	public IPCFDFNBLDJ(IPCFDFNBLDJ FAGMGGJEEDO)
		: this()
	{
		KGGBHOANLLM = FAGMGGJEEDO.KGGBHOANLLM;
		DPENDGLNNDG = FAGMGGJEEDO.DPENDGLNNDG.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IPCFDFNBLDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CECECMINCFO != FAGMGGJEEDO.CECECMINCFO)
		{
			return false;
		}
		if (!DPENDGLNNDG.Equals(FAGMGGJEEDO.DPENDGLNNDG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CECECMINCFO != 0)
		{
			num ^= CECECMINCFO.GetHashCode();
		}
		return num ^ DPENDGLNNDG.GetHashCode();
	}

	public override long GetID()
	{
		return CECECMINCFO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPCFDFNBLDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CECECMINCFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CECECMINCFO);
		}
		return num + DPENDGLNNDG.CalculateSize(LBGACHFDGJO);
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
				CECECMINCFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DPENDGLNNDG.AddEntriesFrom(NJLELAOLJLP, LBGACHFDGJO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CECECMINCFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CECECMINCFO);
		}
		DPENDGLNNDG.WriteTo(PIDKCNDGKEF, LBGACHFDGJO);
	}
}
