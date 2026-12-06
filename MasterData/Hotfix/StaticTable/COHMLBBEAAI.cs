using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class COHMLBBEAAI : FNJFJGIKAEC, IMessage<COHMLBBEAAI>, IMessage, IEquatable<COHMLBBEAAI>, IDeepCloneable<COHMLBBEAAI>
{
	private static readonly MessageParser<COHMLBBEAAI> MMNJJHHIGGP = new MessageParser<COHMLBBEAAI>(() => new COHMLBBEAAI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DACPKBFJEJK = 2;

	private CHFJNEDOHBN BFPKBMJMIMO;

	[DebuggerNonUserCode]
	public static MessageParser<COHMLBBEAAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CycleStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CHFJNEDOHBN JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public CHFJNEDOHBN BHOIKAIOJIH => JOFKANPGNHN;

	[DebuggerNonUserCode]
	public COHMLBBEAAI(COHMLBBEAAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COHMLBBEAAI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JOFKANPGNHN != CHFJNEDOHBN.None)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JOFKANPGNHN != CHFJNEDOHBN.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JOFKANPGNHN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public COHMLBBEAAI Clone()
	{
		return new COHMLBBEAAI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JOFKANPGNHN != CHFJNEDOHBN.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JOFKANPGNHN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COHMLBBEAAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != CHFJNEDOHBN.None)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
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
				BFPKBMJMIMO = (CHFJNEDOHBN)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public COHMLBBEAAI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(COHMLBBEAAI FAGMGGJEEDO)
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
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		return true;
	}
}
