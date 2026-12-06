namespace UI.MultiPlatform;

public class UIEventSwitcher : UIMultiPlatformBehaviour
{
	public UIEventSwitchElement[] Elements;

	public void Start()
	{
		GGKJCGLJEKO();
	}

	public UIEventSwitcher()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ BGIDBEKAOGA)
	{
		UIEventSwitchElement[] elements = Elements;
		for (int i = 0; i < elements.Length; i++)
		{
			elements[i].GGKJCGLJEKO(BGIDBEKAOGA);
		}
	}

	public void GGKJCGLJEKO()
	{
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		UIEventSwitchElement[] elements = Elements;
		for (int i = 0; i < elements.Length; i++)
		{
			elements[i].GGKJCGLJEKO(adapterPlatform);
		}
	}
}
