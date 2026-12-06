using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DMJNHIBCJJB : FNJFJGIKAEC, IMessage<DMJNHIBCJJB>, IMessage, IEquatable<DMJNHIBCJJB>, IDeepCloneable<DMJNHIBCJJB>
{
	private static readonly MessageParser<DMJNHIBCJJB> MMNJJHHIGGP = new MessageParser<DMJNHIBCJJB>(() => new DMJNHIBCJJB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FMBJPHGNEKD = 2;

	private string CNCAENIAKJI = "";

	[DebuggerNonUserCode]
	public static MessageParser<DMJNHIBCJJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DeviceTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ABNMNMJIBJI
	{
		get
		{
			return CNCAENIAKJI;
		}
		set
		{
			CNCAENIAKJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PPJKOAGJMNO => ABNMNMJIBJI;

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
		if (ABNMNMJIBJI.Length != 0)
		{
			num ^= ABNMNMJIBJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DMJNHIBCJJB Clone()
	{
		return new DMJNHIBCJJB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ABNMNMJIBJI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ABNMNMJIBJI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMJNHIBCJJB);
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
				ABNMNMJIBJI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DMJNHIBCJJB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DMJNHIBCJJB FAGMGGJEEDO)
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
		if (ABNMNMJIBJI != FAGMGGJEEDO.ABNMNMJIBJI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DMJNHIBCJJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ABNMNMJIBJI.Length != 0)
			{
				ABNMNMJIBJI = FAGMGGJEEDO.ABNMNMJIBJI;
			}
		}
	}

	[DebuggerNonUserCode]
	public DMJNHIBCJJB(DMJNHIBCJJB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CNCAENIAKJI = FAGMGGJEEDO.CNCAENIAKJI;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ABNMNMJIBJI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ABNMNMJIBJI);
		}
	}
}
