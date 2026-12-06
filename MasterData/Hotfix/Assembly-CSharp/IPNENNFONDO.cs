using CommonFrameWork;
using UnityEngine;

public static class IPNENNFONDO
{
	private const string EDLMLEIFAJL = "Live2D/Cubism/Materials";

	public static Material PHCEFMIBFLL => LPAAIBGMKBD("Unlit");

	public static Material GLDOFMJMKDC => LPAAIBGMKBD("UnlitAdditive");

	public static Material EDFIGLBKFBO => LPAAIBGMKBD("UnlitMultiply");

	public static Material PGNFJHNJKCE => LPAAIBGMKBD("UnlitMasked");

	public static Material DLMFDBNKIGC => LPAAIBGMKBD("UnlitAdditiveMasked");

	public static Material JCIMOOFGDII => LPAAIBGMKBD("UnlitMultiplyMasked");

	public static Material GJGDAABOLKA => LPAAIBGMKBD("UnlitMaskedInverted");

	public static Material ALGBDIKABMI => LPAAIBGMKBD("UnlitAdditiveMaskedInverted");

	public static Material OKAFENKCMBK => LPAAIBGMKBD("UnlitMultiplyMaskedInverted");

	public static Material HEHPADMAJNL => LPAAIBGMKBD("UnlitCulling");

	public static Material NAHMEBGNEND => LPAAIBGMKBD("UnlitAdditiveCulling");

	public static Material CMPCEMKFFOG => LPAAIBGMKBD("UnlitMultiplyCulling");

	public static Material DKNEMONPOIG => LPAAIBGMKBD("UnlitMaskedCulling");

	public static Material HNGKNLEPJDJ => LPAAIBGMKBD("UnlitAdditiveMaskedCulling");

	public static Material GFKKCDADCIM => LPAAIBGMKBD("UnlitMultiplyMaskedCulling");

	public static Material ECEBLPEDOPE => LPAAIBGMKBD("UnlitMaskedInvertedCulling");

	public static Material KHFFHJMHAIO => LPAAIBGMKBD("UnlitAdditiveMaskedInvertedCulling");

	public static Material MMHHBJGIPIO => LPAAIBGMKBD("UnlitMultiplyMaskedInvertedCulling");

	public static Material OFEIFPEDEIF => OGMLBLNNEAK();

	public static Material GAHBILPMNFJ => FECDIIFCAPI();

	private static Material LPAAIBGMKBD(string LOFOELMBDBM)
	{
		return Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<Material>("Live2D/Cubism/Materials/" + LOFOELMBDBM + ".mat");
	}

	private static Material FECDIIFCAPI()
	{
		return Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<Material>("Live2D/Cubism/Materials/MaskCulling.mat");
	}

	private static Material OGMLBLNNEAK()
	{
		return Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<Material>("Live2D/Cubism/Materials/Mask.mat");
	}
}
