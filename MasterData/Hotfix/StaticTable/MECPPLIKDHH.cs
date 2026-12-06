using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MECPPLIKDHH : FNJFJGIKAEC, IMessage<MECPPLIKDHH>, IMessage, IEquatable<MECPPLIKDHH>, IDeepCloneable<MECPPLIKDHH>
{
	private static readonly MessageParser<MECPPLIKDHH> MMNJJHHIGGP = new MessageParser<MECPPLIKDHH>(() => new MECPPLIKDHH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFCIBEKBNJF = 2;

	private uint CEDELCKLLJA;

	public const int FOPFAKGPHEC = 3;

	private uint OMOCOONMKAP;

	[DebuggerNonUserCode]
	public static MessageParser<MECPPLIKDHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttributeInitConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BAFKBOOAABP
	{
		get
		{
			return CEDELCKLLJA;
		}
		set
		{
			CEDELCKLLJA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPHMIJOFODF
	{
		get
		{
			return OMOCOONMKAP;
		}
		set
		{
			OMOCOONMKAP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJCDBMOOGCF => BAFKBOOAABP;

	public uint PLPAAOHOKCD => CPHMIJOFODF;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BAFKBOOAABP != 0)
		{
			num ^= BAFKBOOAABP.GetHashCode();
		}
		if (CPHMIJOFODF != 0)
		{
			num ^= CPHMIJOFODF.GetHashCode();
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
				BAFKBOOAABP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CPHMIJOFODF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BAFKBOOAABP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAFKBOOAABP);
		}
		if (CPHMIJOFODF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CPHMIJOFODF);
		}
	}

	[DebuggerNonUserCode]
	public MECPPLIKDHH Clone()
	{
		return new MECPPLIKDHH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MECPPLIKDHH FAGMGGJEEDO)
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
		if (BAFKBOOAABP != FAGMGGJEEDO.BAFKBOOAABP)
		{
			return false;
		}
		if (CPHMIJOFODF != FAGMGGJEEDO.CPHMIJOFODF)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MECPPLIKDHH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BAFKBOOAABP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAFKBOOAABP);
		}
		if (CPHMIJOFODF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPHMIJOFODF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MECPPLIKDHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BAFKBOOAABP != 0)
			{
				BAFKBOOAABP = FAGMGGJEEDO.BAFKBOOAABP;
			}
			if (FAGMGGJEEDO.CPHMIJOFODF != 0)
			{
				CPHMIJOFODF = FAGMGGJEEDO.CPHMIJOFODF;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MECPPLIKDHH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MECPPLIKDHH(MECPPLIKDHH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CEDELCKLLJA = FAGMGGJEEDO.CEDELCKLLJA;
		OMOCOONMKAP = FAGMGGJEEDO.OMOCOONMKAP;
	}
}
