using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNMHNCFPODK
{
	private static readonly int CKJDNKAPCMA = Animator.StringToHash("Bool");

	private uint OAHOJBKOGII;

	private Action<uint> LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNEKILMCAMG;

	private Image IDDEGFINOOH;

	private GFButton LGIJLGKEHGO;

	private Animator EOBHELMIIEL;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	private Text ALECGJNLLNK;

	public void OOBMAFNFHCM()
	{
		JFGDMKINGFK();
		List<uint> list = Singleton<DJPFBGFCPHG>.Instance.DLGMBEDOAKK(OAHOJBKOGII);
		MKHOMKGKKHK(list.Count > 0);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNEKILMCAMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText");
		IDDEGFINOOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint JIIPEPEMJPO, Action<uint> JJKNCOLEFOO)
	{
		if (OAHOJBKOGII != JIIPEPEMJPO)
		{
			JMECHAHFEJB dataById = LKPKEOCIFAI.PBHHAHIGFKH.GetDataById(JIIPEPEMJPO);
			if (dataById == null)
			{
				GNEKILMCAMG.text = "";
				IDDEGFINOOH.sprite = null;
				ALECGJNLLNK.text = "0";
				return;
			}
			GNEKILMCAMG.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			IDDEGFINOOH.sprite = APCFNMEIDEM.EIPHBBANMOD(dataById.HJANMMINPGN);
		}
		OAHOJBKOGII = JIIPEPEMJPO;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		OOBMAFNFHCM();
	}

	public void JFGDMKINGFK()
	{
		ALECGJNLLNK.text = GIODNHIHFBA(OAHOJBKOGII).ToString();
	}

	public void MKHOMKGKKHK(bool KAANMKINCBF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(KAANMKINCBF);
		HCCCMKBBEIF.KJKHOEOBEPE(KAANMKINCBF);
	}

	public uint CABHKEEMPFB()
	{
		return OAHOJBKOGII;
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		EOBHELMIIEL.SetBool(CKJDNKAPCMA, OLNJLCGMCGL);
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		LGIJLGKEHGO.interactable = !JGOFOKFGDKI;
	}

	private uint GIODNHIHFBA(uint BOGGLFLEMDO)
	{
		return Singleton<DJPFBGFCPHG>.Instance.KIHGAMPGKPI(BOGGLFLEMDO);
	}

	public LNMHNCFPODK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MKHOMKGKKHK(KAANMKINCBF: false);
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		ButtonEventTriggerListener.GMBACJEEACH(LGIJLGKEHGO).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke(OAHOJBKOGII);
		};
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke(OAHOJBKOGII);
	}
}
