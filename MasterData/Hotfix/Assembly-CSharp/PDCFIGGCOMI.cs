using System.Collections.Generic;
using GPUGrass;
using UnityEngine;

public class PDCFIGGCOMI
{
	public InteractiveGrassCamera NBKOHMKKJII;

	private bool HBEMINHNHFF;

	private HashSet<GameObject> LPPOPNCPFKM;

	private static PDCFIGGCOMI HIBKCGELMJI;

	public static PDCFIGGCOMI IMEHFOJFKKB => HIBKCGELMJI ?? (HIBKCGELMJI = new PDCFIGGCOMI());

	public void CAIICJCDAAB(GameObject BPNAMLNEDMJ)
	{
		LPPOPNCPFKM?.Remove(BPNAMLNEDMJ);
		NMBHDNFJGPC(FPJGNJCNGGO());
	}

	public void NMBHDNFJGPC(bool DOPNDNCHIAB)
	{
		if (NBKOHMKKJII != null)
		{
			NBKOHMKKJII.NMBHDNFJGPC(DOPNDNCHIAB);
		}
	}

	public PDCFIGGCOMI()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LPGHBBNLIFA(GameObject IIHMKDNGOAA)
	{
		if (!HBEMINHNHFF)
		{
			HBEMINHNHFF = true;
			GameObject gameObject = new GameObject("InteractiveGrassCamera");
			gameObject.transform.parent = IIHMKDNGOAA.transform;
			NBKOHMKKJII = gameObject.AddComponent<InteractiveGrassCamera>();
			BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
			if (bDMBBEEBBJP != null && bDMBBEEBBJP.DIMLPEDMIBI.MPLBMOBPADA(out var BPNAMLNEDMJ))
			{
				ANOPBEOKMPD(BPNAMLNEDMJ.transform);
			}
			LPPOPNCPFKM = new HashSet<GameObject>();
		}
	}

	public void HOBMJCCKICP(GameObject BPNAMLNEDMJ)
	{
		LPPOPNCPFKM?.Add(BPNAMLNEDMJ);
		NMBHDNFJGPC(FPJGNJCNGGO());
	}

	public void ANOPBEOKMPD(Transform NEGMCBGMPEN)
	{
		if (NBKOHMKKJII != null)
		{
			NBKOHMKKJII.followTarget = NEGMCBGMPEN;
		}
	}

	public bool FPJGNJCNGGO()
	{
		HashSet<GameObject> lPPOPNCPFKM = LPPOPNCPFKM;
		if (lPPOPNCPFKM == null)
		{
			return false;
		}
		return lPPOPNCPFKM.Count > 0;
	}

	public void GCOIBHGFMOC()
	{
		HBEMINHNHFF = false;
		LPPOPNCPFKM = null;
		HIBKCGELMJI = null;
	}
}
