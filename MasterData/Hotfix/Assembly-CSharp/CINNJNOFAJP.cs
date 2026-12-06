using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class CINNJNOFAJP : JILGJAOINLB
{
	private const string GJNFGEJKHPN = "/RogueV1/{0}";

	[CompilerGenerated]
	private OFLNCALAHJL FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private uint GFCOBKJGGLL__BackingField = 600001u;

	[CompilerGenerated]
	private EEPOMNDIFLL GODDODPHFOD__BackingField;

	public long HGJBJEIALKD;

	public BDAMCOJEMAF KINGKIALHLJ;

	public BMEMCJJHIMA EJCBONLLKJL;

	public readonly List<uint> EGBEIKFJMBO = new List<uint>();

	private IEDEAAAADCI BGPIKEPABFD = new IEDEAAAADCI();

	private List<LMNHHILMAHD> EKJFGFAKCNG = new List<LMNHHILMAHD>();

	[CompilerGenerated]
	private Dictionary<uint, APGPALLHILI> OOCNAPINCIG__BackingField;

	[CompilerGenerated]
	private NodeTree NCGEFPOPACK__BackingField;

	[CompilerGenerated]
	private HashSet<uint> KKENFDEIIDA__BackingField;

	private uint HLOMPKIEJIB;

	private List<JGOOBIJNDNJ> OCKDKEHHNOK;

	private uint GKJOJPMBCPI;

	private uint JFPANMFKGLB;

	private List<BAKDEEOMEOF> CKBIKCMLHJF;

	private List<BJCCDKFBOBG> FFMAAJBDBPH;

	private Dictionary<uint, List<BJCCDKFBOBG>> BMALNOLCACL;

	private Dictionary<uint, NGEAPPIOMJD> BEIHDLHBLCB;

	public uint NLCEOGLCJCH => 1u;

	public OFLNCALAHJL BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public uint PFINJNBFBFG
	{
		[CompilerGenerated]
		get
		{
			return GFCOBKJGGLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GFCOBKJGGLL__BackingField = value;
		}
	}

	public uint OKCJAANBEPE
	{
		get
		{
			if (FALPIHIKJBA == null)
			{
				return 0u;
			}
			return FALPIHIKJBA.NEHAAJCANMG;
		}
	}

	public EEPOMNDIFLL FALPIHIKJBA
	{
		[CompilerGenerated]
		get
		{
			return GODDODPHFOD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GODDODPHFOD__BackingField = value;
		}
	}

	public Dictionary<uint, APGPALLHILI> NKGGKNLHLFM
	{
		[CompilerGenerated]
		get
		{
			return OOCNAPINCIG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOCNAPINCIG__BackingField = value;
		}
	}

	public NodeTree DMPGPBOGBFI
	{
		[CompilerGenerated]
		get
		{
			return NCGEFPOPACK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCGEFPOPACK__BackingField = value;
		}
	}

	public HashSet<uint> LBJADEGGCHJ
	{
		[CompilerGenerated]
		get
		{
			return KKENFDEIIDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKENFDEIIDA__BackingField = value;
		}
	}

	public uint GFGAIOKMAHN
	{
		get
		{
			if (GKJOJPMBCPI == 0)
			{
				GKJOJPMBCPI = IAGMCJFLOIF.NMCPKCPDNNG(PFINJNBFBFG)?.IMAICEODEPA ?? 0;
			}
			return GKJOJPMBCPI;
		}
	}

	public int PNGNACJJFFJ => Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(GFGAIOKMAHN, MDNIILLFDAD: false, 0L);

	public uint BGLEOIPNCOD
	{
		get
		{
			if (JFPANMFKGLB == 0)
			{
				JFPANMFKGLB = IAGMCJFLOIF.NMCPKCPDNNG(PFINJNBFBFG)?.ALHBKKJKIEO ?? 0;
			}
			return JFPANMFKGLB;
		}
	}

	public int PKCAEDPCBPD => Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(BGLEOIPNCOD, MDNIILLFDAD: false, 0L);

	public bool KEPOPGJGPDF()
	{
		if (FALPIHIKJBA == null)
		{
			return false;
		}
		return FALPIHIKJBA.CBLHHMLLKCE - FALPIHIKJBA.LDDMGHHIEPM.Count > 1;
	}

	private bool FCFACLEFBDP(int MOOIAKONNFG)
	{
		int num = CJMNFHKFDHC(HJMIAMGAJAI.SkipBattle);
		if (MOOIAKONNFG < 0 || MOOIAKONNFG >= 32)
		{
			throw new ArgumentOutOfRangeException("layer", "Position must be between 0 and 31");
		}
		return (num & (1 << MOOIAKONNFG)) != 0;
	}

	public CINNJNOFAJP()
	{
		EJCBONLLKJL = new BMEMCJJHIMA(this);
	}

	public void HGMKMKCOHII(uint ACOMAGONNML)
	{
		if (HLOMPKIEJIB == ACOMAGONNML)
		{
			return;
		}
		HLOMPKIEJIB = ACOMAGONNML;
		if (NKGGKNLHLFM == null)
		{
			NKGGKNLHLFM = new Dictionary<uint, APGPALLHILI>();
		}
		NKGGKNLHLFM.Clear();
		Dictionary<uint, uint[]> dictionary = new Dictionary<uint, uint[]>();
		LKPKEOCIFAI.FNCEBMAOGMM.ForcePreLoadAll();
		foreach (APGPALLHILI item in LKPKEOCIFAI.FNCEBMAOGMM.GetList())
		{
			if (item.DJGPNFNMKKD == ACOMAGONNML)
			{
				NKGGKNLHLFM.Add(item.GNHLOGBGEIM, item);
				uint[] value = item.OPHHLFEIINH.ToArray();
				dictionary.Add(item.GNHLOGBGEIM, value);
			}
		}
		if (dictionary.Count == 0)
		{
			LoggerHelper.Error($"找不到{ACOMAGONNML}赛季的天赋配置");
			return;
		}
		CKGMCCHDIDC gLAMPMNAGPP = new CKGMCCHDIDC(122, 122, 300, Vector2Int.right);
		KPLCJLNGNHA jFGKEPDJENL = new KPLCJLNGNHA(30);
		EIFCIMALHCP eIFCIMALHCP = new EIFCIMALHCP(gLAMPMNAGPP, jFGKEPDJENL);
		eIFCIMALHCP.BNPEMEPKKAM(dictionary);
		DMPGPBOGBFI = eIFCIMALHCP.GIEEHAKHJHP();
		eIFCIMALHCP.GCOIBHGFMOC();
		HDCHLANILPL();
		HashSet<uint> JPFCMHEDDEJ = new HashSet<uint>();
		AHADIJFKFAO.CNGPBMHHBHP(DMPGPBOGBFI, ref JPFCMHEDDEJ);
		LBJADEGGCHJ = JPFCMHEDDEJ;
	}

	public int LAIHDHEFKDE(HJMIAMGAJAI DJNFPLOFLIE)
	{
		switch (DJNFPLOFLIE)
		{
		case HJMIAMGAJAI.ShopRefresh:
			return CJMNFHKFDHC(HJMIAMGAJAI.ShopRefresh);
		case HJMIAMGAJAI.SkipBattle:
			if (!FCFACLEFBDP((int)EJCBONLLKJL.GMGLFCMBJGE.DIPFOJBBAKF))
			{
				return 0;
			}
			return 1;
		default:
			return 0;
		}
	}

	public int GPIPPDONHIK()
	{
		if (FALPIHIKJBA != null && FALPIHIKJBA.AFCJNMJPIJP != null)
		{
			return FALPIHIKJBA.AFCJNMJPIJP.Count;
		}
		return 0;
	}

	public void LENEAJPDDBM(uint ACOMAGONNML)
	{
		LKPKEOCIFAI.EIIPFHACMBL.ForcePreLoadAll();
		List<LMNHHILMAHD> list = LKPKEOCIFAI.EIIPFHACMBL.GetList();
		EKJFGFAKCNG.Clear();
		foreach (LMNHHILMAHD item in list)
		{
			if (item.DJGPNFNMKKD == ACOMAGONNML)
			{
				EKJFGFAKCNG.Add(item);
			}
		}
		EKJFGFAKCNG.Sort((LMNHHILMAHD a, LMNHHILMAHD b) => a.JJDBINEHHEK.CompareTo(b.JJDBINEHHEK));
	}

	public int IAAIMEBMILM()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool PGCCFGIDJLM()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int num = dateTime.Year * 10000 + dateTime.Month * 100 + dateTime.Day;
		if (PGCDLFJOLEL.OOCOIBFDPPE($"RogueCurrentEnterDay/{PFINJNBFBFG}", 0) == num)
		{
			return false;
		}
		PGCDLFJOLEL.JLMFMPLFJFL($"RogueCurrentEnterDay/{PFINJNBFBFG}", num);
		return true;
	}

	public int IKBMJAHLFOK(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		if (FALPIHIKJBA == null)
		{
			return 0;
		}
		int num = FALPIHIKJBA.EOKNMNJNLHK.IndexOf(ACCGGGPIHAM);
		int num2 = FALPIHIKJBA.EOKNMNJNLHK.IndexOf(FMDHHEJLPML);
		if (num == -1 && num2 == -1)
		{
			return 0;
		}
		if (num == -1)
		{
			return 1;
		}
		if (num2 == -1)
		{
			return -1;
		}
		return -num.CompareTo(num2);
	}

	public bool CCLDKKGEMGJ(uint IHCHOJFOAAJ)
	{
		if (FALPIHIKJBA != null)
		{
			JGOOBIJNDNJ dataById = LKPKEOCIFAI.KNNBCIPKDOP.GetDataById(IHCHOJFOAAJ);
			if ((FALPIHIKJBA.MHBLLJFFIAP.Contains(IHCHOJFOAAJ) || FALPIHIKJBA.MHBLLJFFIAP.Contains(dataById.CNOINAKEJBH)) && !PPAACJNJNBD(IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public int LILGFHHKEPF()
	{
		return FALPIHIKJBA.AIHNOHMJAKL.Count;
	}

	public bool FJFFODBFJEG(uint IMLAGEILNJN)
	{
		if (PCMHNFOCFKP(IMLAGEILNJN))
		{
			return PGCDLFJOLEL.OOCOIBFDPPE("IsHaveVisitedByChipItemId{0}", 0, IMLAGEILNJN) != 1;
		}
		return false;
	}

	public APGPALLHILI NJJMPIFMEFB(uint LCOENBNFJBE)
	{
		if (NKGGKNLHLFM.TryGetValue(LCOENBNFJBE, out var value))
		{
			return value;
		}
		return null;
	}

	public void KBBBNKOIEPD(uint LCOENBNFJBE, uint BGHNGDJOPPC, uint MLFAICGELIL)
	{
		DPIALEGEHPC dataById = LKPKEOCIFAI.NOPJJGEKEKO.GetDataById(LCOENBNFJBE);
		uint num = LKPKEOCIFAI.CBKEKGMEDHP.GetDataById(dataById.IFBNBJDBGCH).MEOBLINMHAE;
		if (BGHNGDJOPPC == 0)
		{
			return;
		}
		switch ((FONLMAPHPMB)num)
		{
		case FONLMAPHPMB.Shop:
		{
			JDGJMNINNHB dataById2 = LKPKEOCIFAI.PIMMOKNCMFC.GetDataById(BGHNGDJOPPC);
			if (dataById2 != null && MLFAICGELIL == 0)
			{
				POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA oIAPNLFMIFI2 = new POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA
				{
					EMCJAECHMIJ = POEMABMJIJO.CCLGCLMGAPO.RogueChipItem,
					BJHIGAPDGBP = dataById2.OFKJHKMEIFI
				};
				FALPIHIKJBA.EOKNMNJNLHK.Add(dataById2.OFKJHKMEIFI);
				EJCBONLLKJL.NGGNHDPLHGH(oIAPNLFMIFI2);
			}
			break;
		}
		case FONLMAPHPMB.Gun:
		{
			uint bJHIGAPDGBP = EJCBONLLKJL.FJBGECHODDB(LCOENBNFJBE).NGKDJOAJPGD.NNLNCDFHMCM.NNLNCDFHMCM[(int)BGHNGDJOPPC].OMPKIALFHKL;
			POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA oIAPNLFMIFI = new POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA
			{
				EMCJAECHMIJ = POEMABMJIJO.CCLGCLMGAPO.GunItem,
				BJHIGAPDGBP = bJHIGAPDGBP
			};
			EJCBONLLKJL.NGGNHDPLHGH(oIAPNLFMIFI);
			break;
		}
		}
	}

	public bool GDFMBHJDOPB(uint GLMHFKJLMDP, uint MFEDIPDEJIO, out uint HIHOPLBLHGM)
	{
		return IAGMCJFLOIF.GDFMBHJDOPB(GLMHFKJLMDP, MFEDIPDEJIO, out HIHOPLBLHGM);
	}

	private void KLBFJPKPJLJ()
	{
		NBEGJIJFEBJ(HJMIAMGAJAI.ShopRefresh, 0);
		NBEGJIJFEBJ(HJMIAMGAJAI.SkipBattle, 0);
		NBEGJIJFEBJ(HJMIAMGAJAI.ChipRefresh, 0);
		NBEGJIJFEBJ(HJMIAMGAJAI.GunRefresh, 0);
		NBEGJIJFEBJ(HJMIAMGAJAI.GradepointDiscount, 0);
	}

	public void KABFGAGGGIN(bool OENNHHMNBJE)
	{
		if (OENNHHMNBJE)
		{
			if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.KDEEHKDJEMK())
			{
				Singleton<MessageSystemEx>.Instance.AddListener(28007u, DKAKCHBJPPG);
				PBHNNFLPLEH.BNPBHFAGFDD(DCPAHHKALGJ.RougeFinishOptionManualQuit);
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.HJOAFGOEAGP(142);
			}
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.AddListener(28007u, DKAKCHBJPPG);
			PBHNNFLPLEH.BNPBHFAGFDD(DCPAHHKALGJ.RougeFinishOptionBattleFailure);
		}
	}

	public bool APFHFPCPOEA()
	{
		foreach (KeyValuePair<uint, bool> item in Singleton<JIOGEJPBIEP>.Instance.GOOBPODMGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Rouge))
		{
			if (EGBEIKFJMBO.Contains(item.Key) && !item.Value)
			{
				return true;
			}
		}
		return false;
	}

	public void BJKCDAMHMGL()
	{
		KINGKIALHLJ?.EJAAOLAPDPM();
		EJCBONLLKJL.GMGLFCMBJGE = null;
		BGPIKEPABFD.NIJCKENBIHJ();
		EJCBONLLKJL.EFKCDNENGPO();
	}

	public void ENJFKHFHEBD(uint IMLAGEILNJN)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("IsHaveVisitedByChipItemId{0}", 1, IMLAGEILNJN);
	}

	private void DKAKCHBJPPG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(28007u, DKAKCHBJPPG);
		DNNCGBAAKHH iDHNLKIIHLM = (DNNCGBAAKHH)DKMPBDOFJNA.PGLIFEADPLM;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueSettlementPanel, BCICAIJBOLN.BGEKMGHOIOE.GHMPEKMPECH(iDHNLKIIHLM));
	}

	public string JNMLMINFMHM()
	{
		if (HGJBJEIALKD == 0L)
		{
			return "";
		}
		return DKPKAKAEJLO.FGFEBGGJAKA((uint)(LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(OKCJAANBEPE).FNCNCBJOBGL - (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - HGJBJEIALKD)));
	}

	public bool FPDOMDNPNGJ()
	{
		if (FALPIHIKJBA == null)
		{
			return false;
		}
		if (FALPIHIKJBA.LDDMGHHIEPM.Count < FALPIHIKJBA.CBLHHMLLKCE)
		{
			return true;
		}
		return false;
	}

	public uint FOJLNJGPJFJ()
	{
		return KINGKIALHLJ.BKMHLKKGAPG;
	}

	public bool GKEIBBABJLF()
	{
		if (FALPIHIKJBA == null)
		{
			return false;
		}
		if (JJAEKMEDKNB() != JMNBONJKGKE.None)
		{
			return false;
		}
		if (HGJBJEIALKD == 0L)
		{
			return false;
		}
		DJLINFAFMOE dataById = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(OKCJAANBEPE);
		if (dataById == null)
		{
			return false;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - HGJBJEIALKD < dataById.FNCNCBJOBGL;
	}

	public List<uint> EMABNPMMPHD()
	{
		List<uint> list = new List<uint>();
		uint num = KINGKIALHLJ.BKMHLKKGAPG;
		FFILLMLEFHB dataById = LKPKEOCIFAI.IHFDEMNJEID.GetDataById(num);
		if (dataById == null)
		{
			LoggerHelper.ErrorFormat("没有查找到表格数据");
			return list;
		}
		DCPHHIKGJKC dataById2 = LKPKEOCIFAI.LOKDEKGNAGI.GetDataById(dataById.LLAKHPFKPCK);
		if (dataById2 == null)
		{
			LoggerHelper.ErrorFormat("没有查找到表格数据");
			return list;
		}
		uint num2 = 0u;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			LAHOHFOHMII dataById3 = LKPKEOCIFAI.PHOFCNDDDEG.GetDataById(item);
			if (dataById3 != null && dataById3.PLDOCPIKIBF == KINGKIALHLJ.MMDABBJGEAC)
			{
				num2 = dataById3.OBKGDHPJEOC;
			}
		}
		if (num2 == 0)
		{
			LoggerHelper.ErrorFormat("没有查找到表格数据");
			return list;
		}
		GKOJBHKGLAP dataById4 = LKPKEOCIFAI.CNCPIBKAODA.GetDataById(num2);
		if (dataById4 == null)
		{
			LoggerHelper.ErrorFormat("没有查找到表格数据");
			return list;
		}
		foreach (uint item2 in dataById4.BJHIGAPDGBP)
		{
			CNJMDNEAFPH dataById5 = LKPKEOCIFAI.ECAMGHDMDHL.GetDataById(item2);
			if (dataById5 != null && IAGMCJFLOIF.GDFMBHJDOPB(dataById5.LKPOPAFLPIP, out var HIHOPLBLHGM))
			{
				list.Add(HIHOPLBLHGM);
			}
		}
		return list;
	}

	public List<LMNHHILMAHD> NHMMGNDOJAK()
	{
		return EKJFGFAKCNG;
	}

	public List<BJCCDKFBOBG> CIFGGMOGAIF()
	{
		if (FFMAAJBDBPH == null)
		{
			FFMAAJBDBPH = new List<BJCCDKFBOBG>();
			LKPKEOCIFAI.JCDKOPOMEHG.ForcePreLoadAll();
			foreach (IJBIKCBBIFJ item in LKPKEOCIFAI.JCDKOPOMEHG.GetList())
			{
				if (item.DJGPNFNMKKD == OKCJAANBEPE)
				{
					BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(item.OFKJHKMEIFI);
					FFMAAJBDBPH.Add(dataById);
				}
			}
		}
		return FFMAAJBDBPH;
	}

	public void HIOGNKEMIEC(uint IHCHOJFOAAJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("IsHaveVisitedByDifficultyId{0}-{1}", 1, FALPIHIKJBA.NEHAAJCANMG, IHCHOJFOAAJ);
	}

	public NGEAPPIOMJD PEFDMCPAIEB(uint GLMHFKJLMDP)
	{
		if (BEIHDLHBLCB == null)
		{
			BEIHDLHBLCB = new Dictionary<uint, NGEAPPIOMJD>();
			LKPKEOCIFAI.HKJDMOOOCBJ.ForcePreLoadAll();
			foreach (NGEAPPIOMJD item in LKPKEOCIFAI.HKJDMOOOCBJ.GetList())
			{
				if (item.DJGPNFNMKKD == OKCJAANBEPE)
				{
					BEIHDLHBLCB.Add(item.KOPEKKOAHAD, item);
				}
			}
		}
		if (BEIHDLHBLCB.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		return null;
	}

	public List<JGOOBIJNDNJ> BFJFPDPKMMF()
	{
		if (OCKDKEHHNOK == null)
		{
			OCKDKEHHNOK = new List<JGOOBIJNDNJ>();
			LKPKEOCIFAI.KNNBCIPKDOP.ForcePreLoadAll();
			foreach (JGOOBIJNDNJ item in LKPKEOCIFAI.KNNBCIPKDOP.GetList())
			{
				if (item.NEHAAJCANMG == OKCJAANBEPE)
				{
					OCKDKEHHNOK.Add(item);
				}
			}
			if (OCKDKEHHNOK.Count > 1)
			{
				OCKDKEHHNOK.Sort((JGOOBIJNDNJ a, JGOOBIJNDNJ b) => a.BNGIEFMDBJD.CompareTo(b.BNGIEFMDBJD));
			}
		}
		return OCKDKEHHNOK;
	}

	public JMNBONJKGKE JJAEKMEDKNB()
	{
		if (EJCBONLLKJL.GMGLFCMBJGE != null)
		{
			return JMNBONJKGKE.EnterRogue;
		}
		if (KINGKIALHLJ.GOHFMCKPLMI())
		{
			return JMNBONJKGKE.GunReady;
		}
		if (KINGKIALHLJ.KLCMCNNLOIC())
		{
			return JMNBONJKGKE.ChipReady;
		}
		if (KINGKIALHLJ.EBMCCFOMKJK())
		{
			return JMNBONJKGKE.SchoolReady;
		}
		return JMNBONJKGKE.None;
	}

	private void HDCHLANILPL()
	{
		foreach (NodeTree.Node value in DMPGPBOGBFI.NodeMap.Values)
		{
			APGPALLHILI aPGPALLHILI = NKGGKNLHLFM.get_Item(value.Id);
			value.Cost = new Dictionary<uint, uint>();
			foreach (KeyValuePair<uint, uint> item in aPGPALLHILI.MBDABOECGJH)
			{
				value.Cost.Add(item.Key, item.Value);
			}
		}
	}

	public bool PKGAMKAJBJI()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool HLBFMMFIBFM()
	{
		if (!KECHLGNDKDB(PBFLDLDGNBJ.ChipItem))
		{
			return KECHLGNDKDB(PBFLDLDGNBJ.BuildSkill);
		}
		return true;
	}

	public bool CHBHOPHEGHL()
	{
		if (KINGKIALHLJ == null)
		{
			return true;
		}
		return JJAEKMEDKNB() == JMNBONJKGKE.None;
	}

	public string NFOHNMBCPAM()
	{
		DJLINFAFMOE dJLINFAFMOE = IAGMCJFLOIF.NMCPKCPDNNG(PFINJNBFBFG);
		if (dJLINFAFMOE == null)
		{
			return "";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dJLINFAFMOE.MOLMKCBPIAH);
	}

	public JGOOBIJNDNJ GACBJKCPIJB()
	{
		if (KINGKIALHLJ != null)
		{
			return LKPKEOCIFAI.KNNBCIPKDOP.GetDataById(KINGKIALHLJ.MMDABBJGEAC);
		}
		return LKPKEOCIFAI.KNNBCIPKDOP.GetDataById(1L);
	}

	public int JFDOBPEEBFL(JMNBONJKGKE MEGGOALIBFO)
	{
		switch (MEGGOALIBFO)
		{
		case JMNBONJKGKE.None:
			return 30046;
		case JMNBONJKGKE.SchoolReady:
			return 150;
		case JMNBONJKGKE.ChipReady:
			return 148;
		case JMNBONJKGKE.GunReady:
			return 9206;
		case JMNBONJKGKE.EnterRogue:
			return 142;
		default:
			LoggerHelper.ErrorFormat("还没做当前阶段处理，需要程序处理!");
			return 0;
		}
	}

	public void MJJFOGHPGKP(RepeatedField<uint> FGJIMDMJBCA)
	{
		KLBFJPKPJLJ();
		List<uint> list = new List<uint>();
		if (FGJIMDMJBCA != null)
		{
			foreach (uint item in FGJIMDMJBCA)
			{
				APGPALLHILI dataById = LKPKEOCIFAI.FNCEBMAOGMM.GetDataById(item);
				list.Add(dataById.GNHLOGBGEIM);
				if (dataById.PNOLOPIJJNI == null)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item2 in dataById.PNOLOPIJJNI)
				{
					JLELGGNMDPE(item2.Key, item2.Value);
				}
			}
		}
		AHADIJFKFAO.JBGBEADBNIJ(DMPGPBOGBFI, list, null, AHADIJFKFAO.EIGPDLAGGJK);
	}

	public bool DENLNAFEICO(uint GPOJNFLOMPO)
	{
		JGOOBIJNDNJ dataById = LKPKEOCIFAI.KNNBCIPKDOP.GetDataById(GPOJNFLOMPO);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.CNOINAKEJBH == 0)
		{
			return true;
		}
		if (DGEEDAJNEEC(GPOJNFLOMPO))
		{
			return true;
		}
		if (DGEEDAJNEEC(dataById.CNOINAKEJBH))
		{
			return true;
		}
		return false;
	}

	public List<uint> HOBMJIIJFNI()
	{
		List<uint> list = new List<uint>();
		if (FALPIHIKJBA == null)
		{
			return list;
		}
		if (EKJFGFAKCNG.Count == 0)
		{
			return list;
		}
		foreach (LMNHHILMAHD item in EKJFGFAKCNG)
		{
			if (item.JJDBINEHHEK <= FALPIHIKJBA.CBLHHMLLKCE && !FALPIHIKJBA.LDDMGHHIEPM.Contains(item.BJHIGAPDGBP))
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		return list;
	}

	private void JLELGGNMDPE(uint DJNFPLOFLIE, uint IMBDBDFDNLH)
	{
		switch ((HJMIAMGAJAI)DJNFPLOFLIE)
		{
		case HJMIAMGAJAI.ShopRefresh:
		{
			int num4 = CJMNFHKFDHC(HJMIAMGAJAI.ShopRefresh);
			num4 += (int)IMBDBDFDNLH;
			NBEGJIJFEBJ(HJMIAMGAJAI.ShopRefresh, num4);
			break;
		}
		case HJMIAMGAJAI.SkipBattle:
		{
			int dMLAAAJAFLL = CJMNFHKFDHC(HJMIAMGAJAI.SkipBattle);
			NBEGJIJFEBJ(HJMIAMGAJAI.SkipBattle, FEDLHBHIBCP(dMLAAAJAFLL, (int)IMBDBDFDNLH));
			break;
		}
		case HJMIAMGAJAI.ChipRefresh:
		{
			int num3 = CJMNFHKFDHC(HJMIAMGAJAI.ChipRefresh);
			num3 += (int)IMBDBDFDNLH;
			NBEGJIJFEBJ(HJMIAMGAJAI.ChipRefresh, num3);
			break;
		}
		case HJMIAMGAJAI.GunRefresh:
		{
			int num2 = CJMNFHKFDHC(HJMIAMGAJAI.GunRefresh);
			num2 += (int)IMBDBDFDNLH;
			NBEGJIJFEBJ(HJMIAMGAJAI.GunRefresh, num2);
			break;
		}
		case HJMIAMGAJAI.GradepointDiscount:
		{
			int num = CJMNFHKFDHC(HJMIAMGAJAI.GradepointDiscount);
			num += (int)IMBDBDFDNLH;
			NBEGJIJFEBJ(HJMIAMGAJAI.GradepointDiscount, num);
			break;
		}
		}
	}

	public void NIJCKENBIHJ()
	{
	}

	public uint NJMIDEOHLHO()
	{
		return KINGKIALHLJ.MMDABBJGEAC;
	}

	public RepeatedField<uint> HJMAGAIAPJE(bool FKKMHEONKBL = false)
	{
		if (!FKKMHEONKBL)
		{
			return EJCBONLLKJL.GMGLFCMBJGE.ICJLPNAMLJO.IEOHIKGAEDG;
		}
		return FALPIHIKJBA.IEOHIKGAEDG;
	}

	public void IFNOKGNLGPD(uint MIDHPOMKBOM)
	{
		foreach (LMAKDPECGDF item in LKPKEOCIFAI.EJPIJJLLGAF.GetList())
		{
			if (item.MFCEICGKLFP == MIDHPOMKBOM && PKGAMKAJBJI(item.IHCHOJFOAAJ))
			{
				PJBGGAILEAK(item.BJHIGAPDGBP);
			}
		}
	}

	public ECMAIKAJMOI DBLDNHLFAPJ(uint JJDBINEHHEK)
	{
		if (FALPIHIKJBA == null)
		{
			return ECMAIKAJMOI.NotComplete;
		}
		if (JJDBINEHHEK == 0 || JJDBINEHHEK > EKJFGFAKCNG.Count)
		{
			return ECMAIKAJMOI.NotComplete;
		}
		LMNHHILMAHD lMNHHILMAHD = EKJFGFAKCNG.get_Item((int)(JJDBINEHHEK - 1));
		if (FALPIHIKJBA.CBLHHMLLKCE < lMNHHILMAHD.CBLHHMLLKCE)
		{
			return ECMAIKAJMOI.NotComplete;
		}
		if (FALPIHIKJBA.LDDMGHHIEPM.Contains(lMNHHILMAHD.BJHIGAPDGBP))
		{
			return ECMAIKAJMOI.Received;
		}
		return ECMAIKAJMOI.CanReceive;
	}

	public void IDLHEIBIFDF(uint MIDHPOMKBOM)
	{
		PMCFJHANONC dataById = LKPKEOCIFAI.PICJAALCCJA.GetDataById(MIDHPOMKBOM);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (FJFFODBFJEG(item))
			{
				ENJFKHFHEBD(item);
			}
		}
	}

	public int OCKBGLHBJIJ()
	{
		if (NKGGKNLHLFM == null)
		{
			return 0;
		}
		return NKGGKNLHLFM.Count;
	}

	public List<BAKDEEOMEOF> DBFHGBHNGME()
	{
		if (CKBIKCMLHJF == null)
		{
			CKBIKCMLHJF = new List<BAKDEEOMEOF>();
			foreach (BNKMHOLIJDE item in LKPKEOCIFAI.HEPICLPOBAA.GetList())
			{
				if (item.DJGPNFNMKKD == OKCJAANBEPE)
				{
					BAKDEEOMEOF dataById = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(item.MFCEICGKLFP);
					CKBIKCMLHJF.Add(dataById);
				}
			}
			CKBIKCMLHJF.Sort((BAKDEEOMEOF a, BAKDEEOMEOF b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		}
		return CKBIKCMLHJF;
	}

	public void LPPAJJGAGKC(OFLNCALAHJL DCNCKLOKFJM)
	{
		BFNMHCFDELN = DCNCKLOKFJM;
	}

	public int CJMNFHKFDHC(HJMIAMGAJAI LCBALGMABIC)
	{
		return BGPIKEPABFD.JOKJKBCBJAG(LCBALGMABIC);
	}

	public bool KECHLGNDKDB(PBFLDLDGNBJ COKPPDJGIEL)
	{
		return COKPPDJGIEL switch
		{
			PBFLDLDGNBJ.ChipItem => IOPKGCEPNOI(), 
			PBFLDLDGNBJ.BuildSkill => PKGAMKAJBJI(), 
			_ => throw new ArgumentOutOfRangeException("archivesType", COKPPDJGIEL, null), 
		};
	}

	public uint MAEJNHABEIN()
	{
		return FALPIHIKJBA?.CBLHHMLLKCE ?? 0;
	}

	public void JDFCOLIIJMI(EEPOMNDIFLL CBJNHMPKKCN)
	{
		FALPIHIKJBA = CBJNHMPKKCN;
		EKCCPGLPNLH dataById = LKPKEOCIFAI.AGCOKLBKHAL.GetDataById(CBJNHMPKKCN.NEHAAJCANMG);
		EGBEIKFJMBO.Clear();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			EGBEIKFJMBO.Add(item);
		}
	}

	public bool CNGDLJMNBHD()
	{
		if (DMPGPBOGBFI == null)
		{
			return false;
		}
		return AHADIJFKFAO.NJDMPAIDLJC(DMPGPBOGBFI);
	}

	public bool CPFDFBDLDFF()
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(PFINJNBFBFG);
		if (dataById == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.PJGLDKEOBNI)
		{
			return false;
		}
		if (num > dataById.DPNEGCDHJHI)
		{
			return false;
		}
		return true;
	}

	public int PLMBBPKJGBI(int NEJIDECLNML)
	{
		switch (NEJIDECLNML)
		{
		case 30046:
			return 150;
		case 150:
			return 148;
		case 148:
			return 9206;
		default:
			LoggerHelper.ErrorFormat("当前ui:{0}没有下一步", NEJIDECLNML);
			return 0;
		}
	}

	private void NBEGJIJFEBJ(HJMIAMGAJAI LCBALGMABIC, int IMBDBDFDNLH)
	{
		BGPIKEPABFD.HPBNKJPDKIC(LCBALGMABIC, IMBDBDFDNLH);
	}

	public bool PCMHNFOCFKP(uint IMLAGEILNJN)
	{
		if (FALPIHIKJBA != null)
		{
			foreach (uint item in FALPIHIKJBA.EOKNMNJNLHK)
			{
				if (item == IMLAGEILNJN)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IOPKGCEPNOI()
	{
		foreach (BAKDEEOMEOF item in DBFHGBHNGME())
		{
			if (OLNMIKMPFPA(item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public void IKJDLNGKHLB(uint MOCNOCHBIGD)
	{
		PBHNNFLPLEH.BNPBHFAGFDD((DCPAHHKALGJ)MOCNOCHBIGD);
	}

	private bool PPAACJNJNBD(uint IHCHOJFOAAJ)
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE("IsHaveVisitedByDifficultyId{0}-{1}", 0, FALPIHIKJBA.NEHAAJCANMG, IHCHOJFOAAJ) == 1)
		{
			return true;
		}
		return false;
	}

	public Sprite FLBBEBIGFCG()
	{
		return APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GFGAIOKMAHN).GPCAEFFCAME);
	}

	public void IFIDKJIOOKF(DNNCGBAAKHH IDHNLKIIHLM)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueSettlementPanel, BCICAIJBOLN.BGEKMGHOIOE.GHMPEKMPECH(IDHNLKIIHLM), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public int KOLJAAALANF(int NEJIDECLNML)
	{
		switch (NEJIDECLNML)
		{
		case 150:
			return 30046;
		case 148:
			return 150;
		default:
			LoggerHelper.ErrorFormat("当前ui:{0}没有上一步", NEJIDECLNML);
			return 0;
		}
	}

	public bool HIIEBPJCGFN()
	{
		if (FALPIHIKJBA == null)
		{
			return false;
		}
		if (HLBFMMFIBFM())
		{
			return true;
		}
		if (CNGDLJMNBHD())
		{
			return true;
		}
		if (APFHFPCPOEA())
		{
			return true;
		}
		if (GGPDBFFKOAP())
		{
			return true;
		}
		if (FPDOMDNPNGJ())
		{
			return true;
		}
		return false;
	}

	public bool GGPDBFFKOAP()
	{
		foreach (JGOOBIJNDNJ item in LKPKEOCIFAI.KNNBCIPKDOP.GetList())
		{
			if (CCLDKKGEMGJ(item.PLDOCPIKIBF))
			{
				return true;
			}
		}
		return false;
	}

	public JGOOBIJNDNJ NPCEDOIIEKP(uint CNIAKPFKFJF)
	{
		if (OCKDKEHHNOK == null)
		{
			BFJFPDPKMMF();
		}
		foreach (JGOOBIJNDNJ item in OCKDKEHHNOK)
		{
			if (item.PLDOCPIKIBF == CNIAKPFKFJF)
			{
				return item;
			}
		}
		return null;
	}

	public IEnumerable<uint> DPOONOKMJJC()
	{
		return FALPIHIKJBA.KJDBDFMIKFD;
	}

	public void DOHDOPNKGLC()
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"/RogueV1/{PFINJNBFBFG}", 1);
	}

	public bool PKGAMKAJBJI(uint LHJBGLBJGPH)
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE("IsHaveVisitedByBuildSkillId{0}", 0, LHJBGLBJGPH) == 0)
		{
			return true;
		}
		return false;
	}

	public bool ODLCKCJDJLK(uint MIDHPOMKBOM)
	{
		foreach (LMAKDPECGDF item in LKPKEOCIFAI.EJPIJJLLGAF.GetList())
		{
			if (item.MFCEICGKLFP == MIDHPOMKBOM && PKGAMKAJBJI(item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public List<BJCCDKFBOBG> CNDMHHDKBFG(uint CNHOCHNLFNM)
	{
		if (CNHOCHNLFNM == 0)
		{
			return FFMAAJBDBPH;
		}
		if (BMALNOLCACL == null)
		{
			BMALNOLCACL = new Dictionary<uint, List<BJCCDKFBOBG>>();
			foreach (BJCCDKFBOBG item in CIFGGMOGAIF())
			{
				if (!BMALNOLCACL.ContainsKey(item.NLCEOGLCJCH))
				{
					BMALNOLCACL.Add(item.NLCEOGLCJCH, new List<BJCCDKFBOBG>());
				}
				BMALNOLCACL.get_Item(item.NLCEOGLCJCH).Add(item);
			}
		}
		if (BMALNOLCACL.TryGetValue(CNHOCHNLFNM, out var value))
		{
			return value;
		}
		return null;
	}

	public bool DGEEDAJNEEC(uint GPOJNFLOMPO)
	{
		if (FALPIHIKJBA == null)
		{
			return false;
		}
		return FALPIHIKJBA.MHBLLJFFIAP.Contains(GPOJNFLOMPO);
	}

	public void PJBGGAILEAK(uint LHJBGLBJGPH)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("IsHaveVisitedByBuildSkillId{0}", 1, LHJBGLBJGPH);
	}

	public int BMDHINEFKFN(uint GLMHFKJLMDP, uint MFEDIPDEJIO)
	{
		LKPKEOCIFAI.FNPOJNAPLOK.ForcePreLoadAll();
		List<BCOHIELDCBH> list = LKPKEOCIFAI.FNPOJNAPLOK.GetList();
		int num = BGPIKEPABFD.JOKJKBCBJAG(HJMIAMGAJAI.GradepointDiscount);
		foreach (BCOHIELDCBH item in list)
		{
			if (item.KOPEKKOAHAD == GLMHFKJLMDP && item.MFEDIPDEJIO == MFEDIPDEJIO)
			{
				return (int)item.PNBLDENEGLI - num;
			}
		}
		LoggerHelper.Error($"rouge_preset中找不到GunId:{GLMHFKJLMDP}-Grade:{MFEDIPDEJIO}相匹配的预设强固消耗配置，请策划检查表数据！");
		return 0;
	}

	private int FEDLHBHIBCP(int DMLAAAJAFLL, int MOOIAKONNFG)
	{
		if ((DMLAAAJAFLL & (1 << MOOIAKONNFG)) == 0)
		{
			DMLAAAJAFLL |= 1 << MOOIAKONNFG;
		}
		return DMLAAAJAFLL;
	}

	public uint NHMKIIBDKMH()
	{
		return KINGKIALHLJ.NJJGAFPBLFH;
	}

	public List<HJAKEIBFOIP> NFEOLLKPOPG()
	{
		return KINGKIALHLJ.NNLNCDFHMCM;
	}

	public bool OLNMIKMPFPA(uint MIDHPOMKBOM)
	{
		PMCFJHANONC dataById = LKPKEOCIFAI.PICJAALCCJA.GetDataById(MIDHPOMKBOM);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (FJFFODBFJEG(item))
			{
				return true;
			}
		}
		return false;
	}

	public List<FBGCLIOMHED> CBACMAKAJEF()
	{
		return EJCBONLLKJL.GMGLFCMBJGE.AIHNOHMJAKL.ToList();
	}
}
