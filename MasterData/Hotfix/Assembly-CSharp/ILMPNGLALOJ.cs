using GF2.FixedMath;
using UnityEngine;

public static class ILMPNGLALOJ
{
	private static uint GEHLKDJMOIC = 1003u;

	private static int BCPAOOAIEHO = LayerMask.GetMask("Cover", "DarkItem");

	private static RaycastHit[] NEKCDOBJNHP = new RaycastHit[6];

	public static bool MIKIACFJFOG(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (!KNOHAFAPDHF.GJOKPCGDMIF())
		{
			return false;
		}
		if (IEELGIJIDAL.EOOGFICNNAN != CCPAMCMKACC.Monster)
		{
			return false;
		}
		fix64 sqrMagnitude = fixV3.LIPKFHHPDOF(BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.OPADFCOKLIM, IEELGIJIDAL.COAJIAIFHLN.OPADFCOKLIM).sqrMagnitude;
		if (fix64.EMJMCILLGIE(sqrMagnitude, fix64.MEKONCAOKFG(FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.MODAICHDFLL.x)) && fix64.EADCAHOAADH(sqrMagnitude, fix64.MEKONCAOKFG(FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.MODAICHDFLL.y)))
		{
			return true;
		}
		return false;
	}

	public static bool HCHEADMKPHA(BDMBBEEBBJP CONEILLICCH, BDMBBEEBBJP JCECOLIPJCB)
	{
		Vector3 vector = CONEILLICCH.COAJIAIFHLN.NNIKPDKALCI + new Vector3(0f, 1.5f, 0f);
		Vector3 vector2 = JCECOLIPJCB.COAJIAIFHLN.NNIKPDKALCI + new Vector3(0f, 1.5f, 0f);
		Vector3 normalized = (vector2 - vector).normalized;
		float maxDistance = Vector3.Distance(vector, vector2);
		int num = Physics.RaycastNonAlloc(vector, normalized, NEKCDOBJNHP, maxDistance, BCPAOOAIEHO);
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = NEKCDOBJNHP[i];
			GameObject gameObject = raycastHit.collider.gameObject;
			if (!raycastHit.collider.isTrigger && !CONEILLICCH.DIMLPEDMIBI.KEDJINKIKOB.PAPODDHCLEB(gameObject) && !JCECOLIPJCB.DIMLPEDMIBI.KEDJINKIKOB.PAPODDHCLEB(gameObject))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HCHEADMKPHA(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		CONEILLICCH = new Vector3(CONEILLICCH.x, CONEILLICCH.y + 1.5f, CONEILLICCH.z);
		JCECOLIPJCB = new Vector3(JCECOLIPJCB.x, JCECOLIPJCB.y + 1.5f, JCECOLIPJCB.z);
		RaycastHit hitInfo;
		return Physics.Linecast(CONEILLICCH, JCECOLIPJCB, out hitInfo, BCPAOOAIEHO);
	}

	public static bool HEEDAMINGKC(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG((BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI - IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI).sqrMagnitude), fix64.EPKDOJLJKKD(FPBFKNMHPJF.HJDOGMMOIGF.BBBOABGFFOG, FPBFKNMHPJF.HJDOGMMOIGF.BBBOABGFFOG)))
		{
			return true;
		}
		return false;
	}

	public static bool ECCEKPPPDPC(BDMBBEEBBJP IEELGIJIDAL)
	{
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		DCOPJKFLJHO dataById = LKPKEOCIFAI.NFIFMGAHMGD.GetDataById(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
		if (dataById.BOEJAMKHIJG != 0)
		{
			float num = (float)dataById.BOEJAMKHIJG * 0.01f;
			if ((bDMBBEEBBJP.COAJIAIFHLN.NNIKPDKALCI - IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI).sqrMagnitude < num * num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool AMGPOGCOGAF(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (!KNOHAFAPDHF.GJOKPCGDMIF())
		{
			return false;
		}
		if (IEELGIJIDAL.EOOGFICNNAN != CCPAMCMKACC.Monster)
		{
			return false;
		}
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		Vector3 normalized = (IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI - bDMBBEEBBJP.COAJIAIFHLN.NNIKPDKALCI).normalized;
		Vector3 rhs = Quaternion.Euler(0f, IEELGIJIDAL.COAJIAIFHLN.DHGMFPJDFNG, 0f) * Vector3.forward;
		return Vector3.Dot(normalized, rhs) > 0f;
	}

	public static bool NDFPDEFOCNE(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (!IEELGIJIDAL.JCMHAHPPFIJ())
		{
			return false;
		}
		if (IEELGIJIDAL.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		GPMHFKHJACI gPMHFKHJACI = FPBFKNMHPJF.HJDOGMMOIGF;
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		fix64 fix65 = fix64.MEKONCAOKFG(gPMHFKHJACI.CPBCCELOMJJ.JMJGDAGECHD(GEHLKDJMOIC));
		if (fix64.FNCJFNAMCBH(DMAIBPDOCDD.CNEGNMJOJDI.FMAOECIGFBO(bDMBBEEBBJP, IEELGIJIDAL), fix64.EPKDOJLJKKD(fix65, fix65)))
		{
			return false;
		}
		bool flag = false;
		flag = ((!KNOHAFAPDHF.GJOKPCGDMIF()) ? BADMHDJFNBB.CJBMJJNCALG(bDMBBEEBBJP, IEELGIJIDAL) : HCHEADMKPHA(bDMBBEEBBJP, IEELGIJIDAL));
		return !flag;
	}

	public static bool POCEIECCAEL(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (!KNOHAFAPDHF.GJOKPCGDMIF())
		{
			return false;
		}
		if (IEELGIJIDAL.EOOGFICNNAN != CCPAMCMKACC.Monster)
		{
			return false;
		}
		return BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover);
	}
}
