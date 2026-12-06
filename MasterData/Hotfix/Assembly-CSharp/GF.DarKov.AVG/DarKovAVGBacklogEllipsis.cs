using TMPro;
using UnityEngine;

namespace GF.DarKov.AVG;

public sealed class DarKovAVGBacklogEllipsis : MonoBehaviour
{
	private TextMeshProUGUI HKALECDKCIC;

	private bool APIGPEMABDD;

	private float APMIMDDJENN;

	private void Update()
	{
		if (APIGPEMABDD && !(HKALECDKCIC == null))
		{
			APMIMDDJENN += Time.unscaledDeltaTime;
			int count = 1 + Mathf.FloorToInt(APMIMDDJENN / 0.35f) % 3;
			HKALECDKCIC.text = new string('.', count);
		}
	}

	public void OKKCCPOEPCF(TextMeshProUGUI EFAOABPGIJN, bool ECACABAAFDJ)
	{
		HKALECDKCIC = EFAOABPGIJN;
		APIGPEMABDD = ECACABAAFDJ;
		APMIMDDJENN = 0f;
		if (APIGPEMABDD && HKALECDKCIC != null)
		{
			HKALECDKCIC.text = ".";
		}
		enabled = APIGPEMABDD;
	}

	public DarKovAVGBacklogEllipsis()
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
