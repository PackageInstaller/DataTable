using UnityEngine;
using UnityEngine.EventSystems;

public class Jump_Btn : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public bool down;

	public bool up;

	private void GLPKEBCHDBN()
	{
		up = false;
	}

	public Jump_Btn()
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

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		MonoBehaviour.print("按下！！！！");
		down = true;
		Invoke("ANJAGHHPLBN", 0.01f);
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		up = true;
		Invoke("GLPKEBCHDBN", 0.01f);
	}

	private void ANJAGHHPLBN()
	{
		down = false;
	}
}
