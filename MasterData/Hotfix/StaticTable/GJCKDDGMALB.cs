using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJCKDDGMALB : FNJFJGIKAEC, IMessage<GJCKDDGMALB>, IMessage, IEquatable<GJCKDDGMALB>, IDeepCloneable<GJCKDDGMALB>
{
	private static readonly MessageParser<GJCKDDGMALB> MMNJJHHIGGP = new MessageParser<GJCKDDGMALB>(() => new GJCKDDGMALB());

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int DFPOHCEMPHL = 2;

	private uint IKKOELLJELJ;

	[DebuggerNonUserCode]
	public static MessageParser<GJCKDDGMALB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaIdReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	public uint FGLOBCFHEAG => CNOHJEEMEFI;

	public uint KAPIMGHLKFL => PPENAMBEDPK;

	[DebuggerNonUserCode]
	public void MergeFrom(GJCKDDGMALB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
			{
				CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
			}
			if (FAGMGGJEEDO.PPENAMBEDPK != 0)
			{
				PPENAMBEDPK = FAGMGGJEEDO.PPENAMBEDPK;
			}
		}
	}

	[DebuggerNonUserCode]
	public GJCKDDGMALB()
	{
	}

	public override long GetID()
	{
		return CNOHJEEMEFI;
	}

	[DebuggerNonUserCode]
	public bool Equals(GJCKDDGMALB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (PPENAMBEDPK != FAGMGGJEEDO.PPENAMBEDPK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (PPENAMBEDPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPENAMBEDPK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (PPENAMBEDPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPENAMBEDPK);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (PPENAMBEDPK != 0)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJCKDDGMALB);
	}

	[DebuggerNonUserCode]
	public GJCKDDGMALB(GJCKDDGMALB FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		IKKOELLJELJ = FAGMGGJEEDO.IKKOELLJELJ;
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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPENAMBEDPK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GJCKDDGMALB Clone()
	{
		return new GJCKDDGMALB(this);
	}
}
