using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KMIHDEMGKHI : FNJFJGIKAEC, IMessage<KMIHDEMGKHI>, IMessage, IEquatable<KMIHDEMGKHI>, IDeepCloneable<KMIHDEMGKHI>
{
	private static readonly MessageParser<KMIHDEMGKHI> MMNJJHHIGGP = new MessageParser<KMIHDEMGKHI>(() => new KMIHDEMGKHI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EHJLGLJHIFM = 2;

	private JPKBLHJDOAI ENCHIEIIEPG;

	public const int MMBEKDPOBDJ = 3;

	private AKGHHGECLPE DMNLGKCFFGL;

	public const int EHOCPPFDKOG = 4;

	private string EMMPNKLLHMN = "";

	public const int BPPACODPPDB = 5;

	private uint MODJBONGMFL;

	public const int HFHINBAJOMN = 6;

	private uint DFJHIKLAFLE;

	[DebuggerNonUserCode]
	public static MessageParser<KMIHDEMGKHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CJHHMFPOHGD
	{
		get
		{
			return ENCHIEIIEPG;
		}
		set
		{
			ENCHIEIIEPG = value;
		}
	}

	[DebuggerNonUserCode]
	public AKGHHGECLPE LDDHHGFEBBI
	{
		get
		{
			return DMNLGKCFFGL;
		}
		set
		{
			DMNLGKCFFGL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GOLFJGOOBHC
	{
		get
		{
			return EMMPNKLLHMN;
		}
		set
		{
			EMMPNKLLHMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DAGMDGACHKG
	{
		get
		{
			return MODJBONGMFL;
		}
		set
		{
			MODJBONGMFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHMCPFKELCA
	{
		get
		{
			return DFJHIKLAFLE;
		}
		set
		{
			DFJHIKLAFLE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI EAJAOJPAMGL => CJHHMFPOHGD;

	public AKGHHGECLPE GFJBMGCOCDC => LDDHHGFEBBI;

	public string PLEPNHLPONK => GOLFJGOOBHC;

	public uint NBFFFODMHBI => DAGMDGACHKG;

	public uint EAKPFKEOALL => NHMCPFKELCA;

	[DebuggerNonUserCode]
	public void MergeFrom(KMIHDEMGKHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ENCHIEIIEPG != null)
		{
			if (ENCHIEIIEPG == null)
			{
				ENCHIEIIEPG = new JPKBLHJDOAI();
			}
			CJHHMFPOHGD.MergeFrom(FAGMGGJEEDO.CJHHMFPOHGD);
		}
		if (FAGMGGJEEDO.LDDHHGFEBBI != AKGHHGECLPE.None)
		{
			LDDHHGFEBBI = FAGMGGJEEDO.LDDHHGFEBBI;
		}
		if (FAGMGGJEEDO.GOLFJGOOBHC.Length != 0)
		{
			GOLFJGOOBHC = FAGMGGJEEDO.GOLFJGOOBHC;
		}
		if (FAGMGGJEEDO.DAGMDGACHKG != 0)
		{
			DAGMDGACHKG = FAGMGGJEEDO.DAGMDGACHKG;
		}
		if (FAGMGGJEEDO.NHMCPFKELCA != 0)
		{
			NHMCPFKELCA = FAGMGGJEEDO.NHMCPFKELCA;
		}
	}

	[DebuggerNonUserCode]
	public KMIHDEMGKHI(KMIHDEMGKHI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CJHHMFPOHGD = ((FAGMGGJEEDO.ENCHIEIIEPG != null) ? FAGMGGJEEDO.CJHHMFPOHGD.Clone() : null);
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL;
		EMMPNKLLHMN = FAGMGGJEEDO.EMMPNKLLHMN;
		MODJBONGMFL = FAGMGGJEEDO.MODJBONGMFL;
		DFJHIKLAFLE = FAGMGGJEEDO.DFJHIKLAFLE;
	}

	[DebuggerNonUserCode]
	public KMIHDEMGKHI()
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
		if (ENCHIEIIEPG != null)
		{
			num ^= CJHHMFPOHGD.GetHashCode();
		}
		if (LDDHHGFEBBI != AKGHHGECLPE.None)
		{
			num ^= LDDHHGFEBBI.GetHashCode();
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			num ^= GOLFJGOOBHC.GetHashCode();
		}
		if (DAGMDGACHKG != 0)
		{
			num ^= DAGMDGACHKG.GetHashCode();
		}
		if (NHMCPFKELCA != 0)
		{
			num ^= NHMCPFKELCA.GetHashCode();
		}
		return num;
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
			case 18u:
				if (ENCHIEIIEPG == null)
				{
					ENCHIEIIEPG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENCHIEIIEPG);
				break;
			case 24u:
				DMNLGKCFFGL = (AKGHHGECLPE)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				GOLFJGOOBHC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				DAGMDGACHKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NHMCPFKELCA = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (ENCHIEIIEPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CJHHMFPOHGD);
		}
		if (LDDHHGFEBBI != AKGHHGECLPE.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)LDDHHGFEBBI);
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GOLFJGOOBHC);
		}
		if (DAGMDGACHKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DAGMDGACHKG);
		}
		if (NHMCPFKELCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NHMCPFKELCA);
		}
	}

	[DebuggerNonUserCode]
	public KMIHDEMGKHI Clone()
	{
		return new KMIHDEMGKHI(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KMIHDEMGKHI FAGMGGJEEDO)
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
		if (!object.Equals(CJHHMFPOHGD, FAGMGGJEEDO.CJHHMFPOHGD))
		{
			return false;
		}
		if (LDDHHGFEBBI != FAGMGGJEEDO.LDDHHGFEBBI)
		{
			return false;
		}
		if (GOLFJGOOBHC != FAGMGGJEEDO.GOLFJGOOBHC)
		{
			return false;
		}
		if (DAGMDGACHKG != FAGMGGJEEDO.DAGMDGACHKG)
		{
			return false;
		}
		if (NHMCPFKELCA != FAGMGGJEEDO.NHMCPFKELCA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMIHDEMGKHI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ENCHIEIIEPG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJHHMFPOHGD);
		}
		if (LDDHHGFEBBI != AKGHHGECLPE.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LDDHHGFEBBI);
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOLFJGOOBHC);
		}
		if (DAGMDGACHKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAGMDGACHKG);
		}
		if (NHMCPFKELCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHMCPFKELCA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
