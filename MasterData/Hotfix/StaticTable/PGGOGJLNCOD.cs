using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGGOGJLNCOD : FNJFJGIKAEC, IMessage<PGGOGJLNCOD>, IMessage, IEquatable<PGGOGJLNCOD>, IDeepCloneable<PGGOGJLNCOD>
{
	private static readonly MessageParser<PGGOGJLNCOD> MMNJJHHIGGP = new MessageParser<PGGOGJLNCOD>(() => new PGGOGJLNCOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KJGPAMCDIKD = 2;

	private uint AHCJJEHEAIK;

	public const int BKPHLGDFPCH = 3;

	private uint MJJOHABAGBH;

	public const int ANMJFAEGOOL = 4;

	private uint MDPOIPDEOPK;

	[DebuggerNonUserCode]
	public static MessageParser<PGGOGJLNCOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreSlotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HGHOFCIPAPJ
	{
		get
		{
			return AHCJJEHEAIK;
		}
		set
		{
			AHCJJEHEAIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAMJEHPGAIP
	{
		get
		{
			return MDPOIPDEOPK;
		}
		set
		{
			MDPOIPDEOPK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LHCAEBKONEA => HGHOFCIPAPJ;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public uint KJBIJECCEMK => BAMJEHPGAIP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HGHOFCIPAPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGHOFCIPAPJ);
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		if (BAMJEHPGAIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAMJEHPGAIP);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGGOGJLNCOD FAGMGGJEEDO)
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
		if (HGHOFCIPAPJ != FAGMGGJEEDO.HGHOFCIPAPJ)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (BAMJEHPGAIP != FAGMGGJEEDO.BAMJEHPGAIP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PGGOGJLNCOD(PGGOGJLNCOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AHCJJEHEAIK = FAGMGGJEEDO.AHCJJEHEAIK;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		MDPOIPDEOPK = FAGMGGJEEDO.MDPOIPDEOPK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGGOGJLNCOD);
	}

	[DebuggerNonUserCode]
	public PGGOGJLNCOD()
	{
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
				HGHOFCIPAPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BAMJEHPGAIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGGOGJLNCOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HGHOFCIPAPJ != 0)
			{
				HGHOFCIPAPJ = FAGMGGJEEDO.HGHOFCIPAPJ;
			}
			if (FAGMGGJEEDO.LBMALCOBPLO != 0)
			{
				LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
			}
			if (FAGMGGJEEDO.BAMJEHPGAIP != 0)
			{
				BAMJEHPGAIP = FAGMGGJEEDO.BAMJEHPGAIP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HGHOFCIPAPJ != 0)
		{
			num ^= HGHOFCIPAPJ.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		if (BAMJEHPGAIP != 0)
		{
			num ^= BAMJEHPGAIP.GetHashCode();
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
		if (HGHOFCIPAPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGHOFCIPAPJ);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		if (BAMJEHPGAIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BAMJEHPGAIP);
		}
	}

	[DebuggerNonUserCode]
	public PGGOGJLNCOD Clone()
	{
		return new PGGOGJLNCOD(this);
	}
}
