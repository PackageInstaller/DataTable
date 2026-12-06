using UnityEngine;

public static class FBGGNGGLJNB
{
	public delegate void OIJKDMLHDOL(string DKMPBDOFJNA);

	public static bool CLKMPNNGKDJ;

	public static void CMHFCBLMKEL(string DKMPBDOFJNA, Transform LBAGFFMFJLC, bool JLNGPLPGIEM = false)
	{
		if ((JLNGPLPGIEM || Application.isPlaying) && !CLKMPNNGKDJ)
		{
			Debug.LogWarning(DKMPBDOFJNA, LBAGFFMFJLC);
			CLKMPNNGKDJ = true;
		}
	}

	public static void CMHFCBLMKEL(string DKMPBDOFJNA, OIJKDMLHDOL EGGMLHAMKEM, bool JLNGPLPGIEM = false)
	{
		if ((JLNGPLPGIEM || Application.isPlaying) && !CLKMPNNGKDJ)
		{
			EGGMLHAMKEM?.Invoke(DKMPBDOFJNA);
			CLKMPNNGKDJ = true;
		}
	}
}
