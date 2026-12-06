using UnityEngine;

public static class ALMJMCHMEGB
{
	public static float FCGCAEFJEJL(float FMFFNMBAOLB, LGKMAACCKOO CDIPFANGEPI)
	{
		FMFFNMBAOLB = Mathf.Max(0f, FMFFNMBAOLB);
		if (!MJNGHJNAMPL(CDIPFANGEPI, out var DDGNMKAKPDI))
		{
			return FMFFNMBAOLB;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return FMFFNMBAOLB;
		}
		float num = nOIBENINIII.EMNDFIBKDBE(DDGNMKAKPDI);
		return FMFFNMBAOLB * Mathf.Max(0f, 1f + num);
	}

	public static float FCGCAEFJEJL(CMEANPILAEG OEDJAIAEONJ)
	{
		if (OEDJAIAEONJ == null)
		{
			return 0f;
		}
		return FCGCAEFJEJL(OEDJAIAEONJ.HKBKMKOIBMD, (LGKMAACCKOO)OEDJAIAEONJ.PAPJDGEPNMB);
	}

	public static float FCGCAEFJEJL(uint KOKKEMABOMA)
	{
		return FCGCAEFJEJL((KOKKEMABOMA != 0) ? LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA) : null);
	}

	private static bool MJNGHJNAMPL(LGKMAACCKOO CDIPFANGEPI, out KPNIDJECOML DDGNMKAKPDI)
	{
		switch (CDIPFANGEPI)
		{
		case LGKMAACCKOO.EsBullet:
			DDGNMKAKPDI = KPNIDJECOML.BulletWeightBoostRatio;
			return true;
		case LGKMAACCKOO.EsEquipment:
			DDGNMKAKPDI = KPNIDJECOML.EquipWeightBoostRatio;
			return true;
		case LGKMAACCKOO.EsWeaponMod:
			DDGNMKAKPDI = KPNIDJECOML.ModWeightBoostRatio;
			return true;
		case LGKMAACCKOO.EsRecover:
		case LGKMAACCKOO.EsRecover2:
			DDGNMKAKPDI = KPNIDJECOML.RecoverWeightBoostRatio;
			return true;
		default:
			DDGNMKAKPDI = KPNIDJECOML.None;
			return false;
		}
	}
}
