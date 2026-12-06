using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IJLHNFNNGMB : FNJFJGIKAEC, IMessage<IJLHNFNNGMB>, IMessage, IEquatable<IJLHNFNNGMB>, IDeepCloneable<IJLHNFNNGMB>
{
	private static readonly MessageParser<IJLHNFNNGMB> MMNJJHHIGGP = new MessageParser<IJLHNFNNGMB>(() => new IJLHNFNNGMB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EOODLDEPLMK = 2;

	private string ABCKLMOEEPL = "";

	[DebuggerNonUserCode]
	public static MessageParser<IJLHNFNNGMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameDoodlejumpEnvironmentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string KMDKGMHFBNP
	{
		get
		{
			return ABCKLMOEEPL;
		}
		set
		{
			ABCKLMOEEPL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OBKNFFKCEMF => KMDKGMHFBNP;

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
				KMDKGMHFBNP = NJLELAOLJLP.ReadString();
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
		if (KMDKGMHFBNP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMDKGMHFBNP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IJLHNFNNGMB FAGMGGJEEDO)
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
		if (KMDKGMHFBNP != FAGMGGJEEDO.KMDKGMHFBNP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IJLHNFNNGMB(IJLHNFNNGMB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABCKLMOEEPL = FAGMGGJEEDO.ABCKLMOEEPL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KMDKGMHFBNP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KMDKGMHFBNP);
		}
	}

	[DebuggerNonUserCode]
	public IJLHNFNNGMB()
	{
	}

	[DebuggerNonUserCode]
	public IJLHNFNNGMB Clone()
	{
		return new IJLHNFNNGMB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KMDKGMHFBNP.Length != 0)
		{
			num ^= KMDKGMHFBNP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJLHNFNNGMB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJLHNFNNGMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KMDKGMHFBNP.Length != 0)
			{
				KMDKGMHFBNP = FAGMGGJEEDO.KMDKGMHFBNP;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
