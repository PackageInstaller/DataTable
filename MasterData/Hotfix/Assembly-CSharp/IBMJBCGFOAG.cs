using UnityEngine;

public static class IBMJBCGFOAG
{
	public static bool PFNMOJILJGK(Vector3 AIKBEILBMJH, Transform FJLLOAMPHBK, Vector3 BBLALICCPCO, ref float MGBMEPEDDOB, float NKDPMNMCAED, float FLFFOBIOCPG, float KKLLNAOJDIL, float EJAPKFKLGAL, LayerMask BCDLGENOHEG, float CHFIHCNLLHF, out float MEEPBPJJGMN)
	{
		Vector3 origin = AIKBEILBMJH + FJLLOAMPHBK.rotation * BBLALICCPCO;
		Vector3 direction = -FJLLOAMPHBK.forward;
		bool flag = Physics.SphereCast(origin, KKLLNAOJDIL, direction, out var hitInfo, MGBMEPEDDOB, BCDLGENOHEG, QueryTriggerInteraction.Ignore);
		if (flag)
		{
			MEEPBPJJGMN = Mathf.Clamp(hitInfo.distance - EJAPKFKLGAL, CHFIHCNLLHF, FLFFOBIOCPG);
			return flag;
		}
		MGBMEPEDDOB = Mathf.Clamp(MGBMEPEDDOB, NKDPMNMCAED, FLFFOBIOCPG);
		MEEPBPJJGMN = MGBMEPEDDOB;
		return flag;
	}

	public static float FHKKIMJMMHI(float PHPEJLOPMMA, float MGBMEPEDDOB, bool EPECMGOLKOD, float OFFFOODPIIK)
	{
		if ((PHPEJLOPMMA > MGBMEPEDDOB) & EPECMGOLKOD)
		{
			return MGBMEPEDDOB;
		}
		return Mathf.Lerp(PHPEJLOPMMA, MGBMEPEDDOB, Time.deltaTime * OFFFOODPIIK);
	}
}
