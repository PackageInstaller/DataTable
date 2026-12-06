using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGAGJIHHGCM : FNJFJGIKAEC, IMessage<PGAGJIHHGCM>, IMessage, IEquatable<PGAGJIHHGCM>, IDeepCloneable<PGAGJIHHGCM>
{
	private static readonly MessageParser<PGAGJIHHGCM> MMNJJHHIGGP = new MessageParser<PGAGJIHHGCM>(() => new PGAGJIHHGCM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HGGGOHCANCF = 2;

	private uint KMJENMFPABO;

	[DebuggerNonUserCode]
	public static MessageParser<PGAGJIHHGCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterHeroModeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HJIPGJONPLG
	{
		get
		{
			return KMJENMFPABO;
		}
		set
		{
			KMJENMFPABO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJFJOPHNDBB => HJIPGJONPLG;

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				HJIPGJONPLG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PGAGJIHHGCM Clone()
	{
		return new PGAGJIHHGCM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGAGJIHHGCM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HJIPGJONPLG != 0)
		{
			num ^= HJIPGJONPLG.GetHashCode();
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
		if (HJIPGJONPLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HJIPGJONPLG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGAGJIHHGCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HJIPGJONPLG != 0)
			{
				HJIPGJONPLG = FAGMGGJEEDO.HJIPGJONPLG;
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
		if (HJIPGJONPLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJIPGJONPLG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PGAGJIHHGCM()
	{
	}

	[DebuggerNonUserCode]
	public PGAGJIHHGCM(PGAGJIHHGCM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KMJENMFPABO = FAGMGGJEEDO.KMJENMFPABO;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGAGJIHHGCM FAGMGGJEEDO)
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
		if (HJIPGJONPLG != FAGMGGJEEDO.HJIPGJONPLG)
		{
			return false;
		}
		return true;
	}
}
