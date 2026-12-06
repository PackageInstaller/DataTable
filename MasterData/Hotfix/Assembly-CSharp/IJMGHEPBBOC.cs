using CommonFrameWork;
using UnityEngine;

public class IJMGHEPBBOC : global::AHAAAPDFHHJ<GLMCJCODMGN>
{
	private float AMBHKNMEEOP;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		AMBHKNMEEOP -= Time.deltaTime;
		if (AMBHKNMEEOP <= 0f)
		{
			KIKIGOOBEJP();
		}
	}

	public IJMGHEPBBOC(MLGCBFDMNPA LBAGFFMFJLC)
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
		Vector3 zero = Vector3.zero;
		int num = 0;
		foreach (long item in IAMNDCLKDIB.NBEKOOOAADI)
		{
			GAAJGCNDHEC gAAJGCNDHEC = PEIMNEINELE.NAGCHEHLIDE.EBBJKAIHLHO(item);
			if (gAAJGCNDHEC != null)
			{
				num++;
				zero += gAAJGCNDHEC.BEGGJMADLDC;
			}
		}
		if (num > 0)
		{
			zero = new Vector3(zero.x / (float)num, 0.01f, zero.z / (float)num);
			AMBHKNMEEOP = PEIMNEINELE.NKGFNBPBCGI<GHGIAPGPBJC>().FLNBBLJHJOG(zero);
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(221032u, zero, AMBHKNMEEOP);
		}
		else
		{
			KIKIGOOBEJP();
		}
	}
}
