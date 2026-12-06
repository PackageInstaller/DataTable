using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class KILCFJOMFKF : global::IDMLPJNFGGC<KILCFJOMFKF>
{
	private uint BBADBPKMNDA;

	private uint JJDBINEHHEK;

	private Dictionary<uint, CDEMELDJFOM> HDGOHDAKCCP = new Dictionary<uint, CDEMELDJFOM>();

	private uint BCFMHLBKHMF;

	private bool PAGLBMPIPFD;

	private CMBMNGLPFIJ AGHAKADMCAK = new CMBMNGLPFIJ();

	private PJPDACIIEJO HOFJOLBCGHM = new PJPDACIIEJO();

	private List<uint> FOKBJDCJMEF = new List<uint>();

	private List<uint> BFCAEJHLAIC = new List<uint>();

	private List<JMOKJDAEOEH> CPDIAOCEJHN = new List<JMOKJDAEOEH>();

	public MHJIDIKKJFB BFNMHCFDELN => IBDIENPDJLA();

	public uint CBLHHMLLKCE => JJDBINEHHEK;

	public override void FCJANODCMOJ()
	{
	}

	private int OLAHIDHHNCM(MFIGHDBBMCJ MPGDFDBLKGO)
	{
		if (!HOFJOLBCGHM.INEGGPDKOCI && FCBNMPCKPHJ() <= 0)
		{
			return 0;
		}
		BCGKPPADEFF dataById = LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(HOFJOLBCGHM.PCIMHDAGFFE);
		if (dataById == null)
		{
			return 0;
		}
		if (dataById.MEABEPELKID != 0)
		{
			return 0;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA, 0L);
		if (num <= 0)
		{
			return 0;
		}
		List<GPLEPCHEFDE> list = new List<GPLEPCHEFDE>();
		HOFJOLBCGHM.HAKJPFBLBKD(list);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).KOCHLLCBFOB <= num)
			{
				return 1;
			}
		}
		return 0;
	}

	public bool ELMGPJIFNHD(uint HICPEGCMABM)
	{
		return HDGOHDAKCCP.ContainsKey(HICPEGCMABM);
	}

	public uint KOLMHEOEHGN(uint HICPEGCMABM)
	{
		if (HDGOHDAKCCP.TryGetValue(HICPEGCMABM, out var value))
		{
			return value.CBLHHMLLKCE;
		}
		return 0u;
	}

	public long AMMACOLLBLL()
	{
		return BFNMHCFDELN switch
		{
			MHJIDIKKJFB.Open => Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA).ONICPOLHFEP, 
			MHJIDIKKJFB.Close => LMFHBGPMMBP(), 
			_ => 0L, 
		};
	}

	public int KBLDBGDGJAB()
	{
		return HDGOHDAKCCP.Count;
	}

	private void MEPABCDHOLM(PJDIBFGFMBO DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.KPHCPDGPJBC == BBADBPKMNDA)
		{
			BCFMHLBKHMF = DCAPJGFNDFA.KHCPGDJFPJC.BEILDEGLDFI;
			PONDCFBDDGE(DCAPJGFNDFA.KHCPGDJFPJC.CIJGIKIIAJC);
			CLLBLPCMPFL(DCAPJGFNDFA.KHCPGDJFPJC.LFADKDHKKMA);
			OMDCNCBKCMH(DCAPJGFNDFA.KHCPGDJFPJC.ACCOADBDKEM);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/TaskRewards");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
		}
	}

	public bool DECHKEONKDG()
	{
		OGPLBKGLGLJ dataById = LKPKEOCIFAI.AEHGBILKNHA.GetDataById(BBADBPKMNDA);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AmoTesco, dataById.BJHIGAPDGBP[i]) != PNJFNFMIEAA.Received)
			{
				return false;
			}
		}
		return true;
	}

	private void OMDCNCBKCMH(IList<KBPGCGPOPJD> GLJCEGGBFHC)
	{
		CPDIAOCEJHN.Clear();
		for (int i = 0; i < GLJCEGGBFHC.Count; i++)
		{
			JMOKJDAEOEH jMOKJDAEOEH = new JMOKJDAEOEH();
			jMOKJDAEOEH.PKBKGFGNFBL(GLJCEGGBFHC.get_Item(i));
			CPDIAOCEJHN.Add(jMOKJDAEOEH);
		}
	}

	public void NJPIPKIAOKN(uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.POPKBLDKFOI.PDLHEIBKAKH, 0L);
		uint num2 = INBEPFFJIJG / LKPKEOCIFAI.POPKBLDKFOI.CMLHDLBABOH;
		if (num < num2)
		{
			LoggerHelper.Error($"[Mayling]兑换用的道具(id: {LKPKEOCIFAI.POPKBLDKFOI.PDLHEIBKAKH})数量不足，无法兑换");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		DLEOIPGBEJF dLEOIPGBEJF = new DLEOIPGBEJF();
		dLEOIPGBEJF.KPHCPDGPJBC = BBADBPKMNDA;
		dLEOIPGBEJF.DLNMMODBIIJ = num2;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dLEOIPGBEJF, JJKNCOLEFOO);
	}

	public bool INEGGPDKOCI()
	{
		return HOFJOLBCGHM.INEGGPDKOCI;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (this.BBADBPKMNDA != BBADBPKMNDA)
		{
			return 0u;
		}
		return (uint)(Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/OnlyLobby/MaylingProcurement/TaskRewards") + Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods"));
	}

	private void DIAPMPPIIMI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((uint)IHIJNGMLPPK.PGLIFEADPLM == 73)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/TaskRewards");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
		}
	}

	public bool MGDLMBJPBKC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint FCPKNANCHNJ()
	{
		if (FOKBJDCJMEF.Count > 0)
		{
			return FOKBJDCJMEF.get_Item(0);
		}
		return 0u;
	}

	public int FCBNMPCKPHJ()
	{
		uint num = AFINPIBDNLP();
		if (BCFMHLBKHMF < num)
		{
			return (int)(num - BCFMHLBKHMF);
		}
		if (LMFHBGPMMBP() > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			return 0;
		}
		return -1;
	}

	public bool JOAIDCCABBH()
	{
		return AGHAKADMCAK.NALGFLPCHHK() > 0;
	}

	public void BNKLDPIDLHG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!CPFDFBDLDFF())
		{
			LoggerHelper.Error("[Mayling]活动未开启，无法执行事件操作");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		if (FCPKNANCHNJ() == 0)
		{
			LoggerHelper.Error("[Mayling]没有可以用于执行的事件");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		if (!HOFJOLBCGHM.INEGGPDKOCI)
		{
			LoggerHelper.Error("[Mayling]没有刷新商品是不可能有事件的");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		HKBHIPPKALB hKBHIPPKALB = new HKBHIPPKALB();
		hKBHIPPKALB.KPHCPDGPJBC = BBADBPKMNDA;
		hKBHIPPKALB.FKCGMDOLMEF = HOFJOLBCGHM.PCIMHDAGFFE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hKBHIPPKALB, JJKNCOLEFOO);
	}

	public uint LMJNPBHICAA()
	{
		return HOFJOLBCGHM.PCIMHDAGFFE;
	}

	public bool BAEDKGGBNCI()
	{
		return BCFMHLBKHMF == 0;
	}

	private void BIBLEBGCBBC(CFFCAFFPODB DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.KPHCPDGPJBC != BBADBPKMNDA)
		{
			return;
		}
		HOFJOLBCGHM.HIEEPMPIBJD();
		PONDCFBDDGE(DCAPJGFNDFA.CIJGIKIIAJC, DKMCNNMLJFP: true);
		foreach (KeyValuePair<uint, uint> item in DCAPJGFNDFA.PPJKDLOLKAI)
		{
			AGHAKADMCAK.FOACNOAIBME(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, uint> item2 in DCAPJGFNDFA.OGJNIBEOKGM)
		{
			AGHAKADMCAK.AJHEFNKNBPO(item2.Key, item2.Value);
		}
		JMOKJDAEOEH content = PEHPOJLCGLD(DCAPJGFNDFA.ACCOADBDKEM);
		Singleton<MessageSystemEx>.Instance.SendMessage(42153u, null, content);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
	}

	public long NNELCJOCLNN()
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		if (aBODIJCIPCF == null)
		{
			return 0L;
		}
		return aBODIJCIPCF.ONICPOLHFEP - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	public uint AFINPIBDNLP()
	{
		FBICPGPCCJC dataById = LKPKEOCIFAI.NFMHEBOILPB.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		if (aBODIJCIPCF == null)
		{
			return 0u;
		}
		long num = aBODIJCIPCF.INGKKACELNO;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - num;
		NJBAOMEAAFG nJBAOMEAAFG = null;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NJBAOMEAAFG dataById2 = LKPKEOCIFAI.BJHJPHAEJPJ.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.AONOBFFFPFK <= num2 && (nJBAOMEAAFG == null || nJBAOMEAAFG.AONOBFFFPFK < dataById2.AONOBFFFPFK))
			{
				nJBAOMEAAFG = dataById2;
			}
		}
		uint result = 0u;
		if (nJBAOMEAAFG != null)
		{
			result = nJBAOMEAAFG.IHMGLGAKGBP;
		}
		return result;
	}

	private JMOKJDAEOEH PEHPOJLCGLD(KBPGCGPOPJD GLJCEGGBFHC)
	{
		for (int i = 0; i < CPDIAOCEJHN.Count; i++)
		{
			if (CPDIAOCEJHN.get_Item(i).LIOAICPBFOJ == GLJCEGGBFHC.FKCGMDOLMEF)
			{
				CPDIAOCEJHN.get_Item(i).PKBKGFGNFBL(GLJCEGGBFHC);
				return CPDIAOCEJHN.get_Item(i);
			}
		}
		JMOKJDAEOEH jMOKJDAEOEH = new JMOKJDAEOEH();
		jMOKJDAEOEH.PKBKGFGNFBL(GLJCEGGBFHC);
		BCGKPPADEFF dataById = LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(GLJCEGGBFHC.FKCGMDOLMEF);
		if (dataById != null && dataById.MEABEPELKID == 0)
		{
			CPDIAOCEJHN.Add(jMOKJDAEOEH);
		}
		return jMOKJDAEOEH;
	}

	private void EAFOHJDIHAN(MNLIILPEDDK DCAPJGFNDFA)
	{
		_ = DCAPJGFNDFA.KPHCPDGPJBC;
		_ = BBADBPKMNDA;
	}

	public int LPNJDKPIHJJ()
	{
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA, 0L);
	}

	public void ACDHLAIDAGA(List<uint> OJGIGMPHAON, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!CPFDFBDLDFF())
		{
			LoggerHelper.Error("[Mayling]活动未开启，无法执行购买操作");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		if (!HOFJOLBCGHM.INEGGPDKOCI)
		{
			LoggerHelper.Error("[Mayling]商品列表不存在，无法购买商品");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		OFEOBDJFKJD oFEOBDJFKJD = new OFEOBDJFKJD();
		oFEOBDJFKJD.KPHCPDGPJBC = BBADBPKMNDA;
		oFEOBDJFKJD.DLEKOMJHMGP.AddRange(OJGIGMPHAON);
		oFEOBDJFKJD.FKCGMDOLMEF = HOFJOLBCGHM.PCIMHDAGFFE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oFEOBDJFKJD, JJKNCOLEFOO);
	}

	public uint FNPIAIHNMHE()
	{
		FBICPGPCCJC dataById = LKPKEOCIFAI.NFMHEBOILPB.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		if (aBODIJCIPCF == null)
		{
			return 0u;
		}
		long num = aBODIJCIPCF.INGKKACELNO;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - num;
		NJBAOMEAAFG nJBAOMEAAFG = null;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NJBAOMEAAFG dataById2 = LKPKEOCIFAI.BJHJPHAEJPJ.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.AONOBFFFPFK <= num2 && (nJBAOMEAAFG == null || nJBAOMEAAFG.AONOBFFFPFK < dataById2.AONOBFFFPFK))
			{
				nJBAOMEAAFG = dataById2;
			}
		}
		if (nJBAOMEAAFG == null)
		{
			return 0u;
		}
		NJBAOMEAAFG nJBAOMEAAFG2 = null;
		for (int j = 0; j < dataById.BJHIGAPDGBP.Count; j++)
		{
			NJBAOMEAAFG dataById3 = LKPKEOCIFAI.BJHJPHAEJPJ.GetDataById(dataById.BJHIGAPDGBP[j]);
			if (dataById3.AONOBFFFPFK < nJBAOMEAAFG.AONOBFFFPFK && (nJBAOMEAAFG2 == null || nJBAOMEAAFG2.AONOBFFFPFK < dataById3.AONOBFFFPFK))
			{
				nJBAOMEAAFG2 = dataById3;
			}
		}
		uint result = 0u;
		if (nJBAOMEAAFG2 != null)
		{
			result = nJBAOMEAAFG2.IHMGLGAKGBP;
		}
		return result;
	}

	public bool KFCLPCIDAKG()
	{
		OGPLBKGLGLJ dataById = LKPKEOCIFAI.AEHGBILKNHA.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AmoTesco, dataById.BJHIGAPDGBP[i]) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PJDIBFGFMBO>(AFKDMDMGOAJ.MsgScActivityAmoTescoGetInfo, MEPABCDHOLM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HMCAIMNCLIM>(AFKDMDMGOAJ.MsgScActivityAmoTescoStoreRefresh, OJKMHKIKOMC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GFCKEPLJBKE>(AFKDMDMGOAJ.MsgScActivityAmoTescoConfirmEvent, EPKNKCCMGCH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CFFCAFFPODB>(AFKDMDMGOAJ.MsgScActivityAmoTescoPurchase, BIBLEBGCBBC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BJNKBDKIFCE>(AFKDMDMGOAJ.MsgScActivityAmoTescoUpdateHistoryText, DCNKDBKFNJK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MNLIILPEDDK>(AFKDMDMGOAJ.MsgScActivityAmoTescoExchangeToken, EAFOHJDIHAN);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods", OLAHIDHHNCM);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/OnlyLobby/MaylingProcurement/TaskRewards", KEHDBEPNEAH);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, EBHNBKDNGHO);
		Singleton<MessageSystemEx>.Instance.AddListener(6011u, DIAPMPPIIMI);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, DIAPMPPIIMI);
		Singleton<MessageSystemEx>.Instance.AddListener(6007u, DIAPMPPIIMI);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BFMJEPANGDB);
	}

	public void CCDOBEEKBKF()
	{
		AGHAKADMCAK.NIJCKENBIHJ();
	}

	public uint BMLJIBIDOOK()
	{
		BCGKPPADEFF bCGKPPADEFF = null;
		return ((!INEGGPDKOCI()) ? HJEPBIOCKEG.HPAMBCHJOGL(BBADBPKMNDA, BCFMHLBKHMF + 1) : LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(HOFJOLBCGHM.PCIMHDAGFFE))?.GJFECHACHOI ?? 0;
	}

	private void BFMJEPANGDB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM != null && (uint)IHIJNGMLPPK.PGLIFEADPLM == LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
		}
	}

	public bool JEPLCPPHIBD(uint BCKJAFJBHIA)
	{
		return BCKJAFJBHIA <= JJDBINEHHEK;
	}

	public uint LMFHBGPMMBP()
	{
		FBICPGPCCJC dataById = LKPKEOCIFAI.NFMHEBOILPB.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		if (aBODIJCIPCF == null)
		{
			return 0u;
		}
		long num = aBODIJCIPCF.INGKKACELNO;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - num;
		NJBAOMEAAFG nJBAOMEAAFG = null;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NJBAOMEAAFG dataById2 = LKPKEOCIFAI.BJHJPHAEJPJ.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.AONOBFFFPFK > num2 && (nJBAOMEAAFG == null || nJBAOMEAAFG.AONOBFFFPFK > dataById2.AONOBFFFPFK))
			{
				nJBAOMEAAFG = dataById2;
			}
		}
		if (nJBAOMEAAFG != null)
		{
			return nJBAOMEAAFG.AONOBFFFPFK + (uint)(int)num;
		}
		return 0u;
	}

	public void NBAOFJKCNNE()
	{
		if (AFINPIBDNLP() != (uint)CDCEHGEHPLL())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("MaylingStoreActivityRefreshMaxCount", (int)AFINPIBDNLP());
		}
	}

	public bool ILPJILJEPIN()
	{
		int num = PGCDLFJOLEL.OOCOIBFDPPE($"MaylingProcurementReadMaxRefreshCount_{BBADBPKMNDA}", 0);
		if (num > 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > num)
		{
			return true;
		}
		return false;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PJDIBFGFMBO>(AFKDMDMGOAJ.MsgScActivityAmoTescoGetInfo, MEPABCDHOLM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HMCAIMNCLIM>(AFKDMDMGOAJ.MsgScActivityAmoTescoStoreRefresh, OJKMHKIKOMC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GFCKEPLJBKE>(AFKDMDMGOAJ.MsgScActivityAmoTescoConfirmEvent, EPKNKCCMGCH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CFFCAFFPODB>(AFKDMDMGOAJ.MsgScActivityAmoTescoPurchase, BIBLEBGCBBC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BJNKBDKIFCE>(AFKDMDMGOAJ.MsgScActivityAmoTescoUpdateHistoryText, DCNKDBKFNJK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MNLIILPEDDK>(AFKDMDMGOAJ.MsgScActivityAmoTescoExchangeToken, EAFOHJDIHAN);
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/OnlyLobby/MaylingProcurement/TaskRewards");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, EBHNBKDNGHO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6011u, DIAPMPPIIMI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, DIAPMPPIIMI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6007u, DIAPMPPIIMI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, BFMJEPANGDB);
	}

	private void PONDCFBDDGE(MapField<uint, LAKMNJLMEML> GLJCEGGBFHC, bool DKMCNNMLJFP = false)
	{
		JJDBINEHHEK = 0u;
		foreach (KeyValuePair<uint, LAKMNJLMEML> item in GLJCEGGBFHC)
		{
			if (!HDGOHDAKCCP.TryGetValue(item.Key, out var value))
			{
				value = new CDEMELDJFOM();
				HDGOHDAKCCP.Add(item.Key, value);
				if (DKMCNNMLJFP)
				{
					AGHAKADMCAK.JEAMBFOIOEA(item.Key, item.Value.CBLHHMLLKCE, value.CBLHHMLLKCE);
				}
			}
			else if (DKMCNNMLJFP && value.CBLHHMLLKCE != item.Value.CBLHHMLLKCE)
			{
				AGHAKADMCAK.JEAMBFOIOEA(item.Key, item.Value.CBLHHMLLKCE, value.CBLHHMLLKCE);
			}
			value.PKBKGFGNFBL(item.Key, item.Value);
			JJDBINEHHEK += item.Value.CBLHHMLLKCE;
		}
	}

	public void HAKJPFBLBKD(List<GPLEPCHEFDE> JPFCMHEDDEJ)
	{
		HOFJOLBCGHM.HAKJPFBLBKD(JPFCMHEDDEJ);
	}

	public uint PBJFGJPGCJN()
	{
		return BCFMHLBKHMF;
	}

	public List<uint> FKEBOJJJEIK()
	{
		return BFCAEJHLAIC;
	}

	private MHJIDIKKJFB IBDIENPDJLA()
	{
		if (!CPFDFBDLDFF())
		{
			return MHJIDIKKJFB.None;
		}
		if (INEGGPDKOCI())
		{
			return MHJIDIKKJFB.Open;
		}
		if (FCBNMPCKPHJ() != 0)
		{
			return MHJIDIKKJFB.Open;
		}
		return MHJIDIKKJFB.Close;
	}

	public int PINLGMFFLIK()
	{
		BCGKPPADEFF bCGKPPADEFF = null;
		bCGKPPADEFF = ((!INEGGPDKOCI()) ? HJEPBIOCKEG.HPAMBCHJOGL(BBADBPKMNDA, BCFMHLBKHMF + 1) : LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(HOFJOLBCGHM.PCIMHDAGFFE));
		if (bCGKPPADEFF != null)
		{
			LNBAPPOCIFG dataById = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(bCGKPPADEFF.PCGELFABHFL);
			if (dataById != null)
			{
				return (int)(0 - dataById.BDNBLOEGKKA);
			}
		}
		return 0;
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		this.BBADBPKMNDA = BBADBPKMNDA;
		PKCOABPEPDB(BBADBPKMNDA);
	}

	public int CDCEHGEHPLL()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("MaylingStoreActivityRefreshMaxCount", 0);
	}

	public void PHIJBHFOPKB(uint DLFLKDDOLFF, List<uint> FPNOOLFOEKD)
	{
		BKFJGDMFMDL bKFJGDMFMDL = new BKFJGDMFMDL();
		bKFJGDMFMDL.KPHCPDGPJBC = BBADBPKMNDA;
		bKFJGDMFMDL.FKCGMDOLMEF = DLFLKDDOLFF;
		bKFJGDMFMDL.IHHDDDEGOLG.AddRange(FPNOOLFOEKD);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKFJGDMFMDL);
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public CMBMNGLPFIJ BPPDAAJFBML()
	{
		return AGHAKADMCAK;
	}

	public CDEMELDJFOM FJCPONBDKGP(uint HICPEGCMABM)
	{
		if (HDGOHDAKCCP.TryGetValue(HICPEGCMABM, out var value))
		{
			return value;
		}
		CDEMELDJFOM cDEMELDJFOM = new CDEMELDJFOM();
		cDEMELDJFOM.PKBKGFGNFBL(HICPEGCMABM);
		return cDEMELDJFOM;
	}

	public void DNKOFPDEPLB()
	{
		PAGLBMPIPFD = false;
		int num = PGCDLFJOLEL.OOCOIBFDPPE($"MaylingProcurementReadMaxRefreshCount_{BBADBPKMNDA}", 0);
		int num2 = (int)LMFHBGPMMBP();
		if (num != num2)
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"MaylingProcurementReadMaxRefreshCount_{BBADBPKMNDA}", num2);
		}
	}

	public bool IBCNPJKNCKK()
	{
		if (BCFMHLBKHMF > 1)
		{
			return PAGLBMPIPFD;
		}
		return false;
	}

	private void EBHNBKDNGHO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LBKFOLGIAPA();
	}

	public bool MDEOEKBNINO()
	{
		return BFCAEJHLAIC.Count > 0;
	}

	public override void HIEEPMPIBJD()
	{
		HDGOHDAKCCP.Clear();
		JJDBINEHHEK = 0u;
		BFCAEJHLAIC.Clear();
		FOKBJDCJMEF.Clear();
		HOFJOLBCGHM.HIEEPMPIBJD();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/TaskRewards");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
	}

	private void DCNKDBKFNJK(BJNKBDKIFCE DCAPJGFNDFA)
	{
		for (int i = 0; i < CPDIAOCEJHN.Count; i++)
		{
			JMOKJDAEOEH jMOKJDAEOEH = CPDIAOCEJHN.get_Item(i);
			if (jMOKJDAEOEH.LIOAICPBFOJ == DCAPJGFNDFA.FKCGMDOLMEF)
			{
				jMOKJDAEOEH.HPCHIGOAOJB(DCAPJGFNDFA.IHHDDDEGOLG);
			}
		}
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/MaylingProcurement";
	}

	public void PKCOABPEPDB(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OJJOECJDOPB oJJOECJDOPB = new OJJOECJDOPB();
		oJJOECJDOPB.KPHCPDGPJBC = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oJJOECJDOPB, JJKNCOLEFOO);
	}

	public List<JMOKJDAEOEH> KBIHHFHACGO()
	{
		return CPDIAOCEJHN;
	}

	private void EPKNKCCMGCH(GFCKEPLJBKE DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.KPHCPDGPJBC != BBADBPKMNDA)
		{
			return;
		}
		FOKBJDCJMEF.Remove(DCAPJGFNDFA.EGMMPPMFOHG);
		BFCAEJHLAIC.Add(DCAPJGFNDFA.EGMMPPMFOHG);
		AODEIEMFELG aODEIEMFELG = null;
		switch (DCAPJGFNDFA.BMKOODNIEIN)
		{
		case GFCKEPLJBKE.JDKEMLMGAKJ.ChangeDiscountEvent:
			foreach (KeyValuePair<uint, uint> item in DCAPJGFNDFA.NLMEKNIDCDC.DIABBLNIBAD)
			{
				HOFJOLBCGHM.BNGDDHFCLGG(item.Key, item.Value);
			}
			aODEIEMFELG = new KJNGEEHNKMF(EBGNFDGJCKI.GoodsDiscountChanged);
			break;
		case GFCKEPLJBKE.JDKEMLMGAKJ.AddNewGoodEvent:
		{
			for (int i = 0; i < DCAPJGFNDFA.KHOJPCDFDOO.NHHBMMJFHOA.Count; i++)
			{
				HOFJOLBCGHM.HINGJMJIIBK(DCAPJGFNDFA.KHOJPCDFDOO.NHHBMMJFHOA[i]);
			}
			aODEIEMFELG = new KJNGEEHNKMF(EBGNFDGJCKI.GoodsListAdd);
			break;
		}
		case GFCKEPLJBKE.JDKEMLMGAKJ.AddToken:
			aODEIEMFELG = new KCJMPPDAPIK
			{
				KLBCGEIINLH = DCAPJGFNDFA.CCMKHEDGEKC.CFBHDGLIICO
			};
			break;
		default:
			aODEIEMFELG = new KJNGEEHNKMF(EBGNFDGJCKI.None);
			break;
		}
		aODEIEMFELG.EGMMPPMFOHG = DCAPJGFNDFA.EGMMPPMFOHG;
		Singleton<MessageSystemEx>.Instance.SendMessage(42151u, null, aODEIEMFELG);
	}

	public override void PDMONGPIPCG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(42150u);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
	}

	private void LBKFOLGIAPA()
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/TaskRewards");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
	}

	public List<CDEMELDJFOM> HKLLGNOIGFF()
	{
		return new List<CDEMELDJFOM>(HDGOHDAKCCP.Values);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool CPFDFBDLDFF()
	{
		return Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA);
	}

	public int LPLAKPCIALB()
	{
		string text = PlayerPrefs.GetString(EGDFEHPLJOM());
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		if (int.TryParse(text, out var result))
		{
			return result;
		}
		return 0;
	}

	public string EGDFEHPLJOM()
	{
		return Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "MaylingProcurement_Purchase_Read";
	}

	public uint PCIEIPDLPGP()
	{
		return BBADBPKMNDA;
	}

	private void OJKMHKIKOMC(HMCAIMNCLIM DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.KPHCPDGPJBC == BBADBPKMNDA)
		{
			if (BCFMHLBKHMF != DCAPJGFNDFA.BEILDEGLDFI)
			{
				PAGLBMPIPFD = true;
			}
			BCFMHLBKHMF = DCAPJGFNDFA.BEILDEGLDFI;
			CLLBLPCMPFL(DCAPJGFNDFA.LFADKDHKKMA);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OnlyLobby/MaylingProcurement/PurchaseSpecailRefreshGoods");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/MaylingProcurement");
		}
	}

	public void OIGIIDCFDNG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!CPFDFBDLDFF())
		{
			LoggerHelper.Error("[Mayling]活动未开启，无法执行刷新商品列表操作");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		if (HOFJOLBCGHM.INEGGPDKOCI)
		{
			LoggerHelper.Error("[Mayling]已经获取到了商品列表，无需重复获取");
			JJKNCOLEFOO?.Invoke(-1000001);
			return;
		}
		if (FCBNMPCKPHJ() == 0)
		{
			LoggerHelper.Error("[Mayling]当前达到了刷新最大次数，无法请求刷新商品列表");
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		EDNFBDDILIP eDNFBDDILIP = new EDNFBDDILIP();
		eDNFBDDILIP.KPHCPDGPJBC = BBADBPKMNDA;
		eDNFBDDILIP.BEILDEGLDFI = BCFMHLBKHMF + 1;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eDNFBDDILIP, JJKNCOLEFOO);
	}

	private void CLLBLPCMPFL(AIBBIKEOIOJ GLJCEGGBFHC)
	{
		BFCAEJHLAIC.Clear();
		FOKBJDCJMEF.Clear();
		HOFJOLBCGHM.HIEEPMPIBJD();
		if (GLJCEGGBFHC != null)
		{
			FOKBJDCJMEF.AddRange(GLJCEGGBFHC.DGPDGEHILJA);
			BFCAEJHLAIC.AddRange(GLJCEGGBFHC.IAFGCNBFPMI);
			HOFJOLBCGHM.MCKNOGKMBHO(GLJCEGGBFHC);
		}
	}

	public bool MBGFBDPDMEI()
	{
		int num = DKPKAKAEJLO.EIJPPNMLCKK(LPLAKPCIALB(), 5, 0);
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			return true;
		}
		return false;
	}

	private int KEHDBEPNEAH(MFIGHDBBMCJ PMIPONOIJKN)
	{
		if (!KFCLPCIDAKG())
		{
			return 0;
		}
		return 1;
	}
}
