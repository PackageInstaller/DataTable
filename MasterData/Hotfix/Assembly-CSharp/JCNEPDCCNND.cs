using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JCNEPDCCNND
{
	private readonly RectTransform IIOABMACGMK;

	private readonly GFButton OOCJHDHMJIJ;

	private readonly RectTransform LIFBJGGJNEG;

	private readonly RectTransform PPIJBMJIJOK;

	private readonly UIReplaceSkin PHCECPODPJA;

	private bool ADMCKANNLNM;

	private Action GPIPHCCKPAL;

	public void PKMBMEGGPAJ(uint LCHBIFICKIB)
	{
		JFEDNJNHILL.AKCGLEODELE(PHCECPODPJA, LCHBIFICKIB);
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		IIOABMACGMK.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject NAPOICNDPCB)
	{
		GPIPHCCKPAL?.Invoke();
	}

	public void OOBMAFNFHCM()
	{
		LIFBJGGJNEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		PPIJBMJIJOK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ADMCKANNLNM)
		{
			LIFBJGGJNEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			PPIJBMJIJOK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		OOCJHDHMJIJ.interactable = ADMCKANNLNM;
	}

	public void OFGHPEHAJFA(Action JJKNCOLEFOO)
	{
		GPIPHCCKPAL = JJKNCOLEFOO;
	}

	public void JHFBPLPLKDN(bool NKGGHPAMPLD)
	{
		ADMCKANNLNM = NKGGHPAMPLD;
	}

	public JCNEPDCCNND(RectTransform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
		OOCJHDHMJIJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_AssistAvatarState");
		LIFBJGGJNEG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Add");
		PPIJBMJIJOK = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_NotConnected");
		PHCECPODPJA = componentInChildren.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
		MHCKECCEIAH.DCCGIKDBLPO(OOCJHDHMJIJ).onClick = (GameObject NAPOICNDPCB) =>
		{
			GPIPHCCKPAL?.Invoke();
		};
	}

	public void GCOIBHGFMOC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OOCJHDHMJIJ).onClick = null;
	}
}
