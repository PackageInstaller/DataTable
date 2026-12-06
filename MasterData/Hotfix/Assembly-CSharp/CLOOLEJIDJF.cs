using UnityEngine;

internal sealed class CLOOLEJIDJF
{
	internal const float BOEJHNJJIOB = 0.5f;

	internal const float NNNCGCLALKN = 0.2f;

	private const float KEGAJJGPHGP = 0.35f;

	private float NMMACMLCILO = float.NegativeInfinity;

	public void GGMBBFPLMHH()
	{
		NMMACMLCILO = float.NegativeInfinity;
	}

	public static bool HBPNECPGCHD(AALDJFEKHMN BCEIOAPBEGC, Vector3 DAGIGOHFAGF, out Vector3 HPDLHDNJNPA)
	{
		HPDLHDNJNPA = DAGIGOHFAGF;
		if (BCEIOAPBEGC == null || BCEIOAPBEGC.AIFJKBDLMPD(DAGIGOHFAGF) || !BCEIOAPBEGC.HPLPPAJFJEK(DAGIGOHFAGF, 0.5f, out var GHOPEGKKGML) || !DJDBNAGEPEI(DAGIGOHFAGF, GHOPEGKKGML) || !BCEIOAPBEGC.HNAACBOKIOL(DAGIGOHFAGF, GHOPEGKKGML))
		{
			return false;
		}
		HPDLHDNJNPA = GHOPEGKKGML;
		return true;
	}

	private static bool DJDBNAGEPEI(Vector3 DAGIGOHFAGF, Vector3 HPDLHDNJNPA)
	{
		Vector3 vector = HPDLHDNJNPA - DAGIGOHFAGF;
		if (vector.sqrMagnitude <= 0.25f)
		{
			return Mathf.Abs(vector.y) <= 0.2f;
		}
		return false;
	}

	public bool LBBJNGIIHJG(AALDJFEKHMN BCEIOAPBEGC, Vector3 DAGIGOHFAGF, float NPCCFMGCDCI, out Vector3 PDKDFEABEKI)
	{
		PDKDFEABEKI = DAGIGOHFAGF;
		if (BCEIOAPBEGC == null || NPCCFMGCDCI < NMMACMLCILO)
		{
			return false;
		}
		NMMACMLCILO = NPCCFMGCDCI + 0.35f;
		BCEIOAPBEGC.MNJMLNNGHEL(EOODBPBMAJJ: true);
		if (!HBPNECPGCHD(BCEIOAPBEGC, DAGIGOHFAGF, out var HPDLHDNJNPA) || !BCEIOAPBEGC.PEPOEEFCCBH(HPDLHDNJNPA) || !BCEIOAPBEGC.KKPGGMDKBDO(HPDLHDNJNPA, 0.01f))
		{
			return false;
		}
		PDKDFEABEKI = HPDLHDNJNPA;
		return true;
	}
}
