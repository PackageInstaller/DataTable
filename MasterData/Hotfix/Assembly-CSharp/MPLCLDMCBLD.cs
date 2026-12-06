using UnityEngine;

public struct MPLCLDMCBLD : BLLPIEFJJOM
{
	private bool CFACBHFGIJJ;

	public float KKLLNAOJDIL;

	public float KLCPEBDGJAM;

	public Vector3 OEKBDIEELED;

	public float DMIFKIDJILJ;

	public float BADIGJMJDJI;

	public bool AFFJPPPMDLD()
	{
		return CFACBHFGIJJ;
	}

	public static MPLCLDMCBLD FFKALKNFAFA()
	{
		MPLCLDMCBLD result = default;
		float num = 0.3f;
		result.CFACBHFGIJJ = true;
		result.KKLLNAOJDIL = num;
		result.KLCPEBDGJAM = 1.7f;
		result.OEKBDIEELED = new Vector3(0f, 0.85f, 0f);
		result.DMIFKIDJILJ = 0.01f;
		result.BADIGJMJDJI = num * 0.1f;
		return result;
	}

	public void LAHNGHFCINH(CharacterController OINGEAGOEFI)
	{
		if (!(null == OINGEAGOEFI))
		{
			OINGEAGOEFI.radius = KKLLNAOJDIL;
			OINGEAGOEFI.height = KLCPEBDGJAM;
			OINGEAGOEFI.center = OEKBDIEELED;
			OINGEAGOEFI.stepOffset = DMIFKIDJILJ;
			OINGEAGOEFI.skinWidth = BADIGJMJDJI;
		}
	}
}
