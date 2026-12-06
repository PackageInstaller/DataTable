using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class UITimerCountDown : MonoBehaviour
{
	public Text text;

	public long time;

	private float MKLGCENPBKL;

	private float IKKDGEGLJND;

	private string PINNJGNHNND = string.Empty;

	private TimeSpan NJPIKNEMPDH;

	private bool LKDOPCMKDKB;

	private string JKMILICAHBH = "{0}:{1}:{2}";

	private void Update()
	{
		if (LKDOPCMKDKB)
		{
			MKLGCENPBKL += Time.unscaledDeltaTime;
			if (MKLGCENPBKL >= 1f)
			{
				IKKDGEGLJND--;
				MKLGCENPBKL = 0f;
				ILLEHGEPANM();
			}
			if (IKKDGEGLJND <= 0f)
			{
				LKDOPCMKDKB = false;
				NGOGNOKEMDK();
			}
		}
	}

	private string NOKCFAPJBJB(float LMPKNNDBFFF)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, Convert.ToInt32(LMPKNNDBFFF));
		string text = "";
		string arg = $"{timeSpan.Hours:00}";
		string arg2 = $"{timeSpan.Minutes:00}";
		string arg3 = $"{timeSpan.Seconds:00}";
		text = string.Format(JKMILICAHBH, arg, arg2, arg3);
		if (!string.IsNullOrEmpty(PINNJGNHNND))
		{
			return string.Format(PINNJGNHNND, text);
		}
		return text;
	}

	private void NGOGNOKEMDK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1124u, null);
	}

	private void ILLEHGEPANM()
	{
		if ((bool)text)
		{
			text.text = NOKCFAPJBJB(IKKDGEGLJND);
		}
	}

	public void IFGLBFMEHCL(long LMPKNNDBFFF, string CHBEHMCJIID = null)
	{
		if (LMPKNNDBFFF <= 0)
		{
			if ((bool)text)
			{
				text.text = string.Format(PINNJGNHNND, string.Empty);
			}
			return;
		}
		time = LMPKNNDBFFF;
		LKDOPCMKDKB = true;
		MKLGCENPBKL = 0f;
		IKKDGEGLJND = time;
		if (CHBEHMCJIID != null)
		{
			PINNJGNHNND = CHBEHMCJIID;
		}
		ILLEHGEPANM();
	}
}
