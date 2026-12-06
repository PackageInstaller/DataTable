using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PNHCJGNFAOB : KBIKLGAGKAA
{
	public KNOLIGIMGAG BPLLFLAGILB;

	public LLLAEFENGBB ADGDODFHOKN;

	public int BKIAMAADJPE;

	private uint KKKBJJBNMAK;

	private float FHCIFCELEKA;

	private Action<bool> NBMEINEPCOJ;

	private GameObject HJJJHGJPEND;

	private GameObject LBMALONEGBH;

	public void OFCHJEBIIKP()
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if ((int)/*Error near IL_0022: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0026: Stack underflow*/ >= /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public PNHCJGNFAOB()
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

	public void APHJPBIEBFJ(uint PAPJDGEPNMB, float NLEPJEHDPIN)
	{
		KKKBJJBNMAK = PAPJDGEPNMB;
		FHCIFCELEKA = NLEPJEHDPIN;
	}

	private void CIHOBLAFLGL()
	{
		BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
		if (LBMALONEGBH != null)
		{
			UnityEngine.Object.Destroy(LBMALONEGBH);
		}
		NBMEINEPCOJ?.Invoke(obj: true);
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

	public void IBFNLPOKECA(Action<bool> NBMEINEPCOJ)
	{
		BPLLFLAGILB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KNOLIGIMGAG>(LODPNJFOIBN.UIGuideBaseDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		ADGDODFHOKN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LLLAEFENGBB>(LODPNJFOIBN.UIGuildWarMainPanel);
		BCBCGBMKDHJ bCBCGBMKDHJ = ADGDODFHOKN.KHMHDPBALNF(BKIAMAADJPE);
		if (bCBCGBMKDHJ == null)
		{
			LoggerHelper.Error($"[GuildWar Tutorial]设置的队伍索引({BKIAMAADJPE})不存在，无法引导对队伍的交互操作");
			NBMEINEPCOJ?.Invoke(obj: false);
			return;
		}
		ADGDODFHOKN.MEOKELBDCLP(bCBCGBMKDHJ.DFBFJCBHAJE.AEDEGIPMMPG.OMLLHNECHED);
		HJJJHGJPEND = ADGDODFHOKN.GKNPIOFNMJF(bCBCGBMKDHJ.LAAEEFGDILH);
		if (HJJJHGJPEND == null)
		{
			LoggerHelper.Error($"[GuildWar Tutorial]索引({BKIAMAADJPE})对应的队伍不处于可交互状态，无法引导对队伍的交互操作");
			NBMEINEPCOJ?.Invoke(obj: false);
		}
		else
		{
			LBMALONEGBH = BPLLFLAGILB.FHEHOGKLJPK(KKKBJJBNMAK, HJJJHGJPEND, FHCIFCELEKA);
			BPLLFLAGILB.GKHEACBCKAK += LMJPEMCENCC;
			this.NBMEINEPCOJ = NBMEINEPCOJ;
		}
	}

	public void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if ((int)/*Error near IL_0022: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0026: Stack underflow*/ >= /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
