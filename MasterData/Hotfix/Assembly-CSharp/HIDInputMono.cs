using UnityEngine;

public class HIDInputMono : MonoBehaviour
{
	protected bool isApplicationQuit;

	protected virtual void PMMCMFCDMEI()
	{
	}

	protected void OnEnable()
	{
		if (Application.isPlaying && NCLIFGJMABN.KMAGMOFBKMM())
		{
			AADOHGMEKHM();
		}
	}

	protected virtual void ENJOHBDDLGM()
	{
	}

	protected void Awake()
	{
		if (Application.isPlaying && NCLIFGJMABN.KMAGMOFBKMM())
		{
			ENJOHBDDLGM();
		}
	}

	protected virtual void EOMAENECEMN()
	{
	}

	protected virtual void AADOHGMEKHM()
	{
	}

	protected void OnDestroy()
	{
		if (Application.isPlaying && NCLIFGJMABN.KMAGMOFBKMM() && !isApplicationQuit)
		{
			HLKJAGCFBGG();
		}
	}

	public HIDInputMono()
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

	protected void OnDisable()
	{
		if (Application.isPlaying && NCLIFGJMABN.KMAGMOFBKMM() && !isApplicationQuit)
		{
			PMMCMFCDMEI();
		}
	}

	protected virtual void HLKJAGCFBGG()
	{
	}

	private void OnApplicationQuit()
	{
		isApplicationQuit = true;
	}

	private void OnTransformParentChanged()
	{
		if (Application.isPlaying && NCLIFGJMABN.KMAGMOFBKMM())
		{
			EOMAENECEMN();
		}
	}
}
