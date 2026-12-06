using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FLMDKNMIMOJ : FNJFJGIKAEC, IMessage<FLMDKNMIMOJ>, IMessage, IEquatable<FLMDKNMIMOJ>, IDeepCloneable<FLMDKNMIMOJ>
{
	private static readonly MessageParser<FLMDKNMIMOJ> MMNJJHHIGGP = new MessageParser<FLMDKNMIMOJ>(() => new FLMDKNMIMOJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFIPKMKONBH = 2;

	private int KGGNNFFALKG;

	public const int OPFBPFDNJAG = 3;

	private int IBCCJCPOCKO;

	[DebuggerNonUserCode]
	public static MessageParser<FLMDKNMIMOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GridExtraReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MLLKKECPOHN
	{
		get
		{
			return KGGNNFFALKG;
		}
		set
		{
			KGGNNFFALKG = value;
		}
	}

	[DebuggerNonUserCode]
	public int PPAPLBIBIGC
	{
		get
		{
			return IBCCJCPOCKO;
		}
		set
		{
			IBCCJCPOCKO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int LAKKCOHCNGJ => MLLKKECPOHN;

	public int LBFNEFNGFGD => PPAPLBIBIGC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLMDKNMIMOJ);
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
				MLLKKECPOHN = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				PPAPLBIBIGC = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FLMDKNMIMOJ Clone()
	{
		return new FLMDKNMIMOJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MLLKKECPOHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MLLKKECPOHN);
		}
		if (PPAPLBIBIGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PPAPLBIBIGC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FLMDKNMIMOJ(FLMDKNMIMOJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KGGNNFFALKG = FAGMGGJEEDO.KGGNNFFALKG;
		IBCCJCPOCKO = FAGMGGJEEDO.IBCCJCPOCKO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MLLKKECPOHN != 0)
		{
			num ^= MLLKKECPOHN.GetHashCode();
		}
		if (PPAPLBIBIGC != 0)
		{
			num ^= PPAPLBIBIGC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MLLKKECPOHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MLLKKECPOHN);
		}
		if (PPAPLBIBIGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PPAPLBIBIGC);
		}
	}

	[DebuggerNonUserCode]
	public FLMDKNMIMOJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FLMDKNMIMOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MLLKKECPOHN != 0)
			{
				MLLKKECPOHN = FAGMGGJEEDO.MLLKKECPOHN;
			}
			if (FAGMGGJEEDO.PPAPLBIBIGC != 0)
			{
				PPAPLBIBIGC = FAGMGGJEEDO.PPAPLBIBIGC;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FLMDKNMIMOJ FAGMGGJEEDO)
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
		if (MLLKKECPOHN != FAGMGGJEEDO.MLLKKECPOHN)
		{
			return false;
		}
		if (PPAPLBIBIGC != FAGMGGJEEDO.PPAPLBIBIGC)
		{
			return false;
		}
		return true;
	}
}
