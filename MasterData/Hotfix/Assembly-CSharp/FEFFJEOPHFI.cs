using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FEFFJEOPHFI : KBIKLGAGKAA
{
	public KNOLIGIMGAG BPLLFLAGILB;

	private GameObject HJJJHGJPEND;

	private Action<bool> NBMEINEPCOJ;

	private GameObject LBMALONEGBH;

	public FICGBKCOBFC OHOBGIGFMNL;

	public void LEFEMHFPPKA(FICGBKCOBFC DMLAAAJAFLL)
	{
		OHOBGIGFMNL = DMLAAAJAFLL;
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

	public void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0002: ldloc 2 (out-of-bounds)*/ != /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void IBFNLPOKECA(Action<bool> NBMEINEPCOJ)
	{
		BPLLFLAGILB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KNOLIGIMGAG>(LODPNJFOIBN.UIGuideBaseDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		BPLLFLAGILB.GKHEACBCKAK += LMJPEMCENCC;
		HJJJHGJPEND = FFDJIEBKKFN.EACNKANKJHI(OHOBGIGFMNL.BPOIHLKMCHD, PJPIKNJBDFN: false);
		if (HJJJHGJPEND == null)
		{
			LoggerHelper.Error($"[Tutorial]未找到可点击对象：{OHOBGIGFMNL.BPOIHLKMCHD}");
			NBMEINEPCOJ?.Invoke(obj: false);
		}
		else
		{
			LBMALONEGBH = BPLLFLAGILB.FHEHOGKLJPK(OHOBGIGFMNL.KKKBJJBNMAK, HJJJHGJPEND, OHOBGIGFMNL.FHCIFCELEKA);
			this.NBMEINEPCOJ = NBMEINEPCOJ;
		}
	}

	public void OFCHJEBIIKP()
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0002: ldloc 2 (out-of-bounds)*/ != /*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public FEFFJEOPHFI()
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

	private void LMJPEMCENCC(PointerEventData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.button != PointerEventData.InputButton.Middle && DMLAAAJAFLL.button != PointerEventData.InputButton.Right && (bool)HJJJHGJPEND && HJJJHGJPEND.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(HJJJHGJPEND.transform as RectTransform, DMLAAAJAFLL.position, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA))
		{
			Button componentInChildren = HJJJHGJPEND.GetComponentInChildren<Button>();
			if (componentInChildren != null)
			{
				ExecuteEvents.Execute(componentInChildren.gameObject, DMLAAAJAFLL, ExecuteEvents.pointerClickHandler);
				ExecuteEvents.Execute(componentInChildren.gameObject, DMLAAAJAFLL, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(componentInChildren.gameObject, DMLAAAJAFLL, ExecuteEvents.pointerUpHandler);
			}
			else
			{
				ExecuteEvents.Execute(HJJJHGJPEND, DMLAAAJAFLL, ExecuteEvents.pointerClickHandler);
				ExecuteEvents.Execute(HJJJHGJPEND, DMLAAAJAFLL, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(HJJJHGJPEND, DMLAAAJAFLL, ExecuteEvents.pointerUpHandler);
			}
			CIHOBLAFLGL();
		}
	}
}
