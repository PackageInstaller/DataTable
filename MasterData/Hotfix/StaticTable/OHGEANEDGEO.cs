using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OHGEANEDGEO : FNJFJGIKAEC, IMessage<OHGEANEDGEO>, IMessage, IEquatable<OHGEANEDGEO>, IDeepCloneable<OHGEANEDGEO>
{
	private static readonly MessageParser<OHGEANEDGEO> MMNJJHHIGGP = new MessageParser<OHGEANEDGEO>(() => new OHGEANEDGEO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AJPADKPKPBI = 2;

	private uint DPHOLFMCKHI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IPHIGCPAMGO => MOMEFAKPFBL;

	[DebuggerNonUserCode]
	public static MessageParser<OHGEANEDGEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ErrorCodeHintMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHGEANEDGEO);
	}

	[DebuggerNonUserCode]
	public OHGEANEDGEO Clone()
	{
		return new OHGEANEDGEO(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
	}

	[DebuggerNonUserCode]
	public OHGEANEDGEO(OHGEANEDGEO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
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
				MOMEFAKPFBL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHGEANEDGEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
			{
				MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OHGEANEDGEO FAGMGGJEEDO)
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
		if (MOMEFAKPFBL != FAGMGGJEEDO.MOMEFAKPFBL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OHGEANEDGEO()
	{
	}
}
