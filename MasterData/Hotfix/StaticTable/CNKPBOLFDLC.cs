using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNKPBOLFDLC : FNJFJGIKAEC, IMessage<CNKPBOLFDLC>, IMessage, IEquatable<CNKPBOLFDLC>, IDeepCloneable<CNKPBOLFDLC>
{
	private static readonly MessageParser<CNKPBOLFDLC> MMNJJHHIGGP = new MessageParser<CNKPBOLFDLC>(() => new CNKPBOLFDLC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BEHPBBFNDMO = 2;

	private uint LKELOPHJIEH;

	[DebuggerNonUserCode]
	public static MessageParser<CNKPBOLFDLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothesGradeGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MFEDIPDEJIO => GEHDGIPELJC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CNKPBOLFDLC FAGMGGJEEDO)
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
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNKPBOLFDLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNKPBOLFDLC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNKPBOLFDLC(CNKPBOLFDLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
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
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CNKPBOLFDLC Clone()
	{
		return new CNKPBOLFDLC(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CNKPBOLFDLC()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		return num;
	}
}
