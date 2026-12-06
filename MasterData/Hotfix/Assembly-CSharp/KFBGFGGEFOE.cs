using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Sirenix.Utilities;

public class KFBGFGGEFOE
{
	[CompilerGenerated]
	private sealed class JGMINHGAINJ
	{
		public KFBGFGGEFOE mapData;

		public uint secondBuildId;

		public uint thirdBuildId;

		public JGMINHGAINJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal int MJPIHMMBDIO(EBKDDIEBKNH a, EBKDDIEBKNH b)
		{
			int num = ((a.BJHIGAPDGBP != mapData.HOGIJJNNCAM) ? 8 : 0);
			int num2 = ((b.BJHIGAPDGBP != mapData.HOGIJJNNCAM) ? 8 : 0);
			int num3 = ((a.BJHIGAPDGBP != secondBuildId) ? 4 : 0);
			int num4 = ((b.BJHIGAPDGBP != secondBuildId) ? 4 : 0);
			int num5 = ((a.BJHIGAPDGBP != thirdBuildId) ? 2 : 0);
			int num6 = ((b.BJHIGAPDGBP != thirdBuildId) ? 2 : 0);
			return (num + num3 + num5).CompareTo(num2 + num4 + num6);
		}
	}

	[CompilerGenerated]
	private sealed class OKJHIJCIENB
	{
		public uint buildInfoType;

		internal bool LPFAMJPFLAO(uint chipId)
		{
			return LKPKEOCIFAI.MLIHMGHKANI.GetDataById(chipId).EJGJCAEJMCO == buildInfoType;
		}

		public OKJHIJCIENB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private IKNJDCOHGPN NEEBPPIPBBP;

	public readonly SortedDictionary<uint, List<NKMCHLKBPPN>> KLHEOOHKLPE = new SortedDictionary<uint, List<NKMCHLKBPPN>>();

	private readonly Dictionary<uint, GCKIFJJBDKO> FPJPHLPBKPC = new Dictionary<uint, GCKIFJJBDKO>();

	private readonly Dictionary<uint, uint> DCKNBBBBHGK = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, FBGCLIOMHED> GKCDMDCCDPM = new Dictionary<uint, FBGCLIOMHED>();

	private readonly Dictionary<uint, MFBDLPIDKCB> EGFODEDJEMP = new Dictionary<uint, MFBDLPIDKCB>();

	private readonly Dictionary<uint, uint> PMEPJLDAELA = new Dictionary<uint, uint>();

	private readonly HashSet<uint> FNPNPAKLELA = new HashSet<uint>();

	private readonly HashSet<uint> KNCGPLBPPII = new HashSet<uint>();

	private readonly Dictionary<uint, List<uint>> CNGLMMKGIFI = new Dictionary<uint, List<uint>>();

	private readonly List<AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB> NJIBKJLDKMI = new List<AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB>();

	private readonly Dictionary<uint, List<KeyValuePair<uint, uint>>> EAMIOFJANAA = new Dictionary<uint, List<KeyValuePair<uint, uint>>>();

	[CompilerGenerated]
	private bool NDLDOKJLJNO__BackingField;

	public JOINEEFKECC NNJELAHPNIH;

	[CompilerGenerated]
	private uint IJJLGPJIBBH__BackingField;

	private uint HHDPBEDNLAE;

	private uint EJMMGNCKOIE;

	[CompilerGenerated]
	private int HGEIAECGMDI__BackingField;

	[CompilerGenerated]
	private int NFHMBJGFGAJ__BackingField;

	[CompilerGenerated]
	private bool MELGPANBDJB__BackingField;

	[CompilerGenerated]
	private uint EICCLDDFFDF__BackingField = 1u;

	[CompilerGenerated]
	private uint AIHOJHNMNGF__BackingField;

	[CompilerGenerated]
	private uint ELDBCAKNDED__BackingField = 1u;

	[CompilerGenerated]
	private EFLNMGLDPLL HHLLELFNCNJ__BackingField;

	private readonly List<uint> COPGNHIBFDJ = new List<uint>();

	private List<(uint, uint)> DKGNAFLFKMC = new List<(uint, uint)>();

	private Dictionary<uint, bool> HCDFAEGFOBO = new Dictionary<uint, bool>();

	public bool JBHKEJBKMHB
	{
		[CompilerGenerated]
		get
		{
			return NDLDOKJLJNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDLDOKJLJNO__BackingField = value;
		}
	}

	public uint HOGIJJNNCAM
	{
		[CompilerGenerated]
		get
		{
			return IJJLGPJIBBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJJLGPJIBBH__BackingField = value;
		}
	}

	public uint PINOENKOCNO
	{
		get
		{
			HICCBMLOGAL hICCBMLOGAL = IKNJDCOHGPN.GMBACJEEACH().MFHLNIOHNNB;
			if (HHDPBEDNLAE == 0 && hICCBMLOGAL != null)
			{
				HHDPBEDNLAE = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(hICCBMLOGAL.NEHAAJCANMG).DGJHIICEALL;
			}
			return HHDPBEDNLAE;
		}
	}

	public uint PEOPIGNALKL
	{
		get
		{
			HICCBMLOGAL hICCBMLOGAL = NEEBPPIPBBP.MFHLNIOHNNB;
			if (EJMMGNCKOIE == 0 && hICCBMLOGAL != null)
			{
				EJMMGNCKOIE = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(hICCBMLOGAL.NEHAAJCANMG).BMJEHAKFPGC;
			}
			return EJMMGNCKOIE;
		}
	}

	public int JNIPKAKJKPG
	{
		[CompilerGenerated]
		get
		{
			return HGEIAECGMDI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGEIAECGMDI__BackingField = value;
		}
	}

	public int NFFHFDOLJMJ
	{
		[CompilerGenerated]
		get
		{
			return NFHMBJGFGAJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFHMBJGFGAJ__BackingField = value;
		}
	}

	public bool JKCAMHCOPKP
	{
		[CompilerGenerated]
		get
		{
			return MELGPANBDJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MELGPANBDJB__BackingField = value;
		}
	}

	public uint IMAHLBHBNAM
	{
		[CompilerGenerated]
		get
		{
			return EICCLDDFFDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EICCLDDFFDF__BackingField = value;
		}
	}

	public uint JNLDNECLMAO
	{
		[CompilerGenerated]
		get
		{
			return AIHOJHNMNGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIHOJHNMNGF__BackingField = value;
		}
	}

	public uint KBJPDPDBEOL
	{
		[CompilerGenerated]
		get
		{
			return ELDBCAKNDED__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELDBCAKNDED__BackingField = value;
		}
	}

	public EFLNMGLDPLL DPPEPBPBADN
	{
		[CompilerGenerated]
		get
		{
			return HHLLELFNCNJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHLLELFNCNJ__BackingField = value;
		}
	}

	public RepeatedField<uint> LPILLEPNMCF()
	{
		return NNJELAHPNIH?.JECALPKCGAH?.LNACJKKBFCK;
	}

	public void AIECIAICOHF(AMFLDJALEND PAAIMGCBIGL)
	{
		NNJELAHPNIH = null;
		if (PAAIMGCBIGL.AKKEADBBHJL != null)
		{
			ILCHOHHABHG(PAAIMGCBIGL.AKKEADBBHJL);
		}
	}

	public uint AJOPJGAPAND(uint CNHOCHNLFNM)
	{
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(CNHOCHNLFNM);
		if (dataById != null)
		{
			uint num = OFHPOENIPAO(CNHOCHNLFNM);
			foreach (uint item in dataById.KAPIAFCKDFL)
			{
				if (num < item)
				{
					return item;
				}
			}
			return dataById.KAPIAFCKDFL[dataById.KAPIAFCKDFL.Count - 1];
		}
		return 0u;
	}

	public string FIOKPHBPJEI(uint JDIOPLGDMBD)
	{
		bool flag = PMEPJLDAELA.TryGetValue(JDIOPLGDMBD, out var value);
		GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		switch (dataById.OPODPLINMCK)
		{
		case 0u:
		{
			uint num = (flag ? value : dataById.MKLGCENPBKL);
			return $"{num}";
		}
		case 1u:
			return HOMJKCMHFCE.OEFJKLGKDEC(382093);
		case 2u:
			return HOMJKCMHFCE.OEFJKLGKDEC(382093);
		default:
			return "";
		}
	}

	public void GNPANKHPNIE()
	{
		NJIBKJLDKMI.Clear();
	}

	public void FCAJBGEDOKD(PMFIEECIOLP PAAIMGCBIGL)
	{
		NNJELAHPNIH = null;
		JNLDNECLMAO = 0u;
		GCKIFJJBDKO gCKIFJJBDKO = new GCKIFJJBDKO(PAAIMGCBIGL.FLECDLKDAFF);
		DPPEPBPBADN.BCCOMKBMHIJ.set_Item(PAAIMGCBIGL.FLECDLKDAFF.OMLLHNECHED, gCKIFJJBDKO);
		FPJPHLPBKPC.set_Item(PAAIMGCBIGL.FLECDLKDAFF.OMLLHNECHED, gCKIFJJBDKO);
		ILCHOHHABHG(PAAIMGCBIGL.AKKEADBBHJL);
		APPALMCAPJG(gCKIFJJBDKO, !PAAIMGCBIGL.FLECDLKDAFF.GKEMKIKHKPO);
	}

	public List<(uint, uint)> JIGCEJHGOIC()
	{
		DKGNAFLFKMC.Clear();
		foreach (KeyValuePair<uint, MFBDLPIDKCB> item in EGFODEDJEMP)
		{
			GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(item.Value.FLEJAHLLJLE);
			if (dataById != null && dataById.AOJLKMGGJCD == 0)
			{
				DKGNAFLFKMC.Add((item.Value.BDLBLCAEKGM, item.Value.FLEJAHLLJLE));
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in PMEPJLDAELA)
		{
			GLAEOGBHDCN dataById2 = LKPKEOCIFAI.JOLCLIENINI.GetDataById(item2.Key);
			if (dataById2 != null && dataById2.AOJLKMGGJCD == 0)
			{
				DKGNAFLFKMC.Add((0u, item2.Key));
			}
		}
		DKGNAFLFKMC.Sort();
		return DKGNAFLFKMC;
	}

	public int ONFAMALKAMF(uint FCNKJEKAFBP)
	{
		OKJHIJCIENB CS_0024_003C_003E8__locals2 = new OKJHIJCIENB();
		CS_0024_003C_003E8__locals2.buildInfoType = FCNKJEKAFBP;
		return Enumerable.Count(KNCGPLBPPII, (uint chipId) => LKPKEOCIFAI.MLIHMGHKANI.GetDataById(chipId).EJGJCAEJMCO == CS_0024_003C_003E8__locals2.buildInfoType);
	}

	public uint DHJKKMCLFOO()
	{
		return NNJELAHPNIH.FGGEABAEABB;
	}

	public bool BDJBLOOABPI(uint GLMHFKJLMDP, out FBGCLIOMHED CGHOGKPKNLE)
	{
		CGHOGKPKNLE = null;
		return GKCDMDCCDPM.TryGetValue(GLMHFKJLMDP, out CGHOGKPKNLE);
	}

	public List<EBKDDIEBKNH> MLDLNMMPCGG()
	{
		JGMINHGAINJ CS_0024_003C_003E8__locals17 = new JGMINHGAINJ();
		CS_0024_003C_003E8__locals17.mapData = NEEBPPIPBBP.EJCBONLLKJL;
		Dictionary<uint, bool> dictionary = CS_0024_003C_003E8__locals17.mapData.DEDIPFBFIJO();
		CS_0024_003C_003E8__locals17.secondBuildId = 0u;
		CS_0024_003C_003E8__locals17.thirdBuildId = 0u;
		foreach (KeyValuePair<uint, bool> item in dictionary)
		{
			foreach (KeyValuePair<uint, uint> item2 in CS_0024_003C_003E8__locals17.mapData.BEAKADDOIEF(item.Key, CS_0024_003C_003E8__locals17.mapData.HOGIJJNNCAM))
			{
				if (item2.Key != CS_0024_003C_003E8__locals17.mapData.HOGIJJNNCAM)
				{
					if (CS_0024_003C_003E8__locals17.secondBuildId == 0)
					{
						CS_0024_003C_003E8__locals17.secondBuildId = item2.Key;
					}
					else if (CS_0024_003C_003E8__locals17.thirdBuildId == 0)
					{
						CS_0024_003C_003E8__locals17.thirdBuildId = item2.Key;
						break;
					}
				}
			}
		}
		LKPKEOCIFAI.JFAJFNOCONN.ForcePreLoadAll();
		List<EBKDDIEBKNH> list = LKPKEOCIFAI.JFAJFNOCONN.GetList();
		list.Sort((EBKDDIEBKNH a, EBKDDIEBKNH b) =>
		{
			int num = ((a.BJHIGAPDGBP != CS_0024_003C_003E8__locals17.mapData.HOGIJJNNCAM) ? 8 : 0);
			int num2 = ((b.BJHIGAPDGBP != CS_0024_003C_003E8__locals17.mapData.HOGIJJNNCAM) ? 8 : 0);
			int num3 = ((a.BJHIGAPDGBP != CS_0024_003C_003E8__locals17.secondBuildId) ? 4 : 0);
			int num4 = ((b.BJHIGAPDGBP != CS_0024_003C_003E8__locals17.secondBuildId) ? 4 : 0);
			int num5 = ((a.BJHIGAPDGBP != CS_0024_003C_003E8__locals17.thirdBuildId) ? 2 : 0);
			int num6 = ((b.BJHIGAPDGBP != CS_0024_003C_003E8__locals17.thirdBuildId) ? 2 : 0);
			return (num + num3 + num5).CompareTo(num2 + num4 + num6);
		});
		return list;
	}

	public void EFNNOCCILPK(AEIBLAAKBKL DCAPJGFNDFA)
	{
		DPPEPBPBADN = new EFLNMGLDPLL(DCAPJGFNDFA.HAGABPMOGJI);
		IKACFGBNAMA();
		PMFOOKLLNDM();
		KBJPDPDBEOL++;
		if (DCAPJGFNDFA.HAGABPMOGJI.CONMKNPOAPA.Count > 0)
		{
			CNIPNIIJJEJ(DCAPJGFNDFA.HAGABPMOGJI.CONMKNPOAPA.First().OMLLHNECHED);
		}
	}

	public List<AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB> MKIHGGEICGG()
	{
		return NJIBKJLDKMI;
	}

	private void GFGNLLIGNFO(uint HFCFDDKEHJO)
	{
		ANBOEHADODB dataById = LKPKEOCIFAI.KIIFNJAKODL.GetDataById(HFCFDDKEHJO);
		uint.Parse(dataById.BLBAOLKJKLI);
		uint.Parse(dataById.MLFAICGELIL);
	}

	public uint KCKOAEKADLD(uint BEANDEAELLB)
	{
		DCKNBBBBHGK.TryGetValue(BEANDEAELLB, out var value);
		return value;
	}

	private void HHCBGHOANIE(GCKIFJJBDKO HAODNBHIDML)
	{
		FKOJHNAGDJG fKOJHNAGDJG = DIPIFKBFLEK(HAODNBHIDML.OMLLHNECHED);
		if (fKOJHNAGDJG == null)
		{
			return;
		}
		uint num = uint.Parse(fKOJHNAGDJG.HLONONMPEDJ);
		if (KLHEOOHKLPE.TryGetValue(num, out var value))
		{
			foreach (NKMCHLKBPPN item in value)
			{
				if (item.EBGBJJIAFKH.OMLLHNECHED == HAODNBHIDML.OMLLHNECHED)
				{
					item.EENNBBCACIC = (HAODNBHIDML.CHBHOPHEGHL ? OIPECGCKCCB.Finish : OIPECGCKCCB.UnLock);
				}
				else
				{
					item.EENNBBCACIC = OIPECGCKCCB.Lock;
				}
			}
		}
		if (!HAODNBHIDML.CHBHOPHEGHL || !KLHEOOHKLPE.TryGetValue(num + 1, out var value2))
		{
			return;
		}
		foreach (NKMCHLKBPPN item2 in value2)
		{
			if (fKOJHNAGDJG.DDDLFFNACGN.Contains(item2.EBGBJJIAFKH.OMLLHNECHED.ToString()))
			{
				item2.EENNBBCACIC = OIPECGCKCCB.UnLock;
			}
		}
	}

	public RepeatedField<FBGCLIOMHED> NKCOLPMIOFP()
	{
		return NNJELAHPNIH?.NNLNCDFHMCM?.AIHNOHMJAKL;
	}

	private void EOGKHDNMIFL(EKHEIDDEGML FHHFMHNMCJK)
	{
		KNCGPLBPPII.Clear();
		KNCGPLBPPII.AddRange(FHHFMHNMCJK.BOGGAAAKMCA.Keys);
	}

	public bool EOMEPEJIIGG(uint ABPJPIICEOF)
	{
		PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(ABPJPIICEOF);
		ANBOEHADODB dataById2 = LKPKEOCIFAI.KIIFNJAKODL.GetDataById(dataById.FKJOIOICOPO, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return true;
		}
		switch (dataById.FKJOIOICOPO)
		{
		case 1u:
		{
			uint bEANDEAELLB = uint.Parse(dataById2.BLBAOLKJKLI);
			uint num3 = uint.Parse(dataById2.MLFAICGELIL);
			if (KCKOAEKADLD(bEANDEAELLB) >= num3)
			{
				return true;
			}
			break;
		}
		case 3u:
		{
			uint gLMHFKJLMDP = uint.Parse(dataById2.BLBAOLKJKLI);
			if (BDJBLOOABPI(gLMHFKJLMDP, out var CGHOGKPKNLE) && !CGHOGKPKNLE.PDEJHGJAKKO)
			{
				return true;
			}
			break;
		}
		case 4u:
		{
			uint num2 = uint.Parse(dataById2.BLBAOLKJKLI);
			if (JNIPKAKJKPG >= num2)
			{
				return true;
			}
			break;
		}
		case 5u:
		{
			uint num = uint.Parse(dataById2.BLBAOLKJKLI);
			if (NFFHFDOLJMJ >= num)
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	public string HCMAOFEHJED(uint JDIOPLGDMBD)
	{
		if (EGFODEDJEMP.TryGetValue(JDIOPLGDMBD, out var value))
		{
			JDIOPLGDMBD = value.FLEJAHLLJLE;
		}
		GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		switch (dataById.OPODPLINMCK)
		{
		case 0u:
		{
			uint num = value?.PLOJGEPEHHL ?? dataById.MKLGCENPBKL;
			return $"{num}";
		}
		case 1u:
			return HOMJKCMHFCE.OEFJKLGKDEC(382093);
		case 2u:
			return HOMJKCMHFCE.OEFJKLGKDEC(382093);
		default:
			return "";
		}
	}

	private void GLKNHIJFEPN(EKHEIDDEGML FHHFMHNMCJK)
	{
		EGFODEDJEMP.Clear();
		PMEPJLDAELA.Clear();
		foreach (KeyValuePair<uint, MFBDLPIDKCB> item in FHHFMHNMCJK.ANFKPNGPCAG)
		{
			EGFODEDJEMP.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, uint> item2 in FHHFMHNMCJK.MCBHOGDJEBO)
		{
			PMEPJLDAELA.Add(item2.Key, item2.Value);
		}
	}

	public List<uint> FNBPIHNEPNK(uint FEEMAKILMAO = 0u)
	{
		COPGNHIBFDJ.Clear();
		foreach (uint item in KNCGPLBPPII)
		{
			if (LKPKEOCIFAI.MLIHMGHKANI.GetDataById(item).ICLJHEGOPKG == FEEMAKILMAO || FEEMAKILMAO == 0)
			{
				COPGNHIBFDJ.Add(item);
			}
		}
		COPGNHIBFDJ.Sort((uint x, uint y) =>
		{
			uint num = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(x).HFECNFHCGGM;
			uint num2 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(y).HFECNFHCGGM;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
			return x.CompareTo(y) - dataById.IILPPJKCLIO.CompareTo(dataById2.IILPPJKCLIO) * 2;
		});
		return COPGNHIBFDJ;
	}

	public uint OFHPOENIPAO(uint CNHOCHNLFNM)
	{
		if (!DCKNBBBBHGK.TryGetValue(CNHOCHNLFNM, out var value))
		{
			return 0u;
		}
		return value;
	}

	public FKOJHNAGDJG DIPIFKBFLEK(uint LCOENBNFJBE)
	{
		return LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(LCOENBNFJBE);
	}

	public void EHNOADLJJJP(uint LCOENBNFJBE)
	{
		JNLDNECLMAO = LCOENBNFJBE;
	}

	public void MPMMMDLHDLL(EKHEIDDEGML FHHFMHNMCJK)
	{
		if (FHHFMHNMCJK != null)
		{
			JNIPKAKJKPG = (int)FHHFMHNMCJK.OGBKNMDCBFK;
			NFFHFDOLJMJ = (int)FHHFMHNMCJK.MJEEPGAOFKA;
			HOGIJJNNCAM = FHHFMHNMCJK.GBAHOHHICCB.HHOGJINJJFJ;
			JKCAMHCOPKP = FHHFMHNMCJK.GBAHOHHICCB.NNKDMPDBBEI.Count != 0;
			NNJELAHPNIH = FHHFMHNMCJK.NNJELAHPNIH;
			JBHKEJBKMHB = FHHFMHNMCJK.LKOIMBIFPLB;
			GJGDFNPLEEM(FHHFMHNMCJK);
			OPCFMDPEMHI(FHHFMHNMCJK);
			MCEGLAGHKPO(FHHFMHNMCJK);
			EOGKHDNMIFL(FHHFMHNMCJK);
			GLKNHIJFEPN(FHHFMHNMCJK);
			FAHLGLBBILD(FHHFMHNMCJK);
			KFPGBMBOHLO(FHHFMHNMCJK);
			IGMACFDCJJA(HOGIJJNNCAM);
		}
	}

	private void IKACFGBNAMA()
	{
		if (DPPEPBPBADN == null)
		{
			return;
		}
		FPJPHLPBKPC.Clear();
		foreach (KeyValuePair<uint, GCKIFJJBDKO> item in DPPEPBPBADN.BCCOMKBMHIJ)
		{
			FPJPHLPBKPC.Add(item.Key, item.Value);
		}
	}

	private void APPALMCAPJG(GCKIFJJBDKO JOIJOILJLBF, bool HNJIBCAJCLP = false)
	{
		FPJPHLPBKPC.set_Item(JOIJOILJLBF.OMLLHNECHED, JOIJOILJLBF);
		if (!HNJIBCAJCLP)
		{
			HHCBGHOANIE(JOIJOILJLBF);
		}
	}

	public List<uint> MJANDNAGIHA(uint EBIKBKEKOHI)
	{
		List<uint> list = new List<uint>();
		CNGLMMKGIFI.TryGetValue(EBIKBKEKOHI, out var value);
		if (value != null)
		{
			list.AddRange(value);
		}
		return list;
	}

	private void PMFOOKLLNDM()
	{
		RepeatedField<uint> repeatedField = null;
		if (FPJPHLPBKPC.TryGetValue(IMAHLBHBNAM, out var value))
		{
			string[] array = LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(value.OMLLHNECHED).DDDLFFNACGN.Split(',');
			RepeatedField<uint> repeatedField2 = new RepeatedField<uint>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Length > 0)
				{
					uint item = uint.Parse(text);
					repeatedField2.Add(item);
				}
			}
			if (FPJPHLPBKPC.TryGetValue(IMAHLBHBNAM, out var _))
			{
				repeatedField = (value.CHBHOPHEGHL ? repeatedField2 : new RepeatedField<uint> { IMAHLBHBNAM });
			}
		}
		KLHEOOHKLPE.Clear();
		foreach (KeyValuePair<uint, GCKIFJJBDKO> item2 in FPJPHLPBKPC)
		{
			FKOJHNAGDJG fKOJHNAGDJG = DIPIFKBFLEK(item2.Key);
			if (fKOJHNAGDJG == null || !uint.TryParse(fKOJHNAGDJG.HLONONMPEDJ, out var result))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"节点{item2.Key}没有配置节点库");
				continue;
			}
			NKMCHLKBPPN nKMCHLKBPPN = new NKMCHLKBPPN
			{
				EBGBJJIAFKH = item2.Value,
				EENNBBCACIC = OIPECGCKCCB.Lock
			};
			if (repeatedField == null)
			{
				if (result == 1)
				{
					nKMCHLKBPPN.EENNBBCACIC = OIPECGCKCCB.UnLock;
				}
			}
			else if (repeatedField.Contains(item2.Key))
			{
				nKMCHLKBPPN.EENNBBCACIC = OIPECGCKCCB.UnLock;
			}
			if (item2.Value.CHBHOPHEGHL)
			{
				nKMCHLKBPPN.EENNBBCACIC = OIPECGCKCCB.Finish;
			}
			if (KLHEOOHKLPE.TryGetValue(result, out var value3))
			{
				value3.Add(nKMCHLKBPPN);
				continue;
			}
			List<NKMCHLKBPPN> value4 = new List<NKMCHLKBPPN> { nKMCHLKBPPN };
			KLHEOOHKLPE.Add(result, value4);
		}
		foreach (KeyValuePair<uint, List<NKMCHLKBPPN>> item3 in KLHEOOHKLPE)
		{
			item3.Value.Sort((NKMCHLKBPPN x, NKMCHLKBPPN y) => x.EBGBJJIAFKH.OMLLHNECHED.CompareTo(y.EBGBJJIAFKH.OMLLHNECHED));
		}
	}

	public uint KCIPEFFOLKN()
	{
		uint lDIHPMLFLFA = KCKOAEKADLD(HOGIJJNNCAM);
		return NEEBPPIPBBP.DOBPJKAEKBP.OCKGAEBLGKH(lDIHPMLFLFA);
	}

	private void FAHLGLBBILD(EKHEIDDEGML FHHFMHNMCJK)
	{
		GKCDMDCCDPM.Clear();
		foreach (FBGCLIOMHED item in FHHFMHNMCJK.NNLNCDFHMCM)
		{
			GKCDMDCCDPM.Add(item.OMPKIALFHKL, item);
		}
	}

	public Dictionary<uint, bool> DEDIPFBFIJO()
	{
		HCDFAEGFOBO.Clear();
		KFBGFGGEFOE kFBGFGGEFOE = NEEBPPIPBBP.EJCBONLLKJL;
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(kFBGFGGEFOE.HOGIJJNNCAM);
		string[] array = dataById.HPNGANOPCLB.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			uint key = dataById.HEFCLHIKOAM[i];
			bool value = true;
			foreach (KeyValuePair<uint, uint> item in EAMIOFJANAA.get_Item(key))
			{
				uint num = kFBGFGGEFOE.OFHPOENIPAO(item.Key);
				uint value2 = item.Value;
				if (num < value2)
				{
					value = false;
				}
			}
			HCDFAEGFOBO.Add(key, value);
		}
		return HCDFAEGFOBO;
	}

	public void MPHCHKDHGNG(uint BEANDEAELLB)
	{
		HOGIJJNNCAM = BEANDEAELLB;
	}

	public void NIJCKENBIHJ()
	{
		KLHEOOHKLPE.Clear();
		DPPEPBPBADN = null;
		DCKNBBBBHGK.Clear();
		FPJPHLPBKPC.Clear();
		NJIBKJLDKMI.Clear();
		GKCDMDCCDPM.Clear();
		EGFODEDJEMP.Clear();
		KNCGPLBPPII.Clear();
		FNPNPAKLELA.Clear();
	}

	public bool NCCIHGAFLKP(uint GLMHFKJLMDP, out FBGCLIOMHED KDABDJKFIPN)
	{
		return GKCDMDCCDPM.TryGetValue(GLMHFKJLMDP, out KDABDJKFIPN);
	}

	public List<uint> MPDDLCLCFPD()
	{
		COPGNHIBFDJ.Clear();
		foreach (KeyValuePair<uint, uint> item in PMEPJLDAELA)
		{
			GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(item.Key);
			if (dataById != null && dataById.AOJLKMGGJCD == 0)
			{
				COPGNHIBFDJ.Add(item.Key);
			}
		}
		COPGNHIBFDJ.Sort();
		return COPGNHIBFDJ;
	}

	public List<uint> GIIPIIKILGF()
	{
		COPGNHIBFDJ.Clear();
		COPGNHIBFDJ.AddRange(FNPNPAKLELA);
		COPGNHIBFDJ.Sort((uint x, uint y) =>
		{
			uint num = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(x).HFECNFHCGGM;
			uint num2 = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(y).HFECNFHCGGM;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
			return dataById.IILPPJKCLIO.CompareTo(dataById2.IILPPJKCLIO) * 2 + x.CompareTo(y);
		});
		return COPGNHIBFDJ;
	}

	public (int, int) EIBMINOIIGB(uint BEANDEAELLB)
	{
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(BEANDEAELLB);
		if (dataById == null)
		{
			return (0, 0);
		}
		int count = dataById.CKPFBPADCPB.Count;
		int num = 0;
		foreach (uint item in dataById.KAPIAFCKDFL)
		{
			if (KCKOAEKADLD(BEANDEAELLB) >= item)
			{
				num++;
			}
		}
		if (HOGIJJNNCAM != BEANDEAELLB)
		{
			return (num, count);
		}
		count++;
		num++;
		foreach (KeyValuePair<uint, bool> item2 in DEDIPFBFIJO())
		{
			count++;
			if (item2.Value)
			{
				num++;
			}
		}
		return (num, count);
	}

	public void GBFFEGKDKFL(KENGHFDBCDD DCAPJGFNDFA)
	{
		DPPEPBPBADN = new EFLNMGLDPLL(DCAPJGFNDFA.GAOEDFALFOA);
		if (DCAPJGFNDFA.GAOEDFALFOA.CONMKNPOAPA.Count > 0)
		{
			KJGONKDLOBH kJGONKDLOBH = DCAPJGFNDFA.GAOEDFALFOA.CONMKNPOAPA.First();
			CNIPNIIJJEJ(kJGONKDLOBH.OMLLHNECHED);
		}
	}

	private void OPCFMDPEMHI(EKHEIDDEGML FHHFMHNMCJK)
	{
		DCKNBBBBHGK.Clear();
		foreach (KeyValuePair<uint, uint> item in FHHFMHNMCJK.EKDOBCIBHKE)
		{
			DCKNBBBBHGK.Add(item.Key, item.Value);
		}
	}

	public GCKIFJJBDKO FJBGECHODDB(uint LCOENBNFJBE)
	{
		if (FPJPHLPBKPC.TryGetValue(LCOENBNFJBE, out var value))
		{
			return value;
		}
		return null;
	}

	private void MCEGLAGHKPO(EKHEIDDEGML FHHFMHNMCJK)
	{
		FNPNPAKLELA.Clear();
		FNPNPAKLELA.AddRange(FHHFMHNMCJK.GDGDELMJCPI.Keys);
	}

	private void ILCHOHHABHG(JOINEEFKECC PAAIMGCBIGL)
	{
		NNJELAHPNIH = PAAIMGCBIGL;
	}

	public void CNIPNIIJJEJ(uint LCOENBNFJBE)
	{
		IMAHLBHBNAM = LCOENBNFJBE;
	}

	private void AGPILKCKJPD(uint CNHOCHNLFNM, uint OHGFDLGBBLE)
	{
		uint num = AJOPJGAPAND(CNHOCHNLFNM);
		uint num2 = KCKOAEKADLD(CNHOCHNLFNM);
		if (NEEBPPIPBBP.DOBPJKAEKBP.GBAHOHHICCB == null)
		{
			return;
		}
		if (OHGFDLGBBLE < num || num2 >= num)
		{
			num = 0u;
		}
		foreach (KeyValuePair<uint, List<KeyValuePair<uint, uint>>> item in EAMIOFJANAA)
		{
			bool flag = true;
			foreach (KeyValuePair<uint, uint> item2 in item.Value)
			{
				if (item2.Key != CNHOCHNLFNM && KCKOAEKADLD(item2.Key) < item2.Value)
				{
					flag = false;
					break;
				}
			}
			bool flag2 = false;
			foreach (KeyValuePair<uint, uint> item3 in item.Value)
			{
				if (item3.Key == CNHOCHNLFNM)
				{
					num2 = KCKOAEKADLD(item3.Key);
					uint value = item3.Value;
					if (OHGFDLGBBLE >= value && num2 < value)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (flag & flag2)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(41615u, new LHBCNOEABNB.ODJHIHKOCLP(CNHOCHNLFNM, num, item.Key));
				return;
			}
		}
		if (num != 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41615u, new LHBCNOEABNB.ODJHIHKOCLP(CNHOCHNLFNM, num));
		}
	}

	private void IGMACFDCJJA(uint FFIHKOMDOLB)
	{
		EAMIOFJANAA.Clear();
		if (FFIHKOMDOLB == 0)
		{
			return;
		}
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(FFIHKOMDOLB);
		if (dataById == null)
		{
			return;
		}
		string[] array = dataById.HPNGANOPCLB.Split(';');
		for (int i = 0; i < dataById.HEFCLHIKOAM.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			uint key = dataById.HEFCLHIKOAM[i];
			EAMIOFJANAA.Add(key, new List<KeyValuePair<uint, uint>>());
			List<KeyValuePair<uint, uint>> list = EAMIOFJANAA.get_Item(key);
			string[] array3 = array2;
			for (int j = 0; j < array3.Length; j++)
			{
				string[] array4 = array3[j].Split(':');
				uint key2 = uint.Parse(array4[0]);
				uint value = uint.Parse(array4[1]);
				list.Add(new KeyValuePair<uint, uint>(key2, value));
			}
		}
	}

	public void JBPKCCPHNCO(DMPPHNAHLFH DMLAAAJAFLL)
	{
		switch (DMLAAAJAFLL.BPIKNFFNDBC)
		{
		case DMPPHNAHLFH.NKMLLCGAHCO.GunAddtion:
			GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
			{
				EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.GunItem,
				BJHIGAPDGBP = DMLAAAJAFLL.NKJDJDPEPGN.OMPKIALFHKL,
				DLNMMODBIIJ = 1
			});
			GKCDMDCCDPM.set_Item(DMLAAAJAFLL.NKJDJDPEPGN.OMPKIALFHKL, DMLAAAJAFLL.NKJDJDPEPGN);
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.GunUpdate:
			GKCDMDCCDPM.set_Item(DMLAAAJAFLL.LEFJEEBIIHG.OMPKIALFHKL, DMLAAAJAFLL.LEFJEEBIIHG);
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.GunDelete:
			GKCDMDCCDPM.Remove(DMLAAAJAFLL.DEODEHKONPL);
			GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
			{
				EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.GunItem,
				BJHIGAPDGBP = DMLAAAJAFLL.DEODEHKONPL,
				DLNMMODBIIJ = -1
			});
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.GunFreeze:
		{
			if (GKCDMDCCDPM.TryGetValue(DMLAAAJAFLL.OHIDDLCEKMB, out var value3))
			{
				value3.PDEJHGJAKKO = true;
				GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
				{
					EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.GunItem,
					BJHIGAPDGBP = DMLAAAJAFLL.OHIDDLCEKMB
				});
			}
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.ChipAddition:
			KNCGPLBPPII.Add(DMLAAAJAFLL.EFIJHMOMONL);
			GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
			{
				EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.RogueChipItem,
				BJHIGAPDGBP = DMLAAAJAFLL.EFIJHMOMONL,
				DLNMMODBIIJ = 1
			});
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.ChipDelete:
			KNCGPLBPPII.Remove(DMLAAAJAFLL.HOAADKGNCEO);
			GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
			{
				EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.RogueChipItem,
				BJHIGAPDGBP = DMLAAAJAFLL.HOAADKGNCEO,
				DLNMMODBIIJ = -1
			});
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.PreciousAddition:
			FNPNPAKLELA.Add(DMLAAAJAFLL.KIDDEPCNOOP);
			GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
			{
				EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.RoguePreciousItem,
				BJHIGAPDGBP = DMLAAAJAFLL.KIDDEPCNOOP,
				DLNMMODBIIJ = 1
			});
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.PreciousDelete:
			FNPNPAKLELA.Remove(DMLAAAJAFLL.NOIFKODBNDO);
			GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
			{
				EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.RoguePreciousItem,
				BJHIGAPDGBP = DMLAAAJAFLL.NOIFKODBNDO,
				DLNMMODBIIJ = -1
			});
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.NodeFinish:
		{
			if (!FPJPHLPBKPC.TryGetValue(DMLAAAJAFLL.DGNMHEOLOGJ, out var value4))
			{
				break;
			}
			value4.CHBHOPHEGHL = true;
			uint key = uint.Parse(LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(value4.OMLLHNECHED).AGELEMNMBKM);
			if (!KLHEOOHKLPE.TryGetValue(key, out var value5))
			{
				break;
			}
			{
				foreach (NKMCHLKBPPN item in value5)
				{
					item.EENNBBCACIC = OIPECGCKCCB.Finish;
				}
				break;
			}
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffCountUpdate:
		{
			if (EGFODEDJEMP.TryGetValue(DMLAAAJAFLL.JMAGOKPACPF.BDLBLCAEKGM, out var value2))
			{
				if (DMLAAAJAFLL.JMAGOKPACPF.PLOJGEPEHHL == 0)
				{
					EGFODEDJEMP.Remove(DMLAAAJAFLL.JMAGOKPACPF.BDLBLCAEKGM);
				}
				else
				{
					value2.PLOJGEPEHHL = DMLAAAJAFLL.JMAGOKPACPF.PLOJGEPEHHL;
				}
			}
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.SlgBuffCountUpdate:
		{
			DMPPHNAHLFH.HDBFMOBHKCN.KIHNNAIHKGA kIHNNAIHKGA = DMLAAAJAFLL.JKHPKBDADBN;
			PMEPJLDAELA.set_Item(kIHNNAIHKGA.FLEJAHLLJLE, kIHNNAIHKGA.PLOJGEPEHHL);
			if (kIHNNAIHKGA.PLOJGEPEHHL == 0)
			{
				PMEPJLDAELA.Remove(kIHNNAIHKGA.FLEJAHLLJLE);
			}
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.SlgBuffAddition:
		{
			GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(DMLAAAJAFLL.DKOIKGFNEDE);
			PMEPJLDAELA.set_Item(DMLAAAJAFLL.DKOIKGFNEDE, dataById.MKLGCENPBKL);
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffAddition:
			EGFODEDJEMP.set_Item(DMLAAAJAFLL.CENEPLBPAEH.BDLBLCAEKGM, DMLAAAJAFLL.CENEPLBPAEH);
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffDelete:
			EGFODEDJEMP.Remove(DMLAAAJAFLL.JDHODBNNNJO.BDLBLCAEKGM);
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.SlgBuffDelete:
			PMEPJLDAELA.Remove(DMLAAAJAFLL.DMGOKMKDMGG);
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.SectPointUpdate:
			AGPILKCKJPD(DMLAAAJAFLL.LMJFJELDJJE.HHOGJINJJFJ, DMLAAAJAFLL.LMJFJELDJJE.KGNEAEKCBLM);
			DCKNBBBBHGK.set_Item(DMLAAAJAFLL.LMJFJELDJJE.HHOGJINJJFJ, DMLAAAJAFLL.LMJFJELDJJE.KGNEAEKCBLM);
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.ShopCoin:
		{
			int num = (int)DMLAAAJAFLL.OGBKNMDCBFK - JNIPKAKJKPG;
			if (num > 0)
			{
				bool flag2 = false;
				foreach (AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB item2 in NJIBKJLDKMI)
				{
					if (item2.EMCJAECHMIJ == AJJCJPCAAHL.CGLHCCMKIMN.RogueCoinItem)
					{
						item2.DLNMMODBIIJ += num;
						ICGIBJMKKJL.JDBICMFCDPD("商店金币数量 repeat：{0}", item2.DLNMMODBIIJ);
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					ICGIBJMKKJL.JDBICMFCDPD("商店金币数量 add ：{0}", num);
					GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
					{
						BJHIGAPDGBP = PINOENKOCNO,
						EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.RogueCoinItem,
						DLNMMODBIIJ = num
					});
				}
			}
			JNIPKAKJKPG = (int)DMLAAAJAFLL.OGBKNMDCBFK;
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.GradePoint:
		{
			int num = (int)DMLAAAJAFLL.LJOIKMOOJBD - NFFHFDOLJMJ;
			if (num > 0)
			{
				bool flag = false;
				foreach (AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB item3 in NJIBKJLDKMI)
				{
					if (item3.EMCJAECHMIJ == AJJCJPCAAHL.CGLHCCMKIMN.RogueGradePoint)
					{
						item3.DLNMMODBIIJ += num;
						flag = true;
						ICGIBJMKKJL.JDBICMFCDPD("商店椎体点数量 repeat：{0}", item3.DLNMMODBIIJ);
						break;
					}
				}
				if (!flag)
				{
					ICGIBJMKKJL.JDBICMFCDPD("商店椎体点数量 add：{0}", num);
					GECOENFHOAF(new AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB
					{
						BJHIGAPDGBP = PEOPIGNALKL,
						EMCJAECHMIJ = AJJCJPCAAHL.CGLHCCMKIMN.RogueGradePoint,
						DLNMMODBIIJ = num
					});
				}
			}
			NFFHFDOLJMJ = (int)DMLAAAJAFLL.LJOIKMOOJBD;
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.EventOption:
		{
			CNGLMMKGIFI.TryGetValue(DMLAAAJAFLL.ANFGIBPFCHI.CGIENHDBKFE, out var value);
			if (value == null)
			{
				value = new List<uint>();
			}
			value.Add(DMLAAAJAFLL.ANFGIBPFCHI.HILHMKMPPIO);
			CNGLMMKGIFI.set_Item(DMLAAAJAFLL.ANFGIBPFCHI.CGIENHDBKFE, value);
			break;
		}
		case DMPPHNAHLFH.NKMLLCGAHCO.TalentPoint:
		case DMPPHNAHLFH.NKMLLCGAHCO.CollectionUpdate:
		case DMPPHNAHLFH.NKMLLCGAHCO.LevelExp:
			break;
		}
	}

	public KFBGFGGEFOE(IKNJDCOHGPN DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
	}

	public bool JNIGKFHKOPD(RepeatedField<uint> KDDJBNLNAOM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool CAOJPJFMMBG()
	{
		if (NEEBPPIPBBP.EJCBONLLKJL.IMAHLBHBNAM <= 1)
		{
			return false;
		}
		foreach (KeyValuePair<uint, List<NKMCHLKBPPN>> item in KLHEOOHKLPE)
		{
			bool flag = false;
			foreach (NKMCHLKBPPN item2 in item.Value)
			{
				if (item2.EENNBBCACIC == OIPECGCKCCB.Finish)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public List<FBGCLIOMHED> BDFFMNOOPON(bool FGLDMNIDBMP)
	{
		List<FBGCLIOMHED> list = new List<FBGCLIOMHED>();
		foreach (FBGCLIOMHED value in GKCDMDCCDPM.Values)
		{
			if (FGLDMNIDBMP || !value.PDEJHGJAKKO)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private void GJGDFNPLEEM(EKHEIDDEGML FHHFMHNMCJK)
	{
		if (FHHFMHNMCJK.FFAHJOPCPBL == null)
		{
			return;
		}
		IMAHLBHBNAM = ((FHHFMHNMCJK.FFAHJOPCPBL.JACCEOALOGN == 0) ? 1u : FHHFMHNMCJK.FFAHJOPCPBL.JACCEOALOGN);
		KBJPDPDBEOL = FHHFMHNMCJK.FFAHJOPCPBL.DIPFOJBBAKF;
		foreach (DEGPPBAFLOE item in FHHFMHNMCJK.FFAHJOPCPBL.KNNLEEGHJAI)
		{
			for (int i = 0; i < item.CONMKNPOAPA.Count; i++)
			{
				KJGONKDLOBH kJGONKDLOBH = item.CONMKNPOAPA[i];
				if (i == 0 || (kJGONKDLOBH.OMLLHNECHED > IMAHLBHBNAM && (kJGONKDLOBH.GKEMKIKHKPO || kJGONKDLOBH.CHBHOPHEGHL)))
				{
					CNIPNIIJJEJ(kJGONKDLOBH.OMLLHNECHED);
				}
			}
		}
		if (FHHFMHNMCJK.FFAHJOPCPBL.KNNLEEGHJAI.Count > KBJPDPDBEOL - 1)
		{
			EFLNMGLDPLL iMBDBDFDNLH = new EFLNMGLDPLL(FHHFMHNMCJK.FFAHJOPCPBL.KNNLEEGHJAI[(int)(KBJPDPDBEOL - 1)]);
			DPPEPBPBADN = iMBDBDFDNLH;
			IKACFGBNAMA();
			PMFOOKLLNDM();
		}
	}

	private void GECOENFHOAF(AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB DMLAAAJAFLL)
	{
		if (NEEBPPIPBBP.GKOCPPCFGLO?.GBAHOHHICCB != null && NEEBPPIPBBP.GKOCPPCFGLO.GBAHOHHICCB.APDEAGJFCDI == HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Started)
		{
			NJIBKJLDKMI.Add(DMLAAAJAFLL);
		}
	}

	public List<KeyValuePair<uint, uint>> BEAKADDOIEF(uint NDJODELPCEN, uint CNHOCHNLFNM = 0u)
	{
		if (CNHOCHNLFNM != 0)
		{
			IGMACFDCJJA(CNHOCHNLFNM);
		}
		return EAMIOFJANAA.get_Item(NDJODELPCEN);
	}

	public RepeatedField<uint> GJANEEINOBA()
	{
		return NNJELAHPNIH?.BOGGAAAKMCA?.HGCFJCOPOND;
	}

	public int NFHEPOBKAHF(uint LCOENBNFJBE)
	{
		GCKIFJJBDKO gCKIFJJBDKO = FJBGECHODDB(LCOENBNFJBE);
		return NEEBPPIPBBP.DOBPJKAEKBP.DBGOLOGCEBL.KDDDCGCEPLC(gCKIFJJBDKO.IHAAMANEKNM);
	}

	public RepeatedField<uint> PGPPNBHBAGD()
	{
		return NNJELAHPNIH?.GDGDELMJCPI?.DFGMDPABJHD;
	}

	public void IAICKFOGCAL()
	{
		JBHKEJBKMHB = true;
	}

	private void KFPGBMBOHLO(EKHEIDDEGML FHHFMHNMCJK)
	{
		CNGLMMKGIFI.Clear();
		foreach (KeyValuePair<uint, OCABOLCIGIL> item in FHHFMHNMCJK.PGGLBHNBNBI)
		{
			CNGLMMKGIFI.Add(item.Key, new List<uint>(item.Value.FHLHKEINJIN));
		}
	}
}
