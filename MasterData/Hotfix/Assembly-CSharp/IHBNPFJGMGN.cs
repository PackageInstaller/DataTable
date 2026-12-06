using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class IHBNPFJGMGN : OHHIHILEOGG
{
	private GFButton OEHFEGDHIBB;

	private GFButton GOBJDDJFKMG;

	private Action PIKHBIADNMH;

	private Action DHMNNAHJAGJ;

	public void GKBIDJLDNNP(Action JJKNCOLEFOO)
	{
		DHMNNAHJAGJ = JJKNCOLEFOO;
	}

	private void KGMHJCIFOMP(GameObject PJIBLJBPEAO)
	{
		PIKHBIADNMH?.Invoke();
	}

	private void GKIFPBIANGC(GameObject PJIBLJBPEAO)
	{
		DHMNNAHJAGJ?.Invoke();
	}

	public void BPLDFJKIHIP(bool KGLHBNLBMMA)
	{
		GOBJDDJFKMG.gameObject.KLCJCELOAKB(KGLHBNLBMMA);
	}

	public void OKNNKCNEFCA(bool KGLHBNLBMMA)
	{
		OEHFEGDHIBB.gameObject.KLCJCELOAKB(KGLHBNLBMMA);
	}

	public IHBNPFJGMGN(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OEHFEGDHIBB = componentInChildren.GMBACJEEACH<GFButton>("mBtn_PreGun");
		GOBJDDJFKMG = componentInChildren.GMBACJEEACH<GFButton>("mBtn_NextGun");
		MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB).onClick = KGMHJCIFOMP;
		MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG).onClick = GKIFPBIANGC;
	}

	protected override void IBFLLHDMMKE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG).onClick = null;
		base.IBFLLHDMMKE();
	}

	public void EDPDJGIADKN(Action JJKNCOLEFOO)
	{
		PIKHBIADNMH = JJKNCOLEFOO;
	}
}
