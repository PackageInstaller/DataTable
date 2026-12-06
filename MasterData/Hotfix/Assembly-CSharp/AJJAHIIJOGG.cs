using System;
using UnityEngine;

public class AJJAHIIJOGG : LOINPGLKPAB
{
	public void FEFCMDCNIAL(float KKLLNAOJDIL, float KLCPEBDGJAM, int OCMBBOHMIPN = 36)
	{
		float num = (float)Math.PI * 2f / (float)OCMBBOHMIPN;
		float num2 = KLCPEBDGJAM / 2f;
		int num3 = OCMBBOHMIPN + 1;
		int num4 = OCMBBOHMIPN / 4;
		JDEPPHKMMHG = new Vector3[OCMBBOHMIPN * 2 + 2];
		JDEPPHKMMHG[0] = Vector3.up * num2;
		JDEPPHKMMHG[OCMBBOHMIPN + 1] = Vector3.down * num2;
		float num5 = (float)Math.PI / 2f;
		for (int i = 0; i < OCMBBOHMIPN; i++)
		{
			float num6 = Mathf.Sin(num5);
			float num7 = Mathf.Cos(num5);
			num5 += num;
			JDEPPHKMMHG[i + 1] = new Vector3(KKLLNAOJDIL * num7, num2, KKLLNAOJDIL * num6);
			JDEPPHKMMHG[num3 + i + 1] = new Vector3(KKLLNAOJDIL * num7, 0f - num2, KKLLNAOJDIL * num6);
		}
		JLDBMLDLEKN = OCMBBOHMIPN * 4;
		IGAIOFCCAMM = new int[JLDBMLDLEKN * 3];
		KLGKIIOAGJF = OCMBBOHMIPN * 2 + 4;
		CMEGDKFJNDL = new int[KLGKIIOAGJF * 2];
		for (int j = 0; j < OCMBBOHMIPN; j++)
		{
			int num8 = 12 * j;
			int num9;
			int num10;
			int num11;
			int num12;
			if (j < OCMBBOHMIPN - 1)
			{
				num9 = j + 1;
				num10 = num9 + 1;
				num11 = num3 + num9;
				num12 = num3 + num10;
			}
			else
			{
				num9 = j + 1;
				num10 = 1;
				num11 = num3 + num9;
				num12 = num3 + num10;
			}
			IGAIOFCCAMM[num8] = 0;
			IGAIOFCCAMM[num8 + 1] = num10;
			IGAIOFCCAMM[num8 + 2] = num9;
			IGAIOFCCAMM[num8 + 3] = num9;
			IGAIOFCCAMM[num8 + 4] = num10;
			IGAIOFCCAMM[num8 + 5] = num12;
			IGAIOFCCAMM[num8 + 6] = num9;
			IGAIOFCCAMM[num8 + 7] = num12;
			IGAIOFCCAMM[num8 + 8] = num11;
			IGAIOFCCAMM[num8 + 9] = num3;
			IGAIOFCCAMM[num8 + 10] = num11;
			IGAIOFCCAMM[num8 + 11] = num12;
			CMEGDKFJNDL[2 * j] = num9;
			CMEGDKFJNDL[2 * j + 1] = num10;
			CMEGDKFJNDL[OCMBBOHMIPN * 2 + 2 * j] = num11;
			CMEGDKFJNDL[OCMBBOHMIPN * 2 + 2 * j + 1] = num12;
			if (j % num4 == 0)
			{
				int num13 = j / num4;
				CMEGDKFJNDL[OCMBBOHMIPN * 4 + num13 * 2] = num9;
				CMEGDKFJNDL[OCMBBOHMIPN * 4 + num13 * 2 + 1] = num11;
			}
		}
	}

	public AJJAHIIJOGG(float KKLLNAOJDIL, float KLCPEBDGJAM, int OCMBBOHMIPN = 36)
	{
		FEFCMDCNIAL(KKLLNAOJDIL, KLCPEBDGJAM, OCMBBOHMIPN);
	}
}
