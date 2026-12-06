using System;
using UnityEngine;

public class GCLKFHLGHLF
{
	public static Transform EPJKGLJMPHB(Transform CBEPKGCGNMF, Transform AEGNOJDEGMA)
	{
		if (CBEPKGCGNMF == null)
		{
			return null;
		}
		if (AEGNOJDEGMA == null)
		{
			return null;
		}
		if (CBEPKGCGNMF.parent == null)
		{
			return null;
		}
		if (AEGNOJDEGMA.parent == null)
		{
			return null;
		}
		if (INBCCJFFEMA(AEGNOJDEGMA, CBEPKGCGNMF.parent))
		{
			return CBEPKGCGNMF.parent;
		}
		return EPJKGLJMPHB(CBEPKGCGNMF.parent, AEGNOJDEGMA);
	}

	public static bool INBCCJFFEMA(Transform PPJGFEAOAKE, Transform AODDFOAGLPO)
	{
		if (PPJGFEAOAKE == null)
		{
			return true;
		}
		if (AODDFOAGLPO == null)
		{
			return true;
		}
		if (PPJGFEAOAKE.parent == null)
		{
			return false;
		}
		if (PPJGFEAOAKE.parent == AODDFOAGLPO)
		{
			return true;
		}
		return INBCCJFFEMA(PPJGFEAOAKE.parent, AODDFOAGLPO);
	}

	public static UnityEngine.Object HMOCKAJEFGD(UnityEngine.Object[] IIMDABNHAKL)
	{
		for (int i = 0; i < IIMDABNHAKL.Length; i++)
		{
			for (int j = 0; j < IIMDABNHAKL.Length; j++)
			{
				if (i != j && IIMDABNHAKL[i] == IIMDABNHAKL[j])
				{
					return IIMDABNHAKL[i];
				}
			}
		}
		return null;
	}

	public static Transform EPJKGLJMPHB(Transform[] NINHNGHMLKN)
	{
		if (NINHNGHMLKN == null)
		{
			Debug.LogWarning("Transforms is null.");
			return null;
		}
		if (NINHNGHMLKN.Length == 0)
		{
			Debug.LogWarning("Transforms.Length is 0.");
			return null;
		}
		for (int i = 0; i < NINHNGHMLKN.Length; i++)
		{
			if (NINHNGHMLKN[i] == null)
			{
				return null;
			}
			if (DJPEGHCHAFK(NINHNGHMLKN[i], NINHNGHMLKN))
			{
				return NINHNGHMLKN[i];
			}
		}
		return MCBKBGJAFFF(NINHNGHMLKN[0], NINHNGHMLKN);
	}

	public static Transform MCBKBGJAFFF(Transform PPJGFEAOAKE, Transform[] NINHNGHMLKN)
	{
		if (PPJGFEAOAKE == null)
		{
			Debug.LogWarning("Transform is null.");
			return null;
		}
		if (NINHNGHMLKN == null)
		{
			Debug.LogWarning("Transforms is null.");
			return null;
		}
		if (NINHNGHMLKN.Length == 0)
		{
			Debug.LogWarning("Transforms.Length is 0.");
			return null;
		}
		if (DJPEGHCHAFK(PPJGFEAOAKE, NINHNGHMLKN))
		{
			return PPJGFEAOAKE;
		}
		if (PPJGFEAOAKE.parent == null)
		{
			return null;
		}
		return MCBKBGJAFFF(PPJGFEAOAKE.parent, NINHNGHMLKN);
	}

	public static void JEFCJDMPKFK(Transform PPJGFEAOAKE, Transform BEBJAKLBNOM, ref Transform[] GNCIPBELLEF)
	{
		if (PPJGFEAOAKE.parent != null && PPJGFEAOAKE.parent != BEBJAKLBNOM)
		{
			if (PPJGFEAOAKE.parent.position != PPJGFEAOAKE.position && PPJGFEAOAKE.parent.position != BEBJAKLBNOM.position)
			{
				Array.Resize(ref GNCIPBELLEF, GNCIPBELLEF.Length + 1);
				GNCIPBELLEF[GNCIPBELLEF.Length - 1] = PPJGFEAOAKE.parent;
			}
			JEFCJDMPKFK(PPJGFEAOAKE.parent, BEBJAKLBNOM, ref GNCIPBELLEF);
		}
	}

	public GCLKFHLGHLF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static Transform KFONHGAEDLF(Transform PPJGFEAOAKE, int CKJJBGAEJJP)
	{
		if (PPJGFEAOAKE == null)
		{
			return null;
		}
		if (PPJGFEAOAKE.parent != null)
		{
			if (PPJGFEAOAKE.parent.childCount >= CKJJBGAEJJP)
			{
				return PPJGFEAOAKE.parent;
			}
			return KFONHGAEDLF(PPJGFEAOAKE.parent, CKJJBGAEJJP);
		}
		return null;
	}

	public static bool OIIIDBMMENN(Transform PPJGFEAOAKE, Transform IIFNEBFEMAN)
	{
		if (PPJGFEAOAKE == IIFNEBFEMAN)
		{
			return true;
		}
		Transform[] componentsInChildren = PPJGFEAOAKE.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] == IIFNEBFEMAN)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NNALEPLCMOB(Transform[] MNDEJEILIJC)
	{
		for (int i = 1; i < MNDEJEILIJC.Length; i++)
		{
			if (!INBCCJFFEMA(MNDEJEILIJC[i], MNDEJEILIJC[i - 1]))
			{
				return false;
			}
		}
		return true;
	}

	public static bool DJPEGHCHAFK(Transform PPJGFEAOAKE, Transform[] NINHNGHMLKN)
	{
		if (PPJGFEAOAKE == null)
		{
			Debug.LogWarning("Transform is null.");
			return false;
		}
		for (int i = 0; i < NINHNGHMLKN.Length; i++)
		{
			if (NINHNGHMLKN[i] == null)
			{
				Debug.Log("Transforms[" + i + "] is null.");
				return false;
			}
			if (!INBCCJFFEMA(NINHNGHMLKN[i], PPJGFEAOAKE) && NINHNGHMLKN[i] != PPJGFEAOAKE)
			{
				return false;
			}
		}
		return true;
	}
}
