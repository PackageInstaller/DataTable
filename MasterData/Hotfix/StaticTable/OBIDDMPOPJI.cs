using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OBIDDMPOPJI : FNJFJGIKAEC, IMessage<OBIDDMPOPJI>, IMessage, IEquatable<OBIDDMPOPJI>, IDeepCloneable<OBIDDMPOPJI>
{
	private static readonly MessageParser<OBIDDMPOPJI> MMNJJHHIGGP = new MessageParser<OBIDDMPOPJI>(() => new OBIDDMPOPJI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BCCKKCNKLEJ = 2;

	private uint ELANHFBIFIC;

	[DebuggerNonUserCode]
	public static MessageParser<OBIDDMPOPJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UltraskillCamReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IOJCKLJKELE
	{
		get
		{
			return ELANHFBIFIC;
		}
		set
		{
			ELANHFBIFIC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OAOEAPIODIL => IOJCKLJKELE;

	[DebuggerNonUserCode]
	public bool Equals(OBIDDMPOPJI FAGMGGJEEDO)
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
		if (IOJCKLJKELE != FAGMGGJEEDO.IOJCKLJKELE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IOJCKLJKELE != 0)
		{
			num ^= IOJCKLJKELE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OBIDDMPOPJI()
	{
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
		if (IOJCKLJKELE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IOJCKLJKELE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBIDDMPOPJI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBIDDMPOPJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IOJCKLJKELE != 0)
			{
				IOJCKLJKELE = FAGMGGJEEDO.IOJCKLJKELE;
			}
		}
	}

	[DebuggerNonUserCode]
	public OBIDDMPOPJI(OBIDDMPOPJI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ELANHFBIFIC = FAGMGGJEEDO.ELANHFBIFIC;
	}

	[DebuggerNonUserCode]
	public OBIDDMPOPJI Clone()
	{
		return new OBIDDMPOPJI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IOJCKLJKELE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOJCKLJKELE);
		}
		return num;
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
				IOJCKLJKELE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
