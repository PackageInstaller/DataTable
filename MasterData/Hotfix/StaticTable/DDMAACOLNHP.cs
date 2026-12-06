using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DDMAACOLNHP : FNJFJGIKAEC, IMessage<DDMAACOLNHP>, IMessage, IEquatable<DDMAACOLNHP>, IDeepCloneable<DDMAACOLNHP>
{
	private static readonly MessageParser<DDMAACOLNHP> MMNJJHHIGGP = new MessageParser<DDMAACOLNHP>(() => new DDMAACOLNHP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int PJFKLNEFGGI = 3;

	private uint GHBLNNPKJIB;

	public const int OGAPKMBIPOM = 4;

	private uint CKAJPHFPLLA;

	[DebuggerNonUserCode]
	public static MessageParser<DDMAACOLNHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModProbabilityShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJEOKHODGJG
	{
		get
		{
			return GHBLNNPKJIB;
		}
		set
		{
			GHBLNNPKJIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNGKFEIIPPF
	{
		get
		{
			return CKAJPHFPLLA;
		}
		set
		{
			CKAJPHFPLLA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint DJBFJOBJEHN => KJEOKHODGJG;

	public uint CLJAGNNBCDP => DNGKFEIIPPF;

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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (KJEOKHODGJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJEOKHODGJG);
		}
		if (DNGKFEIIPPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DDMAACOLNHP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDMAACOLNHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.KJEOKHODGJG != 0)
			{
				KJEOKHODGJG = FAGMGGJEEDO.KJEOKHODGJG;
			}
			if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
			{
				DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
			}
		}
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (KJEOKHODGJG != 0)
		{
			num ^= KJEOKHODGJG.GetHashCode();
		}
		if (DNGKFEIIPPF != 0)
		{
			num ^= DNGKFEIIPPF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDMAACOLNHP);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDMAACOLNHP FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (KJEOKHODGJG != FAGMGGJEEDO.KJEOKHODGJG)
		{
			return false;
		}
		if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DDMAACOLNHP Clone()
	{
		return new DDMAACOLNHP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (KJEOKHODGJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJEOKHODGJG);
		}
		if (DNGKFEIIPPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
		}
	}

	[DebuggerNonUserCode]
	public DDMAACOLNHP(DDMAACOLNHP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GHBLNNPKJIB = FAGMGGJEEDO.GHBLNNPKJIB;
		CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJEOKHODGJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
