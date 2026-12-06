using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LJBEOFKBICE : FNJFJGIKAEC, IMessage<LJBEOFKBICE>, IMessage, IEquatable<LJBEOFKBICE>, IDeepCloneable<LJBEOFKBICE>
{
	private static readonly MessageParser<LJBEOFKBICE> MMNJJHHIGGP = new MessageParser<LJBEOFKBICE>(() => new LJBEOFKBICE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HIKHBDAEHBC = 2;

	private string EEMFJGEEEHA = "";

	[DebuggerNonUserCode]
	public static MessageParser<LJBEOFKBICE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CodehintReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EIMFKKINHMG
	{
		get
		{
			return EEMFJGEEEHA;
		}
		set
		{
			EEMFJGEEEHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NHIJNFCHPLL => EIMFKKINHMG;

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
			case 18u:
				EIMFKKINHMG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EIMFKKINHMG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIMFKKINHMG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LJBEOFKBICE(LJBEOFKBICE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EEMFJGEEEHA = FAGMGGJEEDO.EEMFJGEEEHA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJBEOFKBICE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EIMFKKINHMG.Length != 0)
			{
				EIMFKKINHMG = FAGMGGJEEDO.EIMFKKINHMG;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LJBEOFKBICE()
	{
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
		if (EIMFKKINHMG.Length != 0)
		{
			num ^= EIMFKKINHMG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LJBEOFKBICE FAGMGGJEEDO)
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
		if (EIMFKKINHMG != FAGMGGJEEDO.EIMFKKINHMG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LJBEOFKBICE Clone()
	{
		return new LJBEOFKBICE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EIMFKKINHMG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(EIMFKKINHMG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJBEOFKBICE);
	}
}
