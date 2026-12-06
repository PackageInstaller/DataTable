using UI.MultiPlatform;
using UnityEngine;

public abstract class OHHIHILEOGG : HDHENGLGJDM, OPKLMAKKPEB, KKJBIFHOBME
{
	protected RectTransform OCJJGAOBAFC;

	public RectTransform MEEDMDMIPFM
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xA7*/;
		}
	}

	public bool NFPCBJLKFBL => OCJJGAOBAFC.gameObject.activeSelf;

	public virtual void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (NFPCBJLKFBL != KGLHBNLBMMA)
		{
			OCJJGAOBAFC.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
			MOMDEMJBBCE(NFPCBJLKFBL, KGLHBNLBMMA);
		}
	}

	protected virtual void IBFLLHDMMKE()
	{
	}

	public virtual void GCOIBHGFMOC()
	{
		IBFLLHDMMKE();
	}

	public virtual void OOBMAFNFHCM()
	{
	}

	protected virtual void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
	}

	public OHHIHILEOGG(RectTransform IIHMKDNGOAA)
	{
		OCJJGAOBAFC = IIHMKDNGOAA;
		UIElementSwitch uIElementSwitch = OCJJGAOBAFC?.GetComponent<UIElementSwitch>();
		if (uIElementSwitch != null)
		{
			uIElementSwitch.KDDEEOBIKOH();
		}
	}
}
