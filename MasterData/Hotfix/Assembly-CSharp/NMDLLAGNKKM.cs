using System;
using UnityEngine;

public class NMDLLAGNKKM : LOINPGLKPAB
{
	public NMDLLAGNKKM(float KKLLNAOJDIL, int OCMBBOHMIPN = 36)
	{
		FEFCMDCNIAL(KKLLNAOJDIL, OCMBBOHMIPN);
	}

	public void FEFCMDCNIAL(float KKLLNAOJDIL, int OCMBBOHMIPN = 36)
	{
		float num = (float)Math.PI * 2f / (float)OCMBBOHMIPN;
		int num2 = OCMBBOHMIPN / 2 + 1;
		Vector3[][] array = new Vector3[num2][];
		float[] array2 = new float[num2];
		float[] array3 = new float[num2];
		float num3 = (float)Math.PI / 2f;
		for (int i = 0; i < num2; i++)
		{
			float num4 = Mathf.Sin(num3);
			float num5 = Mathf.Cos(num3);
			array[i] = new Vector3[OCMBBOHMIPN];
			array2[i] = num4 * KKLLNAOJDIL;
			array3[i] = num5 * KKLLNAOJDIL;
			num3 += num;
		}
		float num6 = 0f;
		for (int j = 0; j < num2; j++)
		{
			for (int k = 0; k < OCMBBOHMIPN; k++)
			{
				float num7 = Mathf.Cos(num6);
				float num8 = Mathf.Sin(num6);
				array[j][k] = new Vector3(num7 * array3[j], array2[j], num8 * array3[j]);
				num6 += num;
			}
		}
		JDEPPHKMMHG = new Vector3[num2 * OCMBBOHMIPN];
		for (int l = 0; l < num2; l++)
		{
			array[l].CopyTo(JDEPPHKMMHG, l * OCMBBOHMIPN);
		}
		JLDBMLDLEKN = num2 * OCMBBOHMIPN * 2;
		IGAIOFCCAMM = new int[JLDBMLDLEKN * 3];
		int num9 = 0;
		int num10 = OCMBBOHMIPN - 1;
		int num11 = 0;
		int num12 = 1;
		while (num9 < num2 - 1)
		{
			int num13 = num9 * OCMBBOHMIPN * 6;
			int num14 = num11;
			while (num13 < num12 * OCMBBOHMIPN * 6 - 6)
			{
				IGAIOFCCAMM[num13 + 1] = num14 + OCMBBOHMIPN;
				IGAIOFCCAMM[num13] = IGAIOFCCAMM[num13 + 1] + 1;
				IGAIOFCCAMM[num13 + 2] = num14;
				IGAIOFCCAMM[num13 + 3] = IGAIOFCCAMM[num13 + 2] + 1;
				IGAIOFCCAMM[num13 + 4] = IGAIOFCCAMM[num13];
				IGAIOFCCAMM[num13 + 5] = IGAIOFCCAMM[num13 + 2];
				num13 += 6;
				num14++;
			}
			IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 4] = num10;
			IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 5] = num10 + OCMBBOHMIPN;
			IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 6] = IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 4] + 1;
			IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 3] = num11;
			IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 2] = IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 6];
			IGAIOFCCAMM[num12 * OCMBBOHMIPN * 6 - 1] = num10;
			num9++;
			num10 += OCMBBOHMIPN;
			num11 += OCMBBOHMIPN;
			num12++;
		}
	}

	public void JCAMJKAGFGF(float KKLLNAOJDIL, int OCMBBOHMIPN = 8)
	{
		if (OCMBBOHMIPN >= 3)
		{
			JDEPPHKMMHG = new Vector3[(OCMBBOHMIPN + 1) * (OCMBBOHMIPN + 1) * 2 + OCMBBOHMIPN * 4 * (OCMBBOHMIPN - 1)];
			_ = OCMBBOHMIPN % 2;
		}
	}
}
