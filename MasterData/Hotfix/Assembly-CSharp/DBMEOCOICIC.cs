using LogEngine;
using UnityEngine;

internal class DBMEOCOICIC : FEFMLDCIBJL
{
	public readonly uint OMPKIALFHKL;

	public readonly uint NJAPFKJDJBP;

	public readonly uint JOKKKHBODBM;

	public readonly float IFBDMEPLPOL;

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		MJDBCJAFDFE.CGPPNGDIHIG cGPPNGDIHIG = (MJDBCJAFDFE.CGPPNGDIHIG)LDEKBANOCEF;
		if (OMPKIALFHKL != cGPPNGDIHIG.GLMHFKJLMDP)
		{
			return false;
		}
		int num = cGPPNGDIHIG.DJNFPLOFLIE;
		if (NJAPFKJDJBP != num)
		{
			return false;
		}
		float num2 = cGPPNGDIHIG.FFOCAJJHHKB;
		if (JOKKKHBODBM == 1)
		{
			if (Mathf.Approximately(IFBDMEPLPOL, num2))
			{
				return base.BKOOEELFODE(LDEKBANOCEF);
			}
			return false;
		}
		if (JOKKKHBODBM == 2)
		{
			float num3 = num2 / cGPPNGDIHIG.BCFDPBHBALF;
			float num4 = IFBDMEPLPOL / 100f;
			if (num4 < 0f && num3 < 0f)
			{
				if (num3 < num4)
				{
					return base.BKOOEELFODE(LDEKBANOCEF);
				}
				return false;
			}
			if (num4 >= 0f && num3 >= 0f)
			{
				if (num3 > num4)
				{
					return base.BKOOEELFODE(LDEKBANOCEF);
				}
				return false;
			}
			return false;
		}
		LoggerHelper.Error("未定义的解析类型!");
		return false;
	}

	public DBMEOCOICIC(uint BKKFAHBKMGN, uint GLMHFKJLMDP, uint DJNFPLOFLIE, uint IJNMPJMBJIF, float GMMEHLDKOPF, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		OMPKIALFHKL = GLMHFKJLMDP;
		NJAPFKJDJBP = DJNFPLOFLIE;
		JOKKKHBODBM = IJNMPJMBJIF;
		IFBDMEPLPOL = GMMEHLDKOPF;
	}
}
