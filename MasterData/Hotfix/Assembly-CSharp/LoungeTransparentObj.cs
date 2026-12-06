using CommonFrameWork;
using UnityEngine;

public class LoungeTransparentObj : MonoBehaviour
{
	private bool DHHIDLABOGO;

	private float JNLILLNMGEF;

	public LoungeTransparentObj()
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

	private void Awake()
	{
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].isTrigger = true;
		}
	}

	private void KFAOFCGDPEE()
	{
		Singleton<IMMEAJFCEDG>.Instance.KFOIOMMGMCH(gameObject, 1f, 0f);
		DHHIDLABOGO = false;
	}

	public void JLGNAAPPLPP(float NCAKKBGLALN)
	{
		JNLILLNMGEF = NCAKKBGLALN;
	}

	public void KJANDOCHLBF(bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD)
		{
			KFAOFCGDPEE();
		}
		else
		{
			GPNJPEPCJIE();
		}
	}

	private void GPNJPEPCJIE()
	{
		Singleton<IMMEAJFCEDG>.Instance.KFOIOMMGMCH(gameObject, JNLILLNMGEF, 0f, DLKCFCPAFPC.linear, 1f);
		DHHIDLABOGO = true;
	}

	public bool DBDNCBGAOCH()
	{
		return DHHIDLABOGO;
	}
}
