using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KBEGBLOHJBI : FNJFJGIKAEC, IMessage<KBEGBLOHJBI>, IMessage, IEquatable<KBEGBLOHJBI>, IDeepCloneable<KBEGBLOHJBI>
{
	private static readonly MessageParser<KBEGBLOHJBI> MMNJJHHIGGP = new MessageParser<KBEGBLOHJBI>(() => new KBEGBLOHJBI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IEJNGCODMAF = 2;

	private uint MJLAEOOKDIO;

	[DebuggerNonUserCode]
	public static MessageParser<KBEGBLOHJBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougePointSellReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KOCCBBHIAEB
	{
		get
		{
			return MJLAEOOKDIO;
		}
		set
		{
			MJLAEOOKDIO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ODJFMEBCBCH => KOCCBBHIAEB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KOCCBBHIAEB != 0)
		{
			num ^= KOCCBBHIAEB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBEGBLOHJBI);
	}

	[DebuggerNonUserCode]
	public KBEGBLOHJBI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KOCCBBHIAEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOCCBBHIAEB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KBEGBLOHJBI Clone()
	{
		return new KBEGBLOHJBI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KBEGBLOHJBI(KBEGBLOHJBI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLAEOOKDIO = FAGMGGJEEDO.MJLAEOOKDIO;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBEGBLOHJBI FAGMGGJEEDO)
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
		if (KOCCBBHIAEB != FAGMGGJEEDO.KOCCBBHIAEB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KOCCBBHIAEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KOCCBBHIAEB);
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
				KOCCBBHIAEB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBEGBLOHJBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KOCCBBHIAEB != 0)
			{
				KOCCBBHIAEB = FAGMGGJEEDO.KOCCBBHIAEB;
			}
		}
	}
}
