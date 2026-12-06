using CommonFrameWork;
using UnityEngine;

public class EMOLFIFIODH : global::AHAAAPDFHHJ<KJKCGFJBJJM>
{
	private float HANPKNHMLMP;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		HANPKNHMLMP -= Time.deltaTime;
		if (HANPKNHMLMP <= 0f)
		{
			KIKIGOOBEJP();
		}
	}

	public EMOLFIFIODH(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			KIKIGOOBEJP();
			return;
		}
		HANPKNHMLMP = 0f;
		int num = 0;
		foreach (long item in IAMNDCLKDIB.NBEKOOOAADI)
		{
			GAAJGCNDHEC gAAJGCNDHEC = PEIMNEINELE.NAGCHEHLIDE.EBBJKAIHLHO(item);
			if (gAAJGCNDHEC != null)
			{
				num++;
				HANPKNHMLMP += (float)gAAJGCNDHEC.DMLAAAJAFLL.BPFJLKNCMDP / 60f;
			}
		}
		if (num > 0)
		{
			HANPKNHMLMP /= num;
		}
		else
		{
			KIKIGOOBEJP();
		}
	}
}
