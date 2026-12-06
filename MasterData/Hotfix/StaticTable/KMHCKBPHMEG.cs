using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KMHCKBPHMEG : FNJFJGIKAEC, IMessage<KMHCKBPHMEG>, IMessage, IEquatable<KMHCKBPHMEG>, IDeepCloneable<KMHCKBPHMEG>
{
	private static readonly MessageParser<KMHCKBPHMEG> MMNJJHHIGGP = new MessageParser<KMHCKBPHMEG>(() => new KMHCKBPHMEG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OBJLMNBECGN = 2;

	private uint IICPOFBIDIN;

	public const int KJMJLJHOEHM = 3;

	private string AOMECJPDKNC = "";

	[DebuggerNonUserCode]
	public static MessageParser<KMHCKBPHMEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzGlobalEventConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IEHJMJLDENJ
	{
		get
		{
			return IICPOFBIDIN;
		}
		set
		{
			IICPOFBIDIN = value;
		}
	}

	[DebuggerNonUserCode]
	public string KCKBJPOAEDD
	{
		get
		{
			return AOMECJPDKNC;
		}
		set
		{
			AOMECJPDKNC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OFNGEEIAEOB => IEHJMJLDENJ;

	public string CNMMDMNGMHM => KCKBJPOAEDD;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KMHCKBPHMEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IEHJMJLDENJ != 0)
			{
				IEHJMJLDENJ = FAGMGGJEEDO.IEHJMJLDENJ;
			}
			if (FAGMGGJEEDO.KCKBJPOAEDD.Length != 0)
			{
				KCKBJPOAEDD = FAGMGGJEEDO.KCKBJPOAEDD;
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
		if (IEHJMJLDENJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHJMJLDENJ);
		}
		if (KCKBJPOAEDD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KCKBJPOAEDD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMHCKBPHMEG);
	}

	[DebuggerNonUserCode]
	public KMHCKBPHMEG(KMHCKBPHMEG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IICPOFBIDIN = FAGMGGJEEDO.IICPOFBIDIN;
		AOMECJPDKNC = FAGMGGJEEDO.AOMECJPDKNC;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IEHJMJLDENJ != 0)
		{
			num ^= IEHJMJLDENJ.GetHashCode();
		}
		if (KCKBJPOAEDD.Length != 0)
		{
			num ^= KCKBJPOAEDD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KMHCKBPHMEG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IEHJMJLDENJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEHJMJLDENJ);
		}
		if (KCKBJPOAEDD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KCKBJPOAEDD);
		}
	}

	[DebuggerNonUserCode]
	public KMHCKBPHMEG Clone()
	{
		return new KMHCKBPHMEG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KMHCKBPHMEG FAGMGGJEEDO)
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
		if (IEHJMJLDENJ != FAGMGGJEEDO.IEHJMJLDENJ)
		{
			return false;
		}
		if (KCKBJPOAEDD != FAGMGGJEEDO.KCKBJPOAEDD)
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
				IEHJMJLDENJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				KCKBJPOAEDD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
