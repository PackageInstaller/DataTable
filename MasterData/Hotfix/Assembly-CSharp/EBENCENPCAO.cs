using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class EBENCENPCAO : Singleton<EBENCENPCAO>
{
	public static uint MMINFANDLDC = 1001u;

	public static uint CPDENFHDEBP = 999u;

	public static uint BGGGBIECFDL = 998u;

	public static uint FNHMFCIFOKN = 997u;

	public static uint FCENLOONMBP = 996u;

	private uint GMMOMGEMNBG;

	private uint AKAHFJHHCML;

	private uint DAHOLKJKJEB;

	public bool NKAJAFOLEDC;

	private uint DJOFKECMOIL;

	public uint IENFAKKIPEM
	{
		get
		{
			if (GMMOMGEMNBG != 0)
			{
				return GMMOMGEMNBG;
			}
			return MMINFANDLDC;
		}
		set
		{
			GMMOMGEMNBG = value;
		}
	}

	public uint JPPCOGOEHBP
	{
		get
		{
			if (AKAHFJHHCML != 0)
			{
				return AKAHFJHHCML;
			}
			return 1u;
		}
		set
		{
			AKAHFJHHCML = value;
		}
	}

	public uint DICNNMOBLLA
	{
		get
		{
			if (DAHOLKJKJEB != 0)
			{
				return DAHOLKJKJEB;
			}
			return 1u;
		}
		set
		{
			DAHOLKJKJEB = value;
		}
	}

	public uint PNDODKAAMHN => DJOFKECMOIL;

	private void KPCOCFNNFCN(GELGIILGONI DCAPJGFNDFA)
	{
		DICNNMOBLLA = DCAPJGFNDFA.HBOMHICAAFK;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PBOHPLEJMHK>(AFKDMDMGOAJ.MsgScBackgroundInfo, LGHKHAJKNEM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BENEDKFHIIO>(AFKDMDMGOAJ.MsgScBackgroundChange, ENFHIAMJMHK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPFBDAHHGLH>(AFKDMDMGOAJ.MsgScGetGamePlayStatus, MCBPKACBPGF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BIPFIFOEHOK>(AFKDMDMGOAJ.MsgScGetBgm, NNEDKNLCELE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CMKPJNJHDBK>(AFKDMDMGOAJ.MsgScSetBgm, FIJJIINBAHO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GELGIILGONI>(AFKDMDMGOAJ.MsgScGetLobbyBgm, KPCOCFNNFCN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FIOAOILBBAH>(AFKDMDMGOAJ.MsgScSetLobbyBgm, INPABKCIIIE);
	}

	public List<PFBGCEMMBHO> HJOHKENJFPK()
	{
		List<PFBGCEMMBHO> list = new List<PFBGCEMMBHO>();
		DCBHOFEKLFP dataById = LKPKEOCIFAI.BOJPKHFJILB.GetDataById(1L);
		DCBHOFEKLFP dataById2 = LKPKEOCIFAI.BOJPKHFJILB.GetDataById(3L);
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			PFBGCEMMBHO dataById3 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item);
			list.Add(dataById3);
		}
		foreach (uint item2 in LKPKEOCIFAI.BOJPKHFJILB.GetDataById(6L).BJHIGAPDGBP)
		{
			PFBGCEMMBHO dataById4 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item2);
			list.Add(dataById4);
		}
		foreach (uint item3 in dataById2.BJHIGAPDGBP)
		{
			PFBGCEMMBHO dataById5 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item3);
			list.Add(dataById5);
		}
		if (Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH())
		{
			foreach (uint item4 in LKPKEOCIFAI.BOJPKHFJILB.GetDataById(4L).BJHIGAPDGBP)
			{
				PFBGCEMMBHO dataById6 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item4);
				list.Add(dataById6);
			}
		}
		if (Singleton<AOBGNMCNGKP>.Instance.LPHFAHIGPFN())
		{
			foreach (uint item5 in LKPKEOCIFAI.BOJPKHFJILB.GetDataById(5L).BJHIGAPDGBP)
			{
				PFBGCEMMBHO dataById7 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item5);
				list.Add(dataById7);
			}
		}
		if (Singleton<ELCLECKEIGP>.Instance.DHAMPKMCHLP())
		{
			DCBHOFEKLFP dataById8 = LKPKEOCIFAI.BOJPKHFJILB.GetDataById(7L);
			if (dataById8 != null)
			{
				foreach (uint item6 in dataById8.BJHIGAPDGBP)
				{
					PFBGCEMMBHO dataById9 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item6);
					list.Add(dataById9);
				}
			}
		}
		if (Singleton<ELCLECKEIGP>.Instance.CJJHIDLABAL())
		{
			DCBHOFEKLFP dataById10 = LKPKEOCIFAI.BOJPKHFJILB.GetDataById(8L);
			if (dataById10 != null)
			{
				foreach (uint item7 in dataById10.BJHIGAPDGBP)
				{
					PFBGCEMMBHO dataById11 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(item7);
					list.Add(dataById11);
				}
			}
		}
		return list;
	}

	public void NDNMIGGAKEP(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		POHDOCBDBOP pOHDOCBDBOP = new POHDOCBDBOP();
		pOHDOCBDBOP.HBOMHICAAFK = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pOHDOCBDBOP, JJKNCOLEFOO);
	}

	public void HIEEPMPIBJD()
	{
		NKAJAFOLEDC = false;
		DJOFKECMOIL = 0u;
		T0BGHelper.OEIOEHBGOPM(HAGLNLAFGNA: true);
	}

	public void JMJBOPOFNGL(uint PBLIPGLPGBI)
	{
		uint bFIJELIFOBK = 0u;
		uint aLACOJEJHHD = 0u;
		uint num = IENFAKKIPEM;
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(num);
		PFBGCEMMBHO dataById2 = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(PBLIPGLPGBI);
		if (dataById != null && dataById2 != null)
		{
			if (dataById.PAPJDGEPNMB == 4)
			{
				bFIJELIFOBK = Singleton<CBKFICBBIIB>.Instance.FBAGOHPHENI();
			}
			else if (dataById.PAPJDGEPNMB == 5)
			{
				bFIJELIFOBK = Singleton<AOBGNMCNGKP>.Instance.NPGNMGGGMNG();
			}
			if (dataById2.PAPJDGEPNMB == 4)
			{
				aLACOJEJHHD = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
			}
			else if (dataById2.PAPJDGEPNMB == 5)
			{
				aLACOJEJHHD = (uint)BarrackHelper.JNODPEICECO.AOGLCINKCFP;
			}
			HBHNKIMMHJF(num, PBLIPGLPGBI, bFIJELIFOBK, aLACOJEJHHD);
		}
	}

	private void LGHKHAJKNEM(PBOHPLEJMHK MAINBJEODKO)
	{
		IENFAKKIPEM = MAINBJEODKO.IENFAKKIPEM;
		if (IENFAKKIPEM == CPDENFHDEBP)
		{
			bool flag = Singleton<CBKFICBBIIB>.Instance.HFOEEIKJINK();
			if (!Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH())
			{
				IENFAKKIPEM = MMINFANDLDC;
			}
			if (flag)
			{
				Singleton<AccountNetCmdHandler>.Instance.GJFMAHNBFLK();
			}
		}
		else if (IENFAKKIPEM == 998 && Singleton<AOBGNMCNGKP>.Instance.NPGNMGGGMNG() == 0)
		{
			IENFAKKIPEM = 1001u;
		}
	}

	private void NNEDKNLCELE(BIPFIFOEHOK DCAPJGFNDFA)
	{
		JPPCOGOEHBP = DCAPJGFNDFA.HBOMHICAAFK;
	}

	public void JKOEJAAEPPB()
	{
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(3u, (int ret) =>
		{
			if (ret == -1000001 && Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass))
			{
				Singleton<AFAFONNFOPA>.Instance.JHNLMAPOJPH();
			}
		});
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(93u, (int ret) =>
		{
			if (ret == -1000001 && Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass1))
			{
				Singleton<OPGCIHCJCFK>.Instance.JHNLMAPOJPH();
			}
		});
	}

	public void EFEONEFNKHF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CHMJICNJHJC dKMPBDOFJNA = new CHMJICNJHJC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint FHFOKEPLGBL()
	{
		if (DJOFKECMOIL != 0)
		{
			return DJOFKECMOIL;
		}
		return GMMOMGEMNBG;
	}

	public void MKABGBDCIJL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JAAPHHPEBJA dKMPBDOFJNA = new JAAPHHPEBJA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool HCFECCJGCEL(uint IHCHOJFOAAJ)
	{
		return PlayerPrefs.HasKey("BackgroundViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ);
	}

	public int MAIFJPCNBGP()
	{
		int num = 0;
		foreach (PFBGCEMMBHO item in Singleton<EBENCENPCAO>.Instance.HJOHKENJFPK())
		{
			if (item.IDHNKHMOEHN == 1)
			{
				uint iHCHOJFOAAJ = item.FJOHFBDLKDH;
				if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(iHCHOJFOAAJ) && !HCFECCJGCEL(item.BJHIGAPDGBP))
				{
					num++;
				}
			}
		}
		return num;
	}

	public void PGKGBGNCNJB(uint IHCHOJFOAAJ)
	{
		PlayerPrefs.SetInt("BackgroundViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ, 1);
	}

	public void ODGHLAEHJIJ(uint CIBKPMGNCAF)
	{
		DJOFKECMOIL = CIBKPMGNCAF;
	}

	public void PCOBCCKECOO(uint GLMHFKJLMDP)
	{
		if ((!Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI) && PGCDLFJOLEL.OOCOIBFDPPE("WatchedMainScreenAvg") != 1) || GLMHFKJLMDP == 0 || NKAJAFOLEDC)
		{
			return;
		}
		NKAJAFOLEDC = true;
		if (CriWareAudioController.JGFCMPIDEGA())
		{
			return;
		}
		AEKFOBHKCNL dataById = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(GLMHFKJLMDP);
		PBFHMIAFLMF pBFHMIAFLMF = null;
		if (dataById != null)
		{
			pBFHMIAFLMF = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.HCJDBKCOCEE);
		}
		if (pBFHMIAFLMF != null)
		{
			string[] array = pBFHMIAFLMF.BBDOLBLPCNO.Split('/');
			if (array.Length >= 2)
			{
				CriWareAudioController.BDMJNEDNEBM(array[0], array[1]);
			}
		}
	}

	public void LMCBIKNFMDJ(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JLJHBMJBKLF jLJHBMJBKLF = new JLJHBMJBKLF();
		jLJHBMJBKLF.LHBPLGPANEM = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jLJHBMJBKLF, JJKNCOLEFOO);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PBOHPLEJMHK>(AFKDMDMGOAJ.MsgScBackgroundInfo, LGHKHAJKNEM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BENEDKFHIIO>(AFKDMDMGOAJ.MsgScBackgroundChange, ENFHIAMJMHK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LPFBDAHHGLH>(AFKDMDMGOAJ.MsgScGetGamePlayStatus, MCBPKACBPGF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BIPFIFOEHOK>(AFKDMDMGOAJ.MsgScGetBgm, NNEDKNLCELE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CMKPJNJHDBK>(AFKDMDMGOAJ.MsgScSetBgm, FIJJIINBAHO);
	}

	public void HCNAECBEGGB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BIDHHABODPG dKMPBDOFJNA = new BIDHHABODPG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void FIJJIINBAHO(CMKPJNJHDBK DCAPJGFNDFA)
	{
		JPPCOGOEHBP = DCAPJGFNDFA.HBOMHICAAFK;
	}

	private void INPABKCIIIE(FIOAOILBBAH DCAPJGFNDFA)
	{
		DICNNMOBLLA = DCAPJGFNDFA.HBOMHICAAFK;
	}

	private void ENFHIAMJMHK(BENEDKFHIIO LAJMPNPACJG)
	{
	}

	public bool DIPJMGBMHBI()
	{
		try
		{
			if (JDLLJDHMMGE())
			{
				return true;
			}
			if (Singleton<KILGDGPEMBF>.Instance.PCIKJIPJHFM(4u))
			{
				return true;
			}
			if (Singleton<KILGDGPEMBF>.Instance.LGKGBIEGBOA())
			{
				return true;
			}
			if (Singleton<BPFIACAHPME>.Instance.MAIFJPCNBGP() != 0)
			{
				return true;
			}
			if (FMEBAMIBCNF.MAIFJPCNBGP() > 0)
			{
				return true;
			}
			if (Singleton<BJMKLHLNMJL>.Instance.IANNGGPILMD() != 0)
			{
				return true;
			}
			if (Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() + Singleton<EEDEOLNDCFF>.Instance.CNLLMEHHMLG() != 0)
			{
				return true;
			}
			if (Singleton<JPNCPBHPNLA>.Instance.ENOECEGAJLJ() > 0)
			{
				return true;
			}
			if (Singleton<DMDCDBLCFBL>.Instance.MIDOAJNHGCC() > 0)
			{
				return true;
			}
			if (Singleton<LCHCJLPEHJI>.Instance.CDCOLGGJPLI())
			{
				return true;
			}
			if (Singleton<AFAFONNFOPA>.Instance.FIPOEBEAPNJ() > 0)
			{
				return true;
			}
			if (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN("Main/Activity"))
			{
				return true;
			}
			if (Singleton<EAEEOLAIHFF>.Instance.IKBDBMMDGGO(OLPOAGEFGMA.All))
			{
				return true;
			}
			if (Singleton<OILGONAIODM>.Instance.DJLHEKJOBGI() > 0)
			{
				return true;
			}
			if (Singleton<BGOLELMCJCK>.Instance.PEDCDNFNKNG(null) > 0)
			{
				return true;
			}
			if (Singleton<PDAFHONNGIH>.Instance.GACMIMEGKLM(BAHIPICAEKI: true) + Singleton<PDAFHONNGIH>.Instance.LFNBOPJIKAK() != 0)
			{
				return true;
			}
			if (Singleton<PCJKIFLOMPO>.Instance.FIHBBJAHPIM())
			{
				return true;
			}
			if (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN("Main/OutfitCollection"))
			{
				return true;
			}
			return false;
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"主界面红点报错：{arg}");
			return false;
		}
	}

	public void IPGGKHLEEJG(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FCGMKPPFCIA fCGMKPPFCIA = new FCGMKPPFCIA();
		fCGMKPPFCIA.HBOMHICAAFK = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fCGMKPPFCIA, JJKNCOLEFOO);
	}

	public void HBHNKIMMHJF(uint MKJKIMMPDOI, uint MMHOAGAHGHF, uint BFIJELIFOBK, uint ALACOJEJHHD)
	{
		IGEDBCNNNCP iGEDBCNNNCP = new IGEDBCNNNCP(MKJKIMMPDOI, MMHOAGAHGHF, BFIJELIFOBK, ALACOJEJHHD);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.BackgroundChangeLog, null, iGEDBCNNNCP);
		IENFAKKIPEM = MMHOAGAHGHF;
	}

	private bool JDLLJDHMMGE()
	{
		bool flag = false;
		List<AAINJJBBNDM> list = HOMJKCMHFCE.PNJEHNMBAKO();
		for (int i = 0; i < list.Count; i++)
		{
			flag = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(list.get_Item(i).IHCHOJFOAAJ) != 0;
			if (flag)
			{
				return flag;
			}
		}
		if (!Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF() && !Singleton<KILGDGPEMBF>.Instance.HCFDCLNFDFI() && !Singleton<KILGDGPEMBF>.Instance.GPGELEJNFHM())
		{
			return Singleton<KILGDGPEMBF>.Instance.PDGBNAGGECM();
		}
		return true;
	}

	private void MCBPKACBPGF(LPFBDAHHGLH IHIJNGMLPPK)
	{
	}
}
