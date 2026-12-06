using CommonFrameWork;
using UnityEngine;

public class UIRedPointAnimatorWatcher : MonoBehaviour
{
	private string GJNLLHGLPMB;

	private Animator JODIKCJCEIP;

	private int FGOMDCKJBOJ;

	public void LIECKMJFODD(string LJOKKHADJFE)
	{
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			if (!string.IsNullOrEmpty(GJNLLHGLPMB))
			{
				Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC(GJNLLHGLPMB, EAHCKJMEJIM);
			}
			GJNLLHGLPMB = LJOKKHADJFE;
			Singleton<EDKIFPKEJCF>.Instance.ICPFKGDAFPK(GJNLLHGLPMB, EAHCKJMEJIM);
			LIEKPAHHIBL(Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(GJNLLHGLPMB));
		}
	}

	private void LIEKPAHHIBL(int IMBDBDFDNLH)
	{
		if (this == null)
		{
			NIJCKENBIHJ();
		}
		else
		{
			JODIKCJCEIP.SetBool(FGOMDCKJBOJ, IMBDBDFDNLH > 0);
		}
	}

	public UIRedPointAnimatorWatcher()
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

	public static void FNHOIPPPNIL(Animator JODIKCJCEIP, string JOKMLKMJMFD, int FGOMDCKJBOJ)
	{
		if (JODIKCJCEIP == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			Debug.LogError("RedPoint Path Not Is Empty");
			return;
		}
		UIRedPointAnimatorWatcher uIRedPointAnimatorWatcher = JODIKCJCEIP.GetComponent<UIRedPointAnimatorWatcher>();
		if (uIRedPointAnimatorWatcher == null)
		{
			uIRedPointAnimatorWatcher = JODIKCJCEIP.gameObject.AddComponent<UIRedPointAnimatorWatcher>();
		}
		uIRedPointAnimatorWatcher.JODIKCJCEIP = JODIKCJCEIP;
		uIRedPointAnimatorWatcher.FGOMDCKJBOJ = FGOMDCKJBOJ;
		uIRedPointAnimatorWatcher.LIECKMJFODD(JOKMLKMJMFD);
	}

	public void NIJCKENBIHJ()
	{
		if (!string.IsNullOrEmpty(GJNLLHGLPMB))
		{
			Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC(GJNLLHGLPMB, EAHCKJMEJIM);
		}
	}

	private void OnDestroy()
	{
		NIJCKENBIHJ();
	}

	private void EAHCKJMEJIM(string LJOKKHADJFE, int IMBDBDFDNLH)
	{
		LIEKPAHHIBL(IMBDBDFDNLH);
	}
}
