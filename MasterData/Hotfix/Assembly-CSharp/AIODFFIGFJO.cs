using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class AIODFFIGFJO
{
	private string[] DOLLMPLBIIJ = new string[6] { "987.19054.30", "554.26543.25", "715.32467.64", "428.49359.96", "038.80383.73", "124.61712.62" };

	private uint JADFNDINIDG;

	private ELFHGMIKNKC IGGJIGCDGHA;

	private List<MFPBCEEADJK> NHCIMBFICGE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController LLGIODPMLMG;

	private ScrollListChild PFKFDJHPGIG;

	public void MHEEICBDOEE()
	{
	}

	private List<MFPBCEEADJK> CDGEOKIILMC()
	{
		return HOMJKCMHFCE.GAMLNBGKLPL();
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		CHFDGAHIIJH iMBDBDFDNLH = new CHFDGAHIIJH(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void IMMBAAMFMKB()
	{
	}

	private void OOBMAFNFHCM()
	{
		NHCIMBFICGE = CDGEOKIILMC();
		if (NHCIMBFICGE != null && NHCIMBFICGE.Count != 0)
		{
			LLGIODPMLMG.NDHGHLJMJKB = NHCIMBFICGE.Count;
			LLGIODPMLMG.OOBMAFNFHCM();
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object BPNAMLNEDMJ) =>
			{
				LLGIODPMLMG.CHMBEHKCGJE((int)(JADFNDINIDG - 1));
			});
		}
	}

	private void FFEMAGICAAA(uint IIHNJKODEGM)
	{
		switch ((IPJEBGDPLAL)IIHNJKODEGM)
		{
		case IPJEBGDPLAL.CashStage:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatGoldPanel);
			break;
		case IPJEBGDPLAL.ExpStage:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatGunExpPanel);
			break;
		case IPJEBGDPLAL.WeaponExpStage:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatWeaponExpPanel);
			break;
		case IPJEBGDPLAL.DailyStage:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatDailyPanel);
			break;
		case IPJEBGDPLAL.WeaponModStage:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatWeaponModPanel);
			break;
		}
	}

	public AIODFFIGFJO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LLGIODPMLMG.FNDPOPNPFMI = IMEGMNLEKDE;
		LLGIODPMLMG.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FALCDMCOLAO()
	{
	}

	public void CADMIGPKNIM()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((long)/*Error near IL_0006: Stack underflow*/ > (long)checked((ulong)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LLGIODPMLMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualList");
		PFKFDJHPGIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollElement_Card");
	}

	public void COKFDBMFOJN(MFPBCEEADJK GHIBHHMOPPN, int JFDBEBMJNEE)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)GHIBHHMOPPN.AKJFLNJEBCF))
		{
			FFEMAGICAAA(GHIBHHMOPPN.IHCHOJFOAAJ);
			JADFNDINIDG = (uint)JFDBEBMJNEE;
		}
	}

	[CompilerGenerated]
	private void NIOEBPEBGEH(object BPNAMLNEDMJ)
	{
		LLGIODPMLMG.CHMBEHKCGJE((int)(JADFNDINIDG - 1));
	}

	public void HEIOIBOCHLK()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((long)/*Error near IL_0006: Stack underflow*/ > (long)checked((ulong)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		MFPBCEEADJK jPJGJLAFKGL = NHCIMBFICGE.get_Item(JFDBEBMJNEE);
		CHFDGAHIIJH obj = FDMMKGKDJHI.DMLAAAJAFLL as CHFDGAHIIJH;
		obj.PKBKGFGNFBL(jPJGJLAFKGL, JFDBEBMJNEE + 1);
		obj.IIAPBAMBBHF(DOLLMPLBIIJ[JFDBEBMJNEE + 1]);
		obj.OOBMAFNFHCM();
		obj.KFEHMMKEJLO(COKFDBMFOJN);
	}
}
