using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class BHKHLBBAHFM
{
	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private List<GFPOLBOFBGG> JOKMAGDKKIA = new List<GFPOLBOFBGG>();

	private UIBlockHepler BEBJAKLBNOM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ABDALNLHEPI;

	private Animator IIELBLPBLKC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void KMCCKDIBGFK(RectTransform OKDLAFPJABC)
	{
		BEBJAKLBNOM = MHCKECCEIAH.KHEEFADOJEE(IIOABMACGMK as RectTransform, IIOABMACGMK as RectTransform, PMFPKGHKKNI, OKDLAFPJABC);
		BEBJAKLBNOM.OnEnable();
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < JOKMAGDKKIA.Count; i++)
		{
			JOKMAGDKKIA.get_Item(i).MHEEICBDOEE();
			FAALMOIFKAC.HPHCNHJIOMP(JOKMAGDKKIA.get_Item(i).IIOABMACGMK);
		}
		JOKMAGDKKIA.Clear();
	}

	public bool CPFDFBDLDFF()
	{
		return IIOABMACGMK.gameObject.activeSelf;
	}

	private void PMFPKGHKKNI()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public BHKHLBBAHFM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FOGKIOPFIAA()
	{
		List<uint> list = Singleton<EJNANJKMKOA>.Instance.MHAFGEJIABA();
		if (list.Count <= 0)
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < list.Count; i++)
		{
			GFPOLBOFBGG gFPOLBOFBGG = null;
			if (i < JOKMAGDKKIA.Count)
			{
				gFPOLBOFBGG = JOKMAGDKKIA.get_Item(i);
			}
			else
			{
				gFPOLBOFBGG = new GFPOLBOFBGG(FAALMOIFKAC.JBJILGPFMHJ());
				JOKMAGDKKIA.Add(gFPOLBOFBGG);
			}
			gFPOLBOFBGG.AGHHMENBCAK(IDJOLHPECMD: true);
			gFPOLBOFBGG.DPAFNDEMMFC(list.get_Item(i));
		}
		for (int j = list.Count; j < JOKMAGDKKIA.Count; j++)
		{
			JOKMAGDKKIA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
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
			IIELBLPBLKC.ResetTrigger(JFDGPGHLCKL);
			IIELBLPBLKC.SetTrigger(EKPALGJNNIE);
			return;
		}
		IIELBLPBLKC.ResetTrigger(EKPALGJNNIE);
		IIELBLPBLKC.SetTrigger(JFDGPGHLCKL);
		AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, () =>
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		});
	}

	[CompilerGenerated]
	private void OLHJFHDPKMF()
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}
}
