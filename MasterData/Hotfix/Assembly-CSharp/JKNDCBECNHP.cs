using System;
using UnityEngine;

public class JKNDCBECNHP : CJHEGKMGKCA
{
	public void FEFCMDCNIAL(float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL)
	{
		float num = DMDHHKAKIGL * Mathf.Tan(HFDPEPLOOGA * ((float)Math.PI / 180f));
		float num2 = DMDHHKAKIGL * Mathf.Tan(GNOCJFGCECL * ((float)Math.PI / 180f));
		JDEPPHKMMHG = new Vector3[5]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3(0f - num, num2, DMDHHKAKIGL),
			new Vector3(num, num2, DMDHHKAKIGL),
			new Vector3(num, 0f - num2, DMDHHKAKIGL),
			new Vector3(0f - num, 0f - num2, DMDHHKAKIGL)
		};
		NKLAAGKALEM = 6;
		IGAIOFCCAMM = new int[18]
		{
			0, 1, 2, 0, 2, 3, 0, 3, 4, 0,
			4, 1, 1, 3, 2, 1, 4, 3
		};
		KLGKIIOAGJF = 8;
		CMEGDKFJNDL = new int[16]
		{
			0, 1, 0, 2, 0, 3, 0, 4, 1, 2,
			2, 3, 3, 4, 4, 1
		};
	}

	public JKNDCBECNHP(float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL)
	{
		FEFCMDCNIAL(HFDPEPLOOGA, GNOCJFGCECL, DMDHHKAKIGL);
	}
}
