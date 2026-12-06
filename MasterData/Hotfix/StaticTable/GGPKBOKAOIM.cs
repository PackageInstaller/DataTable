using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGPKBOKAOIM : FNJFJGIKAEC, IMessage<GGPKBOKAOIM>, IMessage, IEquatable<GGPKBOKAOIM>, IDeepCloneable<GGPKBOKAOIM>
{
	private static readonly MessageParser<GGPKBOKAOIM> MMNJJHHIGGP = new MessageParser<GGPKBOKAOIM>(() => new GGPKBOKAOIM());

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int FGHBIEJGPAL = 2;

	private string PNAEENDMOFE = "";

	[DebuggerNonUserCode]
	public static MessageParser<GGPKBOKAOIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableEsesReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long BJHIGAPDGBP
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
	public string NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public long IHCHOJFOAAJ
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
			{
				throw new ArithmeticException();
			}
			/*Error near IL_0003: Unknown opcode: 0xF8*/;
		}
	}

	public string FCMKJABEDAA => NGKDJOAJPGD;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGKDJOAJPGD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GGPKBOKAOIM FAGMGGJEEDO)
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
		if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
		{
			throw new ArithmeticException();
		}
		/*Error near IL_0003: Unknown opcode: 0xF8*/;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				NGKDJOAJPGD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGPKBOKAOIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NGKDJOAJPGD.Length != 0)
			{
				NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GGPKBOKAOIM Clone()
	{
		return new GGPKBOKAOIM(this);
	}

	[DebuggerNonUserCode]
	public GGPKBOKAOIM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGPKBOKAOIM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NGKDJOAJPGD);
		}
	}

	[DebuggerNonUserCode]
	public GGPKBOKAOIM(GGPKBOKAOIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
	}
}
