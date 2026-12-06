using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class KOCJPKBPBKN
{
	private GameObject EANLGNOHIBE;

	private Animator EOBHELMIIEL;

	private AJKNCHEJGEA DAGKPPGNNBD;

	private static float EMKAHBGLMBE = 2f;

	public const string CLDOFOIGOBJ = "FadeOut";

	public const string OBJJDJNGMNF = "FadeIn";

	private void IGBJEECECJE(object BPNAMLNEDMJ)
	{
		EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: false);
		DAGKPPGNNBD = null;
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		if (DAGKPPGNNBD != null && !DAGKPPGNNBD.LLLONELJNAG)
		{
			DAGKPPGNNBD.OFCHJEBIIKP();
			DAGKPPGNNBD.CMDIPCEEPHO();
			DAGKPPGNNBD = null;
		}
		if (JLDANEKNAAH)
		{
			EOBHELMIIEL.ResetTrigger("FadeOut");
			EOBHELMIIEL.SetTrigger("FadeIn");
			EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			EOBHELMIIEL.ResetTrigger("FadeIn");
			EOBHELMIIEL.SetTrigger("FadeOut");
			DAGKPPGNNBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EMKAHBGLMBE, IGBJEECECJE);
		}
	}

	public KOCJPKBPBKN(GameObject KLMIMHAPIML)
	{
		EANLGNOHIBE = KLMIMHAPIML;
		LuaBindingNew component = KLMIMHAPIML.GetComponent<LuaBindingNew>();
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void GCOIBHGFMOC()
	{
		if (DAGKPPGNNBD != null)
		{
			DAGKPPGNNBD.OFCHJEBIIKP();
			DAGKPPGNNBD.CMDIPCEEPHO();
			DAGKPPGNNBD = null;
		}
		if (EANLGNOHIBE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EANLGNOHIBE);
		}
	}
}
