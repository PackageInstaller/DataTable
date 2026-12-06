using System.Collections.Generic;
using UnityEngine;

public struct PLAEFLMKLHH : BLLPIEFJJOM
{
	public enum NGABJBBIFMJ
	{
		Box,
		Sphere
	}

	private bool CFACBHFGIJJ;

	public float KKLLNAOJDIL;

	public Vector3 OEKBDIEELED;

	public bool ECCIJLBBHKB;

	public Vector3 MICLJJNHJEA;

	public NGABJBBIFMJ PAPJDGEPNMB;

	public Collider NKCJNFGJHHH(GameObject BPNAMLNEDMJ)
	{
		return GEGELDJIGAF.NKCJNFGJHHH(BPNAMLNEDMJ, this);
	}

	public bool AFFJPPPMDLD()
	{
		return CFACBHFGIJJ;
	}

	public static PLAEFLMKLHH GOLLAPGMFDH(Vector3 KKLLNAOJDIL)
	{
		return new PLAEFLMKLHH
		{
			CFACBHFGIJJ = true,
			ECCIJLBBHKB = true,
			MICLJJNHJEA = KKLLNAOJDIL,
			PAPJDGEPNMB = NGABJBBIFMJ.Box
		};
	}

	public static List<PLAEFLMKLHH> IBGFACPMFCM(KCEHGCGKGFO IIHMHEMIEPJ, bool ECCIJLBBHKB)
	{
		Bounds[] iEIKAMHPCHI = IIHMHEMIEPJ.IEIKAMHPCHI;
		if (iEIKAMHPCHI == null || iEIKAMHPCHI.Length == 0)
		{
			return null;
		}
		List<PLAEFLMKLHH> list = new List<PLAEFLMKLHH>();
		Bounds[] array = iEIKAMHPCHI;
		for (int i = 0; i < array.Length; i++)
		{
			Bounds bounds = array[i];
			if (ECCIJLBBHKB || !((double)bounds.size.x <= 0.0001) || !((double)bounds.size.z <= 0.0001) || !((double)bounds.size.y <= 0.0001))
			{
				list.Add(new PLAEFLMKLHH
				{
					CFACBHFGIJJ = true,
					ECCIJLBBHKB = ECCIJLBBHKB,
					MICLJJNHJEA = bounds.size,
					OEKBDIEELED = bounds.center,
					PAPJDGEPNMB = NGABJBBIFMJ.Box
				});
			}
		}
		return list;
	}

	public static PLAEFLMKLHH BNHIEDGJHCK(float KKLLNAOJDIL)
	{
		return new PLAEFLMKLHH
		{
			CFACBHFGIJJ = (KKLLNAOJDIL > 0f),
			ECCIJLBBHKB = false,
			KKLLNAOJDIL = KKLLNAOJDIL,
			PAPJDGEPNMB = NGABJBBIFMJ.Sphere
		};
	}

	public static PLAEFLMKLHH LAOPMFEFOMO(float KKLLNAOJDIL)
	{
		return new PLAEFLMKLHH
		{
			CFACBHFGIJJ = true,
			ECCIJLBBHKB = true,
			KKLLNAOJDIL = KKLLNAOJDIL,
			PAPJDGEPNMB = NGABJBBIFMJ.Sphere
		};
	}
}
