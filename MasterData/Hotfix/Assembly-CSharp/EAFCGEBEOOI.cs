using System.Collections;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class EAFCGEBEOOI : Singleton<EAFCGEBEOOI>, ODNDGNACLCE
{
	private List<Coroutine> BIDOJPLCLIG = new List<Coroutine>();

	public void AGOCBNJKFCJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OMLLIAFNJAH(Coroutine ANHLKLMAPOJ)
	{
		if (ANHLKLMAPOJ != null)
		{
			GameRoot.Instance.OFDOEHKHDFF(ANHLKLMAPOJ);
			BIDOJPLCLIG.Remove(ANHLKLMAPOJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKCDBDDDAFB()
	{
		foreach (Coroutine item in BIDOJPLCLIG)
		{
			if (item != null)
			{
				GameRoot.Instance.OFDOEHKHDFF(item);
			}
		}
		BIDOJPLCLIG.Clear();
	}

	public Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC, bool PNIGEEBGDNO = false)
	{
		Coroutine coroutine = GameRoot.Instance.StartCoroutineSys(EEPBANFOHEC);
		if (!PNIGEEBGDNO)
		{
			BIDOJPLCLIG.Add(coroutine);
		}
		return coroutine;
	}
}
