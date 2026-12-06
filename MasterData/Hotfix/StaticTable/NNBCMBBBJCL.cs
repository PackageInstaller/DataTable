using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NNBCMBBBJCL : FNJFJGIKAEC, IMessage<NNBCMBBBJCL>, IMessage, IEquatable<NNBCMBBBJCL>, IDeepCloneable<NNBCMBBBJCL>
{
	private static readonly MessageParser<NNBCMBBBJCL> MMNJJHHIGGP = new MessageParser<NNBCMBBBJCL>(() => new NNBCMBBBJCL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DLJPHHIFAEM = 2;

	private uint CGDKPIPLKMF;

	public const int JILAMJJFONM = 3;

	private uint LKMDIOMGEMA;

	[DebuggerNonUserCode]
	public static MessageParser<NNBCMBBBJCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapNodeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GLEMAGHGMHC
	{
		get
		{
			return LKMDIOMGEMA;
		}
		set
		{
			LKMDIOMGEMA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MEOBLINMHAE => IHAAMANEKNM;

	public uint DGBHCOFOHBG => GLEMAGHGMHC;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (GLEMAGHGMHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLEMAGHGMHC);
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
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (GLEMAGHGMHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GLEMAGHGMHC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNBCMBBBJCL);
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
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GLEMAGHGMHC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NNBCMBBBJCL(NNBCMBBBJCL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		LKMDIOMGEMA = FAGMGGJEEDO.LKMDIOMGEMA;
	}

	[DebuggerNonUserCode]
	public NNBCMBBBJCL Clone()
	{
		return new NNBCMBBBJCL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNBCMBBBJCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IHAAMANEKNM != 0)
			{
				IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
			}
			if (FAGMGGJEEDO.GLEMAGHGMHC != 0)
			{
				GLEMAGHGMHC = FAGMGGJEEDO.GLEMAGHGMHC;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NNBCMBBBJCL()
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
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (GLEMAGHGMHC != 0)
		{
			num ^= GLEMAGHGMHC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(NNBCMBBBJCL FAGMGGJEEDO)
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
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (GLEMAGHGMHC != FAGMGGJEEDO.GLEMAGHGMHC)
		{
			return false;
		}
		return true;
	}
}
