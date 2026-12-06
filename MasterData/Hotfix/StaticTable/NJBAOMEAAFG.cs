using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NJBAOMEAAFG : FNJFJGIKAEC, IMessage<NJBAOMEAAFG>, IMessage, IEquatable<NJBAOMEAAFG>, IDeepCloneable<NJBAOMEAAFG>
{
	private static readonly MessageParser<NJBAOMEAAFG> MMNJJHHIGGP = new MessageParser<NJBAOMEAAFG>(() => new NJBAOMEAAFG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int IAOAKCKDCBK = 3;

	private uint EMFEFJJGEJB;

	public const int OBIJNEEFBCA = 4;

	private uint JOOMKMPGJND;

	[DebuggerNonUserCode]
	public static MessageParser<NJBAOMEAAFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopSpecialRefreshUnlockReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNEPBIPIOGJ
	{
		get
		{
			return EMFEFJJGEJB;
		}
		set
		{
			EMFEFJJGEJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint IHMGLGAKGBP => DNEPBIPIOGJ;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	[DebuggerNonUserCode]
	public NJBAOMEAAFG Clone()
	{
		return new NJBAOMEAAFG(this);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DNEPBIPIOGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJBAOMEAAFG);
	}

	[DebuggerNonUserCode]
	public bool Equals(NJBAOMEAAFG FAGMGGJEEDO)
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
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (DNEPBIPIOGJ != FAGMGGJEEDO.DNEPBIPIOGJ)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (DNEPBIPIOGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNEPBIPIOGJ);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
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
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (DNEPBIPIOGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DNEPBIPIOGJ);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NJBAOMEAAFG(NJBAOMEAAFG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		EMFEFJJGEJB = FAGMGGJEEDO.EMFEFJJGEJB;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
	}

	[DebuggerNonUserCode]
	public NJBAOMEAAFG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (DNEPBIPIOGJ != 0)
		{
			num ^= DNEPBIPIOGJ.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJBAOMEAAFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.DNEPBIPIOGJ != 0)
			{
				DNEPBIPIOGJ = FAGMGGJEEDO.DNEPBIPIOGJ;
			}
			if (FAGMGGJEEDO.EAFGFACGJOP != 0)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
		}
	}
}
