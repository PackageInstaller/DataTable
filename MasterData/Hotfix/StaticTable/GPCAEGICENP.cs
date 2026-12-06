using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GPCAEGICENP : FNJFJGIKAEC, IMessage<GPCAEGICENP>, IMessage, IEquatable<GPCAEGICENP>, IDeepCloneable<GPCAEGICENP>
{
	private static readonly MessageParser<GPCAEGICENP> MMNJJHHIGGP = new MessageParser<GPCAEGICENP>(() => new GPCAEGICENP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EPBGFFMAMHE = 2;

	private uint JIPLKMDABOC;

	public const int AECFMKMADMI = 3;

	private uint PHPGKDALCLN;

	public const int MHLJLFOLFDO = 4;

	private string MCCEOBKOLOK = "";

	[DebuggerNonUserCode]
	public static MessageParser<GPCAEGICENP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzSwitchLineDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GHBIBDOIHAO
	{
		get
		{
			return JIPLKMDABOC;
		}
		set
		{
			JIPLKMDABOC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ENALMNJEDGJ
	{
		get
		{
			return PHPGKDALCLN;
		}
		set
		{
			PHPGKDALCLN = value;
		}
	}

	[DebuggerNonUserCode]
	public string AODOLBPGIAO
	{
		get
		{
			return MCCEOBKOLOK;
		}
		set
		{
			MCCEOBKOLOK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ALDKMCELDIK => GHBIBDOIHAO;

	public uint NLJCFPJDKAK => ENALMNJEDGJ;

	public string EACKLAHCMFG => AODOLBPGIAO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPCAEGICENP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GPCAEGICENP(GPCAEGICENP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIPLKMDABOC = FAGMGGJEEDO.JIPLKMDABOC;
		PHPGKDALCLN = FAGMGGJEEDO.PHPGKDALCLN;
		MCCEOBKOLOK = FAGMGGJEEDO.MCCEOBKOLOK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GHBIBDOIHAO != 0)
		{
			num ^= GHBIBDOIHAO.GetHashCode();
		}
		if (ENALMNJEDGJ != 0)
		{
			num ^= ENALMNJEDGJ.GetHashCode();
		}
		if (AODOLBPGIAO.Length != 0)
		{
			num ^= AODOLBPGIAO.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GHBIBDOIHAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHBIBDOIHAO);
		}
		if (ENALMNJEDGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENALMNJEDGJ);
		}
		if (AODOLBPGIAO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AODOLBPGIAO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GPCAEGICENP FAGMGGJEEDO)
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
		if (GHBIBDOIHAO != FAGMGGJEEDO.GHBIBDOIHAO)
		{
			return false;
		}
		if (ENALMNJEDGJ != FAGMGGJEEDO.ENALMNJEDGJ)
		{
			return false;
		}
		if (AODOLBPGIAO != FAGMGGJEEDO.AODOLBPGIAO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GPCAEGICENP()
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
		if (GHBIBDOIHAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GHBIBDOIHAO);
		}
		if (ENALMNJEDGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ENALMNJEDGJ);
		}
		if (AODOLBPGIAO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AODOLBPGIAO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPCAEGICENP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GHBIBDOIHAO != 0)
			{
				GHBIBDOIHAO = FAGMGGJEEDO.GHBIBDOIHAO;
			}
			if (FAGMGGJEEDO.ENALMNJEDGJ != 0)
			{
				ENALMNJEDGJ = FAGMGGJEEDO.ENALMNJEDGJ;
			}
			if (FAGMGGJEEDO.AODOLBPGIAO.Length != 0)
			{
				AODOLBPGIAO = FAGMGGJEEDO.AODOLBPGIAO;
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
				GHBIBDOIHAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ENALMNJEDGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				AODOLBPGIAO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GPCAEGICENP Clone()
	{
		return new GPCAEGICENP(this);
	}
}
