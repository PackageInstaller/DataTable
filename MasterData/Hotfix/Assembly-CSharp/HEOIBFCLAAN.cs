using System;
using UnityEngine;
using UnityEngine.UI;

public class HEOIBFCLAAN
{
	private Transform HEJHNPCEBIN;

	private GFButton LCJJGPKNAEO;

	public Animator BALEDNNFCNK;

	private Transform KCIJICBFCJG;

	private uint DAMDDNBNJMP;

	private uint CGNDNGKANDC;

	private Action<float> OFIKNMJGGJL;

	protected Navigation.Mode NJGHPMDJBDI = Navigation.Mode.Automatic;

	protected Selectable MFLFJKPDBGP;

	protected Selectable KCHJNOGFDAB;

	protected void DFOCAOCFPNG(ref Navigation HHFNAKJPBIA)
	{
		HHFNAKJPBIA.selectOnUp = null;
		HHFNAKJPBIA.selectOnDown = null;
		HHFNAKJPBIA.selectOnLeft = ((HHFNAKJPBIA.mode == Navigation.Mode.Explicit) ? MFLFJKPDBGP : null);
		HHFNAKJPBIA.selectOnRight = ((HHFNAKJPBIA.mode == Navigation.Mode.Explicit) ? KCHJNOGFDAB : null);
		LCJJGPKNAEO.navigation = HHFNAKJPBIA;
	}

	public void JJIOOHMLKLG(Selectable NLAPLMOGJLC, Selectable GCJPMPHCKAN)
	{
		Navigation HHFNAKJPBIA = LCJJGPKNAEO.navigation;
		HHFNAKJPBIA.mode = Navigation.Mode.Explicit;
		NJGHPMDJBDI = HHFNAKJPBIA.mode;
		MFLFJKPDBGP = NLAPLMOGJLC;
		KCHJNOGFDAB = GCJPMPHCKAN;
		DFOCAOCFPNG(ref HHFNAKJPBIA);
		LCJJGPKNAEO.navigation = HHFNAKJPBIA;
	}

	public void LPGHBBNLIFA(uint GLMHFKJLMDP, uint KIGOLDJJJOO)
	{
		DAMDDNBNJMP = GLMHFKJLMDP;
		CGNDNGKANDC = KIGOLDJJJOO;
	}

	public void BHKOIFOOOLB()
	{
		LCJJGPKNAEO.interactable = false;
	}

	public void JHLCHFDPPJE()
	{
		if (OFIKNMJGGJL != null)
		{
			OFIKNMJGGJL(0.4f);
		}
	}

	public void EKAGCLGKBDP(Action<float> JJKNCOLEFOO)
	{
		OFIKNMJGGJL = JJKNCOLEFOO;
	}

	public void MHEEICBDOEE()
	{
		LCJJGPKNAEO.onClick.RemoveListener(JHLCHFDPPJE);
		HEJHNPCEBIN = null;
		LCJJGPKNAEO = null;
		KCIJICBFCJG = null;
		BALEDNNFCNK = null;
		CGNDNGKANDC = 0u;
		DAMDDNBNJMP = 0u;
		OFIKNMJGGJL = null;
	}

	public HEOIBFCLAAN(GFButton IOLFMMCHHII)
	{
		HEJHNPCEBIN = IOLFMMCHHII.transform;
		LCJJGPKNAEO = IOLFMMCHHII;
		BALEDNNFCNK = LCJJGPKNAEO.GetComponent<Animator>();
		KCIJICBFCJG = LCJJGPKNAEO.transform.Find("Trans_RedPoint");
		LCJJGPKNAEO.onClick.AddListener(JHLCHFDPPJE);
	}

	public Selectable AKMNJHPEAMM()
	{
		return LCJJGPKNAEO;
	}

	public void NIKDLGHJKDO(string CKHLANJCAPL)
	{
		if (!(BALEDNNFCNK == null))
		{
			BALEDNNFCNK.SetTrigger(CKHLANJCAPL);
		}
	}

	public void OHCIPMJEGKO(bool KGLHBNLBMMA)
	{
		if (KCIJICBFCJG != null)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(KCIJICBFCJG, KGLHBNLBMMA);
		}
	}

	public void CABLGCAOKOI(string CKHLANJCAPL, int IMBDBDFDNLH)
	{
		if (!(BALEDNNFCNK == null))
		{
			BALEDNNFCNK.SetInteger(CKHLANJCAPL, IMBDBDFDNLH);
		}
	}

	public void DDAHMDJLEBF()
	{
		LCJJGPKNAEO.interactable = true;
	}
}
