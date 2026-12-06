using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LABDAKKMINN : FNJFJGIKAEC, IMessage<LABDAKKMINN>, IMessage, IEquatable<LABDAKKMINN>, IDeepCloneable<LABDAKKMINN>
{
	private static readonly MessageParser<LABDAKKMINN> MMNJJHHIGGP = new MessageParser<LABDAKKMINN>(() => new LABDAKKMINN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ALPFFOBPMKB = 2;

	private string OOKPJIILNCB = "";

	public const int LLHPJMMMGCI = 3;

	private string PLBPNLBFMGN = "";

	public const int FNJADCPEABA = 4;

	private string IMHMPFAEIHI = "";

	public const int KBKJDDIHDNA = 5;

	private string FGEPNCCPEPF = "";

	public const int LKCGJECEAMB = 6;

	private string BIMHHLEHMII = "";

	public const int GKPLGMPEKJE = 7;

	private string NOAFOLFPGEN = "";

	public const int CCBKDAANJIN = 8;

	private string CHIHCPMMJKM = "";

	public const int PGBOJOGHLEE = 9;

	private string LMHGEAIEKEK = "";

	[DebuggerNonUserCode]
	public static MessageParser<LABDAKKMINN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AutocameraReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DPLAGNLJBOM
	{
		get
		{
			return OOKPJIILNCB;
		}
		set
		{
			OOKPJIILNCB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NNIODGOCAMC
	{
		get
		{
			return PLBPNLBFMGN;
		}
		set
		{
			PLBPNLBFMGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KPAOBHDNHBI
	{
		get
		{
			return IMHMPFAEIHI;
		}
		set
		{
			IMHMPFAEIHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string COAMLMJBALK
	{
		get
		{
			return FGEPNCCPEPF;
		}
		set
		{
			FGEPNCCPEPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FAJPCJCAKAM
	{
		get
		{
			return BIMHHLEHMII;
		}
		set
		{
			BIMHHLEHMII = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KMNKIBLKLEG
	{
		get
		{
			return NOAFOLFPGEN;
		}
		set
		{
			NOAFOLFPGEN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PNPFCMGBKEO
	{
		get
		{
			return CHIHCPMMJKM;
		}
		set
		{
			CHIHCPMMJKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MOJOPBAPADC
	{
		get
		{
			return LMHGEAIEKEK;
		}
		set
		{
			LMHGEAIEKEK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BDNBDDGKGJP => DPLAGNLJBOM;

	public string FFDCGMCICBK => NNIODGOCAMC;

	public string PIJFHHJAIHK => KPAOBHDNHBI;

	public string GJJNMDFGNFH => COAMLMJBALK;

	public string PDPHLDMEGBA => FAJPCJCAKAM;

	public string DOFDNPGBPCE => KMNKIBLKLEG;

	public string PCICDGDMKAI => PNPFCMGBKEO;

	public string ECKOCEODDAI => MOJOPBAPADC;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LABDAKKMINN()
	{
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
			case 18u:
				DPLAGNLJBOM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NNIODGOCAMC = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				KPAOBHDNHBI = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				COAMLMJBALK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FAJPCJCAKAM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				KMNKIBLKLEG = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				PNPFCMGBKEO = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				MOJOPBAPADC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LABDAKKMINN Clone()
	{
		return new LABDAKKMINN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LABDAKKMINN FAGMGGJEEDO)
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
		if (DPLAGNLJBOM != FAGMGGJEEDO.DPLAGNLJBOM)
		{
			return false;
		}
		if (NNIODGOCAMC != FAGMGGJEEDO.NNIODGOCAMC)
		{
			return false;
		}
		if (KPAOBHDNHBI != FAGMGGJEEDO.KPAOBHDNHBI)
		{
			return false;
		}
		if (COAMLMJBALK != FAGMGGJEEDO.COAMLMJBALK)
		{
			return false;
		}
		if (FAJPCJCAKAM != FAGMGGJEEDO.FAJPCJCAKAM)
		{
			return false;
		}
		if (KMNKIBLKLEG != FAGMGGJEEDO.KMNKIBLKLEG)
		{
			return false;
		}
		if (PNPFCMGBKEO != FAGMGGJEEDO.PNPFCMGBKEO)
		{
			return false;
		}
		if (MOJOPBAPADC != FAGMGGJEEDO.MOJOPBAPADC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DPLAGNLJBOM.Length != 0)
		{
			num ^= DPLAGNLJBOM.GetHashCode();
		}
		if (NNIODGOCAMC.Length != 0)
		{
			num ^= NNIODGOCAMC.GetHashCode();
		}
		if (KPAOBHDNHBI.Length != 0)
		{
			num ^= KPAOBHDNHBI.GetHashCode();
		}
		if (COAMLMJBALK.Length != 0)
		{
			num ^= COAMLMJBALK.GetHashCode();
		}
		if (FAJPCJCAKAM.Length != 0)
		{
			num ^= FAJPCJCAKAM.GetHashCode();
		}
		if (KMNKIBLKLEG.Length != 0)
		{
			num ^= KMNKIBLKLEG.GetHashCode();
		}
		if (PNPFCMGBKEO.Length != 0)
		{
			num ^= PNPFCMGBKEO.GetHashCode();
		}
		if (MOJOPBAPADC.Length != 0)
		{
			num ^= MOJOPBAPADC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LABDAKKMINN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DPLAGNLJBOM.Length != 0)
			{
				DPLAGNLJBOM = FAGMGGJEEDO.DPLAGNLJBOM;
			}
			if (FAGMGGJEEDO.NNIODGOCAMC.Length != 0)
			{
				NNIODGOCAMC = FAGMGGJEEDO.NNIODGOCAMC;
			}
			if (FAGMGGJEEDO.KPAOBHDNHBI.Length != 0)
			{
				KPAOBHDNHBI = FAGMGGJEEDO.KPAOBHDNHBI;
			}
			if (FAGMGGJEEDO.COAMLMJBALK.Length != 0)
			{
				COAMLMJBALK = FAGMGGJEEDO.COAMLMJBALK;
			}
			if (FAGMGGJEEDO.FAJPCJCAKAM.Length != 0)
			{
				FAJPCJCAKAM = FAGMGGJEEDO.FAJPCJCAKAM;
			}
			if (FAGMGGJEEDO.KMNKIBLKLEG.Length != 0)
			{
				KMNKIBLKLEG = FAGMGGJEEDO.KMNKIBLKLEG;
			}
			if (FAGMGGJEEDO.PNPFCMGBKEO.Length != 0)
			{
				PNPFCMGBKEO = FAGMGGJEEDO.PNPFCMGBKEO;
			}
			if (FAGMGGJEEDO.MOJOPBAPADC.Length != 0)
			{
				MOJOPBAPADC = FAGMGGJEEDO.MOJOPBAPADC;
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
		if (DPLAGNLJBOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DPLAGNLJBOM);
		}
		if (NNIODGOCAMC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NNIODGOCAMC);
		}
		if (KPAOBHDNHBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KPAOBHDNHBI);
		}
		if (COAMLMJBALK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(COAMLMJBALK);
		}
		if (FAJPCJCAKAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FAJPCJCAKAM);
		}
		if (KMNKIBLKLEG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KMNKIBLKLEG);
		}
		if (PNPFCMGBKEO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PNPFCMGBKEO);
		}
		if (MOJOPBAPADC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(MOJOPBAPADC);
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
		if (DPLAGNLJBOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DPLAGNLJBOM);
		}
		if (NNIODGOCAMC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NNIODGOCAMC);
		}
		if (KPAOBHDNHBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPAOBHDNHBI);
		}
		if (COAMLMJBALK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(COAMLMJBALK);
		}
		if (FAJPCJCAKAM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FAJPCJCAKAM);
		}
		if (KMNKIBLKLEG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMNKIBLKLEG);
		}
		if (PNPFCMGBKEO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNPFCMGBKEO);
		}
		if (MOJOPBAPADC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOJOPBAPADC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LABDAKKMINN(LABDAKKMINN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OOKPJIILNCB = FAGMGGJEEDO.OOKPJIILNCB;
		PLBPNLBFMGN = FAGMGGJEEDO.PLBPNLBFMGN;
		IMHMPFAEIHI = FAGMGGJEEDO.IMHMPFAEIHI;
		FGEPNCCPEPF = FAGMGGJEEDO.FGEPNCCPEPF;
		BIMHHLEHMII = FAGMGGJEEDO.BIMHHLEHMII;
		NOAFOLFPGEN = FAGMGGJEEDO.NOAFOLFPGEN;
		CHIHCPMMJKM = FAGMGGJEEDO.CHIHCPMMJKM;
		LMHGEAIEKEK = FAGMGGJEEDO.LMHGEAIEKEK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LABDAKKMINN);
	}
}
