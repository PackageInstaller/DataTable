using System;
using TMPro;
using UnityEngine;

public class UITextSync : MonoBehaviour
{
	private TextMeshProUGUI HKALECDKCIC;

	private Func<string> IEBHLHBEECC;

	private string JFDKOFBMICI;

	private void Update()
	{
		if (!(HKALECDKCIC == null) && IEBHLHBEECC != null)
		{
			string text = IEBHLHBEECC() ?? string.Empty;
			if (!(text == JFDKOFBMICI))
			{
				JFDKOFBMICI = text;
				HKALECDKCIC.text = text;
			}
		}
	}

	public void LPGHBBNLIFA(TextMeshProUGUI EFAOABPGIJN, Func<string> KAHJNDHCJBE)
	{
		HKALECDKCIC = EFAOABPGIJN;
		IEBHLHBEECC = KAHJNDHCJBE;
		JFDKOFBMICI = ((EFAOABPGIJN != null) ? EFAOABPGIJN.text : null);
	}

	public UITextSync()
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
