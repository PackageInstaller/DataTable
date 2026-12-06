using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class AMJPACCBAGP
{
	private List<LGJIFFJBFBP> GCADHFCDDMC = new List<LGJIFFJBFBP>();

	private bool FKLHLBJCFDH;

	private AJKNCHEJGEA NKPDNJIIHBF;

	private List<uint> DJIDLCGGJNP = new List<uint>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild APDELJLGFOP;

	private Animator CCADBGJOKOJ;

	public void CIEBPENFJHC()
	{
		if (NKPDNJIIHBF != null)
		{
			NKPDNJIIHBF.OFCHJEBIIKP();
			NKPDNJIIHBF = null;
		}
		if (FKLHLBJCFDH)
		{
			CCADBGJOKOJ.SetTrigger("FadeIn");
		}
		for (int i = 0; i < DJIDLCGGJNP.Count; i++)
		{
			if (i >= GCADHFCDDMC.Count)
			{
				GCADHFCDDMC.Add(new LGJIFFJBFBP(APDELJLGFOP.GHHMGPGKEBD()));
			}
			GCADHFCDDMC.get_Item(i).PKBKGFGNFBL(i, DJIDLCGGJNP.get_Item(i));
		}
	}

	[CompilerGenerated]
	private void NPPEPGLDPHL(object BPNAMLNEDMJ)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	public void FOEAPGNGJAG()
	{
		if (FKLHLBJCFDH)
		{
			CCADBGJOKOJ.SetTrigger("FadeOut");
			NKPDNJIIHBF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPNAMLNEDMJ) =>
			{
				IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			});
		}
	}

	public void MHEEICBDOEE()
	{
		if (NKPDNJIIHBF != null)
		{
			NKPDNJIIHBF.OFCHJEBIIKP();
			NKPDNJIIHBF = null;
		}
	}

	public AMJPACCBAGP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DJIDLCGGJNP.Clear();
		for (int i = 0; i < LKPKEOCIFAI.CCGFEDMGJKD.Count; i++)
		{
			DJIDLCGGJNP.Add(LKPKEOCIFAI.CCGFEDMGJKD[i].KDMOAMEMAHK);
		}
		DJIDLCGGJNP.Sort();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		FKLHLBJCFDH = IDJOLHPECMD;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		APDELJLGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_List");
		CCADBGJOKOJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_PopupLevel");
	}
}
