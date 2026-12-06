using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AIELDPBMNIO
{
	public enum PPGOPDKFFCA
	{
		Personal,
		Guild
	}

	public enum HFNINFOEDNB
	{
		B = 1,
		A,
		S,
		SS
	}

	private const int GDNNLPOGKLN = 3;

	private Action<uint> LCFOKDFLPPJ;

	private uint FCMGMHILPPN;

	private uint OAHOJBKOGII;

	private uint KKOMPLKMGML;

	private List<GBNGLIAEPLH> CIMBFFMJKDO = new List<GBNGLIAEPLH>();

	private List<GBNGLIAEPLH> PNFKFHPFMKB = new List<GBNGLIAEPLH>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Component GAPBBEOBNKF;

	private Text INHJIBPFNFH;

	private Button PMOMCKJIOIF;

	private RectTransform GMJGMENDLDL;

	private RectTransform LCJAPMKPHPL;

	private RectTransform KGILIDGCPDL;

	private ScrollListChild JNFMOPENOAC;

	private ScrollListChild OKCJOHBJBHC;

	private Image HBIICEPNCLH;

	private bool FGIPLCGBKCG()
	{
		return !Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH();
	}

	private void GKBFEECGCKB()
	{
		for (int i = 0; i < 3; i++)
		{
			CIMBFFMJKDO.Add(new GBNGLIAEPLH(JNFMOPENOAC.GHHMGPGKEBD()));
			PNFKFHPFMKB.Add(new GBNGLIAEPLH(OKCJOHBJBHC.GHHMGPGKEBD()));
			CIMBFFMJKDO.get_Item(i).MBKJMCHIMMD(0u);
			PNFKFHPFMKB.get_Item(i).MBKJMCHIMMD(0u);
		}
	}

	private PNJFNFMIEAA GEMPBHLNDCG(PPGOPDKFFCA PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == PPGOPDKFFCA.Personal)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.MONPLHCLHEE(OAHOJBKOGII, KKOMPLKMGML))
			{
				return PNJFNFMIEAA.Received;
			}
			if (!Singleton<DJPFBGFCPHG>.Instance.GJLBIHJEJAK(OAHOJBKOGII, KKOMPLKMGML))
			{
				return PNJFNFMIEAA.NotComplete;
			}
			if (!Singleton<DJPFBGFCPHG>.Instance.KBPCPALIILB(OAHOJBKOGII))
			{
				return PNJFNFMIEAA.NotComplete;
			}
			return PNJFNFMIEAA.CanReceive;
		}
		if (!Singleton<DJPFBGFCPHG>.Instance.GJLBIHJEJAK(OAHOJBKOGII, KKOMPLKMGML))
		{
			return PNJFNFMIEAA.NotComplete;
		}
		return PNJFNFMIEAA.Received;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void LDGDJDDAPFD()
	{
		uint num = Singleton<DJPFBGFCPHG>.Instance.KIHGAMPGKPI(OAHOJBKOGII);
		float fillAmount = math.clamp(1f * (float)num / (float)FCMGMHILPPN, 0f, 1f);
		HBIICEPNCLH.fillAmount = fillAmount;
	}

	public void MHEEICBDOEE()
	{
		foreach (GBNGLIAEPLH item in CIMBFFMJKDO)
		{
			item.MHEEICBDOEE();
		}
		CIMBFFMJKDO.Clear();
		foreach (GBNGLIAEPLH item2 in PNFKFHPFMKB)
		{
			item2.MHEEICBDOEE();
		}
		PNFKFHPFMKB.Clear();
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(uint JIIPEPEMJPO, uint JJDBINEHHEK, uint IKLAIPHACBP, List<(uint, int)> PMFABGMAFOF, List<(uint, int)> LGALEEMPCJF)
	{
		OAHOJBKOGII = JIIPEPEMJPO;
		KKOMPLKMGML = JJDBINEHHEK;
		FCMGMHILPPN = IKLAIPHACBP;
		if (!Singleton<DJPFBGFCPHG>.Instance.BIJHFFNHIKL(JIIPEPEMJPO, JJDBINEHHEK))
		{
			INHJIBPFNFH.IADCEMBKBHK(IKLAIPHACBP.ToString());
			LACEEFJLANC(PMFABGMAFOF, PPGOPDKFFCA.Personal);
			LACEEFJLANC(LGALEEMPCJF, PPGOPDKFFCA.Guild);
			HCJODGEFHAL(PPGOPDKFFCA.Personal);
			HCJODGEFHAL(PPGOPDKFFCA.Guild);
			LDGDJDDAPFD();
			AJIBOBCDGFC();
			AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void NACJGPJCCJF(Action<uint> JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	[CompilerGenerated]
	private void NLNAJAICMGD(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke(KKOMPLKMGML);
	}

	public void AJIBOBCDGFC()
	{
		PNJFNFMIEAA pNJFNFMIEAA = GEMPBHLNDCG(PPGOPDKFFCA.Personal);
		LCJAPMKPHPL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		KGILIDGCPDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Lv");
		INHJIBPFNFH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNum");
		PMOMCKJIOIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGet");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		LCJAPMKPHPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotAchieved");
		KGILIDGCPDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGet");
		JNFMOPENOAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardListPreson");
		OKCJOHBJBHC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardListGuild");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
	}

	public AIELDPBMNIO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GKBFEECGCKB();
		ButtonEventTriggerListener.GMBACJEEACH(PMOMCKJIOIF).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke(KKOMPLKMGML);
		};
	}

	public void HCJODGEFHAL(PPGOPDKFFCA PAPJDGEPNMB)
	{
		foreach (GBNGLIAEPLH item in (PAPJDGEPNMB == PPGOPDKFFCA.Personal) ? CIMBFFMJKDO : PNFKFHPFMKB)
		{
			if (FGIPLCGBKCG())
			{
				item.JNGFCLGAPGL(CEBFNMDHFAA: false);
				item.BNIPLCDAOHK(OLNJLCGMCGL: true);
			}
			else
			{
				item.JNGFCLGAPGL(GEMPBHLNDCG(PAPJDGEPNMB) == PNJFNFMIEAA.Received);
				item.BNIPLCDAOHK(OLNJLCGMCGL: false);
			}
		}
	}

	public void LACEEFJLANC(List<(uint, int)> CBLCNGMBOAK, PPGOPDKFFCA PAPJDGEPNMB)
	{
		List<GBNGLIAEPLH> list = ((PAPJDGEPNMB == PPGOPDKFFCA.Personal) ? CIMBFFMJKDO : PNFKFHPFMKB);
		int num = 0;
		foreach (GBNGLIAEPLH item in list)
		{
			if (num >= CBLCNGMBOAK.Count)
			{
				item.MBKJMCHIMMD(0u);
			}
			else
			{
				item.MBKJMCHIMMD(CBLCNGMBOAK.get_Item(num).Item1, CBLCNGMBOAK.get_Item(num).Item2);
			}
			num++;
		}
	}
}
