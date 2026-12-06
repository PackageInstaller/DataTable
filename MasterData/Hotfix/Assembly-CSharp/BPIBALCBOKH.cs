using UnityEngine;

internal sealed class BPIBALCBOKH : BOKOLBABACJ
{
	private readonly Transform JKGCGJEILDL;

	private bool GLCPHAIKIEP;

	private Quaternion DKKOKIEEBCN = Quaternion.identity;

	private Quaternion AOOIHOGCEGP = Quaternion.identity;

	private float PAGMLHMNMDJ;

	private float JHGIAHHGBBL;

	public bool KINOJJOCFGE => GLCPHAIKIEP;

	public BPIBALCBOKH(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (GLCPHAIKIEP)
		{
			PAGMLHMNMDJ += PHLIBECGKMO;
			float num = ((JHGIAHHGBBL > 0f) ? Mathf.Clamp01(PAGMLHMNMDJ / JHGIAHHGBBL) : 1f);
			JKGCGJEILDL.rotation = Quaternion.Slerp(DKKOKIEEBCN, AOOIHOGCEGP, num);
			if (num >= 1f)
			{
				GLCPHAIKIEP = false;
			}
		}
	}

	public bool Start(Vector3 MHDKOBCLCNH, float MKLGCENPBKL)
	{
		DKKOKIEEBCN = JKGCGJEILDL.rotation;
		AOOIHOGCEGP = Quaternion.LookRotation(MHDKOBCLCNH);
		JHGIAHHGBBL = ((MKLGCENPBKL > 0f) ? MKLGCENPBKL : 0.2f);
		PAGMLHMNMDJ = 0f;
		GLCPHAIKIEP = true;
		return true;
	}

	public void OOAKAOGIKNM()
	{
		if (GLCPHAIKIEP)
		{
			GLCPHAIKIEP = false;
			if (JKGCGJEILDL != null)
			{
				JKGCGJEILDL.rotation = AOOIHOGCEGP;
			}
		}
	}

	public void OFCHJEBIIKP()
	{
		GLCPHAIKIEP = false;
	}
}
