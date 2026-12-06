using System;
using UnityEngine;

public class PFBOODFMOMC : LOINPGLKPAB
{
	public PFBOODFMOMC(float KCHHHDKKHIA, float CIAEDNKDLPG, float KLCPEBDGJAM, int OCMBBOHMIPN = 36)
	{
		FEFCMDCNIAL(KCHHHDKKHIA, CIAEDNKDLPG, KLCPEBDGJAM, OCMBBOHMIPN);
	}

	public void FEFCMDCNIAL(float KCHHHDKKHIA, float CIAEDNKDLPG, float KLCPEBDGJAM, int OCMBBOHMIPN = 36)
	{
		float num = (float)Math.PI * 2f / (float)OCMBBOHMIPN;
		float num2 = KLCPEBDGJAM / 2f;
		int num3 = OCMBBOHMIPN * 2;
		int num4 = OCMBBOHMIPN / 4;
		JDEPPHKMMHG = new Vector3[OCMBBOHMIPN * 4];
		float num5 = (float)Math.PI / 2f;
		for (int i = 0; i < OCMBBOHMIPN; i++)
		{
			float num6 = Mathf.Sin(num5);
			float num7 = Mathf.Cos(num5);
			num5 += num;
			JDEPPHKMMHG[2 * i] = new Vector3(KCHHHDKKHIA * num7, num2, KCHHHDKKHIA * num6);
			JDEPPHKMMHG[2 * i + 1] = new Vector3(CIAEDNKDLPG * num7, num2, CIAEDNKDLPG * num6);
			JDEPPHKMMHG[num3 + 2 * i] = new Vector3(KCHHHDKKHIA * num7, 0f - num2, KCHHHDKKHIA * num6);
			JDEPPHKMMHG[num3 + 2 * i + 1] = new Vector3(CIAEDNKDLPG * num7, 0f - num2, CIAEDNKDLPG * num6);
		}
		JLDBMLDLEKN = OCMBBOHMIPN * 8;
		IGAIOFCCAMM = new int[JLDBMLDLEKN * 3];
		KLGKIIOAGJF = OCMBBOHMIPN * 4 + 8;
		CMEGDKFJNDL = new int[KLGKIIOAGJF * 2];
		for (int j = 0; j < OCMBBOHMIPN; j++)
		{
			int num8 = 24 * j;
			int num9;
			int num10;
			int num11;
			int num12;
			int num13;
			int num14;
			int num15;
			int num16;
			if (j < OCMBBOHMIPN - 1)
			{
				num9 = 2 * j;
				num10 = num9 + 1;
				num11 = 2 * (j + 1);
				num12 = num11 + 1;
				num13 = num3 + num9;
				num14 = num3 + num10;
				num15 = num3 + num11;
				num16 = num3 + num12;
			}
			else
			{
				num9 = 2 * j;
				num10 = num9 + 1;
				num11 = 0;
				num12 = num11 + 1;
				num13 = num3 + num9;
				num14 = num3 + num10;
				num15 = num3 + num11;
				num16 = num3 + num12;
			}
			IGAIOFCCAMM[num8] = num9;
			IGAIOFCCAMM[num8 + 1] = num12;
			IGAIOFCCAMM[num8 + 2] = num10;
			IGAIOFCCAMM[num8 + 3] = num9;
			IGAIOFCCAMM[num8 + 4] = num11;
			IGAIOFCCAMM[num8 + 5] = num12;
			IGAIOFCCAMM[num8 + 6] = num10;
			IGAIOFCCAMM[num8 + 7] = num16;
			IGAIOFCCAMM[num8 + 8] = num14;
			IGAIOFCCAMM[num8 + 9] = num10;
			IGAIOFCCAMM[num8 + 10] = num12;
			IGAIOFCCAMM[num8 + 11] = num16;
			IGAIOFCCAMM[num8 + 12] = num13;
			IGAIOFCCAMM[num8 + 13] = num14;
			IGAIOFCCAMM[num8 + 14] = num16;
			IGAIOFCCAMM[num8 + 15] = num13;
			IGAIOFCCAMM[num8 + 16] = num16;
			IGAIOFCCAMM[num8 + 17] = num15;
			IGAIOFCCAMM[num8 + 18] = num9;
			IGAIOFCCAMM[num8 + 19] = num13;
			IGAIOFCCAMM[num8 + 20] = num15;
			IGAIOFCCAMM[num8 + 21] = num9;
			IGAIOFCCAMM[num8 + 22] = num15;
			IGAIOFCCAMM[num8 + 23] = num11;
			CMEGDKFJNDL[4 * j] = num9;
			CMEGDKFJNDL[4 * j + 1] = num11;
			CMEGDKFJNDL[4 * j + 2] = num10;
			CMEGDKFJNDL[4 * j + 3] = num12;
			CMEGDKFJNDL[OCMBBOHMIPN * 4 + 4 * j] = num13;
			CMEGDKFJNDL[OCMBBOHMIPN * 4 + 4 * j + 1] = num15;
			CMEGDKFJNDL[OCMBBOHMIPN * 4 + 4 * j + 2] = num14;
			CMEGDKFJNDL[OCMBBOHMIPN * 4 + 4 * j + 3] = num16;
			if (j % num4 == 0)
			{
				int num17 = j / num4;
				CMEGDKFJNDL[OCMBBOHMIPN * 8 + num17 * 2] = num9;
				CMEGDKFJNDL[OCMBBOHMIPN * 8 + num17 * 2 + 1] = num13;
				CMEGDKFJNDL[OCMBBOHMIPN * 8 + num17 * 2] = num10;
				CMEGDKFJNDL[OCMBBOHMIPN * 8 + num17 * 2 + 1] = num14;
			}
		}
	}
}
