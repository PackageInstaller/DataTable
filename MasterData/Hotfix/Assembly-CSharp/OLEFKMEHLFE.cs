using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLEFKMEHLFE
{
	private Image PLOOCDMNJMB;

	private RectTransform GOEDPEFIAGN;

	private GFButton NIALENCKBPJ;

	private Transform BDPENFDOCPE;

	public OLEFKMEHLFE(Transform IIHMKDNGOAA, ButtonEventTriggerListener.KLCLKGNOJHB KJLINAEHFBG)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NIALENCKBPJ).onClick = KJLINAEHFBG;
	}

	public void MLOGMAKDOEA(bool BBIDFCCAKMM)
	{
		GOEDPEFIAGN.gameObject.SetActive(BBIDFCCAKMM);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint GNJBJFIDANB)
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PLOOCDMNJMB = component.GMBACJEEACH<Image>("mImage_Icon");
		GOEDPEFIAGN = component.GMBACJEEACH<RectTransform>("mTrans_Select");
		NIALENCKBPJ = component.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
