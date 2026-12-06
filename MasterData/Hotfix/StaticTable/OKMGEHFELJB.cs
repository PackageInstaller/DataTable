using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKMGEHFELJB : FNJFJGIKAEC, IMessage<OKMGEHFELJB>, IMessage, IEquatable<OKMGEHFELJB>, IDeepCloneable<OKMGEHFELJB>
{
	private static readonly MessageParser<OKMGEHFELJB> MMNJJHHIGGP = new MessageParser<OKMGEHFELJB>(() => new OKMGEHFELJB());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int AIILPMAIHJC = 2;

	private static readonly FieldCodec<uint> NHDFNMCDEAJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LKGNADLMBDA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OKMGEHFELJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IDKCAJBPGAD => LKGNADLMBDA;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKMGEHFELJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			LKGNADLMBDA.Add(FAGMGGJEEDO.LKGNADLMBDA);
		}
	}

	[DebuggerNonUserCode]
	public OKMGEHFELJB Clone()
	{
		return new OKMGEHFELJB(this);
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		return num + LKGNADLMBDA.CalculateSize(NHDFNMCDEAJ);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LKGNADLMBDA.AddEntriesFrom(NJLELAOLJLP, NHDFNMCDEAJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		return num ^ LKGNADLMBDA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(OKMGEHFELJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!LKGNADLMBDA.Equals(FAGMGGJEEDO.LKGNADLMBDA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OKMGEHFELJB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKMGEHFELJB);
	}

	[DebuggerNonUserCode]
	public OKMGEHFELJB(OKMGEHFELJB FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		LKGNADLMBDA = FAGMGGJEEDO.LKGNADLMBDA.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		LKGNADLMBDA.WriteTo(PIDKCNDGKEF, NHDFNMCDEAJ);
	}
}
