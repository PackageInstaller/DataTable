using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FOPNPDBHECP
{
	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP ICLIGIFHMGJ = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.SimCafeWarmUp;

	private OABCBKACBDC MCMDNLEBKCB = OABCBKACBDC.ActivitySimTask;

	private uint DJNFMGONDPM;

	private uint HNPMAKOFEGO;

	private bool NPCCOGOGFAB;

	private KJCHAEBHHIM DKDKJPCNGFB;

	private List<MJHJCPICCOD> MKEOLDGOINF = new List<MJHJCPICCOD>();

	private List<LANLKNFDMKP> HMJEBGCBKHD = new List<LANLKNFDMKP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private Text AMFPGGLMNAH;

	private Button GLPJIOOPPGJ;

	private Button NMLEDDFACCG;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private Animator KNLOEPNJDIK;

	private ScrollListChild ANLEAFFGLFJ;

	private Image DHAIJNHGOKM;

	private Image FIEILNIJNOI;

	private Animation PMMEILIBOMP;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KPEBPJJLHLN(GameObject BPHHALPPCME)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(ICLIGIFHMGJ, DKDKJPCNGFB.IHCHOJFOAAJ, (int CLPIBAHMDDP) =>
		{
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			Singleton<MessageSystemEx>.Instance.SendMessage(CFPODFFLANF.RefreshRedPoint, null, DJNFMGONDPM);
		});
	}

	[CompilerGenerated]
	private void OMDCBEFFOKL(int CLPIBAHMDDP)
	{
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		Singleton<MessageSystemEx>.Instance.SendMessage(CFPODFFLANF.RefreshRedPoint, null, DJNFMGONDPM);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint ALGICAGLJKD, uint DLAPGBMEGJK, bool LJAOCIKPPBI)
	{
		DJNFMGONDPM = ALGICAGLJKD;
		HNPMAKOFEGO = DLAPGBMEGJK;
		NPCCOGOGFAB = false;
		DKDKJPCNGFB = null;
		OOBMAFNFHCM(LJAOCIKPPBI);
	}

	private void OOBMAFNFHCM(bool LJAOCIKPPBI)
	{
		HMJEBGCBKHD = Singleton<MGAKAMGODCN>.Instance.BHPBJNFAEHL(DJNFMGONDPM);
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		if (dataById != null)
		{
			DHAIJNHGOKM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/ActivityTheme_B/" + dataById.LCFMEAJMBMB + "/Quest/Img_ActivityThemeBQuest_ItemBottom");
		}
		Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(FIEILNIJNOI, HMJEBGCBKHD, 25);
		KGHADNCIGCP dataById2 = LKPKEOCIFAI.PILENPPHOFH.GetDataById(HNPMAKOFEGO);
		DKDKJPCNGFB = LKPKEOCIFAI.CMGNFFNOOJK.GetDataById(HNPMAKOFEGO);
		if (dataById2 == null)
		{
			return;
		}
		DCLHIBHKHKB.text = DKDKJPCNGFB.LOFOELMBDBM.EFBNCCHMFCE;
		Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(DCLHIBHKHKB, HMJEBGCBKHD, 22);
		JLANDIPLNBF.text = DKDKJPCNGFB.BFMLOLHOLPC.EFBNCCHMFCE;
		Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(JLANDIPLNBF, HMJEBGCBKHD, 23);
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(ICLIGIFHMGJ, DKDKJPCNGFB.IHCHOJFOAAJ);
		uint num2 = DKDKJPCNGFB.HBKAGACFDJP;
		uint num3 = Math.Min(num2, num);
		AMFPGGLMNAH.text = $"{num3}/{num2}";
		Singleton<MGAKAMGODCN>.Instance.EDBKGGKDFAC(AMFPGGLMNAH, HMJEBGCBKHD, 24);
		if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA((uint)ICLIGIFHMGJ, HNPMAKOFEGO) == 2)
		{
			NMLEDDFACCG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			GLPJIOOPPGJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			BPANIINPJPH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			GMJGMENDLDL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			if (LJAOCIKPPBI)
			{
				PMMEILIBOMP.Play();
			}
		}
		else
		{
			bool flag = num >= num2;
			NPCCOGOGFAB = DKDKJPCNGFB.HDJGHIGNODI.Length > 0;
			NMLEDDFACCG.gameObject.KLCJCELOAKB(flag);
			GLPJIOOPPGJ.gameObject.KLCJCELOAKB(!flag && NPCCOGOGFAB);
			BPANIINPJPH.gameObject.KLCJCELOAKB(!flag && !NPCCOGOGFAB);
			GMJGMENDLDL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		foreach (MJHJCPICCOD item in MKEOLDGOINF)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int i = 0; i < DKDKJPCNGFB.EMPMEEGDDMO.Count; i++)
		{
			string[] array = DKDKJPCNGFB.EMPMEEGDDMO[i].Split(':');
			uint iHCHOJFOAAJ = uint.Parse(array[0]);
			int iNBEPFFJIJG = int.Parse(array[1]);
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i >= MKEOLDGOINF.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(ANLEAFFGLFJ.GHHMGPGKEBD());
				MKEOLDGOINF.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = MKEOLDGOINF.get_Item(i);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, iNBEPFFJIJG, 0L);
			mJHJCPICCOD.CKLMCBCEDHE(JMIBAFKJDJF: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ANLEAFFGLFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		FIEILNIJNOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLine");
		PMMEILIBOMP = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_Finished");
	}

	public FOPNPDBHECP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(GLPJIOOPPGJ).onClick = GFOPDAJFPBC;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = KPEBPJJLHLN;
		PMMEILIBOMP.playAutomatically = false;
	}

	private void GFOPDAJFPBC(GameObject BPHHALPPCME)
	{
		if (NPCCOGOGFAB && int.TryParse(DKDKJPCNGFB.HDJGHIGNODI, out var result))
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(result);
		}
	}
}
