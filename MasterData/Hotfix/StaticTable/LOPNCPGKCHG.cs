using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LOPNCPGKCHG : FNJFJGIKAEC, IMessage<LOPNCPGKCHG>, IMessage, IEquatable<LOPNCPGKCHG>, IDeepCloneable<LOPNCPGKCHG>
{
	private static readonly MessageParser<LOPNCPGKCHG> MMNJJHHIGGP = new MessageParser<LOPNCPGKCHG>(() => new LOPNCPGKCHG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NPKGHNOGLGH = 2;

	private uint BIIOBENINDE;

	[DebuggerNonUserCode]
	public static MessageParser<LOPNCPGKCHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GPDAFGFGFLH
	{
		get
		{
			return BIIOBENINDE;
		}
		set
		{
			BIIOBENINDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HAPOABPNMJO => GPDAFGFGFLH;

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
				GPDAFGFGFLH = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (GPDAFGFGFLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPDAFGFGFLH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOPNCPGKCHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GPDAFGFGFLH != 0)
			{
				GPDAFGFGFLH = FAGMGGJEEDO.GPDAFGFGFLH;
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
		if (GPDAFGFGFLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GPDAFGFGFLH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LOPNCPGKCHG FAGMGGJEEDO)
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
		if (GPDAFGFGFLH != FAGMGGJEEDO.GPDAFGFGFLH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LOPNCPGKCHG(LOPNCPGKCHG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIIOBENINDE = FAGMGGJEEDO.BIIOBENINDE;
	}

	[DebuggerNonUserCode]
	public LOPNCPGKCHG Clone()
	{
		return new LOPNCPGKCHG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOPNCPGKCHG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GPDAFGFGFLH != 0)
		{
			num ^= GPDAFGFGFLH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LOPNCPGKCHG()
	{
	}
}
