using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GFACIKFBEJE : ANKGNOJFCMD
{
	private const float LIGBEMIJAOG = 0.0001f;

	private string KNFBDFHDKGL;

	private float KNHPEMHFGDA = -1f;

	private Vector3? GAOPDDANJBN;

	public override void DBLNKDNPLBF(LKBAIMDPCLA LJMABNJLPNL)
	{
		base.DBLNKDNPLBF(LJMABNJLPNL);
		KNFBDFHDKGL = LJMABNJLPNL.AEHDFDFNECA;
	}

	public override bool JPGGJIDOMLD(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		base.JPGGJIDOMLD(EBMBKEMFICN, CADAAEOBODM);
		if (!(EBMBKEMFICN is OCGAJBLMNAC))
		{
			return false;
		}
		BHBIIJMJMKO bHBIIJMJMKO = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL();
		bool flag;
		if (EBMBKEMFICN is NDJJBNPAELA)
		{
			Vector3 position = EBMBKEMFICN.NPOBPNMFFBB.position;
			flag = GAOPDDANJBN.HasValue && (position - GAOPDDANJBN.Value).sqrMagnitude >= 9.999999E-09f;
			GAOPDDANJBN = position;
		}
		else
		{
			flag = bHBIIJMJMKO.EFPNBPBHJCG().JHHHDCHKCDI.normalized.magnitude >= 0.0001f;
		}
		if (flag)
		{
			KNHPEMHFGDA = bHBIIJMJMKO.BFJKDNOCHND.JGHCNOIJIKK;
			return false;
		}
		if (KNHPEMHFGDA < 0f)
		{
			KNHPEMHFGDA = bHBIIJMJMKO.BFJKDNOCHND.JGHCNOIJIKK;
		}
		float num = HLOFELBABKB.LFJCBBNFKIB(KNFBDFHDKGL, new List<JMKLFMHKNJN> { EBMBKEMFICN }, CADAAEOBODM);
		if (bHBIIJMJMKO.BFJKDNOCHND.JGHCNOIJIKK - KNHPEMHFGDA >= num)
		{
			KNHPEMHFGDA = bHBIIJMJMKO.BFJKDNOCHND.JGHCNOIJIKK;
			return true;
		}
		return false;
	}
}
