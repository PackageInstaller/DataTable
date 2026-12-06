using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class NoHotfixGamepadRoot : MonoBehaviour
{
	public HashSet<NoHotFixGamepadPage> pages = new HashSet<NoHotFixGamepadPage>();

	private EventSystem KIEJJIILIIG;

	public GFSelectableProxy SelectableProxy;

	private static NoHotfixGamepadRoot DLFFJDGAKOM;

	public static NoHotfixGamepadRoot IMEHFOJFKKB
	{
		get
		{
			if (DLFFJDGAKOM == null)
			{
				GameObject gameObject = new GameObject("NoHotfixGamepadRoot");
				Object.DontDestroyOnLoad(gameObject);
				DLFFJDGAKOM = gameObject.AddComponent<NoHotfixGamepadRoot>();
				DLFFJDGAKOM.IIFONFHECGP();
			}
			return DLFFJDGAKOM;
		}
	}

	public void HOPFIAADMHO(NoHotFixGamepadPage LHKIBIICEFP)
	{
		pages.Remove(LHKIBIICEFP);
	}

	public bool PLAKGMEFFKA(JADKFKFGOGA JJHIEGJDPCP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void IIFONFHECGP()
	{
		if (!(SelectableProxy != null))
		{
			KIEJJIILIIG = EventSystem.current;
			SelectableProxy = KIEJJIILIIG.gameObject.GGIKAPJFCNL<GFSelectableProxy>();
			HOKJLPADDBM.LJONJKIOOFP = SelectableProxy;
		}
	}

	public void KCAFJGLDCMK(NoHotFixGamepadPage LHKIBIICEFP)
	{
		pages.Add(LHKIBIICEFP);
	}

	private void Update()
	{
		if (NDLPBGGFIIO.HJNBMOAKBCH() || !KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		NoHotFixGamepadPage noHotFixGamepadPage = null;
		foreach (NoHotFixGamepadPage page in pages)
		{
			if (page != null && page.gameObject.activeInHierarchy)
			{
				if (noHotFixGamepadPage == null)
				{
					noHotFixGamepadPage = page;
				}
				else if (page.layer > noHotFixGamepadPage.layer)
				{
					noHotFixGamepadPage = page;
				}
			}
		}
		if (noHotFixGamepadPage != null)
		{
			noHotFixGamepadPage.OKLKJLAPMGP();
		}
	}

	public Vector2 KIBCFKMEMEL(JADKFKFGOGA JJHIEGJDPCP)
	{
		return default;
	}
}
