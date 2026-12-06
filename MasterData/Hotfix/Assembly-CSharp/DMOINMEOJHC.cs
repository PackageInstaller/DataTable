using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public class DMOINMEOJHC
{
	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private List<PHKHMDMEPPP> EHNBODICHNO = new List<PHKHMDMEPPP>();

	private UIBlockHepler BEBJAKLBNOM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild BAELEOIGFOD;

	private Animator IIELBLPBLKC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void BGDEGEFKNLC(int LLHOLOLDGHL)
	{
		for (int i = 0; i < EHNBODICHNO.Count; i++)
		{
			EHNBODICHNO.get_Item(i).OCJHPGDFPFE(i + 1 == LLHOLOLDGHL);
		}
	}

	private void PMFPKGHKKNI()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK.gameObject.activeSelf == IDJOLHPECMD)
		{
			return;
		}
		if (IDJOLHPECMD)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			IIELBLPBLKC.SetTrigger(EKPALGJNNIE);
			IIELBLPBLKC.ResetTrigger(JFDGPGHLCKL);
			return;
		}
		IIELBLPBLKC.ResetTrigger(EKPALGJNNIE);
		IIELBLPBLKC.SetTrigger(JFDGPGHLCKL);
		AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, () =>
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		});
	}

	public void LPGHBBNLIFA(uint PCBGAALPLEI)
	{
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI);
		int num = dataById.BNODLDNNBII();
		for (int i = 1; i <= num; i++)
		{
			PHKHMDMEPPP pHKHMDMEPPP = new PHKHMDMEPPP(BAELEOIGFOD.JBJILGPFMHJ());
			pHKHMDMEPPP.CFDBIGKMHIE(dataById.BKDMPKAOLPI(i), i, dataById.PGGOENGCKPM(i));
			EHNBODICHNO.Add(pHKHMDMEPPP);
		}
	}

	public void KMCCKDIBGFK(RectTransform OKDLAFPJABC)
	{
		BEBJAKLBNOM = MHCKECCEIAH.KHEEFADOJEE(IIOABMACGMK as RectTransform, IIOABMACGMK as RectTransform, PMFPKGHKKNI, OKDLAFPJABC);
		BEBJAKLBNOM.OnEnable();
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < EHNBODICHNO.Count; i++)
		{
			EHNBODICHNO.get_Item(i).MHEEICBDOEE();
			BAELEOIGFOD.HPHCNHJIOMP(EHNBODICHNO.get_Item(i).IIOABMACGMK);
		}
		EHNBODICHNO.Clear();
	}

	[CompilerGenerated]
	private void NCAJAHHPHEH()
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	public bool CPFDFBDLDFF()
	{
		return IIOABMACGMK.gameObject.activeSelf;
	}

	public DMOINMEOJHC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
