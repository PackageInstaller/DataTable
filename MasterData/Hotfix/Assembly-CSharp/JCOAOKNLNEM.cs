using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class JCOAOKNLNEM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text HEKKHOILICA;

	private Text FLJIMDLIJEN;

	private GFButton LNBCPIMEHFM;

	private GFButton KPPPHEIFOFH;

	private GFButton AFAIJIMOKJK;

	private Transform EPBDIDEAHAO;

	private ScrollListChild LNBCJKEIFPK;

	private Transform EHKDOEEHDAP;

	private Transform IAJNKFMIKND;

	private Transform IHIDGIAKIMM;

	private Image EKCOENKKJKK;

	private Image ANJALPFGMPN;

	private Image HNNPFLLIGCK;

	public HIKKOEMJAHO HADBBEHEKPF;

	public Dictionary<uint, COIDLJDMAJC> ILMHDBGPJIN;

	public List<MNEGIFCKOFN> PLOKPIGKAOH;

	private COIDLJDMAJC LCPJOILOBKI;

	private List<List<int>> HIHEBIDDNAP;

	private List<Image> OELHMDJDMAM;

	private List<Transform> HJMJAFJKLDO;

	private List<List<Image>> PKMMFGFIDJC;

	private List<JELENDCGHKO> EMFGKDDKKAA;

	private JELENDCGHKO OPDNMIEGHNP;

	private JELENDCGHKO AJAOFHJKKHL;

	private void IABFCGFMNAE()
	{
		_ = SingleTon<PlayerComponents>.IMEHFOJFKKB;
		COIDLJDMAJC cOIDLJDMAJC = null;
		int num = Mathf.Min(ILMHDBGPJIN.Count, 5);
		for (int i = 0; i < num; i++)
		{
			int iHCHOJFOAAJ = HADBBEHEKPF.IEEPAENKGOJ(0, NLICIHAFMDA: true).IHCHOJFOAAJ;
			COIDLJDMAJC dataById = LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(iHCHOJFOAAJ);
			if (cOIDLJDMAJC == null)
			{
				cOIDLJDMAJC = dataById;
			}
			JELENDCGHKO jELENDCGHKO = new JELENDCGHKO(LNBCJKEIFPK.childItem, LNBCJKEIFPK.transform);
			jELENDCGHKO.PKBKGFGNFBL(dataById, FJIBCINGEMN);
			EMFGKDDKKAA.Add(jELENDCGHKO);
		}
		FJIBCINGEMN(cOIDLJDMAJC, EMFGKDDKKAA.get_Item(0));
	}

	protected void KJFGJDCLECJ()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HEKKHOILICA = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		FLJIMDLIJEN = componentInChildren.GMBACJEEACH<Text>("mText_Description");
		LNBCPIMEHFM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Close");
		KPPPHEIFOFH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_GrpClose");
		AFAIJIMOKJK = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnConfirm");
		EPBDIDEAHAO = componentInChildren.GMBACJEEACH<Transform>("mObj_GrpBg");
		LNBCJKEIFPK = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuffList");
		EHKDOEEHDAP = componentInChildren.GMBACJEEACH<Transform>("mTrans_Buff1");
		IAJNKFMIKND = componentInChildren.GMBACJEEACH<Transform>("mTrans_Buff2");
		IHIDGIAKIMM = componentInChildren.GMBACJEEACH<Transform>("mTrans_Buff3");
		EKCOENKKJKK = componentInChildren.GMBACJEEACH<Image>("mImage_Buff1");
		ANJALPFGMPN = componentInChildren.GMBACJEEACH<Image>("mImage_Buff2");
		HNNPFLLIGCK = componentInChildren.GMBACJEEACH<Image>("mImage_Buff3");
		HJMJAFJKLDO.Add(EHKDOEEHDAP);
		HJMJAFJKLDO.Add(IAJNKFMIKND);
		HJMJAFJKLDO.Add(IHIDGIAKIMM);
		OELHMDJDMAM.Add(EKCOENKKJKK);
		OELHMDJDMAM.Add(ANJALPFGMPN);
		OELHMDJDMAM.Add(HNNPFLLIGCK);
		EKCOENKKJKK.gameObject.SetActive(value: false);
		ANJALPFGMPN.gameObject.SetActive(value: false);
		HNNPFLLIGCK.gameObject.SetActive(value: false);
	}

	public void OFGHFBPKFGB()
	{
		if (ILMHDBGPJIN.Count >= 5)
		{
			return;
		}
		for (int i = ILMHDBGPJIN.Count; i < 5; i++)
		{
			for (int j = 0; j < SingleTon<GameController>.IMEHFOJFKKB.easySkills.Count; j++)
			{
				if (!ILMHDBGPJIN.ContainsKey(SingleTon<GameController>.IMEHFOJFKKB.easySkills.get_Item(j).IHCHOJFOAAJ))
				{
					ILMHDBGPJIN.Add(SingleTon<GameController>.IMEHFOJFKKB.easySkills.get_Item(j).IHCHOJFOAAJ, SingleTon<GameController>.IMEHFOJFKKB.easySkills.get_Item(j));
					break;
				}
			}
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(AFAIJIMOKJK).onClick = KLGLDCMIGNL;
	}

	private void KLGLDCMIGNL(GameObject BPNAMLNEDMJ)
	{
		SingleTon<PlayerComponents>.IMEHFOJFKKB.KLGLDCMIGNL(GameController.FFADEBMDBPB(LCPJOILOBKI));
		CMAONLDAJPH();
		ILMHDBGPJIN.Remove(LCPJOILOBKI.IHCHOJFOAAJ);
		HCBLILHEJLF((int)LCPJOILOBKI.IHCHOJFOAAJ);
		Singleton<IAEHKHOJJGL>.Instance.IADBBMPHDHP = OGFIOFDELNG.Running;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIShootBuffSelDialog);
	}

	public static void HCBLILHEJLF(int IHCHOJFOAAJ)
	{
		int num = 0;
		int num2 = 0;
		if (IHCHOJFOAAJ <= 20)
		{
			num = IHCHOJFOAAJ * 100 + 1;
			num2 = IHCHOJFOAAJ * 100 + 9;
		}
		else
		{
			if (IHCHOJFOAAJ > 2009)
			{
				return;
			}
			num = (IHCHOJFOAAJ + 9) / 10 * 10 + 1;
			num2 = num + 9;
		}
		for (int i = num; i <= num2; i++)
		{
			if (!SingleTon<GameController>.IMEHFOJFKKB.lockedSkills.ContainsKey((uint)i) && SingleTon<GameController>.IMEHFOJFKKB.normalSkills.ContainsKey((uint)i))
			{
				SingleTon<GameController>.IMEHFOJFKKB.lockedSkills.Add((uint)i, SingleTon<GameController>.IMEHFOJFKKB.normalSkills.get_Item((uint)i));
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		HADBBEHEKPF = new HIKKOEMJAHO();
		HIHEBIDDNAP = new List<List<int>>();
		HJMJAFJKLDO = new List<Transform>();
		OELHMDJDMAM = new List<Image>();
		PKMMFGFIDJC = new List<List<Image>>();
		EMFGKDDKKAA = new List<JELENDCGHKO>();
		KJFGJDCLECJ();
		for (int i = 0; i < 3; i++)
		{
			HIHEBIDDNAP.Add(new List<int>());
			PKMMFGFIDJC.Add(new List<Image>());
		}
		PLOKPIGKAOH = new List<MNEGIFCKOFN>();
		NBDDDOJAKNF();
		OFGHFBPKFGB();
		foreach (COIDLJDMAJC value in ILMHDBGPJIN.Values)
		{
			PLOKPIGKAOH.Add(new MNEGIFCKOFN((int)value.IHCHOJFOAAJ, 0, 1));
		}
		HADBBEHEKPF.JCNEEBALDEF(0, PLOKPIGKAOH);
		CIBHKKGJLFC();
		EAIELJDFLDI();
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Pause);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<IAEHKHOJJGL>.Instance.HIKOFGJBMLK = false;
		if (OPDNMIEGHNP != null)
		{
			OPDNMIEGHNP.NIALENCKBPJ.interactable = true;
		}
		if (AJAOFHJKKHL != null)
		{
			AJAOFHJKKHL.NIALENCKBPJ.interactable = true;
		}
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Running);
		for (int i = 0; i < PKMMFGFIDJC.Count; i++)
		{
			for (int j = 0; j < PKMMFGFIDJC.get_Item(i).Count; j++)
			{
				Object.Destroy(PKMMFGFIDJC.get_Item(i).get_Item(j).gameObject);
			}
		}
		for (int k = 0; k < EMFGKDDKKAA.Count; k++)
		{
			EMFGKDDKKAA.get_Item(k).MHEEICBDOEE();
		}
		EMFGKDDKKAA.Clear();
		PKMMFGFIDJC.Clear();
	}

	public void CIBHKKGJLFC()
	{
		KPPPHEIFOFH.gameObject.SetActive(value: false);
		IABFCGFMNAE();
	}

	private void FJIBCINGEMN(COIDLJDMAJC LCPJOILOBKI, JELENDCGHKO LCBIKJLIHFI)
	{
		this.LCPJOILOBKI = LCPJOILOBKI;
		for (int i = 0; i < 3; i++)
		{
			HIHEBIDDNAP.get_Item(i).Clear();
		}
		if ((int)LCPJOILOBKI.IHCHOJFOAAJ < 20)
		{
			JMPBLLDDPIK((int)LCPJOILOBKI.IHCHOJFOAAJ, HIHEBIDDNAP);
		}
		else
		{
			JMPBLLDDPIK((int)LCPJOILOBKI.IHCHOJFOAAJ / 100, HIHEBIDDNAP);
		}
		for (int j = 0; j < HJMJAFJKLDO.Count; j++)
		{
			List<int> list = HIHEBIDDNAP.get_Item(j);
			HJMJAFJKLDO.get_Item(j).KJKHOEOBEPE(list.Count > 0);
			for (int k = 0; k < list.Count; k++)
			{
				Image image = null;
				if (k >= PKMMFGFIDJC.get_Item(j).Count)
				{
					image = Object.Instantiate(OELHMDJDMAM.get_Item(j), HJMJAFJKLDO.get_Item(j));
					PKMMFGFIDJC.get_Item(j).Add(image);
				}
				else
				{
					image = PKMMFGFIDJC.get_Item(j).get_Item(k);
				}
				COIDLJDMAJC dataById = LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(list.get_Item(k));
				image.gameObject.SetActive(value: true);
				image.sprite = APCFNMEIDEM.EGIALEOFLPD(dataById.AJCPDFKMMIH);
				image.transform.Find("Trans_ImgSel").KJKHOEOBEPE(LCPJOILOBKI.IHCHOJFOAAJ == dataById.IHCHOJFOAAJ);
			}
			if (list.Count < PKMMFGFIDJC.get_Item(j).Count)
			{
				for (int l = list.Count; l < PKMMFGFIDJC.get_Item(j).Count; l++)
				{
					PKMMFGFIDJC.get_Item(j).get_Item(l).gameObject.SetActive(value: false);
				}
			}
		}
		HEKKHOILICA.text = LCPJOILOBKI.EDNDKJEHOFC.EFBNCCHMFCE;
		FLJIMDLIJEN.text = LCPJOILOBKI.BFMLOLHOLPC.EFBNCCHMFCE;
		if (AJAOFHJKKHL != null)
		{
			OPDNMIEGHNP = AJAOFHJKKHL;
			OPDNMIEGHNP.NIALENCKBPJ.interactable = true;
		}
		AJAOFHJKKHL = LCBIKJLIHFI;
		AJAOFHJKKHL.NIALENCKBPJ.interactable = false;
	}

	private void CMAONLDAJPH()
	{
		if (HIHEBIDDNAP.get_Item(0).Contains((int)LCPJOILOBKI.BJHIGAPDGBP))
		{
			Singleton<IAEHKHOJJGL>.Instance.CKNHLMJMCCO.Add(LCPJOILOBKI.IHCHOJFOAAJ);
		}
		else if (HIHEBIDDNAP.get_Item(1).Contains((int)LCPJOILOBKI.BJHIGAPDGBP))
		{
			Singleton<IAEHKHOJJGL>.Instance.HHOKFNBAFLP.Add(LCPJOILOBKI.IHCHOJFOAAJ);
		}
		else
		{
			Singleton<IAEHKHOJJGL>.Instance.FHJHMMMKMJL.Add(LCPJOILOBKI.IHCHOJFOAAJ);
		}
	}

	public JECAKIAOABP COHJAFEAPHF(JECAKIAOABP PAICNDDONKG)
	{
		return new JECAKIAOABP
		{
			IHCHOJFOAAJ = PAICNDDONKG.IHCHOJFOAAJ,
			EDNDKJEHOFC = PAICNDDONKG.EDNDKJEHOFC,
			BFMLOLHOLPC = PAICNDDONKG.BFMLOLHOLPC,
			AJCPDFKMMIH = PAICNDDONKG.AJCPDFKMMIH,
			FDDGAPMEOLE = PAICNDDONKG.FDDGAPMEOLE,
			CAPPBKDANJN = PAICNDDONKG.CAPPBKDANJN,
			FMDKECGDKIN = PAICNDDONKG.FMDKECGDKIN,
			FBEBBFNHCGB = PAICNDDONKG.FBEBBFNHCGB,
			NDKCMFPBCPF = PAICNDDONKG.NDKCMFPBCPF,
			ADIGPBOOPGC = PAICNDDONKG.ADIGPBOOPGC,
			MNJFEGCIAFF = PAICNDDONKG.MNJFEGCIAFF,
			FDCJPKBFBHC = PAICNDDONKG.FDCJPKBFBHC,
			HIKEFEFCJAK = PAICNDDONKG.HIKEFEFCJAK,
			JKJFFNKCNIF = PAICNDDONKG.JKJFFNKCNIF,
			DJBFJOBJEHN = PAICNDDONKG.DJBFJOBJEHN,
			EDNHLIPEAFN = PAICNDDONKG.EDNHLIPEAFN,
			OAGHCNJHBFJ = PAICNDDONKG.OAGHCNJHBFJ,
			OICPBBBMPPH = PAICNDDONKG.OICPBBBMPPH,
			CAGJLCGHNGI = PAICNDDONKG.CAGJLCGHNGI,
			MICLJJNHJEA = PAICNDDONKG.MICLJJNHJEA,
			AKCLENMNPLF = PAICNDDONKG.AKCLENMNPLF,
			GJBDLEFPHEN = PAICNDDONKG.GJBDLEFPHEN,
			FBGGANHPOHP = PAICNDDONKG.FBGGANHPOHP,
			HBGKNBBBFOG = PAICNDDONKG.HBGKNBBBFOG,
			MBKACHKKNCE = PAICNDDONKG.MBKACHKKNCE,
			OLICLNJBGCI = PAICNDDONKG.OLICLNJBGCI
		};
	}

	public void NBDDDOJAKNF()
	{
		ILMHDBGPJIN = new Dictionary<uint, COIDLJDMAJC>();
		foreach (KeyValuePair<uint, COIDLJDMAJC> lockedSkill in SingleTon<GameController>.IMEHFOJFKKB.lockedSkills)
		{
			bool flag = true;
			foreach (JECAKIAOABP skill in SingleTon<PlayerComponents>.IMEHFOJFKKB.skills)
			{
				if (skill.EDNDKJEHOFC == JPKBLHJDOAI.MEKONCAOKFG(lockedSkill.Value.EDNDKJEHOFC))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				ILMHDBGPJIN.Add(lockedSkill.Key, lockedSkill.Value);
			}
		}
	}

	public JCOAOKNLNEM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181862972870792E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	public void JMPBLLDDPIK(int IHCHOJFOAAJ, List<List<int>> HIHEBIDDNAP)
	{
		int num = 0;
		int num2 = 0;
		if (!SingleTon<GameController>.IMEHFOJFKKB.normalSkills.ContainsKey((uint)IHCHOJFOAAJ))
		{
			return;
		}
		if (IHCHOJFOAAJ <= 20)
		{
			if (!HIHEBIDDNAP.get_Item(0).Contains(IHCHOJFOAAJ))
			{
				HIHEBIDDNAP.get_Item(0).Add(IHCHOJFOAAJ);
			}
			num = IHCHOJFOAAJ * 100 + 1;
			num2 = IHCHOJFOAAJ * 100 + 9;
			for (int i = num; i <= num2; i++)
			{
				JMPBLLDDPIK(i, HIHEBIDDNAP);
			}
		}
		else
		{
			if (IHCHOJFOAAJ > 2009)
			{
				return;
			}
			num = IHCHOJFOAAJ / 100 * 100 + 1;
			num2 = IHCHOJFOAAJ / 100 * 100 + 9;
			if (IHCHOJFOAAJ >= num && IHCHOJFOAAJ <= num2)
			{
				if (!HIHEBIDDNAP.get_Item(1).Contains(IHCHOJFOAAJ))
				{
					HIHEBIDDNAP.get_Item(1).Add(IHCHOJFOAAJ);
				}
				num = (IHCHOJFOAAJ + 9) / 10 * 10 + 1;
				num2 = num + 9;
				for (int j = num; j <= num2; j++)
				{
					JMPBLLDDPIK(j, HIHEBIDDNAP);
				}
			}
			else if (!HIHEBIDDNAP.get_Item(2).Contains(IHCHOJFOAAJ))
			{
				HIHEBIDDNAP.get_Item(2).Add(IHCHOJFOAAJ);
			}
		}
	}
}
