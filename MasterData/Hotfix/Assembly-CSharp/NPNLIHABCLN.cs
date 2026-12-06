using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPNLIHABCLN
{
	public enum BJABGHJEANN
	{
		Unlocked = 1,
		NoLevel,
		NoFront
	}

	private PKOEILPGBFO BADCBGPKNCM;

	private uint EGIHFEHDCOB;

	private uint DCNCKLOKFJM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text POLLHGLNHMB;

	private Text DCLHIBHKHKB;

	private Text PKFKHBDEMNG;

	private Image ILBBGOPIFED;

	private Image FOBCCEGPHCE;

	private Image BBJOAMIEKIA;

	private Animator KNLOEPNJDIK;

	private GFButton FFMKONOGMHJ;

	private Transform FOCFJHAFIMD;

	private Transform BIADDINIJDP;

	private Transform GAJNMMIBOMI;

	private Transform GKDDENBLEGI;

	private Transform MBMCIEDOFJP;

	private RectTransform HCCCMKBBEIF;

	private void HCJCOIILOKM(GameObject PJIBLJBPEAO)
	{
		if (DCNCKLOKFJM == 1)
		{
			new List<uint> { 1u, BADCBGPKNCM.BJHIGAPDGBP };
			return;
		}
		string text = "";
		uint num = BADCBGPKNCM.GMBJDMJJJJM;
		if (Singleton<AccountNetCmdHandler>.Instance.GetLevel() < num)
		{
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240066), num);
		}
		uint iLPFBONJBCK = BADCBGPKNCM.BJHIGAPDGBP;
		string text2 = BDGCIJJEKDL(iLPFBONJBCK);
		if (text2 != "")
		{
			text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240087), text2);
			if (text != "")
			{
				text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240121), text, text2);
			}
		}
		if (text != "" && text2 != "")
		{
			PDOCNHDPILG.DLPJCGHFIBL(text2);
		}
		else if (text != "")
		{
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240133), text);
			PDOCNHDPILG.DLPJCGHFIBL(text);
		}
		else if (text2 != "")
		{
			text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240133), text2);
			PDOCNHDPILG.DLPJCGHFIBL(text2);
		}
	}

	public void PKBKGFGNFBL(OBAOPKEAMPE.COBFBEOPAIE AKEICIGPJBE)
	{
		if (AKEICIGPJBE == null)
		{
			return;
		}
		uint jGJAGAHODOA = AKEICIGPJBE.JGJAGAHODOA;
		EGIHFEHDCOB = AKEICIGPJBE.KGJBIMFJJDJ;
		BADCBGPKNCM = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(jGJAGAHODOA);
		if (BADCBGPKNCM == null)
		{
			return;
		}
		int num = Singleton<MHKKEJFMAOI>.Instance.EPOCJFJOHIB(jGJAGAHODOA);
		int num2 = Singleton<MHKKEJFMAOI>.Instance.IKMDHLJFNCA(jGJAGAHODOA);
		DCNCKLOKFJM = Singleton<PLNBFFABBEE>.Instance.JFDJPDIBFBN(jGJAGAHODOA);
		bool flag = Singleton<PLNBFFABBEE>.Instance.JIOPJLCHHJH(jGJAGAHODOA) && num == num2;
		switch (DCNCKLOKFJM)
		{
		case 1u:
			if (flag)
			{
				KNLOEPNJDIK.SetInteger("State", 2);
			}
			else
			{
				KNLOEPNJDIK.SetInteger("State", 1);
			}
			break;
		case 2u:
			KNLOEPNJDIK.SetInteger("State", 0);
			break;
		case 3u:
			KNLOEPNJDIK.SetInteger("State", 0);
			break;
		}
		bool flag2 = DCNCKLOKFJM != 1;
		FOCFJHAFIMD.KJKHOEOBEPE(!flag2);
		BIADDINIJDP.KJKHOEOBEPE(flag2);
		GAJNMMIBOMI.KJKHOEOBEPE(!flag2);
		ALECGJNLLNK.text = BADCBGPKNCM.JACEPGBKFBJ;
		LEJOHEONDAO dataById = LKPKEOCIFAI.BNCKCHAJAIC.GetDataById(BADCBGPKNCM.NHGJFHDBOKM);
		if (dataById != null)
		{
			POLLHGLNHMB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		DCLHIBHKHKB.text = BADCBGPKNCM.PNFAMLODCCC.EFBNCCHMFCE;
		PKFKHBDEMNG.text = $"{num2}/{num}";
		PKFKHBDEMNG.color = ((num2 == num) ? OGHFECDKBND.PFFBANLKLAO : OGHFECDKBND.IMGCEMFKKDC);
		ILBBGOPIFED.sprite = APCFNMEIDEM.IJHBKIHEMAO(dataById.HJANMMINPGN);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.HDECKLAFBOP(BADCBGPKNCM.CDNGFBGCNJH);
		FOBCCEGPHCE.color = (flag2 ? OGHFECDKBND.AJGLLNPBLFN : OGHFECDKBND.BKKDNGCJFNA);
		BBJOAMIEKIA.color = (flag2 ? OGHFECDKBND.AJGLLNPBLFN : OGHFECDKBND.BKKDNGCJFNA);
		ALECGJNLLNK.color = (flag2 ? OGHFECDKBND.AJGLLNPBLFN : OGHFECDKBND.BKKDNGCJFNA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		BBJOAMIEKIA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic_1");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_GrpLock");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_GrpReward");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_GrpType");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_Complete");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_Normal");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ILBBGOPIFED = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconType");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public NPNLIHABCLN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = HCJCOIILOKM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	public string BDGCIJJEKDL(uint ILPFBONJBCK)
	{
		string text = "";
		PKOEILPGBFO dataById = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(ILPFBONJBCK);
		for (int i = 0; i < dataById.EPLGFLLACCI.Count; i++)
		{
			if (!Singleton<PLNBFFABBEE>.Instance.JIOPJLCHHJH(dataById.AMGOCKEDBDE[i]))
			{
				text += LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(dataById.EPLGFLLACCI[i]).PNFAMLODCCC.EFBNCCHMFCE;
			}
		}
		return text;
	}
}
