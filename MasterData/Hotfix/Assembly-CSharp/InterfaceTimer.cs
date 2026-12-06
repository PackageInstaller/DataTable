using System;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceTimer : MonoBehaviour
{
	[SerializeField]
	private Text timeText;

	private const int GAPNHOBJODJ = 32400;

	private int DOIODLAHOCC;

	private DateTime CHNLKCMCMBF;

	private void OnApplicationPause(bool BFHPNFMMFLN)
	{
		if (!BFHPNFMMFLN)
		{
			IIJDDLMJDGK();
		}
	}

	private void Update()
	{
		IIJDDLMJDGK();
	}

	private void OnEnable()
	{
		if (timeText == null)
		{
			Debug.LogError("请在 Inspector 中指定普通 Unity Text！");
			return;
		}
		DOIODLAHOCC = UnityEngine.Random.Range(0, 32401);
		CHNLKCMCMBF = DateTime.UtcNow;
		IIJDDLMJDGK();
	}

	public InterfaceTimer()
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

	private void OnApplicationFocus(bool BKMCNEJCHLL)
	{
		if (BKMCNEJCHLL)
		{
			IIJDDLMJDGK();
		}
	}

	private void IIJDDLMJDGK()
	{
		if (!(timeText == null))
		{
			int num = Mathf.FloorToInt((float)(DateTime.UtcNow - CHNLKCMCMBF).TotalSeconds);
			TimeSpan timeSpan = TimeSpan.FromSeconds(DOIODLAHOCC + num);
			timeText.text = $"{(int)timeSpan.TotalHours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
		}
	}
}
