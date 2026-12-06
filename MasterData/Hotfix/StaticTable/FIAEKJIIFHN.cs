using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FIAEKJIIFHN : FNJFJGIKAEC, IMessage<FIAEKJIIFHN>, IMessage, IEquatable<FIAEKJIIFHN>, IDeepCloneable<FIAEKJIIFHN>
{
	private static readonly MessageParser<FIAEKJIIFHN> MMNJJHHIGGP = new MessageParser<FIAEKJIIFHN>(() => new FIAEKJIIFHN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int APHJHACKONB = 2;

	private uint EOFADJNHPGF;

	[DebuggerNonUserCode]
	public static MessageParser<FIAEKJIIFHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemyBulletConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CAOKDEILAED
	{
		get
		{
			return EOFADJNHPGF;
		}
		set
		{
			EOFADJNHPGF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LKOOGOFPMLL => CAOKDEILAED;

	[DebuggerNonUserCode]
	public FIAEKJIIFHN(FIAEKJIIFHN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EOFADJNHPGF = FAGMGGJEEDO.EOFADJNHPGF;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CAOKDEILAED != 0)
		{
			num ^= CAOKDEILAED.GetHashCode();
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
		if (CAOKDEILAED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CAOKDEILAED);
		}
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
				CAOKDEILAED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIAEKJIIFHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CAOKDEILAED != 0)
			{
				CAOKDEILAED = FAGMGGJEEDO.CAOKDEILAED;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FIAEKJIIFHN FAGMGGJEEDO)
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
		if (CAOKDEILAED != FAGMGGJEEDO.CAOKDEILAED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FIAEKJIIFHN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FIAEKJIIFHN Clone()
	{
		return new FIAEKJIIFHN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIAEKJIIFHN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CAOKDEILAED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAOKDEILAED);
		}
		return num;
	}
}
