using System;
using CommonFrameWork;
using UnityEngine.EventSystems;

public class NKHPFLEBCII : KBIKLGAGKAA
{
	public KNOLIGIMGAG BPLLFLAGILB;

	private Action<bool> NBMEINEPCOJ;

	private void CIHOBLAFLGL()
	{
		BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
		BPLLFLAGILB = null;
		NBMEINEPCOJ?.Invoke(obj: true);
	}

	public void GCOIBHGFMOC()
	{
		if (BPLLFLAGILB != null)
		{
			BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
			BPLLFLAGILB = null;
		}
	}

	public void OFCHJEBIIKP()
	{
		BPLLFLAGILB.GKHEACBCKAK -= LMJPEMCENCC;
	}

	public void IBFNLPOKECA(Action<bool> NBMEINEPCOJ)
	{
		BPLLFLAGILB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KNOLIGIMGAG>(LODPNJFOIBN.UIGuideBaseDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		BPLLFLAGILB.GKHEACBCKAK += LMJPEMCENCC;
		this.NBMEINEPCOJ = NBMEINEPCOJ;
	}

	public NKHPFLEBCII()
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
		if (DMLAAAJAFLL.button != PointerEventData.InputButton.Middle && DMLAAAJAFLL.button != PointerEventData.InputButton.Right)
		{
			CIHOBLAFLGL();
		}
	}
}
