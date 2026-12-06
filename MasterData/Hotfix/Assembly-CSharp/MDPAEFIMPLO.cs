using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDPAEFIMPLO
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image KBGJNDJIPAD;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MDPAEFIMPLO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(NJEACMNLNFB ELHKKAINFAO)
	{
		KBGJNDJIPAD.sprite = APCFNMEIDEM.EHPGOAAHIPF(ELHKKAINFAO.HJANMMINPGN);
	}

	public void AMJFPFNAIMN(bool JMIBAFKJDJF)
	{
		KBGJNDJIPAD.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KBGJNDJIPAD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DutyIcon");
	}
}
