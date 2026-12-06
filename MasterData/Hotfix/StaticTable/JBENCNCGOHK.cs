using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JBENCNCGOHK : FNJFJGIKAEC, IMessage<JBENCNCGOHK>, IMessage, IEquatable<JBENCNCGOHK>, IDeepCloneable<JBENCNCGOHK>
{
	private static readonly MessageParser<JBENCNCGOHK> MMNJJHHIGGP = new MessageParser<JBENCNCGOHK>(() => new JBENCNCGOHK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MGONKIPMONL = 2;

	private uint LBKLLDPJCJM;

	public const int BNNAKNNPOHF = 3;

	private uint CBOCKMLKGNN;

	[DebuggerNonUserCode]
	public static MessageParser<JBENCNCGOHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleBuffPerformShaderReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KLHJMNLMHAL
	{
		get
		{
			return LBKLLDPJCJM;
		}
		set
		{
			LBKLLDPJCJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JGLLKKFDLGN
	{
		get
		{
			return CBOCKMLKGNN;
		}
		set
		{
			CBOCKMLKGNN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AMMGMGDJMOH => KLHJMNLMHAL;

	public uint KJDFMCPNDJE => JGLLKKFDLGN;

	[DebuggerNonUserCode]
	public void MergeFrom(JBENCNCGOHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KLHJMNLMHAL != 0)
			{
				KLHJMNLMHAL = FAGMGGJEEDO.KLHJMNLMHAL;
			}
			if (FAGMGGJEEDO.JGLLKKFDLGN != 0)
			{
				JGLLKKFDLGN = FAGMGGJEEDO.JGLLKKFDLGN;
			}
		}
	}

	[DebuggerNonUserCode]
	public JBENCNCGOHK()
	{
	}

	[DebuggerNonUserCode]
	public JBENCNCGOHK(JBENCNCGOHK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LBKLLDPJCJM = FAGMGGJEEDO.LBKLLDPJCJM;
		CBOCKMLKGNN = FAGMGGJEEDO.CBOCKMLKGNN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JBENCNCGOHK FAGMGGJEEDO)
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
		if (KLHJMNLMHAL != FAGMGGJEEDO.KLHJMNLMHAL)
		{
			return false;
		}
		if (JGLLKKFDLGN != FAGMGGJEEDO.JGLLKKFDLGN)
		{
			return false;
		}
		return true;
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
				KLHJMNLMHAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JGLLKKFDLGN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JBENCNCGOHK Clone()
	{
		return new JBENCNCGOHK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBENCNCGOHK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KLHJMNLMHAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KLHJMNLMHAL);
		}
		if (JGLLKKFDLGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JGLLKKFDLGN);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KLHJMNLMHAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLHJMNLMHAL);
		}
		if (JGLLKKFDLGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGLLKKFDLGN);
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
		if (KLHJMNLMHAL != 0)
		{
			num ^= KLHJMNLMHAL.GetHashCode();
		}
		if (JGLLKKFDLGN != 0)
		{
			num ^= JGLLKKFDLGN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
