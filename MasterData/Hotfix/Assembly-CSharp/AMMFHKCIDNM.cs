using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMMFHKCIDNM
{
	private Image JGLAJEGNJCK;

	private Image MFKPFEHBABP;

	private Animator EOBHELMIIEL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public AMMFHKCIDNM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JGLAJEGNJCK = IIHMKDNGOAA.Find("Trans_Star").GetComponent<Image>();
		MFKPFEHBABP = IIHMKDNGOAA.Find("Img_Bg").GetComponent<Image>();
		EOBHELMIIEL = IIHMKDNGOAA.GetComponent<Animator>();
	}

	public void HHJFKIFEALP(bool MKHDLMMIPJG)
	{
		JGLAJEGNJCK.KJKHOEOBEPE(MKHDLMMIPJG);
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("Star");
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
	}
}
