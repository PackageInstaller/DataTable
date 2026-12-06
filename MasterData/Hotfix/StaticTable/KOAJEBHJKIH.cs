using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOAJEBHJKIH : FNJFJGIKAEC, IMessage<KOAJEBHJKIH>, IMessage, IEquatable<KOAJEBHJKIH>, IDeepCloneable<KOAJEBHJKIH>
{
	private static readonly MessageParser<KOAJEBHJKIH> MMNJJHHIGGP = new MessageParser<KOAJEBHJKIH>(() => new KOAJEBHJKIH());

	public const int AJPADKPKPBI = 1;

	private uint DPHOLFMCKHI;

	public const int JHAPEKCMLNG = 2;

	private static readonly FieldCodec<string> EHKIGMHAMKG = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> KPOKCKLHJDP = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<KOAJEBHJKIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HintRuleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MOMEFAKPFBL
	{
		get
		{
			return DPHOLFMCKHI;
		}
		set
		{
			DPHOLFMCKHI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> DPMJIECPAEF => KPOKCKLHJDP;

	public uint IPHIGCPAMGO => MOMEFAKPFBL;

	public RepeatedField<string> MJKMAELMABP => DPMJIECPAEF;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MOMEFAKPFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMEFAKPFBL);
		}
		return num + KPOKCKLHJDP.CalculateSize(EHKIGMHAMKG);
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
				MOMEFAKPFBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KPOKCKLHJDP.AddEntriesFrom(NJLELAOLJLP, EHKIGMHAMKG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KOAJEBHJKIH Clone()
	{
		return new KOAJEBHJKIH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
		}
		return num ^ KPOKCKLHJDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
		KPOKCKLHJDP.WriteTo(PIDKCNDGKEF, EHKIGMHAMKG);
	}

	[DebuggerNonUserCode]
	public KOAJEBHJKIH(KOAJEBHJKIH FAGMGGJEEDO)
		: this()
	{
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
		KPOKCKLHJDP = FAGMGGJEEDO.KPOKCKLHJDP.Clone();
	}

	public override long GetID()
	{
		return MOMEFAKPFBL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOAJEBHJKIH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KOAJEBHJKIH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KOAJEBHJKIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOMEFAKPFBL != FAGMGGJEEDO.MOMEFAKPFBL)
		{
			return false;
		}
		if (!KPOKCKLHJDP.Equals(FAGMGGJEEDO.KPOKCKLHJDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KOAJEBHJKIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
			{
				MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
			}
			KPOKCKLHJDP.Add(FAGMGGJEEDO.KPOKCKLHJDP);
		}
	}
}
