using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBAKBICEEOF : FNJFJGIKAEC, IMessage<BBAKBICEEOF>, IMessage, IEquatable<BBAKBICEEOF>, IDeepCloneable<BBAKBICEEOF>
{
	private static readonly MessageParser<BBAKBICEEOF> MMNJJHHIGGP = new MessageParser<BBAKBICEEOF>(() => new BBAKBICEEOF());

	public const int MKCBGJIIGOI = 1;

	private uint CLPCHHENAMK;

	public const int KFDMBOGKPAG = 2;

	private static readonly FieldCodec<uint> BCLEJGMBEBC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FLBKMPHKMMK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BBAKBICEEOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeGradeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JHNKHJBCFJM
	{
		get
		{
			return CLPCHHENAMK;
		}
		set
		{
			CLPCHHENAMK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OCIDOHDCKOC => FLBKMPHKMMK;

	[DebuggerNonUserCode]
	public BBAKBICEEOF(BBAKBICEEOF FAGMGGJEEDO)
		: this()
	{
		CLPCHHENAMK = FAGMGGJEEDO.CLPCHHENAMK;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JHNKHJBCFJM != 0)
		{
			num ^= JHNKHJBCFJM.GetHashCode();
		}
		return num ^ FLBKMPHKMMK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBAKBICEEOF);
	}

	[DebuggerNonUserCode]
	public bool Equals(BBAKBICEEOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JHNKHJBCFJM != FAGMGGJEEDO.JHNKHJBCFJM)
		{
			return false;
		}
		if (!FLBKMPHKMMK.Equals(FAGMGGJEEDO.FLBKMPHKMMK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JHNKHJBCFJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JHNKHJBCFJM);
		}
		FLBKMPHKMMK.WriteTo(PIDKCNDGKEF, BCLEJGMBEBC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBAKBICEEOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JHNKHJBCFJM != 0)
			{
				JHNKHJBCFJM = FAGMGGJEEDO.JHNKHJBCFJM;
			}
			FLBKMPHKMMK.Add(FAGMGGJEEDO.FLBKMPHKMMK);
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
				JHNKHJBCFJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FLBKMPHKMMK.AddEntriesFrom(NJLELAOLJLP, BCLEJGMBEBC);
				break;
			}
		}
	}

	public override long GetID()
	{
		return JHNKHJBCFJM;
	}

	[DebuggerNonUserCode]
	public BBAKBICEEOF Clone()
	{
		return new BBAKBICEEOF(this);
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
		if (JHNKHJBCFJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNKHJBCFJM);
		}
		return num + FLBKMPHKMMK.CalculateSize(BCLEJGMBEBC);
	}

	[DebuggerNonUserCode]
	public BBAKBICEEOF()
	{
	}
}
