using System.Collections.Generic;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class AIPBIFJGDHG
{
	private bool ONNBOJKHPHK;

	private List<FPBCEDOHOLD> MODBLPNBFGM;

	private List<CCGJGLPADKI> MOLLBAIAKEA = new List<CCGJGLPADKI>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform ABDALNLHEPI;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OOMFNDCEKIO;

	private Animation PAPNGFKBHNK;

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		CCGJGLPADKI item = (CCGJGLPADKI)(FJBGLHBOJJI.DMLAAAJAFLL = new CCGJGLPADKI(FJBGLHBOJJI.transform));
		MOLLBAIAKEA.Add(item);
	}

	public AIPBIFJGDHG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EKIFFOHJCLB();
	}

	public void PNEBGKOKILG(bool HAGLNLAFGNA)
	{
		ONNBOJKHPHK = HAGLNLAFGNA;
		foreach (CCGJGLPADKI item in MOLLBAIAKEA)
		{
			item.PNEBGKOKILG(ONNBOJKHPHK);
		}
	}

	public void MHEEICBDOEE()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MODBLPNBFGM.Count && OIAPNLFMIFI.DMLAAAJAFLL is CCGJGLPADKI cCGJGLPADKI)
		{
			cCGJGLPADKI.PKBKGFGNFBL(MODBLPNBFGM.get_Item(JFDBEBMJNEE), ONNBOJKHPHK);
		}
	}

	public void CLKJDCLGADI(List<FPBCEDOHOLD> BBDDJFOGABC)
	{
		if (ONNBOJKHPHK)
		{
			MODBLPNBFGM = new List<FPBCEDOHOLD>(BBDDJFOGABC.Count);
			HashSet<uint> hashSet = new HashSet<uint>();
			foreach (FPBCEDOHOLD item in BBDDJFOGABC)
			{
				if (!hashSet.Contains(item.BJHIGAPDGBP) && item.IICDABKOBMN != 0)
				{
					MODBLPNBFGM.Add(item);
					hashSet.Add(item.BJHIGAPDGBP);
				}
			}
		}
		else
		{
			MODBLPNBFGM = BBDDJFOGABC;
		}
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
		CMKMNMPAKDE.NDHGHLJMJKB = MODBLPNBFGM.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		bool flag = MODBLPNBFGM.Count == 0;
		HNPDKPBBNJF.EJIOKCJNFOL(ABDALNLHEPI, flag);
		HNPDKPBBNJF.EJIOKCJNFOL(OOMFNDCEKIO, !flag);
		if (!flag)
		{
			PAPNGFKBHNK?.Play();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		PAPNGFKBHNK = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_GrpList_0");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EKIFFOHJCLB()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = IMEGMNLEKDE;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}
}
