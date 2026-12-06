using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKIIDPJJGGJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JNIFLDMOINM;

	private Animator EOBHELMIIEL;

	private Image FJBKMDIBBIJ;

	public void DBOOCECHAIJ(LMGGHNEBIOA DEDLNLNKNOD, bool PIOLGGEOKDC)
	{
		APCFNMEIDEM.CMDNNHGIKIB(FJBKMDIBBIJ, DEDLNLNKNOD.HBAJGBJBAAD, JDBNPOCDIAA: true);
		JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(350013, DEDLNLNKNOD.DNFOLBANAFI);
		EOBHELMIIEL.SetBool("Finish", PIOLGGEOKDC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		FJBKMDIBBIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Rating");
	}

	public IKIIDPJJGGJ(Transform IIHMKDNGOAA, bool HAJIDHAOLJF)
	{
		if (HAJIDHAOLJF)
		{
			CABFAEFNFJI(IIHMKDNGOAA);
		}
		else if (!(null == IIHMKDNGOAA))
		{
			Transform iIHMKDNGOAA = Object.Instantiate(IIHMKDNGOAA.GetComponent<ScrollListChild>().childItem, IIHMKDNGOAA);
			CABFAEFNFJI(iIHMKDNGOAA);
		}
	}

	public Transform PJAAFIACCHN()
	{
		return IIOABMACGMK;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
