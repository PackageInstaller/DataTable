using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OEEBCOFCAHM : FNJFJGIKAEC, IMessage<OEEBCOFCAHM>, IMessage, IEquatable<OEEBCOFCAHM>, IDeepCloneable<OEEBCOFCAHM>
{
	private static readonly MessageParser<OEEBCOFCAHM> MMNJJHHIGGP = new MessageParser<OEEBCOFCAHM>(() => new OEEBCOFCAHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FNBKKPNCEBP = 2;

	private uint HPAGEFJIOGL;

	public const int JBALPKGDHFG = 3;

	private uint HPLJJGEIHED;

	[DebuggerNonUserCode]
	public static MessageParser<OEEBCOFCAHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsBlackstoreTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GGMHCKOAKEI
	{
		get
		{
			return HPAGEFJIOGL;
		}
		set
		{
			HPAGEFJIOGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDCJCGGHGKD
	{
		get
		{
			return HPLJJGEIHED;
		}
		set
		{
			HPLJJGEIHED = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LIEJAKDPGMJ => GGMHCKOAKEI;

	public uint OFPJFAJCLFJ => LDCJCGGHGKD;

	[DebuggerNonUserCode]
	public OEEBCOFCAHM()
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
		if (GGMHCKOAKEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GGMHCKOAKEI);
		}
		if (LDCJCGGHGKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDCJCGGHGKD);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OEEBCOFCAHM FAGMGGJEEDO)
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
		if (GGMHCKOAKEI != FAGMGGJEEDO.GGMHCKOAKEI)
		{
			return false;
		}
		if (LDCJCGGHGKD != FAGMGGJEEDO.LDCJCGGHGKD)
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
		if (GGMHCKOAKEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGMHCKOAKEI);
		}
		if (LDCJCGGHGKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDCJCGGHGKD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OEEBCOFCAHM Clone()
	{
		return new OEEBCOFCAHM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEEBCOFCAHM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GGMHCKOAKEI != 0)
		{
			num ^= GGMHCKOAKEI.GetHashCode();
		}
		if (LDCJCGGHGKD != 0)
		{
			num ^= LDCJCGGHGKD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OEEBCOFCAHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GGMHCKOAKEI != 0)
			{
				GGMHCKOAKEI = FAGMGGJEEDO.GGMHCKOAKEI;
			}
			if (FAGMGGJEEDO.LDCJCGGHGKD != 0)
			{
				LDCJCGGHGKD = FAGMGGJEEDO.LDCJCGGHGKD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				GGMHCKOAKEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDCJCGGHGKD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OEEBCOFCAHM(OEEBCOFCAHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HPAGEFJIOGL = FAGMGGJEEDO.HPAGEFJIOGL;
		HPLJJGEIHED = FAGMGGJEEDO.HPLJJGEIHED;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
