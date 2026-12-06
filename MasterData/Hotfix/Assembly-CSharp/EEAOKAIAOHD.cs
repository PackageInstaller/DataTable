using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class EEAOKAIAOHD : ANKGNOJFCMD
{
	private string CKIMDIAEOPF;

	private float GCHPIJEDOGD;

	private Vector3? GAOPDDANJBN;

	public override bool JPGGJIDOMLD(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		base.JPGGJIDOMLD(EBMBKEMFICN, CADAAEOBODM);
		if (!(EBMBKEMFICN is OCGAJBLMNAC))
		{
			return false;
		}
		float num = HLOFELBABKB.LFJCBBNFKIB(CKIMDIAEOPF, new List<JMKLFMHKNJN> { EBMBKEMFICN }, CADAAEOBODM) * 0.01f;
		if (EBMBKEMFICN is NDJJBNPAELA)
		{
			Vector3 position = EBMBKEMFICN.NPOBPNMFFBB.position;
			if (GAOPDDANJBN.HasValue)
			{
				GCHPIJEDOGD += Vector3.Distance(GAOPDDANJBN.Value, position);
			}
			GAOPDDANJBN = position;
			if (GCHPIJEDOGD >= num)
			{
				GCHPIJEDOGD = 0f;
				return true;
			}
			return false;
		}
		IKNOOOPANME iKNOOOPANME = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK;
		if (iKNOOOPANME.NMFCFAHDOHL - GCHPIJEDOGD >= num)
		{
			GCHPIJEDOGD = iKNOOOPANME.NMFCFAHDOHL;
			return true;
		}
		return false;
	}

	public override void DBLNKDNPLBF(LKBAIMDPCLA LJMABNJLPNL)
	{
		base.DBLNKDNPLBF(LJMABNJLPNL);
		CKIMDIAEOPF = LJMABNJLPNL.AEHDFDFNECA;
		GCHPIJEDOGD = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.NMFCFAHDOHL;
	}
}
