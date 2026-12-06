using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOEPFFHNCHO
{
	private List<uint> NFNHKMOOFNJ = new List<uint>();

	private List<CJPELGBIMCO> LMONCBPPNJA = new List<CJPELGBIMCO>();

	private uint AOAOOKKBKIO;

	private bool FKLHLBJCFDH;

	private Action<uint> PFDIOKNMOAP;

	private uint ACJCNAEDBAE;

	private RectTransform APMEADAMNFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	private GFButton EHHCDDFNJNL;

	private RectTransform ELOACBFFLGO;

	private ScrollListChild AFKHOCDBPCO;

	private Image GCLAMIDCKEG;

	public GOEPFFHNCHO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		APMEADAMNFB = IIOABMACGMK.GetComponent<RectTransform>();
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = CJCNLDHHCFA;
		MHCKECCEIAH.DCCGIKDBLPO(EHHCDDFNJNL).onClick = MDFGMGEEJBN;
	}

	public void BDFEHPOIGMM(Action<uint> IGAHGGNKBFM)
	{
		PFDIOKNMOAP = IGAHGGNKBFM;
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		LKECMPJDLMJ(!FKLHLBJCFDH, AOAOOKKBKIO);
	}

	public GameObject COAIKOHLHEI()
	{
		return IIOABMACGMK.gameObject;
	}

	private void MDFGMGEEJBN(GameObject PJIBLJBPEAO)
	{
		PFDIOKNMOAP?.Invoke(ACJCNAEDBAE);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHHCDDFNJNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Set");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
		AFKHOCDBPCO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Chr");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public float LMMECNLGAOD()
	{
		return APMEADAMNFB.rect.height;
	}

	public void PKBKGFGNFBL(uint FGGOFDJBDKM)
	{
		ACJCNAEDBAE = FGGOFDJBDKM;
		if (FGGOFDJBDKM == 0)
		{
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(810141);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.DJGMDMENJDO("Icon_Lobby_Random");
		}
		else
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.FCHEDIPLFHF);
			Sprite sprite = APCFNMEIDEM.DJGMDMENJDO("Room/" + dataById.HACBKNBFMDA);
			GCLAMIDCKEG.sprite = sprite;
		}
		NFNHKMOOFNJ = Singleton<FHBNACNALEO>.Instance.HOJIPAADOHG(FGGOFDJBDKM);
		DCLHIBHKHKB.text += $" ({NFNHKMOOFNJ.Count})";
	}

	public void LKECMPJDLMJ(bool IDJOLHPECMD, uint FBDKOJGOHLN)
	{
		AOAOOKKBKIO = FBDKOJGOHLN;
		FKLHLBJCFDH = IDJOLHPECMD;
		AFKHOCDBPCO.gameObject.JMHGAPHAOEO(IDJOLHPECMD && NFNHKMOOFNJ.Count > 0);
		KNLOEPNJDIK.SetBool("Arrow", IDJOLHPECMD);
		bool flag = NFNHKMOOFNJ.IndexOf(FBDKOJGOHLN) > -1;
		ELOACBFFLGO.gameObject.JMHGAPHAOEO(flag);
		EHHCDDFNJNL.gameObject.JMHGAPHAOEO(!flag);
		if (IDJOLHPECMD)
		{
			for (int i = 0; i < LMONCBPPNJA.Count; i++)
			{
				LMONCBPPNJA.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			for (int j = 0; j < NFNHKMOOFNJ.Count; j++)
			{
				if (j >= LMONCBPPNJA.Count)
				{
					CJPELGBIMCO item = new CJPELGBIMCO(AFKHOCDBPCO.GHHMGPGKEBD());
					LMONCBPPNJA.Add(item);
				}
				CJPELGBIMCO cJPELGBIMCO = LMONCBPPNJA.get_Item(j);
				cJPELGBIMCO.PKBKGFGNFBL(NFNHKMOOFNJ.get_Item(j));
				cJPELGBIMCO.AGHHMENBCAK(IDJOLHPECMD: true);
				cJPELGBIMCO.CEHEPLHFIKF(NFNHKMOOFNJ.get_Item(j) != FBDKOJGOHLN);
				cJPELGBIMCO.LODAOBODAPG(BFNKJIIEFOO: false);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(AFKHOCDBPCO.GetComponent<RectTransform>());
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
