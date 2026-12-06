using UnityEngine;

public class CGJJONKMHHE : DAKMALAAHCL
{
	private BattleAttackArrow[] OGCJKDAGFHP;

	private LineRenderer[] AOJOKKEJJDM;

	public override void KBIEPEIGKDF(float GCNNILCAMAF, MHBCEFDFAKJ OEHBJHOIKDN)
	{
		for (int i = 0; i < OGCJKDAGFHP.Length; i++)
		{
			OGCJKDAGFHP[i].LPGHBBNLIFA(OEHBJHOIKDN.IHELOPKHICE.position, OEHBJHOIKDN.KMGLONODFKG.position, AOJOKKEJJDM[i]);
		}
	}

	public CGJJONKMHHE(LineRenderer[] CEFMPIPBKEE, MHBCEFDFAKJ OEHBJHOIKDN)
		: base(OEHBJHOIKDN)
	{
		AOJOKKEJJDM = CEFMPIPBKEE;
		OGCJKDAGFHP = new BattleAttackArrow[CEFMPIPBKEE.Length];
		for (int i = 0; i < CEFMPIPBKEE.Length; i++)
		{
			OGCJKDAGFHP[i] = CEFMPIPBKEE[i].gameObject.AddComponent<BattleAttackArrow>();
			CEFMPIPBKEE[i].useWorldSpace = true;
			OGCJKDAGFHP[i].LPGHBBNLIFA(OEHBJHOIKDN.PKILCFJLIDB, OEHBJHOIKDN.JGHHIKAGEDC, CEFMPIPBKEE[i]);
		}
	}
}
