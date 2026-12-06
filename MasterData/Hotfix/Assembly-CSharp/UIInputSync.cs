using System;
using TMPro;
using UnityEngine;

public class UIInputSync : MonoBehaviour
{
	private TMP_InputField PJPJFLFGNLA;

	private Func<string> IEBHLHBEECC;

	private void Update()
	{
		if (!(PJPJFLFGNLA == null) && IEBHLHBEECC != null && !PJPJFLFGNLA.isFocused)
		{
			string text = IEBHLHBEECC();
			if (PJPJFLFGNLA.text != text)
			{
				PJPJFLFGNLA.text = text;
			}
		}
	}

	public void LPGHBBNLIFA(TMP_InputField JGKAHBPHPFO, Func<string> KAHJNDHCJBE)
	{
		PJPJFLFGNLA = JGKAHBPHPFO;
		IEBHLHBEECC = KAHJNDHCJBE;
	}

	public UIInputSync()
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
