using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JLNCHBDIEOJ : FNJFJGIKAEC, IMessage<JLNCHBDIEOJ>, IMessage, IEquatable<JLNCHBDIEOJ>, IDeepCloneable<JLNCHBDIEOJ>
{
	private static readonly MessageParser<JLNCHBDIEOJ> MMNJJHHIGGP = new MessageParser<JLNCHBDIEOJ>(() => new JLNCHBDIEOJ());

	public const int BEBFENMNEHO = 1;

	private uint OPHOAJPIMID;

	public const int ALODGGAHKGK = 2;

	private uint DCFJIMINKBC;

	public const int OEGNMCLHMML = 3;

	private static readonly FieldCodec<uint> BJBOCINLMAL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LAJOIKABMPB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JLNCHBDIEOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2AvatarTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NMNNDHHFFIC
	{
		get
		{
			return OPHOAJPIMID;
		}
		set
		{
			OPHOAJPIMID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GILJCABHHDL
	{
		get
		{
			return DCFJIMINKBC;
		}
		set
		{
			DCFJIMINKBC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KEHBMNINLGN => LAJOIKABMPB;

	public uint GNIDCNLIIBE => NMNNDHHFFIC;

	public uint LAHLKNPGAEJ => GILJCABHHDL;

	public RepeatedField<uint> LCHMEGGPHNH => KEHBMNINLGN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JLNCHBDIEOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NMNNDHHFFIC != 0)
			{
				NMNNDHHFFIC = FAGMGGJEEDO.NMNNDHHFFIC;
			}
			if (FAGMGGJEEDO.GILJCABHHDL != 0)
			{
				GILJCABHHDL = FAGMGGJEEDO.GILJCABHHDL;
			}
			LAJOIKABMPB.Add(FAGMGGJEEDO.LAJOIKABMPB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NMNNDHHFFIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDHHFFIC);
		}
		if (GILJCABHHDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GILJCABHHDL);
		}
		return num + LAJOIKABMPB.CalculateSize(BJBOCINLMAL);
	}

	public override long GetID()
	{
		return NMNNDHHFFIC;
	}

	[DebuggerNonUserCode]
	public JLNCHBDIEOJ(JLNCHBDIEOJ FAGMGGJEEDO)
		: this()
	{
		OPHOAJPIMID = FAGMGGJEEDO.OPHOAJPIMID;
		DCFJIMINKBC = FAGMGGJEEDO.DCFJIMINKBC;
		LAJOIKABMPB = FAGMGGJEEDO.LAJOIKABMPB.Clone();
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
				NMNNDHHFFIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GILJCABHHDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LAJOIKABMPB.AddEntriesFrom(NJLELAOLJLP, BJBOCINLMAL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JLNCHBDIEOJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JLNCHBDIEOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NMNNDHHFFIC != FAGMGGJEEDO.NMNNDHHFFIC)
		{
			return false;
		}
		if (GILJCABHHDL != FAGMGGJEEDO.GILJCABHHDL)
		{
			return false;
		}
		if (!LAJOIKABMPB.Equals(FAGMGGJEEDO.LAJOIKABMPB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NMNNDHHFFIC != 0)
		{
			num ^= NMNNDHHFFIC.GetHashCode();
		}
		if (GILJCABHHDL != 0)
		{
			num ^= GILJCABHHDL.GetHashCode();
		}
		return num ^ LAJOIKABMPB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JLNCHBDIEOJ Clone()
	{
		return new JLNCHBDIEOJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NMNNDHHFFIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NMNNDHHFFIC);
		}
		if (GILJCABHHDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GILJCABHHDL);
		}
		LAJOIKABMPB.WriteTo(PIDKCNDGKEF, BJBOCINLMAL);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLNCHBDIEOJ);
	}
}
