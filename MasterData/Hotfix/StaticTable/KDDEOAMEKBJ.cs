using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KDDEOAMEKBJ : FNJFJGIKAEC, IMessage<KDDEOAMEKBJ>, IMessage, IEquatable<KDDEOAMEKBJ>, IDeepCloneable<KDDEOAMEKBJ>
{
	private static readonly MessageParser<KDDEOAMEKBJ> MMNJJHHIGGP = new MessageParser<KDDEOAMEKBJ>(() => new KDDEOAMEKBJ());

	public const int MPHAKEKDLKF = 1;

	private uint NDENKBKHNPD;

	[DebuggerNonUserCode]
	public static MessageParser<KDDEOAMEKBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HolidayReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MGKLKPAPDAB
	{
		get
		{
			return NDENKBKHNPD;
		}
		set
		{
			NDENKBKHNPD = value;
		}
	}

	public uint IPKAPGCLKJA => MGKLKPAPDAB;

	[DebuggerNonUserCode]
	public bool Equals(KDDEOAMEKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MGKLKPAPDAB != FAGMGGJEEDO.MGKLKPAPDAB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MGKLKPAPDAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGKLKPAPDAB);
		}
		return num;
	}

	public override long GetID()
	{
		return MGKLKPAPDAB;
	}

	[DebuggerNonUserCode]
	public KDDEOAMEKBJ(KDDEOAMEKBJ FAGMGGJEEDO)
		: this()
	{
		NDENKBKHNPD = FAGMGGJEEDO.NDENKBKHNPD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDDEOAMEKBJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MGKLKPAPDAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MGKLKPAPDAB);
		}
	}

	[DebuggerNonUserCode]
	public KDDEOAMEKBJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MGKLKPAPDAB != 0)
		{
			num ^= MGKLKPAPDAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				MGKLKPAPDAB = NJLELAOLJLP.ReadUInt32();
			}
		}
	}

	[DebuggerNonUserCode]
	public KDDEOAMEKBJ Clone()
	{
		return new KDDEOAMEKBJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDDEOAMEKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && FAGMGGJEEDO.MGKLKPAPDAB != 0)
		{
			MGKLKPAPDAB = FAGMGGJEEDO.MGKLKPAPDAB;
		}
	}
}
