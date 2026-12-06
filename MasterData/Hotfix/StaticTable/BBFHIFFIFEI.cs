using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBFHIFFIFEI : FNJFJGIKAEC, IMessage<BBFHIFFIFEI>, IMessage, IEquatable<BBFHIFFIFEI>, IDeepCloneable<BBFHIFFIFEI>
{
	private static readonly MessageParser<BBFHIFFIFEI> MMNJJHHIGGP = new MessageParser<BBFHIFFIFEI>(() => new BBFHIFFIFEI());

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int JEKMJNPGGMK = 2;

	private static readonly FieldCodec<uint> GFMOOGBHLJB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MHAMBBEPAKO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BBFHIFFIFEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HOHLDJCBINH => MHAMBBEPAKO;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public RepeatedField<uint> FIMBCDBNGEB => HOHLDJCBINH;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		return num ^ MHAMBBEPAKO.GetHashCode();
	}

	public override long GetID()
	{
		return OBABGIKACIM;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBFHIFFIFEI);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MHAMBBEPAKO.AddEntriesFrom(NJLELAOLJLP, GFMOOGBHLJB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BBFHIFFIFEI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		MHAMBBEPAKO.WriteTo(PIDKCNDGKEF, GFMOOGBHLJB);
	}

	[DebuggerNonUserCode]
	public BBFHIFFIFEI Clone()
	{
		return new BBFHIFFIFEI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		return num + MHAMBBEPAKO.CalculateSize(GFMOOGBHLJB);
	}

	[DebuggerNonUserCode]
	public BBFHIFFIFEI(BBFHIFFIFEI FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		MHAMBBEPAKO = FAGMGGJEEDO.MHAMBBEPAKO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BBFHIFFIFEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!MHAMBBEPAKO.Equals(FAGMGGJEEDO.MHAMBBEPAKO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBFHIFFIFEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			MHAMBBEPAKO.Add(FAGMGGJEEDO.MHAMBBEPAKO);
		}
	}
}
