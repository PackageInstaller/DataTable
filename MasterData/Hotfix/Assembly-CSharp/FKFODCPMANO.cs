using System;
using System.Collections.Generic;

public class FKFODCPMANO
{
	public Action DBCEDAALKHO;

	private (bool, int, int) GKAJGGPDEPI;

	private (bool, int, int) CIHOBLAFLGL;

	private HashSet<(int, int)> CJGGMGEDAPJ = new HashSet<(int, int)>();

	public bool IFJABGMAMOB(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		return CJGGMGEDAPJ.Contains((MDLJCPCEJCM, JNMGEKPDOCF));
	}

	private bool KJJNHIIJINK(int MDLJCPCEJCM, int DMDHHKAKIGL, int KLCPEBDGJAM)
	{
		CJGGMGEDAPJ.Add((MDLJCPCEJCM, DMDHHKAKIGL));
		return true;
	}

	public void FMGBEOFMIDM(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		if (CIHOBLAFLGL.Item1 || !GKAJGGPDEPI.Item1)
		{
			CPGPNMCLCGB();
			GKAJGGPDEPI.Item1 = true;
			GKAJGGPDEPI.Item2 = MDLJCPCEJCM;
			GKAJGGPDEPI.Item3 = DMDHHKAKIGL;
			CIHOBLAFLGL.Item1 = false;
		}
		else if (GKAJGGPDEPI.Item1)
		{
			CIHOBLAFLGL.Item1 = true;
			CIHOBLAFLGL.Item2 = MDLJCPCEJCM;
			CIHOBLAFLGL.Item3 = DMDHHKAKIGL;
			LCBJGMOIOKN();
		}
	}

	private void LCBJGMOIOKN()
	{
		if (CIHOBLAFLGL.Item1 && GKAJGGPDEPI.Item1)
		{
			DKJAJHIHMBN.GMIGHCENEKE(GKAJGGPDEPI.Item2, GKAJGGPDEPI.Item3, CIHOBLAFLGL.Item2, CIHOBLAFLGL.Item3, 0, KJJNHIIJINK);
			OOBMAFNFHCM();
		}
	}

	public void OOBMAFNFHCM()
	{
		DBCEDAALKHO?.Invoke();
	}

	public void CPGPNMCLCGB()
	{
		CJGGMGEDAPJ.Clear();
	}
}
