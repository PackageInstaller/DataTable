using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISliderSync : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private Slider ECFIEFIPJJO;

	private Func<float> IEBHLHBEECC;

	private bool CJFDIONJLJH;

	public UISliderSync()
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

	private unsafe void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}

	private void Update()
	{
		if (!(ECFIEFIPJJO == null) && IEBHLHBEECC != null && !CJFDIONJLJH)
		{
			float num = IEBHLHBEECC();
			if (!Mathf.Approximately(ECFIEFIPJJO.value, num))
			{
				ECFIEFIPJJO.value = num;
			}
		}
	}

	public void LPGHBBNLIFA(Slider LOIEODPGAPK, Func<float> KAHJNDHCJBE)
	{
		ECFIEFIPJJO = LOIEODPGAPK;
		IEBHLHBEECC = KAHJNDHCJBE;
	}

	public unsafe void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		CJFDIONJLJH = true;
	}
}
