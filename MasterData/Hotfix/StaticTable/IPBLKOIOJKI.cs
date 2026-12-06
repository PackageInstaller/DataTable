using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IPBLKOIOJKI : FNJFJGIKAEC, IMessage<IPBLKOIOJKI>, IMessage, IEquatable<IPBLKOIOJKI>, IDeepCloneable<IPBLKOIOJKI>
{
	private static readonly MessageParser<IPBLKOIOJKI> MMNJJHHIGGP = new MessageParser<IPBLKOIOJKI>(() => new IPBLKOIOJKI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int AOKPPFCGCID = 3;

	private uint MBFAFAACOMD;

	public const int GGOECJMOCLC = 4;

	private string BIEBIKNGKIC = "";

	public const int GCDPNIAGFDI = 5;

	private string OFPHJABODPE = "";

	public const int APPBKACHGME = 6;

	private string ELEOMOJGHCM = "";

	public const int INJBKIFGGLM = 7;

	private uint JGMJOLJEIPC;

	public const int MNNKPKFLFAO = 8;

	private string PFIHDJIBCEG = "";

	public const int GDKHBOOJABM = 9;

	private uint AGOIOPCCHFG;

	public const int JPJGMKPMCFB = 10;

	private uint DBGIFFDLGML;

	public const int JCFHPJIGFEG = 11;

	private uint IBKCHGEGBII;

	public const int IDHPDIMJJDO = 12;

	private double LFJBMNMFAJN;

	public const int INBKHIOJCFE = 13;

	private double LICEBDADLHA;

	public const int CCJCFAFDGNP = 14;

	private uint JJEAOMBBFED;

	public const int MJBPDGNDJGN = 15;

	private uint HEGLOHLJPIK;

	[DebuggerNonUserCode]
	public static MessageParser<IPBLKOIOJKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleObstacleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKFIDNJMIKI
	{
		get
		{
			return MBFAFAACOMD;
		}
		set
		{
			MBFAFAACOMD = value;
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
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KIGDECNBDCI
	{
		get
		{
			return ELEOMOJGHCM;
		}
		set
		{
			ELEOMOJGHCM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MENLLBMOFAN
	{
		get
		{
			return JGMJOLJEIPC;
		}
		set
		{
			JGMJOLJEIPC = value;
		}
	}

	[DebuggerNonUserCode]
	public string NCOECNBFLJI
	{
		get
		{
			return PFIHDJIBCEG;
		}
		set
		{
			PFIHDJIBCEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJHKDMHGAMB
	{
		get
		{
			return DBGIFFDLGML;
		}
		set
		{
			DBGIFFDLGML = value;
		}
	}

	[DebuggerNonUserCode]
	public uint POBEMHEDOHA
	{
		get
		{
			return IBKCHGEGBII;
		}
		set
		{
			IBKCHGEGBII = value;
		}
	}

	[DebuggerNonUserCode]
	public double DLDLDJHLBNE
	{
		get
		{
			return LFJBMNMFAJN;
		}
		set
		{
			LFJBMNMFAJN = value;
		}
	}

	[DebuggerNonUserCode]
	public double FOGMHJNHJAF
	{
		get
		{
			return LICEBDADLHA;
		}
		set
		{
			LICEBDADLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IKNMNCMPEJI
	{
		get
		{
			return JJEAOMBBFED;
		}
		set
		{
			JJEAOMBBFED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OONPJKNBDIN => OKFIDNJMIKI;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public string OFPNKNNLKLM => KIGDECNBDCI;

	public uint JCEKLIHFICP => MENLLBMOFAN;

	public string DCLNOPPLFDE => NCOECNBFLJI;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint MOMBAJODEDN => LJHKDMHGAMB;

	public uint DHPJHEPAEGC => POBEMHEDOHA;

	public double NMLBMHIMBDI => DLDLDJHLBNE;

	public double PJGFCFFABGP => FOGMHJNHJAF;

	public uint MMPKIBMDAFH => IKNMNCMPEJI;

	public uint DJDIEELCCBG => CEHCLFNIAGB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OKFIDNJMIKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKFIDNJMIKI);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (KIGDECNBDCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KIGDECNBDCI);
		}
		if (MENLLBMOFAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MENLLBMOFAN);
		}
		if (NCOECNBFLJI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NCOECNBFLJI);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (LJHKDMHGAMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJHKDMHGAMB);
		}
		if (POBEMHEDOHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POBEMHEDOHA);
		}
		if (DLDLDJHLBNE != 0.0)
		{
			num += 9;
		}
		if (FOGMHJNHJAF != 0.0)
		{
			num += 9;
		}
		if (IKNMNCMPEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKNMNCMPEJI);
		}
		if (CEHCLFNIAGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEHCLFNIAGB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IPBLKOIOJKI Clone()
	{
		return new IPBLKOIOJKI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OKFIDNJMIKI != 0)
		{
			num ^= OKFIDNJMIKI.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (KIGDECNBDCI.Length != 0)
		{
			num ^= KIGDECNBDCI.GetHashCode();
		}
		if (MENLLBMOFAN != 0)
		{
			num ^= MENLLBMOFAN.GetHashCode();
		}
		if (NCOECNBFLJI.Length != 0)
		{
			num ^= NCOECNBFLJI.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (LJHKDMHGAMB != 0)
		{
			num ^= LJHKDMHGAMB.GetHashCode();
		}
		if (POBEMHEDOHA != 0)
		{
			num ^= POBEMHEDOHA.GetHashCode();
		}
		if (DLDLDJHLBNE != 0.0)
		{
			num ^= DLDLDJHLBNE.GetHashCode();
		}
		if (FOGMHJNHJAF != 0.0)
		{
			num ^= FOGMHJNHJAF.GetHashCode();
		}
		if (IKNMNCMPEJI != 0)
		{
			num ^= IKNMNCMPEJI.GetHashCode();
		}
		if (CEHCLFNIAGB != 0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IPBLKOIOJKI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OKFIDNJMIKI != FAGMGGJEEDO.OKFIDNJMIKI)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (KIGDECNBDCI != FAGMGGJEEDO.KIGDECNBDCI)
		{
			return false;
		}
		if (MENLLBMOFAN != FAGMGGJEEDO.MENLLBMOFAN)
		{
			return false;
		}
		if (NCOECNBFLJI != FAGMGGJEEDO.NCOECNBFLJI)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (LJHKDMHGAMB != FAGMGGJEEDO.LJHKDMHGAMB)
		{
			return false;
		}
		if (POBEMHEDOHA != FAGMGGJEEDO.POBEMHEDOHA)
		{
			return false;
		}
		if (DLDLDJHLBNE != FAGMGGJEEDO.DLDLDJHLBNE)
		{
			return false;
		}
		if (FOGMHJNHJAF != FAGMGGJEEDO.FOGMHJNHJAF)
		{
			return false;
		}
		if (IKNMNCMPEJI != FAGMGGJEEDO.IKNMNCMPEJI)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IPBLKOIOJKI(IPBLKOIOJKI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MBFAFAACOMD = FAGMGGJEEDO.MBFAFAACOMD;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		ELEOMOJGHCM = FAGMGGJEEDO.ELEOMOJGHCM;
		JGMJOLJEIPC = FAGMGGJEEDO.JGMJOLJEIPC;
		PFIHDJIBCEG = FAGMGGJEEDO.PFIHDJIBCEG;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		DBGIFFDLGML = FAGMGGJEEDO.DBGIFFDLGML;
		IBKCHGEGBII = FAGMGGJEEDO.IBKCHGEGBII;
		LFJBMNMFAJN = FAGMGGJEEDO.LFJBMNMFAJN;
		LICEBDADLHA = FAGMGGJEEDO.LICEBDADLHA;
		JJEAOMBBFED = FAGMGGJEEDO.JJEAOMBBFED;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OKFIDNJMIKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				KIGDECNBDCI = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				MENLLBMOFAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				NCOECNBFLJI = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				LJHKDMHGAMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				POBEMHEDOHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 97u:
				DLDLDJHLBNE = NJLELAOLJLP.ReadDouble();
				break;
			case 105u:
				FOGMHJNHJAF = NJLELAOLJLP.ReadDouble();
				break;
			case 112u:
				IKNMNCMPEJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPBLKOIOJKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OKFIDNJMIKI != 0)
			{
				OKFIDNJMIKI = FAGMGGJEEDO.OKFIDNJMIKI;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.KIGDECNBDCI.Length != 0)
			{
				KIGDECNBDCI = FAGMGGJEEDO.KIGDECNBDCI;
			}
			if (FAGMGGJEEDO.MENLLBMOFAN != 0)
			{
				MENLLBMOFAN = FAGMGGJEEDO.MENLLBMOFAN;
			}
			if (FAGMGGJEEDO.NCOECNBFLJI.Length != 0)
			{
				NCOECNBFLJI = FAGMGGJEEDO.NCOECNBFLJI;
			}
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.LJHKDMHGAMB != 0)
			{
				LJHKDMHGAMB = FAGMGGJEEDO.LJHKDMHGAMB;
			}
			if (FAGMGGJEEDO.POBEMHEDOHA != 0)
			{
				POBEMHEDOHA = FAGMGGJEEDO.POBEMHEDOHA;
			}
			if (FAGMGGJEEDO.DLDLDJHLBNE != 0.0)
			{
				DLDLDJHLBNE = FAGMGGJEEDO.DLDLDJHLBNE;
			}
			if (FAGMGGJEEDO.FOGMHJNHJAF != 0.0)
			{
				FOGMHJNHJAF = FAGMGGJEEDO.FOGMHJNHJAF;
			}
			if (FAGMGGJEEDO.IKNMNCMPEJI != 0)
			{
				IKNMNCMPEJI = FAGMGGJEEDO.IKNMNCMPEJI;
			}
			if (FAGMGGJEEDO.CEHCLFNIAGB != 0)
			{
				CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPBLKOIOJKI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OKFIDNJMIKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OKFIDNJMIKI);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (KIGDECNBDCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KIGDECNBDCI);
		}
		if (MENLLBMOFAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MENLLBMOFAN);
		}
		if (NCOECNBFLJI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NCOECNBFLJI);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (LJHKDMHGAMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LJHKDMHGAMB);
		}
		if (POBEMHEDOHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(POBEMHEDOHA);
		}
		if (DLDLDJHLBNE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(DLDLDJHLBNE);
		}
		if (FOGMHJNHJAF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(105);
			PIDKCNDGKEF.WriteDouble(FOGMHJNHJAF);
		}
		if (IKNMNCMPEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(IKNMNCMPEJI);
		}
		if (CEHCLFNIAGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CEHCLFNIAGB);
		}
	}

	[DebuggerNonUserCode]
	public IPBLKOIOJKI()
	{
	}
}
