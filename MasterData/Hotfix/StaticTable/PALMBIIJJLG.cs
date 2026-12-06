using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PALMBIIJJLG : FNJFJGIKAEC, IMessage<PALMBIIJJLG>, IMessage, IEquatable<PALMBIIJJLG>, IDeepCloneable<PALMBIIJJLG>
{
	private static readonly MessageParser<PALMBIIJJLG> MMNJJHHIGGP = new MessageParser<PALMBIIJJLG>(() => new PALMBIIJJLG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NGGKNKKODBK = 2;

	private int CINEKGPCEKP;

	[DebuggerNonUserCode]
	public static MessageParser<PALMBIIJJLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneCarStateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BINMEFIDLCE
	{
		get
		{
			return CINEKGPCEKP;
		}
		set
		{
			CINEKGPCEKP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int PKIBJDGJMAM => BINMEFIDLCE;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BINMEFIDLCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(BINMEFIDLCE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PALMBIIJJLG);
	}

	[DebuggerNonUserCode]
	public PALMBIIJJLG()
	{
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
		if (BINMEFIDLCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BINMEFIDLCE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PALMBIIJJLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BINMEFIDLCE != 0)
			{
				BINMEFIDLCE = FAGMGGJEEDO.BINMEFIDLCE;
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
		if (BINMEFIDLCE != 0)
		{
			num ^= BINMEFIDLCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PALMBIIJJLG FAGMGGJEEDO)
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
		if (BINMEFIDLCE != FAGMGGJEEDO.BINMEFIDLCE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PALMBIIJJLG(PALMBIIJJLG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CINEKGPCEKP = FAGMGGJEEDO.CINEKGPCEKP;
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
				BINMEFIDLCE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PALMBIIJJLG Clone()
	{
		return new PALMBIIJJLG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
