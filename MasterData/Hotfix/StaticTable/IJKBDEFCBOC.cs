using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IJKBDEFCBOC : FNJFJGIKAEC, IMessage<IJKBDEFCBOC>, IMessage, IEquatable<IJKBDEFCBOC>, IDeepCloneable<IJKBDEFCBOC>
{
	private static readonly MessageParser<IJKBDEFCBOC> MMNJJHHIGGP = new MessageParser<IJKBDEFCBOC>(() => new IJKBDEFCBOC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KNFKEMIMAKJ = 2;

	private uint INIKPGNNPIB;

	public const int OINIJKCCAOC = 3;

	private string HGGBCBMHKGE = "";

	public const int EOHEDGBLBHD = 4;

	private string EAHJFPAKIOH = "";

	public const int JFPHNDEMIEK = 5;

	private uint KLGHJGADNKC;

	public const int BHOEEEOLPHF = 6;

	private uint GHKFOPIHFOK;

	public const int KCOODOFBAPF = 7;

	private uint JDFPCLHKDHC;

	public const int CENLAEPDFDD = 8;

	private string EJKKNKICLLJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<IJKBDEFCBOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreCashSingleactReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CKDHEAJMPMI
	{
		get
		{
			return INIKPGNNPIB;
		}
		set
		{
			INIKPGNNPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHHGAOODPKH
	{
		get
		{
			return HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PFMGBJIDGNE
	{
		get
		{
			return KLGHJGADNKC;
		}
		set
		{
			KLGHJGADNKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBHHECOBOFA
	{
		get
		{
			return GHKFOPIHFOK;
		}
		set
		{
			GHKFOPIHFOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPCIFLCECJG
	{
		get
		{
			return JDFPCLHKDHC;
		}
		set
		{
			JDFPCLHKDHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string NPKPGBPNFMO
	{
		get
		{
			return EJKKNKICLLJ;
		}
		set
		{
			EJKKNKICLLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KGPAJGNMILN => CKDHEAJMPMI;

	public string EKKHGACDHMG => BHHGAOODPKH;

	public string EFAOABPGIJN => ODABMLGKIBL;

	public uint GAOLLCBEAPP => PFMGBJIDGNE;

	public uint OMFMJBFAIID => PBHHECOBOFA;

	public uint BMGHKLDDAKK => GPCIFLCECJG;

	public string MPJJOIGJFID => NPKPGBPNFMO;

	[DebuggerNonUserCode]
	public IJKBDEFCBOC(IJKBDEFCBOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		INIKPGNNPIB = FAGMGGJEEDO.INIKPGNNPIB;
		HGGBCBMHKGE = FAGMGGJEEDO.HGGBCBMHKGE;
		EAHJFPAKIOH = FAGMGGJEEDO.EAHJFPAKIOH;
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC;
		GHKFOPIHFOK = FAGMGGJEEDO.GHKFOPIHFOK;
		JDFPCLHKDHC = FAGMGGJEEDO.JDFPCLHKDHC;
		EJKKNKICLLJ = FAGMGGJEEDO.EJKKNKICLLJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CKDHEAJMPMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKDHEAJMPMI);
		}
		if (BHHGAOODPKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHHGAOODPKH);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODABMLGKIBL);
		}
		if (PFMGBJIDGNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFMGBJIDGNE);
		}
		if (PBHHECOBOFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBHHECOBOFA);
		}
		if (GPCIFLCECJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPCIFLCECJG);
		}
		if (NPKPGBPNFMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPKPGBPNFMO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IJKBDEFCBOC FAGMGGJEEDO)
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
		if (CKDHEAJMPMI != FAGMGGJEEDO.CKDHEAJMPMI)
		{
			return false;
		}
		if (BHHGAOODPKH != FAGMGGJEEDO.BHHGAOODPKH)
		{
			return false;
		}
		if (ODABMLGKIBL != FAGMGGJEEDO.ODABMLGKIBL)
		{
			return false;
		}
		if (PFMGBJIDGNE != FAGMGGJEEDO.PFMGBJIDGNE)
		{
			return false;
		}
		if (PBHHECOBOFA != FAGMGGJEEDO.PBHHECOBOFA)
		{
			return false;
		}
		if (GPCIFLCECJG != FAGMGGJEEDO.GPCIFLCECJG)
		{
			return false;
		}
		if (NPKPGBPNFMO != FAGMGGJEEDO.NPKPGBPNFMO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CKDHEAJMPMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CKDHEAJMPMI);
		}
		if (BHHGAOODPKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BHHGAOODPKH);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ODABMLGKIBL);
		}
		if (PFMGBJIDGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PFMGBJIDGNE);
		}
		if (PBHHECOBOFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PBHHECOBOFA);
		}
		if (GPCIFLCECJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GPCIFLCECJG);
		}
		if (NPKPGBPNFMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NPKPGBPNFMO);
		}
	}

	[DebuggerNonUserCode]
	public IJKBDEFCBOC()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IJKBDEFCBOC Clone()
	{
		return new IJKBDEFCBOC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJKBDEFCBOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CKDHEAJMPMI != 0)
			{
				CKDHEAJMPMI = FAGMGGJEEDO.CKDHEAJMPMI;
			}
			if (FAGMGGJEEDO.BHHGAOODPKH.Length != 0)
			{
				BHHGAOODPKH = FAGMGGJEEDO.BHHGAOODPKH;
			}
			if (FAGMGGJEEDO.ODABMLGKIBL.Length != 0)
			{
				ODABMLGKIBL = FAGMGGJEEDO.ODABMLGKIBL;
			}
			if (FAGMGGJEEDO.PFMGBJIDGNE != 0)
			{
				PFMGBJIDGNE = FAGMGGJEEDO.PFMGBJIDGNE;
			}
			if (FAGMGGJEEDO.PBHHECOBOFA != 0)
			{
				PBHHECOBOFA = FAGMGGJEEDO.PBHHECOBOFA;
			}
			if (FAGMGGJEEDO.GPCIFLCECJG != 0)
			{
				GPCIFLCECJG = FAGMGGJEEDO.GPCIFLCECJG;
			}
			if (FAGMGGJEEDO.NPKPGBPNFMO.Length != 0)
			{
				NPKPGBPNFMO = FAGMGGJEEDO.NPKPGBPNFMO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJKBDEFCBOC);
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
				CKDHEAJMPMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BHHGAOODPKH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				ODABMLGKIBL = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				PFMGBJIDGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PBHHECOBOFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GPCIFLCECJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				NPKPGBPNFMO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CKDHEAJMPMI != 0)
		{
			num ^= CKDHEAJMPMI.GetHashCode();
		}
		if (BHHGAOODPKH.Length != 0)
		{
			num ^= BHHGAOODPKH.GetHashCode();
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (PFMGBJIDGNE != 0)
		{
			num ^= PFMGBJIDGNE.GetHashCode();
		}
		if (PBHHECOBOFA != 0)
		{
			num ^= PBHHECOBOFA.GetHashCode();
		}
		if (GPCIFLCECJG != 0)
		{
			num ^= GPCIFLCECJG.GetHashCode();
		}
		if (NPKPGBPNFMO.Length != 0)
		{
			num ^= NPKPGBPNFMO.GetHashCode();
		}
		return num;
	}
}
