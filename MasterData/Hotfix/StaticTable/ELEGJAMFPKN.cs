using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ELEGJAMFPKN : FNJFJGIKAEC, IMessage<ELEGJAMFPKN>, IMessage, IEquatable<ELEGJAMFPKN>, IDeepCloneable<ELEGJAMFPKN>
{
	private static readonly MessageParser<ELEGJAMFPKN> MMNJJHHIGGP = new MessageParser<ELEGJAMFPKN>(() => new ELEGJAMFPKN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ECKECIBJHCI = 2;

	private long BJDMHGMOCKL;

	[DebuggerNonUserCode]
	public static MessageParser<ELEGJAMFPKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreFirstBuyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public long LMPKNNDBFFF => FJGEBJEBPJG;

	[DebuggerNonUserCode]
	public bool Equals(ELEGJAMFPKN FAGMGGJEEDO)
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
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELEGJAMFPKN);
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
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ELEGJAMFPKN Clone()
	{
		return new ELEGJAMFPKN(this);
	}

	[DebuggerNonUserCode]
	public ELEGJAMFPKN()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FJGEBJEBPJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(FJGEBJEBPJG);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELEGJAMFPKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0L)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
		}
	}

	[DebuggerNonUserCode]
	public ELEGJAMFPKN(ELEGJAMFPKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FJGEBJEBPJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FJGEBJEBPJG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FJGEBJEBPJG != 0L)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		return num;
	}
}
