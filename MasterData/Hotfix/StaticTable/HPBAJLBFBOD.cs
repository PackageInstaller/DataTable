using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HPBAJLBFBOD : FNJFJGIKAEC, IMessage<HPBAJLBFBOD>, IMessage, IEquatable<HPBAJLBFBOD>, IDeepCloneable<HPBAJLBFBOD>
{
	private static readonly MessageParser<HPBAJLBFBOD> MMNJJHHIGGP = new MessageParser<HPBAJLBFBOD>(() => new HPBAJLBFBOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PMDDIJBGOJL = 2;

	private string AOELGJCDNMC = "";

	public const int KIAPJHBEJGH = 3;

	private string GAFGLMBAMDF = "";

	[DebuggerNonUserCode]
	public static MessageParser<HPBAJLBFBOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => VideoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OHOIEICOENB
	{
		get
		{
			return AOELGJCDNMC;
		}
		set
		{
			AOELGJCDNMC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OOEEBGNFDPJ
	{
		get
		{
			return GAFGLMBAMDF;
		}
		set
		{
			GAFGLMBAMDF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HOOOJLHKPMF => OHOIEICOENB;

	public string IFIPJFJJMCI => OOEEBGNFDPJ;

	[DebuggerNonUserCode]
	public HPBAJLBFBOD(HPBAJLBFBOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AOELGJCDNMC = FAGMGGJEEDO.AOELGJCDNMC;
		GAFGLMBAMDF = FAGMGGJEEDO.GAFGLMBAMDF;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OHOIEICOENB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OHOIEICOENB);
		}
		if (OOEEBGNFDPJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOEEBGNFDPJ);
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
		if (OHOIEICOENB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OHOIEICOENB);
		}
		if (OOEEBGNFDPJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OOEEBGNFDPJ);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPBAJLBFBOD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HPBAJLBFBOD FAGMGGJEEDO)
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
		if (OHOIEICOENB != FAGMGGJEEDO.OHOIEICOENB)
		{
			return false;
		}
		if (OOEEBGNFDPJ != FAGMGGJEEDO.OOEEBGNFDPJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPBAJLBFBOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OHOIEICOENB.Length != 0)
			{
				OHOIEICOENB = FAGMGGJEEDO.OHOIEICOENB;
			}
			if (FAGMGGJEEDO.OOEEBGNFDPJ.Length != 0)
			{
				OOEEBGNFDPJ = FAGMGGJEEDO.OOEEBGNFDPJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OHOIEICOENB.Length != 0)
		{
			num ^= OHOIEICOENB.GetHashCode();
		}
		if (OOEEBGNFDPJ.Length != 0)
		{
			num ^= OOEEBGNFDPJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HPBAJLBFBOD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HPBAJLBFBOD Clone()
	{
		return new HPBAJLBFBOD(this);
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
			case 18u:
				OHOIEICOENB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OOEEBGNFDPJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
