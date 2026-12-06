using UnityEngine;

namespace UI.MultiPlatform;

[ExecuteAlways]
public class UIResizeAdapter : UIMultiPlatformBehaviour
{
	public UIResizeElement[] Elements = new UIResizeElement[0];

	public UIResizeGroupElement[] GroupElements = new UIResizeGroupElement[0];

	private JNPNBDMGFKB.JEJPLLIPMBJ CDIJOOJHEGN;

	public void Start()
	{
		GGKJCGLJEKO();
	}

	private void OnEnable()
	{
		if (GameRoot.Instance != null && CDIJOOJHEGN != GameRoot.Instance.AdapterPlatform)
		{
			GGKJCGLJEKO(GameRoot.Instance.AdapterPlatform);
		}
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ BGIDBEKAOGA)
	{
		CDIJOOJHEGN = BGIDBEKAOGA;
		UIResizeElement[] elements = Elements;
		for (int i = 0; i < elements.Length; i++)
		{
			elements[i].GGKJCGLJEKO(BGIDBEKAOGA);
		}
		UIResizeGroupElement[] groupElements = GroupElements;
		for (int i = 0; i < groupElements.Length; i++)
		{
			groupElements[i].GGKJCGLJEKO(BGIDBEKAOGA);
		}
	}

	public void GGKJCGLJEKO()
	{
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		GGKJCGLJEKO(adapterPlatform);
	}
}
