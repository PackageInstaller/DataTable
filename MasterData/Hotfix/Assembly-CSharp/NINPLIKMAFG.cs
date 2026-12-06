using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NINPLIKMAFG
{
	private bool INDEIBDCGHP;

	private int JFDBEBMJNEE;

	private int JJDBINEHHEK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IPGNOMLKFDE;

	private Text GOBJPGMEHCB;

	private Animator EOBHELMIIEL;

	private CanvasGroup KPBFJPDCEGC;

	private LayoutElement GDMDJCNBEBI;

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		IIOABMACGMK.gameObject.EJIOKCJNFOL(KGLHBNLBMMA);
	}

	public bool JOCCKNHMDJA()
	{
		return INDEIBDCGHP;
	}

	public void EPGMLKMFJHP(float KLCPEBDGJAM)
	{
		GDMDJCNBEBI.minHeight = KLCPEBDGJAM;
	}

	public void DDAHMDJLEBF()
	{
		EOBHELMIIEL.SetBool("White", value: false);
		INDEIBDCGHP = false;
	}

	public int ELDHIKJAECJ()
	{
		return JJDBINEHHEK;
	}

	public NINPLIKMAFG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		KPBFJPDCEGC.alpha = NCAKKBGLALN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IPGNOMLKFDE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_B");
		GOBJPGMEHCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_W");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		KPBFJPDCEGC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		GDMDJCNBEBI = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement");
	}

	public int CMHGEDJMCAC()
	{
		return JFDBEBMJNEE;
	}

	public void OOBMAFNFHCM()
	{
		IPGNOMLKFDE.text = JJDBINEHHEK.ToString();
		GOBJPGMEHCB.text = JJDBINEHHEK.ToString();
		LayoutRebuilder.ForceRebuildLayoutImmediate(IIOABMACGMK.GetComponent<RectTransform>());
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void BHKOIFOOOLB()
	{
		EOBHELMIIEL.SetBool("White", value: true);
		INDEIBDCGHP = true;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int JJDBINEHHEK)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.JJDBINEHHEK = JJDBINEHHEK;
		OOBMAFNFHCM();
	}
}
