using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMMBMMLIKLO
{
	private int COACHGFPJNP;

	private Action BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IECDCDNMDAE;

	private RectTransform HECJIPHCEBE;

	private Image GCLAMIDCKEG;

	public void JCDBOJLIDBB(Sprite IFECOKPIPNB)
	{
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IECDCDNMDAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSkillSummoningHeadItem");
		HECJIPHCEBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpRedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(IECDCDNMDAE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke();
		};
		PMIBPHFKOAG(NMBFAHLNFFF: true);
	}

	public void NACJGPJCCJF(Action JJKNCOLEFOO)
	{
		BBOLIGLOAOC = JJKNCOLEFOO;
	}

	[CompilerGenerated]
	private void POJHNMGEBOD(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke();
	}

	public GMMBMMLIKLO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DLOFEACKEEJ();
		MKHOMKGKKHK(JMIBAFKJDJF: false);
	}

	public void MHEEICBDOEE()
	{
		BBOLIGLOAOC = null;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public int CMHGEDJMCAC()
	{
		return COACHGFPJNP;
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		COACHGFPJNP = JFDBEBMJNEE;
	}

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		if (!(IECDCDNMDAE == null))
		{
			IECDCDNMDAE.interactable = NMBFAHLNFFF;
		}
	}

	private void MKHOMKGKKHK(bool JMIBAFKJDJF)
	{
		HECJIPHCEBE.KJKHOEOBEPE(JMIBAFKJDJF);
	}
}
