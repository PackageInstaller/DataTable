using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPJOBHMDJFL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class PKNMFHIDPKJ
	{
		private Image GCLAMIDCKEG;

		private Button GJPKIPBFFGJ;

		private Animator EOBHELMIIEL;

		private RectTransform HDNOCBKKKCH;

		private Action<int> BBOLIGLOAOC;

		public int JGHOMMNALCB;

		private int AGJGCDIDOIH = -2;

		public void LDIGECBNBIM(bool JGOFOKFGDKI)
		{
			GJPKIPBFFGJ.interactable = !JGOFOKFGDKI;
		}

		public void PKBKGFGNFBL(int JFDBEBMJNEE, Sprite HJANMMINPGN, Action<int> HEHJEJJFAKO)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
			GCLAMIDCKEG.sprite = HJANMMINPGN;
			BBOLIGLOAOC = HEHJEJJFAKO;
		}

		public void OOBMAFNFHCM(int DCNCKLOKFJM)
		{
			if (AGJGCDIDOIH != DCNCKLOKFJM)
			{
				AGJGCDIDOIH = DCNCKLOKFJM;
				HDNOCBKKKCH.gameObject.SetActive(DCNCKLOKFJM == -1);
				EOBHELMIIEL.SetBool("Finished", DCNCKLOKFJM == 1);
			}
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			BBOLIGLOAOC?.Invoke(JGHOMMNALCB);
		}

		public PKNMFHIDPKJ(Transform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Image>("mImg_Icon", out GCLAMIDCKEG);
			component.DEEGNNPPAOH<Button>("mBtn_Action", out GJPKIPBFFGJ);
			component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
			component.DEEGNNPPAOH<RectTransform>("mTrans_RedPoint", out HDNOCBKKKCH);
			MHCKECCEIAH.DCCGIKDBLPO(GJPKIPBFFGJ).onClick = LFOBCGNGCPB;
		}
	}

	private class HJCGDEIEFHD
	{
		public int JGHOMMNALCB;

		public uint BJHIGAPDGBP;

		public bool PCPFALMGEFF;

		public bool OCMKMMFMIAG;

		public HJCGDEIEFHD()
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

		public int GMMDDKGEFAI()
		{
			if (!PCPFALMGEFF)
			{
				return 0;
			}
			if (!OCMKMMFMIAG)
			{
				return 1;
			}
			return 2;
		}
	}

	private class GMKEFPDCHEG
	{
		private ScrollListChild ELNIFPGLPPO;

		private Text DCLHIBHKHKB;

		private MJHJCPICCOD NKLFAPCKEAL;

		public GMKEFPDCHEG(Transform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<ScrollListChild>("mList_Item", out ELNIFPGLPPO);
			component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
		}

		public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
		{
			if (NKLFAPCKEAL == null)
			{
				Transform iIHMKDNGOAA = ELNIFPGLPPO.JBJILGPFMHJ();
				NKLFAPCKEAL = new MJHJCPICCOD(iIHMKDNGOAA);
			}
			NKLFAPCKEAL.OEFDOBHINHI(IHCHOJFOAAJ, 0, 0L);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ);
			if (dataById == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("找不到Item配置{0}，请策划检测Item配置", IHCHOJFOAAJ);
			}
			else
			{
				DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			}
		}
	}

	private static int DCKDNGDMNNG = -1;

	private List<MLHMJKAIMIH> MNFHCNKMKGC = new List<MLHMJKAIMIH>(8);

	private int MOHLNCNMAKL = -1;

	private Animator EOBHELMIIEL;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController KNKONMPKMMF;

	private Text EKOCHEABBPK;

	private Image NKLPOIGLNND;

	private Button FCPBEOCEKAM;

	private RectTransform DLKGNKNFGEA;

	private ScrollListChild ELNIFPGLPPO;

	private Button HODGBGKGAPM;

	private RectTransform CFHHCJPAGIG;

	private Text BALPIFAECBK;

	private Text IOJBJAMMPDH;

	private ScrollListChild KFDOFOGLDPM;

	private Button ODMAPHHAGMC;

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		MOHLNCNMAKL = DCKDNGDMNNG;
		BLNADMDHGNK();
		DCKDNGDMNNG = -1;
	}

	private int MFAJLMNEHOL(uint IHCHOJFOAAJ)
	{
		if (EDHAMJHELMD.IMEHFOJFKKB.LBKHCNFCODG.Contains(IHCHOJFOAAJ))
		{
			if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(IHCHOJFOAAJ).IGAHIEELFOG > 0)
			{
				return 1;
			}
			return 0;
		}
		return -1;
	}

	private void GEKNINMCIBF(LoopGridViewItem HPPBJHDCLJE)
	{
		PKNMFHIDPKJ iMBDBDFDNLH = new PKNMFHIDPKJ(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void PMFPKGHKKNI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MLENGMIAAJN(int JFDBEBMJNEE)
	{
		if (MOHLNCNMAKL != JFDBEBMJNEE)
		{
			MOHLNCNMAKL = JFDBEBMJNEE;
			EOBHELMIIEL.SetTrigger("Switch");
			BLNADMDHGNK();
		}
	}

	private void FNJDCIIHDIL(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is PKNMFHIDPKJ pKNMFHIDPKJ)
		{
			Sprite hJANMMINPGN = null;
			KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MNFHCNKMKGC.get_Item(JFDBEBMJNEE).CGEJJBBMAJA);
			if (dataById != null)
			{
				hJANMMINPGN = APCFNMEIDEM.HNDNEMKGFFC(dataById.GECJANICDID, dataById.OMBMBNHHFID());
			}
			pKNMFHIDPKJ.PKBKGFGNFBL(JFDBEBMJNEE, hJANMMINPGN, MLENGMIAAJN);
			MLHMJKAIMIH mLHMJKAIMIH = MNFHCNKMKGC.get_Item(JFDBEBMJNEE);
			pKNMFHIDPKJ.OOBMAFNFHCM(MFAJLMNEHOL(mLHMJKAIMIH.IHCHOJFOAAJ));
			pKNMFHIDPKJ.LDIGECBNBIM(JFDBEBMJNEE == MOHLNCNMAKL);
		}
	}

	private void ENPKOPIOJPC()
	{
		LJAOKMABFOB.KBCPMPBDCJP(MNFHCNKMKGC.get_Item(MOHLNCNMAKL).BJHIGAPDGBP, (int CLPIBAHMDDP) =>
		{
			EOBHELMIIEL.SetTrigger("UnLock");
			BLNADMDHGNK();
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, PMFPKGHKKNI);
		KNKONMPKMMF.FNDPOPNPFMI = GEKNINMCIBF;
		KNKONMPKMMF.PLPAJEHLGFB = FNJDCIIHDIL;
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		FCPBEOCEKAM.onClick.AddListener(MLJOOKEGAOD);
		HODGBGKGAPM.onClick.AddListener(ENPKOPIOJPC);
		ODMAPHHAGMC.onClick.AddListener(FACEKGCKGEN);
		List<uint> PLDNADKNAIA = null;
		EDHAMJHELMD.IMEHFOJFKKB.KCBEOPNLMND(ref PLDNADKNAIA);
		for (int i = 0; i < PLDNADKNAIA.Count; i++)
		{
			MNFHCNKMKGC.Add(LKPKEOCIFAI.GKAMLPIDIHB.GetDataById(PLDNADKNAIA.get_Item(i)));
		}
		MLENGMIAAJN(MBDLBMBFGPO());
	}

	private void BLNADMDHGNK()
	{
		KNKONMPKMMF.NDHGHLJMJKB = MNFHCNKMKGC.Count;
		KNKONMPKMMF.OOBMAFNFHCM();
		KNKONMPKMMF.gameObject.SetActive(MNFHCNKMKGC.Count > 1);
		MLHMJKAIMIH mLHMJKAIMIH = MNFHCNKMKGC.get_Item(MOHLNCNMAKL);
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(mLHMJKAIMIH.CGEJJBBMAJA);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("找不到敌人配置{0}", mLHMJKAIMIH.CGEJJBBMAJA);
		}
		else
		{
			EKOCHEABBPK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		NKLPOIGLNND.sprite = APCFNMEIDEM.DJPIJMGCPPB(mLHMJKAIMIH.FLKBDCINFPM);
		if (EDHAMJHELMD.IMEHFOJFKKB.LBKHCNFCODG.Contains(mLHMJKAIMIH.IHCHOJFOAAJ))
		{
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			HODGBGKGAPM.gameObject.SetActive(value: false);
			CFHHCJPAGIG.gameObject.SetActive(value: true);
			ODMAPHHAGMC.gameObject.SetActive(value: true);
			HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(mLHMJKAIMIH.BJHIGAPDGBP);
			BALPIFAECBK.text = dataById2.NBJGJHLOPNJ.EFBNCCHMFCE;
			IOJBJAMMPDH.text = dataById2.JAHKKHCNIIK.EFBNCCHMFCE;
			KFDOFOGLDPM.PNIJEOPHBEE();
			{
				foreach (KeyValuePair<uint, uint> item in dataById2.DFIPPKOLGFJ)
				{
					MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KFDOFOGLDPM.JBJILGPFMHJ());
					mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
					mJHJCPICCOD.FJMNGEOGJKF(MFAJLMNEHOL(mLHMJKAIMIH.IHCHOJFOAAJ) == 1);
				}
				return;
			}
		}
		DLKGNKNFGEA.gameObject.SetActive(value: true);
		HODGBGKGAPM.gameObject.SetActive(value: true);
		CFHHCJPAGIG.gameObject.SetActive(value: false);
		ODMAPHHAGMC.gameObject.SetActive(value: false);
		ELNIFPGLPPO.PNIJEOPHBEE();
		foreach (uint item2 in mLHMJKAIMIH.CGBHNCDFFND)
		{
			new GMKEFPDCHEG(ELNIFPGLPPO.JBJILGPFMHJ()).PKBKGFGNFBL(item2);
		}
	}

	private void FACEKGCKGEN()
	{
		if (MOHLNCNMAKL < 0 || MOHLNCNMAKL >= MNFHCNKMKGC.Count)
		{
			return;
		}
		MLHMJKAIMIH mLHMJKAIMIH = MNFHCNKMKGC.get_Item(MOHLNCNMAKL);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(mLHMJKAIMIH.BJHIGAPDGBP);
		if (dataById != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.IHCHOJFOAAJ);
			if (oJKLJBHFLLF != null)
			{
				DCKDNGDMNNG = MOHLNCNMAKL;
				Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(dataById, oJKLJBHFLLF, 0u);
			}
		}
	}

	private int MBDLBMBFGPO()
	{
		List<HJCGDEIEFHD> list = new List<HJCGDEIEFHD>(MNFHCNKMKGC.Count);
		for (int i = 0; i < MNFHCNKMKGC.Count; i++)
		{
			MLHMJKAIMIH mLHMJKAIMIH = MNFHCNKMKGC.get_Item(i);
			HJCGDEIEFHD hJCGDEIEFHD = new HJCGDEIEFHD();
			hJCGDEIEFHD.JGHOMMNALCB = i;
			hJCGDEIEFHD.BJHIGAPDGBP = mLHMJKAIMIH.IHCHOJFOAAJ;
			hJCGDEIEFHD.PCPFALMGEFF = EDHAMJHELMD.IMEHFOJFKKB.LBKHCNFCODG.Contains(mLHMJKAIMIH.IHCHOJFOAAJ);
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(mLHMJKAIMIH.IHCHOJFOAAJ);
			if (oJKLJBHFLLF != null)
			{
				hJCGDEIEFHD.OCMKMMFMIAG = oJKLJBHFLLF.IGAHIEELFOG > 0;
			}
			list.Add(hJCGDEIEFHD);
		}
		list.Sort((HJCGDEIEFHD a, HJCGDEIEFHD b) =>
		{
			int num = a.GMMDDKGEFAI().CompareTo(b.GMMDDKGEFAI());
			return (num == 0) ? a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP) : num;
		});
		return list.get_Item(0).JGHOMMNALCB;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MOHLNCNMAKL = -1;
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		FCPBEOCEKAM.onClick.RemoveListener(MLJOOKEGAOD);
		HODGBGKGAPM.onClick.RemoveListener(ENPKOPIOJPC);
		ODMAPHHAGMC.onClick.RemoveListener(FACEKGCKGEN);
	}

	public PPJOBHMDJFL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	[CompilerGenerated]
	private void KDJAHLAHOGK(int CLPIBAHMDDP)
	{
		EOBHELMIIEL.SetTrigger("UnLock");
		BLNADMDHGNK();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
		component.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		component.DEEGNNPPAOH<SuperGridScrollerController>("mList_Stage", out KNKONMPKMMF);
		component.DEEGNNPPAOH<Text>("mText_BossName", out EKOCHEABBPK);
		component.DEEGNNPPAOH<Image>("mImg_Boss", out NKLPOIGLNND);
		component.DEEGNNPPAOH<Button>("mBtn_BossDetail", out FCPBEOCEKAM);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Lock", out DLKGNKNFGEA);
		component.DEEGNNPPAOH<ScrollListChild>("mList_Item", out ELNIFPGLPPO);
		component.DEEGNNPPAOH<Button>("mBtn_Unlock", out HODGBGKGAPM);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Detail", out CFHHCJPAGIG);
		component.DEEGNNPPAOH<Text>("mText_Des", out BALPIFAECBK);
		component.DEEGNNPPAOH<Text>("mText_Target", out IOJBJAMMPDH);
		component.DEEGNNPPAOH<ScrollListChild>("mList_Reward", out KFDOFOGLDPM);
		component.DEEGNNPPAOH<Button>("mBtn_Challenge", out ODMAPHHAGMC);
	}

	private void MLJOOKEGAOD()
	{
		MLHMJKAIMIH mLHMJKAIMIH = MNFHCNKMKGC.get_Item(MOHLNCNMAKL);
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(mLHMJKAIMIH.CGEJJBBMAJA);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(mLHMJKAIMIH.IHCHOJFOAAJ);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("找不到敌人配置{0}", mLHMJKAIMIH.CGEJJBBMAJA);
		}
		else
		{
			Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE((int)dataById.IHCHOJFOAAJ, (int)(dataById2.BDJMJJMOJBK + dataById.DNODFMAFGGN), (int)mLHMJKAIMIH.IHCHOJFOAAJ);
		}
	}
}
