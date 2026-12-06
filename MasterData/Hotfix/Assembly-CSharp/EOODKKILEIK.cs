using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOODKKILEIK
{
	private Transform HOODHEPCCMM;

	private GFButton OEHFEGDHIBB;

	private GFButton GOBJDDJFKMG;

	private Action OFLPKKBFJLM;

	private Action HILNDGKDMFI;

	private void DEPALHGKNMF(GameObject BPHHALPPCME)
	{
		HILNDGKDMFI?.Invoke();
	}

	public EOODKKILEIK(Transform OHFHGEIBEFP, Action MMLJMGKNJBE, Action IOAKGGOLCIO)
	{
		HOODHEPCCMM = OHFHGEIBEFP;
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		OEHFEGDHIBB = component.GMBACJEEACH<GFButton>("mBtn_PreGun");
		GOBJDDJFKMG = component.GMBACJEEACH<GFButton>("mBtn_NextGun");
		OFLPKKBFJLM = MMLJMGKNJBE;
		HILNDGKDMFI = IOAKGGOLCIO;
		MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB).onClick = PNDPFHCCJKA;
		MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG).onClick = DEPALHGKNMF;
	}

	private void PNDPFHCCJKA(GameObject BPHHALPPCME)
	{
		OFLPKKBFJLM?.Invoke();
	}

	public void KMBLDIGLCBL(int ACCPPFCJFKG, bool KGLHBNLBMMA)
	{
		switch (ACCPPFCJFKG)
		{
		case 0:
			OEHFEGDHIBB.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
			break;
		case 1:
			GOBJDDJFKMG.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
			break;
		}
	}

	public void LIFGEAPPCNK(int ACCPPFCJFKG, bool EKKMGGLDCHA)
	{
		switch (ACCPPFCJFKG)
		{
		case 0:
			OEHFEGDHIBB.interactable = EKKMGGLDCHA;
			break;
		case 1:
			GOBJDDJFKMG.interactable = EKKMGGLDCHA;
			break;
		}
	}
}
