using System;

public static class HGINAGLNFHG
{
	public static float BMOCBEHNNFG(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH < 0f)
		{
			return 0f;
		}
		if (IMBDBDFDNLH > 1f)
		{
			return 1f;
		}
		return (float)(0.5 - 0.5 * Math.Cos(IMBDBDFDNLH * (float)Math.PI));
	}
}
