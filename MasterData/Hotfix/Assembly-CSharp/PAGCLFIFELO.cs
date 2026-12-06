using LogEngine;

internal class PAGCLFIFELO : FEFMLDCIBJL
{
	public readonly uint NJAPFKJDJBP;

	public readonly uint JOKKKHBODBM;

	public readonly float EPNLOMLHANN;

	public readonly float GILJCABHHDL;

	public PAGCLFIFELO(uint BKKFAHBKMGN, uint DJNFPLOFLIE, uint IJNMPJMBJIF, float OOCLKNAEDCK, float ILDEBEKHMED, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		NJAPFKJDJBP = DJNFPLOFLIE;
		JOKKKHBODBM = IJNMPJMBJIF;
		EPNLOMLHANN = OOCLKNAEDCK;
		GILJCABHHDL = ILDEBEKHMED;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		MJDBCJAFDFE.CGPPNGDIHIG cGPPNGDIHIG = (MJDBCJAFDFE.CGPPNGDIHIG)LDEKBANOCEF;
		int num = cGPPNGDIHIG.DJNFPLOFLIE;
		if (NJAPFKJDJBP != num)
		{
			return false;
		}
		float num2 = cGPPNGDIHIG.FFOCAJJHHKB;
		if (JOKKKHBODBM == 1)
		{
			if (GILJCABHHDL == 0f)
			{
				if (num2 >= EPNLOMLHANN)
				{
					return base.BKOOEELFODE(LDEKBANOCEF);
				}
				return false;
			}
			if (num2 >= EPNLOMLHANN && num2 <= GILJCABHHDL)
			{
				return base.BKOOEELFODE(LDEKBANOCEF);
			}
			return false;
		}
		if (JOKKKHBODBM == 2)
		{
			float num3 = num2 / cGPPNGDIHIG.BCFDPBHBALF;
			if (GILJCABHHDL == 0f)
			{
				if (num3 >= EPNLOMLHANN)
				{
					return base.BKOOEELFODE(LDEKBANOCEF);
				}
				return false;
			}
			if (num3 >= EPNLOMLHANN)
			{
				return base.BKOOEELFODE(LDEKBANOCEF);
			}
			return false;
		}
		LoggerHelper.Error("未定义的解析类型!");
		return false;
	}
}
