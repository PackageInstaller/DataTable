using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NCMLGDECPOE : FNJFJGIKAEC, IMessage<NCMLGDECPOE>, IMessage, IEquatable<NCMLGDECPOE>, IDeepCloneable<NCMLGDECPOE>
{
	private static readonly MessageParser<NCMLGDECPOE> MMNJJHHIGGP = new MessageParser<NCMLGDECPOE>(() => new NCMLGDECPOE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AGMJABOKMPD = 2;

	private uint HPOOBBILFNL;

	[DebuggerNonUserCode]
	public static MessageParser<NCMLGDECPOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjPropertyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FEPEPHPEMFG => BOLNHJPCGLC;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCMLGDECPOE);
	}

	[DebuggerNonUserCode]
	public NCMLGDECPOE(NCMLGDECPOE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
	}

	[DebuggerNonUserCode]
	public bool Equals(NCMLGDECPOE FAGMGGJEEDO)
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
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCMLGDECPOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
			{
				BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
			}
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
		if (BOLNHJPCGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOLNHJPCGLC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NCMLGDECPOE()
	{
	}

	[DebuggerNonUserCode]
	public NCMLGDECPOE Clone()
	{
		return new NCMLGDECPOE(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				BOLNHJPCGLC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOLNHJPCGLC);
		}
	}
}
