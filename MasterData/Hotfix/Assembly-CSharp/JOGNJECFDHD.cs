using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class JOGNJECFDHD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GANEKDACNAK IEHJGDFOIFB;

	private AJKNCHEJGEA LHOHBODNCDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Animation EEDNBGAEAAL;

	public static void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDuringPanelV2);
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(object BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDuringPanelV2);
		IEHJGDFOIFB.NHGFCGPKFNB?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		float length = EEDNBGAEAAL.clip.length;
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(length, (object BPNAMLNEDMJ) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDuringPanelV2);
			IEHJGDFOIFB.NHGFCGPKFNB?.Invoke();
		});
	}

	protected override void FALCDMCOLAO()
	{
		MLLNNPOCEDM.transform.Find("Root").GetComponent<CanvasGroup>().blocksRaycasts = false;
	}

	protected override void MHEEICBDOEE()
	{
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
		base.MHEEICBDOEE();
	}

	public JOGNJECFDHD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as GANEKDACNAK;
		if (IEHJGDFOIFB == null)
		{
			Action nHGFCGPKFNB = HNPDKPBBNJF.PIANMPLONCF((BLBAOLKJKLI.CEGOMBCLFEM as LACJHPEEBJD).JOKJKBCBJAG("OnDuringEndCallback"));
			IEHJGDFOIFB = new GANEKDACNAK
			{
				NHGFCGPKFNB = nHGFCGPKFNB
			};
		}
	}

	protected override void HEIOIBOCHLK()
	{
		MLLNNPOCEDM.transform.Find("Root").GetComponent<CanvasGroup>().blocksRaycasts = true;
		EEDNBGAEAAL.Play();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EEDNBGAEAAL = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation");
	}
}
