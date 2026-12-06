using UnityEngine;

public static class NFBBJACLPLD
{
	private const float CFJEPJLJENK = 0.001f;

	public static float ODMAMKKKMPK(Vector3 IHLNJHCCDAB, float PMCGHKDPNBO)
	{
		float num = IHLNJHCCDAB.magnitude;
		if (num <= 0.001f)
		{
			num = Mathf.Max(0f, PMCGHKDPNBO);
		}
		return num;
	}

	public static Vector3 EPINAOGMENO(Vector3 IHLNJHCCDAB, Vector3 MAFGBGEHLBJ, float PMCGHKDPNBO)
	{
		MAFGBGEHLBJ.y = 0f;
		if (MAFGBGEHLBJ.sqrMagnitude <= 1.0000001E-06f)
		{
			return Vector3.zero;
		}
		return MAFGBGEHLBJ.normalized * ODMAMKKKMPK(IHLNJHCCDAB, PMCGHKDPNBO);
	}
}
