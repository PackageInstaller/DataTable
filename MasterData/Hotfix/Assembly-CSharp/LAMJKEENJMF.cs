using CommonFrameWork;
using UnityEngine;

public class LAMJKEENJMF : ANKGNOJFCMD
{
	private const float LIGBEMIJAOG = 0.0001f;

	private bool JOFCHENFLOP;

	private Vector3? GAOPDDANJBN;

	public override bool JPGGJIDOMLD(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		base.JPGGJIDOMLD(EBMBKEMFICN, CADAAEOBODM);
		if (!(EBMBKEMFICN is OCGAJBLMNAC))
		{
			return false;
		}
		bool flag;
		if (EBMBKEMFICN is NDJJBNPAELA)
		{
			Vector3 position = EBMBKEMFICN.NPOBPNMFFBB.position;
			flag = GAOPDDANJBN.HasValue && (position - GAOPDDANJBN.Value).sqrMagnitude >= 9.999999E-09f;
			GAOPDDANJBN = position;
		}
		else
		{
			flag = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().EFPNBPBHJCG().JHHHDCHKCDI.normalized.magnitude >= 0.0001f;
		}
		if (!flag)
		{
			JOFCHENFLOP = true;
			return false;
		}
		if (JOFCHENFLOP)
		{
			JOFCHENFLOP = false;
			return true;
		}
		return false;
	}
}
