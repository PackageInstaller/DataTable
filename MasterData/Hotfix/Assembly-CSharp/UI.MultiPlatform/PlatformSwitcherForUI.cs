using UnityEngine;

namespace UI.MultiPlatform;

public class PlatformSwitcherForUI : MonoBehaviour
{
	private JNPNBDMGFKB.JEJPLLIPMBJ NNFMDDGKCDD = JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;

	public JNPNBDMGFKB.JEJPLLIPMBJ MDNJAFPOMKG
	{
		get
		{
			if (GameRoot.Instance != null)
			{
				NNFMDDGKCDD = GameRoot.Instance.AdapterPlatform;
			}
			return NNFMDDGKCDD;
		}
		set
		{
			NNFMDDGKCDD = value;
			if (GameRoot.Instance != null)
			{
				GameRoot.Instance.AdapterPlatform = NNFMDDGKCDD;
			}
			else
			{
				BDPLELCGEBI();
			}
		}
	}

	private void BDPLELCGEBI()
	{
		UICanvasAdapter.ABNIEDHNPHP();
		UIResizeAdapter[] array = Object.FindObjectsOfType<UIResizeAdapter>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GGKJCGLJEKO(NNFMDDGKCDD);
		}
		UIEventSwitcher[] array2 = Object.FindObjectsOfType<UIEventSwitcher>();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].GGKJCGLJEKO(NNFMDDGKCDD);
		}
		UIElementSwitch[] array3 = Object.FindObjectsOfType<UIElementSwitch>();
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].GGKJCGLJEKO(NNFMDDGKCDD);
		}
	}
}
