using CommonFrameWork;
using UnityEngine;

public static class CFCOGMBGBAD
{
	public static Bounds KEKOHFNFHLG(this BDMBBEEBBJP PGPDAGKFFGK)
	{
		if (PGPDAGKFFGK.HKIKDMDEPNM())
		{
			Bounds result = PGPDAGKFFGK.EECLMFDFDOC.OMONPKEONDC.ADDNADGCNDN;
			result.center += PGPDAGKFFGK.COAJIAIFHLN.NNIKPDKALCI;
			return result;
		}
		return new Bounds(PGPDAGKFFGK.COAJIAIFHLN.NNIKPDKALCI, new Vector3(PGPDAGKFFGK.KKLLNAOJDIL, PGPDAGKFFGK.KKLLNAOJDIL, PGPDAGKFFGK.KKLLNAOJDIL));
	}

	public static bool PHJHEIIEMCC(HBNAENDIDKG FHGMPJGHKJF)
	{
		string value = Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(FHGMPJGHKJF, 0u);
		if (string.IsNullOrEmpty(FHGMPJGHKJF.EIGPALCHFJA) || string.IsNullOrEmpty(value))
		{
			return false;
		}
		return true;
	}

	public static bool FADDPAHOPEG(Bounds DFADCJIPDON, Vector3 HIBJHKBGELE, float FMDDONDECMJ)
	{
		Vector2 vector = new Vector2(Mathf.Abs(DFADCJIPDON.max.x - DFADCJIPDON.center.x), Mathf.Abs(DFADCJIPDON.max.z - DFADCJIPDON.center.z));
		Vector2 vector2 = new Vector2(Mathf.Abs(HIBJHKBGELE.x - DFADCJIPDON.center.x), Mathf.Abs(HIBJHKBGELE.z - DFADCJIPDON.center.z));
		return new Vector2(Mathf.Max(0f, vector2.x - vector.x), Mathf.Max(0f, vector2.y - vector.y)).sqrMagnitude <= FMDDONDECMJ * FMDDONDECMJ;
	}

	public static bool FADDPAHOPEG(this CIDDPPHIJKJ ACCGGGPIHAM, CIDDPPHIJKJ FMDHHEJLPML)
	{
		return ACCGGGPIHAM.LAKLPDAJBDB.Intersects(FMDHHEJLPML.LAKLPDAJBDB);
	}
}
