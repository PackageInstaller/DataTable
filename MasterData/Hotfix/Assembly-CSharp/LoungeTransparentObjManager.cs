using System.Collections.Generic;
using UnityEngine;

public class LoungeTransparentObjManager : MonoBehaviour
{
	private List<LoungeTransparentObj> DDAILCKINDM;

	public void FJNNJPKKIOL()
	{
		if (DDAILCKINDM == null || DDAILCKINDM.Count <= 0)
		{
			return;
		}
		foreach (LoungeTransparentObj item in DDAILCKINDM)
		{
			if (item.DBDNCBGAOCH())
			{
				item.KJANDOCHLBF(IDJOLHPECMD: true);
			}
		}
		DDAILCKINDM.Clear();
	}

	public void GPNJPEPCJIE(GameObject BPHHALPPCME, float NCAKKBGLALN)
	{
		LoungeTransparentObj loungeTransparentObj = BPHHALPPCME.GetComponent<LoungeTransparentObj>();
		if (null == loungeTransparentObj)
		{
			loungeTransparentObj = BPHHALPPCME.AddComponent<LoungeTransparentObj>();
			loungeTransparentObj.JLGNAAPPLPP(NCAKKBGLALN);
		}
		DDAILCKINDM.Add(loungeTransparentObj);
		loungeTransparentObj.KJANDOCHLBF(IDJOLHPECMD: false);
	}

	private void Awake()
	{
		DDAILCKINDM = new List<LoungeTransparentObj>();
	}

	public LoungeTransparentObjManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
