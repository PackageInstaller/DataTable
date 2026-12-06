using System;
using UnityEngine;

public class DDBMIGHKCOJ : LOINPGLKPAB
{
	public DDBMIGHKCOJ(float KCHHHDKKHIA, float CIAEDNKDLPG, float DHGMFPJDFNG, int OCMBBOHMIPN = 36)
	{
		FEFCMDCNIAL(KCHHHDKKHIA, CIAEDNKDLPG, DHGMFPJDFNG, OCMBBOHMIPN);
	}

	public void FEFCMDCNIAL(float KCHHHDKKHIA, float CIAEDNKDLPG, float DHGMFPJDFNG, int OCMBBOHMIPN = 36)
	{
		OCMBBOHMIPN = Mathf.Max(1, OCMBBOHMIPN);
		KCHHHDKKHIA = Mathf.Max(0f, KCHHHDKKHIA);
		CIAEDNKDLPG = Mathf.Max(0f, CIAEDNKDLPG);
		if (KCHHHDKKHIA > CIAEDNKDLPG)
		{
			float num = CIAEDNKDLPG;
			float num2 = KCHHHDKKHIA;
			KCHHHDKKHIA = num;
			CIAEDNKDLPG = num2;
		}
		float num3 = (float)Math.PI / 180f * DHGMFPJDFNG / (float)OCMBBOHMIPN;
		float num4 = (90f - DHGMFPJDFNG / 2f) * ((float)Math.PI / 180f);
		JDEPPHKMMHG = new Vector3[(OCMBBOHMIPN + 1) * 2];
		KBNNPDPJIGB = new Vector2[JDEPPHKMMHG.Length];
		for (int i = 0; i <= OCMBBOHMIPN; i++)
		{
			float num5 = Mathf.Sin(num4);
			float num6 = Mathf.Cos(num4);
			num4 += num3;
			JDEPPHKMMHG[2 * i] = new Vector3(KCHHHDKKHIA * num6, 0f, KCHHHDKKHIA * num5);
			JDEPPHKMMHG[2 * i + 1] = new Vector3(CIAEDNKDLPG * num6, 0f, CIAEDNKDLPG * num5);
			float x = (float)i / (float)OCMBBOHMIPN;
			KBNNPDPJIGB[2 * i] = new Vector2(x, 1f);
			KBNNPDPJIGB[2 * i + 1] = new Vector2(x, 0f);
		}
		JLDBMLDLEKN = OCMBBOHMIPN * 2;
		IGAIOFCCAMM = new int[JLDBMLDLEKN * 3];
		KLGKIIOAGJF = (OCMBBOHMIPN + 1) * 2;
		CMEGDKFJNDL = new int[KLGKIIOAGJF * 2];
		for (int j = 0; j < OCMBBOHMIPN; j++)
		{
			int num7 = 6 * j;
			int num8 = 2 * j;
			int num9 = num8 + 1;
			int num10 = 2 * (j + 1);
			int num11 = num10 + 1;
			IGAIOFCCAMM[num7] = num8;
			IGAIOFCCAMM[num7 + 1] = num9;
			IGAIOFCCAMM[num7 + 2] = num10;
			IGAIOFCCAMM[num7 + 3] = num10;
			IGAIOFCCAMM[num7 + 4] = num9;
			IGAIOFCCAMM[num7 + 5] = num11;
			CMEGDKFJNDL[2 * j] = num8;
			CMEGDKFJNDL[2 * j + 1] = num10;
			CMEGDKFJNDL[2 * j + 3] = num9;
			CMEGDKFJNDL[2 * j + 4] = num11;
		}
		CMEGDKFJNDL[OCMBBOHMIPN * 2] = 0;
		CMEGDKFJNDL[OCMBBOHMIPN * 2 + 1] = 1;
		CMEGDKFJNDL[OCMBBOHMIPN * 2] = JDEPPHKMMHG.Length - 2;
		CMEGDKFJNDL[OCMBBOHMIPN * 2 + 1] = JDEPPHKMMHG.Length - 1;
	}
}
