using System;
using UnityEngine;

public class BHEJLNELOHA : LOINPGLKPAB
{
	public void FEFCMDCNIAL(float KKLLNAOJDIL, int OCMBBOHMIPN = 36)
	{
		float num = (float)Math.PI * 2f / (float)OCMBBOHMIPN;
		JDEPPHKMMHG = new Vector3[OCMBBOHMIPN + 1];
		KBNNPDPJIGB = new Vector2[OCMBBOHMIPN + 1];
		JDEPPHKMMHG[0] = Vector3.zero;
		KBNNPDPJIGB[0] = new Vector2(0.5f, 1f);
		float num2 = (float)Math.PI / 2f;
		for (int i = 0; i < OCMBBOHMIPN; i++)
		{
			float num3 = Mathf.Sin(num2);
			float num4 = Mathf.Cos(num2);
			num2 += num;
			JDEPPHKMMHG[i + 1] = new Vector3(KKLLNAOJDIL * num4, 0f, KKLLNAOJDIL * num3);
			float x = (float)i / (float)OCMBBOHMIPN;
			KBNNPDPJIGB[i + 1] = new Vector2(x, 0f);
		}
		JLDBMLDLEKN = OCMBBOHMIPN;
		IGAIOFCCAMM = new int[JLDBMLDLEKN * 3];
		KLGKIIOAGJF = OCMBBOHMIPN;
		CMEGDKFJNDL = new int[KLGKIIOAGJF * 2];
		for (int j = 0; j < OCMBBOHMIPN; j++)
		{
			int num5 = 3 * j;
			int num6;
			int num7;
			if (j < OCMBBOHMIPN - 1)
			{
				num6 = j + 1;
				num7 = num6 + 1;
			}
			else
			{
				num6 = j + 1;
				num7 = 1;
			}
			IGAIOFCCAMM[num5] = 0;
			IGAIOFCCAMM[num5 + 1] = num7;
			IGAIOFCCAMM[num5 + 2] = num6;
			CMEGDKFJNDL[j] = num6;
			CMEGDKFJNDL[j + 1] = num7;
		}
	}

	public BHEJLNELOHA(float KKLLNAOJDIL, int OCMBBOHMIPN = 36)
	{
		FEFCMDCNIAL(KKLLNAOJDIL, OCMBBOHMIPN);
	}
}
