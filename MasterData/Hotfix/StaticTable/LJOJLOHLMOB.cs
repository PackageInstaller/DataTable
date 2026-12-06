using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LJOJLOHLMOB : FNJFJGIKAEC, IMessage<LJOJLOHLMOB>, IMessage, IEquatable<LJOJLOHLMOB>, IDeepCloneable<LJOJLOHLMOB>
{
	private static readonly MessageParser<LJOJLOHLMOB> MMNJJHHIGGP = new MessageParser<LJOJLOHLMOB>(() => new LJOJLOHLMOB());

	public const int GICADAFKNPD = 1;

	private uint BFOHLKDCJOP;

	public const int AJPADKPKPBI = 2;

	private uint DPHOLFMCKHI;

	[DebuggerNonUserCode]
	public static MessageParser<LJOJLOHLMOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ErrorcodeHintNewReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FFAMLFCLGJB
	{
		get
		{
			return BFOHLKDCJOP;
		}
		set
		{
			BFOHLKDCJOP = value;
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

	public uint FPDFBNJKDNH => FFAMLFCLGJB;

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
				FFAMLFCLGJB = NJLELAOLJLP.ReadUInt32();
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
		if (FFAMLFCLGJB != 0)
		{
			num ^= FFAMLFCLGJB.GetHashCode();
		}
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FFAMLFCLGJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FFAMLFCLGJB);
		}
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
	}

	[DebuggerNonUserCode]
	public LJOJLOHLMOB(LJOJLOHLMOB FAGMGGJEEDO)
		: this()
	{
		BFOHLKDCJOP = FAGMGGJEEDO.BFOHLKDCJOP;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
	}

	public override long GetID()
	{
		return FFAMLFCLGJB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FFAMLFCLGJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAMLFCLGJB);
		}
		if (MOMEFAKPFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMEFAKPFBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJOJLOHLMOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FFAMLFCLGJB != 0)
			{
				FFAMLFCLGJB = FAGMGGJEEDO.FFAMLFCLGJB;
			}
			if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
			{
				MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
			}
		}
	}

	[DebuggerNonUserCode]
	public LJOJLOHLMOB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LJOJLOHLMOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FFAMLFCLGJB != FAGMGGJEEDO.FFAMLFCLGJB)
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
	public LJOJLOHLMOB Clone()
	{
		return new LJOJLOHLMOB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJOJLOHLMOB);
	}
}
