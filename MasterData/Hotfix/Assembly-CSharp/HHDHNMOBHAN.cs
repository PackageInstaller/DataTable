using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HHDHNMOBHAN
{
	private Transform OCJJGAOBAFC;

	private LuaBindingNew BBMNEBPFMPL;

	private uint BJEEGFCHKDB = 1u;

	private bool PDGABLGFBDL;

	public AspectRatioFitter BPLLCOOPCKC()
	{
		if (BBMNEBPFMPL.BOPCJOMIGAC("mAspectRatioFitter") != null)
		{
			return BBMNEBPFMPL.JOKJKBCBJAG("mAspectRatioFitter") as AspectRatioFitter;
		}
		return null;
	}

	public void BLALFPBHJGG(uint FLMCCPHGMCC)
	{
		BJEEGFCHKDB = FLMCCPHGMCC;
		BBMNEBPFMPL.JOKJKBCBJAG("mTrans_Hard").KJKHOEOBEPE(FLMCCPHGMCC == 2);
		BBMNEBPFMPL.JOKJKBCBJAG("mTrans_Normal").KJKHOEOBEPE(FLMCCPHGMCC == 1);
		if (BBMNEBPFMPL.JOKJKBCBJAG("mTrans_HeroMode") != null)
		{
			FPNPPHIPMGF(BBMNEBPFMPL.JOKJKBCBJAG("mTrans_HeroMode").gameObject, PDGABLGFBDL && FLMCCPHGMCC == 1);
		}
	}

	public void ELDIHKOMLMD(bool FGNIEEDGJLO)
	{
		PDGABLGFBDL = FGNIEEDGJLO;
		if (BBMNEBPFMPL.JOKJKBCBJAG("mTrans_HeroMode") != null)
		{
			FPNPPHIPMGF(BBMNEBPFMPL.JOKJKBCBJAG("mTrans_HeroMode").gameObject, FGNIEEDGJLO && BJEEGFCHKDB == 1);
		}
	}

	public void LPGHBBNLIFA(Transform IIHMKDNGOAA)
	{
		OCJJGAOBAFC = IIHMKDNGOAA;
		BBMNEBPFMPL = OCJJGAOBAFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
	}

	public void CIAEDPEJOJI(string LOFOELMBDBM)
	{
		Animator obj = BBMNEBPFMPL.JOKJKBCBJAG("mAnimator") as Animator;
		obj.ResetTrigger("FadeIn");
		obj.SetTrigger(LOFOELMBDBM);
	}

	public void FPNPPHIPMGF(GameObject LLJMDMEOLKJ, bool ECACABAAFDJ)
	{
		if (!(LLJMDMEOLKJ == null))
		{
			LLJMDMEOLKJ.SetActive(ECACABAAFDJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OCJJGAOBAFC.gameObject);
	}
}
