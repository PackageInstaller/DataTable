using UnityEngine;
using UnityEngine.EventSystems;

public class Dash_Btn : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public bool Dash;

	private void CJABEBEKNNB()
	{
		Dash = false;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		Dash = true;
		Invoke("CJABEBEKNNB", 0.01f);
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
	}

	public Dash_Btn()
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

	private void Start()
	{
	}

	private void Update()
	{
	}
}
