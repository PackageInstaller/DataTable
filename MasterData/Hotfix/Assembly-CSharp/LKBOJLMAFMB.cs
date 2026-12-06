using UnityEngine;

[KLHOELNDKEP]
public static class LKBOJLMAFMB
{
	[KLHOELNDKEP]
	public static void LOODGIEKIDO(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, float KKLLNAOJDIL, int DHGMFPJDFNG, Vector3 AINAKKLMPEA)
	{
		Vector3 vector = Quaternion.AngleAxis(-DHGMFPJDFNG / 2, AINAKKLMPEA) * MAFGBGEHLBJ;
		Vector3 vector2 = Quaternion.AngleAxis(DHGMFPJDFNG / 2, AINAKKLMPEA) * MAFGBGEHLBJ;
		Vector3 vector3 = FPCBBCBABEO + vector * KKLLNAOJDIL;
		if (DHGMFPJDFNG != 360)
		{
			Gizmos.DrawLine(FPCBBCBABEO, vector3);
		}
		for (int i = 0; i < DHGMFPJDFNG / 10; i++)
		{
			Vector3 vector4 = Quaternion.AngleAxis(10 * i, AINAKKLMPEA) * vector;
			Vector3 vector5 = vector3;
			vector3 = FPCBBCBABEO + vector4 * KKLLNAOJDIL;
			Gizmos.DrawLine(vector5, vector3);
		}
		Vector3 vector6 = vector3;
		vector3 = FPCBBCBABEO + vector2 * KKLLNAOJDIL;
		Gizmos.DrawLine(vector6, vector3);
		if (DHGMFPJDFNG != 360)
		{
			Gizmos.DrawLine(vector3, FPCBBCBABEO);
		}
	}

	[KLHOELNDKEP]
	public static void LOODGIEKIDO(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, float KKLLNAOJDIL, int DHGMFPJDFNG)
	{
		LOODGIEKIDO(FPCBBCBABEO, MAFGBGEHLBJ, KKLLNAOJDIL, DHGMFPJDFNG, Vector3.up);
	}
}
