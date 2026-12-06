using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCDPEMMOHNK
{
	private int GBFDGLCHEBG;

	private uint FFEKBIMOLKK;

	private Action<int, uint> GPIPHCCKPAL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NBIJCOBBOCO;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild OEOABNGPAHJ;

	private RectTransform EICIDFNHLNK;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform OHAIHHHMKEA;

	private RectTransform KFKANODFEEM;

	private RectTransform BJJCEJACLFN;

	public void FFCMNMGOOHN(int CJNEODFGAGP)
	{
		KFKANODFEEM.gameObject.JMHGAPHAOEO(CJNEODFGAGP > 0);
		BJJCEJACLFN.gameObject.JMHGAPHAOEO(CJNEODFGAGP > 0);
		NBIJCOBBOCO.text = string.Concat(CJNEODFGAGP);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NBIJCOBBOCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Order");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		OEOABNGPAHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReputationTitle");
		EICIDFNHLNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReputationItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		OHAIHHHMKEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No");
		KFKANODFEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Order");
		BJJCEJACLFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImgSel");
	}

	public void PPCLPDHBEPJ(Action<int, uint> EKKHGACDHMG)
	{
		GPIPHCCKPAL = EKKHGACDHMG;
	}

	public void LIFGEAPPCNK(bool HICILCHBPCJ)
	{
		FFMKONOGMHJ.interactable = HICILCHBPCJ;
	}

	private void EMEDFKPNLHK(GameObject PJIBLJBPEAO)
	{
		GPIPHCCKPAL?.Invoke(GBFDGLCHEBG, FFEKBIMOLKK);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		FFEKBIMOLKK = IHCHOJFOAAJ;
		DLKGNKNFGEA.gameObject.JMHGAPHAOEO(!Singleton<BGOLELMCJCK>.Instance.EDHLEAACPEO(IHCHOJFOAAJ));
		new MLFOAOFBFFF(OEOABNGPAHJ.GHHMGPGKEBD()).PKBKGFGNFBL(IHCHOJFOAAJ);
	}

	public void MHEEICBDOEE()
	{
	}

	public OCDPEMMOHNK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = EMEDFKPNLHK;
	}
}
