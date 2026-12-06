using System;
using CommonFrameWork;
using UnityEngine;

public class UIRedPointWatcher : MonoBehaviour
{
	private string LILGNLABIEA;

	private Action<string, int> JLGJIIDGCDD;

	private Action<string, int> ACOMHBOCJJH;

	private Action<UIRedPointWatcher> EFJMNFIEBGD;

	public Action<UIRedPointWatcher> CBICFHGEPCM
	{
		get
		{
			return EFJMNFIEBGD;
		}
		set
		{
			EFJMNFIEBGD = value;
		}
	}

	private Action<string, int> LBMGENDDBAI
	{
		get
		{
			if (ACOMHBOCJJH == null)
			{
				ACOMHBOCJJH = FOGFHEKCHKE;
			}
			return ACOMHBOCJJH;
		}
	}

	private void OnDestroy()
	{
		BKAIBGKHOGG();
	}

	public void BKAIBGKHOGG()
	{
		if (!string.IsNullOrEmpty(LILGNLABIEA))
		{
			JLGJIIDGCDD = null;
			Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC(LILGNLABIEA, LBMGENDDBAI);
		}
	}

	private void JMIMJLGFKGJ(int CCFNJIAIHMB)
	{
		bool active = CCFNJIAIHMB > 0;
		if (gameObject != null)
		{
			gameObject.SetActive(active);
		}
		CBICFHGEPCM?.Invoke(this);
		if (JLGJIIDGCDD != null)
		{
			try
			{
				JLGJIIDGCDD(LILGNLABIEA, CCFNJIAIHMB);
			}
			catch (Exception)
			{
				Debug.LogError("Refresh RedPointCallBack Error");
			}
		}
	}

	public void DPMIBHONLDO(string PAPJDGEPNMB, Action<string, int> LBMGENDDBAI = null)
	{
		BKAIBGKHOGG();
		LILGNLABIEA = PAPJDGEPNMB;
		OGIMDFFIFAF(LBMGENDDBAI);
		LPGHBBNLIFA();
	}

	public void OGIMDFFIFAF(Action<string, int> LBMGENDDBAI)
	{
		JLGJIIDGCDD = LBMGENDDBAI;
	}

	public UIRedPointWatcher()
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

	public static void PHPOGLMNDIG(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			UIRedPointWatcher component = IIHMKDNGOAA.GetComponent<UIRedPointWatcher>();
			if (!(component == null))
			{
				component.BKAIBGKHOGG();
			}
		}
	}

	public static void FNHOIPPPNIL(Transform IIHMKDNGOAA, string JOKMLKMJMFD, Action<string, int> LBMGENDDBAI = null)
	{
		if (IIHMKDNGOAA == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			Debug.LogError("RedPoint Path Not Is Empty");
			return;
		}
		UIRedPointWatcher uIRedPointWatcher = IIHMKDNGOAA.GetComponent<UIRedPointWatcher>();
		if (uIRedPointWatcher == null)
		{
			uIRedPointWatcher = IIHMKDNGOAA.gameObject.AddComponent<UIRedPointWatcher>();
		}
		uIRedPointWatcher.DPMIBHONLDO(JOKMLKMJMFD, LBMGENDDBAI);
	}

	private void JKGAKIEHIFH()
	{
		if (!string.IsNullOrEmpty(LILGNLABIEA))
		{
			Singleton<EDKIFPKEJCF>.Instance.ICPFKGDAFPK(LILGNLABIEA, LBMGENDDBAI);
		}
	}

	private void FOGFHEKCHKE(string IDCDGIOHPGO, int CCFNJIAIHMB)
	{
		if (!(this == null))
		{
			JMIMJLGFKGJ(CCFNJIAIHMB);
		}
	}

	private void LPGHBBNLIFA()
	{
		if (!string.IsNullOrEmpty(LILGNLABIEA))
		{
			JKGAKIEHIFH();
			JMIMJLGFKGJ(Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(LILGNLABIEA));
		}
	}
}
