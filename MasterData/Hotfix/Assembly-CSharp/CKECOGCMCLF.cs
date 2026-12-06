using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

public class CKECOGCMCLF : LBDJCGMCLHL
{
	private readonly Queue<Vector3> DJGHHHGEJAN = new Queue<Vector3>();

	private readonly List<Vector3> DPJEOLDNJDI = new List<Vector3>();

	private DarkovMonsterPatrolPathConfig.CAKKCKNAOND GDOKHMHOCKH;

	private bool LJLBNGMHLPI;

	private Vector3 HBHFGKIHAPI;

	private float OFDIONFAJEP = 2f;

	private int MMNBNONKGFB;

	public void PKBKGFGNFBL(JCKMLKBLMDJ DBLEPLELJOB)
	{
		NIJCKENBIHJ();
		DPJEOLDNJDI.Clear();
		DPJEOLDNJDI.AddRange(DBLEPLELJOB.LPKNPCOLKDJ);
		DJGHHHGEJAN.Clear();
		HBHFGKIHAPI = DBLEPLELJOB.IJDOCFBBHPN;
		foreach (Vector3 item in DPJEOLDNJDI)
		{
			DJGHHHGEJAN.Enqueue(item);
		}
		LJLBNGMHLPI = true;
		GDOKHMHOCKH = DBLEPLELJOB.FMEDOOBLOFB;
		MMNBNONKGFB = 0;
	}

	public static bool NINIMEFMFAI(int CGEDGHJHMLP, out int PEKPNJGJBBL, out bool KJHBGFCCFCE)
	{
		KJHBGFCCFCE = CGEDGHJHMLP > 0;
		PEKPNJGJBBL = Mathf.Abs(CGEDGHJHMLP) - 1;
		return CGEDGHJHMLP != 0;
	}

	public static int MAJLBPFFCML(int PEKPNJGJBBL, bool KJHBGFCCFCE)
	{
		if (!KJHBGFCCFCE)
		{
			return -(PEKPNJGJBBL + 1);
		}
		return PEKPNJGJBBL + 1;
	}

	public int DEIOEKOIKCJ()
	{
		if (DPJEOLDNJDI.Count == 0)
		{
			return 0;
		}
		if (DJGHHHGEJAN.Count > 0)
		{
			return MAJLBPFFCML(Mathf.Clamp(MMNBNONKGFB, 0, DPJEOLDNJDI.Count - 1), LJLBNGMHLPI);
		}
		switch (GDOKHMHOCKH)
		{
		case DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Once:
			return 0;
		case DarkovMonsterPatrolPathConfig.CAKKCKNAOND.PingPong:
		{
			bool flag = !LJLBNGMHLPI;
			return MAJLBPFFCML((!flag) ? (DPJEOLDNJDI.Count - 1) : 0, flag);
		}
		default:
			return MAJLBPFFCML((!LJLBNGMHLPI) ? (DPJEOLDNJDI.Count - 1) : 0, LJLBNGMHLPI);
		}
	}

	private Vector3 NKDKMLNJPND(Vector3 ACEDCBDGEDK)
	{
		Vector2 vector = Random.insideUnitCircle * OFDIONFAJEP;
		return new Vector3(ACEDCBDGEDK.x + vector.x, ACEDCBDGEDK.y, ACEDCBDGEDK.z + vector.y);
	}

	public override void NIJCKENBIHJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= checked(/*Error near IL_0008: Stack underflow*/ - /*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	public List<Vector3> HBIFFFMGIHI()
	{
		return DPJEOLDNJDI;
	}

	public void MACADBIKMJH(int CGEDGHJHMLP)
	{
		if (!NINIMEFMFAI(CGEDGHJHMLP, out var PEKPNJGJBBL, out var KJHBGFCCFCE) || DPJEOLDNJDI.Count == 0 || PEKPNJGJBBL < 0 || PEKPNJGJBBL >= DPJEOLDNJDI.Count)
		{
			return;
		}
		LJLBNGMHLPI = KJHBGFCCFCE;
		DJGHHHGEJAN.Clear();
		if (KJHBGFCCFCE)
		{
			for (int i = PEKPNJGJBBL; i < DPJEOLDNJDI.Count; i++)
			{
				DJGHHHGEJAN.Enqueue(DPJEOLDNJDI.get_Item(i));
			}
		}
		else
		{
			for (int num = PEKPNJGJBBL; num >= 0; num--)
			{
				DJGHHHGEJAN.Enqueue(DPJEOLDNJDI.get_Item(num));
			}
		}
		MMNBNONKGFB = PEKPNJGJBBL;
	}

	public bool JACDGIBKJBA()
	{
		return DPJEOLDNJDI.Count > 0;
	}

	public bool PJIEKMIFKHM(out Vector3 MNGAKMELDDN)
	{
		if (DPJEOLDNJDI.Count > 0)
		{
			if (DJGHHHGEJAN.Count == 0 && !HCMPIEIPDOG())
			{
				MNGAKMELDDN = Vector3.zero;
				return false;
			}
			MNGAKMELDDN = DJGHHHGEJAN.Dequeue();
			MMNBNONKGFB += (LJLBNGMHLPI ? 1 : (-1));
			if (GDOKHMHOCKH == DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Wander)
			{
				MNGAKMELDDN = NKDKMLNJPND(MNGAKMELDDN);
			}
			EMKDCEAOPID.FMGGODHBDBA(MNGAKMELDDN, out var DPPELIBFEDH);
			MNGAKMELDDN = DPPELIBFEDH;
			return true;
		}
		MNGAKMELDDN = Vector3.zero;
		return false;
	}

	public Vector3 NAEOPEMABGD()
	{
		return HBHFGKIHAPI;
	}

	private bool HCMPIEIPDOG()
	{
		if (DJGHHHGEJAN.Count == 0)
		{
			MHEACFPJMGH();
		}
		if (DJGHHHGEJAN.Count == 0)
		{
			return false;
		}
		return true;
	}

	public void PKBKGFGNFBL(List<Vector3> LJOKKHADJFE, DarkovMonsterPatrolPathConfig.CAKKCKNAOND BLIOPLAHJJM, Vector3 LDDLEHNHNFD)
	{
		NIJCKENBIHJ();
		DPJEOLDNJDI.Clear();
		DPJEOLDNJDI.AddRange(LJOKKHADJFE);
		DJGHHHGEJAN.Clear();
		HBHFGKIHAPI = LDDLEHNHNFD;
		foreach (Vector3 item in DPJEOLDNJDI)
		{
			DJGHHHGEJAN.Enqueue(item);
		}
		LJLBNGMHLPI = true;
		GDOKHMHOCKH = BLIOPLAHJJM;
		MMNBNONKGFB = 0;
	}

	public override void GGMBBFPLMHH()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= checked(/*Error near IL_0008: Stack underflow*/ - /*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	public bool PIMMONBHKCM()
	{
		return GDOKHMHOCKH == DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Wander;
	}

	private void MHEACFPJMGH()
	{
		switch (GDOKHMHOCKH)
		{
		case DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Once:
			return;
		case DarkovMonsterPatrolPathConfig.CAKKCKNAOND.PingPong:
			LJLBNGMHLPI = !LJLBNGMHLPI;
			break;
		}
		if (LJLBNGMHLPI)
		{
			foreach (Vector3 item in DPJEOLDNJDI)
			{
				DJGHHHGEJAN.Enqueue(item);
			}
		}
		else
		{
			for (int num = DPJEOLDNJDI.Count - 1; num >= 0; num--)
			{
				DJGHHHGEJAN.Enqueue(DPJEOLDNJDI.get_Item(num));
			}
		}
		MMNBNONKGFB = ((!LJLBNGMHLPI) ? (DPJEOLDNJDI.Count - 1) : 0);
	}
}
