using UnityEngine;
using UnityEngine.EventSystems;

public class Reverse_Btn : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public bool Reverse;

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		Reverse = true;
		Invoke("CJABEBEKNNB", 0.01f);
	}

	private void CJABEBEKNNB()
	{
		Reverse = false;
	}

	public Reverse_Btn()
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
