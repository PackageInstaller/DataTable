using UnityEngine;

public class MJACACBIPOE
{
	public float GKJHILLGPPJ = 0.5f;

	public float IAIHELLFFBM = 0.8f;

	private bool MDGMOALONOI;

	private Vector2 HFKBKALLGJK;

	public bool AEKKIFDNCHB => MDGMOALONOI;

	public bool NFHDIHDLEGL(out Vector2 LNMFNLBLCLF, Vector2 GKJIFONJBBI, Vector3 CDDENBGIPKG, Vector3 NKBNLKLPLCG)
	{
		float num = Vector3.Distance(CDDENBGIPKG, NKBNLKLPLCG);
		if (!MDGMOALONOI)
		{
			if (num <= GKJHILLGPPJ)
			{
				MDGMOALONOI = true;
				HFKBKALLGJK = GKJIFONJBBI;
			}
		}
		else if (num >= IAIHELLFFBM)
		{
			MDGMOALONOI = false;
		}
		LNMFNLBLCLF = (MDGMOALONOI ? HFKBKALLGJK : GKJIFONJBBI);
		if (!MDGMOALONOI)
		{
			HFKBKALLGJK = Vector2.zero;
		}
		return true;
	}
}
