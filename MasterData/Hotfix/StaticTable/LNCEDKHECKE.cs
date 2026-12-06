using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNCEDKHECKE : FNJFJGIKAEC, IMessage<LNCEDKHECKE>, IMessage, IEquatable<LNCEDKHECKE>, IDeepCloneable<LNCEDKHECKE>
{
	private static readonly MessageParser<LNCEDKHECKE> MMNJJHHIGGP = new MessageParser<LNCEDKHECKE>(() => new LNCEDKHECKE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IJEHFAPIEEH = 2;

	private uint HMNDLHLPPGA;

	public const int HANHMELMOAB = 3;

	private int OGOGNEBEBMP;

	public const int FKBONDIIEKJ = 4;

	private int FPFDEFPDOFA;

	public const int DIHJKKDOLNB = 5;

	private int LEPPCEDEGLN;

	public const int JAKFLHGKGIB = 6;

	private int OEFLGGLKPGO;

	[DebuggerNonUserCode]
	public static MessageParser<LNCEDKHECKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchieveCounterRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EDMLKLAIHBN
	{
		get
		{
			return HMNDLHLPPGA;
		}
		set
		{
			HMNDLHLPPGA = value;
		}
	}

	[DebuggerNonUserCode]
	public int FGEKFKPFBBB
	{
		get
		{
			return OGOGNEBEBMP;
		}
		set
		{
			OGOGNEBEBMP = value;
		}
	}

	[DebuggerNonUserCode]
	public int MGKOFMKFHLF
	{
		get
		{
			return FPFDEFPDOFA;
		}
		set
		{
			FPFDEFPDOFA = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJECNEEPNCC
	{
		get
		{
			return LEPPCEDEGLN;
		}
		set
		{
			LEPPCEDEGLN = value;
		}
	}

	[DebuggerNonUserCode]
	public int DCPDINFNEGD
	{
		get
		{
			return OEFLGGLKPGO;
		}
		set
		{
			OEFLGGLKPGO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EPMDHMPOLAN => EDMLKLAIHBN;

	public int HMFGGHBLEIK => FGEKFKPFBBB;

	public int GACEDAKFHJF => MGKOFMKFHLF;

	public int PNLHIPGDLMC => OJECNEEPNCC;

	public int BAMCLEDFHIB => DCPDINFNEGD;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNCEDKHECKE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EDMLKLAIHBN != 0)
		{
			num ^= EDMLKLAIHBN.GetHashCode();
		}
		if (FGEKFKPFBBB != 0)
		{
			num ^= FGEKFKPFBBB.GetHashCode();
		}
		if (MGKOFMKFHLF != 0)
		{
			num ^= MGKOFMKFHLF.GetHashCode();
		}
		if (OJECNEEPNCC != 0)
		{
			num ^= OJECNEEPNCC.GetHashCode();
		}
		if (DCPDINFNEGD != 0)
		{
			num ^= DCPDINFNEGD.GetHashCode();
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
		if (EDMLKLAIHBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EDMLKLAIHBN);
		}
		if (FGEKFKPFBBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(FGEKFKPFBBB);
		}
		if (MGKOFMKFHLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MGKOFMKFHLF);
		}
		if (OJECNEEPNCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(OJECNEEPNCC);
		}
		if (DCPDINFNEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(DCPDINFNEGD);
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
		if (EDMLKLAIHBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMLKLAIHBN);
		}
		if (FGEKFKPFBBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FGEKFKPFBBB);
		}
		if (MGKOFMKFHLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MGKOFMKFHLF);
		}
		if (OJECNEEPNCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OJECNEEPNCC);
		}
		if (DCPDINFNEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DCPDINFNEGD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNCEDKHECKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EDMLKLAIHBN != 0)
			{
				EDMLKLAIHBN = FAGMGGJEEDO.EDMLKLAIHBN;
			}
			if (FAGMGGJEEDO.FGEKFKPFBBB != 0)
			{
				FGEKFKPFBBB = FAGMGGJEEDO.FGEKFKPFBBB;
			}
			if (FAGMGGJEEDO.MGKOFMKFHLF != 0)
			{
				MGKOFMKFHLF = FAGMGGJEEDO.MGKOFMKFHLF;
			}
			if (FAGMGGJEEDO.OJECNEEPNCC != 0)
			{
				OJECNEEPNCC = FAGMGGJEEDO.OJECNEEPNCC;
			}
			if (FAGMGGJEEDO.DCPDINFNEGD != 0)
			{
				DCPDINFNEGD = FAGMGGJEEDO.DCPDINFNEGD;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LNCEDKHECKE FAGMGGJEEDO)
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
		if (EDMLKLAIHBN != FAGMGGJEEDO.EDMLKLAIHBN)
		{
			return false;
		}
		if (FGEKFKPFBBB != FAGMGGJEEDO.FGEKFKPFBBB)
		{
			return false;
		}
		if (MGKOFMKFHLF != FAGMGGJEEDO.MGKOFMKFHLF)
		{
			return false;
		}
		if (OJECNEEPNCC != FAGMGGJEEDO.OJECNEEPNCC)
		{
			return false;
		}
		if (DCPDINFNEGD != FAGMGGJEEDO.DCPDINFNEGD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LNCEDKHECKE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LNCEDKHECKE Clone()
	{
		return new LNCEDKHECKE(this);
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
				EDMLKLAIHBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FGEKFKPFBBB = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				MGKOFMKFHLF = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				OJECNEEPNCC = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				DCPDINFNEGD = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LNCEDKHECKE(LNCEDKHECKE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMNDLHLPPGA = FAGMGGJEEDO.HMNDLHLPPGA;
		OGOGNEBEBMP = FAGMGGJEEDO.OGOGNEBEBMP;
		FPFDEFPDOFA = FAGMGGJEEDO.FPFDEFPDOFA;
		LEPPCEDEGLN = FAGMGGJEEDO.LEPPCEDEGLN;
		OEFLGGLKPGO = FAGMGGJEEDO.OEFLGGLKPGO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
