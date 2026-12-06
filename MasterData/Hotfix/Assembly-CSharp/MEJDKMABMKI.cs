using System;
using UnityEngine;

internal sealed class MEJDKMABMKI : FNPDOFBLAOC
{
	private readonly Transform JKGCGJEILDL;

	private readonly BOKOLBABACJ EMGHMMDLHKD;

	private bool FGECFDNFAHM;

	private Vector3 EFOBLFABMBD;

	private float BBJNBBDJMGP;

	private Action OEILCGGNEPP;

	public bool IFAEGHIGJOI => FGECFDNFAHM;

	public bool Start(Vector3 IEELGIJIDAL, float GMLNMKJCLGK, int AAJMLJNPOFE, Action MNPGOAFAJIL)
	{
		EFOBLFABMBD = IEELGIJIDAL;
		BBJNBBDJMGP = GMLNMKJCLGK;
		OEILCGGNEPP = MNPGOAFAJIL;
		FGECFDNFAHM = true;
		return true;
	}

	private static bool ODIHIBEIMKD(Vector3 MAFGBGEHLBJ, out Vector3 OALCPDCKBIL)
	{
		MAFGBGEHLBJ.y = 0f;
		if (MAFGBGEHLBJ.sqrMagnitude <= Mathf.Epsilon)
		{
			OALCPDCKBIL = Vector3.forward;
			return false;
		}
		OALCPDCKBIL = MAFGBGEHLBJ.normalized;
		return true;
	}

	public MEJDKMABMKI(Transform IIHMKDNGOAA, BOKOLBABACJ IDBCAKBKFMN)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		EMGHMMDLHKD = IDBCAKBKFMN;
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (!FGECFDNFAHM)
		{
			return;
		}
		Vector3 position = JKGCGJEILDL.position;
		Vector3 vector = EFOBLFABMBD - position;
		float magnitude = vector.magnitude;
		float num = BBJNBBDJMGP * PHLIBECGKMO;
		if (magnitude <= 0.05f || magnitude <= num)
		{
			JKGCGJEILDL.position = EFOBLFABMBD;
			FGECFDNFAHM = false;
			Action oEILCGGNEPP = OEILCGGNEPP;
			OEILCGGNEPP = null;
			oEILCGGNEPP?.Invoke();
		}
		else
		{
			JKGCGJEILDL.position = position + vector * (num / magnitude);
			if (!EMGHMMDLHKD.KINOJJOCFGE && ODIHIBEIMKD(vector, out var OALCPDCKBIL))
			{
				float maxDegreesDelta = 540f * PHLIBECGKMO;
				JKGCGJEILDL.rotation = Quaternion.RotateTowards(JKGCGJEILDL.rotation, Quaternion.LookRotation(OALCPDCKBIL), maxDegreesDelta);
			}
		}
	}

	public void OOAKAOGIKNM()
	{
		if (FGECFDNFAHM)
		{
			FGECFDNFAHM = false;
			if (JKGCGJEILDL != null)
			{
				JKGCGJEILDL.position = EFOBLFABMBD;
			}
		}
		OEILCGGNEPP = null;
	}

	public void OFCHJEBIIKP()
	{
		FGECFDNFAHM = false;
		OEILCGGNEPP = null;
	}
}
