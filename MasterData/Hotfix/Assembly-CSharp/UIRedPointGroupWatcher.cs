using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class UIRedPointGroupWatcher : MonoBehaviour
{
	private List<string> OJKHNFNKOMP = new List<string>();

	public void NIJCKENBIHJ()
	{
		for (int i = 0; i < OJKHNFNKOMP.Count; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC(OJKHNFNKOMP.get_Item(i), EAHCKJMEJIM);
		}
		OJKHNFNKOMP.Clear();
	}

	public static void JIGMFGMPGJL(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			UIRedPointGroupWatcher component = IIHMKDNGOAA.GetComponent<UIRedPointGroupWatcher>();
			if (!(component == null))
			{
				component.NIJCKENBIHJ();
			}
		}
	}

	private void EAHCKJMEJIM(string LJOKKHADJFE, int IMBDBDFDNLH)
	{
		LIEKPAHHIBL();
	}

	public static void OJBEOOIOMEC(Transform IIHMKDNGOAA, string JOKMLKMJMFD)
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
		UIRedPointGroupWatcher uIRedPointGroupWatcher = IIHMKDNGOAA.GetComponent<UIRedPointGroupWatcher>();
		if (uIRedPointGroupWatcher == null)
		{
			uIRedPointGroupWatcher = IIHMKDNGOAA.gameObject.AddComponent<UIRedPointGroupWatcher>();
		}
		uIRedPointGroupWatcher.OJBEOOIOMEC(JOKMLKMJMFD);
	}

	public void OJBEOOIOMEC(string LJOKKHADJFE)
	{
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			OJKHNFNKOMP.Add(LJOKKHADJFE);
			Singleton<EDKIFPKEJCF>.Instance.ICPFKGDAFPK(LJOKKHADJFE, EAHCKJMEJIM);
			LIEKPAHHIBL();
		}
	}

	private void OnDestroy()
	{
		NIJCKENBIHJ();
	}

	private void LIEKPAHHIBL()
	{
		if (this == null)
		{
			NIJCKENBIHJ();
			return;
		}
		for (int i = 0; i < OJKHNFNKOMP.Count; i++)
		{
			if (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN(OJKHNFNKOMP.get_Item(i)))
			{
				gameObject.SetActive(value: true);
				return;
			}
		}
		gameObject.SetActive(value: false);
	}
}
