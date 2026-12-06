using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FDNAAIBDMFK : FNJFJGIKAEC, IMessage<FDNAAIBDMFK>, IMessage, IEquatable<FDNAAIBDMFK>, IDeepCloneable<FDNAAIBDMFK>
{
	private static readonly MessageParser<FDNAAIBDMFK> MMNJJHHIGGP = new MessageParser<FDNAAIBDMFK>(() => new FDNAAIBDMFK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int IMFGCKJMDNH = 3;

	private string GKCBDHHBHBG = "";

	public const int EHOCPPFDKOG = 4;

	private string EMMPNKLLHMN = "";

	public const int MMBEKDPOBDJ = 5;

	private int DMNLGKCFFGL;

	public const int CHIOGGDKKCN = 6;

	private int GCKAPHALJOI;

	public const int AMGOKMBOFHL = 7;

	private string LFPBGOMLLGH = "";

	public const int ELNOFIKKIAG = 8;

	private string CIIMHBMNLHC = "";

	[DebuggerNonUserCode]
	public static MessageParser<FDNAAIBDMFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspDropReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EFMHCFOKCIL
	{
		get
		{
			return GKCBDHHBHBG;
		}
		set
		{
			GKCBDHHBHBG = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int LDDHHGFEBBI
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
	public int PKIPKFPKKEI
	{
		get
		{
			return GCKAPHALJOI;
		}
		set
		{
			GCKAPHALJOI = value;
		}
	}

	[DebuggerNonUserCode]
	public string JIJPGBOJFIL
	{
		get
		{
			return LFPBGOMLLGH;
		}
		set
		{
			LFPBGOMLLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HHFFFELNHFH
	{
		get
		{
			return CIIMHBMNLHC;
		}
		set
		{
			CIIMHBMNLHC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string AKJNIFOJDAB => EFMHCFOKCIL;

	public string PLEPNHLPONK => GOLFJGOOBHC;

	public int GFJBMGCOCDC => LDDHHGFEBBI;

	public int FEIAICBDOBN => PKIPKFPKKEI;

	public string KBOCKKCIGNB => JIJPGBOJFIL;

	public string NOEFMOIEJAD => HHFFFELNHFH;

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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				EFMHCFOKCIL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GOLFJGOOBHC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LDDHHGFEBBI = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				PKIPKFPKKEI = NJLELAOLJLP.ReadInt32();
				break;
			case 58u:
				JIJPGBOJFIL = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				HHFFFELNHFH = NJLELAOLJLP.ReadString();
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (EFMHCFOKCIL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EFMHCFOKCIL);
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GOLFJGOOBHC);
		}
		if (LDDHHGFEBBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(LDDHHGFEBBI);
		}
		if (PKIPKFPKKEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(PKIPKFPKKEI);
		}
		if (JIJPGBOJFIL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JIJPGBOJFIL);
		}
		if (HHFFFELNHFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(HHFFFELNHFH);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDNAAIBDMFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.EFMHCFOKCIL.Length != 0)
			{
				EFMHCFOKCIL = FAGMGGJEEDO.EFMHCFOKCIL;
			}
			if (FAGMGGJEEDO.GOLFJGOOBHC.Length != 0)
			{
				GOLFJGOOBHC = FAGMGGJEEDO.GOLFJGOOBHC;
			}
			if (FAGMGGJEEDO.LDDHHGFEBBI != 0)
			{
				LDDHHGFEBBI = FAGMGGJEEDO.LDDHHGFEBBI;
			}
			if (FAGMGGJEEDO.PKIPKFPKKEI != 0)
			{
				PKIPKFPKKEI = FAGMGGJEEDO.PKIPKFPKKEI;
			}
			if (FAGMGGJEEDO.JIJPGBOJFIL.Length != 0)
			{
				JIJPGBOJFIL = FAGMGGJEEDO.JIJPGBOJFIL;
			}
			if (FAGMGGJEEDO.HHFFFELNHFH.Length != 0)
			{
				HHFFFELNHFH = FAGMGGJEEDO.HHFFFELNHFH;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDNAAIBDMFK);
	}

	[DebuggerNonUserCode]
	public FDNAAIBDMFK(FDNAAIBDMFK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GKCBDHHBHBG = FAGMGGJEEDO.GKCBDHHBHBG;
		EMMPNKLLHMN = FAGMGGJEEDO.EMMPNKLLHMN;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL;
		GCKAPHALJOI = FAGMGGJEEDO.GCKAPHALJOI;
		LFPBGOMLLGH = FAGMGGJEEDO.LFPBGOMLLGH;
		CIIMHBMNLHC = FAGMGGJEEDO.CIIMHBMNLHC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (EFMHCFOKCIL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EFMHCFOKCIL);
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOLFJGOOBHC);
		}
		if (LDDHHGFEBBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LDDHHGFEBBI);
		}
		if (PKIPKFPKKEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PKIPKFPKKEI);
		}
		if (JIJPGBOJFIL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JIJPGBOJFIL);
		}
		if (HHFFFELNHFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HHFFFELNHFH);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (EFMHCFOKCIL.Length != 0)
		{
			num ^= EFMHCFOKCIL.GetHashCode();
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			num ^= GOLFJGOOBHC.GetHashCode();
		}
		if (LDDHHGFEBBI != 0)
		{
			num ^= LDDHHGFEBBI.GetHashCode();
		}
		if (PKIPKFPKKEI != 0)
		{
			num ^= PKIPKFPKKEI.GetHashCode();
		}
		if (JIJPGBOJFIL.Length != 0)
		{
			num ^= JIJPGBOJFIL.GetHashCode();
		}
		if (HHFFFELNHFH.Length != 0)
		{
			num ^= HHFFFELNHFH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FDNAAIBDMFK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FDNAAIBDMFK FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (EFMHCFOKCIL != FAGMGGJEEDO.EFMHCFOKCIL)
		{
			return false;
		}
		if (GOLFJGOOBHC != FAGMGGJEEDO.GOLFJGOOBHC)
		{
			return false;
		}
		if (LDDHHGFEBBI != FAGMGGJEEDO.LDDHHGFEBBI)
		{
			return false;
		}
		if (PKIPKFPKKEI != FAGMGGJEEDO.PKIPKFPKKEI)
		{
			return false;
		}
		if (JIJPGBOJFIL != FAGMGGJEEDO.JIJPGBOJFIL)
		{
			return false;
		}
		if (HHFFFELNHFH != FAGMGGJEEDO.HHFFFELNHFH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FDNAAIBDMFK Clone()
	{
		return new FDNAAIBDMFK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
