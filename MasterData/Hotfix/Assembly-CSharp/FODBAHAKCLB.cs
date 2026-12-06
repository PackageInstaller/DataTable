using UnityEngine;

public static class FODBAHAKCLB
{
	public static int MDOBIGODJAE(float FFJNBOFAEKN = 0.1f)
	{
		float axisRaw = GFInput.GetAxisRaw("Horizontal");
		int result = 0;
		if (Mathf.Abs(axisRaw) > FFJNBOFAEKN)
		{
			result = ((axisRaw > 0f) ? 1 : (-1));
		}
		return result;
	}

	public static Vector2Int OGFKPDIBOPO(float FFJNBOFAEKN = 0.1f)
	{
		return new Vector2Int(MDOBIGODJAE(FFJNBOFAEKN), BDDHACIOOGB(FFJNBOFAEKN));
	}

	public static int BDDHACIOOGB(float FFJNBOFAEKN = 0.1f)
	{
		float axisRaw = GFInput.GetAxisRaw("Vertical");
		int result = 0;
		if (Mathf.Abs(axisRaw) > FFJNBOFAEKN)
		{
			result = ((axisRaw > 0f) ? 1 : (-1));
		}
		return result;
	}
}
