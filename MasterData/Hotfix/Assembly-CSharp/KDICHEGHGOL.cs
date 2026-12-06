using System;
using UnityEngine;

public class KDICHEGHGOL : LOINPGLKPAB
{
	public void FEFCMDCNIAL(float KKLLNAOJDIL, float DHGMFPJDFNG, float KLCPEBDGJAM, int OCMBBOHMIPN = 36)
	{
		OCMBBOHMIPN = Mathf.Max(1, OCMBBOHMIPN);
		KKLLNAOJDIL = Mathf.Max(0f, KKLLNAOJDIL);
		KLCPEBDGJAM = Mathf.Max(0f, KLCPEBDGJAM);
		DHGMFPJDFNG = Mathf.Clamp(Mathf.Abs(DHGMFPJDFNG), 0f, 360f);
		float num = KLCPEBDGJAM * 0.5f;
		float num2 = DHGMFPJDFNG * 0.5f;
		int num3 = OCMBBOHMIPN + 1;
		int num4 = 0;
		int num5 = 1;
		int num6 = 2;
		int num7 = num6 + num3;
		JDEPPHKMMHG = new Vector3[2 + num3 * 2];
		JDEPPHKMMHG[num4] = Vector3.up * num;
		JDEPPHKMMHG[num5] = Vector3.down * num;
		float num8 = (0f - num2) * ((float)Math.PI / 180f);
		float num9 = DHGMFPJDFNG * ((float)Math.PI / 180f) / (float)OCMBBOHMIPN;
		for (int i = 0; i < num3; i++)
		{
			float f = num8 + num9 * (float)i;
			float x = Mathf.Sin(f) * KKLLNAOJDIL;
			float z = Mathf.Cos(f) * KKLLNAOJDIL;
			JDEPPHKMMHG[num6 + i] = new Vector3(x, num, z);
			JDEPPHKMMHG[num7 + i] = new Vector3(x, 0f - num, z);
		}
		JLDBMLDLEKN = 4 * num3;
		IGAIOFCCAMM = new int[JLDBMLDLEKN * 3];
		int num10 = 0;
		for (int j = 0; j < num3 - 1; j++)
		{
			int num11 = num6 + j;
			int num12 = num11 + 1;
			int num13 = num7 + j;
			int num14 = num13 + 1;
			IGAIOFCCAMM[num10++] = num4;
			IGAIOFCCAMM[num10++] = num12;
			IGAIOFCCAMM[num10++] = num11;
			IGAIOFCCAMM[num10++] = num5;
			IGAIOFCCAMM[num10++] = num13;
			IGAIOFCCAMM[num10++] = num14;
			IGAIOFCCAMM[num10++] = num11;
			IGAIOFCCAMM[num10++] = num12;
			IGAIOFCCAMM[num10++] = num14;
			IGAIOFCCAMM[num10++] = num11;
			IGAIOFCCAMM[num10++] = num14;
			IGAIOFCCAMM[num10++] = num13;
		}
		int num15 = num6;
		int num16 = num6 + num3 - 1;
		int num17 = num7;
		int num18 = num7 + num3 - 1;
		IGAIOFCCAMM[num10++] = num4;
		IGAIOFCCAMM[num10++] = num15;
		IGAIOFCCAMM[num10++] = num17;
		IGAIOFCCAMM[num10++] = num4;
		IGAIOFCCAMM[num10++] = num17;
		IGAIOFCCAMM[num10++] = num5;
		IGAIOFCCAMM[num10++] = num4;
		IGAIOFCCAMM[num10++] = num18;
		IGAIOFCCAMM[num10++] = num16;
		IGAIOFCCAMM[num10++] = num4;
		IGAIOFCCAMM[num10++] = num5;
		IGAIOFCCAMM[num10] = num18;
		KLGKIIOAGJF = num3 * 3 + 3;
		CMEGDKFJNDL = new int[KLGKIIOAGJF * 2];
		int num19 = 0;
		for (int k = 0; k < num3 - 1; k++)
		{
			CMEGDKFJNDL[num19++] = num6 + k;
			CMEGDKFJNDL[num19++] = num6 + k + 1;
		}
		for (int l = 0; l < num3 - 1; l++)
		{
			CMEGDKFJNDL[num19++] = num7 + l;
			CMEGDKFJNDL[num19++] = num7 + l + 1;
		}
		for (int m = 0; m < num3; m++)
		{
			CMEGDKFJNDL[num19++] = num6 + m;
			CMEGDKFJNDL[num19++] = num7 + m;
		}
		CMEGDKFJNDL[num19++] = num4;
		CMEGDKFJNDL[num19++] = num15;
		CMEGDKFJNDL[num19++] = num4;
		CMEGDKFJNDL[num19++] = num16;
		CMEGDKFJNDL[num19++] = num5;
		CMEGDKFJNDL[num19++] = num17;
		CMEGDKFJNDL[num19++] = num5;
		CMEGDKFJNDL[num19++] = num18;
		CMEGDKFJNDL[num19++] = num4;
		CMEGDKFJNDL[num19] = num5;
	}

	public KDICHEGHGOL(float KKLLNAOJDIL, float DHGMFPJDFNG, float KLCPEBDGJAM, int OCMBBOHMIPN = 36)
	{
		FEFCMDCNIAL(KKLLNAOJDIL, DHGMFPJDFNG, KLCPEBDGJAM, OCMBBOHMIPN);
	}
}
