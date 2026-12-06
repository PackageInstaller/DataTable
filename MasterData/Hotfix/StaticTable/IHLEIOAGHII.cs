using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IHLEIOAGHII : FNJFJGIKAEC, IMessage<IHLEIOAGHII>, IMessage, IEquatable<IHLEIOAGHII>, IDeepCloneable<IHLEIOAGHII>
{
	private static readonly MessageParser<IHLEIOAGHII> MMNJJHHIGGP = new MessageParser<IHLEIOAGHII>(() => new IHLEIOAGHII());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKMGOBBNOAH = 2;

	private uint OEJJNBADLNK;

	public const int KJGPAMCDIKD = 3;

	private uint AHCJJEHEAIK;

	public const int AGIDCGAPHIM = 4;

	private uint BEGBBPFDLJP;

	public const int BKPHLGDFPCH = 5;

	private uint MJJOHABAGBH;

	public const int ACJOIOJCNFI = 6;

	private uint OHHNPFCDMGA;

	public const int ANMJFAEGOOL = 7;

	private uint MDPOIPDEOPK;

	[DebuggerNonUserCode]
	public static MessageParser<IHLEIOAGHII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipBaseSlotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MHKODMDMAPH
	{
		get
		{
			return OEJJNBADLNK;
		}
		set
		{
			OEJJNBADLNK = value;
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
	public uint ILFGOGHHKPC
	{
		get
		{
			return BEGBBPFDLJP;
		}
		set
		{
			BEGBBPFDLJP = value;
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
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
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

	public uint IKOCPECAIFO => MHKODMDMAPH;

	public uint LHCAEBKONEA => HGHOFCIPAPJ;

	public uint HOGLEHGEDLB => ILFGOGHHKPC;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public uint KJBIJECCEMK => BAMJEHPGAIP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MHKODMDMAPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHKODMDMAPH);
		}
		if (HGHOFCIPAPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGHOFCIPAPJ);
		}
		if (ILFGOGHHKPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILFGOGHHKPC);
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		if (BAMJEHPGAIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAMJEHPGAIP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MHKODMDMAPH != 0)
		{
			num ^= MHKODMDMAPH.GetHashCode();
		}
		if (HGHOFCIPAPJ != 0)
		{
			num ^= HGHOFCIPAPJ.GetHashCode();
		}
		if (ILFGOGHHKPC != 0)
		{
			num ^= ILFGOGHHKPC.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (BAMJEHPGAIP != 0)
		{
			num ^= BAMJEHPGAIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHLEIOAGHII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MHKODMDMAPH != 0)
			{
				MHKODMDMAPH = FAGMGGJEEDO.MHKODMDMAPH;
			}
			if (FAGMGGJEEDO.HGHOFCIPAPJ != 0)
			{
				HGHOFCIPAPJ = FAGMGGJEEDO.HGHOFCIPAPJ;
			}
			if (FAGMGGJEEDO.ILFGOGHHKPC != 0)
			{
				ILFGOGHHKPC = FAGMGGJEEDO.ILFGOGHHKPC;
			}
			if (FAGMGGJEEDO.LBMALCOBPLO != 0)
			{
				LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN != 0)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			if (FAGMGGJEEDO.BAMJEHPGAIP != 0)
			{
				BAMJEHPGAIP = FAGMGGJEEDO.BAMJEHPGAIP;
			}
		}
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
				MHKODMDMAPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HGHOFCIPAPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ILFGOGHHKPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BAMJEHPGAIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IHLEIOAGHII()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(IHLEIOAGHII FAGMGGJEEDO)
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
		if (MHKODMDMAPH != FAGMGGJEEDO.MHKODMDMAPH)
		{
			return false;
		}
		if (HGHOFCIPAPJ != FAGMGGJEEDO.HGHOFCIPAPJ)
		{
			return false;
		}
		if (ILFGOGHHKPC != FAGMGGJEEDO.ILFGOGHHKPC)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHLEIOAGHII);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IHLEIOAGHII Clone()
	{
		return new IHLEIOAGHII(this);
	}

	[DebuggerNonUserCode]
	public IHLEIOAGHII(IHLEIOAGHII FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OEJJNBADLNK = FAGMGGJEEDO.OEJJNBADLNK;
		AHCJJEHEAIK = FAGMGGJEEDO.AHCJJEHEAIK;
		BEGBBPFDLJP = FAGMGGJEEDO.BEGBBPFDLJP;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		MDPOIPDEOPK = FAGMGGJEEDO.MDPOIPDEOPK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MHKODMDMAPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MHKODMDMAPH);
		}
		if (HGHOFCIPAPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HGHOFCIPAPJ);
		}
		if (ILFGOGHHKPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ILFGOGHHKPC);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		if (BAMJEHPGAIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BAMJEHPGAIP);
		}
	}
}
