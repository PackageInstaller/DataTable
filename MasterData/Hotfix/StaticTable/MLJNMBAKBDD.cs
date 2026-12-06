using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MLJNMBAKBDD : FNJFJGIKAEC, IMessage<MLJNMBAKBDD>, IMessage, IEquatable<MLJNMBAKBDD>, IDeepCloneable<MLJNMBAKBDD>
{
	private static readonly MessageParser<MLJNMBAKBDD> MMNJJHHIGGP = new MessageParser<MLJNMBAKBDD>(() => new MLJNMBAKBDD());

	public const int NCGOHMDNCCD = 1;

	private uint FDEHOGOKLHK;

	public const int AJPADKPKPBI = 2;

	private uint DPHOLFMCKHI;

	[DebuggerNonUserCode]
	public static MessageParser<MLJNMBAKBDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventHintReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PODLLNOBDFO
	{
		get
		{
			return FDEHOGOKLHK;
		}
		set
		{
			FDEHOGOKLHK = value;
		}
	}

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

	public uint GFLDLDLIEAC => PODLLNOBDFO;

	public uint IPHIGCPAMGO => MOMEFAKPFBL;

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
				PODLLNOBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MOMEFAKPFBL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PODLLNOBDFO != 0)
		{
			num ^= PODLLNOBDFO.GetHashCode();
		}
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MLJNMBAKBDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PODLLNOBDFO != FAGMGGJEEDO.PODLLNOBDFO)
		{
			return false;
		}
		if (MOMEFAKPFBL != FAGMGGJEEDO.MOMEFAKPFBL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PODLLNOBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PODLLNOBDFO);
		}
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
	}

	[DebuggerNonUserCode]
	public MLJNMBAKBDD Clone()
	{
		return new MLJNMBAKBDD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PODLLNOBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PODLLNOBDFO);
		}
		if (MOMEFAKPFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMEFAKPFBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MLJNMBAKBDD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLJNMBAKBDD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLJNMBAKBDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PODLLNOBDFO != 0)
			{
				PODLLNOBDFO = FAGMGGJEEDO.PODLLNOBDFO;
			}
			if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
			{
				MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
			}
		}
	}

	public override long GetID()
	{
		return PODLLNOBDFO;
	}

	[DebuggerNonUserCode]
	public MLJNMBAKBDD(MLJNMBAKBDD FAGMGGJEEDO)
		: this()
	{
		FDEHOGOKLHK = FAGMGGJEEDO.FDEHOGOKLHK;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
	}
}
