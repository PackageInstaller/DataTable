using System;
using UnityEngine;
using XLua.LuaUiBind;

public class DGDNEIHMMGG
{
	private bool FPOGNJHPOKP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BLMPLNJAEKL;

	private RectTransform OJODOKMPNMB;

	public void MHEEICBDOEE()
	{
		if (!IIOABMACGMK.EJPJFEAICKE())
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BLMPLNJAEKL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DormVowLoadingBoneItem");
		OJODOKMPNMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBoneLight");
	}

	public void ALOCOANBFMA(bool LHAKAMMMCHM, Action ILLCIKAEBDO = null)
	{
		if (FPOGNJHPOKP != LHAKAMMMCHM)
		{
			if (LHAKAMMMCHM)
			{
				BLMPLNJAEKL?.SetBool("Light", value: true);
				ILLCIKAEBDO?.Invoke();
			}
			else
			{
				BLMPLNJAEKL?.SetBool("Normal", value: true);
			}
			OJODOKMPNMB.KJKHOEOBEPE(LHAKAMMMCHM);
			FPOGNJHPOKP = LHAKAMMMCHM;
		}
	}

	public DGDNEIHMMGG(Transform COLEOPLLJBA, Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(COLEOPLLJBA);
		IIOABMACGMK = IIHMKDNGOAA;
		FPOGNJHPOKP = false;
		OJODOKMPNMB.KJKHOEOBEPE(FPOGNJHPOKP);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
