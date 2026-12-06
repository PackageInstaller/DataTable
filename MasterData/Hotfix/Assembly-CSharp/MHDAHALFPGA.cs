using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHDAHALFPGA
{
	private LuaBindingNew CHGDHFKLIFB;

	private GameObject EHINKEJEODJ;

	private GameObject NCIOLBOIGAD;

	private Image EEOEEDBDJLG;

	private Transform KOGGHIAPPDN;

	private Image ELPMFHJEHPC;

	private CanvasGroup KPBFJPDCEGC;

	public MDMJDHJHNHF PINNDMLNHDM;

	public GCHJFNAHLGD DIGBKPFPCMB;

	public DJLDNAJPCDN FGLHDPHNHHJ;

	private readonly Animation FBEHAICMBKL;

	private readonly AnimationEvent FHJFNKPJOIK;

	private readonly ComBatElementItemView JHCEICKGPPH;

	private Action EMKDEDKGNML;

	private Image IDEGAMJHPGB;

	private Animator GLMEFMJIEEK;

	private int GJPBAFFLOPH;

	private readonly string HFLIGNBDHDM = "Img_Element_Stack_";

	private readonly string EHEMKDBCKOJ = "Tips2";

	private Transform OMDINLMBABO;

	public void LLLJADMLHMO(Action EKKHGACDHMG)
	{
		FBEHAICMBKL.Play("Ani_ComBatElementItem_Refresh");
		EMKDEDKGNML = EKKHGACDHMG;
	}

	public void PNBMFHKKNFO(bool GNCHFNJNEJA = true)
	{
		KOGGHIAPPDN.gameObject.SetActive(value: true);
		if (FGLHDPHNHHJ == null)
		{
			LAIIBPPIKOE();
		}
		FGLHDPHNHHJ?.PNBMFHKKNFO(GNCHFNJNEJA);
	}

	public bool ELMGNMOCCHH(OFGOLGMIBEG FFEPINLCAOM)
	{
		if (FFEPINLCAOM.BJHIGAPDGBP == 0)
		{
			return false;
		}
		if (PINNDMLNHDM != null && FFEPINLCAOM.DLGPCKOHPFI == AMEELOFALDJ.Element && PINNDMLNHDM.IHCHOJFOAAJ == FFEPINLCAOM.BJHIGAPDGBP)
		{
			return true;
		}
		if (DIGBKPFPCMB != null && FFEPINLCAOM.DLGPCKOHPFI == AMEELOFALDJ.Weapon && DIGBKPFPCMB.IHCHOJFOAAJ == FFEPINLCAOM.BJHIGAPDGBP)
		{
			return true;
		}
		return false;
	}

	public void AKAOCLMNGLG()
	{
		KOGGHIAPPDN.gameObject.SetActive(value: false);
		if (FGLHDPHNHHJ != null)
		{
			FGLHDPHNHHJ.AKAOCLMNGLG();
			Singleton<JKKJNAHBGNJ>.Instance.EMGPPKIIOCB(FGLHDPHNHHJ);
			FGLHDPHNHHJ = null;
		}
	}

	public void PKBKGFGNFBL(int NAMCNIHPEPF, AMEELOFALDJ OFIMOBLCFDL, PNJBKICKDLH JKJFFNKCNIF, int JJDBINEHHEK)
	{
		if (NAMCNIHPEPF == 0)
		{
			return;
		}
		string text = string.Empty;
		switch (OFIMOBLCFDL)
		{
		case AMEELOFALDJ.Element:
		{
			MDMJDHJHNHF mDMJDHJHNHF = (PINNDMLNHDM = LKPKEOCIFAI.GJCANLMIECC.GetDataById(NAMCNIHPEPF));
			if (mDMJDHJHNHF == null)
			{
				return;
			}
			text = mDMJDHJHNHF.GPCAEFFCAME;
			break;
		}
		case AMEELOFALDJ.Weapon:
		{
			GCHJFNAHLGD gCHJFNAHLGD = (DIGBKPFPCMB = LKPKEOCIFAI.CGCALBCGELM.GetDataById(NAMCNIHPEPF));
			if (gCHJFNAHLGD == null)
			{
				return;
			}
			text = gCHJFNAHLGD.GPCAEFFCAME;
			break;
		}
		}
		ELPMFHJEHPC.sprite = APCFNMEIDEM.NBGFBKGKBJN(text + "_Weakpoint");
		if (JKJFFNKCNIF == PNJBKICKDLH.Buff && EEOEEDBDJLG.sprite == null)
		{
			string dODKGCADFJN = "Assets/_UI/UIRes/Sprites/CombatMain/Img_CombatElement_Bg1.png";
			EEOEEDBDJLG.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
		}
		EEOEEDBDJLG.gameObject.SetActive(JKJFFNKCNIF == PNJBKICKDLH.Buff);
		GJPBAFFLOPH = JJDBINEHHEK;
		ABAGOKIGIEJ(GJPBAFFLOPH);
	}

	public bool MCMCLHEOHML(OFGOLGMIBEG FFEPINLCAOM)
	{
		if (FFEPINLCAOM.BJHIGAPDGBP == 0)
		{
			return false;
		}
		if (PINNDMLNHDM != null && FFEPINLCAOM.DLGPCKOHPFI == AMEELOFALDJ.Element)
		{
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(FFEPINLCAOM.BJHIGAPDGBP);
			if (dataById != null && dataById.FDANOHNFIGL.Count > 0)
			{
				foreach (uint item in dataById.FDANOHNFIGL)
				{
					if (PINNDMLNHDM.BJHIGAPDGBP == (int)item)
					{
						return true;
					}
				}
				return false;
			}
			return PINNDMLNHDM.IHCHOJFOAAJ == FFEPINLCAOM.BJHIGAPDGBP;
		}
		return false;
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		EHINKEJEODJ.gameObject.SetActive(JLDANEKNAAH);
	}

	public void LAJHNKLFLOA(bool HNJIBCAJCLP, int JJDBINEHHEK = 0)
	{
		if (HNJIBCAJCLP)
		{
			ABAGOKIGIEJ(JJDBINEHHEK);
			GLMEFMJIEEK.enabled = true;
			GLMEFMJIEEK.SetBool(EHEMKDBCKOJ, value: true);
		}
		else
		{
			ABAGOKIGIEJ(GJPBAFFLOPH);
			GLMEFMJIEEK.SetBool(EHEMKDBCKOJ, value: false);
		}
	}

	public void LAIIBPPIKOE()
	{
		FGLHDPHNHHJ = Singleton<JKKJNAHBGNJ>.Instance.CGOIPHCHAKI();
		FGLHDPHNHHJ.CDGBJPIFIIN(KOGGHIAPPDN);
		FGLHDPHNHHJ.GGMBBFPLMHH();
	}

	public void NMNKJHHBMCP()
	{
		EMKDEDKGNML?.Invoke();
	}

	public void EDJBNOJHAMJ(bool JIFBELEBMFM)
	{
		OMDINLMBABO.KJKHOEOBEPE(JIFBELEBMFM);
	}

	private void ABAGOKIGIEJ(int JJDBINEHHEK)
	{
		IDEGAMJHPGB.KJKHOEOBEPE(JJDBINEHHEK > 1);
		if (JJDBINEHHEK > 1)
		{
			IDEGAMJHPGB.sprite = APCFNMEIDEM.HJOOAFGFCGB($"{HFLIGNBDHDM}{JJDBINEHHEK}");
		}
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (KPBFJPDCEGC != null)
		{
			KPBFJPDCEGC.alpha = NCAKKBGLALN;
		}
		if (FGLHDPHNHHJ != null)
		{
			FGLHDPHNHHJ.DGGKOILCEBJ(NCAKKBGLALN);
		}
	}

	public MHDAHALFPGA(Transform NMMILDIJDLE, Transform OIAPNLFMIFI = null)
	{
		EHINKEJEODJ = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/ComBatElementItem.prefab", NMMILDIJDLE);
		CHGDHFKLIFB = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
		EEOEEDBDJLG = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgNegative");
		ELPMFHJEHPC = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgElement");
		KOGGHIAPPDN = CHGDHFKLIFB.GMBACJEEACH<Transform>("mTranRelease");
		KPBFJPDCEGC = CHGDHFKLIFB.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		KPBFJPDCEGC = CHGDHFKLIFB.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		FBEHAICMBKL = CHGDHFKLIFB.GMBACJEEACH<Animation>("mAnimRefresh");
		IDEGAMJHPGB = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgLevel");
		OMDINLMBABO = CHGDHFKLIFB.GMBACJEEACH<Transform>("mTransGrpSilent");
		GLMEFMJIEEK = IDEGAMJHPGB.GetComponent<Animator>();
		if (GLMEFMJIEEK != null)
		{
			GLMEFMJIEEK.keepAnimatorControllerStateOnDisable = true;
		}
		JHCEICKGPPH = EHINKEJEODJ.GetComponent<ComBatElementItemView>();
		JHCEICKGPPH.LPGHBBNLIFA(this);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(EHINKEJEODJ);
		if (FGLHDPHNHHJ != null)
		{
			FGLHDPHNHHJ.MHEEICBDOEE();
		}
	}
}
