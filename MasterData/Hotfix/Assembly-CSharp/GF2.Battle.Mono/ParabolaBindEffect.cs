using UnityEngine;

namespace GF2.Battle.Mono;

public class ParabolaBindEffect : MonoBehaviour
{
	private BattleAttackArrow[] OGCJKDAGFHP;

	private LineRenderer[] AOJOKKEJJDM;

	private Transform NECHLKGKKIF;

	private Transform LGKOGNDNHKN;

	public ParabolaBindEffect()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void NPDMGKJOMDO(LineRenderer[] CEFMPIPBKEE, Transform CONEILLICCH, Transform JCECOLIPJCB)
	{
		AOJOKKEJJDM = CEFMPIPBKEE;
		OGCJKDAGFHP = new BattleAttackArrow[CEFMPIPBKEE.Length];
		for (int i = 0; i < CEFMPIPBKEE.Length; i++)
		{
			OGCJKDAGFHP[i] = CEFMPIPBKEE[i].gameObject.AddComponent<BattleAttackArrow>();
			CEFMPIPBKEE[i].useWorldSpace = true;
			OGCJKDAGFHP[i].LPGHBBNLIFA(NECHLKGKKIF.position, LGKOGNDNHKN.position, CEFMPIPBKEE[i]);
		}
		NECHLKGKKIF = CONEILLICCH;
		LGKOGNDNHKN = JCECOLIPJCB;
	}

	public void LateUpdate()
	{
		for (int i = 0; i < OGCJKDAGFHP.Length; i++)
		{
			OGCJKDAGFHP[i].LPGHBBNLIFA(NECHLKGKKIF.position, LGKOGNDNHKN.position, AOJOKKEJJDM[i]);
		}
	}
}
