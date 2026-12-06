using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HAIINOBKBPL : FNJFJGIKAEC, IMessage<HAIINOBKBPL>, IMessage, IEquatable<HAIINOBKBPL>, IDeepCloneable<HAIINOBKBPL>, OCKHJIPBLAO
{
	private static readonly MessageParser<HAIINOBKBPL> MMNJJHHIGGP = new MessageParser<HAIINOBKBPL>(() => new HAIINOBKBPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GOJLKMKGBLC = 2;

	private uint BMEFHNGEEOD;

	public const int GJDFECEFKLB = 3;

	private string BNOODDOANJG = "";

	public const int PPDHGNAPELB = 4;

	private uint BIOPOKPCGKN;

	public const int DPJGDPCIHJF = 5;

	private string JPBLBKPBEDN = "";

	public const int KIBOMHBHEGB = 6;

	private uint IMEHKGBBKDH;

	public const int ILJOHIMALLH = 7;

	private string IKNPGCILNPM = "";

	public const int OCIFKELGKLC = 8;

	private uint JFDMILHMCKL;

	public const int HACAIKBOLKD = 9;

	private string MPMMHGOFNOF = "";

	public const int GGILDNOKENK = 10;

	private uint DOFGAJEIMJF;

	public const int NNAPHAIFLHK = 11;

	private string LJKHIILNDGD = "";

	public const int GDCHLNMAAPI = 12;

	private uint KBPDGBNNFCJ;

	public const int PMJFCLICNIC = 13;

	private string HNMHGELCCPE = "";

	public const int HHKGMJMBENG = 14;

	private uint DEPGKMOAAMA;

	public const int LNAIOBGLMLM = 15;

	private string EKLJINKPADK = "";

	public const int AAIFBOKFKBN = 16;

	private uint PACLGAJOCFI;

	public const int FJLHLBPNLJF = 17;

	private string DNNLMFHNLFC = "";

	public const int HDCJFCFBKDF = 18;

	private uint LDGNPGAFFPA;

	public const int DBFPNKFDIMA = 19;

	private string KIIPAMGNMOF = "";

	public const int BFAIJJAFJOP = 20;

	private uint NCGDMFFPLMA;

	public const int DMIGLFKBLFJ = 21;

	private string JCKONMJDPFO = "";

	public List<int> AIIMBNCFMCB = new List<int>();

	public List<int> CNHLELMHBPL;

	public readonly Dictionary<DevelopProperty, PCJGENGEDPM> PBILEADGGAK = new Dictionary<DevelopProperty, PCJGENGEDPM>();

	[DebuggerNonUserCode]
	public static MessageParser<HAIINOBKBPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModificationGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DDEPLGFNFGK
	{
		get
		{
			return BMEFHNGEEOD;
		}
		set
		{
			BMEFHNGEEOD = value;
		}
	}

	[DebuggerNonUserCode]
	public string IJIMOBLPHDH
	{
		get
		{
			return BNOODDOANJG;
		}
		set
		{
			BNOODDOANJG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KOAFIDMDAAA
	{
		get
		{
			return BIOPOKPCGKN;
		}
		set
		{
			BIOPOKPCGKN = value;
		}
	}

	[DebuggerNonUserCode]
	public string GMICMODELOK
	{
		get
		{
			return JPBLBKPBEDN;
		}
		set
		{
			JPBLBKPBEDN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint INAEBLEEBBN
	{
		get
		{
			return IMEHKGBBKDH;
		}
		set
		{
			IMEHKGBBKDH = value;
		}
	}

	[DebuggerNonUserCode]
	public string PDMACIACABJ
	{
		get
		{
			return IKNPGCILNPM;
		}
		set
		{
			IKNPGCILNPM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AKPJHAHNFCM
	{
		get
		{
			return JFDMILHMCKL;
		}
		set
		{
			JFDMILHMCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public string OHJBHALLNIG
	{
		get
		{
			return MPMMHGOFNOF;
		}
		set
		{
			MPMMHGOFNOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BFPOHIEOIDK
	{
		get
		{
			return DOFGAJEIMJF;
		}
		set
		{
			DOFGAJEIMJF = value;
		}
	}

	[DebuggerNonUserCode]
	public string HAMLMALCHCG
	{
		get
		{
			return LJKHIILNDGD;
		}
		set
		{
			LJKHIILNDGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AACONAHPLPK
	{
		get
		{
			return KBPDGBNNFCJ;
		}
		set
		{
			KBPDGBNNFCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AILOGGOBHIP
	{
		get
		{
			return HNMHGELCCPE;
		}
		set
		{
			HNMHGELCCPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DOGEMBBOJPO
	{
		get
		{
			return DEPGKMOAAMA;
		}
		set
		{
			DEPGKMOAAMA = value;
		}
	}

	[DebuggerNonUserCode]
	public string IMNAHCDMCGI
	{
		get
		{
			return EKLJINKPADK;
		}
		set
		{
			EKLJINKPADK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NEKKCBLJAEP
	{
		get
		{
			return PACLGAJOCFI;
		}
		set
		{
			PACLGAJOCFI = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHLPALPFCBJ
	{
		get
		{
			return DNNLMFHNLFC;
		}
		set
		{
			DNNLMFHNLFC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GHCMAEKBNDB
	{
		get
		{
			return LDGNPGAFFPA;
		}
		set
		{
			LDGNPGAFFPA = value;
		}
	}

	[DebuggerNonUserCode]
	public string FECMPFGFLHA
	{
		get
		{
			return KIIPAMGNMOF;
		}
		set
		{
			KIIPAMGNMOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MJMCIDBFHGH
	{
		get
		{
			return NCGDMFFPLMA;
		}
		set
		{
			NCGDMFFPLMA = value;
		}
	}

	[DebuggerNonUserCode]
	public string MAEEDEMIAJM
	{
		get
		{
			return JCKONMJDPFO;
		}
		set
		{
			JCKONMJDPFO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BLECPOMJABN => DDEPLGFNFGK;

	public string BKDKGELCHAE => IJIMOBLPHDH;

	public uint IMEALLNJJLG => KOAFIDMDAAA;

	public string ALLGINPKAFL => GMICMODELOK;

	public uint DPNAIBBCJGM => INAEBLEEBBN;

	public string BOBGLKILBME => PDMACIACABJ;

	public uint GMIPNBBCING => AKPJHAHNFCM;

	public string GKLJLOOAEEG => OHJBHALLNIG;

	public uint HBAMEBBENMP => BFPOHIEOIDK;

	public string LDMBAAENBIA => HAMLMALCHCG;

	public uint EJPCNAMLPFL => AACONAHPLPK;

	public string AIJOAEAFBAP => AILOGGOBHIP;

	public uint DODLOMBLGNI => DOGEMBBOJPO;

	public string JLEFIBKEMFF => IMNAHCDMCGI;

	public uint MIGGEBNJFHN => NEKKCBLJAEP;

	public string PGBALKNOAPH => BHLPALPFCBJ;

	public uint EEMACJPPKKJ => GHCMAEKBNDB;

	public string ACPPMACCKMB => FECMPFGFLHA;

	public uint IALMENFPLBA => MJMCIDBFHGH;

	public string EINAJNLCKND => MAEEDEMIAJM;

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
				DDEPLGFNFGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				IJIMOBLPHDH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				KOAFIDMDAAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GMICMODELOK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				INAEBLEEBBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				PDMACIACABJ = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				AKPJHAHNFCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				OHJBHALLNIG = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				BFPOHIEOIDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				HAMLMALCHCG = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				AACONAHPLPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				AILOGGOBHIP = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				DOGEMBBOJPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				IMNAHCDMCGI = NJLELAOLJLP.ReadString();
				break;
			case 128u:
				NEKKCBLJAEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				BHLPALPFCBJ = NJLELAOLJLP.ReadString();
				break;
			case 144u:
				GHCMAEKBNDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				FECMPFGFLHA = NJLELAOLJLP.ReadString();
				break;
			case 160u:
				MJMCIDBFHGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
				MAEEDEMIAJM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public void Init()
	{
		AIIMBNCFMCB = AOLHCJJKHBA(FECMPFGFLHA);
		BBIDDLJGLDO();
	}

	[DebuggerNonUserCode]
	public HAIINOBKBPL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAIINOBKBPL);
	}

	[DebuggerNonUserCode]
	public bool Equals(HAIINOBKBPL FAGMGGJEEDO)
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
		if (DDEPLGFNFGK != FAGMGGJEEDO.DDEPLGFNFGK)
		{
			return false;
		}
		if (IJIMOBLPHDH != FAGMGGJEEDO.IJIMOBLPHDH)
		{
			return false;
		}
		if (KOAFIDMDAAA != FAGMGGJEEDO.KOAFIDMDAAA)
		{
			return false;
		}
		if (GMICMODELOK != FAGMGGJEEDO.GMICMODELOK)
		{
			return false;
		}
		if (INAEBLEEBBN != FAGMGGJEEDO.INAEBLEEBBN)
		{
			return false;
		}
		if (PDMACIACABJ != FAGMGGJEEDO.PDMACIACABJ)
		{
			return false;
		}
		if (AKPJHAHNFCM != FAGMGGJEEDO.AKPJHAHNFCM)
		{
			return false;
		}
		if (OHJBHALLNIG != FAGMGGJEEDO.OHJBHALLNIG)
		{
			return false;
		}
		if (BFPOHIEOIDK != FAGMGGJEEDO.BFPOHIEOIDK)
		{
			return false;
		}
		if (HAMLMALCHCG != FAGMGGJEEDO.HAMLMALCHCG)
		{
			return false;
		}
		if (AACONAHPLPK != FAGMGGJEEDO.AACONAHPLPK)
		{
			return false;
		}
		if (AILOGGOBHIP != FAGMGGJEEDO.AILOGGOBHIP)
		{
			return false;
		}
		if (DOGEMBBOJPO != FAGMGGJEEDO.DOGEMBBOJPO)
		{
			return false;
		}
		if (IMNAHCDMCGI != FAGMGGJEEDO.IMNAHCDMCGI)
		{
			return false;
		}
		if (NEKKCBLJAEP != FAGMGGJEEDO.NEKKCBLJAEP)
		{
			return false;
		}
		if (BHLPALPFCBJ != FAGMGGJEEDO.BHLPALPFCBJ)
		{
			return false;
		}
		if (GHCMAEKBNDB != FAGMGGJEEDO.GHCMAEKBNDB)
		{
			return false;
		}
		if (FECMPFGFLHA != FAGMGGJEEDO.FECMPFGFLHA)
		{
			return false;
		}
		if (MJMCIDBFHGH != FAGMGGJEEDO.MJMCIDBFHGH)
		{
			return false;
		}
		if (MAEEDEMIAJM != FAGMGGJEEDO.MAEEDEMIAJM)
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

	public int ADFONLDBDIM()
	{
		if (int.TryParse(MAEEDEMIAJM, out var result))
		{
			return result;
		}
		return 0;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DDEPLGFNFGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDEPLGFNFGK);
		}
		if (IJIMOBLPHDH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJIMOBLPHDH);
		}
		if (KOAFIDMDAAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOAFIDMDAAA);
		}
		if (GMICMODELOK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GMICMODELOK);
		}
		if (INAEBLEEBBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INAEBLEEBBN);
		}
		if (PDMACIACABJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PDMACIACABJ);
		}
		if (AKPJHAHNFCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKPJHAHNFCM);
		}
		if (OHJBHALLNIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OHJBHALLNIG);
		}
		if (BFPOHIEOIDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFPOHIEOIDK);
		}
		if (HAMLMALCHCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HAMLMALCHCG);
		}
		if (AACONAHPLPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AACONAHPLPK);
		}
		if (AILOGGOBHIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AILOGGOBHIP);
		}
		if (DOGEMBBOJPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOGEMBBOJPO);
		}
		if (IMNAHCDMCGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMNAHCDMCGI);
		}
		if (NEKKCBLJAEP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NEKKCBLJAEP);
		}
		if (BHLPALPFCBJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BHLPALPFCBJ);
		}
		if (GHCMAEKBNDB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GHCMAEKBNDB);
		}
		if (FECMPFGFLHA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FECMPFGFLHA);
		}
		if (MJMCIDBFHGH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MJMCIDBFHGH);
		}
		if (MAEEDEMIAJM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MAEEDEMIAJM);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HAIINOBKBPL(HAIINOBKBPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BMEFHNGEEOD = FAGMGGJEEDO.BMEFHNGEEOD;
		BNOODDOANJG = FAGMGGJEEDO.BNOODDOANJG;
		BIOPOKPCGKN = FAGMGGJEEDO.BIOPOKPCGKN;
		JPBLBKPBEDN = FAGMGGJEEDO.JPBLBKPBEDN;
		IMEHKGBBKDH = FAGMGGJEEDO.IMEHKGBBKDH;
		IKNPGCILNPM = FAGMGGJEEDO.IKNPGCILNPM;
		JFDMILHMCKL = FAGMGGJEEDO.JFDMILHMCKL;
		MPMMHGOFNOF = FAGMGGJEEDO.MPMMHGOFNOF;
		DOFGAJEIMJF = FAGMGGJEEDO.DOFGAJEIMJF;
		LJKHIILNDGD = FAGMGGJEEDO.LJKHIILNDGD;
		KBPDGBNNFCJ = FAGMGGJEEDO.KBPDGBNNFCJ;
		HNMHGELCCPE = FAGMGGJEEDO.HNMHGELCCPE;
		DEPGKMOAAMA = FAGMGGJEEDO.DEPGKMOAAMA;
		EKLJINKPADK = FAGMGGJEEDO.EKLJINKPADK;
		PACLGAJOCFI = FAGMGGJEEDO.PACLGAJOCFI;
		DNNLMFHNLFC = FAGMGGJEEDO.DNNLMFHNLFC;
		LDGNPGAFFPA = FAGMGGJEEDO.LDGNPGAFFPA;
		KIIPAMGNMOF = FAGMGGJEEDO.KIIPAMGNMOF;
		NCGDMFFPLMA = FAGMGGJEEDO.NCGDMFFPLMA;
		JCKONMJDPFO = FAGMGGJEEDO.JCKONMJDPFO;
	}

	public List<int> AOLHCJJKHBA(string ICGILLNFKMP)
	{
		string[] array = ICGILLNFKMP.Split(',');
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!(text == string.Empty) && int.TryParse(text, out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		return list;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DDEPLGFNFGK != 0)
		{
			num ^= DDEPLGFNFGK.GetHashCode();
		}
		if (IJIMOBLPHDH.Length != 0)
		{
			num ^= IJIMOBLPHDH.GetHashCode();
		}
		if (KOAFIDMDAAA != 0)
		{
			num ^= KOAFIDMDAAA.GetHashCode();
		}
		if (GMICMODELOK.Length != 0)
		{
			num ^= GMICMODELOK.GetHashCode();
		}
		if (INAEBLEEBBN != 0)
		{
			num ^= INAEBLEEBBN.GetHashCode();
		}
		if (PDMACIACABJ.Length != 0)
		{
			num ^= PDMACIACABJ.GetHashCode();
		}
		if (AKPJHAHNFCM != 0)
		{
			num ^= AKPJHAHNFCM.GetHashCode();
		}
		if (OHJBHALLNIG.Length != 0)
		{
			num ^= OHJBHALLNIG.GetHashCode();
		}
		if (BFPOHIEOIDK != 0)
		{
			num ^= BFPOHIEOIDK.GetHashCode();
		}
		if (HAMLMALCHCG.Length != 0)
		{
			num ^= HAMLMALCHCG.GetHashCode();
		}
		if (AACONAHPLPK != 0)
		{
			num ^= AACONAHPLPK.GetHashCode();
		}
		if (AILOGGOBHIP.Length != 0)
		{
			num ^= AILOGGOBHIP.GetHashCode();
		}
		if (DOGEMBBOJPO != 0)
		{
			num ^= DOGEMBBOJPO.GetHashCode();
		}
		if (IMNAHCDMCGI.Length != 0)
		{
			num ^= IMNAHCDMCGI.GetHashCode();
		}
		if (NEKKCBLJAEP != 0)
		{
			num ^= NEKKCBLJAEP.GetHashCode();
		}
		if (BHLPALPFCBJ.Length != 0)
		{
			num ^= BHLPALPFCBJ.GetHashCode();
		}
		if (GHCMAEKBNDB != 0)
		{
			num ^= GHCMAEKBNDB.GetHashCode();
		}
		if (FECMPFGFLHA.Length != 0)
		{
			num ^= FECMPFGFLHA.GetHashCode();
		}
		if (MJMCIDBFHGH != 0)
		{
			num ^= MJMCIDBFHGH.GetHashCode();
		}
		if (MAEEDEMIAJM.Length != 0)
		{
			num ^= MAEEDEMIAJM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HAIINOBKBPL Clone()
	{
		return new HAIINOBKBPL(this);
	}

	public List<int> EOKLMPJCMEM()
	{
		return AIIMBNCFMCB;
	}

	private void BBIDDLJGLDO()
	{
		if (DDEPLGFNFGK != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.Hp, new PCJGENGEDPM(DDEPLGFNFGK, int.TryParse(IJIMOBLPHDH, out var result) ? result : 0));
			PBILEADGGAK.Add(DevelopProperty.MaxHp, new PCJGENGEDPM(DDEPLGFNFGK, int.TryParse(IJIMOBLPHDH, out var result2) ? result2 : 0));
		}
		if (KOAFIDMDAAA != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.Pow, new PCJGENGEDPM(KOAFIDMDAAA, int.TryParse(GMICMODELOK, out var result3) ? result3 : 0));
		}
		if (INAEBLEEBBN != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.ShieldArmor, new PCJGENGEDPM(INAEBLEEBBN, int.TryParse(PDMACIACABJ, out var result4) ? result4 : 0));
		}
		if (AKPJHAHNFCM != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.MaxWillValue, new PCJGENGEDPM(AKPJHAHNFCM, int.TryParse(OHJBHALLNIG, out var result5) ? result5 : 0));
		}
		if (BFPOHIEOIDK != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.SuppressValue, new PCJGENGEDPM(BFPOHIEOIDK, int.TryParse(HAMLMALCHCG, out var result6) ? result6 : 0));
		}
		if (AACONAHPLPK != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.Crit, new PCJGENGEDPM(AACONAHPLPK, int.TryParse(AILOGGOBHIP, out var result7) ? result7 : 0));
		}
		if (DOGEMBBOJPO != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.CritMult, new PCJGENGEDPM(DOGEMBBOJPO, int.TryParse(IMNAHCDMCGI, out var result8) ? result8 : 0));
		}
		if (NEKKCBLJAEP != 0)
		{
			PBILEADGGAK.Add(DevelopProperty.MaxAp, new PCJGENGEDPM(NEKKCBLJAEP, int.TryParse(BHLPALPFCBJ, out var result9) ? result9 : 0));
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HAIINOBKBPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DDEPLGFNFGK != 0)
			{
				DDEPLGFNFGK = FAGMGGJEEDO.DDEPLGFNFGK;
			}
			if (FAGMGGJEEDO.IJIMOBLPHDH.Length != 0)
			{
				IJIMOBLPHDH = FAGMGGJEEDO.IJIMOBLPHDH;
			}
			if (FAGMGGJEEDO.KOAFIDMDAAA != 0)
			{
				KOAFIDMDAAA = FAGMGGJEEDO.KOAFIDMDAAA;
			}
			if (FAGMGGJEEDO.GMICMODELOK.Length != 0)
			{
				GMICMODELOK = FAGMGGJEEDO.GMICMODELOK;
			}
			if (FAGMGGJEEDO.INAEBLEEBBN != 0)
			{
				INAEBLEEBBN = FAGMGGJEEDO.INAEBLEEBBN;
			}
			if (FAGMGGJEEDO.PDMACIACABJ.Length != 0)
			{
				PDMACIACABJ = FAGMGGJEEDO.PDMACIACABJ;
			}
			if (FAGMGGJEEDO.AKPJHAHNFCM != 0)
			{
				AKPJHAHNFCM = FAGMGGJEEDO.AKPJHAHNFCM;
			}
			if (FAGMGGJEEDO.OHJBHALLNIG.Length != 0)
			{
				OHJBHALLNIG = FAGMGGJEEDO.OHJBHALLNIG;
			}
			if (FAGMGGJEEDO.BFPOHIEOIDK != 0)
			{
				BFPOHIEOIDK = FAGMGGJEEDO.BFPOHIEOIDK;
			}
			if (FAGMGGJEEDO.HAMLMALCHCG.Length != 0)
			{
				HAMLMALCHCG = FAGMGGJEEDO.HAMLMALCHCG;
			}
			if (FAGMGGJEEDO.AACONAHPLPK != 0)
			{
				AACONAHPLPK = FAGMGGJEEDO.AACONAHPLPK;
			}
			if (FAGMGGJEEDO.AILOGGOBHIP.Length != 0)
			{
				AILOGGOBHIP = FAGMGGJEEDO.AILOGGOBHIP;
			}
			if (FAGMGGJEEDO.DOGEMBBOJPO != 0)
			{
				DOGEMBBOJPO = FAGMGGJEEDO.DOGEMBBOJPO;
			}
			if (FAGMGGJEEDO.IMNAHCDMCGI.Length != 0)
			{
				IMNAHCDMCGI = FAGMGGJEEDO.IMNAHCDMCGI;
			}
			if (FAGMGGJEEDO.NEKKCBLJAEP != 0)
			{
				NEKKCBLJAEP = FAGMGGJEEDO.NEKKCBLJAEP;
			}
			if (FAGMGGJEEDO.BHLPALPFCBJ.Length != 0)
			{
				BHLPALPFCBJ = FAGMGGJEEDO.BHLPALPFCBJ;
			}
			if (FAGMGGJEEDO.GHCMAEKBNDB != 0)
			{
				GHCMAEKBNDB = FAGMGGJEEDO.GHCMAEKBNDB;
			}
			if (FAGMGGJEEDO.FECMPFGFLHA.Length != 0)
			{
				FECMPFGFLHA = FAGMGGJEEDO.FECMPFGFLHA;
			}
			if (FAGMGGJEEDO.MJMCIDBFHGH != 0)
			{
				MJMCIDBFHGH = FAGMGGJEEDO.MJMCIDBFHGH;
			}
			if (FAGMGGJEEDO.MAEEDEMIAJM.Length != 0)
			{
				MAEEDEMIAJM = FAGMGGJEEDO.MAEEDEMIAJM;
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
		if (DDEPLGFNFGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DDEPLGFNFGK);
		}
		if (IJIMOBLPHDH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IJIMOBLPHDH);
		}
		if (KOAFIDMDAAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KOAFIDMDAAA);
		}
		if (GMICMODELOK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GMICMODELOK);
		}
		if (INAEBLEEBBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(INAEBLEEBBN);
		}
		if (PDMACIACABJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PDMACIACABJ);
		}
		if (AKPJHAHNFCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AKPJHAHNFCM);
		}
		if (OHJBHALLNIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OHJBHALLNIG);
		}
		if (BFPOHIEOIDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(BFPOHIEOIDK);
		}
		if (HAMLMALCHCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(HAMLMALCHCG);
		}
		if (AACONAHPLPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(AACONAHPLPK);
		}
		if (AILOGGOBHIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(AILOGGOBHIP);
		}
		if (DOGEMBBOJPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(DOGEMBBOJPO);
		}
		if (IMNAHCDMCGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(IMNAHCDMCGI);
		}
		if (NEKKCBLJAEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(NEKKCBLJAEP);
		}
		if (BHLPALPFCBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(BHLPALPFCBJ);
		}
		if (GHCMAEKBNDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(GHCMAEKBNDB);
		}
		if (FECMPFGFLHA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(FECMPFGFLHA);
		}
		if (MJMCIDBFHGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(MJMCIDBFHGH);
		}
		if (MAEEDEMIAJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(MAEEDEMIAJM);
		}
	}
}
