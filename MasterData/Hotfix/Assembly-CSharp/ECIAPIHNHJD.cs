using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;

public class ECIAPIHNHJD : KBIKLGAGKAA
{
	public KNOLIGIMGAG BPLLFLAGILB;

	public LLLAEFENGBB ADGDODFHOKN;

	public uint LCOENBNFJBE;

	private uint KKKBJJBNMAK;

	private float FHCIFCELEKA;

	private Action<bool> NBMEINEPCOJ;

	private GameObject LBMALONEGBH;

	public void OFCHJEBIIKP()
	{
		BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
	}

	public void GCOIBHGFMOC()
	{
		if (BPLLFLAGILB != null)
		{
			BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
			BPLLFLAGILB = null;
		}
	}

	private void LMJPEMCENCC(PointerEventData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.button != PointerEventData.InputButton.Middle && DMLAAAJAFLL.button != PointerEventData.InputButton.Right && RectTransformUtility.RectangleContainsScreenPoint(ADGDODFHOKN.IBHEAHNHIII(LCOENBNFJBE).IGPGPFPFPKL() as RectTransform, DMLAAAJAFLL.position, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA))
		{
			ADGDODFHOKN.CJIJJHBHGIJ(LCOENBNFJBE);
			CIHOBLAFLGL();
		}
	}

	private void CIHOBLAFLGL()
	{
		BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
		if (LBMALONEGBH != null)
		{
			UnityEngine.Object.Destroy(LBMALONEGBH);
		}
		BPLLFLAGILB = null;
		NBMEINEPCOJ?.Invoke(obj: true);
	}

	public ECIAPIHNHJD()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void IBFNLPOKECA(Action<bool> NBMEINEPCOJ)
	{
		BPLLFLAGILB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KNOLIGIMGAG>(LODPNJFOIBN.UIGuideBaseDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		ADGDODFHOKN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LLLAEFENGBB>(LODPNJFOIBN.UIGuildWarMainPanel);
		ADGDODFHOKN.MEOKELBDCLP(LCOENBNFJBE);
		KANCDGPDJMG kANCDGPDJMG = ADGDODFHOKN.IBHEAHNHIII(LCOENBNFJBE);
		LBMALONEGBH = BPLLFLAGILB.FHEHOGKLJPK(KKKBJJBNMAK, kANCDGPDJMG.IGPGPFPFPKL().gameObject, FHCIFCELEKA);
		BPLLFLAGILB.GKHEACBCKAK += LMJPEMCENCC;
		this.NBMEINEPCOJ = NBMEINEPCOJ;
	}

	public void APHJPBIEBFJ(uint PAPJDGEPNMB, float NLEPJEHDPIN)
	{
		KKKBJJBNMAK = PAPJDGEPNMB;
		FHCIFCELEKA = NLEPJEHDPIN;
	}
}
