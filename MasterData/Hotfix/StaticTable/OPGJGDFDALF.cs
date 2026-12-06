using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OPGJGDFDALF : FNJFJGIKAEC, IMessage<OPGJGDFDALF>, IMessage, IEquatable<OPGJGDFDALF>, IDeepCloneable<OPGJGDFDALF>
{
	private static readonly MessageParser<OPGJGDFDALF> MMNJJHHIGGP = new MessageParser<OPGJGDFDALF>(() => new OPGJGDFDALF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GJMNPOJADIM = 2;

	private uint GMDHFOCLAMB;

	public const int IEJNGCODMAF = 3;

	private uint MJLAEOOKDIO;

	[DebuggerNonUserCode]
	public static MessageParser<OPGJGDFDALF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipPriceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DCHKNKLFPOG
	{
		get
		{
			return GMDHFOCLAMB;
		}
		set
		{
			GMDHFOCLAMB = value;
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

	public uint BNIACJPOGBM => DCHKNKLFPOG;

	public uint ODJFMEBCBCH => KOCCBBHIAEB;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DCHKNKLFPOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCHKNKLFPOG);
		}
		if (KOCCBBHIAEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOCCBBHIAEB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OPGJGDFDALF FAGMGGJEEDO)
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
		if (DCHKNKLFPOG != FAGMGGJEEDO.DCHKNKLFPOG)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPGJGDFDALF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OPGJGDFDALF(OPGJGDFDALF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GMDHFOCLAMB = FAGMGGJEEDO.GMDHFOCLAMB;
		MJLAEOOKDIO = FAGMGGJEEDO.MJLAEOOKDIO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DCHKNKLFPOG != 0)
		{
			num ^= DCHKNKLFPOG.GetHashCode();
		}
		if (KOCCBBHIAEB != 0)
		{
			num ^= KOCCBBHIAEB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OPGJGDFDALF()
	{
	}

	[DebuggerNonUserCode]
	public OPGJGDFDALF Clone()
	{
		return new OPGJGDFDALF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DCHKNKLFPOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DCHKNKLFPOG);
		}
		if (KOCCBBHIAEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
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
				DCHKNKLFPOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KOCCBBHIAEB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPGJGDFDALF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DCHKNKLFPOG != 0)
			{
				DCHKNKLFPOG = FAGMGGJEEDO.DCHKNKLFPOG;
			}
			if (FAGMGGJEEDO.KOCCBBHIAEB != 0)
			{
				KOCCBBHIAEB = FAGMGGJEEDO.KOCCBBHIAEB;
			}
		}
	}
}
