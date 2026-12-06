using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DNCMCPAIJMD : FNJFJGIKAEC, IMessage<DNCMCPAIJMD>, IMessage, IEquatable<DNCMCPAIJMD>, IDeepCloneable<DNCMCPAIJMD>
{
	private static readonly MessageParser<DNCMCPAIJMD> MMNJJHHIGGP = new MessageParser<DNCMCPAIJMD>(() => new DNCMCPAIJMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DEMDHPALBIM = 2;

	private int BGHLCJEHLBD;

	public const int AJPADKPKPBI = 3;

	private uint DPHOLFMCKHI;

	[DebuggerNonUserCode]
	public static MessageParser<DNCMCPAIJMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzBoxWarningReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int JDBICMFCDPD
	{
		get
		{
			return BGHLCJEHLBD;
		}
		set
		{
			BGHLCJEHLBD = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int BOAGOHBBDAA => JDBICMFCDPD;

	public uint IPHIGCPAMGO => MOMEFAKPFBL;

	[DebuggerNonUserCode]
	public DNCMCPAIJMD()
	{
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
		if (JDBICMFCDPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(JDBICMFCDPD);
		}
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JDBICMFCDPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JDBICMFCDPD);
		}
		if (MOMEFAKPFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMEFAKPFBL);
		}
		return num;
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
				JDBICMFCDPD = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MOMEFAKPFBL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNCMCPAIJMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JDBICMFCDPD != 0)
			{
				JDBICMFCDPD = FAGMGGJEEDO.JDBICMFCDPD;
			}
			if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
			{
				MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
			}
		}
	}

	[DebuggerNonUserCode]
	public DNCMCPAIJMD(DNCMCPAIJMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BGHLCJEHLBD = FAGMGGJEEDO.BGHLCJEHLBD;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNCMCPAIJMD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JDBICMFCDPD != 0)
		{
			num ^= JDBICMFCDPD.GetHashCode();
		}
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNCMCPAIJMD Clone()
	{
		return new DNCMCPAIJMD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DNCMCPAIJMD FAGMGGJEEDO)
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
		if (JDBICMFCDPD != FAGMGGJEEDO.JDBICMFCDPD)
		{
			return false;
		}
		if (MOMEFAKPFBL != FAGMGGJEEDO.MOMEFAKPFBL)
		{
			return false;
		}
		return true;
	}
}
