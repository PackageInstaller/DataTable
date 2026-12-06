using UnityEngine;

public class CameraSpaceConstraintsIntercepter : MonoBehaviour
{
	private CameraSpaceConstraints LCKCMFJPAOA;

	private bool GPCNHCIDCGG;

	private void OnEnable()
	{
		LCKCMFJPAOA = null;
		Camera main = Camera.main;
		if (main != null)
		{
			LCKCMFJPAOA = main.GetComponent<CameraSpaceConstraints>();
			if (LCKCMFJPAOA != null)
			{
				GPCNHCIDCGG = LCKCMFJPAOA.enabled;
				LCKCMFJPAOA.enabled = false;
			}
		}
	}

	private void OnDisable()
	{
		if (LCKCMFJPAOA != null)
		{
			LCKCMFJPAOA.enabled = GPCNHCIDCGG;
		}
	}

	public CameraSpaceConstraintsIntercepter()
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
